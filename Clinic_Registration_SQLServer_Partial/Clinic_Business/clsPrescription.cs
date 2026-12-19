using Clinic_DataAccess;
using Clinic_DataAccess.SaveMySqlException;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
using MySql.Data.MySqlClient;
namespace Clinic_Business
{
    public class clsPrescription
    {
        public enum enMode { AddNew = 1, Update = 2 }
        private enMode _Mode = enMode.AddNew;

        public int PrescriptionID { get; set; }
        public DateTime PrescriptionDate { get; set; }
        public int? VisitID { get; set; }
        public string PrescriptionNotes { get; set; }

        public byte PrescriptionStatus { get; set; }
        public enum enPrescriptionStatus : byte
        {
            Pending = 1,
            WaitingForPayment = 2,
            ReadyForDispensing = 3,
            Dispensed = 4,
            PartiallyDispensed = 5,
            Cancelled = 6
        }

        public byte Prescriptiontype { get; set; }

        public enum enPrescriptionType : byte
        {
            DoctorPrescription = 1,  // وصفة قادمة من الطبيب
            PharmacyDirect = 2       // وصفة يتم إنشاؤها مباشرة في الصيدلية
        }

        public DataTable dtMedicines { get; set; }

        public clsPrescription()
        {
            this.PrescriptionID = -1;
            this.PrescriptionNotes = string.Empty;
            this.PrescriptionDate = DateTime.Now;

            this.VisitID = null;

            this.PrescriptionStatus =
                (byte)enPrescriptionStatus.Pending;

            this.Prescriptiontype =
                (byte)enPrescriptionType.DoctorPrescription;

            InitializePrescriptionsTable();

            _Mode = enMode.AddNew;
        }

        public clsPrescription(int PrescriptionID, int VisitID, string PrescriptionNotes, DateTime PrescriptionDate, byte PrescriptionStatus)
        {
            this.PrescriptionID = PrescriptionID;
            this.PrescriptionNotes = PrescriptionNotes;
            this.VisitID = VisitID;
            this.PrescriptionDate = PrescriptionDate;
            this.PrescriptionStatus = PrescriptionStatus;
            this.dtMedicines = GetVisitMedicines();
            if (dtMedicines.Rows.Count > 0)
            {
                if (!dtMedicines.Columns.Contains("Total"))
                {
                    dtMedicines.Columns.Add("Total", typeof(decimal), "(SavedMedicinePrice * Quantity)+TaxRate - DiscountAmount");

                }
            }
            else
                InitializePrescriptionsTable();

                _Mode = enMode.Update;
        }

        public void InitializePrescriptionsTable()
        {
            dtMedicines = new DataTable();

            dtMedicines.Columns.Add(
                "MedicineID", typeof(int));

            dtMedicines.Columns.Add(
                "Quantity", typeof(decimal)).DefaultValue = 1m;

            dtMedicines.Columns.Add(
                "Dosage", typeof(string));

            dtMedicines.Columns.Add(
                "Frequency", typeof(string));

            dtMedicines.Columns.Add(
                "Instructions", typeof(string));

            dtMedicines.Columns.Add(
                "DiscountAmount", typeof(decimal)).DefaultValue = 0m;

            dtMedicines.Columns.Add(
                "SavedMedicineName", typeof(string));

            dtMedicines.Columns.Add(
                "SavedMedicinePrice", typeof(decimal)).DefaultValue = 0m;

            dtMedicines.Columns.Add(
                "TaxRate", typeof(decimal)).DefaultValue = 0m;

            string expression =
                "((SavedMedicinePrice * Quantity) - DiscountAmount) " +
                "* (1 + (TaxRate / 100))";

            dtMedicines.Columns.Add(
                "Total", typeof(decimal), expression);
        }
        private bool _AddNewPrescription()
        {
            if (dtMedicines == null ||
                dtMedicines.Rows.Count == 0)
            {
                throw new InvalidOperationException(
                    "Please add at least one medicine.");
            }

            if (Prescriptiontype ==
                (byte)enPrescriptionType.DoctorPrescription)
            {
                if (!VisitID.HasValue || VisitID.Value <= 0)
                {
                    throw new InvalidOperationException(
                        "A valid patient visit is required.");
                }
            }
            else if (Prescriptiontype ==
                (byte)enPrescriptionType.PharmacyDirect)
            {
                if (VisitID.HasValue && VisitID.Value <= 0)
                    VisitID = null;
            }
            else
            {
                throw new InvalidOperationException(
                    "Invalid prescription type.");
            }

            this.PrescriptionID =
                clsPrescriptionData.SavePrescription(
                    VisitID,
                    PrescriptionNotes,
                    PrescriptionDate,
                    dtMedicines,
                    (byte)enPrescriptionStatus.Pending,
                    Prescriptiontype);

            return this.PrescriptionID > 0;
        }
        private bool _UpdatePrescription()
        {
            if (PrescriptionID <= 0)
                return false;

            if (!VisitID.HasValue || VisitID.Value <= 0)
                return false;

            if (!IsPrescriptionPending())
            {
                throw new InvalidOperationException(
                    "Only pending prescriptions can be edited.");
            }

            return clsPrescriptionData.UpdatePrescription(
                PrescriptionID,
                VisitID,
                PrescriptionNotes,
                PrescriptionDate,
                PrescriptionStatus,
                dtMedicines);
        }

        public static clsPrescription Find(int VisitID)
        {
            int PrescriptionID = -1;

            DateTime PrescriptionDate = DateTime.Now;
            string PrescriptionNotes = string.Empty;
            byte PrescriptionStatus = 1;
            if (clsPrescriptionData.Find(VisitID, ref PrescriptionID, ref PrescriptionNotes, ref PrescriptionDate, ref PrescriptionStatus))
                return new clsPrescription(PrescriptionID, VisitID, PrescriptionNotes, PrescriptionDate, PrescriptionStatus);
            else
                return null;


        }
        public static bool ConfirmDispensing(int prescriptionId)
        {
            return clsPrescriptionData.ConfirmDispensing(
                prescriptionId);
        }
        public static DataTable GetAllActivePrescriptions()
        {
            return clsPrescriptionData.GetAllActivePrescriptions();
        }
        public static bool DeletePrescription(int prescriptionID)
        {
            return clsPrescriptionData.DeletePrescription(prescriptionID);
        }
        public static DataTable GetAllPrescriptionDetails()
        {
            return clsPrescriptionData.GetAllPrescriptionDetails();
        }

        public static DataTable GetAllPrescriptionRecords()
        {
            return clsPrescriptionData.GetAllPrescriptionRecords();
        }

        public static DataTable GetPrescriptionItemsRaw(int PrescriptID)
        {
            return clsPrescriptionData.GetPrescriptionItemsRaw(PrescriptID);
        }

        public static bool UpdatePrescriptionStatus(int prescriptionId, enPrescriptionStatus newStatus)
        {
            return clsPrescriptionData.UpdatePrescriptionStatus(prescriptionId,(byte) newStatus);
        }
        public bool Save()
        {
            switch (_Mode)
            {
                case enMode.AddNew:
                    if (_AddNewPrescription())
                    {
                        _Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdatePrescription();
                default:
                    return false;
            }
        }
        public static bool IsPrescriptionPending(int prescriptionId)
        {
            return clsPrescriptionData.IsPrescriptionPending(
                prescriptionId);
        }
        private DataTable GetVisitMedicines()
        {

            return clsPrescriptionData.GetVisitMedicines(this.VisitID);
        }

        public static decimal GetPrescriptionTotalForCashier(int PrescriptionID)
        {
            return clsPrescriptionData.GetPrescriptionTotalForCashier(PrescriptionID);
        }

        public static bool SendToCashier(int PrescriptionID,DataTable dtDispensedItems,int ?VisitID, int userId,int receivableAccountID,
        int medicineRevenueAccountID, int serviceRevenueAccountID)
        {
            return clsPrescriptionData.SendToCashier(PrescriptionID, dtDispensedItems,VisitID, userId,  receivableAccountID,
         medicineRevenueAccountID, serviceRevenueAccountID);
        }

        public  bool IsPrescriptionPending()
        {
           return clsPrescriptionData.IsPrescriptionPending(this.PrescriptionID);
        }

    }
}