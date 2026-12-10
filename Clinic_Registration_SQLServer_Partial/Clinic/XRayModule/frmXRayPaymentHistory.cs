using Clinic_DataAccess;
using DocumentFormat.OpenXml.Office2016.Excel;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
namespace Clinic.Medical_Services.Radiology
{
    public partial class frmXRayPaymentHistory : Form
    {
        readonly int id; public frmXRayPaymentHistory(int requestId) { id = requestId; InitializeComponent(); Shown += (s, e) => XRayUi.Run(this, LoadRows); refresh.Click += (s, e) => XRayUi.Run(this, LoadRows); close.Click += (s, e) => Close(); grid.CellFormatting += (s, e) => { if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex].Name == "Method" && e.Value != null) { e.Value = XRayUi.T(Convert.ToString(e.Value)); e.FormattingApplied = true; } }; }
        void LoadRows() { var b = RadiologyDatabase.Bill(id); if (b == null) throw new InvalidOperationException("Bill not found."); grid.DataSource = RadiologyDatabase.PaymentHistory(id); summary.Text = XRayUi.T("Bill ID") + ": " + b.BillID + "   |   " + XRayUi.T("Paid Amount") + ": " + b.Paid.ToString("N2") + "   |   " + XRayUi.T("Balance Due") + ": " + b.Balance.ToString("N2"); }

    }
}
