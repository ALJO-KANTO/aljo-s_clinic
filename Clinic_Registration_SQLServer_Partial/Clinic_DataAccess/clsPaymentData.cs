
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
                    throw new ArgumentException(
                        "Debit and credit accounts cannot be the same.");

                switch ((paymentMethod ?? string.Empty).Trim().ToLowerInvariant())
                {
                    case "cash":
                        methodName = "Cash";
                        journalType = "By Cash";
                        break;

                    case "bank":
                        methodName = "Bank";
                        journalType = "By Bank";
                        break;

                    case "credit card":
                        methodName = "Credit Card";
                        journalType = "By Credit Card";
                        break;

                    case "insurance":
                        methodName = "Insurance";
                        journalType = "By Insurance";
                        break;

                    default:
                        throw new InvalidOperationException(
                            "Unsupported payment method: " + paymentMethod);
                }
            }

            using (MySqlConnection connection =
                   new MySqlConnection(clsDataAccessSettings.ConnectionString))
            {
                connection.Open();

                using (MySqlTransaction transaction =
                       connection.BeginTransaction())
                {
                    try
                    {
                        int? visitID = null;

                        // Lock the bill and retrieve its linked visit.
                        const string lockBillQuery = @"
SELECT BillID, VisitID
FROM bills
WHERE BillID = @BillID
FOR UPDATE;";

                        using (MySqlCommand cmd =
                               new MySqlCommand(lockBillQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BillID", billID);

                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (!reader.Read())
                                    throw new InvalidOperationException(
                                        "Bill not found: " + billID);

                                visitID = reader["VisitID"] == DBNull.Value
                                    ? (int?)null
                                    : Convert.ToInt32(reader["VisitID"]);
                            }
                        }

                        // Get the actual amount already paid.
                        const string paidQuery = @"
SELECT COALESCE(SUM(PaymentAmount), 0)
FROM payments
WHERE BillID = @BillID;";

                        decimal paidBefore;

                        using (MySqlCommand cmd =
                               new MySqlCommand(paidQuery, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@BillID", billID);
                            paidBefore = Convert.ToDecimal(cmd.ExecuteScalar());
                        }

                        // Validate the discounted invoice total.
                        if (discountedTotal < paidBefore)
                        {
                            throw new InvalidOperationException(
                                "The discounted invoice total cannot be less than " +
                                "the amount already paid (" +
                                paidBefore.ToString("N2") + ").");
                        }

                        decimal balanceBeforePayment =
                            discountedTotal - paidBefore;

                        if (paymentAmount > balanceBeforePayment)
                        {
                            throw new InvalidOperationException(
                                "Payment exceeds outstanding balance. Remaining balance: " +
                                balanceBeforePayment.ToString("N2"));
                        }

                        // Insert payment only when money is actually received.
                        if (hasPayment)
                        {
                            const string insertPayment = @"
INSERT INTO payments
(
    BillID,
    PaymentAmount,
    PaymentDate,
    PaymentMethod,
    DebitAccountID,
    CreatedByUserID
)
VALUES
(
    @BillID,
    @PaymentAmount,
    NOW(),
    @PaymentMethod,
    @DebitAccountID,
    @UserID
);";

                            using (MySqlCommand cmd =
                                   new MySqlCommand(insertPayment, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@BillID", billID);
                                cmd.Parameters.AddWithValue("@PaymentAmount", paymentAmount);
                                cmd.Parameters.AddWithValue("@PaymentMethod", methodName);
                                cmd.Parameters.AddWithValue("@DebitAccountID", debitAccountId);
                                cmd.Parameters.AddWithValue("@UserID", userID);

                                cmd.ExecuteNonQuery();
                            }
                        }

                        // Calculate payment status using the discounted total.
                        decimal totalPaid = paidBefore + paymentAmount;

                        string statusText = totalPaid >= discountedTotal
                            ? "Paid"
                            : totalPaid > 0m
                                ? "Partial"
                                : "Pending";

                        // Save the final discounted invoice amount.
                        const string updateBill = @"
UPDATE bills
SET TotalAmount = @TotalAmount,
    PaymentStatus = @Status
WHERE BillID = @BillID;";

                        using (MySqlCommand cmd =
                               new MySqlCommand(updateBill, connection, transaction))
                        {
                            cmd.Parameters.AddWithValue("@TotalAmount", discountedTotal);
                            cmd.Parameters.AddWithValue("@Status", statusText);
                            cmd.Parameters.AddWithValue("@BillID", billID);

                            cmd.ExecuteNonQuery();
                        }

                        // Update prescription and visit status after full payment.
                        if (statusText == "Paid")
                        {
                            const string prescriptionQuery = @"
SELECT EXISTS
(
    SELECT 1
    FROM prescriptions
    WHERE BillID = @BillID
);";

                            bool hasPrescriptions;

                            using (MySqlCommand cmd =
                                   new MySqlCommand(prescriptionQuery, connection, transaction))
                            {
                                cmd.Parameters.AddWithValue("@BillID", billID);

                                hasPrescriptions =
                                    Convert.ToInt32(cmd.ExecuteScalar()) == 1;
                            }

                            if (hasPrescriptions &&
                                !clsPrescriptionData.UpdatePrescriptionStatusByBill(
                                    billID, 3, transaction))
                            {
                                throw new InvalidOperationException(
                                    "Failed to update prescription status.");
                            }

                            if (visitID.HasValue)
                            {
                                // Check all bills linked to this visit.
                                // Do not use view_billsummaries because its
                                // BalanceDue calculation does not account
                                // correctly for invoice discounts.
                                const string checkOutstandingQuery = @"
SELECT COUNT(*)
FROM bills b
LEFT JOIN
(
    SELECT
        BillID,
        SUM(PaymentAmount) AS TotalPaid
    FROM payments
    GROUP BY BillID
) p ON p.BillID = b.BillID
WHERE b.VisitID = @VisitID
AND GREATEST(
    COALESCE(b.TotalAmount, 0) -
    COALESCE(p.TotalPaid, 0),
    0
) > 0.009;";

                                int outstandingBills;

                                using (MySqlCommand cmd =
                                       new MySqlCommand(
                                           checkOutstandingQuery,
                                           connection,
                                           transaction))
                                {
                                    cmd.Parameters.AddWithValue(
                                        "@VisitID", visitID.Value);

                                    outstandingBills =
                                        Convert.ToInt32(cmd.ExecuteScalar());
                                }

                                // Complete the visit only when every linked
                                // bill has been fully paid.
                                if (outstandingBills == 0)
                                {
                                    const string updateVisitQuery = @"
UPDATE visits
SET VisitStatus = 'Completed'
WHERE VisitID = @VisitID
AND VisitStatus = 'Pending_Billing';";

                                    using (MySqlCommand cmd =
                                           new MySqlCommand(
                                               updateVisitQuery,
                                               connection,
                                               transaction))
                                    {
                                        cmd.Parameters.AddWithValue(
                                            "@VisitID", visitID.Value);

                                        cmd.ExecuteNonQuery();
                                    }
                                }
                            }
                        }

                        // Create accounting journal entries only for payments.
                        if (hasPayment)
                        {
                            string transactionId = billID.ToString();

                            string journalDescription =
                                "Payment by " + methodName +
                                " for Bill #" + billID;

                            DateTime journalDate = DateTime.Now;

                            string amount =
                                paymentAmount.ToString(
                                    System.Globalization.CultureInfo.InvariantCulture);

                            CommonInsert.InsertTransactionEntryWithTransaction(
                                connection,
                                transaction,
                                journalDate,
                                debitAccountId.ToString(),
                                amount,
                                "0",
                                transactionId,
                                "0",
                                journalType,
                                journalDescription,
                                userID,
                                journalDate);

                            CommonInsert.InsertTransactionEntryWithTransaction(
                                connection,
                                transaction,
                                journalDate,
                                creditAccountId.ToString(),
                                "0",
                                amount,
                                transactionId,
                                "0",
                                journalType,
                                journalDescription,
                                userID,
                                journalDate);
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
                        catch (Exception rollbackEx)
                        {
                            System.Diagnostics.Debug.WriteLine(
                                "Payment rollback failed: " + rollbackEx);
                        }

                        if (ex is MySqlException mysqlEx)
                        {
                            clsGlobalLogger.LogMySqlException(
                                mysqlEx,
                                clsGlobalLogger.LogLevel.Error,
                                userID);
                        }

                        throw new InvalidOperationException(
                            "Failed to save payment/discount for BillID: " +
                            billID + Environment.NewLine + ex.Message,
                            ex);
                    }
                }
            }
        }
    }
}
