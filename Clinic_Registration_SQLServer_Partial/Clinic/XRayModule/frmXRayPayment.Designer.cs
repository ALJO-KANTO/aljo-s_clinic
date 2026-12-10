using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Clinic_DataAccess;
using System.IO;
namespace Clinic.Medical_Services.Radiology
{
    partial class frmXRayPayment
    {
        Label summary; NumericUpDown amount; ComboBox method; TextBox reference; Button pay, close;
        private void InitializeComponent()
        {
            XRayUi.Init(this, "Record Payment", 700, 470); var root = XRayUi.Root(this, 85, 75, -1, 65); root.Controls.Add(XRayUi.Header("Record Payment", "Sandbox billing - testing only"), 0, 0); summary = XRayUi.Label(""); root.Controls.Add(summary, 0, 1); var fields = XRayUi.Fields(3); amount = XRayUi.Money(); method = XRayUi.Combo(); reference = XRayUi.Text(); reference.MaxLength = 150; XRayUi.Field(fields, 0, "Amount", amount); XRayUi.Field(fields, 1, "Payment Method", method); XRayUi.Field(fields, 2, "Reference", reference); root.Controls.Add(fields, 0, 2); var bar = XRayUi.Flow(); pay = XRayUi.Button("Confirm Payment", XRayUi.Green); close = XRayUi.Button("Close", XRayUi.Navy); bar.Controls.AddRange(new Control[] { pay, close }); root.Controls.Add(bar, 0, 3);
        }
    }
}
