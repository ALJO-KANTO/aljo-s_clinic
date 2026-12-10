using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Clinic_DataAccess;
using System.IO;
namespace Clinic.Medical_Services.Radiology
{
    partial class frmXRayRequest
    {
        ComboBox visit, test; TextBox notes; Label quote; Button save, close;
        private void InitializeComponent()
        {
            XRayUi.Init(this, "New X-Ray Request", 760, 570); var root = XRayUi.Root(this, 85, -1, 65); root.Controls.Add(XRayUi.Header("New X-Ray Request", "Patient / Visit"), 0, 0); var fields = XRayUi.Fields(5); visit = XRayUi.Combo(); test = XRayUi.Combo(); notes = XRayUi.Text(true); quote = XRayUi.Label("—"); XRayUi.Field(fields, 0, "Patient / Visit", visit); XRayUi.Field(fields, 1, "X-Ray Test", test); XRayUi.Field(fields, 2, "Test price (estimate)", quote); XRayUi.Field(fields, 3, "Clinical Notes", notes); fields.SetRowSpan(notes, 2); root.Controls.Add(fields, 0, 1); var bar = XRayUi.Flow(); save = XRayUi.Button("Create Request", XRayUi.Blue); close = XRayUi.Button("Close", XRayUi.Navy); bar.Controls.AddRange(new Control[] { save, close }); root.Controls.Add(bar, 0, 2);
        }
    }
}
