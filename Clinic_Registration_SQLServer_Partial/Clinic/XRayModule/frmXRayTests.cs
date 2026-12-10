using Clinic_DataAccess;
using DocumentFormat.OpenXml.Office2016.Drawing.ChartDrawing;
using DocumentFormat.OpenXml.Wordprocessing;
using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolTip;
namespace Clinic.Medical_Services.Radiology
{
    public partial class frmXRayTests : Form
    {
        int selected; bool loading;
        public frmXRayTests() { InitializeComponent(); Shown += (s, e) => Run(LoadRows); save.Click += (s, e) => Run(() => { RadiologyDatabase.SaveTest(selected, name.Text, price.Value, active.Checked); LoadRows(); }); clear.Click += (s, e) => Reset(); disable.Click += (s, e) => Run(() => { if (selected > 0 && XRayUi.Confirm(this, "Deactivate selected test?")) { RadiologyDatabase.DeactivateTest(selected); LoadRows(); } }); close.Click += (s, e) => Close(); grid.SelectionChanged += (s, e) => { if (loading) return; var r = XRayUi.Row(grid); if (r == null) return; selected = XRayUi.Id(r, "XRayTestID"); name.Text = XRayUi.S(r, "TestName"); price.Value = Math.Min(price.Maximum, Math.Max(0, Convert.ToDecimal(r["TestPrice"]))); active.Checked = Convert.ToBoolean(r["IsActive"]); }; }
        void Run(Action a) { XRayUi.Run(this, a); }
        void LoadRows() { loading = true; try { grid.DataSource = RadiologyDatabase.Tests(); Reset(); } finally { loading = false; } }
        void Reset() { selected = 0; name.Clear(); price.Value = 0; active.Checked = true; grid.ClearSelection(); grid.CurrentCell = null; }

    }
}
