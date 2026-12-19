using Clinic_DataAccess.SaveMySqlException;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;
namespace Clinic_DataAccess
{
    public class clsPrescriptionData
    {

        public static bool UpdatePrescription(
            int PrescriptionID,
            int VisitID,
            string Notes,
            DateTime Date,
            DataTable dtMedicines,
            MySqlTransaction transaction)
        {
            if (transaction == null || transaction.Connection == null)
                throw new ArgumentNullException(nameof(transaction));

            MySqlConnection connection = transaction.Connection;

            string status;

            // Check the current prescription status.
            using (MySqlCommand cmd = new MySqlCommand(@"
        SELECT PrescriptionStatus
        FROM prescriptions
        WHERE PrescriptionID = @PrescriptionID
          AND VisitID = @VisitID
        FOR UPDATE;",
                connection, transaction))
            {
                cmd.Parameters.AddWithValue("@PrescriptionID", PrescriptionID);
                cmd.Parameters.AddWithValue("@VisitID", VisitID);

                object result = cmd.ExecuteScalar();

                if (result == null || result == DBNull.Value)
                    throw new InvalidOperationException(
                        "Prescription not found for this visit.");

                status = Convert.ToString(result).Trim();
            }

            if (!string.Equals(status, "Pending",
                StringComparison.OrdinalIgnoreCase) && status != "1")
            {
                throw new InvalidOperationException(
                    "Only pending prescriptions can be edited. " +
                    "Current status: " + status);
            }

            // Prevent modification of prescription details
            // referenced by existing pharmacy returns.
            using (MySqlCommand cmd = new MySqlCommand(@"
        SELECT COUNT(*)
        FROM prescriptiondetails pd
        INNER JOIN salesreturndetails srd
            ON srd.PrescriptionDetailsID = pd.PrescriptionDetailID
        WHERE pd.PrescriptionID = @PrescriptionID;",
                connection, transaction))
            {
                cmd.Parameters.AddWithValue("@PrescriptionID", PrescriptionID);

                if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
                    throw new InvalidOperationException(
                        "This prescription has pharmacy return transactions. " +
                        "Its medicine details cannot be modified.");
            }

            if (dtMedicines == null || dtMedicines.Rows.Count == 0)
                throw new InvalidOperationException(
                    "A prescription must contain at least one medicine.");

            // Medicine synchronization is intentionally blocked
            // until stable PrescriptionDetailID-based updates
            // and pharmacy reference checks are implemented.
            throw new InvalidOperationException(
                "Medicine editing is not yet enabled. " +
                "The transaction has been rolled back to protect " +
                "existing prescription and pharmacy records.");
        }

        public static int SavePrescription(int? VisitID, string Notes, DateTime Date, DataTable dtMedicines, byte PrescriptionStatus, byte Prescriptiontype)
        {
            using (MySqlConnection connection = new MySqlConnection(clsDataAccessSettings.ConnectionString))
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        // 1. حفظ رأس الوصفة واسترجاع الـ ID
                        string queryMaster = @"INSERT INTO Prescriptions (VisitID, PrescriptionDate, PrescriptionNotes,PrescriptionStatus,Prescriptiontype) 
                                      VALUES (@VisitID, @Date, @Notes,@PrescriptionStatus,@Prescriptiontype);
                                      SELECT LAST_INSERT_ID();";

                        int prescriptionID = -1;
                        using (MySqlCommand cmdMaster = new MySqlCommand(queryMaster, connection, transaction))
                        {
                            cmdMaster.Parameters.AddWithValue("@VisitID", (object)VisitID ?? DBNull.Value);
                            cmdMaster.Parameters.AddWithValue("@Date", Date);
                            cmdMaster.Parameters.AddWithValue("@Notes", Notes.ToDBValue());
                            cmdMaster.Parameters.AddWithValue("@PrescriptionStatus", PrescriptionStatus);
                            cmdMaster.Parameters.AddWithValue("@Prescriptiontype", Prescriptiontype);

                            prescriptionID = Convert.ToInt32(cmdMaster.ExecuteScalar());
                        }

                        dtMedicines.Columns.Add("PrescriptionID", typeof(int), prescriptionID.ToString());

                        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.Default, transaction))
                        {
                            bulkCopy.DestinationTableName = "PrescriptionDetails";

                            // ربط الأعمدة (يجب أن تتطابق مع أسماء الأعمدة في DataTable و SQL)
                            bulkCopy.ColumnMappings.Add("PrescriptionID", "PrescriptionID");
                            bulkCopy.ColumnMappings.Add("MedicineID", "MedicineID");
                            bulkCopy.ColumnMappings.Add("Quantity", "Quantity");
                            bulkCopy.ColumnMappings.Add("Dosage", "Dosage");
                            bulkCopy.ColumnMappings.Add("Instructions", "Instructions");
                            bulkCopy.ColumnMappings.Add("SavedMedicineName", "SavedMedicineName");
                            bulkCopy.ColumnMappings.Add("SavedMedicinePrice", "SavedMedicinePrice");
                            bulkCopy.ColumnMappings.Add("Frequency", "Frequency");
                            bulkCopy.ColumnMappings.Add("DiscountAmount", "DiscountAmount");
                            bulkCopy.WriteToServer(dtMedicines);
                        }
                        transaction.Commit();
                        return prescriptionID;
                    }
                    catch (MySqlException ex)
                    {
                        transaction.Rollback();

                        clsGlobalLogger.LogMySqlException(ex, clsGlobalLogger.LogLevel.Error);
                        return -1;

                    }
                }
            }
        }
        public static bool HasPharmacyTransactions(int prescriptionID)
        {
            using (MySqlConnection connection =
                new MySqlConnection(clsDataAccessSettings.ConnectionString))
            {
                connection.Open();

                string query = @"
            SELECT EXISTS (
                SELECT 1
                FROM prescriptiondetails pd
                INNER JOIN salesreturndetails srd
                    ON srd.PrescriptionDetailsID = pd.PrescriptionDetailID
                WHERE pd.PrescriptionID = @PrescriptionID
            );";

                using (MySqlCommand cmd =
                    new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue(
                        "@PrescriptionID", prescriptionID);

                    return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
                }
            }
        }
        public static bool DeletePrescription(int prescriptionID)
        {
            using (MySqlConnection connection = ClinicDatabase.GetConnection())
            {
                connection.Open();

                using (MySqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        using (MySqlCommand cmd = new MySqlCommand(
                            @"DELETE FROM prescriptiondetails
                      WHERE PrescriptionID = @PrescriptionID;",
                            connection, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@PrescriptionID", prescriptionID);

                            cmd.ExecuteNonQuery();
                        }

                        int affectedRows;

                        using (MySqlCommand cmd = new MySqlCommand(
                            @"DELETE FROM prescriptions
                      WHERE PrescriptionID = @PrescriptionID;",
                            connection, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@PrescriptionID", prescriptionID);

                            affectedRows = cmd.ExecuteNonQuery();
                        }

                        if (affectedRows == 0)
                        {
                            transaction.Rollback();
                            return false;
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public static bool UpdatePrescription(
      int PrescriptionID,
      int? VisitID,
      string Notes,
      DateTime Date,
      byte PrescriptionStatus,
      DataTable dtMedicines)
        {
            if (!VisitID.HasValue || VisitID.Value <= 0)
                return false;

            using (MySqlConnection connection =
                ClinicDatabase.GetConnection())
            {
                connection.Open();

                using (MySqlTransaction transaction =
                    connection.BeginTransaction())
                {
                    try
                    {
                        bool result = UpdatePrescription(
                            PrescriptionID,
                            VisitID.Value,
                            Notes,
                            Date,
                            dtMedicines,
                            transaction);

                        if (!result)
                        {
                            transaction.Rollback();
                            return false;
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        public static int SavePrescription(int VisitID, string Notes, DateTime Date, DataTable dtMedicines, byte Prescriptiontype, MySqlTransaction transaction)
        {
            string queryMaster = @"INSERT INTO Prescriptions (VisitID, PrescriptionDate, PrescriptionNotes, PrescriptionStatus, Prescriptiontype) 
                           VALUES (@VisitID, @Date, @Notes, 1, @Prescriptiontype);
                           SELECT LAST_INSERT_ID();";

            int prescriptionID = -1;
            using (MySqlCommand cmdMaster = new MySqlCommand(queryMaster, transaction.Connection, transaction))
            {
                cmdMaster.Parameters.AddWithValue("@VisitID", VisitID);
                cmdMaster.Parameters.AddWithValue("@Date", Date);
                cmdMaster.Parameters.AddWithValue("@Notes", Notes.ToDBValue());
                cmdMaster.Parameters.AddWithValue("@Prescriptiontype", Prescriptiontype);

                prescriptionID = Convert.ToInt32(cmdMaster.ExecuteScalar());
            }

            dtMedicines.Columns.Add("PrescriptionID", typeof(int), prescriptionID.ToString());

            using (SqlBulkCopy bulkCopy = new SqlBulkCopy(transaction.Connection, SqlBulkCopyOptions.Default, transaction))
            {
                bulkCopy.DestinationTableName = "PrescriptionDetails";
                bulkCopy.ColumnMappings.Add("PrescriptionID", "PrescriptionID");
                bulkCopy.ColumnMappings.Add("MedicineID", "MedicineID");
                bulkCopy.ColumnMappings.Add("Quantity", "Quantity");
                bulkCopy.ColumnMappings.Add("Dosage", "Dosage");
                bulkCopy.ColumnMappings.Add("Instructions", "Instructions");
                bulkCopy.ColumnMappings.Add("SavedMedicineName", "SavedMedicineName");
                bulkCopy.ColumnMappings.Add("SavedMedicinePrice", "SavedMedicinePrice");
                bulkCopy.ColumnMappings.Add("Frequency", "Frequency");
                bulkCopy.ColumnMappings.Add("DiscountAmount", "DiscountAmount");
                bulkCopy.WriteToServer(dtMedicines);
            }

            return prescriptionID;
        }


        public static bool DeletePrescription(int PrescriptionID, MySqlTransaction transaction)
        {
            string queryDeleteDetails = "DELETE FROM PrescriptionDetails WHERE PrescriptionID = @PrescriptionID";
            using (MySqlCommand cmdDelete = new MySqlCommand(queryDeleteDetails, transaction.Connection, transaction))
            {
                cmdDelete.Parameters.AddWithValue("@PrescriptionID", PrescriptionID);
                cmdDelete.ExecuteNonQuery();
            }

            string queryDelete = "DELETE FROM Prescriptions WHERE PrescriptionID = @PrescriptionID";
            using (MySqlCommand cmdMaster = new MySqlCommand(queryDelete, transaction.Connection, transaction))
            {
                cmdMaster.Parameters.AddWithValue("@PrescriptionID", PrescriptionID);
                cmdMaster.ExecuteNonQuery();
            }
            return true;
        }
        public static DataTable GetVisitMedicines(int? VisitID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection connection = new MySqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string query = @"
    SELECT
        PPD.PrescriptionDetailID,
        PPD.PrescriptionID,
        PPD.MedicineID,
        PPD.SavedMedicineName,
        PPD.Dosage,
        PPD.Instructions,
        PPD.SavedMedicinePrice,
        PPD.Quantity,
        PPD.Frequency,
        PPD.DiscountAmount,
        M.TaxRate
    FROM prescriptions PP
    INNER JOIN prescriptiondetails PPD
        ON PP.PrescriptionID = PPD.PrescriptionID
    LEFT JOIN medicines M
        ON PPD.MedicineID = M.MedicineID
    WHERE PP.VisitID = @VisitID;";


                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@VisitID", VisitID);
                        connection.Open();
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows) dt.Load(reader);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                clsGlobalLogger.LogMySqlException(ex, clsGlobalLogger.LogLevel.Error);
            }

            return dt;
        }


        public static DataTable GetAllActivePrescriptions()
        {
            DataTable dt = new DataTable();

            using (MySqlConnection connection =
                new MySqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
            SELECT
                P.PrescriptionID,
                IFNULL(P.VisitID, -1) AS VisitID,
                IFNULL(V.AppointmentID, -1) AS AppointmentID,
               CASE
    WHEN P.PrescriptionType = '2'
         AND P.VisitID IS NULL
    THEN 'Walk-in Customer'
    ELSE COALESCE(PP.FullName, 'Not Found')
END AS PatientName,
                IFNULL(PD.FullName, 'Pharmacy') AS DoctorName,

                DATE_FORMAT(P.PrescriptionDate, '%H:%i')
                    AS PrescriptionTime,

                CASE
                    WHEN TRIM(P.PrescriptionStatus)
                         IN ('1', 'Pending')
                        THEN 'Pending'
                    WHEN TRIM(P.PrescriptionStatus)
                         IN ('2', 'Waiting For Payment')
                        THEN 'Waiting For Payment'
                    WHEN TRIM(P.PrescriptionStatus)
                         IN ('3', 'Ready For Dispensing')
                        THEN 'Ready For Dispensing'
                    WHEN TRIM(P.PrescriptionStatus)
                         IN ('4', 'Dispensed')
                        THEN 'Dispensed'
                    WHEN TRIM(P.PrescriptionStatus)
                         IN ('5', 'Partially Dispensed',
                             'PartiallyDispensed')
                        THEN 'Partially Dispensed'
                    WHEN TRIM(P.PrescriptionStatus)
                         IN ('6', 'Cancelled')
                        THEN 'Cancelled'
                    ELSE 'Unknown'
                END AS Status,

                CASE P.PrescriptionType
                    WHEN 1 THEN 'Doctor Prescription'
                    WHEN 2 THEN 'Pharmacy Direct'
                    ELSE 'Unknown'
                END AS PrescriptionType

            FROM Prescriptions P
            LEFT JOIN Visits V ON P.VisitID = V.VisitID
            LEFT JOIN Patients Pat ON V.PatientID = Pat.PatientID
            LEFT JOIN Persons PP ON Pat.PersonID = PP.PersonID
            LEFT JOIN Doctors D ON V.DoctorID = D.DoctorID
            LEFT JOIN Persons PD ON D.PersonID = PD.PersonID

            WHERE TRIM(P.PrescriptionStatus) NOT IN
                ('4', 'Dispensed', '6', 'Cancelled')

            ORDER BY P.PrescriptionDate DESC;";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    connection.Open();

                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }

            return dt;
        }


        public static DataTable GetAllPrescriptionDetails()
        {
            DataTable dt = new DataTable();

            try
            {
                using (MySqlConnection connection =
                    new MySqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string query = @"
                SELECT
                    P.PrescriptionStatus,
                    PD.PrescriptionID,
                    PD.PrescriptionDetailID,
                    PD.SavedMedicineName AS MedicineName,
                    PD.Dosage,
                    0 AS TaxRate,
                    PD.SavedMedicinePrice,
                    PD.Frequency,
                    PD.Quantity AS RequiredQuantity,
                    PD.Instructions,
                    PD.DiscountAmount,

                    COALESCE(M.on_hand, 0) AS AvailableStock,

                    -- Keep the actual saved dispensing quantity.
                    COALESCE(PD.DispensedQuantity, 0) AS DispensedQuantity,

                    -- Do not automatically select the Dispensed checkbox.
                    COALESCE(PD.IsDispensed, 0) AS IsDispensed,

                    CASE
                        WHEN TRIM(P.PrescriptionStatus) IN
                            ('1', 'Pending', '3', 'Ready For Dispensing')
                        THEN
                            CASE
                                WHEN M.id IS NULL
                                    THEN 'Out of Stock'

                                WHEN COALESCE(M.on_hand, 0) <= 0
                                    THEN 'Out of Stock'

                                WHEN M.on_hand >= PD.Quantity
                                    THEN 'Fully Available'

                                ELSE CONCAT(
                                    'Partially Available (',
                                    FLOOR(M.on_hand),
                                    ')'
                                )
                            END

                        ELSE 'Finalized'
                    END AS AvailableStatus

                FROM PrescriptionDetails PD

                LEFT JOIN Prescriptions P
                    ON PD.PrescriptionID = P.PrescriptionID

                LEFT JOIN tbl_items M
                    ON PD.MedicineID = M.id;
            ";

                    using (MySqlCommand command =
                        new MySqlCommand(query, connection))
                    {
                        connection.Open();

                        using (MySqlDataReader reader =
                            command.ExecuteReader())
                        {
                            dt.Load(reader);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                clsGlobalLogger.LogMySqlException(
                    ex,
                    clsGlobalLogger.LogLevel.Error);

                throw;
            }

            return dt;
        }

        public static DataTable GetAllPrescriptionRecords()
        {
            DataTable dt = new DataTable();

            string query = @"
        SELECT
            P.PrescriptionID,
            P.PrescriptionDate,

            COALESCE(PP.FullName, 'Unknown Patient')
                AS PatientName,

            COALESCE(DP.FullName, 'Unknown Doctor')
                AS DoctorName,

            P.VisitID,

            CASE TRIM(P.PrescriptionStatus)
                WHEN '1' THEN 'Pending'
                WHEN '2' THEN 'Waiting For Payment'
                WHEN '3' THEN 'Ready For Dispensing'
                WHEN '4' THEN 'Dispensed'
                WHEN '5' THEN 'Partially Dispensed'
                WHEN '6' THEN 'Cancelled'
                ELSE COALESCE(P.PrescriptionStatus, 'Unknown')
            END AS Status,

            COALESCE(P.PrescriptionNotes, '') AS Notes

        FROM prescriptions P

        LEFT JOIN visits V
            ON P.VisitID = V.VisitID

        LEFT JOIN patients Pat
            ON V.PatientID = Pat.PatientID

        LEFT JOIN persons PP
            ON Pat.PersonID = PP.PersonID

        LEFT JOIN doctors D
            ON V.DoctorID = D.DoctorID

        LEFT JOIN persons DP
            ON D.PersonID = DP.PersonID

        ORDER BY P.PrescriptionDate DESC,
                 P.PrescriptionID DESC;";

            using (MySqlConnection connection =
                new MySqlConnection(
                    clsDataAccessSettings.ConnectionString))
            {
                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    connection.Open();

                    using (MySqlDataReader reader =
                        command.ExecuteReader())
                    {
                        dt.Load(reader);
                    }
                }
            }

            return dt;
        }
        public static DataTable GetPrescriptionItemsRaw(int PrescriptionID)
        {
            DataTable dt = new DataTable();
            try
            {
                using (MySqlConnection connection = new MySqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string query = @"SELECT 
                                      --  PrescriptionID,
                                        SavedMedicineName AS MedicineName,
                                        Dosage,
                                        Frequency,
                                        Quantity,
                                        Instructions,
                                        SavedMedicinePrice As Price,
                                        DiscountAmount
                                    FROM PrescriptionDetails
                                        Where PrescriptionID=@PrescriptionID";


                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PrescriptionID", PrescriptionID);
                        connection.Open();
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.HasRows) dt.Load(reader);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                clsGlobalLogger.LogMySqlException(ex, clsGlobalLogger.LogLevel.Error);
            }

            return dt;
        }


        public static bool Find(int VisitID, ref int PrescriptionID, ref string PrescriptionNotes, ref DateTime PrescriptionDate, ref byte PrescriptionStatus)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string query = @"SELECT PrescriptionID,
                                            PrescriptionDate,
                                          PrescriptionNotes,
                                            PrescriptionStatus
                                      FROM  Prescriptions
                                      WHERE VisitID=@VisitID;";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@VisitID", VisitID);
                        connection.Open();
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                PrescriptionID = Convert.ToInt32(reader["PrescriptionID"]);
                                PrescriptionDate = Convert.ToDateTime(reader["PrescriptionDate"]);
                                PrescriptionNotes = reader["PrescriptionNotes"].ToStringOrEmpty();
                                string status = Convert.ToString(reader["PrescriptionStatus"]);

                                byte numericStatus;

                                if (byte.TryParse(status, out numericStatus))
                                {
                                    PrescriptionStatus = numericStatus;
                                }
                                else
                                {
                                    switch (status?.Trim().ToLowerInvariant())
                                    {
                                        case "pending":
                                            PrescriptionStatus = 1;
                                            break;

                                        case "waiting for payment":
                                            PrescriptionStatus = 2;
                                            break;

                                        case "ready for dispensing":
                                            PrescriptionStatus = 3;
                                            break;

                                        case "dispensed":
                                            PrescriptionStatus = 4;
                                            break;

                                        case "partially dispensed":
                                            PrescriptionStatus = 5;
                                            break;

                                        default:
                                            PrescriptionStatus = 0;
                                            break;
                                    }
                                }

                                return true;

                            }
                            else
                                return false;
                        }
                    }

                }
            }
            catch (MySqlException ex)
            {
                clsGlobalLogger.LogMySqlException(ex, clsGlobalLogger.LogLevel.Error);
                return false;
            }
        }


        public static bool UpdatePrescriptionStatus(int prescriptionId, int newStatus, MySqlTransaction transaction)
        {
            string query = @"UPDATE Prescriptions 
                     SET PrescriptionStatus = @Status 
                     WHERE PrescriptionID = @PrescriptionID";

            using (MySqlCommand command = new MySqlCommand(query, transaction.Connection, transaction))
            {
                command.Parameters.AddWithValue("@PrescriptionID", prescriptionId);
                command.Parameters.AddWithValue("@Status", newStatus);
                return command.ExecuteNonQuery() > 0;
            }
        }

      
        public static bool UpdatePrescriptionStatusByBill(
    int billId,
    int newStatus,
    MySqlTransaction transaction)
        {
            if (transaction == null ||
                transaction.Connection == null)
            {
                throw new ArgumentNullException(
                    nameof(transaction));
            }

            if (billId <= 0)
                throw new ArgumentException("Invalid BillID.");

            if (newStatus != 3)
            {
                throw new InvalidOperationException(
                    "Payment can only move a prescription " +
                    "to Ready For Dispensing.");
            }

            string query = @"
        UPDATE prescriptions
        SET PrescriptionStatus = 3
        WHERE BillID = @BillID
          AND TRIM(PrescriptionStatus) IN
          (
              '2',
              'Waiting For Payment'
          );";

            using (MySqlCommand command = new MySqlCommand(
                query,
                transaction.Connection,
                transaction))
            {
                command.Parameters.AddWithValue(
                    "@BillID", billId);

                int affectedRows = command.ExecuteNonQuery();

                System.Diagnostics.Debug.WriteLine(
                    $"BillID: {billId}, " +
                    $"Updated prescriptions: {affectedRows}");

                return affectedRows > 0;
            }
        }
        public static bool UpdatePrescriptionStatus(int prescriptionId, byte newStatus)
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Prescriptions 
                         SET PrescriptionStatus = @Status 
                         WHERE PrescriptionID = @PrescriptionID";

                    using (MySqlCommand command = new MySqlCommand(query, conn))
                    {
                        command.Parameters.AddWithValue("@PrescriptionID", prescriptionId);
                        command.Parameters.AddWithValue("@Status", newStatus);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (MySqlException ex)
            {
                clsGlobalLogger.LogMySqlException(ex, clsGlobalLogger.LogLevel.Error);
                return false;
            }
        }

        public static decimal GetPrescriptionTotalForCashier(int prescriptionId)
        {
            decimal total = 0;

            try
            {
                using (MySqlConnection connection = new MySqlConnection(clsDataAccessSettings.ConnectionString))
                {
                    string query = @"SELECT SUM((Quantity * SavedMedicinePrice) - DiscountAmount) 
                         FROM PrescriptionDetails 
                         WHERE PrescriptionID = @PrescriptionID";
                    using (MySqlCommand command = new MySqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@PrescriptionID", prescriptionId);


                        connection.Open();
                        object result = command.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                        {
                            total = Convert.ToDecimal(result);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                clsGlobalLogger.LogMySqlException(ex, clsGlobalLogger.LogLevel.Error);
                return -1;
            }

            return total;
        }

        public static bool SendToCashier(int prescriptionId, DataTable dtDispensedItems, int? VisitID, int userId,int receivableAccountID,
        int medicineRevenueAccountID, int serviceRevenueAccountID)
        {
            using (MySqlConnection conn = new MySqlConnection(clsDataAccessSettings.ConnectionString))
            {
                conn.Open();
                MySqlTransaction transaction = conn.BeginTransaction();

                try
                {


                    if (prescriptionId <= 0)
                        throw new ArgumentException("Invalid prescription ID.");

                    if (dtDispensedItems == null ||
                        dtDispensedItems.Rows.Count == 0)
                    {
                        throw new InvalidOperationException(
                            "No prescription items were provided.");
                    }

                    // Lock prescription and allow processing only once.
                    using (MySqlCommand cmd = new MySqlCommand(@"
                            SELECT PrescriptionStatus
                            FROM Prescriptions
                            WHERE PrescriptionID = @PrescriptionID
                            FOR UPDATE;",
                        conn, transaction))
                    {
                        cmd.Parameters.AddWithValue(
                            "@PrescriptionID", prescriptionId);

                        object result = cmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                            throw new InvalidOperationException(
                                "Prescription not found.");

                        string currentStatus =
                            Convert.ToString(result).Trim();

                        if (currentStatus != "1" &&
                            !currentStatus.Equals(
                                "Pending",
                                StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException(
                                "This prescription has already been processed. " +
                                "Current status: " + currentStatus);
                        }
                    }

                    // 1. إنشاء الجدول المؤقت
                    conn.ExecuteNonQuery(@"
                        CREATE TEMPORARY TABLE TempDispensed
(
    DetailsID INT PRIMARY KEY,
    DispensedQty DECIMAL(12,3) NOT NULL,
    IsDispensed BIT NOT NULL
)", transaction);

                    // 2. نقل البيانات عبر SqlBulkCopy
                    string insertTempQuery = @"
                            INSERT INTO TempDispensed
                            (DetailsID, DispensedQty, IsDispensed)
                            VALUES (@DetailsID, @DispensedQty, @IsDispensed)";

                    using (MySqlCommand cmd = new MySqlCommand(
                        insertTempQuery, conn, transaction))
                    {
                        cmd.Parameters.Add("@DetailsID", MySqlDbType.Int32);
                        cmd.Parameters.Add("@DispensedQty", MySqlDbType.Decimal);
                        cmd.Parameters.Add("@IsDispensed", MySqlDbType.Byte);

                        foreach (DataRow row in dtDispensedItems.Rows)
                        {
                            cmd.Parameters["@DetailsID"].Value =
                                Convert.ToInt32(row["PrescriptionDetailID"]);

                            cmd.Parameters["@DispensedQty"].Value =
                                Convert.ToDecimal(row["DispensedQuantity"]);

                            cmd.Parameters["@IsDispensed"].Value =
                                Convert.ToBoolean(row["IsDispensed"]) ? 1 : 0;

                            cmd.ExecuteNonQuery();
                        }
                    }
                    // 3. تحديث الجدول الأصلي
                    string updateQuery = @"
                            UPDATE PrescriptionDetails PD
                            INNER JOIN TempDispensed T
                                ON PD.PrescriptionDetailID = T.DetailsID
                            SET
                                PD.DispensedQuantity = T.DispensedQty,
                                PD.IsDispensed = T.IsDispensed
                            WHERE PD.PrescriptionID = @PrescriptionID;";

                    using (MySqlCommand cmd = new MySqlCommand(
                        updateQuery, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@PrescriptionID", prescriptionId);
                        cmd.ExecuteNonQuery();
                    }

                    if (!UpdatePrescriptionStatus(prescriptionId, 2, transaction))
                    {
                        throw new Exception("Failed to update prescription status.");
                    }


                    decimal medicineRevenue = 0m;

                    string medicineTotalQuery = @"
                            SELECT
                                COALESCE(
                                    SUM(
                                        (
                                            PD.DispensedQuantity *
                                            PD.SavedMedicinePrice
                                        )
                                        - COALESCE(PD.DiscountAmount, 0)
                                    ),
                                    0
                                ) AS MedicineRevenue
                            FROM PrescriptionDetails PD
                            WHERE PD.PrescriptionID = @PrescriptionID
                              AND PD.IsDispensed = 1
                              AND PD.DispensedQuantity > 0;";

                    using (MySqlCommand cmd = new MySqlCommand(
                        medicineTotalQuery,
                        conn,
                        transaction))
                    {
                        cmd.Parameters.AddWithValue(
                            "@PrescriptionID", prescriptionId);

                        medicineRevenue = Convert.ToDecimal(
                            cmd.ExecuteScalar());
                    }


                    int BillID = 0;

                    if (VisitID.HasValue && VisitID.Value != -1)
                    {
                        // Check whether a non-cancelled bill already exists for this visit.
                        string selectBill = @"
                                SELECT BillID
                                FROM Bills
                                WHERE VisitID = @VisitID
                                  AND PaymentStatus != 4
                                LIMIT 1
                                FOR UPDATE;";

                        using (MySqlCommand cmdSelect =
                            new MySqlCommand(selectBill, conn, transaction))
                        {
                            cmdSelect.Parameters.AddWithValue("@VisitID", VisitID.Value);

                            object result = cmdSelect.ExecuteScalar();

                            if (result != null && result != DBNull.Value)
                            {
                                BillID = Convert.ToInt32(result);

                                // Existing bill: update its payment status.
                                clsBillingServiceData.UpdatePaymentStatus(
                                    VisitID.Value, 1, transaction);
                            }
                        }
                    }

                    // If no existing bill is found, create a new bill.
                    if (BillID == 0)
                    {
                        string insertBill = @"
                                INSERT INTO Bills
                                (
                                    VisitID,
                                    PaymentStatus,
                                    BillDate,
                                    CreatedByUserID
                                )
                                VALUES
                                (
                                    @VisitID,
                                    0,
                                    NOW(),
                                    @UID
                                );

                                SELECT LAST_INSERT_ID();";

                        using (MySqlCommand cmdBill =
                            new MySqlCommand(insertBill, conn, transaction))
                        {
                            cmdBill.Parameters.AddWithValue("@UID", userId);

                            cmdBill.Parameters.AddWithValue(
                                "@VisitID",
                                (VisitID == -1 || VisitID == null)
                                    ? (object)DBNull.Value
                                    : VisitID.Value);

                            BillID = Convert.ToInt32(cmdBill.ExecuteScalar());

                            clsBillingServiceData.UpdateBillNumber(
                                BillID, transaction);
                        }
                    }

                    string linkPresc = "UPDATE Prescriptions SET BillID = @BillID WHERE PrescriptionID = @PID";
                    using (MySqlCommand cmdLink = new MySqlCommand(linkPresc, conn, transaction))
                    {
                        cmdLink.Parameters.AddWithValue("@BillID", BillID);
                        cmdLink.Parameters.AddWithValue("@PID", prescriptionId);
                        cmdLink.ExecuteNonQuery();
                    }
                    // Recalculate the bill total after linking the prescription.
                    decimal billSubtotal = 0m;

                    string getBillSubtotal = @"
    SELECT COALESCE(Subtotal, 0)
    FROM view_billsummaries
    WHERE BillID = @BillID;";

                    using (MySqlCommand cmdTotal = new MySqlCommand(
                        getBillSubtotal, conn, transaction))
                    {
                        cmdTotal.Parameters.AddWithValue("@BillID", BillID);

                        object result = cmdTotal.ExecuteScalar();

                        if (result != null && result != DBNull.Value)
                            billSubtotal = Convert.ToDecimal(result);
                    }

                    // Save the complete invoice total, including medicines.
                    string updateBillTotal = @"
    UPDATE Bills
    SET TotalAmount = @TotalAmount
    WHERE BillID = @BillID;";

                    using (MySqlCommand cmdUpdateTotal = new MySqlCommand(
                        updateBillTotal, conn, transaction))
                    {
                        cmdUpdateTotal.Parameters.AddWithValue(
                            "@TotalAmount", billSubtotal);

                        cmdUpdateTotal.Parameters.AddWithValue("@BillID", BillID);

                        cmdUpdateTotal.ExecuteNonQuery();
                    }
                    //string updateStockQuery = @"
                    //            UPDATE M
                    //            SET M.CurrentStock = M.CurrentStock - T.DispensedQty
                    //            FROM Medicines M
                    //            INNER JOIN PrescriptionDetails PD ON M.MedicineID = PD.MedicineID
                    //            INNER JOIN #TempDispensed T ON PD.PrescriptionDetailID = T.DetailsID
                    //            WHERE T.IsDispensed = 1 AND T.DispensedQty > 0;";

                    ////using (MySqlCommand cmdUpdateStock = new MySqlCommand(updateStockQuery, conn, transaction))
                    ////{
                    ////    cmdUpdateStock.ExecuteNonQuery();
                    ////}

                    // ب. تسجيل حركة الصرف بالسالب في جدول InventoryTransactions للرقابة والتدقيق
                    string insertTransactionQuery = @"
                                    INSERT INTO InventoryTransactions (MedicineID, QuantityChange, ReferenceID, TransactionDate, UserID)
                                    SELECT 
                                        PD.MedicineID,
                                        -T.DispensedQty,  -- الإشارة بالسالب لأنها حركة صرف (نقص في المخزن)
                                        @BillID,          -- المرجع هنا هو رقم الفاتورة التي تم ربطها
                                        NOW(),
                                        @UserID
                                    FROM TempDispensed T
                                    INNER JOIN PrescriptionDetails PD ON T.DetailsID = PD.PrescriptionDetailID
                                    WHERE T.IsDispensed = 1 AND T.DispensedQty > 0;";

                    using (MySqlCommand cmdInsertTrans = new MySqlCommand(insertTransactionQuery, conn, transaction))
                    {
                        cmdInsertTrans.Parameters.AddWithValue("@BillID", BillID);
                        cmdInsertTrans.Parameters.AddWithValue("@UserID", userId);
                        cmdInsertTrans.ExecuteNonQuery();
                    }
                    string transactionId = BillID.ToString();

                    foreach (DataRow row in dtDispensedItems.Rows)
                    {
                        int detailsId = Convert.ToInt32(
                            row["PrescriptionDetailID"]);

                        decimal dispensedQty = Convert.ToDecimal(
                            row["DispensedQuantity"]);

                        bool isDispensed = Convert.ToBoolean(
                            row["IsDispensed"]);

                        if (!isDispensed || dispensedQty <= 0)
                            continue;

                        string itemQuery = @"
                                SELECT
                                    PD.MedicineID,
                                    IFNULL(I.cost_price, 0) AS CostPrice,
                                    IFNULL(I.sales_price, 0) AS SalesPrice
                                FROM PrescriptionDetails PD
                                INNER JOIN tbl_items I
                                    ON I.id = PD.MedicineID
                                WHERE PD.PrescriptionDetailID = @DetailsID
                                LIMIT 1;";

                        using (MySqlCommand cmd = new MySqlCommand(
                            itemQuery, conn, transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@DetailsID", detailsId);

                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new Exception(
                                        $"Medicine item not found for detail {detailsId}");

                                int itemId = Convert.ToInt32(
                                    reader["MedicineID"]);

                                decimal costPrice = Convert.ToDecimal(
                                    reader["CostPrice"]);

                                decimal salesPrice = Convert.ToDecimal(
                                    reader["SalesPrice"]);

                                // Close the reader before executing another command.
                                reader.Close();

                                CommonInsert.InsertItemTransactionWithTransaction(
                                    conn,
                                    transaction,
                                    DateTime.Now,
                                    "Prescription Dispense",
                                    transactionId,
                                    itemId.ToString(),
                                    costPrice.ToString(
                                        System.Globalization.CultureInfo.InvariantCulture),
                                    "0", // qtyIn
                                    salesPrice.ToString(
                                        System.Globalization.CultureInfo.InvariantCulture),
                                    dispensedQty.ToString(
                                        System.Globalization.CultureInfo.InvariantCulture), // qtyOut
                                    "0", // qtyInc
                                    $"Medicine dispensed against Bill #{BillID}",
                                    "1", // warehouseId
                                    "0", // batchId
                                    "0", // unitId
                                    "1", // factor
                                    dispensedQty.ToString(
                                        System.Globalization.CultureInfo.InvariantCulture) // qtyDisplay
                                );
                            }
                        }
                    }

                    // Resolve these account IDs from your configured
                    // Chart of Accounts before calling SendToCashier.
                    // Do not hardcode guessed IDs.
                    //int receivableAccountID = 0;
                    //int medicineRevenueAccountID = 0;

                    // Both account IDs must be configured.
                    // This example intentionally fails until configured.
                    InsertMedicineSalesJournal(
                        conn,
                        transaction,
                        BillID,
                        VisitID ?? 0,
                        prescriptionId,
                        medicineRevenue,
                        receivableAccountID,
                        medicineRevenueAccountID,
                        userId);


                    if (VisitID.HasValue && VisitID.Value > 0)
                    {
                        decimal serviceRevenue = 0m;

                        string serviceTotalQuery = @"
        SELECT COALESCE(
            SUM(
                (VS.SavedServicePrice * VS.Quantity)
                - VS.Discount
            ), 0
        )
        FROM VisitServices VS
        WHERE VS.VisitID = @VisitID;";

                        using (MySqlCommand cmd = new MySqlCommand(
                            serviceTotalQuery,
                            conn,
                            transaction))
                        {
                            cmd.Parameters.AddWithValue(
                                "@VisitID", VisitID.Value);

                            serviceRevenue = Convert.ToDecimal(
                                cmd.ExecuteScalar());
                        }

                        InsertServiceRevenueJournal(
                            conn,
                            transaction,
                            BillID,
                            VisitID.Value,
                            serviceRevenue,
                            receivableAccountID,
                            serviceRevenueAccountID,
                            userId);
                    }
                    transaction.Commit();
                    return true;

                }
                catch (Exception ex)
                {
                    try
                    {
                        transaction.Rollback();
                    }
                    catch
                    {
                        // Preserve the original exception.
                    }

                    System.Diagnostics.Debug.WriteLine(
                        "SendToCashier ERROR: " + ex.ToString());

                    throw;
                }
                finally
                {
                    try {
                        using (MySqlCommand cmd = new MySqlCommand("DROP TEMPORARY TABLE IF EXISTS TempDispensed", conn, transaction))
                        {
                            cmd.ExecuteNonQuery();
                        }
                    }
                    catch { }
                }
            }
        }

        public static bool ConfirmDispensing(int prescriptionId)
        {
            if (prescriptionId <= 0)
                return false;

            using (MySqlConnection connection =
                ClinicDatabase.GetConnection())
            {
                connection.Open();

                string query = @"
            UPDATE prescriptions
            SET PrescriptionStatus = 'Dispensed'
            WHERE PrescriptionID = @PrescriptionID
              AND BillID IS NOT NULL
              AND TRIM(PrescriptionStatus) IN
              (
                  '3',
                  'Ready For Dispensing'
              );";

                using (MySqlCommand command =
                    new MySqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue(
                        "@PrescriptionID", prescriptionId);

                    return command.ExecuteNonQuery() == 1;
                }
            }
        }
        public static bool IsPrescriptionPending(int prescriptionID)
        {
            using (MySqlConnection connection =
                ClinicDatabase.GetConnection())
            {
                const string query = @"
            SELECT COUNT(*)
            FROM prescriptions
            WHERE PrescriptionID = @PrescriptionID
              AND PrescriptionStatus IN ('1', 'Pending');";

                using (MySqlCommand cmd =
                    new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue(
                        "@PrescriptionID", prescriptionID);

                    connection.Open();

                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }

        private static void InsertMedicineSalesJournal(
            MySqlConnection connection,
            MySqlTransaction transaction,
            int billID,
            int visitID,
            int prescriptionID,
            decimal medicineRevenue,
            int receivableAccountID,
            int medicineRevenueAccountID,
            int userID)
        {
            if (medicineRevenue <= 0)
                return;

            if (receivableAccountID <= 0 ||
                medicineRevenueAccountID <= 0)
            {
                throw new InvalidOperationException(
                    "Medicine journal accounts are not configured.");
            }

            if (receivableAccountID == medicineRevenueAccountID)
            {
                throw new InvalidOperationException(
                    "Receivable and revenue accounts must differ.");
            }

            string amount = medicineRevenue.ToString(
                System.Globalization.CultureInfo.InvariantCulture);

            string transactionID = billID.ToString();

            string description =
                $"Medicine sales for Bill #{billID}, " +
                $"Prescription #{prescriptionID}";

            DateTime journalDate = DateTime.Now;

            // DEBIT: Accounts Receivable
            CommonInsert.InsertTransactionEntryWithTransaction(
                connection,
                transaction,
                journalDate,
                receivableAccountID.ToString(),
                amount,
                "0",
                transactionID,
                visitID.ToString(),
                "Medicine Sales",
                description,
                userID,
                journalDate);

            // CREDIT: Medicine Sales Revenue
            CommonInsert.InsertTransactionEntryWithTransaction(
                connection,
                transaction,
                journalDate,
                medicineRevenueAccountID.ToString(),
                "0",
                amount,
                transactionID,
                "0",
                "Medicine Sales",
                description,
                userID,
                journalDate);
        }


        public static void InsertServiceRevenueJournal(
            MySqlConnection connection,
            MySqlTransaction transaction,
            int billID,
            int visitID,
            decimal serviceAmount,
            int receivableAccountID,
            int serviceRevenueAccountID,
            int userID)
        {
            if (serviceAmount <= 0)
                return;

            if (receivableAccountID <= 0 ||
                serviceRevenueAccountID <= 0)
            {
                throw new InvalidOperationException(
                    "Service revenue accounts are not configured.");
            }

            if (receivableAccountID == serviceRevenueAccountID)
            {
                throw new InvalidOperationException(
                    "Receivable and revenue accounts must differ.");
            }

            string amount = serviceAmount.ToString(
                System.Globalization.CultureInfo.InvariantCulture);

            string transactionID = billID.ToString();

            string description =
                $"Service revenue for Bill #{billID}";

            DateTime journalDate = DateTime.Now;

            // DEBIT: Accounts Receivable
            CommonInsert.InsertTransactionEntryWithTransaction(
                connection,
                transaction,
                journalDate,
                receivableAccountID.ToString(),
                amount,
                "0",
                transactionID,
                visitID.ToString(),
                "Service Sales",
                description,
                userID,
                journalDate);

            // CREDIT: Service Revenue
            CommonInsert.InsertTransactionEntryWithTransaction(
                connection,
                transaction,
                journalDate,
                serviceRevenueAccountID.ToString(),
                "0",
                amount,
                transactionID,
                "0",
                "Service Sales",
                description,
                userID,
                journalDate);
        }

    }
}
