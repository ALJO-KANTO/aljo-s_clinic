using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using MySql.Data.MySqlClient;
namespace Clinic_DataAccess
{
    // Central integration contract. Do not implement using lab bill methods.
    public interface IRadiologyBillingGateway
    {
        IDictionary<int, RadiologyBill> GetBills(int[] requestIds);
        int GetOrCreateBill(int requestId, decimal quotedPrice, int userId);
        DataTable GetPaymentHistory(int billId);
        // Production implementations must use the existing clinic payment service.
        void RecordPayment(int billId, decimal amount, string method, string reference, int userId, string operationId);
    }
    public sealed class RadiologyBill
    {
        public int BillID { get; set; }
        public decimal Total { get; set; }
        public decimal Paid { get; set; }
        public decimal Balance { get { return Total - Paid; } }
        public string Status { get; set; } // Unpaid, Partial, Paid, Cancelled
        public bool PaidToday { get; set; }
    }
    public static class RadiologyDatabase
    {
        // Run once during administrator database upgrade, after base tables exist.
        public static void InitializeRadiologyBilling()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine(
                    "Radiology initialization started.");

                InitializeRadiologyDatabase();

                System.Diagnostics.Debug.WriteLine(
                    "Radiology tables initialized.");

                UpdateRadiologyBillingViews();

                System.Diagnostics.Debug.WriteLine(
                    "Radiology billing views initialized successfully.");
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(
                    "Radiology database initialization failed: "
                    + ex.Message, ex);
            }
        }
        private static IRadiologyBillingGateway gateway;
        private static Func<int> actor;
        private static Func<bool> canBill, canPay;
        public static bool BillingConfigured { get { return gateway != null; } }
        public static bool CanBill { get { return gateway != null && canBill != null && canBill(); } }
        public static bool CanPay { get { return gateway != null && canPay != null && canPay(); } }
        public static bool IsSandbox { get { return gateway is RadiologySandboxBilling; } }
        public static void ConfigureBilling(IRadiologyBillingGateway service, Func<int> userId, Func<bool> billingPermission, Func<bool> paymentPermission)
        {
            if (service == null || userId == null || billingPermission == null || paymentPermission == null) throw new ArgumentNullException();
            gateway = service; actor = userId; canBill = billingPermission; canPay = paymentPermission;
        }
        private static int Actor(bool payment)
        {
            if (!(payment ? CanPay : CanBill)) throw new InvalidOperationException("Billing permission is required.");
            int id = actor(); if (id <= 0) throw new InvalidOperationException("A valid logged-in user is required."); return id;
        }
        // =====================================================
        // INITIALIZE RADIOLOGY DATABASE
        // =====================================================

        public static void InitializeRadiologyDatabase()
        {
            using (var connection = ClinicDatabase.GetConnection())
            {
                connection.Open();

                const string lockName = "clinic.radiology.schema";



                using (var lockCommand = new MySqlCommand(
                    "SELECT GET_LOCK(@name, 30);", connection))
                {
                    lockCommand.Parameters.AddWithValue(
                        "@name", lockName);

                    if (Convert.ToInt32(
                        lockCommand.ExecuteScalar()) != 1)
                    {
                        throw new InvalidOperationException(
                            "Unable to initialize radiology database.");
                    }
                }

                try
                {
                    // =========================================
                    // ADD BILL ID
                    // =========================================

                    if (!ColumnExists(
                        connection, "xrayrequests", "BillID"))
                    {
                        ExecuteSchemaQuery(connection, @"
                    ALTER TABLE xrayrequests
                    ADD COLUMN BillID INT NULL;
                ");
                    }

                    // =========================================
                    // ADD SAVED TEST PRICE
                    // =========================================

                    if (!ColumnExists(
                        connection,
                        "xrayrequests",
                        "SavedTestPrice"))
                    {
                        ExecuteSchemaQuery(connection, @"
                    ALTER TABLE xrayrequests
                    ADD COLUMN SavedTestPrice
                    DECIMAL(12,2) NULL;
                ");
                    }

                    // =========================================
                    // ADD UNIQUE INDEX
                    // =========================================

                    if (!IndexExists(
                        connection,
                        "xrayrequests",
                        "UQ_XRayRequests_BillID"))
                    {
                        ExecuteSchemaQuery(connection, @"
                    ALTER TABLE xrayrequests
                    ADD UNIQUE KEY
                    UQ_XRayRequests_BillID (BillID);
                ");
                    }

                    // =========================================
                    // ADD FOREIGN KEY
                    // =========================================

                    if (!ForeignKeyExists(
                        connection,
                        "xrayrequests",
                        "FK_XRayRequests_Bill"))
                    {
                        ExecuteSchemaQuery(connection, @"
                    ALTER TABLE xrayrequests
                    ADD CONSTRAINT FK_XRayRequests_Bill
                    FOREIGN KEY (BillID)
                    REFERENCES bills (BillID)
                    ON DELETE RESTRICT
                    ON UPDATE RESTRICT;
                ");
                    }
                }
                finally
                {
                    using (var releaseCommand = new MySqlCommand(
                        "SELECT RELEASE_LOCK(@name);",
                        connection))
                    {
                        releaseCommand.Parameters.AddWithValue(
                            "@name", lockName);

                        releaseCommand.ExecuteScalar();
                    }
                }
            }
        }
        // =====================================================
        // DATABASE SCHEMA HELPERS
        // =====================================================

        private static bool ColumnExists(
            MySqlConnection connection,
            string tableName,
            string columnName)
        {
            const string query = @"
        SELECT COUNT(*)
        FROM INFORMATION_SCHEMA.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = @TableName
          AND COLUMN_NAME = @ColumnName;";

            using (var cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue(
                    "@TableName", tableName);

                cmd.Parameters.AddWithValue(
                    "@ColumnName", columnName);

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private static bool IndexExists(
            MySqlConnection connection,
            string tableName,
            string indexName)
        {
            const string query = @"
        SELECT COUNT(*)
        FROM INFORMATION_SCHEMA.STATISTICS
        WHERE TABLE_SCHEMA = DATABASE()
          AND TABLE_NAME = @TableName
          AND INDEX_NAME = @IndexName;";

            using (var cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue(
                    "@TableName", tableName);

                cmd.Parameters.AddWithValue(
                    "@IndexName", indexName);

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private static bool ForeignKeyExists(
            MySqlConnection connection,
            string tableName,
            string constraintName)
        {
            const string query = @"
        SELECT COUNT(*)
        FROM INFORMATION_SCHEMA.TABLE_CONSTRAINTS
        WHERE CONSTRAINT_SCHEMA = DATABASE()
          AND TABLE_NAME = @TableName
          AND CONSTRAINT_NAME = @ConstraintName
          AND CONSTRAINT_TYPE = 'FOREIGN KEY';";

            using (var cmd = new MySqlCommand(query, connection))
            {
                cmd.Parameters.AddWithValue(
                    "@TableName", tableName);

                cmd.Parameters.AddWithValue(
                    "@ConstraintName", constraintName);

                return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
            }
        }

        private static void ExecuteSchemaQuery(
            MySqlConnection connection,
            string query)
        {
            using (var cmd = new MySqlCommand(query, connection))
            {
                cmd.CommandTimeout = 120;

                cmd.ExecuteNonQuery();
            }
        }
        public static void UpdateRadiologyBillingViews()
        {
            using (var connection = ClinicDatabase.GetConnection())
            {
                connection.Open();

                string currentStep = "";

                try
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Server: " + connection.DataSource);

                    System.Diagnostics.Debug.WriteLine(
                        "Database: " + connection.Database);

                    currentStep = "view_main_visit_bill";
                    CreateMainVisitBillView(connection);

                    System.Diagnostics.Debug.WriteLine(
                        currentStep + " created successfully.");

                    currentStep = "view_billitems";
                    UpdateBillItemsView(connection);

                    System.Diagnostics.Debug.WriteLine(
                        currentStep + " created successfully.");

                    currentStep = "view_billsummaries";
                    UpdateBillSummariesView(connection);

                    System.Diagnostics.Debug.WriteLine(
                        currentStep + " created successfully.");
                }
                catch (Exception ex)
                {
                    throw new InvalidOperationException(
                        "Failed to create view: " + currentStep
                        + Environment.NewLine
                        + ex.Message, ex);
                }
            }
        }
        private static void UpdateBillItemsView(
    MySqlConnection connection)
        {
            const string query = @"

    CREATE OR REPLACE
    SQL SECURITY INVOKER
    VIEW view_billitems AS

    /* MEDICINES */

    SELECT
        pr.BillID,

        CONVERT('Medicine' USING utf8mb4)
            COLLATE utf8mb4_unicode_ci AS ItemType,

        CONVERT(pd.SavedMedicineName USING utf8mb4)
            COLLATE utf8mb4_unicode_ci AS ItemName,

        pd.DispensedQuantity AS Quantity,
        pd.SavedMedicinePrice AS Price,

        pd.SavedMedicinePrice *
        pd.DispensedQuantity AS Total

    FROM prescriptiondetails pd

    INNER JOIN prescriptions pr
        ON pr.PrescriptionID = pd.PrescriptionID

    WHERE pr.BillID IS NOT NULL
      AND pd.IsDispensed = 1
      AND pd.DispensedQuantity > 0

    UNION ALL

    /* SERVICES */

    SELECT
        mb.MainBillID AS BillID,

        CONVERT('Service' USING utf8mb4)
            COLLATE utf8mb4_unicode_ci,

        CONVERT(s.ServiceName USING utf8mb4)
            COLLATE utf8mb4_unicode_ci,

        vs.Quantity,
        vs.SavedServicePrice,
        vs.SavedServicePrice * vs.Quantity

    FROM visitservices vs

    INNER JOIN services s
        ON s.ServiceID = vs.ServiceID

    INNER JOIN view_main_visit_bill mb
        ON mb.VisitID = vs.VisitID

    UNION ALL

    /* APPOINTMENT FEES */

    SELECT
        mb.MainBillID AS BillID,

        CONVERT('Appointment' USING utf8mb4)
            COLLATE utf8mb4_unicode_ci,

        CONVERT('Appointment Fees' USING utf8mb4)
            COLLATE utf8mb4_unicode_ci,

        1,
        a.AppointmentFees,
        a.AppointmentFees

    FROM appointments a

    INNER JOIN visits v
        ON v.AppointmentID = a.AppointmentID

    INNER JOIN view_main_visit_bill mb
        ON mb.VisitID = v.VisitID

    WHERE a.AppointmentFees > 0

    UNION ALL

    /* LABORATORY */

    SELECT
        lr.BillID,

        CONVERT('Laboratory' USING utf8mb4)
            COLLATE utf8mb4_unicode_ci,

        CONVERT(lt.TestName USING utf8mb4)
            COLLATE utf8mb4_unicode_ci,

        1,

        COALESCE(
            lr.SavedTestPrice,
            lt.TestPrice,
            0
        ),

        COALESCE(
            lr.SavedTestPrice,
            lt.TestPrice,
            0
        )

    FROM labrequests lr

    INNER JOIN laboratorytests lt
        ON lt.TestID = lr.TestID

    WHERE lr.BillID IS NOT NULL
      AND lr.Status <> 'Cancelled'

    UNION ALL

    /* RADIOLOGY */

    SELECT
        xr.BillID,

        CONVERT('Radiology' USING utf8mb4)
            COLLATE utf8mb4_unicode_ci,

        CONVERT(xt.TestName USING utf8mb4)
            COLLATE utf8mb4_unicode_ci,

        1,
        xr.SavedTestPrice,
        xr.SavedTestPrice

    FROM xrayrequests xr

    INNER JOIN xraytests xt
        ON xt.XRayTestID = xr.XRayTestID

    WHERE xr.BillID IS NOT NULL
      AND xr.SavedTestPrice IS NOT NULL
      AND xr.Status <> 'Cancelled';
    ";

            ExecuteSchemaQuery(connection, query);
        }
        private static void UpdateBillSummariesView(
    MySqlConnection connection)
        {
            const string query = @"

    CREATE OR REPLACE
    SQL SECURITY INVOKER
    VIEW view_billsummaries AS

    SELECT

        CONCAT(
            'INV-',
            YEAR(b.BillDate),
            '-',
            LPAD(b.BillID,
                 GREATEST(4, CHAR_LENGTH(b.BillID)),
                 '0')
        ) AS BillNumber,

        b.BillID,

        COALESCE(
            p.FullName,
            lp.FullName,
            bp.FullName,
            'Pharmacy Sale'
        ) AS PatientName,

        CASE
            WHEN COALESCE(xr.XRayCount, 0) > 0
                THEN CONCAT(xr.XRayCount, ' X-Ray Tests')

            WHEN COALESCE(l.LabCount, 0) > 0
                THEN CONCAT(l.LabCount, ' Lab Tests')

            WHEN b.VisitID IS NULL
                THEN CONCAT(
                    COALESCE(m.PrescriptionCount, 0),
                    ' Pharmacy Sale'
                )

            ELSE CONCAT(
                COALESCE(s.ServiceCount, 0),
                ' Servs, ',
                COALESCE(m.PrescriptionCount, 0),
                ' Presc'
            )

        END AS ItemsTotal,

        COALESCE(a.AppointmentFees, 0)
            AS AppointmentFees,

        COALESCE(m.TotalMedicinesOnly, 0)
            AS MedicinesTotal,

        (
            COALESCE(s.TotalServicesOnly, 0)
            + COALESCE(xr.TotalRadiology, 0)
        ) AS ServicesTotal,

        (
            COALESCE(s.ServiceDiscount, 0)
            + COALESCE(m.MedsDiscount, 0)
        ) AS TotalDiscount,

        COALESCE(m.TotalTax, 0)
            AS TotalTax,

        (
            COALESCE(a.AppointmentFees, 0)
            + COALESCE(m.TotalMedicinesNet, 0)
            + COALESCE(s.TotalServicesNet, 0)
            + COALESCE(l.TotalLaboratory, 0)
            + COALESCE(xr.TotalRadiology, 0)
        ) AS Subtotal,

        COALESCE(pay.TotalPaid, 0)
            AS PaymentAmount,

        GREATEST(
            COALESCE(a.AppointmentFees, 0)
            + COALESCE(m.TotalMedicinesNet, 0)
            + COALESCE(s.TotalServicesNet, 0)
            + COALESCE(l.TotalLaboratory, 0)
            + COALESCE(xr.TotalRadiology, 0)
            - COALESCE(pay.TotalPaid, 0),
            0
        ) AS BalanceDue

    FROM bills b

    LEFT JOIN visits v
        ON v.VisitID = b.VisitID

    LEFT JOIN view_main_visit_bill mb
        ON mb.VisitID = b.VisitID

    LEFT JOIN appointments a
        ON a.AppointmentID = v.AppointmentID
       AND b.BillID = mb.MainBillID

    LEFT JOIN patients pa
        ON pa.PatientID = v.PatientID

    LEFT JOIN persons p
        ON p.PersonID = pa.PersonID

    LEFT JOIN patients bpa
        ON bpa.PatientID = b.PatientID

    LEFT JOIN persons bp
        ON bp.PersonID = bpa.PersonID

    /* LABORATORY PATIENT */

    LEFT JOIN
    (
        SELECT
            BillID,
            MIN(PatientID) AS PatientID
        FROM labrequests
        WHERE BillID IS NOT NULL
          AND PatientID IS NOT NULL
        GROUP BY BillID
        HAVING COUNT(DISTINCT PatientID) = 1

    ) labpatient
        ON labpatient.BillID = b.BillID

    LEFT JOIN patients lpa
        ON lpa.PatientID = labpatient.PatientID

    LEFT JOIN persons lp
        ON lp.PersonID = lpa.PersonID

    /* PAYMENTS */

    LEFT JOIN
    (
        SELECT
            BillID,
            SUM(PaymentAmount) AS TotalPaid
        FROM payments
        GROUP BY BillID

    ) pay ON pay.BillID = b.BillID

    /* VISIT SERVICES */

    LEFT JOIN
    (
        SELECT
            VisitID,
            COUNT(*) AS ServiceCount,

            SUM(SavedServicePrice * Quantity)
                AS TotalServicesOnly,

            SUM(COALESCE(Discount, 0) * Quantity)
                AS ServiceDiscount,

            SUM(
                (SavedServicePrice -
                 COALESCE(Discount, 0)) * Quantity
            ) AS TotalServicesNet

        FROM visitservices
        GROUP BY VisitID

    ) s ON s.VisitID = b.VisitID
       AND b.BillID = mb.MainBillID

    /* PRESCRIPTIONS */

    LEFT JOIN
    (
        SELECT

            pr.BillID,

            COUNT(DISTINCT pr.PrescriptionID)
                AS PrescriptionCount,

            SUM(
                CASE
                    WHEN pd.IsDispensed = 1
                     AND pd.DispensedQuantity > 0
                    THEN pd.SavedMedicinePrice *
                         pd.DispensedQuantity
                    ELSE 0
                END
            ) AS TotalMedicinesOnly,

            SUM(
                CASE
                    WHEN pd.IsDispensed = 1
                     AND pd.DispensedQuantity > 0
                    THEN COALESCE(pd.DiscountAmount, 0) *
                         pd.DispensedQuantity
                    ELSE 0
                END
            ) AS MedsDiscount,

            ROUND(
                SUM(
                    CASE
                        WHEN pd.IsDispensed = 1
                         AND pd.DispensedQuantity > 0
                        THEN
                            (
                                pd.SavedMedicinePrice -
                                COALESCE(pd.DiscountAmount, 0)
                            )
                            * pd.DispensedQuantity
                            * COALESCE(med.TaxRate, 0)
                            / 100.0
                        ELSE 0
                    END
                ),
                2
            ) AS TotalTax,

            SUM(
                CASE
                    WHEN pd.IsDispensed = 1
                     AND pd.DispensedQuantity > 0
                    THEN
                        (
                            pd.SavedMedicinePrice -
                            COALESCE(pd.DiscountAmount, 0)
                        )
                        * pd.DispensedQuantity
                        * (
                            1 +
                            COALESCE(med.TaxRate, 0) / 100.0
                          )
                    ELSE 0
                END
            ) AS TotalMedicinesNet

        FROM prescriptions pr

        INNER JOIN prescriptiondetails pd
            ON pd.PrescriptionID = pr.PrescriptionID

        LEFT JOIN medicines med
            ON med.MedicineID = pd.MedicineID

        WHERE pr.BillID IS NOT NULL

        GROUP BY pr.BillID

    ) m ON m.BillID = b.BillID

    /* LABORATORY TOTAL */

    LEFT JOIN
    (
        SELECT
            lr.BillID,
            COUNT(*) AS LabCount,

            SUM(
                COALESCE(
                    lr.SavedTestPrice,
                    lt.TestPrice,
                    0
                )
            ) AS TotalLaboratory

        FROM labrequests lr

        INNER JOIN laboratorytests lt
            ON lt.TestID = lr.TestID

        WHERE lr.BillID IS NOT NULL
          AND lr.Status <> 'Cancelled'

        GROUP BY lr.BillID

    ) l ON l.BillID = b.BillID

    /* RADIOLOGY TOTAL */

    LEFT JOIN
    (
        SELECT

            BillID,

            COUNT(*) AS XRayCount,

            SUM(SavedTestPrice)
                AS TotalRadiology

        FROM xrayrequests

        WHERE BillID IS NOT NULL
          AND SavedTestPrice IS NOT NULL
          AND Status <> 'Cancelled'

        GROUP BY BillID

    ) xr ON xr.BillID = b.BillID;

    ";

            ExecuteSchemaQuery(connection, query);
        }
        private static void CreateMainVisitBillView(
    MySqlConnection connection)
        {
            const string query = @"
        CREATE OR REPLACE
        SQL SECURITY INVOKER
        VIEW view_main_visit_bill AS

        SELECT
            b.VisitID,
            MIN(b.BillID) AS MainBillID
        FROM bills b

        WHERE b.VisitID IS NOT NULL

          AND NOT EXISTS
          (
              SELECT 1
              FROM labrequests lr
              WHERE lr.BillID = b.BillID
          )

          AND NOT EXISTS
          (
              SELECT 1
              FROM xrayrequests xr
              WHERE xr.BillID = b.BillID
          )

        GROUP BY b.VisitID;
    ";

            ExecuteSchemaQuery(connection, query);
        }
        public static DataTable Tests(bool active = false) { return ClinicDatabase.GetXRayTests(active); }
        public static void SaveTest(int id, string name, decimal price, bool active) { if (string.IsNullOrWhiteSpace(name) || price < 0) throw new ArgumentException("Enter a valid test name and price."); ClinicDatabase.SaveXRayTest(id, name.Trim(), price, active); }
        public static void DeactivateTest(int id) { ClinicDatabase.DeleteXRayTest(id); }
        public static DataTable Visits() { return ClinicDatabase.GetXRayVisits(); }
        public static DataRow Request(int id) { return ClinicDatabase.GetXRayRequest(id); }
        // =====================================================
        // CREATE RADIOLOGY REQUEST
        // =====================================================

        public static void CreateRequest(
            int visit, int test, string notes)
        {
            if (visit <= 0)
            {
                throw new ArgumentException(
                    "Please select a valid visit.");
            }

            if (test <= 0)
            {
                throw new ArgumentException(
                    "Please select a valid X-Ray test.");
            }

            const string query = @"
        INSERT INTO xrayrequests
        (
            VisitID,
            XRayTestID,
            RequestedAt,
            Status,
            ClinicalNotes,
            SavedTestPrice
        )
        SELECT
            @VisitID,
            XRayTestID,
            NOW(),
            'Ordered',
            @ClinicalNotes,
            TestPrice
        FROM xraytests
        WHERE XRayTestID = @TestID
          AND IsActive = 1;";

            int affected = ClinicDatabase.ExecuteNonQuery(
                query,
                new MySqlParameter("@VisitID", visit),
                new MySqlParameter("@TestID", test),
                new MySqlParameter(
                    "@ClinicalNotes",
                    (object)notes ?? DBNull.Value));

            if (affected != 1)
            {
                throw new InvalidOperationException(
                    "Unable to create the X-Ray request. " +
                    "The selected test may be inactive.");
            }
        }
        // =====================================================
        // GET SAVED RADIOLOGY REQUEST PRICE
        // =====================================================

        public static decimal GetRequestPrice(int requestId)
        {
            const string query = @"
        SELECT
            COALESCE(
                xr.SavedTestPrice,
                xt.TestPrice
            )
        FROM xrayrequests xr
        INNER JOIN xraytests xt
            ON xt.XRayTestID = xr.XRayTestID
        WHERE xr.XRayRequestID = @RequestID;";

            object result = ClinicDatabase.ExecuteScalar(
                query,
                new MySqlParameter(
                    "@RequestID", requestId));

            if (result == null || result == DBNull.Value)
            {
                throw new InvalidOperationException(
                    "X-Ray request price was not found.");
            }

            return Convert.ToDecimal(result);
        }
        public static decimal Quote(int testId)
        {
            DataRow row = Tests().Select("XRayTestID=" + testId).FirstOrDefault();
            if (row == null) throw new InvalidOperationException("Test not found."); return Convert.ToDecimal(row["TestPrice"]);
        }
        // Serialize billing and clinical mutations made through this module. Other writers must follow the same protocol.
        private static T Locked<T>(int id, Func<T> work)
        {
            using (var c = ClinicDatabase.GetConnection())
            {
                c.Open(); string key = "clinic.xr." + id;
                using (var cmd = new MySqlCommand("SELECT GET_LOCK(@key,10)", c)) { cmd.Parameters.AddWithValue("@key", key); if (Convert.ToInt32(cmd.ExecuteScalar()) != 1) throw new InvalidOperationException("Request is busy."); }
                try { return work(); } finally { using (var cmd = new MySqlCommand("SELECT RELEASE_LOCK(@key)", c)) { cmd.Parameters.AddWithValue("@key", key); cmd.ExecuteScalar(); } }
            }
        }
        public static RadiologyBill Bill(int id)
        {
            if (gateway == null) return null; RadiologyBill b; return gateway.GetBills(new[] { id }).TryGetValue(id, out b) ? b : null;
        }
        private static void RequireUnbilled(int id)
        {
            if (gateway == null) throw new InvalidOperationException("Billing integration is not configured; editing existing requests is locked.");
            if (Bill(id) != null) throw new InvalidOperationException("Billed requests cannot be edited or cancelled here.");
        }
        public static bool UpdateRequest(
            int id,
            int visit,
            int test,
            string notes)
        {
            return Locked(id, () =>
            {
                RequireUnbilled(id);

                const string query = @"
            UPDATE xrayrequests xr
            INNER JOIN xraytests xt
                ON xt.XRayTestID = @TestID
            SET
                xr.VisitID = @VisitID,

                xr.SavedTestPrice = CASE
                    WHEN xr.XRayTestID <> @TestID
                    THEN xt.TestPrice
                    ELSE COALESCE(
                        xr.SavedTestPrice,
                        xt.TestPrice
                    )
                END,

                xr.XRayTestID = @TestID,
                xr.ClinicalNotes = @ClinicalNotes

            WHERE xr.XRayRequestID = @RequestID
              AND xr.BillID IS NULL
              AND xr.Status = 'Ordered'
              AND xt.IsActive = 1;";

                return ClinicDatabase.ExecuteNonQuery(
                    query,
                    new MySqlParameter("@RequestID", id),
                    new MySqlParameter("@VisitID", visit),
                    new MySqlParameter("@TestID", test),
                    new MySqlParameter(
                        "@ClinicalNotes",
                        (object)notes ?? DBNull.Value)) > 0;
            });
        }
        public static bool CancelRequest(int id) { return Locked(id, () => { RequireUnbilled(id); return ClinicDatabase.DeleteXRayRequest(id); }); }
        // =====================================================
        // SEND RADIOLOGY REQUEST TO BILLING
        // =====================================================

        public static int SendToBilling(int id)
        {
            int userId = Actor(false);

            return Locked(id, () =>
            {
                DataRow row = Request(id);

                if (row == null)
                {
                    throw new InvalidOperationException(
                        "X-Ray request not found.");
                }

                if (Convert.ToString(row["Status"]) == "Cancelled")
                {
                    throw new InvalidOperationException(
                        "This X-Ray request is cancelled.");
                }

                RadiologyBill existingBill = Bill(id);

                if (existingBill != null)
                {
                    if (existingBill.Status == "Cancelled")
                    {
                        throw new InvalidOperationException(
                            "Bill is cancelled. Contact billing.");
                    }

                    return existingBill.BillID;
                }

                decimal testPrice = GetRequestPrice(id);

                if (testPrice < 0)
                {
                    throw new InvalidOperationException(
                        "Invalid X-Ray test price.");
                }

                return gateway.GetOrCreateBill(
                    id,
                    testPrice,
                    userId);
            });
        }
        public static void Pay(int id, int billId, decimal amount, string method, string reference, string operationId)
        {
            int user = Actor(true); Locked(id, () => { var b = Bill(id); if (b == null || b.BillID != billId || b.Status == "Cancelled" || amount <= 0 || amount > b.Balance) throw new InvalidOperationException("Invalid payment or balance changed. Refresh and retry."); gateway.RecordPayment(billId, amount, method, reference, user, operationId); return true; });
        }
        public static DataTable PaymentHistory(int id)
        {
            Actor(false); var b = Bill(id); if (b == null) throw new InvalidOperationException("Send request to billing first."); return gateway.GetPaymentHistory(b.BillID);
        }
        private static void RequirePaid(int id)
        {
            var b = Bill(id); if (b == null || b.Status != "Paid" || b.Balance != 0) throw new InvalidOperationException("Please complete radiology payment before entering results.");
        }
        public static bool Start(int id) { return Locked(id, () => { RequirePaid(id); return ClinicDatabase.SetXRayInProgress(id); }); }
        public static bool SaveResult(int id, string findings, string impression, string path)
        {
            if (string.IsNullOrWhiteSpace(findings) || string.IsNullOrWhiteSpace(impression)) throw new ArgumentException("Findings and impression are required.");
            return Locked(id, () => { RequirePaid(id); return ClinicDatabase.SaveXRayResult(id, findings.Trim(), impression.Trim(), path); });
        }
        public sealed class RadiologyClinicBilling
    : IRadiologyBillingGateway
        {
            // ==========================================
            // GET RADIOLOGY BILLS
            // ==========================================

            public IDictionary<int, RadiologyBill> GetBills(
                int[] requestIds)
            {
                var result = new Dictionary<int, RadiologyBill>();

                if (requestIds == null || requestIds.Length == 0)
                    return result;

                string ids = string.Join(",",
                    requestIds.Where(x => x > 0).Distinct());

                if (string.IsNullOrEmpty(ids))
                    return result;

                string query = @"
            SELECT
                xr.XRayRequestID,
                b.BillID,
                b.TotalAmount,
                b.PaymentStatus,
                COALESCE(p.PaidAmount, 0) AS PaidAmount,
                COALESCE(p.LastPaymentToday, 0) AS PaidToday
            FROM xrayrequests xr
            INNER JOIN bills b
                ON b.BillID = xr.BillID
            LEFT JOIN
            (
                SELECT
                    BillID,
                    SUM(PaymentAmount) AS PaidAmount,
                    MAX(
                        CASE
                            WHEN DATE(PaymentDate) = CURDATE()
                            THEN 1 ELSE 0
                        END
                    ) AS LastPaymentToday
                FROM payments
                GROUP BY BillID
            ) p ON p.BillID = b.BillID
            WHERE xr.XRayRequestID IN (" + ids + ");";

                DataTable table =
                    ClinicDatabase.ExecuteDataTable(query);

                foreach (DataRow row in table.Rows)
                {
                    decimal total =
                        Convert.ToDecimal(row["TotalAmount"]);

                    decimal paid =
                        Convert.ToDecimal(row["PaidAmount"]);

                    string originalStatus =
                        Convert.ToString(row["PaymentStatus"]).Trim();

                    string status;

                    if (originalStatus == "Cancelled" || originalStatus == "4")
                        status = "Cancelled";
                    else if (originalStatus == "Refunded" || originalStatus == "3")
                        status = "Refunded";
                    else if (paid > total || paid < 0)
                        status = "Payment Error";
                    else if (paid == total)
                        status = "Paid";
                    else if (paid > 0)
                        status = "Partial";
                    else
                        status = "Unpaid";

                    int requestId =
                        Convert.ToInt32(row["XRayRequestID"]);

                    result[requestId] = new RadiologyBill
                    {
                        BillID = Convert.ToInt32(row["BillID"]),
                        Total = total,
                        Paid = paid,
                        Status = status,
                        PaidToday =
                            Convert.ToBoolean(row["PaidToday"])
                    };
                }

                return result;
            }

            // ==========================================
            // CREATE OR RETRIEVE RADIOLOGY BILL
            // ==========================================

            public int GetOrCreateBill(
                int requestId,
                decimal quotedPrice,
                int userId)
            {
                if (requestId <= 0 || userId <= 0)
                    throw new ArgumentException(
                        "Invalid request or user.");

                using (var connection =
                    ClinicDatabase.GetConnection())
                {
                    connection.Open();

                    using (var transaction =
                        connection.BeginTransaction())
                    {
                        try
                        {
                            int visitId;
                            int patientId;
                            int existingBillId;
                            decimal testPrice;
                            string requestStatus;

                            const string requestQuery = @"
                        SELECT
                            xr.VisitID,
                            v.PatientID,
                            xr.BillID,
                            xr.Status,
                            COALESCE(
                                xr.SavedTestPrice,
                                xt.TestPrice
                            ) AS TestPrice
                        FROM xrayrequests xr
                        INNER JOIN visits v
                            ON v.VisitID = xr.VisitID
                        INNER JOIN xraytests xt
                            ON xt.XRayTestID = xr.XRayTestID
                        WHERE xr.XRayRequestID = @RequestID
                        FOR UPDATE;";

                            using (var cmd = new MySqlCommand(
                                requestQuery,
                                connection,
                                transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@RequestID", requestId);

                                using (var reader = cmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                        throw new InvalidOperationException(
                                            "X-Ray request not found.");

                                    visitId =
                                        Convert.ToInt32(reader["VisitID"]);

                                    patientId =
                                        Convert.ToInt32(reader["PatientID"]);

                                    existingBillId =
                                        reader["BillID"] == DBNull.Value
                                            ? 0
                                            : Convert.ToInt32(
                                                reader["BillID"]);

                                    requestStatus =
                                        Convert.ToString(reader["Status"]);

                                    testPrice =
                                        Convert.ToDecimal(
                                            reader["TestPrice"]);
                                }
                            }

                            if (requestStatus == "Cancelled")
                            {
                                throw new InvalidOperationException(
                                    "This request is cancelled.");
                            }

                            // Prevent duplicate invoices.
                            if (existingBillId > 0)
                            {
                                transaction.Commit();
                                return existingBillId;
                            }

                            if (testPrice <= 0)
                            {
                                throw new InvalidOperationException(
                                    "Please configure a valid X-Ray test price.");
                            }

                            if (testPrice != quotedPrice)
                            {
                                throw new InvalidOperationException(
                                    "The test price has changed. Refresh and retry.");
                            }

                            // ==================================
                            // CREATE CENTRAL CLINIC BILL
                            // ==================================

                            int billId;

                            const string insertBill = @"
                        INSERT INTO bills
                        (
                            VisitID,
                            PatientID,
                            PaymentStatus,
                            CreatedByUserID,
                            BillDate,
                            TotalAmount,
                            LabOrderID
                        )
                        VALUES
                        (
                            @VisitID,
                            @PatientID,
                            'Unpaid',
                            @UserID,
                            NOW(),
                            @TotalAmount,
                            NULL
                        );";

                            using (var cmd = new MySqlCommand(
                                insertBill,
                                connection,
                                transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@VisitID", visitId);

                                cmd.Parameters.AddWithValue(
                                    "@PatientID", patientId);

                                cmd.Parameters.AddWithValue(
                                    "@UserID", userId);

                                cmd.Parameters.AddWithValue(
                                    "@TotalAmount", testPrice);

                                cmd.ExecuteNonQuery();

                                billId =
                                    Convert.ToInt32(cmd.LastInsertedId);
                            }

                            if (billId <= 0)
                            {
                                throw new InvalidOperationException(
                                    "Unable to generate invoice.");
                            }

                            // ==================================
                            // GENERATE BILL NUMBER
                            // ==================================

                            using (var cmd = new MySqlCommand(@"
                        UPDATE bills
                        SET BillNumber = CONCAT(
                            'INV-',
                            YEAR(BillDate),
                            '-',
                            LPAD(
                                BillID,
                                GREATEST(
                                    4,
                                    CHAR_LENGTH(BillID)
                                ),
                                '0'
                            )
                        )
                        WHERE BillID = @BillID;",
                                connection,
                                transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@BillID", billId);

                                cmd.ExecuteNonQuery();
                            }

                            // ==================================
                            // LINK BILL TO RADIOLOGY REQUEST
                            // ==================================

                            using (var cmd = new MySqlCommand(@"
                        UPDATE xrayrequests
                        SET
                            BillID = @BillID,
                            SavedTestPrice = @Price
                        WHERE XRayRequestID = @RequestID
                          AND BillID IS NULL;",
                                connection,
                                transaction))
                            {
                                cmd.Parameters.AddWithValue(
                                    "@BillID", billId);

                                cmd.Parameters.AddWithValue(
                                    "@Price", testPrice);

                                cmd.Parameters.AddWithValue(
                                    "@RequestID", requestId);

                                if (cmd.ExecuteNonQuery() != 1)
                                {
                                    throw new InvalidOperationException(
                                        "Unable to link radiology invoice.");
                                }
                            }

                            transaction.Commit();

                            return billId;
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }

            // ==========================================
            // PAYMENT HISTORY
            // ==========================================

            public DataTable GetPaymentHistory(int billId)
            {
                if (billId <= 0)
                {
                    throw new ArgumentException("Invalid Bill ID.");
                }

                const string query = @"
        SELECT
            p.PaymentID,
            p.BillID,
            p.PaymentAmount,
            p.PaymentMethod,
            p.PaymentDate,
            p.CreatedByUserID,
            p.DebitAccountID
        FROM payments p
        WHERE p.BillID = @BillID
        ORDER BY
            p.PaymentDate DESC,
            p.PaymentID DESC;";

                return ClinicDatabase.ExecuteDataTable(
                    query,
                    new MySqlParameter("@BillID", billId));
            }

            // ==========================================
            // CENTRAL PAYMENT PROCESSING
            // ==========================================

            public void RecordPayment(
                int billId,
                decimal amount,
                string method,
                string reference,
                int userId,
                string operationId)
            {
                // Production payments must use the existing
                // frmProcessPayments and clinic accounting logic.

                throw new NotSupportedException(
                    "Use the central Clinic Payment form.");
            }
        }
        public static void ValidateRadiologyBill(int billID)
        {
            DataTable summary =
                GetRadiologyBillSummary(billID);

            if (summary.Rows.Count != 1)
            {
                throw new InvalidOperationException(
                    "Unable to retrieve radiology invoice.");
            }

            DataRow row = summary.Rows[0];

            decimal total =
                Convert.ToDecimal(row["TotalAmount"]);

            decimal paid =
                Convert.ToDecimal(row["PaidAmount"]);

            string status =
                Convert.ToString(row["PaymentStatus"]);

            if (status == "Cancelled" ||
                status == "Refunded" ||
                status == "3" ||
                status == "4")
            {
                throw new InvalidOperationException(
                    "This invoice is no longer payable.");
            }

            if (total <= 0)
            {
                throw new InvalidOperationException(
                    "Invalid radiology invoice total.");
            }

            if (paid < 0 || paid > total)
            {
                throw new InvalidOperationException(
                    "Radiology payment amount is inconsistent.");
            }

            DataTable central = ClinicDatabase.ExecuteDataTable(
                @"SELECT Subtotal, PaymentAmount, BalanceDue
          FROM view_billsummaries
          WHERE BillID = @BillID;",
                new MySqlParameter("@BillID", billID));

            if (central.Rows.Count != 1)
            {
                throw new InvalidOperationException(
                    "Central billing summary not found for Bill ID: "
                    + billID);
            }

            DataRow centralRow = central.Rows[0];

            decimal centralTotal =
                Convert.ToDecimal(centralRow["Subtotal"]);

            decimal centralPaid =
                Convert.ToDecimal(centralRow["PaymentAmount"]);

            decimal centralBalance =
                Convert.ToDecimal(centralRow["BalanceDue"]);

            decimal expectedBalance = total - paid;

            if (centralTotal != total ||
                centralPaid != paid ||
                centralBalance != expectedBalance)
            {
                throw new InvalidOperationException(
                    "Radiology billing calculation mismatch.\n\n" +

                    "Bill ID: " + billID + "\n\n" +

                    "Radiology Total: " +
                    total.ToString("N2") + "\n" +

                    "Central Total: " +
                    centralTotal.ToString("N2") + "\n\n" +

                    "Actual Paid Amount: " +
                    paid.ToString("N2") + "\n" +

                    "Central Paid Amount: " +
                    centralPaid.ToString("N2") + "\n\n" +

                    "Expected Balance: " +
                    expectedBalance.ToString("N2") + "\n" +

                    "Central Balance: " +
                    centralBalance.ToString("N2"));
            }
            DataTable items = ClinicDatabase.ExecuteDataTable(
                @"SELECT ItemType, Quantity, Price, Total
          FROM view_billitems
          WHERE BillID = @BillID;",
                new MySqlParameter("@BillID", billID));

            if (items.Rows.Count != 1 ||
                Convert.ToString(
                    items.Rows[0]["ItemType"]) != "Radiology" ||
                Convert.ToDecimal(
                    items.Rows[0]["Quantity"]) != 1 ||
                Convert.ToDecimal(
                    items.Rows[0]["Total"]) != total)
            {
                throw new InvalidOperationException(
                    "Radiology invoice items are inconsistent.");
            }
        }
        // =====================================================
        // GET RADIOLOGY BILL SUMMARY
        // =====================================================

        public static DataTable GetRadiologyBillSummary(int billID)
        {
            const string query = @"
        SELECT
            b.BillID,
            b.BillNumber,
            b.VisitID,
            b.PatientID,
            b.BillDate,
            b.PaymentStatus,

            p.FullName AS PatientName,

            '1 X-Ray Test' AS ItemsTotal,

            CAST(0 AS DECIMAL(12,2)) AS AppointmentFees,

            CAST(0 AS DECIMAL(12,2)) AS MedicinesTotal,

            xr.SavedTestPrice AS ServicesTotal,

            CAST(0 AS DECIMAL(12,2)) AS TotalDiscount,

            CAST(0 AS DECIMAL(12,2)) AS TotalTax,

            xr.SavedTestPrice AS Subtotal,

            xr.SavedTestPrice AS TotalAmount,

            COALESCE(pay.TotalPaid, 0) AS PaymentAmount,

            COALESCE(pay.TotalPaid, 0) AS PaidAmount,

            GREATEST(
                xr.SavedTestPrice -
                COALESCE(pay.TotalPaid, 0),
                0
            ) AS BalanceDue

        FROM xrayrequests xr

        INNER JOIN bills b
            ON b.BillID = xr.BillID

        INNER JOIN visits v
            ON v.VisitID = xr.VisitID

        INNER JOIN patients pa
            ON pa.PatientID = v.PatientID

        INNER JOIN persons p
            ON p.PersonID = pa.PersonID

        LEFT JOIN
        (
            SELECT
                BillID,
                SUM(PaymentAmount) AS TotalPaid
            FROM payments
            WHERE BillID = @BillID
            GROUP BY BillID

        ) pay ON pay.BillID = b.BillID

        WHERE xr.BillID = @BillID
          AND xr.SavedTestPrice IS NOT NULL
          AND xr.Status <> 'Cancelled';";

            return ClinicDatabase.ExecuteDataTable(
                query,
                new MySqlParameter("@BillID", billID));
        }
        // =====================================================
        // GET RADIOLOGY INVOICE ITEMS
        // =====================================================

        public static DataTable GetRadiologyBillItems(int billID)
        {
            const string query = @"
        SELECT
            xr.BillID,
            'Radiology' AS ItemType,
            xt.TestName AS ItemName,
            1 AS Quantity,
            xr.SavedTestPrice AS Price,
            xr.SavedTestPrice AS Total

        FROM xrayrequests xr

        INNER JOIN xraytests xt
            ON xt.XRayTestID = xr.XRayTestID

        WHERE xr.BillID = @BillID
          AND xr.SavedTestPrice IS NOT NULL
          AND xr.Status <> 'Cancelled';";

            return ClinicDatabase.ExecuteDataTable(
                query,
                new MySqlParameter("@BillID", billID));
        }
        // =====================================================
        // CHECK WHETHER BILL BELONGS TO RADIOLOGY
        // =====================================================

        public static bool IsRadiologyBill(int billID)
        {
            const string query = @"
        SELECT COUNT(*)
        FROM xrayrequests
        WHERE BillID = @BillID;";
            
            object result = ClinicDatabase.ExecuteScalar(
                query,
                new MySqlParameter("@BillID", billID));

            return Convert.ToInt32(result) > 0;
        }
        public static DataTable Requests(int? doctorID = null)
        {
            var data = ClinicDatabase.GetXRayRequests(
                "", "All", null, null, doctorID);

            var ids = data.AsEnumerable()
                .Select(r => Convert.ToInt32(r["XRayRequestID"]))
                .Distinct()
                .ToArray();

            var bills = gateway == null
                ? new Dictionary<int, RadiologyBill>()
                : gateway.GetBills(ids);

            foreach (string key in new[]
            {
        "BillID",
        "SavedTestPrice",
        "BillTotal",
        "PaidAmount",
        "BalanceDue",
        "PaymentStatus",
        "PaidToday"
    })
            {
                if (data.Columns.Contains(key))
                    data.Columns.Remove(key);
            }

            data.Columns.Add("BillID", typeof(int));
            data.Columns.Add("SavedTestPrice", typeof(decimal));
            data.Columns.Add("BillTotal", typeof(decimal));
            data.Columns.Add("PaidAmount", typeof(decimal));
            data.Columns.Add("BalanceDue", typeof(decimal));
            data.Columns.Add("PaymentStatus", typeof(string));
            data.Columns.Add("PaidToday", typeof(bool));

            foreach (DataRow r in data.Rows)
            {
                RadiologyBill b;

                if (bills.TryGetValue(
                    Convert.ToInt32(r["XRayRequestID"]), out b))
                {
                    r["BillID"] = b.BillID;
                    r["BillTotal"] = b.Total;
                    r["PaidAmount"] = b.Paid;
                    r["BalanceDue"] = b.Balance;
                    r["PaymentStatus"] = b.Status;
                    r["PaidToday"] = b.PaidToday;

                    if (IsSandbox)
                        r["SavedTestPrice"] = b.Total;
                }
                else
                {
                    r["PaymentStatus"] =
                        gateway == null ? "Not configured" : "Unbilled";

                    r["PaidToday"] = false;
                }
            }

            return data;
        }
    }
}
