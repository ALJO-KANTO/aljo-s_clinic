using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Clinic_DataAccess;
using System.IO;
namespace Clinic.Medical_Services.Radiology
{
    partial class frmXRayReport
    {
        TextBox report; PictureBox preview; Button close;
        private void InitializeComponent()
        {
            XRayUi.Init(this, "X-Ray Report", 1000, 690); var root = XRayUi.Root(this, 85, -1, 65); root.Controls.Add(XRayUi.Header("X-Ray Report", "View Report"), 0, 0); var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 }; split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55)); split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45)); report = XRayUi.Text(true); report.ReadOnly = true; report.Dock = DockStyle.Fill; preview = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White }; split.Controls.Add(report, 0, 0); split.Controls.Add(preview, 1, 0); root.Controls.Add(split, 0, 1); var bar = XRayUi.Flow(); close = XRayUi.Button("Close", XRayUi.Navy); bar.Controls.Add(close); root.Controls.Add(bar, 0, 2);
        }
    }
}
