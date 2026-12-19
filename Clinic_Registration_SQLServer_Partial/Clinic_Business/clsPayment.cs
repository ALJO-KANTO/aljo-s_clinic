using Clinic_Common;
using Clinic_DataAccess;
using System;

namespace Clinic_Business
{
    public class clsPayment
    {
        public int PaymentID { get; set; }
        public int BillID { get; set; }
        public decimal PaymentAmount { get; set; }
        public decimal DiscountedTotal { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentMethod { get; set; }
        public int CreatedByUserID { get; set; }
        public enPaymetnStatus Status { get; set; }
        public int DebitAccountID { get; set; }
        public int CreditAccountID { get; set; }

        public clsPayment()
        {
            PaymentID = -1;
            BillID = -1;
            CreatedByUserID = -1;
            PaymentAmount = 0m;
            DiscountedTotal = 0m;
            PaymentDate = DateTime.Now;
            PaymentMethod = "Cash";
            DebitAccountID = -1;
            CreditAccountID = -1;
        }

        private bool _AddPayment()
        {
            return clsPaymentData.AddPaymentAndSetStatus(
                BillID,
                PaymentAmount,
                PaymentMethod,
                CreatedByUserID,
                (byte)Status,
                DebitAccountID,
                CreditAccountID,
                DiscountedTotal);
        }

        public bool Save()
        {
            return _AddPayment();
        }
    }
}
