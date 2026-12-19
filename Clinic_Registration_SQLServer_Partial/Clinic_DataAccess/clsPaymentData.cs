using Clinic_DataAccess.SaveMySqlException;
using System;
using MySql.Data.MySqlClient;

namespace Clinic_DataAccess
{
    public class clsPaymentData
    {
        public static bool AddPaymentAndSetStatus(
            int billID,
            decimal paymentAmount,
            string paymentMethod,
            int userID,
            byte newStatus,
            int debitAccountId,
            int creditAccountId,
            decimal discountedTotal)
        {
            if (billID <= 0)
                throw new ArgumentException("Invalid Bill ID.");
            if (paymentAmount < 0m)
                throw new ArgumentException("Payment amount cannot be negative.");
            if (discountedTotal < 0m)
                throw new ArgumentException("Invoice total cannot be negative.");

            bool hasPayment = paymentAmount > 0m;
            string methodName = null;
            string journalType = null;

            if (hasPayment)
            {
                if (debitAccountId <= 0 || creditAccountId <= 0)
                    throw new ArgumentException("Invalid accounting account IDs.");
                if (debitAccountId == creditAccountId)
                    throw new ArgumentException("Debit and credit accounts cannot be the same.");

                switch ((paymentMethod ?? string.Empty).Trim().ToLowerInvariant())
                {
                    case "cash": methodName = "Cash"; journalType = "By Cash"; break;
                    case "bank": methodName = "Bank"; journalType = "By Bank"; break;
                    case "credit card": methodName = "Credit Card"; journalType = "By Credit Card"; break;
                    case "insurance": methodName = "Insurance"; journalType = "By Insurance"; break;
                    default: throw new InvalidOperationException("Unsupported payment method: " + paymentMethod);
                }
            }

            using (MySqlConnection connection = new MySqlConnection(clsDataAccessSettings.ConnectionString))
            {
                connection.Open();
                using (MySqlTransaction transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int? visitID = null;
                        const string lockBillQuery = @"
SELECT BillID, VisitID
FROM bills
WHERE BillID = @BillID
FOR UPDATE;";
                        using (MySqlCommand cmd = new MySqlCommand(lockBillQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BillID", billID);
                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new InvalidOperationException("Bill not found: " + billID);
                                visitID = reader["VisitID"] == DBNull.Value
                                    ? (int?)null : Convert.ToInt32(reader["VisitID"]);
                            }
                        }

                        // Read the paid amount from the payments table, not from the summary view.
                        decimal paidBefore;
                        const string paidQuery = @"
SELECT COALESCE(SUM(PaymentAmount), 0)
FROM payments
WHERE BillID = @BillID;";
                        using (MySqlCommand cmd = new MySqlCommand(paidQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BillID", billID);
                            paidBefore = Convert.ToDecimal(cmd.ExecuteScalar());
                        }

                        if (discountedTotal < paidBefore)
                        {
                            throw new InvalidOperationException(
                                "The discounted invoice total cannot be less than the amount already paid (" + paidBefore.ToString("N2") + ").");
                        }

                        decimal balanceBeforePayment = discountedTotal - paidBefore;
                        if (paymentAmount > balanceBeforePayment)
                        {
                            throw new InvalidOperationException(
                                "Payment exceeds outstanding balance. Remaining balance: " + balanceBeforePayment.ToString("N2"));
                        }

                        // Insert a payment row only when money is actually received.
                        if (hasPayment)
                        {
                            const string insertPayment = @"
INSERT INTO payments
(
    BillID, PaymentAmount, PaymentDate, PaymentMethod,
    DebitAccountID, CreatedByUserID
)
VALUES
(
    @BillID, @PaymentAmount, NOW(), @PaymentMethod,
    @DebitAccountID, @UserID
);";
                            using (MySqlCommand cmd = new MySqlCommand(insertPayment, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@BillID", billID);
                                cmd.Parameters.AddWithValue("@PaymentAmount", paymentAmount);
                                cmd.Parameters.AddWithValue("@PaymentMethod", methodName);
                                cmd.Parameters.AddWithValue("@DebitAccountID", debitAccountId);
                                cmd.Parameters.AddWithValue("@UserID", userID);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        decimal totalPaid = paidBefore + paymentAmount;
                        string statusText = totalPaid >= discountedTotal
                            ? "Paid"
                            : totalPaid > 0m ? "Partial" : "Pending";

                        const string updateBill = @"
UPDATE bills
SET TotalAmount = @TotalAmount,
    PaymentStatus = @Status
WHERE BillID = @BillID;";
                        using (MySqlCommand cmd = new MySqlCommand(updateBill, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@TotalAmount", discountedTotal);
                            cmd.Parameters.AddWithValue("@Status", statusText);
                            cmd.Parameters.AddWithValue("@BillID", billID);
                            cmd.ExecuteNonQuery();
                        }

                        if (statusText == "Paid")
                        {
                            const string prescriptionQuery = @"
SELECT EXISTS
(
    SELECT 1 FROM prescriptions WHERE BillID = @BillID
);";
                            bool hasPrescriptions;
                            using (MySqlCommand cmd = new MySqlCommand(prescriptionQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@BillID", billID);
                                hasPrescriptions = Convert.ToInt32(cmd.ExecuteScalar()) == 1;
                            }

                            if (hasPrescriptions && !clsPrescriptionData.UpdatePrescriptionStatusByBill(billID, 3, transaction))
                                throw new InvalidOperationException("Failed to update prescription status.");

                            if (visitID.HasValue)
                            {
                                const string checkOutstandingQuery = @"
SELECT COUNT(*)
FROM bills b
LEFT JOIN view_billsummaries bs ON bs.BillID = b.BillID
WHERE b.VisitID = @VisitID
  AND (bs.BillID IS NULL OR bs.BalanceDue > 0);";
                                int outstandingBills;
                                using (MySqlCommand cmd = new MySqlCommand(checkOutstandingQuery, connection, transaction))
                                {
                                    cmd.Parameters.AddWithValue("@VisitID", visitID.Value);
                                    outstandingBills = Convert.ToInt32(cmd.ExecuteScalar());
                                }

                                if (outstandingBills == 0)
                                {
                                    const string updateVisitQuery = @"
UPDATE visits
SET VisitStatus = 'Completed'
WHERE VisitID = @VisitID
  AND VisitStatus = 'Pending_Billing';";
                                    using (MySqlCommand cmd = new MySqlCommand(updateVisitQuery, connection, transaction))
                                    {
                                        cmd.Parameters.AddWithValue("@VisitID", visitID.Value);
                                        cmd.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        // Journal entries are created only for a positive payment.
                        if (hasPayment)
                        {
                            string transactionId = billID.ToString();
                            string journalDescription = "Payment by " + methodName + " for Bill #" + billID;
                            DateTime journalDate = DateTime.Now;
                            string amount = paymentAmount.ToString(System.Globalization.CultureInfo.InvariantCulture);

                            CommonInsert.InsertTransactionEntryWithTransaction(
                                connection, transaction, journalDate,
                                debitAccountId.ToString(), amount, "0",
                                transactionId, "0", journalType,
                                journalDescription, userID, journalDate);

                            CommonInsert.InsertTransactionEntryWithTransaction(
                                connection, transaction, journalDate,
                                creditAccountId.ToString(), "0", amount,
                                transactionId, "0", journalType,
                                journalDescription, userID, journalDate);
                        }

                        transaction.Commit();
                        return true;
                    }
                    catch (Exception ex)
                    {
                        try { transaction.Rollback(); }
                        catch (Exception rollbackEx) { System.Diagnostics.Debug.WriteLine("Payment rollback failed: " + rollbackEx); }

                        if (ex is MySqlException mysqlEx)
                            clsGlobalLogger.LogMySqlException(mysqlEx, clsGlobalLogger.LogLevel.Error, userID);

                        throw new InvalidOperationException(
                            "Failed to save payment/discount for BillID: " + billID + Environment.NewLine + ex.Message, ex);
                    }
                }
            }
        }
    }
}
