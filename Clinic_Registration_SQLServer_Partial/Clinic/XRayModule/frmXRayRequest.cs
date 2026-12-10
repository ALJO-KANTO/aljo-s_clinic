using Clinic_DataAccess;
using DocumentFormat.OpenXml.ExtendedProperties;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
namespace Clinic.Medical_Services.Radiology
{
    public partial class frmXRayRequest : Form
    {
        readonly int requestId; bool ready;
        public frmXRayRequest(int id = 0) { requestId = id; InitializeComponent(); if (id > 0) { Text = XRayUi.T("Edit X-Ray Request"); save.Text = XRayUi.T("Save Changes"); } save.Enabled = false; Shown += (s, e) => XRayUi.Run(this, LoadData); test.SelectedIndexChanged += (s, e) => { if (ready) XRayUi.Run(this, ShowQuote); }; save.Click += (s, e) => XRayUi.Run(this, Save); close.Click += (s, e) => Close(); }
        void LoadData() { var visits = RadiologyDatabase.Visits(); visit.DisplayMember = "VisitDisplay"; visit.ValueMember = "VisitID"; visit.DataSource = visits; var tests = RadiologyDatabase.Tests(true); DataRow old = null; if (requestId > 0) { old = RadiologyDatabase.Request(requestId); if (old == null) throw new InvalidOperationException("Request not found."); int oldTest = XRayUi.Id(old, "XRayTestID"); if (tests.Select("XRayTestID=" + oldTest).Length == 0) foreach (DataRow r in RadiologyDatabase.Tests().Select("XRayTestID=" + oldTest)) tests.ImportRow(r); } test.DisplayMember = "TestName"; test.ValueMember = "XRayTestID"; test.DataSource = tests; if (old != null) { visit.SelectedValue = XRayUi.Id(old, "VisitID"); test.SelectedValue = XRayUi.Id(old, "XRayTestID"); notes.Text = XRayUi.S(old, "ClinicalNotes"); } else { visit.SelectedIndex = -1; test.SelectedIndex = -1; } ready = true; ShowQuote(); save.Enabled = true; }
        void ShowQuote() { var r = test.SelectedItem as DataRowView; quote.Text = r == null ? "—" : Convert.ToDecimal(r["TestPrice"]).ToString("N2"); }
        void Save() { int v, t; if (!ready || !int.TryParse(Convert.ToString(visit.SelectedValue), out v) || !int.TryParse(Convert.ToString(test.SelectedValue), out t) || v <= 0 || t <= 0) throw new InvalidOperationException("Select a patient visit and test."); if (requestId == 0) RadiologyDatabase.CreateRequest(v, t, notes.Text); else if (!RadiologyDatabase.UpdateRequest(requestId, v, t, notes.Text)) throw new InvalidOperationException("Only ordered requests can be edited."); DialogResult = DialogResult.OK; }

    }
}
