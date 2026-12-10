using Clinic_DataAccess;
using DocumentFormat.OpenXml.Bibliography;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
namespace Clinic.Medical_Services.Radiology
{
    public partial class frmXRayReport : Form
    {
        readonly int id; public frmXRayReport(int requestId) { id = requestId; InitializeComponent(); Shown += (s, e) => XRayUi.Run(this, LoadReport); close.Click += (s, e) => Close(); }
        void LoadReport() { var r = RadiologyDatabase.Request(id); if (r == null) throw new InvalidOperationException("Request not found."); report.Text = XRayUi.T("Request ID") + ": " + id + Environment.NewLine + XRayUi.T("Visit ID") + ": " + XRayUi.S(r, "VisitID") + Environment.NewLine + XRayUi.T("Patient Name") + ": " + XRayUi.S(r, "PatientName") + Environment.NewLine + XRayUi.T("Test Name") + ": " + XRayUi.S(r, "TestName") + Environment.NewLine + XRayUi.T("Status") + ": " + XRayUi.T(XRayUi.S(r, "Status")) + Environment.NewLine + Environment.NewLine + XRayUi.T("Clinical Notes") + Environment.NewLine + XRayUi.S(r, "ClinicalNotes") + Environment.NewLine + Environment.NewLine + XRayUi.T("Findings") + Environment.NewLine + XRayUi.S(r, "Findings") + Environment.NewLine + Environment.NewLine + XRayUi.T("Impression") + Environment.NewLine + XRayUi.S(r, "Impression"); XRayUi.SetImage(preview, XRayUi.S(r, "ImagePath")); }
        protected override void OnFormClosed(FormClosedEventArgs e) { if (preview.Image != null) { preview.Image.Dispose(); preview.Image = null; } base.OnFormClosed(e); }

    }
}
