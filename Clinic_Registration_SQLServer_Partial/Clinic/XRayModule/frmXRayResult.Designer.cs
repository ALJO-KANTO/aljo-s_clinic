using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Clinic_DataAccess;
using System.IO;
namespace Clinic.Medical_Services.Radiology
{
    partial class frmXRayResult
    {
        TextBox findings, impression; PictureBox preview; Button attach, start, save, close; Label info;
        private void InitializeComponent()
        {
            XRayUi.Init(this, "Enter Result", 1000, 700); var root = XRayUi.Root(this, 85, 45, -1, 65); root.Controls.Add(XRayUi.Header("Enter Result", "X-Ray Report"), 0, 0); info = XRayUi.Label(""); root.Controls.Add(info, 0, 1); var split = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 }; split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55)); split.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45)); var fields = XRayUi.Fields(2); findings = XRayUi.Text(true); impression = XRayUi.Text(true); XRayUi.Field(fields, 0, "Findings", findings); XRayUi.Field(fields, 1, "Impression", impression); split.Controls.Add(fields, 0, 0); preview = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, BackColor = Color.White }; split.Controls.Add(preview, 1, 0); root.Controls.Add(split, 0, 2); var bar = XRayUi.Flow(); attach = XRayUi.Button("Attach Image...", XRayUi.Blue); start = XRayUi.Button("Mark In Progress", XRayUi.Teal); save = XRayUi.Button("Complete Report", XRayUi.Green); close = XRayUi.Button("Close", XRayUi.Navy); bar.Controls.AddRange(new Control[] { attach, start, save, close }); root.Controls.Add(bar, 0, 3);
        }
    }
}
