using Clinic_DataAccess;
using DocumentFormat.OpenXml.EMMA;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
namespace Clinic.Medical_Services.Radiology
{
    public partial class frmXRayResult : Form
    {
        readonly int id; string selectedPath, existingPath; bool ready;
        public frmXRayResult(int requestId) { id = requestId; InitializeComponent(); start.Enabled = save.Enabled = attach.Enabled = false; Shown += (s, e) => XRayUi.Run(this, LoadData); attach.Click += (s, e) => XRayUi.Run(this, Attach); start.Click += (s, e) => XRayUi.Run(this, () => { if (!RadiologyDatabase.Start(id)) throw new InvalidOperationException("Request is not in Ordered status."); DialogResult = DialogResult.OK; }); save.Click += (s, e) => XRayUi.Run(this, Save); close.Click += (s, e) => Close(); }
        void LoadData() { var r = RadiologyDatabase.Request(id); if (r == null) throw new InvalidOperationException("Request not found."); string st = XRayUi.S(r, "Status"); if (st != "Ordered" && st != "In Progress") throw new InvalidOperationException("Completed or cancelled reports cannot be overwritten."); var b = RadiologyDatabase.Bill(id); if (b == null || b.Status != "Paid" || b.Balance != 0) throw new InvalidOperationException("Please complete radiology payment before entering results."); info.Text = XRayUi.T("Request ID") + ": " + id + "   |   " + XRayUi.T(st); findings.Text = XRayUi.S(r, "Findings"); impression.Text = XRayUi.S(r, "Impression"); existingPath = XRayUi.S(r, "ImagePath"); XRayUi.SetImage(preview, existingPath); ready = true; start.Enabled = st == "Ordered"; save.Enabled = attach.Enabled = true; }
        void Attach() { using (var f = new OpenFileDialog { Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp" }) if (f.ShowDialog(this) == DialogResult.OK) { XRayUi.SetImage(preview, f.FileName); selectedPath = f.FileName; } }
        void Save()
        {
            if (!ready) return; if (string.IsNullOrWhiteSpace(findings.Text) || string.IsNullOrWhiteSpace(impression.Text)) throw new InvalidOperationException("Findings and impression are required."); string stored = existingPath; bool created = false; if (!string.IsNullOrWhiteSpace(selectedPath)) { string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData), "Clinic", "XRayImages"); Directory.CreateDirectory(dir); stored = Path.Combine(dir, Guid.NewGuid().ToString("N") + Path.GetExtension(selectedPath)); File.Copy(selectedPath, stored, false); created = true; }
            try { if (!RadiologyDatabase.SaveResult(id, findings.Text, impression.Text, string.IsNullOrWhiteSpace(stored) ? null : stored)) { if (created) File.Delete(stored); throw new InvalidOperationException("Completed or cancelled reports cannot be overwritten."); } DialogResult = DialogResult.OK; }
            catch
            { // On an uncertain DB outcome do not delete the attachment: the committed report may reference it.
                throw;
            }
        }
        protected override void OnFormClosed(FormClosedEventArgs e) { if (preview.Image != null) { preview.Image.Dispose(); preview.Image = null; } base.OnFormClosed(e); }

    }
}
