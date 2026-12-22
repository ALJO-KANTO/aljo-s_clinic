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
        ), 0
    ) AS QtyReturnedBefore,

    PD.SavedMedicinePrice AS UnitPrice,

    CAST(0 AS DECIMAL(10,2)) AS TaxRate,

    P.PrescriptionStatus,

    ROUND(
        (
            (PD.Quantity * PD.SavedMedicinePrice)
            / NULLIF(VBS.Subtotal + VBS.TotalDiscount, 0)
        ) * COALESCE(PY.TotalPaid, 0),
        2
    ) AS PaidAllocation,

    GREATEST(
        0,
        ROUND(
            (
                (
                    (PD.Quantity * PD.SavedMedicinePrice)
                    / NULLIF(VBS.Subtotal + VBS.TotalDiscount, 0)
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
                ), 0
            ),
            2
        )
    ) AS MaxRefundable

FROM bills B

INNER JOIN view_billsummaries VBS
    ON VBS.BillID = B.BillID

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
                    / NULLIF(VBS.Subtotal + VBS.TotalDiscount, 0)
                ) * COALESCE(PY.TotalPaid, 0),
                2
            ) AS PaidAllocation,

            GREATEST(
                0,
                ROUND(
                    (
                        (
                            COALESCE(LR.SavedTestPrice, LT.TestPrice, 0)
                            / NULLIF(VBS.Subtotal + VBS.TotalDiscount, 0)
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

INNER JOIN view_billsummaries VBS
    ON VBS.BillID = B.BillID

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
                        // 1. Lock and validate the bill.
                        string billQuery = @"
    SELECT
        VBS.Subtotal + VBS.TotalDiscount AS OriginalBillTotal,
        COALESCE(
            (
                SELECT SUM(P.PaymentAmount)
                FROM payments P
                WHERE P.BillID = B.BillID
            ), 0
        ) AS TotalPaid
    FROM bills B
    INNER JOIN view_billsummaries VBS
        ON VBS.BillID = B.BillID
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
      Convert.ToDecimal(reader["OriginalBillTotal"]);

                                totalPaid =
                                    Convert.ToDecimal(reader["TotalPaid"]);
                            }
                        }

                        if (billTotal <= 0 || totalPaid <= 0)
                            throw new Exception(
                                "No paid amount is available for refund.");

                        decimal totalRefund = 0m;
                        int selectedCount = 0;

                        // Prevent duplicate laboratory requests in one refund.
                        var processedLabRequestIDs =
                            new System.Collections.Generic.HashSet<int>();

                        // 2. Validate every selected laboratory refund.
                        foreach (DataRow row in dtLabRefundItems.Rows)
                        {
                            if (!dtLabRefundItems.Columns.Contains("RefundAmount"))
                                throw new Exception(
                                    "RefundAmount column is missing.");

                            decimal refundAmount =
                                Convert.ToDecimal(row["RefundAmount"]);

                            if (refundAmount < 0m)
                                throw new Exception(
                                    "Laboratory refund amount cannot be negative.");

                            if (refundAmount == 0m)
                                continue;

                            selectedCount++;

                            int labRequestID =
                                Convert.ToInt32(row["LabRequestID"]);

                            if (!processedLabRequestIDs.Add(labRequestID))
                                throw new Exception(
                                    "The same laboratory test cannot be selected more than once.");

                            string reason =
                                Convert.ToString(row["RefundReason"])?.Trim();

                            if (string.IsNullOrWhiteSpace(reason))
                                throw new Exception(
                                    "Please provide a refund reason for every laboratory test.");

                            // 3. Lock the laboratory request and verify ownership/status.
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

                                    status =
                                        Convert.ToString(reader["Status"]);

                                    testPrice =
                                        Convert.ToDecimal(reader["TestPrice"]);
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

                            if (!string.Equals(
                                    status?.Trim(),
                                    "Cancelled",
                                    StringComparison.OrdinalIgnoreCase) &&
                                !string.Equals(
                                    status?.Trim(),
                                    "Ordered",
                                    StringComparison.OrdinalIgnoreCase))
                            {
                                throw new Exception(
                                    "This laboratory test requires supervisor approval before a refund can be processed.");
                            }

                            if (testPrice <= 0m)
                                throw new Exception(
                                    "Invalid laboratory test price.");

                            decimal paidAllocation = Math.Round(
                                (testPrice / billTotal) * totalPaid, 2);

                            // 4. Check previous refunds for this exact lab request.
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

                            // One-time refund validation.
                            if (previousRefund > 0m)
                            {
                                throw new Exception(
                                    "This laboratory test has already been refunded. " +
                                    "A second refund is not allowed.");
                            }

                            // 5. Validate the requested refund amount.
                            decimal availableRefund =
                                Math.Max(0m, paidAllocation - previousRefund);

                            if (refundAmount > availableRefund)
                            {
                                throw new Exception(
                                    "The requested refund exceeds the remaining paid amount for laboratory test: " +
                                    Convert.ToString(row["SavedMedicineName"]));
                            }

                            totalRefund += refundAmount;
                        }

                        if (selectedCount == 0 || totalRefund <= 0m)
                            throw new Exception(
                                "Please select a valid laboratory refund amount.");

                        // 6. Create one return header for selected lab refunds.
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

                        // 7. Save laboratory refund details only.
                        foreach (DataRow row in dtLabRefundItems.Rows)
                        {
                            decimal refundAmount =
                                Convert.ToDecimal(row["RefundAmount"]);

                            if (refundAmount <= 0m)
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
                        (VBS.Subtotal + VBS.TotalDiscount)
                            AS OriginalBillTotal,
                        COALESCE(
                            (
                                SELECT SUM(P.PaymentAmount)
                                FROM payments P
                                WHERE P.BillID = B.BillID
                            ), 0
                        ) AS TotalPaid
                    FROM bills B
                    INNER JOIN view_billsummaries VBS
                        ON VBS.BillID = B.BillID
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
                                    Convert.ToDecimal(reader["OriginalBillTotal"]);

                                totalPaid =
                                    Convert.ToDecimal(reader["TotalPaid"]);
                            }
                        }

                        if (billTotal <= 0 || totalPaid <= 0)
                            throw new Exception(
                                "No paid amount is available for refund.");

                        decimal totalRefund = 0m;
                        int selectedCount = 0;

                        var processedMedicineIDs =
                            new System.Collections.Generic.HashSet<int>();

                        // 2. Validate every selected medicine refund.
                        foreach (DataRow row in dtMedicineRefundItems.Rows)
                        {
                            decimal refundAmount =
                                Convert.ToDecimal(row["RefundAmount"]);

                            if (refundAmount < 0)
                                throw new Exception(
                                    "Refund amount cannot be negative.");

                            if (refundAmount == 0)
                                continue;

                            selectedCount++;

                            int detailID =
                                Convert.ToInt32(row["PrescriptionDetailsID"]);

                            if (!processedMedicineIDs.Add(detailID))
                                throw new Exception(
                                    "The same medicine cannot be selected more than once.");

                            string reason =
                                Convert.ToString(row["RefundReason"])?.Trim();

                            if (string.IsNullOrWhiteSpace(reason))
                                throw new Exception(
                                    "Please provide a refund reason for every medicine.");

                            // 3. Verify medicine belongs to this bill.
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

                            // 4. Calculate the medicine's proportional paid amount.
                            decimal lineTotal = unitPrice * quantity;

                            decimal paidAllocation = Math.Round(
                                (lineTotal / billTotal) * totalPaid, 2);

                            // 5. Check previous refunds for this medicine.
                            string previousRefundQuery = @"
                        SELECT COALESCE(
                            SUM(SRD.UnitPrice * SRD.QtyReturned), 0
                        )
                        FROM salesreturndetails SRD
                        INNER JOIN salesreturns SR
                            ON SR.SalesReturnID = SRD.ReturnID
                        WHERE SR.BillID = @BillID
                          AND SRD.PrescriptionDetailsID = @DetailID;";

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

                            // One-time refund validation.
                            if (previousRefund > 0m)
                            {
                                throw new Exception(
                                    "This medicine has already been refunded. " +
                                    "A second refund is not allowed: " +
                                    Convert.ToString(row["SavedMedicineName"]));
                            }

                            // 6. Validate requested refund amount.
                            decimal availableRefund =
                                Math.Max(0m, paidAllocation - previousRefund);

                            if (refundAmount > availableRefund)
                            {
                                throw new Exception(
                                    "The requested refund exceeds the remaining " +
                                    "paid amount for medicine: " +
                                    Convert.ToString(row["SavedMedicineName"]));
                            }

                            totalRefund += refundAmount;
                        }

                        if (selectedCount == 0 || totalRefund <= 0)
                            throw new Exception(
                                "Please enter a valid medicine refund amount.");

                        // 7. Insert refund master record.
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

                        // 8. Insert medicine refund details.
                        foreach (DataRow row in dtMedicineRefundItems.Rows)
                        {
                            decimal refundAmount =
                                Convert.ToDecimal(row["RefundAmount"]);

                            if (refundAmount <= 0)
                                continue;

                            string insertDetail = @"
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
                            1,
                            @RefundAmount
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
        public static DataTable GetXRayRefundDetails(int billID)
        {
            DataTable dt = new DataTable();

            string query = @"
        SELECT
            'XRay' AS ItemType,
            XR.XRayRequestID,
            CAST(NULL AS SIGNED) AS LabRequestID,
            CAST(NULL AS SIGNED) AS PrescriptionDetailsID,
            CAST(NULL AS SIGNED) AS MedicineID,

            XT.TestName AS SavedMedicineName,

            1 AS QtyBought,

            CASE
                WHEN EXISTS
                (
                    SELECT 1
                    FROM salesreturndetails SRD
                    INNER JOIN salesreturns SR
                        ON SR.SalesReturnID = SRD.ReturnID
                    WHERE SRD.XRayRequestID = XR.XRayRequestID
                      AND SR.BillID = B.BillID
                      AND SRD.ReturnType = 'XRay'
                )
                THEN 1
                ELSE 0
            END AS QtyReturnedBefore,

            COALESCE(
                XR.SavedTestPrice,
                XT.TestPrice,
                0
            ) AS UnitPrice,

            CAST(0 AS DECIMAL(10,2)) AS TaxRate,

            XR.Status AS PrescriptionStatus,

            ROUND(
                (
                    COALESCE(XR.SavedTestPrice, XT.TestPrice, 0)
                    / NULLIF(VBS.Subtotal + VBS.TotalDiscount, 0)
                ) * COALESCE(PY.TotalPaid, 0),
                2
            ) AS PaidAllocation,

            GREATEST(
                0,
                ROUND(
                    (
                        (
                            COALESCE(XR.SavedTestPrice, XT.TestPrice, 0)
                            / NULLIF(VBS.Subtotal + VBS.TotalDiscount, 0)
                        ) * COALESCE(PY.TotalPaid, 0)
                    )
                    -
                    COALESCE(
                        (
                            SELECT SUM(SRD.UnitPrice * SRD.QtyReturned)
                            FROM salesreturndetails SRD
                            INNER JOIN salesreturns SR
                                ON SR.SalesReturnID = SRD.ReturnID
                            WHERE SRD.XRayRequestID = XR.XRayRequestID
                              AND SR.BillID = B.BillID
                              AND SRD.ReturnType = 'XRay'
                        ),
                        0
                    ),
                    2
                )
            ) AS MaxRefundable

        FROM xrayrequests XR

        INNER JOIN xraytests XT
            ON XT.XRayTestID = XR.XRayTestID

        INNER JOIN bills B
            ON B.BillID = XR.BillID

        INNER JOIN view_billsummaries VBS
            ON VBS.BillID = B.BillID

        LEFT JOIN
        (
            SELECT BillID, SUM(PaymentAmount) AS TotalPaid
            FROM payments
            GROUP BY BillID
        ) PY
            ON PY.BillID = B.BillID

        WHERE XR.BillID = @BillID

        ORDER BY XR.XRayRequestID;";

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
        public static int SaveXRayRefund(
    int billID,
    int cashierID,
    DataTable dtXRayRefundItems)
        {
            if (dtXRayRefundItems == null ||
                dtXRayRefundItems.Rows.Count == 0)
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
                        // 1. Validate the bill and payment.
                        string billQuery = @"
                    SELECT
                        VBS.Subtotal + VBS.TotalDiscount AS OriginalBillTotal,
                        COALESCE(
                            (
                                SELECT SUM(P.PaymentAmount)
                                FROM payments P
                                WHERE P.BillID = B.BillID
                            ), 0
                        ) AS TotalPaid
                    FROM bills B
                    INNER JOIN view_billsummaries VBS
                        ON VBS.BillID = B.BillID
                    WHERE B.BillID = @BillID
                      AND LOWER(TRIM(B.PaymentStatus))
                          IN ('paid', 'partial')
                    FOR UPDATE;";

                        decimal billTotal;
                        decimal totalPaid;

                        using (MySqlCommand cmd =
                            new MySqlCommand(billQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BillID", billID);

                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new Exception(
                                        "Bill is not paid or partially paid.");

                                billTotal =
                                    Convert.ToDecimal(reader["OriginalBillTotal"]);

                                totalPaid =
                                    Convert.ToDecimal(reader["TotalPaid"]);
                            }
                        }

                        if (billTotal <= 0 || totalPaid <= 0)
                            throw new Exception(
                                "No paid amount is available for refund.");

                        decimal totalRefund = 0m;
                        int selectedCount = 0;

                        var processedIDs =
                            new System.Collections.Generic.HashSet<int>();

                        // 2. Validate selected X-Ray requests.
                        foreach (DataRow row in dtXRayRefundItems.Rows)
                        {
                            decimal refundAmount =
                                Convert.ToDecimal(row["RefundAmount"]);

                            if (refundAmount < 0)
                                throw new Exception(
                                    "X-Ray refund amount cannot be negative.");

                            if (refundAmount == 0)
                                continue;

                            selectedCount++;

                            int xrayRequestID =
                                Convert.ToInt32(row["XRayRequestID"]);

                            if (!processedIDs.Add(xrayRequestID))
                                throw new Exception(
                                    "The same X-Ray request cannot be selected more than once.");

                            string reason =
                                Convert.ToString(row["RefundReason"])?.Trim();

                            if (string.IsNullOrWhiteSpace(reason))
                                throw new Exception(
                                    "Please provide a refund reason for every X-Ray test.");

                            // 3. Lock the request and verify it is unperformed.
                            string requestQuery = @"
                        SELECT
                            XR.Status,
                            XR.ResultedAt,
                            XR.Findings,
                            XR.Impression,
                            COALESCE(
                                XR.SavedTestPrice,
                                XT.TestPrice,
                                0
                            ) AS TestPrice
                        FROM xrayrequests XR
                        INNER JOIN xraytests XT
                            ON XT.XRayTestID = XR.XRayTestID
                        WHERE XR.XRayRequestID = @XRayRequestID
                          AND XR.BillID = @BillID
                        FOR UPDATE;";

                            string status;
                            object resultedAt;
                            string findings;
                            string impression;
                            decimal testPrice;

                            using (MySqlCommand cmd =
                                new MySqlCommand(
                                    requestQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@XRayRequestID", xrayRequestID);

                                cmd.Parameters.AddWithValue("@BillID", billID);

                                using (MySqlDataReader reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                        throw new Exception(
                                            "X-Ray request does not belong to this bill.");

                                    status = Convert.ToString(reader["Status"]);
                                    resultedAt = reader["ResultedAt"];
                                    findings = Convert.ToString(reader["Findings"]);
                                    impression = Convert.ToString(reader["Impression"]);
                                    testPrice = Convert.ToDecimal(reader["TestPrice"]);
                                }
                            }

                            bool hasResult =
                                resultedAt != DBNull.Value ||
                                !string.IsNullOrWhiteSpace(findings) ||
                                !string.IsNullOrWhiteSpace(impression);

                            bool completedStatus =
                                string.Equals(status?.Trim(), "Completed",
                                    StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(status?.Trim(), "Performed",
                                    StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(status?.Trim(), "Reported",
                                    StringComparison.OrdinalIgnoreCase);

                            if (hasResult || completedStatus)
                            {
                                throw new Exception(
                                    "Refund is not allowed. This X-Ray test has already been performed.");
                            }

                            if (testPrice <= 0)
                                throw new Exception("Invalid X-Ray test price.");

                            // 4. Check previous refunds for this request.
                            string previousRefundQuery = @"
                        SELECT COALESCE(
                            SUM(SRD.UnitPrice * SRD.QtyReturned), 0
                        )
                        FROM salesreturndetails SRD
                        INNER JOIN salesreturns SR
                            ON SR.SalesReturnID = SRD.ReturnID
                        WHERE SR.BillID = @BillID
                          AND SRD.XRayRequestID = @XRayRequestID
                          AND SRD.ReturnType = 'XRay';";

                            decimal previousRefund;

                            using (MySqlCommand cmd =
                                new MySqlCommand(
                                    previousRefundQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@BillID", billID);
                                cmd.Parameters.AddWithValue(
                                    "@XRayRequestID", xrayRequestID);

                                previousRefund =
                                    Convert.ToDecimal(cmd.ExecuteScalar());
                            }

                            if (previousRefund > 0)
                                throw new Exception(
                                    "This X-Ray test has already been refunded.");

                            decimal paidAllocation = Math.Round(
                                (testPrice / billTotal) * totalPaid, 2);

                            decimal availableRefund =
                                Math.Max(0m, paidAllocation - previousRefund);

                            if (refundAmount > availableRefund)
                                throw new Exception(
                                    "The requested refund exceeds the available paid amount for X-Ray test: " +
                                    Convert.ToString(row["SavedMedicineName"]));

                            totalRefund += refundAmount;
                        }

                        if (selectedCount == 0 || totalRefund <= 0)
                            throw new Exception(
                                "Please select a valid X-Ray refund amount.");

                        // 5. Insert refund header.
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

                        // 6. Insert X-Ray refund details.
                        foreach (DataRow row in dtXRayRefundItems.Rows)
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
                            XRayRequestID,
                            ReturnType,
                            QtyReturned,
                            UnitPrice,
                            RefundReason
                        )
                        VALUES
                        (
                            @ReturnID,
                            NULL,
                            NULL,
                            @XRayRequestID,
                            'XRay',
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
                                    "@XRayRequestID",
                                    Convert.ToInt32(row["XRayRequestID"]));
                                cmd.Parameters.AddWithValue(
                                    "@RefundAmount", refundAmount);
                                cmd.Parameters.AddWithValue("@RefundReason", reason);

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
                            "Failed to save X-Ray refund for BillID: " + billID,
                            ex);
                    }
                }
            }
        }

    }
}