using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Clinic_DataAccess;
using System.IO;
namespace Clinic.Medical_Services.Radiology
{
    partial class frmXRayTests
    {
        DataGridView grid; TextBox name; NumericUpDown price; CheckBox active; Button save, clear, disable, close;
        private void InitializeComponent()
        {
            XRayUi.Init(this, "Manage X-Ray Tests", 900, 620); var root = XRayUi.Root(this, 85, 150, 65, -1); root.Controls.Add(XRayUi.Header("Manage X-Ray Tests", "X-Ray Test"), 0, 0); var fields = XRayUi.Fields(3); name = XRayUi.Text(); price = XRayUi.Money(); active = new CheckBox { Checked = true }; XRayUi.Field(fields, 0, "Test Name", name); XRayUi.Field(fields, 1, "Price", price); XRayUi.Field(fields, 2, "Active", active); root.Controls.Add(fields, 0, 1); var bar = XRayUi.Flow(); save = XRayUi.Button("Save Test", XRayUi.Blue); clear = XRayUi.Button("New", XRayUi.Teal); disable = XRayUi.Button("Deactivate", Color.Firebrick); close = XRayUi.Button("Close", XRayUi.Navy); bar.Controls.AddRange(new Control[] { save, clear, disable, close }); root.Controls.Add(bar, 0, 2); grid = XRayUi.Grid(); XRayUi.Column(grid, "XRayTestID", "Test ID", 100); XRayUi.Column(grid, "TestName", "Test Name", 370); XRayUi.Column(grid, "TestPrice", "Price", 140, "N2"); XRayUi.Column(grid, "IsActive", "Active", 110); root.Controls.Add(grid, 0, 3);
        }
    }
}
