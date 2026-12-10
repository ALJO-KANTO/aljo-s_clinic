using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Clinic_DataAccess;

namespace Clinic.Medical_Services.Radiology
{
    partial class frmXRay
    {
        Label[] stats = new Label[7]; Label notice; DataGridView dgvRequests; TextBox txtSearch; ComboBox cmbStatus, cmbPayment; CheckBox chkDates; DateTimePicker dtFrom, dtTo; Button btnNew, btnTests, btnBilling, btnPay, btnHistory, btnResult, btnReport, btnImage, btnRefresh, btnClose;
        private void InitializeComponent()
        {
            SuspendLayout(); XRayUi.Init(this, "X-Ray / Radiology Management", 1500, 850); WindowState = FormWindowState.Maximized;
            var root = XRayUi.Root(this, 86, 108, 74, 70, 30, -1);
            root.Controls.Add(XRayUi.Header("X-Ray / Radiology Management", "X-ray requests, imaging studies, billing and patient results"), 0, 0);
            var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 7, RowCount = 1, Margin = new Padding(0, 0, 0, 7) };
            string[] names = { "Active X-Ray Tests", "Total Requests", "Pending", "In Progress", "Completed", "Pending Billing", "Paid Today" }; Color[] colors = { XRayUi.Blue, XRayUi.Purple, Color.DarkOrange, XRayUi.Teal, XRayUi.Green, Color.Crimson, XRayUi.Green };
            for (int i = 0; i < 7; i++) { cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 7)); var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(10), Margin = new Padding(3) }; var caption = XRayUi.Label(names[i]); caption.Dock = DockStyle.Top; caption.Height = 30; stats[i] = new Label { Dock = DockStyle.Fill, Text = "—", ForeColor = colors[i], Font = new Font("Segoe UI", 23, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter }; card.Controls.Add(stats[i]); card.Controls.Add(caption); cards.Controls.Add(card, i, 0); }
            root.Controls.Add(cards, 0, 1);
            var toolbar = XRayUi.Flow(); btnNew = XRayUi.Button("New X-Ray Request", XRayUi.Blue); btnTests = XRayUi.Button("Manage X-Ray Tests", XRayUi.Purple); btnBilling = XRayUi.Button("Send to Billing", XRayUi.Teal); btnPay = XRayUi.Button("Record Payment", XRayUi.Green); btnHistory = XRayUi.Button("Payment History", XRayUi.Blue); btnResult = XRayUi.Button("Enter Result", XRayUi.Purple); btnReport = XRayUi.Button("View Report", XRayUi.Navy); btnImage = XRayUi.Button("View Image", XRayUi.Navy); btnRefresh = XRayUi.Button("Refresh", XRayUi.Blue); btnClose = XRayUi.Button("Close", Color.FromArgb(103, 119, 139)); toolbar.Controls.AddRange(new Control[] { btnNew, btnTests, btnBilling, btnPay, btnHistory, btnResult, btnReport, btnImage, btnRefresh, btnClose }); root.Controls.Add(toolbar, 0, 2);
            var filters = XRayUi.Flow(); txtSearch = new TextBox { Width = 235, Margin = new Padding(5, 12, 10, 5) }; cmbStatus = XRayUi.Combo(); cmbStatus.Width = 132; cmbPayment = XRayUi.Combo(); cmbPayment.Width = 132; chkDates = new CheckBox { Text = XRayUi.T("Dates"), AutoSize = true, Margin = new Padding(8, 12, 5, 5) }; dtFrom = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 124 }; dtTo = new DateTimePicker { Format = DateTimePickerFormat.Short, Width = 124 }; dtFrom.Value = DateTime.Today.AddDays(-30); dtTo.Value = DateTime.Today;
            foreach (Control c in new Control[] { cmbStatus, cmbPayment, dtFrom, dtTo }) c.Margin = new Padding(5, 12, 5, 5);
            foreach (var label in new[] { "Search", "Status", "Payment Status" }) { var l = XRayUi.Label(label); l.AutoSize = true; l.Dock = DockStyle.None; l.Margin = new Padding(7, 15, 4, 5); filters.Controls.Add(l); filters.Controls.Add(label == "Search" ? (Control)txtSearch : label == "Status" ? (Control)cmbStatus : cmbPayment); }
            filters.Controls.AddRange(new Control[] { chkDates, dtFrom, dtTo }); root.Controls.Add(filters, 0, 3);
            notice = XRayUi.Label(""); notice.ForeColor = Color.Firebrick; root.Controls.Add(notice, 0, 4);
            dgvRequests = XRayUi.Grid(); string[] keys = { "XRayRequestID", "VisitID", "BillID", "PatientName", "TestName", "SavedTestPrice", "BillTotal", "PaidAmount", "BalanceDue", "PaymentStatus", "RequestedAt", "Status" }; string[] labels = { "Request ID", "Visit ID", "Bill ID", "Patient Name", "Test Name", "Saved Test Price", "Bill Total", "Paid Amount", "Balance Due", "Payment Status", "Requested At", "Status" }; int[] widths = { 90, 75, 75, 165, 205, 115, 110, 110, 110, 125, 155, 115 }; for (int i = 0; i < keys.Length; i++) XRayUi.Column(dgvRequests, keys[i], labels[i], widths[i], i >= 5 && i <= 8 ? "N2" : i == 10 ? "dd MMM yyyy HH:mm" : null); XRayUi.ActionColumn(dgvRequests, "ImageAction", "Image", 80); XRayUi.ActionColumn(dgvRequests, "ViewAction", "View Report", 110); XRayUi.ActionColumn(dgvRequests, "EditAction", "Edit", 75); XRayUi.ActionColumn(dgvRequests, "CancelAction", "Cancel", 80); root.Controls.Add(dgvRequests, 0, 5); ResumeLayout(true);
        }
    }
}
