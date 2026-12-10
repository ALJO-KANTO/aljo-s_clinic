using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Clinic_DataAccess;
using System.IO;
namespace Clinic.Medical_Services.Radiology
{
    partial class frmXRayPaymentHistory
    {
        DataGridView grid; Label summary; Button refresh, close;
        private void InitializeComponent()
        {
            XRayUi.Init(this, "Payment History", 1000, 590); var root = XRayUi.Root(this, 85, 65, 65, -1); root.Controls.Add(XRayUi.Header("Payment History", "X-Ray Report"), 0, 0); summary = XRayUi.Label(""); root.Controls.Add(summary, 0, 1); var bar = XRayUi.Flow(); refresh = XRayUi.Button("Refresh", XRayUi.Blue); close = XRayUi.Button("Close", XRayUi.Navy); bar.Controls.AddRange(new Control[] { refresh, close }); root.Controls.Add(bar, 0, 2); grid = XRayUi.Grid(); string[] keys = { "PaymentID", "BillID", "Amount", "Method", "Reference", "PaidAt", "ReceivedBy" }; string[] labels = { "Payment ID", "Bill ID", "Amount", "Payment Method", "Reference", "Paid At", "Received By" }; int[] widths = { 100, 90, 110, 145, 180, 155, 110 }; for (int i = 0; i < keys.Length; i++) XRayUi.Column(grid, keys[i], labels[i], widths[i], i == 2 ? "N2" : i == 5 ? "dd MMM yyyy HH:mm" : null); root.Controls.Add(grid, 0, 3);
        }
    }
}
