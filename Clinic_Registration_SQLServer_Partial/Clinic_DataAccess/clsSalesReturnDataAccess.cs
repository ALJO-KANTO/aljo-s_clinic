using Clinic_DataAccess;
using Clinic_DataAccess.SaveMySqlException;
using System;
using System.Data;
using MySql.Data.MySqlClient;
namespace Clinic_DataAccess
{
    public class clsSalesReturnDataAccess
    {



        public static DataTable GetBillCompleteInfo(
     int billID,
     ref string billNumber,
     ref DateTime billDate,
     ref string patientName,
     ref bool isFound)
        {
            DataTable dtDetails = new DataTable();
            isFound = false;

            using (MySqlConnection connection =
                new MySqlConnection(clsDataAccessSettings.ConnectionString))
            {
                connection.Open();

                // STEP 1: Load bill and patient information
                string billQuery = @"
            SELECT
                CONCAT(
                    'INV-',
                    YEAR(B.BillDate),
                    '-',
                    LPAD(B.BillID, 4, '0')
                ) AS BillNumber,
                B.BillDate,
                COALESCE(PE.FullName, 'Pharmacy Sales')
                    AS PatientName
            FROM bills B
            LEFT JOIN visits V
                ON B.VisitID = V.VisitID
            LEFT JOIN patients PA
                ON V.PatientID = PA.PatientID
            LEFT JOIN persons PE
                ON PA.PersonID = PE.PersonID
            WHERE B.BillID = @BillID;";

                using (MySqlCommand command =
                    new MySqlCommand(billQuery, connection))
                {
                    command.Parameters.AddWithValue("@BillID", billID);

                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            billNumber = reader["BillNumber"].ToString();

                            billDate = Convert.ToDateTime(
                                reader["BillDate"]);

                            patientName = reader["PatientName"].ToString();

                            isFound = true;
                        }
                    }
                }

                if (!isFound)
                    return dtDetails;

                // STEP 2: Load medicine details
                // This query loads prescription details.
                // It does NOT establish that medicine was dispensed.
                string detailsQuery = @"
   
SELECT
    PD.PrescriptionDetailID AS PrescriptionDetailsID,
    PD.MedicineID,

    COALESCE(PD.SavedMedicineName, '') AS SavedMedicineName,

    PD.Quantity AS QtyBought,

    COALESCE(
        (
            SELECT SUM(SRD.QtyReturned)
            FROM salesreturndetails SRD
            INNER JOIN salesreturns SR
                ON SR.SalesReturnID = SRD.ReturnID
            WHERE SRD.PrescriptionDetailsID = PD.PrescriptionDetailID
              AND SR.BillID = B.BillID
              AND COALESCE(SRD.ReturnType, 'Medicine') = 'Medicine'
        ), 0
    ) AS QtyReturnedBefore,

    PD.SavedMedicinePrice AS UnitPrice,

    CAST(0 AS DECIMAL(10,2)) AS TaxRate,

    P.PrescriptionStatus,

    ROUND(
        (
            (PD.Quantity * PD.SavedMedicinePrice)
            / NULLIF(B.TotalAmount, 0)
        ) * COALESCE(PY.TotalPaid, 0),
        2
    ) AS PaidAllocation,

    GREATEST(
        0,
        ROUND(
            (
                (
                    (PD.Quantity * PD.SavedMedicinePrice)
                    / NULLIF(B.TotalAmount, 0)
                ) * COALESCE(PY.TotalPaid, 0)
            )
            -
            COALESCE(
                (
                    SELECT SUM(SRD.UnitPrice * SRD.QtyReturned)
                    FROM salesreturndetails SRD
                    INNER JOIN salesreturns SR
                        ON SR.SalesReturnID = SRD.ReturnID
                    WHERE SRD.PrescriptionDetailsID =
                          PD.PrescriptionDetailID
                      AND SR.BillID = B.BillID
                      AND COALESCE(SRD.ReturnType, 'Medicine') = 'Medicine'
                ), 0
            ),
            2
        )
    ) AS MaxRefundable

FROM bills B

INNER JOIN prescriptions P
    ON P.VisitID = B.VisitID

INNER JOIN prescriptiondetails PD
    ON PD.PrescriptionID = P.PrescriptionID

LEFT JOIN
(
    SELECT BillID, SUM(PaymentAmount) AS TotalPaid
    FROM payments
    GROUP BY BillID
) PY
    ON PY.BillID = B.BillID

WHERE B.BillID = @BillID;";

                using (MySqlCommand command =
                    new MySqlCommand(detailsQuery, connection))
                {
                    command.Parameters.AddWithValue("@BillID", billID);

                    using (MySqlDataAdapter adapter =
                        new MySqlDataAdapter(command))
                    {
                        adapter.Fill(dtDetails);
                    }
                }
            }

            return dtDetails;
        }
        public static int SaveSalesReturn(
            int billID,
            decimal totalRefund,
            int cashierID,
            DataTable dtReturnItems)
        {
            if (dtReturnItems == null || dtReturnItems.Rows.Count == 0)
                return -1;

            int newReturnID = -1;

            using (MySqlConnection connection =
                new MySqlConnection(clsDataAccessSettings.ConnectionString))
            {
                connection.Open();

                using (MySqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        // STEP 1: Check that the bill is eligible
                        string checkBillQuery = @"
                    SELECT COUNT(*)
                    FROM bills
                    WHERE BillID = @BillID
                      AND LOWER(TRIM(PaymentStatus))
                          IN ('paid', 'partial');";

                        using (MySqlCommand cmd =
                            new MySqlCommand(
                                checkBillQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BillID", billID);

                            if (Convert.ToInt32(cmd.ExecuteScalar()) == 0)
                                throw new Exception(
                                    "Bill is not paid or partially paid.");
                        }

                        DataRow[] returnedRows =
                            dtReturnItems.Select("QtyReturned > 0");

                        if (returnedRows.Length == 0)
                            throw new Exception("No return quantity selected.");

                        // STEP 2: Insert return master
                        string insertMasterQuery = @"
                    INSERT INTO salesreturns
                    (
                        BillID,
                        ReturnDate,
                        TotalRefund,
                        CashierID
                    )
                    VALUES
                    (
                        @BillID,
                        NOW(),
                        @TotalRefund,
                        @CashierID
                    );";

                        using (MySqlCommand cmd =
                            new MySqlCommand(
                                insertMasterQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BillID", billID);
                            cmd.Parameters.AddWithValue("@TotalRefund", totalRefund);
                            cmd.Parameters.AddWithValue("@CashierID", cashierID);

                            cmd.ExecuteNonQuery();

                            newReturnID = Convert.ToInt32(cmd.LastInsertedId);
                        }

                        // STEP 3: Process each returned medicine
                        foreach (DataRow row in returnedRows)
                        {
                            int prescriptionDetailID =
                                Convert.ToInt32(
                                    row["PrescriptionDetailsID"]);

                            decimal qtyReturned =
                                Convert.ToDecimal(row["QtyReturned"]);

                            decimal unitPrice =
                                Convert.ToDecimal(row["UnitPrice"]);

                            int medicineID;

                            // Verify medicine belongs to this bill
                            string medicineQuery = @"
                        SELECT PD.MedicineID
                        FROM prescriptiondetails PD
                        INNER JOIN prescriptions P
                            ON PD.PrescriptionID = P.PrescriptionID
                        INNER JOIN bills B
                            ON P.VisitID = B.VisitID
                        WHERE B.BillID = @BillID
                          AND PD.PrescriptionDetailID = @DetailID
                        LIMIT 1;";

                            using (MySqlCommand cmd =
                                new MySqlCommand(
                                    medicineQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@BillID", billID);
                                cmd.Parameters.AddWithValue(
                                    "@DetailID", prescriptionDetailID);

                                object result = cmd.ExecuteScalar();

                                if (result == null || result == DBNull.Value)
                                    throw new Exception(
                                        "Prescription medicine was not found.");

                                medicineID = Convert.ToInt32(result);
                            }

                            // Prevent returning more than purchased
                            string quantityQuery = @"
                        SELECT
                            PD.Quantity -
                            COALESCE(
                                (
                                    SELECT SUM(SRD.QtyReturned)
                                    FROM salesreturndetails SRD
                                    INNER JOIN salesreturns SR
                                        ON SR.SalesReturnID = SRD.ReturnID
                                    WHERE SRD.PrescriptionDetailsID =
                                          PD.PrescriptionDetailID
                                ), 0
                            )
                        FROM prescriptiondetails PD
                        WHERE PD.PrescriptionDetailID = @DetailID;";

                            using (MySqlCommand cmd =
                                new MySqlCommand(
                                    quantityQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@DetailID", prescriptionDetailID);

                                decimal availableQty =
                                    Convert.ToDecimal(cmd.ExecuteScalar());

                                if (qtyReturned <= 0 ||
                                    qtyReturned > availableQty)
                                {
                                    throw new Exception(
                                        "Invalid return quantity.");
                                }
                            }

                            // Insert return detail
                            string insertDetailQuery = @"
                        INSERT INTO salesreturndetails
                        (
                            ReturnID,
                            PrescriptionDetailsID,
                            QtyReturned,
                            UnitPrice
                        )
                        VALUES
                        (
                            @ReturnID,
                            @DetailID,
                            @QtyReturned,
                            @UnitPrice
                        );";

                            using (MySqlCommand cmd =
                                new MySqlCommand(
                                    insertDetailQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@ReturnID", newReturnID);

                                cmd.Parameters.AddWithValue(
                                    "@DetailID", prescriptionDetailID);

                                cmd.Parameters.AddWithValue(
                                    "@QtyReturned", qtyReturned);

                                cmd.Parameters.AddWithValue(
                                    "@UnitPrice", unitPrice);

                                cmd.ExecuteNonQuery();
                            }

                            // Restore medicine stock
                            string updateStockQuery = @"
    UPDATE tbl_items
    SET on_hand = COALESCE(on_hand, 0) + @Quantity
    WHERE id = @MedicineID
      AND type = '11 - Inventory Part';";

                            using (MySqlCommand cmd =
                                new MySqlCommand(
                                    updateStockQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@Quantity", qtyReturned);

                                cmd.Parameters.AddWithValue(
                                    "@MedicineID", medicineID);

                                if (cmd.ExecuteNonQuery() != 1)
                                    throw new Exception(
                                        "Failed to update medicine stock.");
                            }

                            // Record inventory movement
                            string inventoryQuery = @"
                        INSERT INTO inventorytransactions
                        (
                            MedicineID,
                            QuantityChange,
                            ReferenceID,
                            TransactionDate,
                            UserID
                        )
                        VALUES
                        (
                            @MedicineID,
                            @Quantity,
                            @ReturnID,
                            NOW(),
                            @UserID
                        );";

                            using (MySqlCommand cmd =
                                new MySqlCommand(
                                    inventoryQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@MedicineID", medicineID);

                                cmd.Parameters.AddWithValue(
                                    "@Quantity", qtyReturned);

                                cmd.Parameters.AddWithValue(
                                    "@ReturnID", newReturnID);

                                cmd.Parameters.AddWithValue(
                                    "@UserID", cashierID);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();

                        return newReturnID;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        System.Diagnostics.Debug.WriteLine(
                            "Sales Return Error: " + ex);

                        throw new InvalidOperationException(
                            "Failed to save sales return for BillID: " +
                            billID, ex);
                    }
                }
            }
        }
        public static bool IsBillPaidOrPartiallyPaid(int billID)
        {
            const string query = @"
        SELECT COUNT(*)
        FROM bills
        WHERE BillID = @BillID
          AND (
              LOWER(TRIM(PaymentStatus)) = 'paid'
              OR LOWER(TRIM(PaymentStatus)) = 'partial'
          );";

            using (MySqlConnection connection =
                new MySqlConnection(clsDataAccessSettings.ConnectionString))
            {
                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@BillID", billID);

                    connection.Open();

                    return Convert.ToInt32(command.ExecuteScalar()) > 0;
                }
            }
        }
        public static DataTable GetLabRefundDetails(int billID)
        {
            DataTable dt = new DataTable();

            string query = @"
        SELECT
            'Laboratory' AS ItemType,
            LR.LabRequestID,
            CAST(NULL AS SIGNED) AS PrescriptionDetailsID,
            CAST(NULL AS SIGNED) AS MedicineID,

            LT.TestName AS SavedMedicineName,

            1 AS QtyBought,

            CASE
                WHEN EXISTS
                (
                    SELECT 1
                    FROM salesreturndetails SRD
                    INNER JOIN salesreturns SR
                        ON SR.SalesReturnID = SRD.ReturnID
                    WHERE SRD.LabRequestID = LR.LabRequestID
                      AND SR.BillID = B.BillID
                      AND SRD.ReturnType = 'Laboratory'
                )
                THEN 1
                ELSE 0
            END AS QtyReturnedBefore,

            COALESCE(LR.SavedTestPrice, LT.TestPrice, 0) AS UnitPrice,

            CAST(0 AS DECIMAL(10,2)) AS TaxRate,

            LR.Status AS PrescriptionStatus,

            ROUND(
                (
                    COALESCE(LR.SavedTestPrice, LT.TestPrice, 0)
                    / NULLIF(B.TotalAmount, 0)
                ) * COALESCE(PY.TotalPaid, 0),
                2
            ) AS PaidAllocation,

            GREATEST(
                0,
                ROUND(
                    (
                        (
                            COALESCE(LR.SavedTestPrice, LT.TestPrice, 0)
                            / NULLIF(B.TotalAmount, 0)
                        ) * COALESCE(PY.TotalPaid, 0)
                    ) -
                    COALESCE(
                        (
                            SELECT SUM(SRD.UnitPrice * SRD.QtyReturned)
                            FROM salesreturndetails SRD
                            INNER JOIN salesreturns SR
                                ON SR.SalesReturnID = SRD.ReturnID
                            WHERE SRD.LabRequestID = LR.LabRequestID
                              AND SR.BillID = B.BillID
                              AND SRD.ReturnType = 'Laboratory'
                        ), 0
                    ),
                    2
                )
            ) AS MaxRefundable

        FROM labrequests LR

        INNER JOIN laboratorytests LT
            ON LT.TestID = LR.TestID

        INNER JOIN bills B
            ON B.BillID = LR.BillID

        LEFT JOIN
        (
            SELECT BillID, SUM(PaymentAmount) AS TotalPaid
            FROM payments
            GROUP BY BillID
        ) PY
            ON PY.BillID = B.BillID

        WHERE LR.BillID = @BillID
        ORDER BY LR.LabRequestID;";

            using (MySqlConnection connection =
                new MySqlConnection(clsDataAccessSettings.ConnectionString))
            using (MySqlCommand command =
                new MySqlCommand(query, connection))
            using (MySqlDataAdapter adapter =
                new MySqlDataAdapter(command))
            {
                command.Parameters.AddWithValue("@BillID", billID);
                adapter.Fill(dt);
            }

            return dt;
        }
        public static int SaveLaboratoryRefund(
    int billID,
    int cashierID,
    DataTable dtLabRefundItems)
        {
            if (dtLabRefundItems == null ||
                dtLabRefundItems.Rows.Count == 0)
                return -1;

            int returnID = -1;

            using (MySqlConnection connection =
                new MySqlConnection(clsDataAccessSettings.ConnectionString))
            {
                connection.Open();

                using (MySqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        // Lock and validate the bill.
                        string billQuery = @"
                    SELECT
                        B.TotalAmount,
                        COALESCE(
                            (
                                SELECT SUM(P.PaymentAmount)
                                FROM payments P
                                WHERE P.BillID = B.BillID
                            ), 0
                        ) AS TotalPaid
                    FROM bills B
                    WHERE B.BillID = @BillID
                      AND LOWER(TRIM(B.PaymentStatus))
                          IN ('paid', 'partial')
                    FOR UPDATE;";

                        decimal billTotal;
                        decimal totalPaid;

                        using (MySqlCommand cmd =
                            new MySqlCommand(
                                billQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BillID", billID);

                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new Exception(
                                        "Bill is not paid or partially paid.");

                                billTotal = Convert.ToDecimal(reader["TotalAmount"]);
                                totalPaid = Convert.ToDecimal(reader["TotalPaid"]);
                            }
                        }

                        if (billTotal <= 0 || totalPaid <= 0)
                            throw new Exception(
                                "No paid amount is available for refund.");

                        decimal totalRefund = 0;
                        int selectedCount = 0;

                        foreach (DataRow row in dtLabRefundItems.Rows)
                        {
                            if (!dtLabRefundItems.Columns.Contains("RefundAmount"))
                                throw new Exception(
                                    "RefundAmount column is missing.");

                            decimal refundAmount =
                                Convert.ToDecimal(row["RefundAmount"]);

                            if (refundAmount <= 0)
                                continue;

                            selectedCount++;

                            int labRequestID =
                                Convert.ToInt32(row["LabRequestID"]);

                            string reason =
                                Convert.ToString(row["RefundReason"])?.Trim();

                            if (string.IsNullOrWhiteSpace(reason))
                                throw new Exception(
                                    "Please provide a refund reason for every laboratory test.");

                            // Lock the laboratory request and verify ownership/status.
                            string labQuery = @"
                        SELECT
                            LR.Status,
                            COALESCE(
                                LR.SavedTestPrice,
                                LT.TestPrice,
                                0
                            ) AS TestPrice
                        FROM labrequests LR
                        INNER JOIN laboratorytests LT
                            ON LT.TestID = LR.TestID
                        WHERE LR.LabRequestID = @LabRequestID
                          AND LR.BillID = @BillID
                        FOR UPDATE;";

                            decimal testPrice;
                            string status;

                            using (MySqlCommand cmd =
                                new MySqlCommand(
                                    labQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@LabRequestID", labRequestID);

                                cmd.Parameters.AddWithValue("@BillID", billID);

                                using (MySqlDataReader reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                        throw new Exception(
                                            "Laboratory test does not belong to this bill.");

                                    status = Convert.ToString(reader["Status"]);
                                    testPrice = Convert.ToDecimal(reader["TestPrice"]);
                                }
                            }

                            if (string.Equals(
                                status?.Trim(),
                                "Completed",
                                StringComparison.OrdinalIgnoreCase))
                            {
                                throw new Exception(
                                    "Refund is not allowed. This laboratory test has already been completed.");
                            }

                            if (string.Equals(
                                status?.Trim(),
                                "Cancelled",
                                StringComparison.OrdinalIgnoreCase) == false &&
                                string.Equals(
                                    status?.Trim(),
                                    "Ordered",
                                    StringComparison.OrdinalIgnoreCase) == false)
                            {
                                throw new Exception(
                                    "This laboratory test requires supervisor approval before a refund can be processed.");
                            }

                            decimal paidAllocation = Math.Round(
                                (testPrice / billTotal) * totalPaid, 2);

                            // Check previous refunds for this exact lab request.
                            string previousRefundQuery = @"
                        SELECT COALESCE(
                            SUM(SRD.UnitPrice * SRD.QtyReturned), 0
                        )
                        FROM salesreturndetails SRD
                        INNER JOIN salesreturns SR
                            ON SR.SalesReturnID = SRD.ReturnID
                        WHERE SR.BillID = @BillID
                          AND SRD.LabRequestID = @LabRequestID
                          AND SRD.ReturnType = 'Laboratory';";

                            decimal previousRefund;

                            using (MySqlCommand cmd =
                                new MySqlCommand(
                                    previousRefundQuery,
                                    connection,
                                    transaction))
                            {
                                cmd.Parameters.AddWithValue("@BillID", billID);
                                cmd.Parameters.AddWithValue(
                                    "@LabRequestID", labRequestID);

                                previousRefund =
                                    Convert.ToDecimal(cmd.ExecuteScalar());
                            }

                            decimal availableRefund =
                                Math.Max(0, paidAllocation - previousRefund);

                            if (refundAmount > availableRefund)
                            {
                                throw new Exception(
                                    "The requested refund exceeds the remaining paid amount for laboratory test: " +
                                    Convert.ToString(row["SavedMedicineName"]));
                            }

                            totalRefund += refundAmount;
                        }

                        if (selectedCount == 0 || totalRefund <= 0)
                            throw new Exception(
                                "Please select a valid laboratory refund amount.");

                        // Create one return header for the selected lab refunds.
                        string insertHeader = @"
                    INSERT INTO salesreturns
                    (
                        BillID,
                        ReturnDate,
                        TotalRefund,
                        CashierID
                    )
                    VALUES
                    (
                        @BillID,
                        NOW(),
                        @TotalRefund,
                        @CashierID
                    );";

                        using (MySqlCommand cmd =
                            new MySqlCommand(
                                insertHeader, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BillID", billID);
                            cmd.Parameters.AddWithValue("@TotalRefund", totalRefund);
                            cmd.Parameters.AddWithValue("@CashierID", cashierID);

                            cmd.ExecuteNonQuery();
                            returnID = Convert.ToInt32(cmd.LastInsertedId);
                        }

                        // Save laboratory refund details only.
                        foreach (DataRow row in dtLabRefundItems.Rows)
                        {
                            decimal refundAmount =
                                Convert.ToDecimal(row["RefundAmount"]);

                            if (refundAmount <= 0)
                                continue;

                            string reason =
                                Convert.ToString(row["RefundReason"]).Trim();

                            string insertDetail = @"
                        INSERT INTO salesreturndetails
                        (
                            ReturnID,
                            PrescriptionDetailsID,
                            LabRequestID,
                            ReturnType,
                            QtyReturned,
                            UnitPrice,
                            RefundReason
                        )
                        VALUES
                        (
                            @ReturnID,
                            NULL,
                            @LabRequestID,
                            'Laboratory',
                            1,
                            @RefundAmount,
                            @RefundReason
                        );";

                            using (MySqlCommand cmd =
                                new MySqlCommand(
                                    insertDetail, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ReturnID", returnID);
                                cmd.Parameters.AddWithValue(
                                    "@LabRequestID",
                                    Convert.ToInt32(row["LabRequestID"]));
                                cmd.Parameters.AddWithValue(
                                    "@RefundAmount", refundAmount);
                                cmd.Parameters.AddWithValue(
                                    "@RefundReason", reason);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return returnID;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        throw new InvalidOperationException(
                            "Failed to save laboratory refund for BillID: " +
                            billID, ex);
                    }
                }
            }
        }

        public static int SaveMedicineRefund(
            int billID,
            int cashierID,
            DataTable dtMedicineRefundItems)
        {
            if (dtMedicineRefundItems == null ||
                dtMedicineRefundItems.Rows.Count == 0)
                return -1;

            int returnID = -1;

            using (MySqlConnection connection =
                new MySqlConnection(clsDataAccessSettings.ConnectionString))
            {
                connection.Open();

                using (MySqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        // 1. Lock and validate the bill and its paid amount.
                        string billQuery = @"
                    SELECT
                        B.TotalAmount,
                        COALESCE(
                            (
                                SELECT SUM(P.PaymentAmount)
                                FROM payments P
                                WHERE P.BillID = B.BillID
                            ), 0
                        ) AS TotalPaid
                    FROM bills B
                    WHERE B.BillID = @BillID
                      AND LOWER(TRIM(B.PaymentStatus))
                          IN ('paid', 'partial')
                    FOR UPDATE;";

                        decimal billTotal;
                        decimal totalPaid;

                        using (MySqlCommand cmd =
                            new MySqlCommand(
                                billQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BillID", billID);

                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new Exception(
                                        "Bill is not paid or partially paid.");

                                billTotal =
                                    Convert.ToDecimal(reader["TotalAmount"]);

                                totalPaid =
                                    Convert.ToDecimal(reader["TotalPaid"]);
                            }
                        }

                        if (billTotal <= 0 || totalPaid <= 0)
                            throw new Exception(
                                "No paid amount is available for refund.");

                        decimal totalRefund = 0m;
                        int selectedCount = 0;

                        // 2. Validate every selected medicine refund.
                        foreach (DataRow row in dtMedicineRefundItems.Rows)
                        {
                            decimal refundAmount =
                                Convert.ToDecimal(row["RefundAmount"]);

                            if (refundAmount <= 0)
                                continue;

                            selectedCount++;

                            int detailID =
                                Convert.ToInt32(row["PrescriptionDetailsID"]);

                            string reason =
                                Convert.ToString(row["RefundReason"])?.Trim();

                            if (string.IsNullOrWhiteSpace(reason))
                                throw new Exception(
                                    "Please provide a refund reason for every medicine.");

                            // 3. Verify that the medicine belongs to this bill.
                            string medicineQuery = @"
                        SELECT
                            PD.SavedMedicinePrice,
                            PD.Quantity
                        FROM prescriptiondetails PD
                        INNER JOIN prescriptions P
                            ON P.PrescriptionID = PD.PrescriptionID
                        INNER JOIN bills B
                            ON B.VisitID = P.VisitID
                        WHERE B.BillID = @BillID
                          AND PD.PrescriptionDetailID = @DetailID
                        FOR UPDATE;";

                            decimal unitPrice;
                            decimal quantity;

                            using (MySqlCommand cmd =
                                new MySqlCommand(
                                    medicineQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@BillID", billID);
                                cmd.Parameters.AddWithValue("@DetailID", detailID);

                                using (MySqlDataReader reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                        throw new Exception(
                                            "Medicine does not belong to this bill.");

                                    unitPrice =
                                        Convert.ToDecimal(reader["SavedMedicinePrice"]);

                                    quantity =
                                        Convert.ToDecimal(reader["Quantity"]);
                                }
                            }

                            if (unitPrice <= 0 || quantity <= 0)
                                throw new Exception(
                                    "Invalid medicine price or quantity.");

                            // 4. Calculate the medicine's share of the paid amount.
                            decimal lineTotal = unitPrice * quantity;

                            decimal paidAllocation = Math.Round(
                                (lineTotal / billTotal) * totalPaid, 2);

                            // 5. Get previous refunds for this medicine.
                            string previousRefundQuery = @"
                        SELECT COALESCE(
                            SUM(SRD.UnitPrice * SRD.QtyReturned), 0
                        )
                        FROM salesreturndetails SRD
                        INNER JOIN salesreturns SR
                            ON SR.SalesReturnID = SRD.ReturnID
                        WHERE SR.BillID = @BillID
                          AND SRD.PrescriptionDetailsID = @DetailID
                          AND COALESCE(SRD.ReturnType, 'Medicine')
                              = 'Medicine';";

                            decimal previousRefund;

                            using (MySqlCommand cmd =
                                new MySqlCommand(
                                    previousRefundQuery,
                                    connection,
                                    transaction))
                            {
                                cmd.Parameters.AddWithValue("@BillID", billID);
                                cmd.Parameters.AddWithValue("@DetailID", detailID);

                                previousRefund =
                                    Convert.ToDecimal(cmd.ExecuteScalar());
                            }

                            decimal availableRefund =
                                Math.Max(0m, paidAllocation - previousRefund);

                            if (refundAmount > availableRefund)
                            {
                                throw new Exception(
                                    "The requested refund exceeds the remaining paid amount for medicine: " +
                                    Convert.ToString(row["SavedMedicineName"]));
                            }

                            totalRefund += refundAmount;
                        }

                        if (selectedCount == 0 || totalRefund <= 0)
                            throw new Exception(
                                "Please enter a valid medicine refund amount.");

                        // 6. Insert the refund master record.
                        string insertHeader = @"
                    INSERT INTO salesreturns
                    (
                        BillID,
                        ReturnDate,
                        TotalRefund,
                        CashierID
                    )
                    VALUES
                    (
                        @BillID,
                        NOW(),
                        @TotalRefund,
                        @CashierID
                    );";

                        using (MySqlCommand cmd =
                            new MySqlCommand(
                                insertHeader, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BillID", billID);
                            cmd.Parameters.AddWithValue("@TotalRefund", totalRefund);
                            cmd.Parameters.AddWithValue("@CashierID", cashierID);

                            cmd.ExecuteNonQuery();

                            returnID = Convert.ToInt32(cmd.LastInsertedId);
                        }

                        // 7. Insert amount-based medicine refund details.
                        // No inventory or stock update is performed here.
                        foreach (DataRow row in dtMedicineRefundItems.Rows)
                        {
                            decimal refundAmount =
                                Convert.ToDecimal(row["RefundAmount"]);

                            if (refundAmount <= 0)
                                continue;

                            string reason =
                                Convert.ToString(row["RefundReason"])?.Trim();

                            string insertDetail = @"
                        INSERT INTO salesreturndetails
                        (
                            ReturnID,
                            PrescriptionDetailsID,
                            LabRequestID,
                            ReturnType,
                            QtyReturned,
                            UnitPrice,
                            RefundReason
                        )
                        VALUES
                        (
                            @ReturnID,
                            @DetailID,
                            NULL,
                            'Medicine',
                            1,
                            @RefundAmount,
                            @RefundReason
                        );";

                            using (MySqlCommand cmd =
                                new MySqlCommand(
                                    insertDetail, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@ReturnID", returnID);
                                cmd.Parameters.AddWithValue(
                                    "@DetailID",
                                    Convert.ToInt32(row["PrescriptionDetailsID"]));
                                cmd.Parameters.AddWithValue(
                                    "@RefundAmount", refundAmount);
                                cmd.Parameters.AddWithValue(
                                    "@RefundReason", reason);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                        return returnID;
                    }
                    catch (Exception ex)
                    {
                        transaction.Rollback();

                        throw new InvalidOperationException(
                            "Failed to save medicine refund for BillID: " +
                            billID, ex);
                    }
                }
            }
        }

    }
}