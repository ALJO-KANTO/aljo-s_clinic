using System;
using System.Collections.Generic;
using System.Data;
using MySql.Data.MySqlClient;
namespace Clinic_DataAccess
{
    // ISOLATED TEST LEDGER ONLY. Not a replacement for central clinic billing/accounting.
    public sealed class RadiologySandboxBilling : IRadiologyBillingGateway
    {
        private static MySqlCommand Cmd(MySqlConnection c, MySqlTransaction t, string sql, params object[] args)
        { var cmd = new MySqlCommand(sql, c, t); for (int i = 0; i < args.Length; i += 2) cmd.Parameters.AddWithValue((string)args[i], args[i + 1] ?? DBNull.Value); return cmd; }
        public IDictionary<int, RadiologyBill> GetBills(int[] ids)
        {
            var result = new Dictionary<int, RadiologyBill>(); if (ids.Length == 0) return result;
            using (var c = ClinicDatabase.GetConnection()) { c.Open(); using (var cmd = Cmd(c, null, @"SELECT b.RequestID,b.BillID,b.Total,COALESCE(p.Paid,0) Paid,COALESCE(p.PaidToday,0) PaidToday FROM xr_sandbox_bills b LEFT JOIN (SELECT BillID,SUM(Amount) Paid,MAX(DATE(PaidAt)=CURDATE()) PaidToday FROM xr_sandbox_payments GROUP BY BillID) p ON p.BillID=b.BillID WHERE b.RequestID IN (" + string.Join(",", ids) + ")")) using (var r = cmd.ExecuteReader()) while (r.Read()) { decimal total = Convert.ToDecimal(r["Total"]), paid = Convert.ToDecimal(r["Paid"]); result.Add(Convert.ToInt32(r["RequestID"]), new RadiologyBill { BillID = Convert.ToInt32(r["BillID"]), Total = total, Paid = paid, Status = paid == total ? "Paid" : paid == 0 ? "Unpaid" : "Partial", PaidToday = Convert.ToBoolean(r["PaidToday"]) }); } }
            return result;
        }
        public int GetOrCreateBill(int requestId, decimal price, int userId)
        {
            if (price < 0 || price != Math.Round(price, 2) || userId <= 0) throw new ArgumentException("Invalid bill amount or user.");
            using (var c = ClinicDatabase.GetConnection()) { c.Open(); using (var t = c.BeginTransaction()) { using (var cmd = Cmd(c, t, @"INSERT INTO xr_sandbox_bills(RequestID,Total,CreatedBy) VALUES(@r,@p,@u) ON DUPLICATE KEY UPDATE BillID=LAST_INSERT_ID(BillID)", "@r", requestId, "@p", price, "@u", userId)) cmd.ExecuteNonQuery(); int id; using (var cmd = Cmd(c, t, "SELECT BillID FROM xr_sandbox_bills WHERE RequestID=@r", "@r", requestId)) id = Convert.ToInt32(cmd.ExecuteScalar()); t.Commit(); return id; } }
        }
        public DataTable GetPaymentHistory(int billId)
        { return ClinicDatabase.ExecuteDataTable("SELECT PaymentID,BillID,Amount,Method,Reference,PaidAt,ReceivedBy FROM xr_sandbox_payments WHERE BillID=@id ORDER BY PaymentID DESC", new MySqlParameter("@id", billId)); }
        public void RecordPayment(int billId, decimal amount, string method, string reference, int userId, string operationId)
        {
            if (amount <= 0 || amount != Math.Round(amount, 2) || userId <= 0 || string.IsNullOrWhiteSpace(operationId)) throw new ArgumentException("Invalid payment.");
            if (method != "Cash" && method != "Card" && method != "Bank Transfer") throw new ArgumentException("Invalid payment method.");
            if (method != "Cash" && string.IsNullOrWhiteSpace(reference)) throw new ArgumentException("Payment reference is required.");
            using (var c = ClinicDatabase.GetConnection())
            {
                c.Open(); using (var t = c.BeginTransaction(IsolationLevel.ReadCommitted))
                {
                    decimal total; using (var cmd = Cmd(c, t, "SELECT Total FROM xr_sandbox_bills WHERE BillID=@id FOR UPDATE", "@id", billId)) { var v = cmd.ExecuteScalar(); if (v == null) throw new InvalidOperationException("Bill not found."); total = Convert.ToDecimal(v); }
                    using (var cmd = Cmd(c, t, "SELECT BillID,Amount,Method,Reference,ReceivedBy FROM xr_sandbox_payments WHERE OperationID=@op", "@op", operationId)) using (var r = cmd.ExecuteReader()) { if (r.Read()) { if (Convert.ToInt32(r[0]) != billId || Convert.ToDecimal(r[1]) != amount || Convert.ToString(r[2]) != method || Convert.ToString(r[3]) != (reference ?? "") || Convert.ToInt32(r[4]) != userId) throw new InvalidOperationException("Payment operation conflict."); r.Close(); t.Commit(); return; } }
                    decimal paid; using (var cmd = Cmd(c, t, "SELECT COALESCE(SUM(Amount),0) FROM xr_sandbox_payments WHERE BillID=@id", "@id", billId)) paid = Convert.ToDecimal(cmd.ExecuteScalar());
                    if (amount > total - paid) throw new InvalidOperationException("Payment exceeds balance.");
                    using (var cmd = Cmd(c, t, @"INSERT INTO xr_sandbox_payments(BillID,Amount,Method,Reference,ReceivedBy,OperationID) VALUES(@id,@a,@m,@r,@u,@op)", "@id", billId, "@a", amount, "@m", method, "@r", reference ?? "", "@u", userId, "@op", operationId)) cmd.ExecuteNonQuery(); t.Commit();
                }
            }
        }
    }
}
