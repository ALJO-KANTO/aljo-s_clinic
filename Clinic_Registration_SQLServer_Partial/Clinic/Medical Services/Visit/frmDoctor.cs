using Clinic.Controls;
using Clinic.ControlsMain;
using Clinic.Doctor;
using Clinic.Medical_Services.Laboratory;
using Clinic.Patient;
using Clinic.Serveces.ServecesType;
using Clinic_Business;
using Clinic_Common;
using Clinic_DataAccess;
using System;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Clinic.Medical_Services.Visit
{
    public partial class frmDoctor : Form
    {
        #region Private Members

        private enMode _Mode;
        private int _VisitID = -1;
        private int _AppointmentID = -1;

        private clsVisit _Visit = new clsVisit();

        private int _DoctorPersonID =
            clsGlobal.CurrentUser.RoleID == 1
                ? 0
                : clsGlobal.CurrentUser.PersonID;

        #endregion

        public enum enMode { AddNew = 1, Update = 2, ShowVisit = 3 }

        #region Constructor
        public frmDoctor(
       int visitID = -1,
       enMode mode = enMode.AddNew)
        {
            InitializeComponent();

            _VisitID = visitID;
            _Mode = mode;

            ApplyDoctorStationRedesign();

            InitializeDoctorVitalsTab();

            ApplyDoctorArabicMirroring();
            ApplyDoctorPremiumVisuals();
        }

        private void ApplyDoctorArabicMirroring()
        {
            bool ar = TranslationClass.IsArabic;
            // Mirror layout tables rather than the entire window.
            RightToLeft = RightToLeft.No;
            RightToLeftLayout = false;
            pnlWaittingList.Dock = ar ? DockStyle.Right : DockStyle.Left;
            pnlWaittingList.Padding = ar ? new Padding(8, 0, 0, 0) : new Padding(0, 0, 8, 0);
            ApplyArabicTextDirection(this, ar);
            if (_doctorVitalsTab != null)
                ApplyArabicTextDirection(_doctorVitalsTab, ar);
        }

        private void ApplyArabicTextDirection(Control parent, bool ar)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is TableLayoutPanel || control is Label ||
                    control is GroupBox || control is TabPage ||
                    control is ButtonBase || control is TextBoxBase ||
                    control is ComboBox || control is CheckedListBox ||
                    control is DateTimePicker || control is NumericUpDown ||
                    control is TabControl || control is DataGridView)
                {
                    control.RightToLeft = ar ? RightToLeft.Yes : RightToLeft.No;
                }

                Label label = control as Label;
                if (label != null && label.TextAlign != ContentAlignment.MiddleCenter)
                    label.TextAlign = ar ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;

                if (control is DataGridView grid)
                {
                    grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                }

                if (control.HasChildren)
                    ApplyArabicTextDirection(control, ar);
            }
        }

        // All clinical actions remain attached to the original named controls.
        private bool _doctorQueueFiltersReady;
        private bool _doctorStationLayoutBusy;

        private void ApplyDoctorStationRedesign()
        {
            // Double buffering of the form reduces repainting when layouts are mirrored.
            DoubleBuffered = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            panel3.SizeChanged += (sender, args) => RefreshDoctorStationLayout();
            // These events update presentation only, not the data source.
            dgvServices.DataBindingComplete += (sender, args) => ApplyDoctorGridPresentation();
            dgvMedicines.DataBindingComplete += (sender, args) => ApplyDoctorGridPresentation();
            dgvDoctorQueue.CellFormatting += FormatDoctorQueueStatus;
            RefreshDoctorStationLayout();
            UpdateDoctorDateCaption();
        }


        // Presentation only: no clinical state or event handlers are replaced.
        private static System.Drawing.Drawing2D.GraphicsPath DoctorRoundedPath(Rectangle r, int radius)
        {
            var p = new System.Drawing.Drawing2D.GraphicsPath();
            int d = Math.Min(radius * 2, Math.Min(r.Width, r.Height));
            if (d <= 1) { p.AddRectangle(r); return p; }
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure(); return p;
        }
        // A restrained, high-contrast clinical palette. All data and existing events are unchanged.
        private static readonly Color DoctorCanvas = Color.FromArgb(242, 245, 248);
        private static readonly Color DoctorInk = Color.FromArgb(28, 39, 53);
        private static readonly Color DoctorMuted = Color.FromArgb(91, 105, 122);
        private static readonly Color DoctorPurple = Color.FromArgb(63, 48, 112);
        private static readonly Color DoctorBorder = Color.FromArgb(215, 223, 231);
        private static readonly Color DoctorTeal = Color.FromArgb(0, 111, 112);
        private static readonly Color DoctorTealLight = Color.FromArgb(232, 247, 246);
        private static readonly Color DoctorHeader = Color.FromArgb(40, 35, 77);
        private static readonly Color DoctorHeaderRow = Color.FromArgb(244, 247, 250);
        private TableLayoutPanel _doctorWorkspace;
        private TableLayoutPanel _doctorNavigation;
        private readonly System.Collections.Generic.List<TabPage> _doctorNavPages =
            new System.Collections.Generic.List<TabPage>();
        private readonly System.Collections.Generic.Dictionary<TabPage, Button> _doctorNavButtons =
            new System.Collections.Generic.Dictionary<TabPage, Button>();
        private readonly System.Collections.Generic.Dictionary<TabPage, Panel> _doctorNavIndicators =
            new System.Collections.Generic.Dictionary<TabPage, Panel>();
        private readonly System.Collections.Generic.HashSet<TabPage> _doctorObservedPages =
            new System.Collections.Generic.HashSet<TabPage>();
        private bool _doctorNavigationPending;
        private bool _doctorNavigationUpdating;
        private ToolTip _doctorNavigationTip;
        private readonly System.Collections.Generic.List<Font> _doctorOwnedFonts =
            new System.Collections.Generic.List<Font>();

        private Font NewDoctorFont(float size, bool emphasis = false)
        {
            var font = new Font(emphasis ? "Segoe UI Semibold" : "Segoe UI", size, FontStyle.Regular);
            _doctorOwnedFonts.Add(font);
            return font;
        }

        private void ApplyDoctorPremiumVisuals()
        {
            SuspendLayout();
            try
            {
                bool ar = TranslationClass.IsArabic;
                BackColor = DoctorCanvas;
                panel3.BackColor = DoctorCanvas;
                pnlWaittingList.BackColor = DoctorCanvas;
                pnlActions.BackColor = DoctorCanvas;

                // Solid title bar: no overpainted gradient, rounded region, or decorative ECG.
                panTitle.BackColor = DoctorHeader;
                docHeaderLayout.BackColor = DoctorHeader;
                docHeaderTitle.BackColor = DoctorHeader;
                docHeaderTitle.Paint += (s, e) =>
                {
                    Rectangle r = docHeaderTitle.ClientRectangle;
                    int x = TranslationClass.IsArabic ? r.Width - 37 : 4;
                    Rectangle tile = new Rectangle(x, Math.Max(2, (r.Height - 34) / 2), 34, 34);
                    using (var path = DoctorRoundedPath(tile, 6))
                    using (var brush = new SolidBrush(Color.FromArgb(67, 61, 108)))
                        e.Graphics.FillPath(brush, path);
                    DrawDoctorIcon(e.Graphics, Rectangle.Inflate(tile, -7, -7), Color.White, "doctor");
                };
                label24.BackColor = Color.Transparent;
                lblTitle.BackColor = Color.Transparent;
                lbDate.BackColor = Color.Transparent;
                label24.ForeColor = Color.White;
                label24.Font = NewDoctorFont(16F, true);
                lblTitle.ForeColor = Color.FromArgb(215, 213, 235);
                lblTitle.Font = NewDoctorFont(10F);
                lblTitle.Dock = DockStyle.Fill;
                lbDate.ForeColor = Color.White;
                lbDate.Font = NewDoctorFont(10F, true);
                docHeaderTitle.Padding = ar ? new Padding(0, 0, 44, 0) : new Padding(44, 0, 0, 0);
                docHeaderLayout.RowStyles.Clear();
                docHeaderLayout.RowCount = 1;
                docHeaderLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
                docHeaderLayout.ColumnStyles[0].Width = 67F;
                docHeaderLayout.ColumnStyles[1].Width = 22F;
                docHeaderLayout.ColumnStyles[2].Width = 11F;
                btnExit.Text = "Close";
                btnExit.Image = null;
                btnExit.Dock = DockStyle.Fill;
                btnExit.Margin = new Padding(5, 8, 5, 8);
                btnExit.Click -= btnExit_Click;
                btnExit.Click += btnExit_Click;

                gpPatientInfo.ForeColor = DoctorInk;
                gpPatientInfo.Font = NewDoctorFont(10F, true);
                gpPatientInfo.Paint += (s, e) => PaintDoctorSection((GroupBox)s, e, "person");
                groupBox1.ForeColor = DoctorInk;
                groupBox1.Font = NewDoctorFont(10F, true);
                groupBox1.Paint += (s, e) => PaintDoctorSection((GroupBox)s, e, "pulse");
                docPatientLayout.BackColor = Color.White;
                docVitalSummary.BackColor = Color.White;

                ApplyDoctorCard(docPatientCard, Color.FromArgb(233, 244, 250), Color.FromArgb(24, 101, 141), "person", true);
                ApplyDoctorCard(docDoctorCard, Color.FromArgb(239, 235, 249), DoctorPurple, "doctor", true);
                ApplyDoctorCard(docAppointmentCard, Color.FromArgb(251, 244, 226), Color.FromArgb(133, 83, 22), "calendar", true);
                ApplyDoctorCard(docVisitCard, DoctorTealLight, DoctorTeal, "clipboard", true);
                ApplyDoctorCard(docPulseCard, Color.FromArgb(252, 239, 243), Color.FromArgb(164, 47, 83), "pulse", false);
                ApplyDoctorCard(docTempCard, Color.FromArgb(234, 244, 252), Color.FromArgb(25, 100, 156), "temperature", false);
                ApplyDoctorCard(docBPCard, DoctorTealLight, DoctorTeal, "pressure", false);
                ApplyDoctorCard(docWeightCard, Color.FromArgb(251, 244, 226), Color.FromArgb(133, 83, 22), "weight", false);

                foreach (LinkLabel link in new[] { llPatientInfo, llDoctorInfo })
                {
                    link.Font = NewDoctorFont(9F, true);
                    link.LinkColor = DoctorTeal;
                    link.ActiveLinkColor = DoctorPurple;
                    link.VisitedLinkColor = DoctorTeal;
                    link.DisabledLinkColor = DoctorMuted;
                    link.LinkBehavior = LinkBehavior.HoverUnderline;
                }

                docQueueLayout.BackColor = Color.White;
                docQueueLayout.Paint += (s, e) => DrawDoctorOutline(docQueueLayout, e.Graphics, DoctorBorder);
                docQueueHeader.BackColor = Color.White;
                docQueueHeader.Paint += PaintDoctorQueueHeader;
                label2.BackColor = Color.Transparent;
                label2.ForeColor = DoctorInk;
                label2.Font = NewDoctorFont(12F, true);
                label2.Padding = ar ? new Padding(0, 0, 26, 0) : new Padding(26, 0, 0, 0);
                docQueueCounter.BackColor = DoctorHeaderRow;
                label22.ForeColor = DoctorMuted;
                label22.Font = NewDoctorFont(9.5F, true);
                lblRecordsCount.BackColor = DoctorTealLight;
                lblRecordsCount.ForeColor = DoctorTeal;
                lblRecordsCount.Font = NewDoctorFont(10F, true);
                lblRecordsCount.Margin = new Padding(7, 4, 7, 4);
                docQueueDate.Font = NewDoctorFont(10F);
                docQueueDate.CalendarForeColor = DoctorInk;
                docQueueDate.RightToLeftLayout = ar;

                foreach (TabPage page in tcVisitInfo.TabPages)
                    page.BackColor = Color.White;
                foreach (Control content in new Control[] { pnlVisitInfo, pnlServicesInfo, pnlPrescriptionInfo, pnlLabTestInfo })
                    content.BackColor = Color.White;

                foreach (Label caption in new[] { label12, label4, docSearchCaption, lbServeces, lbQuality,
                    label8, label15, lbPrescriptionDate, lblSearchTest, lblLabTests, lblSelected })
                {
                    caption.ForeColor = DoctorInk;
                    caption.Font = NewDoctorFont(10F, true);
                }

                StyleDoctorCaption(label12, "clipboard");
                StyleDoctorCaption(label4, "notes");
                DoctorFrameInput(docConsultLayout, txtDiagnosis);
                DoctorFrameInput(docConsultLayout, txtNotes);
                DoctorFrameInput(docRxLayout, txtPrescriptionNotes);
                DoctorFrameInput(docQueueLayout, docQueueSearch);
                DoctorFrameInput(docLabLayout, txtSearchTest);
                DoctorFrameInput(docServiceInputs, txtDiscount);
                txtDiscount.TextAlign = HorizontalAlignment.Right;
                cmbServices.FlatStyle = FlatStyle.Flat;
                cmbServices.BackColor = Color.White;
                cmbServices.ForeColor = DoctorInk;
                cmbServices.Font = NewDoctorFont(10F);
                nudQuality.BorderStyle = BorderStyle.FixedSingle;
                nudQuality.BackColor = Color.White;
                nudQuality.ForeColor = DoctorInk;
                nudQuality.Font = NewDoctorFont(10F);
                nudQuality.TextAlign = HorizontalAlignment.Right;
                dtpPrescriptionDate.Font = NewDoctorFont(10F);
                dtpPrescriptionDate.CalendarForeColor = DoctorInk;
                dtpPrescriptionDate.RightToLeftLayout = ar;
                btnSaveVisitServices.Dock = ar ? DockStyle.Left : DockStyle.Right;
                lstTests.BackColor = Color.White;
                lstTests.ForeColor = DoctorInk;
                lstTests.Font = NewDoctorFont(10F);
                lstTests.BorderStyle = BorderStyle.FixedSingle;
                docRxHeader.BackColor = DoctorHeaderRow;
                docRxHeader.Paint += (s, e) => DrawDoctorOutline(docRxHeader, e.Graphics, DoctorBorder);
                label11.ForeColor = DoctorMuted;
                lbPrescriptionID.ForeColor = DoctorInk;
                label11.Font = NewDoctorFont(10F, true);
                lbPrescriptionID.Font = NewDoctorFont(10F, true);

                // Compact, consistent action widths and white surfaces around form inputs.
                docConsultButtons.ColumnStyles[0].Width = 62F;
                docConsultButtons.ColumnStyles[1].Width = 38F;
                docServiceButtons.ColumnStyles[0].Width = 72F;
                docServiceButtons.ColumnStyles[1].Width = 28F;
                docRxInputs.ColumnStyles[0].Width = 30F;
                docRxInputs.ColumnStyles[1].Width = 42F;
                docRxInputs.ColumnStyles[2].Width = 28F;
                docRxInputs.RowStyles[0].Height = 25F;
                docRxInputs.RowStyles[1].Height = 35F;
                docRxLayout.RowStyles[1].Height = 60F;
                btnAddMedicen.Margin = new Padding(4, 12, 4, 8);
                docFooterLayout.BackColor = Color.White;
                docFooterLayout.Paint += (s, e) => DrawDoctorOutline(docFooterLayout, e.Graphics, DoctorBorder);

                Color white = Color.White;
                Color tealHover = Color.FromArgb(0, 91, 93);
                StyleDoctorButton(btnFullSave, DoctorTeal, tealHover, white, DoctorTeal, "save");
                StyleDoctorButton(btnSaveVisit, DoctorTeal, tealHover, white, DoctorTeal, "next");
                StyleDoctorButton(btnSaveVisitServices, DoctorTeal, tealHover, white, DoctorTeal, "next");
                StyleDoctorButton(btnAddService, DoctorTeal, tealHover, white, DoctorTeal, "plus");
                StyleDoctorButton(btnAddMedicen, DoctorTeal, tealHover, white, DoctorTeal, "plus");
                StyleDoctorButton(btnNewService, white, DoctorHeaderRow, DoctorInk, DoctorBorder, "plus");
                StyleDoctorButton(btnClose, white, DoctorHeaderRow, DoctorInk, DoctorBorder, "close");
                StyleDoctorButton(btnExit, Color.FromArgb(54, 48, 94), Color.FromArgb(68, 60, 117),
                    white, Color.FromArgb(112, 104, 151), "close");
                StyleDoctorButton(btnRefresh, white, DoctorHeaderRow, DoctorTeal, DoctorBorder, "refresh");
                StyleDoctorButton(btnInProgress, Color.FromArgb(235, 244, 253), Color.FromArgb(217, 234, 250),
                    Color.FromArgb(23, 77, 133), Color.FromArgb(195, 218, 241), "check");
                StyleDoctorButton(btnNextPatient, white, DoctorHeaderRow, DoctorInk, DoctorBorder, "next");
                StyleDoctorButton(btnPostpone, Color.FromArgb(255, 248, 234), Color.FromArgb(252, 238, 209),
                    Color.FromArgb(124, 77, 12), Color.FromArgb(235, 214, 177), "calendar");
                StyleDoctorButton(btnCalnceVisit, Color.FromArgb(253, 240, 242), Color.FromArgb(250, 225, 230),
                    Color.FromArgb(159, 36, 62), Color.FromArgb(240, 197, 207), "close");
                if (_doctorVitalsSave != null)
                    StyleDoctorButton(_doctorVitalsSave, white, DoctorHeaderRow, DoctorTeal, DoctorBorder, "save");
                if (_doctorVitalsNext != null)
                    StyleDoctorButton(_doctorVitalsNext, DoctorTeal, tealHover, white, DoctorTeal, "next");

                StyleDoctorVitalsFields();

                Font gridFont = NewDoctorFont(9.5F);
                Font gridHeaderFont = NewDoctorFont(9.5F, true);
                foreach (DataGridView grid in new[] { dgvDoctorQueue, dgvServices, dgvMedicines })
                {
                    grid.BackgroundColor = Color.White;
                    grid.BorderStyle = BorderStyle.None;
                    grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
                    grid.GridColor = Color.FromArgb(233, 238, 242);
                    grid.DefaultCellStyle.BackColor = Color.White;
                    grid.DefaultCellStyle.ForeColor = DoctorInk;
                    grid.DefaultCellStyle.Font = gridFont;
                    grid.DefaultCellStyle.SelectionBackColor = DoctorTealLight;
                    grid.DefaultCellStyle.SelectionForeColor = DoctorInk;
                    grid.DefaultCellStyle.Padding = new Padding(4, 0, 4, 0);
                    grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 252, 253);
                    grid.ColumnHeadersDefaultCellStyle.BackColor = DoctorHeaderRow;
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = DoctorInk;
                    grid.ColumnHeadersDefaultCellStyle.Font = gridHeaderFont;
                    grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = DoctorHeaderRow;
                    grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = DoctorInk;
                    grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(3, 0, 3, 0);
                    grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                    grid.ColumnHeadersHeight = 40;
                    grid.RowTemplate.Height = 40;
                    grid.ShowCellToolTips = true;
                }
                dgvDoctorQueue.CellPainting += PaintDoctorQueueStatus;
                AddDoctorGridEmptyState(dgvDoctorQueue, "No patients in queue", "لا يوجد مرضى في الانتظار");
                AddDoctorGridEmptyState(dgvServices, "No services added", "لم تتم إضافة خدمات");
                AddDoctorGridEmptyState(dgvMedicines, "No medicines added", "لم تتم إضافة أدوية");
                BuildDoctorWorkspace();
                Disposed += (s, e) =>
                {
                    if (_doctorNavigationTip != null) _doctorNavigationTip.Dispose();
                    foreach (Font font in _doctorOwnedFonts) font.Dispose();
                    _doctorOwnedFonts.Clear();
                };
            }
            finally { ResumeLayout(true); }
        }

        private void AddDoctorGridEmptyState(DataGridView grid, string english, string arabic)
        {
            var message = new Label
            {
                AutoSize = false,
                BackColor = Color.White,
                ForeColor = DoctorMuted,
                Font = NewDoctorFont(10F),
                TextAlign = ContentAlignment.MiddleCenter,
                Text = TranslationClass.IsArabic ? arabic : english,
                TabStop = false
            };
            grid.Controls.Add(message);
            Action refresh = () =>
            {
                if (grid.IsDisposed || message.IsDisposed) return;
                bool hasRecords = grid.Rows.Count > (grid.NewRowIndex >= 0 ? 1 : 0);
                int header = grid.ColumnHeadersVisible ? grid.ColumnHeadersHeight : 0;
                int top = Math.Max(header + 12, (grid.ClientSize.Height + header - 38) / 2);
                message.Bounds = new Rectangle(5, top, Math.Max(1, grid.ClientSize.Width - 10), 38);
                message.Visible = !hasRecords && grid.ClientSize.Height > header + 72;
                if (message.Visible) message.BringToFront();
            };
            grid.DataBindingComplete += (sender, args) => refresh();
            grid.RowsAdded += (sender, args) => refresh();
            grid.RowsRemoved += (sender, args) => refresh();
            grid.SizeChanged += (sender, args) => refresh();
            grid.VisibleChanged += (sender, args) => refresh();
            refresh();
        }

        private void ApplyDoctorCard(TableLayoutPanel card, Color background, Color accent, string symbol, bool large)
        {
            bool ar = TranslationClass.IsArabic;
            card.BackColor = Color.White;
            card.Margin = new Padding(4, 3, 4, 3);
            int gutter = large ? 52 : 33;
            card.Padding = ar ? new Padding(8, 2, gutter, 2) : new Padding(gutter, 2, 8, 2);
            card.Paint += (s, e) =>
            {
                DrawDoctorOutline(card, e.Graphics, DoctorBorder);
                int iconSize = large ? 23 : 17;
                int tileSize = large ? 35 : 25;
                int x = ar ? card.Width - gutter + (gutter - tileSize) / 2 : (gutter - tileSize) / 2;
                int y = large ? 12 : 5;
                Rectangle tile = new Rectangle(x, y, tileSize, tileSize);
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var path = DoctorRoundedPath(tile, 5))
                using (var brush = new SolidBrush(background))
                    e.Graphics.FillPath(brush, path);
                int pad = (tileSize - iconSize) / 2;
                DrawDoctorIcon(e.Graphics, new Rectangle(x + pad, y + pad, iconSize, iconSize), accent, symbol);
            };
            foreach (Control c in card.Controls)
            {
                Label label = c as Label;
                if (label == null || label is LinkLabel) continue;
                bool heading = card.GetRow(label) == 0;
                label.ForeColor = heading ? DoctorMuted : DoctorInk;
                label.AutoEllipsis = true;
                label.Font = heading ? NewDoctorFont(9F, true) : NewDoctorFont(large ? 15F : 12F, true);
            }
        }

        private void StyleDoctorCaption(Label label, string icon)
        {
            label.Padding = TranslationClass.IsArabic
                ? new Padding(0, 0, 24, 0) : new Padding(24, 0, 0, 0);
            label.Paint += (s, e) =>
            {
                int x = TranslationClass.IsArabic ? label.Width - 20 : 2;
                DrawDoctorIcon(e.Graphics, new Rectangle(x, Math.Max(1, (label.Height - 17) / 2), 17, 17),
                    DoctorMuted, icon);
            };
        }

        private void DoctorFrameInput(TableLayoutPanel layout, TextBox input)
        {
            int row = layout.GetRow(input), col = layout.GetColumn(input);
            int rows = layout.GetRowSpan(input), cols = layout.GetColumnSpan(input);
            int tabIndex = input.TabIndex;
            bool ar = TranslationClass.IsArabic;
            var frame = new Panel
            {
                BackColor = Color.White,
                Dock = DockStyle.Fill,
                Margin = input.Multiline ? new Padding(4, 3, 4, 4) : new Padding(4, 2, 4, 2),
                Padding = input.Multiline
                    ? (ar ? new Padding(17, 6, 8, 6) : new Padding(8, 6, 17, 6))
                    : (ar ? new Padding(16, 3, 8, 2) : new Padding(8, 3, 16, 2)),
                TabIndex = tabIndex,
                TabStop = false
            };
            frame.Paint += (s, e) => DrawDoctorOutline(frame, e.Graphics,
                input.Focused ? DoctorTeal : DoctorBorder);
            frame.Click += (s, e) => { if (input.Enabled) input.Focus(); };
            input.Enter += (s, e) => frame.Invalidate();
            input.Leave += (s, e) => frame.Invalidate();
            input.EnabledChanged += (s, e) =>
            {
                frame.BackColor = input.Enabled ? Color.White : DoctorHeaderRow;
                input.BackColor = frame.BackColor;
                frame.Invalidate();
            };
            layout.Controls.Remove(input);
            input.BorderStyle = BorderStyle.None;
            input.Margin = System.Windows.Forms.Padding.Empty;
            input.Dock = DockStyle.Fill;
            input.ForeColor = DoctorInk;
            input.BackColor = Color.White;
            input.Font = NewDoctorFont(10F);
            frame.Controls.Add(input);
            layout.Controls.Add(frame, col, row);
            layout.SetRowSpan(frame, rows);
            layout.SetColumnSpan(frame, cols);
            frame.BackColor = input.Enabled ? Color.White : DoctorHeaderRow;
            input.BackColor = frame.BackColor;
        }

        private void StyleDoctorVitalsFields()
        {
            string[] keys = { "Pulse", "Temperature", "BloodPressure", "Weight" };
            string[] icons = { "pulse", "temperature", "pressure", "weight" };
            Color[] accents = { Color.FromArgb(164, 47, 83), Color.FromArgb(25, 100, 156), DoctorTeal,
                Color.FromArgb(133, 83, 22) };
            Color[] fills = { Color.FromArgb(252, 239, 243), Color.FromArgb(234, 244, 252),
                DoctorTealLight, Color.FromArgb(251, 244, 226) };
            for (int i = 0; i < keys.Length; i++)
            {
                TextBox input;
                if (!_doctorVitalInputs.TryGetValue(keys[i], out input)) continue;
                TableLayoutPanel card = input.Parent as TableLayoutPanel;
                if (card == null) continue;
                string symbol = icons[i];
                Color accent = accents[i], fill = fills[i];
                card.BackColor = Color.White;
                card.Padding = new Padding(12, 9, 12, 9);
                card.Margin = new Padding(5, 4, 5, 4);
                card.Paint += (s, e) =>
                {
                    DrawDoctorOutline(card, e.Graphics, DoctorBorder);
                    bool ar = TranslationClass.IsArabic;
                    using (var brush = new SolidBrush(accent))
                        e.Graphics.FillRectangle(brush, ar ? card.Width - 3 : 0, 0, 3, card.Height);
                };
                foreach (Label caption in card.Controls.OfType<Label>())
                {
                    caption.ForeColor = DoctorInk;
                    caption.Font = NewDoctorFont(10F, true);
                    caption.Padding = TranslationClass.IsArabic ? new Padding(0, 0, 28, 0) : new Padding(28, 0, 0, 0);
                    caption.Paint += (s, e) =>
                    {
                        int x = TranslationClass.IsArabic ? caption.Width - 24 : 1;
                        Rectangle tile = new Rectangle(x, Math.Max(0, (caption.Height - 23) / 2), 23, 23);
                        using (var brush = new SolidBrush(fill)) e.Graphics.FillRectangle(brush, tile);
                        DrawDoctorIcon(e.Graphics, Rectangle.Inflate(tile, -3, -3), accent, symbol);
                    };
                }
                DoctorFrameInput(card, input);
                input.Font = NewDoctorFont(13F);
                input.TextAlign = HorizontalAlignment.Right;
            }
        }

        private static void DrawDoctorOutline(Control control, Graphics g, Color color)
        {
            if (control.Width < 2 || control.Height < 2) return;
            using (var pen = new Pen(color))
                g.DrawRectangle(pen, 0, 0, control.Width - 1, control.Height - 1);
        }

        private void PaintDoctorQueueHeader(object sender, PaintEventArgs e)
        {
            Rectangle r = ((Control)sender).ClientRectangle;
            if (r.Width < 2 || r.Height < 2) return;
            bool ar = TranslationClass.IsArabic;
            DrawDoctorIcon(e.Graphics, new Rectangle(ar ? r.Width - 25 : 5,
                (r.Height - 19) / 2, 19, 19), DoctorPurple, "person");
            using (var pen = new Pen(DoctorBorder)) e.Graphics.DrawLine(pen, 0, r.Height - 1, r.Width, r.Height - 1);
        }

        private void PaintDoctorSection(GroupBox box, PaintEventArgs e, string icon)
        {
            Rectangle r = box.ClientRectangle;
            if (r.Width < 4 || r.Height < 4) return;
            using (var fill = new SolidBrush(Color.White)) e.Graphics.FillRectangle(fill, r);
            int headerHeight = Math.Min(25, r.Height - 2);
            bool ar = TranslationClass.IsArabic;
            DrawDoctorIcon(e.Graphics, new Rectangle(ar ? r.Width - 26 : 8, 4, 17, 17), DoctorPurple, icon);
            var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine;
            flags |= ar ? TextFormatFlags.RightToLeft | TextFormatFlags.Right : TextFormatFlags.Left;
            TextRenderer.DrawText(e.Graphics, box.Text, box.Font,
                new Rectangle(ar ? 8 : 30, 0, Math.Max(1, r.Width - 38), headerHeight), DoctorInk, flags);
            DrawDoctorOutline(box, e.Graphics, DoctorBorder);
        }

        // Native flat buttons retain normal keyboard focus, press and disabled rendering.
        // Icons are small reusable bitmaps; the button surfaces themselves are never painted.
        private void StyleDoctorButton(Button button, Color background, Color hover, Color ink, Color border, string icon)
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderSize = 1;
            button.FlatAppearance.BorderColor = border;
            button.FlatAppearance.MouseOverBackColor = hover;
            button.FlatAppearance.MouseDownBackColor = hover;
            button.BackColor = background;
            button.ForeColor = ink;
            button.UseVisualStyleBackColor = false;
            button.Font = NewDoctorFont(10F, true);
            button.Cursor = Cursors.Hand;
            button.TextAlign = ContentAlignment.MiddleCenter;
            button.ImageAlign = ContentAlignment.MiddleCenter;
            button.TextImageRelation = TextImageRelation.ImageBeforeText;
            button.AutoEllipsis = true;
            // Existing captions already include "+", so avoid duplicating the visual plus.
            SetDoctorButtonIcon(button, icon == "plus" && button.Text.Contains("+") ? null : icon, ink);
            button.Disposed += (s, e) =>
            {
                Image image = button.Image;
                if (image != null) image.Dispose();
            };
            Action update = () =>
            {
                button.BackColor = button.Enabled ? background : DoctorHeaderRow;
                button.ForeColor = button.Enabled ? ink : DoctorMuted;
                button.FlatAppearance.BorderColor = button.Enabled ? border : DoctorBorder;
            };
            button.EnabledChanged += (s, e) => update();
            update();
        }

        private void SetDoctorButtonIcon(Button button, string icon, Color color)
        {
            Image previous = button.Image;
            if (string.IsNullOrEmpty(icon)) button.Image = null;
            else
            {
                int size = 18;
                var bitmap = new Bitmap(size, size, System.Drawing.Imaging.PixelFormat.Format32bppPArgb);
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.Clear(Color.Transparent);
                    g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
                    DrawDoctorIcon(g, new Rectangle(1, 1, size - 2, size - 2), color, icon);
                }
                button.Image = bitmap;
            }
            if (previous != null) previous.Dispose();
        }

        // The original TabControl still owns its original TabPages and selection logic.
        // A flat native-button navigation bar replaces only the themed Windows tab headers.
        private void BuildDoctorWorkspace()
        {
            bool ar = TranslationClass.IsArabic;
            var tabs = tcVisitInfo as DoctorWorkspaceTabControl;
            if (tabs == null) return;
            tabs.HideNativeHeaders = true;
            tabs.DrawMode = TabDrawMode.Normal;
            tabs.TabStop = false;
            _doctorWorkspace = new TableLayoutPanel
            {
                Name = "docPolishedWorkspace",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(1),
                BackColor = DoctorBorder,
                ColumnCount = 1,
                RowCount = 2
            };
            _doctorWorkspace.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            _doctorWorkspace.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
            _doctorWorkspace.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _doctorNavigation = new TableLayoutPanel
            {
                Name = "docPolishedNavigation",
                Dock = DockStyle.Fill,
                Margin = new Padding(0),
                Padding = new Padding(4, 2, 4, 0),
                BackColor = Color.White,
                ColumnCount = 1,
                RowCount = 1,
                RightToLeft = ar ? RightToLeft.Yes : RightToLeft.No
            };
            _doctorNavigation.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            _doctorNavigationTip = new ToolTip();

            panel3.SuspendLayout();
            _doctorWorkspace.SuspendLayout();
            try
            {
                int index = panel3.Controls.GetChildIndex(tcVisitInfo);
                panel3.Controls.Remove(tcVisitInfo);
                panel3.Controls.Add(_doctorWorkspace);
                panel3.Controls.SetChildIndex(_doctorWorkspace, index);
                tcVisitInfo.Margin = new Padding(0, 1, 0, 0);
                tcVisitInfo.Dock = DockStyle.Fill;
                _doctorWorkspace.Controls.Add(_doctorNavigation, 0, 0);
                _doctorWorkspace.Controls.Add(tcVisitInfo, 0, 1);
            }
            finally
            {
                _doctorWorkspace.ResumeLayout(true);
                panel3.ResumeLayout(true);
            }

            tcVisitInfo.ControlAdded += (s, e) => QueueDoctorNavigationRefresh();
            tcVisitInfo.ControlRemoved += (s, e) => QueueDoctorNavigationRefresh();
            tcVisitInfo.SelectedIndexChanged += (s, e) => UpdateDoctorNavigationState();
            RefreshDoctorNavigation();
        }

        private void QueueDoctorNavigationRefresh()
        {
            if (_doctorNavigation == null || _doctorNavigationPending || IsDisposed || Disposing) return;
            if (!IsHandleCreated) return; // Load calls RefreshDoctorNavigation after adding Vitals.
            _doctorNavigationPending = true;
            BeginInvoke((MethodInvoker)(() =>
            {
                _doctorNavigationPending = false;
                RefreshDoctorNavigation();
            }));
        }

        private string DoctorNavigationIcon(TabPage page)
        {
            return page == _doctorVitalsTab ? "pulse" : page == tpVisitInfo ? "doctor" :
                page == tpServices ? "services" : page == tpPrescriptionInfo ? "medicine" : "lab";
        }

        private void RefreshDoctorNavigation()
        {
            if (_doctorNavigation == null || _doctorNavigation.IsDisposed || IsDisposed ||
                Disposing || _doctorNavigationUpdating) return;
            var pages = tcVisitInfo.TabPages.Cast<TabPage>().ToArray();
            if (_doctorNavPages.SequenceEqual(pages))
            {
                UpdateDoctorNavigationState();
                return;
            }
            _doctorNavigationUpdating = true;
            _doctorNavigation.SuspendLayout();
            try
            {
                foreach (Control child in _doctorNavigation.Controls.Cast<Control>().ToArray()) child.Dispose();
                _doctorNavigation.Controls.Clear();
                _doctorNavigation.ColumnStyles.Clear();
                _doctorNavPages.Clear();
                _doctorNavButtons.Clear();
                _doctorNavIndicators.Clear();
                _doctorNavigation.ColumnCount = Math.Max(1, pages.Length);
                foreach (TabPage page in pages)
                {
                    int col = _doctorNavPages.Count;
                    _doctorNavigation.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / pages.Length));
                    var item = new Panel { Dock = DockStyle.Fill, Margin = new Padding(2, 0, 2, 0), BackColor = Color.White };
                    var underline = new Panel { Dock = DockStyle.Bottom, Height = 3, BackColor = Color.White };
                    var button = new Button
                    {
                        Text = page.Text,
                        Dock = DockStyle.Fill,
                        Margin = new Padding(0),
                        Font = NewDoctorFont(10F, true),
                        FlatStyle = FlatStyle.Flat,
                        UseVisualStyleBackColor = false,
                        AutoEllipsis = true,
                        Cursor = Cursors.Hand,
                        TextAlign = ContentAlignment.MiddleCenter,
                        ImageAlign = ContentAlignment.MiddleCenter,
                        TextImageRelation = TextImageRelation.ImageBeforeText,
                        RightToLeft = TranslationClass.IsArabic ? RightToLeft.Yes : RightToLeft.No
                    };
                    button.FlatAppearance.BorderSize = 0;
                    button.Click += (s, e) =>
                    {
                        // Preserve previous workflow behaviour: disabled pages may be viewed,
                        // but their existing disabled fields and actions remain disabled.
                        if (tcVisitInfo.TabPages.Contains(page)) tcVisitInfo.SelectedTab = page;
                    };
                    button.Disposed += (s, e) => { if (button.Image != null) button.Image.Dispose(); };
                    item.Controls.Add(button);
                    item.Controls.Add(underline);
                    _doctorNavigation.Controls.Add(item, col, 0);
                    _doctorNavPages.Add(page);
                    _doctorNavButtons.Add(page, button);
                    _doctorNavIndicators.Add(page, underline);
                    if (_doctorObservedPages.Add(page))
                    {
                        page.TextChanged += (s, e) => UpdateDoctorNavigationState();
                        page.EnabledChanged += (s, e) => UpdateDoctorNavigationState();
                    }
                }
            }
            finally
            {
                _doctorNavigation.ResumeLayout(true);
                _doctorNavigationUpdating = false;
            }
            UpdateDoctorNavigationState();
        }

        private void UpdateDoctorNavigationState()
        {
            if (_doctorNavigation == null || _doctorNavigation.IsDisposed ||
                _doctorNavigationUpdating || IsDisposed || Disposing) return;
            foreach (TabPage page in _doctorNavPages)
            {
                Button button = _doctorNavButtons[page];
                bool selected = tcVisitInfo.SelectedTab == page;
                Color ink = selected ? DoctorTeal : page.Enabled ? DoctorInk : DoctorMuted;
                Color surface = selected ? DoctorTealLight : Color.White;
                button.Text = page.Text;
                button.BackColor = surface;
                button.ForeColor = ink;
                button.FlatAppearance.MouseOverBackColor = selected ? DoctorTealLight : DoctorHeaderRow;
                button.FlatAppearance.MouseDownBackColor = DoctorTealLight;
                _doctorNavIndicators[page].BackColor = selected ? DoctorTeal : DoctorBorder;
                if (!(button.Tag is Color) || (Color)button.Tag != ink)
                {
                    SetDoctorButtonIcon(button, DoctorNavigationIcon(page), ink);
                    button.Tag = ink;
                }
                _doctorNavigationTip.SetToolTip(button, page.Text);
            }
        }

        private void PaintDoctorQueueStatus(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
                dgvDoctorQueue.Columns[e.ColumnIndex].Name != "StatusText") return;
            string text = Convert.ToString(e.FormattedValue);
            if (string.IsNullOrWhiteSpace(text)) return;
            string raw = Convert.ToString(e.Value);
            Color fill = Color.FromArgb(231, 226, 251), ink = DoctorPurple;
            if (raw == "In Progress" || raw == "Progress" || raw == "Ready for Doctor")
            { fill = Color.FromArgb(208, 244, 232); ink = Color.FromArgb(0, 107, 86); }
            else if (raw == "In Queue" || raw == "Waiting for Vitals")
            { fill = Color.FromArgb(255, 237, 202); ink = Color.FromArgb(136, 81, 12); }
            Rectangle chip = Rectangle.Inflate(e.CellBounds, -3, -5);
            if (chip.Width < 30 || chip.Height < 12) return;
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground |
                DataGridViewPaintParts.Border);
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using (var path = DoctorRoundedPath(chip, 9))
            using (var brush = new SolidBrush(fill)) e.Graphics.FillPath(brush, path);
            var flags = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis;
            if (TranslationClass.IsArabic) flags |= TextFormatFlags.RightToLeft;
            TextRenderer.DrawText(e.Graphics, text, e.CellStyle.Font ?? dgvDoctorQueue.Font,
                Rectangle.Inflate(chip, -2, 0), ink, flags);
            if ((e.State & DataGridViewElementStates.Selected) != 0 && dgvDoctorQueue.Focused)
                e.Paint(e.ClipBounds, DataGridViewPaintParts.Focus);
            e.Handled = true;
        }

        // Small original vector icons, rendered sharply at the actual control size.
        private static void DrawDoctorIcon(Graphics g, Rectangle r, Color color, string icon)
        {
            if (r.Width <= 0 || r.Height <= 0) return;
            var state = g.Save();
            try
            {
                g.TranslateTransform(r.X, r.Y);
                g.ScaleTransform(r.Width / 24F, r.Height / 24F);
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                using (var p = new Pen(color, 1.8F))
                {
                    p.StartCap = p.EndCap = System.Drawing.Drawing2D.LineCap.Round;
                    p.LineJoin = System.Drawing.Drawing2D.LineJoin.Round;
                    switch (icon)
                    {
                        case "person":
                            g.DrawEllipse(p, 8, 2, 8, 8); g.DrawArc(p, 3, 11, 18, 17, 190, 160); break;
                        case "doctor":
                            g.DrawArc(p, 3, 2, 11, 13, 0, 180); g.DrawLine(p, 3, 2, 3, 8);
                            g.DrawLine(p, 14, 2, 14, 8); g.DrawArc(p, 8, 12, 12, 10, 0, 180);
                            g.DrawLine(p, 20, 12, 20, 17); g.DrawEllipse(p, 17, 7, 6, 6); break;
                        case "calendar":
                            g.DrawRectangle(p, 3, 5, 18, 16); g.DrawLine(p, 3, 10, 21, 10);
                            g.DrawLine(p, 8, 2, 8, 7); g.DrawLine(p, 16, 2, 16, 7);
                            g.DrawLine(p, 8, 14, 10, 14); g.DrawLine(p, 14, 14, 16, 14); break;
                        case "clipboard":
                            g.DrawRectangle(p, 5, 4, 14, 18); g.DrawRectangle(p, 8, 2, 8, 5);
                            g.DrawLine(p, 8, 12, 16, 12); g.DrawLine(p, 8, 16, 16, 16); break;
                        case "notes":
                            g.DrawRectangle(p, 3, 3, 18, 17);
                            g.DrawLine(p, 7, 7, 17, 7); g.DrawLine(p, 7, 11, 17, 11);
                            g.DrawLine(p, 7, 15, 13, 15); break;
                        case "pulse":
                            g.DrawLines(p, new[] { new Point(1, 12), new Point(6, 12), new Point(9, 5),
                                new Point(13, 19), new Point(16, 10), new Point(18, 12), new Point(23, 12) }); break;
                        case "temperature":
                            g.DrawArc(p, 9, 2, 6, 12, 180, 180); g.DrawLine(p, 9, 8, 9, 15);
                            g.DrawLine(p, 15, 8, 15, 15); g.DrawArc(p, 7, 13, 10, 9, 315, 270);
                            g.DrawLine(p, 12, 7, 12, 18); break;
                        case "pressure":
                            g.DrawRectangle(p, 3, 3, 12, 13); g.DrawLine(p, 6, 7, 12, 7);
                            g.DrawLine(p, 6, 10, 12, 10); g.DrawLine(p, 9, 16, 9, 20);
                            g.DrawArc(p, 9, 15, 10, 7, 0, 180); g.DrawLine(p, 19, 10, 19, 19); break;
                        case "weight":
                            g.DrawRectangle(p, 3, 4, 18, 17); g.DrawArc(p, 7, 5, 10, 10, 0, 180);
                            g.DrawLine(p, 12, 10, 15, 8); break;
                        case "services":
                            g.DrawPolygon(p, new[] { new Point(12, 2), new Point(22, 8), new Point(12, 14), new Point(2, 8) });
                            g.DrawLines(p, new[] { new Point(2, 13), new Point(12, 19), new Point(22, 13) }); break;
                        case "medicine":
                            var pillState = g.Save();
                            g.TranslateTransform(12, 12); g.RotateTransform(-45);
                            using (var path = DoctorRoundedPath(new Rectangle(-10, -5, 20, 10), 5)) g.DrawPath(p, path);
                            g.DrawLine(p, 0, -5, 0, 5); g.Restore(pillState); break;
                        case "lab":
                            g.DrawLines(p, new[] { new Point(9, 2), new Point(9, 10), new Point(3, 20),
                                new Point(21, 20), new Point(15, 10), new Point(15, 2) });
                            g.DrawLine(p, 7, 2, 17, 2); g.DrawLine(p, 7, 15, 17, 15); break;
                        case "save":
                            g.DrawRectangle(p, 3, 3, 18, 18); g.DrawRectangle(p, 7, 3, 10, 7);
                            g.DrawRectangle(p, 7, 14, 10, 7); break;
                        case "calendarAction":
                            g.DrawRectangle(p, 3, 4, 18, 17); g.DrawLine(p, 3, 9, 21, 9); break;
                        case "refresh":
                            g.DrawArc(p, 4, 4, 16, 16, 30, 290);
                            g.DrawLines(p, new[] { new Point(20, 3), new Point(20, 9), new Point(14, 9) }); break;
                        case "next":
                            if (TranslationClass.IsArabic)
                            {
                                g.DrawLine(p, 21, 12, 4, 12);
                                g.DrawLines(p, new[] { new Point(10, 6), new Point(4, 12), new Point(10, 18) });
                            }
                            else
                            {
                                g.DrawLine(p, 3, 12, 20, 12);
                                g.DrawLines(p, new[] { new Point(14, 6), new Point(20, 12), new Point(14, 18) });
                            }
                            break;
                        case "close":
                            g.DrawLine(p, 6, 6, 18, 18); g.DrawLine(p, 18, 6, 6, 18); break;
                        case "plus":
                            g.DrawLine(p, 12, 5, 12, 19); g.DrawLine(p, 5, 12, 19, 12); break;
                        case "check":
                            g.DrawEllipse(p, 2, 2, 20, 20);
                            g.DrawLines(p, new[] { new Point(7, 12), new Point(10, 15), new Point(17, 8) }); break;
                    }
                }
            }
            finally { g.Restore(state); }
        }

        private void RefreshDoctorStationLayout()
        {
            if (_doctorStationLayoutBusy || IsDisposed || Disposing)
                return;

            _doctorStationLayoutBusy = true;
            try
            {
                int width = Math.Max(300, Math.Min(455,
                    (int)(panel3.ClientSize.Width * 0.31)));
                if (pnlWaittingList.Width != width)
                    pnlWaittingList.Width = width;
            }
            finally
            {
                _doctorStationLayoutBusy = false;
            }

        }

        private void ApplyDoctorGridPresentation()
        {
            bool ar = TranslationClass.IsArabic;
            foreach (DataGridView grid in new[] { dgvDoctorQueue, dgvServices, dgvMedicines })
            {
                grid.RightToLeft = ar ? RightToLeft.Yes : RightToLeft.No;
                grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    bool numeric = column.Name.IndexOf("ID", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        column.Name.IndexOf("Price", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        column.Name.IndexOf("Quantity", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        column.Name.IndexOf("Discount", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        column.Name == "Total";
                    if (column is DataGridViewImageColumn || column is DataGridViewCheckBoxColumn)
                    {
                        column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                        column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                        column.Width = grid == dgvDoctorQueue ? 38 : 58;
                        if (column.Name == "Delete") column.HeaderText = ar ? "حذف" : "Delete";
                        if (column.Name == "Edit") column.HeaderText = ar ? "تعديل" : "Edit";
                    }
                    else
                    {
                        column.DefaultCellStyle.Alignment = numeric || ar ?
                            DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft;
                    }
                }
            }
            if (dgvDoctorQueue.Columns.Contains("VisitID")) dgvDoctorQueue.Columns["VisitID"].MinimumWidth = 34;
            if (dgvDoctorQueue.Columns.Contains("AppointmentID")) dgvDoctorQueue.Columns["AppointmentID"].MinimumWidth = 35;
            if (dgvDoctorQueue.Columns.Contains("PatientName")) dgvDoctorQueue.Columns["PatientName"].MinimumWidth = 64;
            if (dgvDoctorQueue.Columns.Contains("CheckInTime")) dgvDoctorQueue.Columns["CheckInTime"].MinimumWidth = 53;
            if (dgvDoctorQueue.Columns.Contains("StatusText")) dgvDoctorQueue.Columns["StatusText"].MinimumWidth = 71;
            SetDoctorColumnWeight(dgvDoctorQueue, "VisitID", 11);
            SetDoctorColumnWeight(dgvDoctorQueue, "AppointmentID", 11);
            SetDoctorColumnWeight(dgvDoctorQueue, "PatientName", 34);
            SetDoctorColumnWeight(dgvDoctorQueue, "CheckInTime", 20);
            SetDoctorColumnWeight(dgvDoctorQueue, "StatusText", 24);
            SetDoctorColumnWeight(dgvServices, "ServiceName", 30);
            SetDoctorColumnWeight(dgvServices, "SavedServicePrice", 17);
            SetDoctorColumnWeight(dgvServices, "Quantity", 14);
            SetDoctorColumnWeight(dgvServices, "Discount", 18);
            SetDoctorColumnWeight(dgvServices, "Total", 21);
            SetDoctorColumnWeight(dgvMedicines, "SavedMedicineName", 24);
            SetDoctorColumnWeight(dgvMedicines, "Dosage", 13);
            SetDoctorColumnWeight(dgvMedicines, "Instructions", 18);
            SetDoctorColumnWeight(dgvMedicines, "SavedMedicinePrice", 12);
            SetDoctorColumnWeight(dgvMedicines, "Quantity", 8);
            SetDoctorColumnWeight(dgvMedicines, "Frequency", 9);
            SetDoctorColumnWeight(dgvMedicines, "DiscountAmount", 10);
            SetDoctorColumnWeight(dgvMedicines, "Total", 12);
            // Keep names/dosage readable, including on the narrow queue side.
            if (dgvDoctorQueue.Columns.Contains("PatientName"))
                dgvDoctorQueue.Columns["PatientName"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            if (dgvDoctorQueue.Columns.Contains("StatusText"))
                dgvDoctorQueue.Columns["StatusText"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            if (dgvDoctorQueue.Columns.Contains("CheckInTime"))
            {
                dgvDoctorQueue.Columns["CheckInTime"].DefaultCellStyle.Format = "HH:mm";
                dgvDoctorQueue.Columns["CheckInTime"].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }
        }

        private void SetDoctorColumnWeight(DataGridView grid, string name, float weight)
        {
            if (grid.Columns.Contains(name))
                grid.Columns[name].FillWeight = weight;
        }

        private void FormatDoctorQueueStatus(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 ||
                dgvDoctorQueue.Columns[e.ColumnIndex].Name != "StatusText" || e.Value == null)
                return;
            string value = Convert.ToString(e.Value);
            // Display colors and Arabic captions only. The underlying status is untouched.
            switch (value.Trim())
            {
                case "Ready for Doctor":
                    e.CellStyle.ForeColor = Color.FromArgb(19, 111, 78);
                    if (TranslationClass.IsArabic) e.Value = "جاهز للطبيب";
                    break;
                case "In Progress":
                case "Progress":
                    e.CellStyle.ForeColor = Color.FromArgb(0, 112, 110);
                    if (TranslationClass.IsArabic) e.Value = "قيد المعالجة";
                    break;
                case "In Queue":
                    e.CellStyle.ForeColor = Color.FromArgb(132, 85, 15);
                    if (TranslationClass.IsArabic) e.Value = "في الانتظار";
                    break;
                case "Waiting for Vitals":
                    if (TranslationClass.IsArabic) e.Value = "بانتظار العلامات الحيوية";
                    break;
                default:
                    string translated;
                    if (TranslationClass.IsArabic &&
                        TranslationClass.sidebarTranslations.TryGetValue(value, out translated))
                        e.Value = translated;
                    break;
            }
            e.FormattingApplied = true;
        }

        private void DoctorQueueDateChanged(object sender, EventArgs e)
        {
            docQueueDate.Enabled = !docQueueToday.Checked;
            if (_doctorQueueFiltersReady && _Mode == enMode.AddNew && pnlWaittingList.Visible)
                _RefreshQueueData();
        }

        private void DoctorQueueSearchChanged(object sender, EventArgs e)
        {
            if (!_doctorQueueFiltersReady) return;
            ApplyDoctorQueueSearch();
            dgvDoctorQueue.ClearSelection();
            dgvDoctorQueue.CurrentCell = null;
            UpdateDoctorQueueCount();
        }

        private void ApplyDoctorQueueSearch()
        {
            DataView view = dgvDoctorQueue.DataSource as DataView;
            if (view == null || !view.Table.Columns.Contains("PatientName"))
                return;
            string search = docQueueSearch.Text.Trim();
            // Escape DataView LIKE metacharacters and apostrophes.
            string escaped = string.Concat(search.Select(c =>
                c == '\'' ? "''" : c == '[' || c == ']' || c == '*' || c == '%' ? "[" + c + "]" : c.ToString()));
            view.RowFilter = search.Length == 0 ? string.Empty : "PatientName LIKE '%" + escaped + "%'";
        }

        private void UpdateDoctorQueueCount()
        {
            lblRecordsCount.Text = dgvDoctorQueue.Rows.Cast<DataGridViewRow>()
                .Count(r => !r.IsNewRow).ToString();
        }

        private void UpdateDoctorDateCaption()
        {
            string date = DateTime.Now.ToString("dd/MM/yyyy  HH:mm");
            if (lbDate.Text != date) lbDate.Text = date;
        }

        private void UpdateDoctorLabCount()
        {
            lblSelected.Text = (TranslationClass.IsArabic ? "الفحوصات المحددة: " : "Selected tests: ")
                + selectedTestIDs.Count.ToString();
        }

        #endregion

        #region UI Feedback (Professional Messaging)
        private void ShowSuccess(string message) => MessageBox.Show(message, "✅ Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        private void ShowError(string message) => MessageBox.Show(message, "❌ Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        private void ShowWarning(string message) => MessageBox.Show(message, "⚠️ Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        private DialogResult ConfirmAction(string message) => MessageBox.Show(message, "❓ Confirm Action", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        #endregion

        #region Refactored Helper Functions

        private void RefreshGrid(DataGridView dgv, object dataSource)
        {
            dgv.DataSource = null;
            dgv.DataSource = dataSource;
        }

        private void DeleteRowFromGrid(DataGridView dgv, DataTable dt, DataGridViewCellEventArgs e, string msg)
        {
            if (dt == null || e.RowIndex < 0 || e.ColumnIndex < 0 ||
                e.RowIndex >= dgv.Rows.Count || e.ColumnIndex >= dgv.Columns.Count ||
                dgv.Columns[e.ColumnIndex].Name != "Delete") return;

            DataRowView view = dgv.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (view == null) return;
            if (ConfirmAction(msg) != DialogResult.Yes) return;
            view.Row.Delete();
            RefreshGrid(dgv, dt);
        }


        private void SetFormControlsState(bool isEnabled)
        {
            pnlVisitInfo.Enabled = isEnabled;
            pnlServicesInfo.Enabled = isEnabled;
            pnlPrescriptionInfo.Enabled = isEnabled;

            btnFullSave.Enabled = isEnabled;

            tpServices.Enabled = isEnabled;
            tpPrescriptionInfo.Enabled = isEnabled;

            if (_doctorVitalsTab != null)
                _doctorVitalsTab.Enabled = isEnabled;

            foreach (TextBox txt in _doctorVitalInputs.Values)
            {
                txt.Enabled = isEnabled;
                txt.ReadOnly = !isEnabled;
            }

            if (_doctorVitalsSave != null)
                _doctorVitalsSave.Enabled = isEnabled;

            if (_doctorVitalsNext != null)
                _doctorVitalsNext.Enabled = isEnabled;
        }

        #endregion
        #region Initialization
        private void frmDoctor_Load(object sender, EventArgs e)
        {

            if (!CheckAuth()) return;

            _SetupUI();
            pnlWaittingList.BackColor = DoctorCanvas;
            dgvDoctorQueue.BackgroundColor = Color.White;
            dgvDoctorQueue.Visible = true;
            dgvDoctorQueue.BringToFront();
            _FillServicesInCheckBox();
            timer2.Start();

            if (_Mode == enMode.AddNew)
                _LoadAddNewMode();
            else if (_Mode == enMode.Update)
                _LoadUpdateMode();
            else
                _LoadShowMode();

            // Apply translations after mode-specific labels and grid columns are initialized.
            ApplyDoctorTranslations();
            if (_doctorVitalsTab != null &&
    !tcVisitInfo.TabPages.Contains(_doctorVitalsTab))
            {
                tcVisitInfo.TabPages.Insert(0, _doctorVitalsTab);
            }

            if (_doctorVitalsTab != null)
            {
                _doctorVitalsTab.Text = TranslationClass.IsArabic
                    ? "العلامات الحيوية"
                    : "Vitals Entry";
            }
            _doctorQueueFiltersReady = true;
            RefreshDoctorStationLayout();
            RefreshDoctorNavigation();
            UpdateDoctorDateCaption();
            UpdateDoctorLabCount();


        }




        private void TranslateDoctorControls(Control parent, System.Collections.Generic.Dictionary<string, string> translations)
        {
            if (parent == null)
                return;

            foreach (Control control in parent.Controls)
            {
                if ((control is Label || control is ButtonBase || control is GroupBox || control is TabPage) &&
                    !string.IsNullOrWhiteSpace(control.Text))
                {
                    string translated;
                    string originalText = control.Text.Trim();

                    // The queue's record label may include a leading colon/spacing.
                    if (originalText.IndexOf("Records #", StringComparison.OrdinalIgnoreCase) >= 0)
                    {
                        control.Text = "عدد السجلات:";
                    }
                    // First try the complete caption, including any arrow.
                    else if (translations.TryGetValue(originalText, out translated))
                    {
                        control.Text = translated;
                    }
                    else
                    {
                        // Also support captions whose arrow differs from the dictionary key.
                        string cleanedText = originalText
                            .Replace("→", "")
                            .Replace("➜", "")
                            .Replace("➔", "")
                            .Replace("←", "")
                            .Trim();

                        if (translations.TryGetValue(cleanedText, out translated))
                        {
                            // Keep the arrow direction appropriate for Arabic layout.
                            bool hasLeadingArrow = originalText.StartsWith("→") ||
                                                    originalText.StartsWith("➜") ||
                                                    originalText.StartsWith("➔");
                            control.Text = hasLeadingArrow
                                ? translated + " ←"
                                : translated;
                        }
                        else if (string.Equals(cleanedText, "View Doctor Details", StringComparison.OrdinalIgnoreCase))
                        {
                            control.Text = "عرض بيانات الطبيب";
                        }
                        else if (string.Equals(cleanedText, "View Patient Details", StringComparison.OrdinalIgnoreCase))
                        {
                            control.Text = "عرض بيانات المريض";
                        }
                        else if (string.Equals(cleanedText, "Next", StringComparison.OrdinalIgnoreCase))
                        {
                            control.Text = "التالي";
                        }
                    }
                }

                if (control.HasChildren)
                    TranslateDoctorControls(control, translations);
            }
        }

        private void TranslateDoctorGrid(DataGridView grid, System.Collections.Generic.Dictionary<string, string> translations)
        {
            if (grid == null)
                return;

            foreach (DataGridViewColumn column in grid.Columns)
            {
                string translated;
                if (translations.TryGetValue(column.HeaderText ?? string.Empty, out translated))
                    column.HeaderText = translated;
            }

            bool isArabic = TranslationClass.IsArabic;
            grid.RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No;
            grid.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            foreach (DataGridViewColumn column in grid.Columns)
            {
                column.DefaultCellStyle.Alignment = isArabic
                    ? DataGridViewContentAlignment.MiddleRight
                    : DataGridViewContentAlignment.MiddleLeft;
            }
        }

        private void ApplyDoctorTranslations()
        {
            bool isArabic = TranslationClass.IsArabic;
            ApplyDoctorArabicMirroring();

            if (!isArabic)
            {
                ApplyDoctorGridPresentation();
                return;
            }

            // Use a form-local copy so translations here do not change other forms.
            var translations = new System.Collections.Generic.Dictionary<string, string>(
                TranslationClass.sidebarTranslations);

            translations["Add Medicine +"] = "إضافة دواء +";
            translations["Add Medicen +"] = "إضافة دواء +";
            translations["Add Service +"] = "إضافة خدمة +";
            translations["Add Service"] = "إضافة خدمة";
            translations["New +"] = "جديد +";
            translations["New"] = "جديد";
            translations["Service"] = "الخدمة";
            translations["Blood Test"] = "فحص الدم";
            translations["Prescription Date"] = "تاريخ الوصفة الطبية";
            translations["Prescription Notes"] = "ملاحظات الوصفة الطبية";
            translations["Records #"] = "عدد السجلات";
            translations[":Records #"] = "عدد السجلات:";
            translations[":Records # "] = "عدد السجلات:";
            translations["Records #:"] = "عدد السجلات:";
            translations["Doctor Station"] = "محطة الطبيب";
            translations["Add New Visit"] = "إضافة زيارة جديدة";
            translations["Update Visit Info"] = "تعديل بيانات الزيارة";
            translations["Visit Details"] = "تفاصيل الزيارة";
            translations["Close"] = "إغلاق";
            translations["Patient information"] = "بيانات المريض";
            translations["Patient ID"] = "رقم المريض";
            translations["Doctor ID"] = "رقم الطبيب";
            translations["Appointment ID"] = "رقم الموعد";
            translations["Visit ID"] = "رقم الزيارة";
            translations["Patient details"] = "بيانات المريض";
            translations["Doctor details"] = "بيانات الطبيب";
            translations["Patient queue"] = "قائمة انتظار المرضى";
            translations["Refresh"] = "تحديث";
            translations["Today"] = "اليوم";
            translations["Find patient"] = "بحث عن مريض";
            translations["Patients in queue"] = "عدد المرضى في الانتظار";
            translations["Consultation"] = "الاستشارة";
            translations["Services"] = "الخدمات";
            translations["Prescription"] = "الوصفة الطبية";
            translations["Lab tests"] = "الفحوصات المخبرية";
            translations["Recorded vitals"] = "العلامات الحيوية المسجلة";
            translations["Pulse"] = "النبض";
            translations["Temperature"] = "درجة الحرارة";
            translations["Blood pressure"] = "ضغط الدم";
            translations["Weight"] = "الوزن";
            translations["Diagnosis"] = "التشخيص";
            translations["Visit notes"] = "ملاحظات الزيارة";
            translations["Next: Services"] = "التالي: الخدمات";
            translations["Next: Prescription"] = "التالي: الوصفة";
            translations["Quantity"] = "الكمية";
            translations["Discount amount"] = "قيمة الخصم";
            translations["Add service +"] = "إضافة خدمة +";
            translations["New"] = "جديد";
            translations["Prescription ID"] = "رقم الوصفة";
            translations["Add medicine +"] = "إضافة دواء +";
            translations["Prescription date"] = "تاريخ الوصفة";
            translations["Prescription notes"] = "ملاحظات الوصفة";
            translations["Search lab tests"] = "بحث عن فحص";
            translations["Available tests"] = "الفحوصات المتاحة";
            translations["In progress"] = "قيد المعالجة";
            translations["Next patient"] = "المريض التالي";
            translations["Postpone"] = "تأجيل";
            translations["Cancel visit"] = "إلغاء الزيارة";
            translations["Save visit"] = "حفظ الزيارة";
            translations["V.ID"] = "رقم الزيارة";
            translations["Ap.ID"] = "رقم الموعد";
            translations["Patient Name"] = "اسم المريض";
            translations["Check-In Time"] = "وقت الوصول";
            translations["Status"] = "الحالة";
            translations["Call"] = "نداء";
            translations["Service Name"] = "اسم الخدمة";
            translations["Unit Price"] = "سعر الوحدة";
            translations["Qty"] = "الكمية";
            translations["Discount"] = "الخصم";
            translations["Total"] = "الإجمالي";
            translations["Action"] = "إجراء";
            translations["M.Name"] = "اسم الدواء";
            translations["Dosage"] = "الجرعة";
            translations["Instructions"] = "التعليمات";
            translations["FRY"] = "التكرار";
            translations["Not recorded"] = "غير مسجلة";
            translations["Service"] = "الخدمة";

            TranslateDoctorControls(this, translations);
            TranslateDoctorGrid(dgvDoctorQueue, translations);
            TranslateDoctorGrid(dgvServices, translations);
            TranslateDoctorGrid(dgvMedicines, translations);

            // Explicitly translate only the controls marked in the screenshot.
            btnAddService.Text = "إضافة خدمة +";
            btnNewService.Text = "جديد";
            lbServeces.Text = "الخدمة";
            btnAddMedicen.Text = "إضافة دواء +";

            // Translate the dropdown display only; keep ServiceName unchanged for saving.
            DataTable serviceTable = cmbServices.DataSource as DataTable;
            if (serviceTable != null)
            {
                const string arabicDisplayColumn = "ServiceNameArabic";
                if (!serviceTable.Columns.Contains(arabicDisplayColumn))
                    serviceTable.Columns.Add(arabicDisplayColumn, typeof(string));

                foreach (DataRow row in serviceTable.Rows)
                {
                    string serviceName = Convert.ToString(row["ServiceName"]);
                    string translatedName;
                    row[arabicDisplayColumn] =
                        translations.TryGetValue(serviceName == null ? string.Empty : serviceName.Trim(), out translatedName)
                            ? translatedName
                            : serviceName;
                }

                cmbServices.DisplayMember = arabicDisplayColumn;
            }

            // DateTimePicker uses the Windows culture for month/day names.
            // Use a culture-neutral numeric date in Arabic mode to avoid English words.
            dtpPrescriptionDate.Format = DateTimePickerFormat.Custom;
            dtpPrescriptionDate.CustomFormat = "dd/MM/yyyy";

            foreach (DataGridView grid in new[] { dgvDoctorQueue, dgvServices, dgvMedicines })
            {
                if (grid == null) continue;
                grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            }

            ApplyDoctorGridPresentation();
        }

        private bool CheckAuth()
        {
            if (clsGlobal.CurrentUser.RoleID == 1 || clsGlobal.CurrentUser.RoleID == 2) return true;
            ShowError("Access Denied! You do not have permission to access this area.");
            this.Close();
            return false;
        }

        private void _SetupUI()
        {
            // Initialize Grid structures once
            _SetupServicesGrid();
            _SetupMedicinesGrid();
        }

        private void _LoadAddNewMode()
        {
            lblTitle.Text = "Add New Visit";
            pnlWaittingList.Visible = true;
            timer1.Start();
            tpServices.Enabled = false;
            tpPrescriptionInfo.Enabled = false;
            if (_doctorVitalsTab != null) _doctorVitalsTab.Enabled = false;
            if (_doctorVitalsSave != null)
                _doctorVitalsSave.Enabled = false;

            if (_doctorVitalsNext != null)
                _doctorVitalsNext.Enabled = false;
            dtpPrescriptionDate.Value = DateTime.Now;
            nudQuality.Value = 1;
            btnFullSave.Enabled = false;
            _SetupWaitingListGrid();
            _RefreshQueueData();

            if (dgvDoctorQueue.Rows.Count > 0)
            {
                _CallNextPatientInQueue();
            }
            else
            {
                llPatientInfo.Enabled = false;
                llDoctorInfo.Enabled = false;
            }

        }

        private void _LoadUpdateMode()
        {
            lblTitle.Text = "Update Visit Info";

            if (_VisitID <= 0)
            {
                ShowError("Invalid Visit ID.");
                Close();
                return;
            }

            _LoadVisitData(_VisitID);

            if (_Visit == null)
                return;

            tcVisitInfo.Dock = DockStyle.Fill;
            pnlWaittingList.Visible = false;
            LoadSavedLabTests(_VisitID);
            // Ensure Laboratory Tests tab is available in Edit Visit mode.
            if (!tcVisitInfo.TabPages.Contains(tpLabTestInfo))
            {
                tcVisitInfo.TabPages.Add(tpLabTestInfo);
            }

            tpLabTestInfo.Enabled = true;
            pnlLabTestInfo.Enabled = true;
            pnlVisitInfo.Enabled = true;
            if (_doctorVitalsTab != null) _doctorVitalsTab.Enabled = true;
            pnlServicesInfo.Enabled = true;
            tpServices.Enabled = true;
            tpPrescriptionInfo.Enabled = true;
            if (_doctorVitalsNext != null)
                _doctorVitalsNext.Enabled = true;
            bool canEditPrescription =
     _Visit.PrescriptionInfo == null ||
     _Visit.PrescriptionInfo.PrescriptionID <= 0 ||
     _Visit.PrescriptionInfo.IsPrescriptionPending();
            pnlPrescriptionInfo.Enabled = canEditPrescription;
            btnAddMedicen.Enabled = canEditPrescription;

            btnFullSave.Enabled = true;
            btnFullSave.Visible = true;

            if (!canEditPrescription)
            {
                MessageBox.Show(
                    "This prescription has already been sent to the pharmacy " +
                    "or completed.\n\n" +
                    "You can view it, but medicine changes require an authorized amendment.",
                    "Prescription Read-Only",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }
        private void _LoadShowMode()
        {
            lblTitle.Text = "Visit Details";
            _LoadVisitData(_VisitID);
            tcVisitInfo.Dock = DockStyle.Fill;

            pnlVisitInfo.Enabled = false;
            if (_doctorVitalsTab != null) _doctorVitalsTab.Enabled = false;
            btnSaveVisit.Visible = false;

            pnlServicesInfo.Enabled = false;
            btnSaveVisitServices.Visible = false;
            btnAddService.Visible = false;
            lbServeces.Visible = false;
            cmbServices.Visible = false;
            lbQuality.Visible = false;
            nudQuality.Visible = false;

            pnlPrescriptionInfo.Enabled = false;
            btnAddMedicen.Visible = false;
            lbPrescriptionDate.Visible = false;
            dtpPrescriptionDate.Visible = false;
            pbPrecriptionDate.Visible = false;
            btnFullSave.Visible = false;
        }
        #endregion

        #region Data Loading
        private void _LoadVisitData(int visitID)
        {
            _Visit = clsVisit.Find(visitID);
            if (_Visit == null)
            {
                ShowError($"Visit {visitID} not found.");
                Close();
                return;
            }
            Debug.WriteLine("========== PRESCRIPTION LOAD ==========");
            Debug.WriteLine("Visit ID: " + visitID);

            if (_Visit.PrescriptionInfo == null)
            {
                Debug.WriteLine("PrescriptionInfo is NULL");
            }
            else
            {
                Debug.WriteLine(
                    "Prescription ID: " +
                    _Visit.PrescriptionInfo.PrescriptionID);

                Debug.WriteLine(
                    "Prescription Date: " +
                    _Visit.PrescriptionInfo.PrescriptionDate);

                Debug.WriteLine(
                    "Medicine Count: " +
                    (_Visit.PrescriptionInfo.dtMedicines?.Rows.Count ?? 0));

                if (_Visit.PrescriptionInfo.dtMedicines != null)
                {
                    foreach (DataRow row in _Visit.PrescriptionInfo.dtMedicines.Rows)
                    {
                        Debug.WriteLine(
                            "Medicine: " + row["SavedMedicineName"] +
                            " | Quantity: " + row["Quantity"]);
                    }
                }
            }

            Debug.WriteLine("=======================================");
            if (_Visit == null)
            {
                ShowError($"Visit with ID {visitID} could not be found.");
                Close();
                return;
            }

            _VisitID = visitID;
            _AppointmentID = _Visit.AppointmentID;

            lbVisitID.Text = _VisitID.ToString();

            txtDiagnosis.Text = _Visit.Diagnosis ?? "";
            txtNotes.Text = _Visit.VisitNotes ?? "";

            pnlAction.Visible = false;

            _FillPatientInfo();
            _FillVitalsInfo();
            LoadDoctorVitalsInputs();

            // Load services
            dgvServices.DataSource = null;
            dgvServices.DataSource = _Visit.dtServices;

            // Load prescription associated with this visit.
            if (_Visit.PrescriptionInfo == null)
            {
                _Visit.PrescriptionInfo = clsPrescription.Find(visitID);
            }

            if (_Visit.PrescriptionInfo == null)
            {
                _Visit.PrescriptionInfo = new clsPrescription();
                _Visit.PrescriptionInfo.VisitID = visitID;
                _Visit.PrescriptionInfo.InitializePrescriptionsTable();
            }

            if (_Visit.PrescriptionInfo.dtMedicines == null ||
                _Visit.PrescriptionInfo.dtMedicines.Columns.Count == 0)
            {
                _Visit.PrescriptionInfo.InitializePrescriptionsTable();
            }

            bool canEditPrescription =
                _Visit.PrescriptionInfo.PrescriptionID <= 0 ||
                _Visit.PrescriptionInfo.IsPrescriptionPending();

            pnlPrescriptionInfo.Enabled = canEditPrescription;
            btnAddMedicen.Enabled = canEditPrescription;

            lbPrescriptionID.Text =
                _Visit.PrescriptionInfo.PrescriptionID > 0
                ? _Visit.PrescriptionInfo.PrescriptionID.ToString()
                : (TranslationClass.IsArabic ? "جديد" : "New");

            DateTime prescriptionDate =
    _Visit.PrescriptionInfo.PrescriptionDate;

            if (prescriptionDate < dtpPrescriptionDate.MinDate ||
                prescriptionDate > dtpPrescriptionDate.MaxDate)
            {
                prescriptionDate = DateTime.Today;
            }

            dtpPrescriptionDate.Value = prescriptionDate;

            txtPrescriptionNotes.Text =
                _Visit.PrescriptionInfo.PrescriptionNotes ?? "";

            dgvMedicines.DataSource = null;
            dgvMedicines.AutoGenerateColumns = true;
            dgvMedicines.DataSource = _Visit.PrescriptionInfo.dtMedicines;

            Debug.WriteLine(
                "Prescription ID: " +
                _Visit.PrescriptionInfo.PrescriptionID);

            Debug.WriteLine(
                "Medicine rows loaded: " +
                _Visit.PrescriptionInfo.dtMedicines.Rows.Count);

            tpPrescriptionInfo.Enabled = true;
            tpServices.Enabled = true;
            pnlActions.Enabled = true;
            pnlWaittingList.Visible = false;
        }
        private void _FillVitalsInfo()
        {
            clsVital vital = clsVital.FindByVisitID(_VisitID);
            if (vital == null)
            {
                string notRecorded = TranslationClass.IsArabic ? "غير مسجلة" : "Not recorded";
                lbPluse.Text = notRecorded;
                lblTemp.Text = notRecorded;
                lbBP.Text = notRecorded;
                lbWeight.Text = notRecorded;

                return;
            }
            lbPluse.Text = vital.Pulse.ToString() + "  bpm";
            lblTemp.Text = vital.Temperature.ToString() + " °C";
            lbBP.Text = vital.BloodPressure.ToString() + " mmHg";
            lbWeight.Text = vital.Weight.ToString() + " kg";
        }

        private void _FillPatientInfo()
        {
            lblVisitID.Text = _Visit.VisitID.ToString();
            lblAppointmentID.Text = _Visit.AppointmentID.ToString();
            lblDoctorID.Text = _Visit.DoctorID.ToString();
            lblPatientID.Text = _Visit.PatientID.ToString();

            if (_Visit.VisitID > 0)
            {
                llDoctorInfo.Enabled = true;
                llPatientInfo.Enabled = true;
            }
        }

        private void _FillServicesInCheckBox()
        {
            DataTable dtServices = new DataTable();

            string query = @"
        SELECT
            id AS ServiceID,
            name AS ServiceName,
            COALESCE(sales_price, 0) AS ServiceFees
        FROM tbl_items
        WHERE TRIM(type) IN ('12', '12 - Service')
          AND state = 0
AND active = 0        ORDER BY name;";

            using (MySql.Data.MySqlClient.MySqlConnection connection =
                Clinic_DataAccess.ClinicDatabase.GetConnection())
            {
                using (MySql.Data.MySqlClient.MySqlDataAdapter adapter =
                    new MySql.Data.MySqlClient.MySqlDataAdapter(query, connection))
                {
                    adapter.Fill(dtServices);
                }
            }

            cmbServices.DataSource = null;
            cmbServices.DisplayMember = "ServiceName";
            cmbServices.ValueMember = "ServiceID";
            cmbServices.DataSource = dtServices;
        }
        private string FindServiceColumn(DataTable table, params string[] names)
        {
            foreach (string name in names)
            {
                foreach (DataColumn column in table.Columns)
                {
                    if (string.Equals(
                        column.ColumnName,
                        name,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        return column.ColumnName;
                    }
                }
            }

            return null;
        }

        #endregion

        #region Saving Logic


        private void btnSaveVisit_Click(object sender, EventArgs e)
        {
            tcVisitInfo.SelectedTab = tpServices;
        }

        private void btnSaveVisitServices_Click(object sender, EventArgs e)
        {
            tcVisitInfo.SelectedTab = tpPrescriptionInfo;
        }


        private void btnAddService_Click(object sender, EventArgs e)
        {
            if (cmbServices.SelectedValue == null) return;

            int serviceID = (int)cmbServices.SelectedValue;

            decimal discount = 0;
            decimal.TryParse(txtDiscount.Text, out discount);

            // التحقق من الصلاحية: (استخدم ! لعكس النتيجة)
            if (!clsDiscount.ValidateDiscount(clsGlobal.CurrentUser.RoleID, clsDiscount.enTargetType.MedicalService, discount))
            {
                MessageBox.Show("Discount exceeds your allowed limit or is invalid for this role.", "Unauthorized", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; // يجب الخروج وعدم إكمال الحفظ
            }

            // 1. منع التكرار
            DataRow[] existingRows = _Visit.dtServices.Select($"ServiceID = {serviceID}");
            if (existingRows.Length > 0)
            {
                ShowWarning("This service has already been added to the visit.");
                return;
            }
            // 2. الحصول على سعر الخدمة من الـ DataSource الخاص بالـ ComboBox (لا حاجة لقاعدة البيانات)
            DataTable dtSource = (DataTable)cmbServices.DataSource;
            DataRow[] foundRows = dtSource.Select($"ServiceID = {serviceID}");

            if (foundRows.Length > 0)
            {
                DataRow serviceRow = foundRows[0];

                // 3. إضافة الصف الجديد
                DataRow newRow = _Visit.dtServices.NewRow();
                newRow["ServiceID"] = serviceID;
                newRow["ServiceName"] = serviceRow["ServiceName"];
                newRow["SavedServicePrice"] = serviceRow["ServiceFees"];
                newRow["Quantity"] = nudQuality.Value;
                newRow["Discount"] = discount;

                _Visit.dtServices.Rows.Add(newRow);
                RefreshGrid(dgvServices, _Visit.dtServices);

            }
        }

        private void btnAddMedicen_Click(object sender, EventArgs e)
        {
            if (_Visit == null)
            {
                ShowWarning("Please select a visit first.");
                return;
            }

            if (_Visit.PrescriptionInfo == null)
            {
                _Visit.PrescriptionInfo = new clsPrescription();
                _Visit.PrescriptionInfo.VisitID = _VisitID;
            }

            if (_Visit.PrescriptionInfo.PrescriptionID > 0 &&
                !_Visit.PrescriptionInfo.IsPrescriptionPending())
            {
                ShowWarning(
                    "This prescription has already been processed. " +
                    "You cannot add medicines to it.");
                return;
            }

            if (_Visit.PrescriptionInfo.dtMedicines == null ||
                _Visit.PrescriptionInfo.dtMedicines.Columns.Count == 0)
            {
                _Visit.PrescriptionInfo.InitializePrescriptionsTable();
            }

            DataTable dtMedicines = _Visit.PrescriptionInfo.dtMedicines;

            using (frmAddUpdateMedicineToPrescription frm =
                new frmAddUpdateMedicineToPrescription(ref dtMedicines))
            {
                frm.DataBack += (senderForm) =>
                {
                    _Visit.PrescriptionInfo.dtMedicines = dtMedicines;

                    RefreshGrid(
                        dgvMedicines,
                        _Visit.PrescriptionInfo.dtMedicines);
                };

                frm.ShowDialog(this);
            }
        }

        private void btnFullSave_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                ShowWarning("Please correct the input errors before saving.");
                return;
            }

            int patientId, doctorId, appointmentId;

            if (_Visit == null ||
                !int.TryParse(lblPatientID.Text, out patientId) ||
                !int.TryParse(lblDoctorID.Text, out doctorId) ||
                !int.TryParse(lblAppointmentID.Text, out appointmentId))
            {
                ShowWarning("Please select a valid patient visit before saving.");
                return;
            }

            bool isUpdate = _Mode == enMode.Update;

            bool canEditPrescription = !isUpdate ||
      _Visit.PrescriptionInfo == null ||
      _Visit.PrescriptionInfo.PrescriptionID <= 0 ||
      _Visit.PrescriptionInfo.IsPrescriptionPending();

            if (!isUpdate && !canEditPrescription)
            {
                ShowWarning(
                    "This prescription is already processed or sent to pharmacy. " +
                    "Prescription changes are not permitted. " +
                    "The visit can only be saved if its save method preserves " +
                    "the existing prescription.");
            }

            _Visit.PatientID = patientId;
            _Visit.DoctorID = doctorId;
            _Visit.Diagnosis = txtDiagnosis.Text.Trim();
            _Visit.VisitNotes = txtNotes.Text.Trim();
            _Visit.AppointmentID = appointmentId;

            // Preserve original visit date and creator on update.
            if (!isUpdate)
            {
                _Visit.VisitDate = DateTime.Now;
                _Visit.CreatedByUserID = clsGlobal.CurrentUser.UserID;
            }

            if (canEditPrescription)
            {
                if (_Visit.PrescriptionInfo == null)
                    _Visit.PrescriptionInfo = new clsPrescription();

                _Visit.PrescriptionInfo.PrescriptionDate =
                    dtpPrescriptionDate.Value;

                _Visit.PrescriptionInfo.VisitID = _Visit.VisitID;

                _Visit.PrescriptionInfo.PrescriptionNotes =
                    txtPrescriptionNotes.Text;

                _Visit.PrescriptionInfo.Prescriptiontype =
                    (byte)clsPrescription.enPrescriptionType.DoctorPrescription;
            }

            try
            {
                Debug.WriteLine("========== VISIT SAVE DEBUG ==========");
                Debug.WriteLine("Visit ID: " + _Visit.VisitID);
                Debug.WriteLine("Update Mode: " + isUpdate);
                Debug.WriteLine("Can Edit Prescription: " + canEditPrescription);

                Debug.WriteLine("Services Count: " +
                    (_Visit.dtServices?.Rows.Count ?? 0));

                Debug.WriteLine("Medicines Count: " +
                    (_Visit.PrescriptionInfo?.dtMedicines?.Rows.Count ?? 0));

                Debug.WriteLine("======================================");

                // IMPORTANT:
                // clsVisit.Save() must not delete, recreate, or overwrite
                // a non-pending prescription during a visit update.
                if (isUpdate && !canEditPrescription)
                {
                    ShowWarning(
                        "This visit contains a pharmacy-processed prescription. " +
                        "Saving is temporarily blocked until clsVisit.Save() " +
                        "is verified to preserve the existing prescription.");
                    return;
                }

                if (!_Visit.Save())
                {
                    ShowError(
                        "An error occurred while saving the visit data. " +
                        "Your entries have been kept.");
                    return;
                }

                if (_Visit.PrescriptionInfo != null)
                {
                    lbPrescriptionID.Text =
                        _Visit.PrescriptionInfo.PrescriptionID.ToString();
                }
                if (selectedTestIDs.Count > 0)
                {
                    ClinicDatabase.CreateLabOrder(
                        patientID: _Visit.PatientID,
                        visitID: _Visit.VisitID,
                        doctorID: _Visit.DoctorID,
                        requestSource: "Doctor",
                        testIDs: new System.Collections.Generic.List<int>(selectedTestIDs)
                    );
                }
                ShowSuccess("Visit details saved successfully.");

                if (isUpdate)
                    return;

                _ResetForm();
                _CallNextPatientInQueue();
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);

                ShowError("Unable to save visit: " + ex.Message);
            }
        }

        #endregion


        #region Grid Definitions
        private void _SetupWaitingListGrid()
        {
            dgvDoctorQueue.AutoGenerateColumns = false;

            if (dgvDoctorQueue.Columns.Count == 0)
            {
                // المجموع التقريبي للعرض: 80+70+160+140+100+40 = 590 (مناسب جداً)
                dgvDoctorQueue.Columns.Add(new DataGridViewTextBoxColumn { Name = "VisitID", DataPropertyName = "VisitID", HeaderText = "V.ID", Width = 80 });
                dgvDoctorQueue.Columns.Add(new DataGridViewTextBoxColumn { Name = "AppointmentID", DataPropertyName = "AppointmentID", HeaderText = "Ap.ID", Width = 70 });
                dgvDoctorQueue.Columns.Add(new DataGridViewTextBoxColumn { Name = "PatientName", DataPropertyName = "PatientName", HeaderText = "Patient Name", Width = 160 });
                dgvDoctorQueue.Columns.Add(new DataGridViewTextBoxColumn { Name = "CheckInTime", DataPropertyName = "CheckInTime", HeaderText = "Check-In Time", Width = 140 });
                dgvDoctorQueue.Columns.Add(new DataGridViewTextBoxColumn { Name = "StatusText", DataPropertyName = "StatusText", HeaderText = "Status", Width = 100 });

                // عمود الـ CheckBox
                DataGridViewCheckBoxColumn chk = new DataGridViewCheckBoxColumn
                {
                    Name = "IsCalledCheck",
                    HeaderText = "Call",
                    DataPropertyName = "IsCalled",
                    TrueValue = 1,
                    FalseValue = 0,
                    Width = 45 // تصغيره قليلاً ليوفر مساحة
                };
                dgvDoctorQueue.Columns.Add(chk);
            }
            ApplyDoctorGridPresentation();
        }
        private void _SetupServicesGrid()
        {

            dgvServices.AutoGenerateColumns = false;
            if (dgvServices.Columns.Count > 0)
                return;
            dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "ServiceID", DataPropertyName = "ServiceID", Visible = false });
            dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "ServiceName", HeaderText = "Service Name", DataPropertyName = "ServiceName", ReadOnly = true });
            dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "SavedServicePrice", HeaderText = "Unit Price", DataPropertyName = "SavedServicePrice", ReadOnly = true });
            dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "Qty", DataPropertyName = "Quantity", ReadOnly = true });
            dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Discount", HeaderText = "Discount", DataPropertyName = "Discount", ReadOnly = false });

            dgvServices.Columns.Add(new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "Total", DataPropertyName = "Total", ReadOnly = true });

            DataGridViewImageColumn imgDelete = new DataGridViewImageColumn
            {
                Name = "Delete",
                HeaderText = "Action",
                Image = Properties.Resources.Delete_32,
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 50
            };
            dgvServices.Columns.Add(imgDelete);
            dgvServices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _Visit.InitializeServicesTable();

            dgvServices.DataSource = _Visit.dtServices;
        }

        private void _SetupMedicinesGrid()
        {

            dgvMedicines.AutoGenerateColumns = false;

            if (dgvMedicines.Columns.Count > 0)
                return;
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "MedicineID", DataPropertyName = "MedicineID", Visible = false });

            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "TaxRate", HeaderText = "TaxRate", DataPropertyName = "TaxRate", Visible = false });

            // الأعمدة المرئية (نستخدم الأسماء الجديدة لتطابق الجدول)
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "SavedMedicineName", HeaderText = "M.Name", DataPropertyName = "SavedMedicineName", ReadOnly = true });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Dosage", HeaderText = "Dosage", DataPropertyName = "Dosage", ReadOnly = true });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Instructions", HeaderText = "Instructions", DataPropertyName = "Instructions", ReadOnly = true });

            // استخدام السعر المحفوظ للعرض
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "SavedMedicinePrice", HeaderText = "Unit Price", DataPropertyName = "SavedMedicinePrice", ReadOnly = true });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "Qty", DataPropertyName = "Quantity", ReadOnly = true });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Frequency", HeaderText = "FRY", DataPropertyName = "Frequency", ReadOnly = true });
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "DiscountAmount", HeaderText = "Discount", DataPropertyName = "DiscountAmount", ReadOnly = true });

            // الإجمالي (يستخدم عمود Total المحسوب في الـ DataTable)
            dgvMedicines.Columns.Add(new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "Total", DataPropertyName = "Total", ReadOnly = true });

            // عمود الحذف
            DataGridViewImageColumn imgDelete = new DataGridViewImageColumn
            {
                Name = "Delete",
                HeaderText = "Action",
                Image = Properties.Resources.Delete_32,
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 50
            };
            dgvMedicines.Columns.Add(imgDelete);

            DataGridViewImageColumn imgUpdate = new DataGridViewImageColumn
            {
                Name = "Edit",
                HeaderText = "Action",
                Image = Properties.Resources.edit_32,
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 50
            };
            dgvMedicines.Columns.Add(imgUpdate);
            dgvMedicines.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvMedicines.DataSource = _Visit.PrescriptionInfo.dtMedicines;
        }
        #endregion

        #region Utilities
        private void _RefreshQueueData()
        {
            int selectedVisitID = -1;

            if (dgvDoctorQueue.CurrentRow != null)
            {
                int.TryParse(
                    Convert.ToString(
                        dgvDoctorQueue.CurrentRow.Cells["VisitID"].Value),
                    out selectedVisitID);
            }

            DateTime? selectedDate = docQueueToday.Checked
     ? DateTime.Today
     : docQueueDate.Value.Date;

            DataTable dtQueue =
                clsVisit.GetPatientsWaitingForDoctors(
                    _DoctorPersonID, selectedDate);

            if (dtQueue == null)
                dtQueue = new DataTable();

            dgvDoctorQueue.AutoGenerateColumns = false;
            dgvDoctorQueue.DataSource = dtQueue.DefaultView;

            ApplyDoctorQueueSearch();

            dgvDoctorQueue.ClearSelection();

            bool restored = false;

            foreach (DataGridViewRow row in dgvDoctorQueue.Rows)
            {
                if (row.IsNewRow)
                    continue;

                int visitID;

                if (!int.TryParse(
                    Convert.ToString(row.Cells["VisitID"].Value),
                    out visitID))
                    continue;

                if (visitID == selectedVisitID)
                {
                    dgvDoctorQueue.CurrentCell =
                        row.Cells["VisitID"];

                    row.Selected = true;
                    restored = true;
                    break;
                }
            }

            if (!restored)
            {
                dgvDoctorQueue.ClearSelection();

                if (dgvDoctorQueue.CurrentCell != null)
                    dgvDoctorQueue.CurrentCell = null;
            }

            dgvDoctorQueue.BringToFront();
            dgvDoctorQueue.Refresh();

            UpdateDoctorQueueCount();
        }
        private void _ResetForm()
        {
            // 1. إعادة ضبط المتغيرات الأساسية
            _Mode = enMode.AddNew;
            _VisitID = -1;
            _AppointmentID = -1;

            // 2. تحديث الحالة البصرية أولاً
            SetFormControlsState(false);
            tcVisitInfo.SelectedIndex = 0;
            if (_doctorVitalsNext != null)
                _doctorVitalsNext.Enabled = false;
            // 3. تنظيف الجداول بأمان (Safe Clearing)
            if (_Visit != null)
            {
                // استخدام عامل الـ null-conditional (?.) لمنع الانهيار إذا كان أحد الكائنات null
                _Visit.dtServices?.Clear();

                if (_Visit.PrescriptionInfo != null)
                {
                    _Visit.PrescriptionInfo.dtMedicines?.Clear();
                }
            }

            // 4. إعادة إنشاء كائن الزيارة
            _Visit = new clsVisit();

            // 5. مسح نصوص وعناصر الواجهة
            lbPluse.Text = "[???]  bpm";
            lblTemp.Text = "[???]  °C";
            lbBP.Text = "[???]  mmHg";
            lbWeight.Text = "[???]  kg";

            txtDiagnosis.Clear();
            txtNotes.Clear();
            txtPrescriptionNotes.Clear();

            lbVisitID.Text = "[???]";
            lblPatientID.Text = "[???]";
            lblAppointmentID.Text = "[???]";
            lblDoctorID.Text = "[???]";
            lblVisitID.Text = "[???]";
            lbPrescriptionID.Text = "[???]";

            llDoctorInfo.Enabled = false;
            llPatientInfo.Enabled = false;

            // 6. إعادة ضبط خيارات افتراضية
            nudQuality.Value = 1;
            dtpPrescriptionDate.Value = DateTime.Now;

            // 7. تحديث الحالة البصرية النهائية
            errorProvider1.Clear();
            _RefreshQueueData();
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            timer2.Stop();

            this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnNextPatient_Click(object sender, EventArgs e)
        {
            if (dgvDoctorQueue.CurrentRow == null) return;

            if (dgvDoctorQueue.SelectedRows.Count > 0)
            {
                // استخدم Convert.ToBoolean فهو يتعامل بذكاء مع الأرقام 0 و 1
                bool IsCalled = Convert.ToBoolean(dgvDoctorQueue.CurrentRow.Cells["IsCalledCheck"].Value);
                if (IsCalled)
                {
                    int AppointmentID = (int)dgvDoctorQueue.CurrentRow.Cells["AppointmentID"].Value;

                    if (ConfirmAction("The Patient IS Called Are youe Update Status To Postpone and Call Next Patient") == DialogResult.Yes)
                    {
                        clsAppointment.UpdateAppointmentStatus(AppointmentID, "Postponed", clsGlobal.CurrentUser.UserID);
                        _CallNextPatientInQueue();

                    }

                }
                else
                    _CallNextPatientInQueue();



            }
        }


        private void _CallNextPatientInQueue()
        {
            // Next Patient operates on the full queue for the selected date,
            // not on a temporary patient-name search.
            if (!string.IsNullOrEmpty(docQueueSearch.Text))
                docQueueSearch.Clear();
            _RefreshQueueData();

            DataGridViewRow nextRow = dgvDoctorQueue.Rows
                .Cast<DataGridViewRow>()
                .FirstOrDefault(row =>
                    !row.IsNewRow &&
                    row.Cells["IsCalledCheck"].Value != DBNull.Value &&
                    row.Cells["IsCalledCheck"].Value != null &&
                    Convert.ToBoolean(row.Cells["IsCalledCheck"].Value));

            if (nextRow == null)
            {
                nextRow = dgvDoctorQueue.Rows
                    .Cast<DataGridViewRow>()
                    .FirstOrDefault(row =>
                        !row.IsNewRow &&
                        (row.Cells["IsCalledCheck"].Value == null ||
                         row.Cells["IsCalledCheck"].Value == DBNull.Value ||
                         !Convert.ToBoolean(
                             row.Cells["IsCalledCheck"].Value)));
            }

            if (nextRow == null)
            {
                MessageBox.Show(
                    "No available patients in the doctor queue.",
                    "Doctor Queue",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            int appointmentID = Convert.ToInt32(
                nextRow.Cells["AppointmentID"].Value);

            bool isCalled =
                nextRow.Cells["IsCalledCheck"].Value != null &&
                nextRow.Cells["IsCalledCheck"].Value != DBNull.Value &&
                Convert.ToBoolean(nextRow.Cells["IsCalledCheck"].Value);

            if (!isCalled)
            {
                bool updated = clsAppointment.UpdatePatientCallStatus(
                    appointmentID,
                    true,
                    clsGlobal.CurrentUser.UserID);

                if (!updated)
                {
                    MessageBox.Show(
                        "Unable to call the next patient.",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                    return;
                }
            }

            _RefreshQueueData();

            foreach (DataGridViewRow row in dgvDoctorQueue.Rows)
            {
                if (row.IsNewRow)
                    continue;

                if (Convert.ToInt32(
                    row.Cells["AppointmentID"].Value) == appointmentID)
                {
                    dgvDoctorQueue.ClearSelection();
                    row.Selected = true;
                    dgvDoctorQueue.CurrentCell =
                        row.Cells["AppointmentID"];
                    break;
                }
            }
        }
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            _RefreshQueueData();
        }

        private void txtDiagnosis_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtDiagnosis.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtDiagnosis, "This Falid Is Requaired");
            }
            else
                errorProvider1.SetError(txtDiagnosis, null);
        }
        private void llPatientInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (lblPatientID.Text == "[???]")
                return;
            frmPatientInfo frm = new frmPatientInfo(int.Parse(lblPatientID.Text));
            frm.ShowDialog();
        }

        private void llDoctorInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (lblDoctorID.Text == "[???]")
                return;
            frmDoctorInfo frm = new frmDoctorInfo(int.Parse(lblDoctorID.Text));
            frm.ShowDialog();
        }

        private void dataGridView_CellMouseMove(object sender, DataGridViewCellMouseEventArgs e)
        {
            DataGridView dataGrid = sender as DataGridView;
            if (e.ColumnIndex >= 0 && e.RowIndex >= 0 && (dataGrid.Columns[e.ColumnIndex].Name == "Delete" || dataGrid.Columns[e.ColumnIndex].Name == "Edit"))
            {
                dataGrid.Cursor = Cursors.Hand; // يتحول الماوس ليد
            }
            else
            {
                dataGrid.Cursor = Cursors.Default; // يعود لشكل السهم
            }
        }

        private void dgvMedicines_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // حذف الدواء
            DeleteRowFromGrid(dgvMedicines, _Visit.PrescriptionInfo.dtMedicines, e, "Are you sure you want to delete this Medicine?");

            // تعديل الدواء (يبقى كما هو لأنه منطق خاص)
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && e.ColumnIndex < dgvMedicines.Columns.Count && dgvMedicines.Columns[e.ColumnIndex].Name == "Edit")
            {
                DataRow selectedRow = ((DataRowView)dgvMedicines.Rows[e.RowIndex].DataBoundItem).Row;
                DataTable _dtAllMedicines = _Visit.PrescriptionInfo.dtMedicines;
                using (frmAddUpdateMedicineToPrescription frm = new frmAddUpdateMedicineToPrescription(ref _dtAllMedicines, selectedRow))
                {
                    frm.DataBack += (s) => RefreshGrid(dgvMedicines, _Visit.PrescriptionInfo.dtMedicines);
                    frm.ShowDialog();
                }
            }
        }

        private void dgvServices_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            DeleteRowFromGrid(dgvServices, _Visit.dtServices, e, "Are you sure you want to delete this Service?");
        }
        private bool _ProcessAppointmentStatus(enAppointmentStatus newStatus, string actionName)
        {
            if (dgvDoctorQueue.CurrentRow == null) return false;
            int appointmentId;
            if (!int.TryParse(Convert.ToString(
                dgvDoctorQueue.CurrentRow.Cells["AppointmentID"].Value), out appointmentId))
                return false;

            if (ConfirmAction("Are you sure you want to " + actionName + "?") != DialogResult.Yes)
                return false;

            try
            {
                if (!clsAppointment.UpdateAppointmentStatus(
                    appointmentId, GetAppointmentStatusText(newStatus), clsGlobal.CurrentUser.UserID))
                {
                    ShowError("Could not update the appointment status.");
                    return false;
                }
                _RefreshQueueData();
                return true;
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex);
                ShowError("Status update failed: " + ex.Message);
                return false;
            }
        }

        private string GetAppointmentStatusText(enAppointmentStatus AppointmentStatus)
        {

            switch ((enAppointmentStatus)AppointmentStatus)
            {
                case enAppointmentStatus.Scheduled:
                    return "Scheduled";

                case enAppointmentStatus.InQueue:
                    return "In Queue";

                case enAppointmentStatus.Progress:
                    return "In Progress";

                case enAppointmentStatus.Postponed:
                    return "Postponed";

                case enAppointmentStatus.Completed:
                    return "Completed";

                case enAppointmentStatus.Cancelled:
                    return "Cancelled";

                case enAppointmentStatus.Waiting_For_Vitals:
                    return "Waiting for Vitals";

                case enAppointmentStatus.Ready_For_Doctor:
                    return "Ready for Doctor";

                case enAppointmentStatus.In_Billing:
                    return "In Billing";

                default:
                    return "Unknown";


            }
        }

        private void btnInProgress_Click(object sender, EventArgs e)
        {
            if (dgvDoctorQueue.CurrentRow == null)
            {
                ShowWarning("Please select a patient first.");
                return;
            }

            int visitID = Convert.ToInt32(
                dgvDoctorQueue.CurrentRow.Cells["VisitID"].Value);

            int appointmentID = Convert.ToInt32(
                dgvDoctorQueue.CurrentRow.Cells["AppointmentID"].Value);

            if (visitID <= 0 || appointmentID <= 0)
            {
                ShowWarning("Invalid patient visit.");
                return;
            }

            if (ConfirmAction("Start consultation for this patient?")
                != DialogResult.Yes)
                return;

            clsVisit selectedVisit = clsVisit.Find(visitID);

            if (selectedVisit == null)
            {
                ShowError("Unable to load selected visit.");
                return;
            }

            bool updated = clsAppointment.UpdateAppointmentStatus(
                appointmentID,
                    "Progress",
                clsGlobal.CurrentUser.UserID);

            if (!updated)
            {
                ShowError("Unable to start the appointment.");
                return;
            }

            _Visit = selectedVisit;
            _VisitID = visitID;
            _AppointmentID = appointmentID;

            lblVisitID.Text = visitID.ToString();
            lbVisitID.Text = visitID.ToString();
            lblAppointmentID.Text = appointmentID.ToString();
            lblDoctorID.Text = _Visit.DoctorID.ToString();
            lblPatientID.Text = _Visit.PatientID.ToString();

            _FillVitalsInfo();
            LoadDoctorVitalsInputs();

            // Enable the consultation panels.
            SetFormControlsState(true);


            if (_doctorVitalsTab != null)
            {
                _doctorVitalsTab.Enabled = true;
                tcVisitInfo.SelectedTab = _doctorVitalsTab;
            }

            foreach (TextBox txt in _doctorVitalInputs.Values)
            {
                txt.Enabled = true;
                txt.ReadOnly = false;
            }

            if (_doctorVitalsSave != null)
                _doctorVitalsSave.Enabled = true;

            if (_doctorVitalsNext != null)
                _doctorVitalsNext.Enabled = true;



            // Explicitly enable Services.
            tpServices.Enabled = true;
            pnlServicesInfo.Enabled = true;
            btnAddService.Enabled = true;
            btnNewService.Enabled = true;
            cmbServices.Enabled = true;
            nudQuality.Enabled = true;

            // Explicitly enable Prescription.
            tpPrescriptionInfo.Enabled = true;

            bool canEditPrescription =
                _Visit.PrescriptionInfo == null ||
                _Visit.PrescriptionInfo.PrescriptionID <= 0 ||
                _Visit.PrescriptionInfo.IsPrescriptionPending();

            pnlPrescriptionInfo.Enabled = canEditPrescription;
            btnAddMedicen.Enabled = canEditPrescription;

            // Refresh queue without resetting consultation controls.
            _RefreshQueueData();

            // Enable Vitals Entry when consultation starts.

            // Enable Vitals Entry when consultation starts.
            if (_doctorVitalsTab != null)
            {
                _doctorVitalsTab.Enabled = true;

                if (_doctorVitalsNext != null)
                    _doctorVitalsNext.Enabled = true;

                LoadDoctorVitalsInputs();

                tcVisitInfo.SelectedTab = _doctorVitalsTab;
            }

            else
            {
                tcVisitInfo.SelectedIndex = 0;
                txtDiagnosis.Focus();
            }

            LoadLabTestForm();
        }
        private void btnPostpone_Click(object sender, EventArgs e)
        {
            if (_ProcessAppointmentStatus(enAppointmentStatus.Postponed,
                "postpone this appointment"))
                _CallNextPatientInQueue();
        }

        private void btnCalnceVisit_Click(object sender, EventArgs e)
        {
            if (_ProcessAppointmentStatus(enAppointmentStatus.Cancelled,
                "cancel this appointment"))
                _CallNextPatientInQueue();
        }

        private void dgvDoctorQueue_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewColumn column in dgvDoctorQueue.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void dgvDoctorQueue_CellClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridViewRow row =
                dgvDoctorQueue.Rows[e.RowIndex];

            if (dgvDoctorQueue.Columns[e.ColumnIndex].Name
                == "IsCalledCheck")
            {
                bool isCalled = Convert.ToBoolean(
                    row.Cells["IsCalledCheck"].Value);

                int appointmentId = Convert.ToInt32(
                    row.Cells["AppointmentID"].Value);

                if (ConfirmAction(
                    "Are you sure you want to " +
                    (isCalled ? "uncall" : "call") +
                    " this patient?") == DialogResult.Yes)
                {
                    clsAppointment.UpdatePatientCallStatus(
                        appointmentId,
                        !isCalled,
                        clsGlobal.CurrentUser.UserID);

                    _RefreshQueueData();
                }

                return;
            }

            int visitID = Convert.ToInt32(
                row.Cells["VisitID"].Value);

            if (visitID <= 0)
                return;

            clsVisit selectedVisit = clsVisit.Find(visitID);

            if (selectedVisit == null)
            {
                ShowWarning("Unable to load selected patient visit.");
                return;
            }

            _Visit = selectedVisit;
            _VisitID = visitID;
            _AppointmentID = selectedVisit.AppointmentID;

            lblVisitID.Text = _VisitID.ToString();
            lbVisitID.Text = _VisitID.ToString();

            lblAppointmentID.Text =
                _AppointmentID.ToString();

            lblDoctorID.Text =
                _Visit.DoctorID.ToString();

            lblPatientID.Text =
                _Visit.PatientID.ToString();

            _FillVitalsInfo();
            LoadDoctorVitalsInputs();
        }
        //private void dgvDoctorQueue_CellContentClick(object sender, DataGridViewCellEventArgs e)
        //{
        //    if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
        //    if (dgvDoctorQueue.Columns[e.ColumnIndex].Name == "IsCalledCheck")
        //    {
        //        bool isCalled = Convert.ToBoolean(dgvDoctorQueue.Rows[e.RowIndex].Cells["IsCalledCheck"].Value);
        //        int appointmentId = Convert.ToInt32(dgvDoctorQueue.Rows[e.RowIndex].Cells["AppointmentID"].Value);
        //        if (ConfirmAction("Are you sure you want to " + (isCalled ? "uncall" : "call") + " this patient?") == DialogResult.Yes)
        //        {
        //            clsAppointment.UpdatePatientCallStatus(appointmentId, !isCalled, clsGlobal.CurrentUser.UserID);
        //            _RefreshQueueData();
        //        }
        //    }
        //}

        private void dgvDoctorQueue_SelectionChanged(object sender, EventArgs e)
        {
            //if (dgvDoctorQueue.Rows.Count == 0) return;

            //if (dgvDoctorQueue.CurrentRow != null && dgvDoctorQueue.CurrentRow.Index == 0) return;

            //dgvDoctorQueue.SelectionChanged -= dgvDoctorQueue_SelectionChanged;

            //dgvDoctorQueue.ClearSelection();
            //dgvDoctorQueue.Rows[0].Selected = true;
            //dgvDoctorQueue.CurrentCell = dgvDoctorQueue.Rows[0].Cells[0];

            //dgvDoctorQueue.SelectionChanged += dgvDoctorQueue_SelectionChanged;
        }

        private void frmDoctor_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer2.Stop();

            timer1.Stop();
        }

        private void txtDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح فقط بالأرقام، أزرار التحكم (BackSpace)، والفاصلة
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // منع تكرار الفاصلة العشرية
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }

        private void txtDiscount_Leave(object sender, EventArgs e)
        {
            decimal value;
            if (decimal.TryParse(txtDiscount.Text, out value))
            {
                txtDiscount.Text = value.ToString("F2");
            }
            else
            {
                // إذا كان الحقل فارغاً أو خطأ، اجعله صفر
                txtDiscount.Text = "0.00";
            }
        }
        #endregion

        #region Code Timer
        private void timer1_Tick(object sender, EventArgs e)
        {
            _RefreshQueueData();
        }
        private void timer2_Tick(object sender, EventArgs e)
        {
            UpdateDoctorDateCaption();
        }



        #endregion

        private void btnNewService_Click(object sender, EventArgs e)
        {
            using (YamyProject.frmViewItem frm =
                new YamyProject.frmViewItem(0))
            {
                frm.ShowDialog(this);
            }

            _FillServicesInCheckBox();
        }



        // Doctor-side vitals UI. Storage is delegated to the existing clsVital layer.
        // Wire SaveDoctorVitalsToExistingDataLayer after confirming clsVital.Save() API.
        private TabPage _doctorVitalsTab;
        private readonly System.Collections.Generic.Dictionary<string, TextBox> _doctorVitalInputs =
            new System.Collections.Generic.Dictionary<string, TextBox>();
        private Button _doctorVitalsSave;
        private Button _doctorVitalsNext;
        private void InitializeDoctorVitalsTab()
        {
            if (_doctorVitalsTab != null) return;
            bool ar = TranslationClass.IsArabic;
            _doctorVitalsTab = new TabPage(ar ? "العلامات الحيوية" : "Vitals Entry")
            {
                Name = "tpDoctorVitals",
                BackColor = Color.White,
                Padding = new Padding(6)
            };

            var content = new Panel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = Color.White };
            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Top,
                Height = 290,
                ColumnCount = 2,
                RowCount = 3,
                Padding = new Padding(10),
                BackColor = Color.White,
                RightToLeft = ar ? RightToLeft.Yes : RightToLeft.No
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 108));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 108));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

            string[,] fields = {
                {"Pulse", "Pulse (bpm)", "النبض (نبضة/دقيقة)"},
                {"Temperature", "Temperature (°C)", "درجة الحرارة (°م)"},
                {"BloodPressure", "Blood pressure (mmHg)", "ضغط الدم (ملم زئبق)"},
                {"Weight", "Weight (kg)", "الوزن (كغ)"}
            };

            for (int i = 0; i < fields.GetLength(0); i++)
            {
                var card = new TableLayoutPanel
                {
                    Dock = DockStyle.Fill,
                    ColumnCount = 1,
                    RowCount = 2,
                    Margin = new Padding(5),
                    Padding = new Padding(16, 12, 16, 12),
                    BackColor = Color.FromArgb(237, 247, 246)
                };
                card.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
                card.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
                card.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
                var label = new Label
                {
                    Text = ar ? fields[i, 2] : fields[i, 1],
                    Dock = DockStyle.Fill,
                    TextAlign = ar ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft,
                    ForeColor = Color.FromArgb(37, 53, 74),
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold)
                };
                var input = new TextBox
                {
                    Name = "txtDoctor" + fields[i, 0],
                    Dock = DockStyle.Fill,
                    Font = new Font("Segoe UI", 19F),
                    Margin = new Padding(3, 3, 3, 0),
                    BorderStyle = BorderStyle.FixedSingle
                };
                _doctorVitalInputs[fields[i, 0]] = input;
                card.Controls.Add(label, 0, 0);
                card.Controls.Add(input, 0, 1);
                layout.Controls.Add(card, i % 2, i / 2);
            }

            _doctorVitalsSave = new Button
            {
                Name = "btnDoctorVitalsSave",
                Text = ar ? "حفظ العلامات الحيوية" : "Save vitals",
                Dock = DockStyle.Fill,
                Margin = new Padding(5, 4, 5, 4),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.White,
                ForeColor = Color.FromArgb(0, 112, 110),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand
            };
            _doctorVitalsSave.FlatAppearance.BorderColor = Color.FromArgb(170, 210, 205);
            _doctorVitalsSave.Click += (sender, args) => SaveDoctorVitalsToExistingDataLayer();

            _doctorVitalsNext = new Button
            {
                Name = "btnDoctorVitalsNext",
                Text = ar ? "التالي: الاستشارة" : "Next: Consultation",
                Dock = DockStyle.Fill,
                Margin = new Padding(5, 4, 5, 4),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                BackColor = Color.FromArgb(0, 112, 110),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false,
                Cursor = Cursors.Hand,
                Enabled = false
            };
            _doctorVitalsNext.FlatAppearance.BorderSize = 0;
            _doctorVitalsNext.Click += (sender, args) =>
            {
                if (SaveDoctorVitalsToExistingDataLayer())
                {
                    _FillVitalsInfo();
                    pnlVisitInfo.Enabled = true;
                    tpVisitInfo.Enabled = true;
                    tcVisitInfo.SelectedTab = tpVisitInfo;
                    txtDiagnosis.Focus();
                }
            };

            layout.Controls.Add(_doctorVitalsSave, 0, 2);
            layout.Controls.Add(_doctorVitalsNext, 1, 2);
            content.Controls.Add(layout);
            _doctorVitalsTab.Controls.Add(content);
        }

        private void LoadDoctorVitalsInputs()
        {
            if (_doctorVitalInputs.Count == 0) return;
            foreach (var input in _doctorVitalInputs.Values) input.Clear();
            if (_VisitID <= 0) return;
            var vital = clsVital.FindByVisitID(_VisitID);
            if (vital == null) return;
            _doctorVitalInputs["Pulse"].Text = Convert.ToString(vital.Pulse);
            _doctorVitalInputs["Temperature"].Text = Convert.ToString(vital.Temperature);
            _doctorVitalInputs["BloodPressure"].Text = Convert.ToString(vital.BloodPressure);
            _doctorVitalInputs["Weight"].Text = Convert.ToString(vital.Weight);
        }

        private bool SaveDoctorVitals(
            string bloodPressure,
            decimal temperature,
            decimal weight,
            short pulse)
        {
            if (_VisitID <= 0 || _Visit == null ||
                _Visit.AppointmentID <= 0)
            {
                ShowError("Please select a valid visit first.");
                return false;
            }

            try
            {
                clsVital vital = clsVital.FindByVisitID(_VisitID);

                if (vital == null)
                {
                    vital = new clsVital
                    {
                        VisitID = _VisitID,
                        AppointmentID = _Visit.AppointmentID
                    };
                }

                vital.BloodPressure = bloodPressure.Trim();
                vital.Temperature = temperature;
                vital.Weight = weight;
                vital.Pulse = pulse;
                vital.CreatedByUserID =
                    clsGlobal.CurrentUser.UserID;

                if (!vital.Save())
                {
                    ShowError("Failed to save patient vitals.");
                    return false;
                }

                _FillVitalsInfo();
                ShowSuccess("Patient vitals saved successfully.");
                return true;
            }
            catch (Exception ex)
            {
                ShowError("Vitals error: " + ex.Message);
                return false;
            }
        }



        private bool SaveDoctorVitalsToExistingDataLayer()
        {
            if (_VisitID <= 0 || _Visit == null ||
                _Visit.AppointmentID <= 0)
            {
                ShowWarning("Please select a patient visit.");
                return false;
            }

            if (!short.TryParse(
                _doctorVitalInputs["Pulse"].Text.Trim(),
                out short pulse) || pulse <= 0)
            {
                ShowWarning("Enter a valid pulse.");
                return false;
            }

            if (!decimal.TryParse(
                _doctorVitalInputs["Temperature"].Text.Trim(),
                out decimal temperature) || temperature <= 0)
            {
                ShowWarning("Enter a valid temperature.");
                return false;
            }

            if (!decimal.TryParse(
                _doctorVitalInputs["Weight"].Text.Trim(),
                out decimal weight) || weight <= 0)
            {
                ShowWarning("Enter a valid weight.");
                return false;
            }

            string bloodPressure =
                _doctorVitalInputs["BloodPressure"].Text.Trim();

            if (string.IsNullOrWhiteSpace(bloodPressure))
            {
                ShowWarning("Enter blood pressure.");
                return false;
            }

            return SaveDoctorVitals(
                bloodPressure,
                temperature,
                weight,
                pulse);
        }
        private void LoadSavedLabTests(int visitID)
        {
            selectedTestIDs.Clear();

            const string query = @"
        SELECT DISTINCT TestID
        FROM labrequests
        WHERE VisitID = @VisitID;";

            using (var connection = ClinicDatabase.GetConnection())
            using (var command =
                new MySql.Data.MySqlClient.MySqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@VisitID", visitID);

                connection.Open();

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        selectedTestIDs.Add(
                            Convert.ToInt32(reader["TestID"]));
                    }
                }
            }

            LoadLabTestForm();
        }
        private void LoadLabTestForm()
        {
            allTests = ClinicDatabase.GetLabTests();
            RefreshTestList();
        }
        private readonly System.Collections.Generic.HashSet<int> selectedTestIDs =
            new System.Collections.Generic.HashSet<int>();
        private bool loadingTests;
        private DataTable allTests;
        private void RefreshTestList()
        {
            if (allTests == null) return;
            loadingTests = true;
            lstTests.BeginUpdate();
            try
            {
                lstTests.Items.Clear();
                string search = txtSearchTest.Text.Trim();
                foreach (DataRow row in allTests.Rows)
                {
                    if (row["IsActive"] == DBNull.Value ||
                        !Convert.ToBoolean(row["IsActive"])) continue;

                    int id = Convert.ToInt32(row["TestID"]);
                    string name = Convert.ToString(row["TestName"]);
                    if (name.IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0)
                        continue;

                    var item = new LabTestItem(id, name);
                    int index = lstTests.Items.Add(item);
                    lstTests.SetItemChecked(index, selectedTestIDs.Contains(id));
                }
            }
            finally
            {
                lstTests.EndUpdate();
                loadingTests = false;
            }
            UpdateDoctorLabCount();
        }
        private void ConfigurePrescriptionDate()
        {
            dtpPrescriptionDate.MinDate =
                DateTimePicker.MinimumDateTime;

            dtpPrescriptionDate.MaxDate =
                DateTimePicker.MaximumDateTime;

            dtpPrescriptionDate.Format =
                DateTimePickerFormat.Custom;

            dtpPrescriptionDate.CustomFormat =
                "dd/MM/yyyy";

            dtpPrescriptionDate.Value = DateTime.Today;
        }
        private sealed class LabTestItem
        {
            public int ID { get; private set; }
            public string Name { get; private set; }
            public LabTestItem(int id, string name) { ID = id; Name = name; }
            public override string ToString() { return Name; }
        }
        private void lstTests_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            if (loadingTests) return;
            var item = lstTests.Items[e.Index] as LabTestItem;
            if (item == null) return;
            if (e.NewValue == CheckState.Checked)
                selectedTestIDs.Add(item.ID);
            else
                selectedTestIDs.Remove(item.ID);
            UpdateDoctorLabCount();
        }

        private void txtSearchTest_TextChanged(object sender, EventArgs e)
        {
            RefreshTestList();
        }
    }
    // This control hides only the runtime native tab strip. The design-time TabControl
    // remains normal and every original TabPage, selected index, and event is retained.
    public class DoctorWorkspaceTabControl : TabControl
    {
        public bool HideNativeHeaders { get; set; }

        public override Rectangle DisplayRectangle
        {
            get
            {
                return HideNativeHeaders && LicenseManager.UsageMode != LicenseUsageMode.Designtime
                    ? ClientRectangle : base.DisplayRectangle;
            }
        }

        protected override void WndProc(ref Message m)
        {
            const int TcmAdjustRect = 0x1328;
            if (HideNativeHeaders && m.Msg == TcmAdjustRect &&
                LicenseManager.UsageMode != LicenseUsageMode.Designtime)
            {
                m.Result = new IntPtr(1);
                return;
            }
            base.WndProc(ref m);
        }
    }

}