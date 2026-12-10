using Clinic_DataAccess;
using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Security.Cryptography.Xml;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
namespace Clinic.Medical_Services.Radiology
{
    public partial class frmXRayPayment : Form
    {
        readonly int id; RadiologyBill bill; readonly string[] methods = { "Cash", "Card", "Bank Transfer" }; string operation = Guid.NewGuid().ToString("N");
        public frmXRayPayment(int requestId) { id = requestId; InitializeComponent(); foreach (var m in methods) method.Items.Add(XRayUi.T(m)); method.SelectedIndex = 0; pay.Enabled = false; Shown += (s, e) => XRayUi.Run(this, LoadData); pay.Click += (s, e) => XRayUi.Run(this, Save); close.Click += (s, e) => Close(); }
        void LoadData() { if (!RadiologyDatabase.IsSandbox || !RadiologyDatabase.CanPay) throw new InvalidOperationException("Billing permission is required."); bill = RadiologyDatabase.Bill(id); if (bill == null) throw new InvalidOperationException("Bill not found."); summary.Text = XRayUi.T("Bill ID") + ": " + bill.BillID + "  |  " + XRayUi.T("Bill Total") + ": " + bill.Total.ToString("N2") + "  |  " + XRayUi.T("Paid Amount") + ": " + bill.Paid.ToString("N2") + "  |  " + XRayUi.T("Balance Due") + ": " + bill.Balance.ToString("N2"); amount.Maximum = Math.Max(0, bill.Balance); amount.Value = amount.Maximum; pay.Enabled = bill.Balance > 0; }
        void Save()
        {
            if (bill == null || amount.Value <= 0 || method.SelectedIndex < 0) return; if (!XRayUi.Confirm(this, "Confirm payment?")) return; pay.Enabled = false; try { RadiologyDatabase.Pay(id, bill.BillID, amount.Value, methods[method.SelectedIndex], reference.Text.Trim(), operation); DialogResult = DialogResult.OK; }
            catch
            { // Lock input on ambiguous outcome; reopen to reconcile history before retrying.
                amount.Enabled = method.Enabled = reference.Enabled = false; throw;
            }
        }

    }
}
