
using Clinic.Appointment.AppointmentsType;
using Clinic.Doctor;
using Clinic.Login;
using Clinic.Medical_Services.Appointment;
using Clinic.Medical_Services.Casher;
using Clinic.Medical_Services.Laboratory;
using Clinic.Medical_Services.Pharmaciy;
using Clinic.Medical_Services.Radiology;
using Clinic.Medical_Services.Visit;
using Clinic.Medical_Services.Vital;
using Clinic.Patient;
using Clinic.Serveces.ServecesType;
using Clinic.User;
using Clinic_Business;
using Clinic_Common;
using Clinic_DataAccess;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using YamyProject;
using System.Drawing.Drawing2D;
namespace Clinic
{
    public partial class frmMain
    {
        private Panel modernRoot, modernSidebar, modernHeader, modernDashboard;
        private Label modernGreeting, modernUser, modernAccountRole;
        private readonly Color navy = Color.FromArgb(15, 30, 52);
        private readonly Color ink = Color.FromArgb(15, 35, 65);
        private readonly Color blue = Color.FromArgb(32, 91, 185);
        private readonly Color canvas = Color.FromArgb(239, 244, 250);
        private FlowLayoutPanel modernMenu;
        private Label modernBrand;
        private Label dashboardHeading, summaryAppointments, summaryVisits, summaryRevenue;
        private Label lblDoctorMyPatients;
        private Label lblDoctorTodayAppointments;
        private Label lblDoctorActiveVisits;
        private DataGridView dgvDoctorUpcomingAppointments;
        private System.Windows.Forms.Timer doctorDashboardTimer;
        private Button accountButton;
        private sealed class ClinicMenuRenderer : ToolStripProfessionalRenderer
        {
            public ClinicMenuRenderer() : base(new ClinicMenuColors()) { RoundedEdges = false; }
            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                var r = new Rectangle(2, 1, e.Item.Width - 4, e.Item.Height - 2);
                using (var brush = new SolidBrush(e.Item.Selected ? Color.FromArgb(229, 239, 253) : Color.White))
                    e.Graphics.FillRectangle(brush, r);
            }
        }
        private sealed class ClinicMenuColors : ProfessionalColorTable
        {
            public override Color MenuBorder => Color.FromArgb(214, 225, 239);
            public override Color ToolStripDropDownBackground => Color.White;
        }
        private void StylePopup(ContextMenuStrip menu)
        {
            menu.Renderer = new ClinicMenuRenderer();
            menu.ShowImageMargin = false;
            menu.Font = new Font("Segoe UI", 10F);
            menu.Padding = new Padding(8);
            menu.RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No;
            foreach (ToolStripItem item in menu.Items)
            {
                item.AutoSize = false;
                item.Size = new Size(240, 38);
                item.ForeColor = ink;
                item.TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
            }
        }
        private Color pale = Color.FromArgb(235, 244, 255);
        private string NavGlyph(string title)
        {
            switch (title)
            {
                case "Dashboard": return "⌂";
                case "Patient Management": case "HR": case "Administration": return "♙";
                case "Clinic Services": return "✚";
                case "Pharmacy": return "▧";
                case "Vendors": case "Inventory": case "Reports": return "▦";
                case "Patients": case "People": case "Users": case "Doctors": return "♙";
                case "Appointments": case "Appointment Types": return "▦";
                case "Billing & Payments": case "Accounts": case "Invoices": return "▤";
                case "Doctor Station": case "Nurse Station": case "Visits": return "✚";
                case "Prescriptions": case "Prescription Dispensing": case "Medicines": return "▧";
                case "Laboratory": case "Direct Lab Request": return "◇";
                default: return "▪";
            }
        }
        private GraphicsPath CardPath(Rectangle r, int radius)
        {
            var p = new GraphicsPath(); int w = Math.Max(2, r.Width - 1), h = Math.Max(2, r.Height - 1), d = Math.Min(radius * 2, Math.Min(w, h));
            p.AddArc(0, 0, d, d, 180, 90); p.AddArc(w - d, 0, d, d, 270, 90); p.AddArc(w - d, h - d, d, d, 0, 90); p.AddArc(0, h - d, d, d, 90, 90); p.CloseFigure(); return p;
        }
        private Panel IconTile(int kind, Color accent)
        {
            var tile = new Panel { BackColor = Color.Transparent, Margin = Padding.Empty };
            tile.Paint += (sender, e) => {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                int x = (tile.Width - 40) / 2, y = (tile.Height - 40) / 2;
                using (var b = new SolidBrush(Color.FromArgb(25, accent))) g.FillEllipse(b, x, y, 40, 40);
                using (var pen = new Pen(accent, 2F))
                {
                    pen.StartCap = pen.EndCap = LineCap.Round; pen.LineJoin = LineJoin.Round;
                    g.TranslateTransform(x + 8, y + 8);
                    if (kind == 0) { g.DrawEllipse(pen, 8, 2, 8, 8); g.DrawArc(pen, 3, 12, 18, 13, 180, 180); }
                    else if (kind == 1) { g.DrawRectangle(pen, 3, 5, 18, 16); g.DrawLine(pen, 3, 10, 21, 10); g.DrawLine(pen, 8, 2, 8, 7); g.DrawLine(pen, 16, 2, 16, 7); }
                    else if (kind == 2) { g.DrawRectangle(pen, 2, 5, 20, 14); g.DrawEllipse(pen, 9, 8, 6, 8); }
                    else { g.DrawLines(pen, new Point[] { new Point(1, 12), new Point(6, 12), new Point(10, 4), new Point(14, 20), new Point(18, 12), new Point(23, 12) }); }
                    g.ResetTransform();
                }
            }; return tile;
        }
        private sealed class BufferedPanel : Panel
        {
            public int CornerRadius { get; set; }
            public bool FineBorder { get; set; }
            public BufferedPanel() { DoubleBuffered = true; ResizeRedraw = true; BorderStyle = BorderStyle.None; }
            protected override void OnPaintBackground(PaintEventArgs e)
            {
                if (CornerRadius <= 0 || Parent == null || Width < 3 || Height < 3)
                { base.OnPaintBackground(e); return; }
                var g = e.Graphics;
                g.Clear(Parent.BackColor);
                var state = g.Save();
                g.SmoothingMode = SmoothingMode.AntiAlias;
                float w = Width, h = Height;
                float d = Math.Min(CornerRadius * 2f, Math.Min(w, h));
                using (var path = new GraphicsPath())
                using (var brush = new SolidBrush(BackColor))
                {
                    path.AddArc(0f, 0f, d, d, 180, 90);
                    path.AddArc(w - d, 0f, d, d, 270, 90);
                    path.AddArc(w - d, h - d, d, d, 0, 90);
                    path.AddArc(0f, h - d, d, d, 90, 90);
                    path.CloseFigure();
                    g.FillPath(brush, path);
                    if (FineBorder)
                    {
                        using (var pen = new Pen(Color.FromArgb(218, 228, 240), 1f))
                        {
                            pen.Alignment = PenAlignment.Inset;
                            g.DrawPath(pen, path);
                        }
                    }
                }
                g.Restore(state);
            }
        }
        private sealed class BufferedFlow : FlowLayoutPanel
        {
            public BufferedFlow() { DoubleBuffered = true; ResizeRedraw = true; }
        }
        private sealed class SmoothButton : Button
        {
            public int Radius = 10;
            public Color Outline = Color.Transparent;
            private bool over, down;
            public SmoothButton() { SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true); }
            protected override void OnPaintBackground(PaintEventArgs e) { }
            protected override void OnMouseEnter(EventArgs e) { over = true; base.OnMouseEnter(e); Invalidate(); }
            protected override void OnMouseLeave(EventArgs e) { over = down = false; base.OnMouseLeave(e); Invalidate(); }
            protected override void OnMouseDown(MouseEventArgs e) { down = true; base.OnMouseDown(e); Invalidate(); }
            protected override void OnMouseUp(MouseEventArgs e) { down = false; base.OnMouseUp(e); Invalidate(); }
            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                g.Clear(Parent == null ? Color.White : Parent.BackColor);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.Default;
                if (Width < 3 || Height < 3) return;
                float r = Math.Max(1f, Math.Min(Radius * 2f, Math.Min(Width, Height)));
                using (var path = new GraphicsPath())
                {
                    path.AddArc(0, 0, r, r, 180, 90);
                    path.AddArc(Width - r, 0, r, r, 270, 90);
                    path.AddArc(Width - r, Height - r, r, r, 0, 90);
                    path.AddArc(0, Height - r, r, r, 90, 90);
                    path.CloseFigure();
                    Color fill = down ? FlatAppearance.MouseDownBackColor : over ? FlatAppearance.MouseOverBackColor : BackColor;
                    if (fill.IsEmpty) fill = BackColor;
                    using (var brush = new SolidBrush(fill)) g.FillPath(brush, path);
                    if (Outline != Color.Transparent) using (var pen = new Pen(Outline)) g.DrawPath(pen, path);
                }
                TextRenderer.DrawText(g, Text, Font, new Rectangle(8, 2, Math.Max(1, Width - 16), Math.Max(1, Height - 4)), ForeColor, (TextAlign == ContentAlignment.MiddleLeft ? TextFormatFlags.Left : TextAlign == ContentAlignment.MiddleRight ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : TextFormatFlags.HorizontalCenter) | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
                if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(ClientRectangle, -5, -5));
            }
        }
        private void Round(Control c, int radius = 12)
        {
            if (c is BufferedPanel panel)
            {
                panel.CornerRadius = radius;
                panel.Invalidate();
                return;
            }
            // Native buttons: cover corners with the parent background.
            c.Paint += (sender, e) =>
            {
                if (c.Parent == null || c.Width < 3 || c.Height < 3) return;
                var g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = CardPath(c.ClientRectangle, radius))
                using (var outside = new GraphicsPath(FillMode.Alternate))
                using (var brush = new SolidBrush(c.Parent.BackColor))
                {
                    outside.AddRectangle(c.ClientRectangle);
                    outside.CloseFigure();
                    outside.AddPath(path, false);
                    g.FillPath(brush, outside);
                }
            };
            c.Resize += (sender, e) => c.Invalidate();
        }
        private void Section(string title) { modernMenu.Controls.Add(new Label { Text = title, Tag = title, Height = 26, ForeColor = Color.FromArgb(151, 185, 219), Font = new Font("Segoe UI", 9), Padding = new Padding(9, 0, 0, 0), TextAlign = ContentAlignment.MiddleLeft, Margin = new Padding(3, 7, 3, 0) }); }


        private void BuildModernDashboardDesign()
        {
            DoubleBuffered = true;
            SuspendLayout();
            try
            {
                foreach (Control c in Controls) c.Hide();
                FormBorderStyle = FormBorderStyle.None;
                WindowState = FormWindowState.Maximized;
                modernRoot = new BufferedPanel { Dock = DockStyle.Fill, BackColor = canvas };
                modernHeader = new Panel { BackColor = Color.White };
                modernSidebar = new BufferedPanel { BackColor = sidebarNavy };
                Round(modernSidebar, 22);
                modernDashboard = new BufferedPanel { BackColor = canvas, AutoScroll = true, Padding = new Padding(20) };
                Controls.Add(modernRoot);
                modernRoot.Controls.Add(modernDashboard);
                modernRoot.Controls.Add(modernSidebar);
                modernRoot.Controls.Add(modernHeader);
                modernRoot.BringToFront();
                modernUser = new Label { Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = ink, AutoSize = false };
                modernAccountRole = new Label { Font = new Font("Segoe UI", 9), ForeColor = Color.SlateGray, AutoSize = false };
                modernHeader.Controls.Add(modernUser);
                modernHeader.Controls.Add(modernAccountRole);
                dashboardHeading = Caption("Clinic Dashboard", 19, ink, true); dashboardHeading.Dock = DockStyle.None; modernHeader.Controls.Add(dashboardHeading);
                accountButton = new Button
                {
                    Text = "",
                    Tag = null,
                    AccessibleName = "Account menu",
                    Size = new Size(64, 42),
                    BackColor = Color.White,
                    ForeColor = ink,
                    FlatStyle = FlatStyle.Flat,
                    Cursor = Cursors.Hand,
                    TabStop = true
                };
                accountButton.FlatAppearance.BorderSize = 0;
                accountButton.FlatAppearance.MouseOverBackColor = Color.FromArgb(219, 232, 250);
                accountButton.BackColor = pale;
                Round(accountButton, 10);
                accountButton.Paint += PaintAccountButton;
                modernHeader.Controls.Add(accountButton);
                var accountMenu = new ContextMenuStrip(); accountMenu.Items.Add(TranslateText("Current User Info", "معلومات المستخدم"), null, (a, b) => currentUserInfoToolStripMenuItem1_Click(this, EventArgs.Empty)); accountMenu.Items.Add(TranslateText("Change Password", "تغيير كلمة المرور"), null, (a, b) => Password32ToolStripMenuItem_Click(this, EventArgs.Empty)); accountMenu.Items.Add(TranslateText("Sign Out", "تسجيل الخروج"), null, (a, b) => signOutToolStripMenuItem_Click(this, EventArgs.Empty)); StylePopup(accountMenu); accountButton.ContextMenuStrip = accountMenu; accountButton.Click += (a, b) => accountMenu.Show(accountButton, new Point(isArabic ? 0 : accountButton.Width, accountButton.Height), isArabic ? ToolStripDropDownDirection.BelowRight : ToolStripDropDownDirection.BelowLeft);
                var brand = modernBrand = new Label { Dock = DockStyle.None, Height = 76, Text = "✚  Clinic Management", ForeColor = Color.White, Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
                modernMenu = new BufferedFlow { Dock = DockStyle.None, BackColor = sidebarNavy, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = false, Padding = new Padding(8, 8, 8, 8) };
                modernSidebar.Controls.Add(modernMenu);
                modernSidebar.Controls.Add(brand);
                brand.BackColor = sidebarNavy;

                brand.BringToFront();

                brand.Text = TranslateText("✚  Clinic Management", "✚  إدارة العيادة");
                BuildNavigation();
                Disposed += (a, b) => hoverTimer.Dispose();
                hoverTimer.Tick += (a, b) => CheckHover();
                Deactivate += (a, b) => CloseHover();
                BuildDashboardRows();
                if (CanAccessMenu(UserRole.Doctor))
                {
                    doctorDashboardTimer = new System.Windows.Forms.Timer { Interval = 60000 };
                    doctorDashboardTimer.Tick += (s, e) =>
                    {
                        try
                        {
                            if (clsGlobal.CurrentUser == null) return;
                            int doctorID = clsDoctor.GetDoctorIDByPersonID(clsGlobal.CurrentUser.PersonID);
                            if (doctorID > 0)
                            {
                                dashboardStats = clsDashboard.GetDoctorDashboardStats(doctorID);
                                UpdateDoctorDashboardStats();
                            }
                            RefreshDoctorUpcomingAppointments();
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine("Doctor Dashboard Refresh Error: " + ex.Message);
                        }
                    };
                    doctorDashboardTimer.Start();
                    Disposed += (s, e) => { if (doctorDashboardTimer != null) doctorDashboardTimer.Dispose(); };
                }
                modernRoot.Resize += (s, e) => LayoutModernShell();

                LayoutModernShell();
                UpdateDashboardStats();
            }
            finally { ResumeLayout(true); }
        }

        private void LayoutModernShell()
        {
            if (_layoutInProgress ||
                modernRoot == null ||
                modernRoot.IsDisposed ||
                modernHeader == null ||
                modernDashboard == null ||
                modernSidebar == null ||
                modernBrand == null ||
                modernMenu == null)
                return;

            _layoutInProgress = true;

            modernRoot.SuspendLayout();
            modernHeader.SuspendLayout();
            modernSidebar.SuspendLayout();
            modernDashboard.SuspendLayout();
            modernMenu.SuspendLayout();

            try
            {
                int w = modernRoot.ClientSize.Width;
                int h = modernRoot.ClientSize.Height;

                if (w <= 0 || h <= 0)
                    return;

                int side = Math.Min(
                    260,
                    Math.Max(200, w / 4));

                modernHeader.SetBounds(
                    isArabic ? 0 : side,
                    0,
                    Math.Max(0, w - side),
                    66);

                modernDashboard.SetBounds(
                    isArabic ? 0 : side,
                    66,
                    Math.Max(0, w - side),
                    Math.Max(0, h - 66));

                modernSidebar.SetBounds(
                    isArabic ? w - side + 10 : 10,
                    12,
                    side - 20,
                    Math.Max(1, h - 24));

                int inner = side - 36;

                modernBrand.SetBounds(
                    8,
                    8,
                    inner,
                    62);

                modernMenu.SetBounds(
                    0,
                    78,
                    Math.Max(
                        1,
                        modernSidebar.ClientSize.Width),
                    Math.Max(
                        1,
                        modernSidebar.ClientSize.Height - 102));

                PositionAccountHeader();

                PositionTranslateButton();

                SizeModernMenu(modernMenu);

                CloseHover();
            }
            finally
            {
                try
                {
                    modernMenu.ResumeLayout(true);
                    modernDashboard.ResumeLayout(true);
                    modernSidebar.ResumeLayout(true);
                    modernHeader.ResumeLayout(true);
                    modernRoot.ResumeLayout(true);
                }
                finally
                {
                    _layoutInProgress = false;
                }
            }
        }

        private void PaintAccountButton(object sender, PaintEventArgs e)
        {
            var button = (Button)sender;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            int y = (button.Height - 32) / 2;
            int x = isArabic ? 26 : 6;
            int arrow = isArabic ? 12 : 50;
            using (var brush = new SolidBrush(Color.FromArgb(232, 239, 249)))
                g.FillEllipse(brush, x, y, 32, 32);
            using (var pen = new Pen(Color.FromArgb(25, 65, 120), 1.8F))
            {
                pen.StartCap = pen.EndCap = LineCap.Round;
                g.DrawEllipse(pen, x + 12, y + 6, 8, 8);
                g.DrawArc(pen, x + 7, y + 17, 18, 14, 180, 180);
                int cy = button.Height / 2;
                g.DrawLines(pen, new Point[] { new Point(arrow - 4, cy - 2), new Point(arrow, cy + 2), new Point(arrow + 4, cy - 2) });
            }
        }

        private void PositionAccountHeader()
        {
            if (modernHeader == null || modernUser == null || modernAccountRole == null || accountButton == null) return;
            int w = modernHeader.ClientSize.Width;
            int h = modernHeader.ClientSize.Height;
            int accountX = isArabic ? 122 : Math.Max(0, w - 186);
            accountButton.SetBounds(accountX, (h - 42) / 2, 64, 42);
            int labelWidth = Math.Min(175, Math.Max(0, w - 180));
            int x = isArabic ? accountX + 76 : Math.Max(0, accountX - 12 - labelWidth);
            modernUser.SetBounds(x, 8, labelWidth, 25);
            modernAccountRole.SetBounds(x, 33, labelWidth, 22);
            modernAccountRole.Visible = false;
            modernUser.SetBounds(x, (h - 30) / 2, labelWidth, 30);
            dashboardHeading.Visible = w >= 620;
            dashboardHeading.SetBounds(isArabic ? Math.Max(0, w - 245) : 18, 12, 225, 42);
            modernUser.TextAlign = modernAccountRole.TextAlign = isArabic ? ContentAlignment.MiddleLeft : ContentAlignment.MiddleRight;
            accountButton.Invalidate();
        }

        private void SizeModernMenu(FlowLayoutPanel menu)
        {
            if (menu == null) return;
            menu.SuspendLayout();
            menu.Padding = new Padding(0, 12, 0, 0);
            int count = Math.Max(1, menu.Controls.Count);
            int height = Math.Min(44, Math.Max(18, (menu.ClientSize.Height - 12 - count * 2) / count));
            foreach (Control c in menu.Controls)
            {
                c.Margin = new Padding(0, 1, 0, 1);
                c.Size = new Size(Math.Max(1, menu.ClientSize.Width), height);
                if (c is Button b) b.Invalidate();
            }
            menu.ResumeLayout(true);
        }

        private Button NavButton(string caption, Action action)
        {
            var b = new Button { UseMnemonic = false, Text = NavGlyph(caption) + "    " + caption, Tag = caption, Height = 35, Width = 210, Margin = new Padding(3, 2, 3, 2), FlatStyle = FlatStyle.Flat, BackColor = navy, ForeColor = Color.White, Font = new Font("Segoe UI", 10F), TextAlign = ContentAlignment.MiddleLeft, Cursor = Cursors.Hand };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(28, 65, 110);

            if (action != null) b.Click += (s, e) => action();
            return b;
        }
        private void Nav(string caption, Action action, params UserRole[] roles)
        {
            if (CanAccessMenu(roles)) modernMenu.Controls.Add(NavButton(caption, action));
        }
        private readonly Dictionary<string, Action> sidebarActions = new Dictionary<string, Action>();
        private readonly Dictionary<Button, string[]> sidebarGroups = new Dictionary<Button, string[]>();
        private void Group(string caption, params string[] items)
        {
            if (items.Length == 0) return;
            var head = NavButton(caption, null);
            sidebarGroups.Add(head, items);
            head.MouseEnter += (s, e) => ShowSidebarPopup(head, items);
            StyleSidebarButton(head, false);
            modernMenu.Controls.Add(head);
        }

        private void ShowSidebarPopup(Button head, string[] items)
        {
            CloseHover();
            hoverHead = head;
            head.Invalidate(); dashboardNav?.Invalidate();
            hoverPanel = new BufferedPanel { BackColor = Color.White, Padding = new Padding(10) };
            int width = 250, y = 12;
            foreach (string key in items)
            {
                if (!sidebarActions.TryGetValue(key, out Action action)) continue;
                var b = new SmoothButton
                {
                    Radius = 9,
                    Text = TranslateAdminNav(key),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.White,
                    ForeColor = ink,
                    Font = new Font("Segoe UI", 10F),
                    Cursor = Cursors.Hand,
                    TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft,
                    Padding = new Padding(12, 0, 12, 0)
                };
                b.FlatAppearance.BorderSize = 0;
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(229, 239, 253);
                b.SetBounds(10, y, width - 20, 38); y += 40;
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(215, 231, 250); b.Click += (a, e) => { CloseHover(); action(); };
                hoverPanel.Controls.Add(b);
            }
            if (y == 12) { CloseHover(); return; }
            Point p = modernRoot.PointToClient(head.PointToScreen(Point.Empty));
            int x = isArabic ? p.X - width : p.X + head.Width;
            hoverPanel.SetBounds(Math.Max(0, Math.Min(x, modernRoot.Width - width)), Math.Max(0, Math.Min(p.Y, modernRoot.Height - y - 10)), width, y + 10);
            modernRoot.Controls.Add(hoverPanel); Round(hoverPanel, 16); hoverPanel.BringToFront();
            hoverTimer.Start();
        }
        private readonly Color sidebarNavy = Color.FromArgb(15, 30, 52);
        private readonly System.Windows.Forms.Timer hoverTimer = new System.Windows.Forms.Timer { Interval = 120 };
        private Panel hoverPanel;
        private Button hoverHead;
        private Button dashboardNav;
        private int hoverOutside;
        private void CloseHover()
        {
            hoverTimer.Stop(); hoverOutside = 0;
            Button previous = hoverHead; hoverHead = null;
            previous?.Invalidate(); dashboardNav?.Invalidate();
            if (hoverPanel != null) { hoverPanel.Dispose(); hoverPanel = null; }
        }
        private void CheckHover()
        {
            if (hoverPanel == null || hoverHead == null) { CloseHover(); return; }
            Point p = Cursor.Position;
            if (hoverPanel.RectangleToScreen(hoverPanel.ClientRectangle).Contains(p) || hoverHead.RectangleToScreen(hoverHead.ClientRectangle).Contains(p)) hoverOutside = 0;
            else if (++hoverOutside >= 2) CloseHover();
        }
        private void StyleSidebarButton(Button b, bool active)
        {
            b.BackColor = sidebarNavy; b.ForeColor = Color.White;
            b.FlatAppearance.MouseOverBackColor = sidebarNavy;
            b.FlatAppearance.MouseDownBackColor = sidebarNavy;
            b.Paint += (sender, e) => {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                int w = b.Width, h = b.Height;
                g.Clear(sidebarNavy);
                bool selected = hoverHead == b || (active && hoverHead == null);
                if (selected)
                {
                    var state = g.Save();
                    if (isArabic) { g.TranslateTransform(w, 0); g.ScaleTransform(-1, 1); }
                    using (var path = new GraphicsPath())
                    {
                        float r = Math.Min(12f, h / 4f);
                        float top = 5, bottom = h - 5, left = 10;
                        path.StartFigure();
                        path.AddBezier(w, 0, w, top, w - r, top, w - 2 * r, top);
                        path.AddLine(w - 2 * r, top, left + (bottom - top) / 2, top);
                        path.AddArc(left, top, bottom - top, bottom - top, 270, -180);
                        path.AddLine(left + (bottom - top) / 2, bottom, w - 2 * r, bottom);
                        path.AddBezier(w - 2 * r, bottom, w - r, bottom, w, bottom, w, h);
                        path.CloseFigure();
                        g.FillPath(Brushes.White, path);
                    }
                    g.Restore(state);
                }
                var flags = TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | (isArabic ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : TextFormatFlags.Left);
                string key = b.Tag as string ?? b.Text;
                Color fg = selected ? sidebarNavy : Color.White;
                DrawNavigationIcon(g, key, isArabic ? w - 37 : 20, (h - 18) / 2, fg);
                TextRenderer.DrawText(g, TranslateAdminNav(key), b.Font, new Rectangle(isArabic ? 24 : 48, 0, Math.Max(1, w - 72), h), fg, flags);
                if (!active) TextRenderer.DrawText(g, isArabic ? "‹" : "›", b.Font, new Rectangle(isArabic ? 5 : w - 20, 0, 15, h), selected ? sidebarNavy : Color.White, TextFormatFlags.VerticalCenter | TextFormatFlags.HorizontalCenter);
            };
            b.MouseEnter += (a, e) => b.Invalidate(); b.MouseLeave += (a, e) => b.Invalidate();
        }

        private void DrawNavigationIcon(Graphics g, string key, int x, int y, Color color)
        {
            var state = g.Save();
            try
            {
                g.TranslateTransform(x, y);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var p = new Pen(color, 1.5f))
                {
                    p.StartCap = p.EndCap = LineCap.Round;
                    p.LineJoin = LineJoin.Round;
                    switch (key)
                    {
                        case "Dashboard":
                            g.DrawLines(p, new[] { new Point(1, 8), new Point(9, 1), new Point(17, 8), new Point(15, 8), new Point(15, 16), new Point(3, 16), new Point(3, 8) }); break;
                        case "Patient Management":
                        case "Administration":
                        case "HR":
                            g.DrawEllipse(p, 6, 1, 6, 6); g.DrawArc(p, 2, 9, 14, 12, 180, 180); break;
                        case "Clinic Services":
                            g.DrawLine(p, 9, 2, 9, 16); g.DrawLine(p, 2, 9, 16, 9); break;
                        case "Pharmacy":
                            g.DrawRectangle(p, 3, 5, 12, 11); g.DrawRectangle(p, 6, 1, 6, 4); g.DrawLine(p, 6, 10, 12, 10); break;
                        case "Inventory":
                        case "Vendors":
                            g.DrawRectangle(p, 2, 5, 14, 11); g.DrawLine(p, 2, 5, 5, 1); g.DrawLine(p, 5, 1, 13, 1); g.DrawLine(p, 13, 1, 16, 5); g.DrawLine(p, 9, 5, 9, 16); break;
                        default:
                            g.DrawRectangle(p, 3, 1, 12, 16); for (int i = 5; i <= 13; i += 4) g.DrawLine(p, 6, i, 12, i); break;
                    }
                }
            }
            finally { g.Restore(state); }
        }

        private void ClinicalGroup(string caption, params string[] items)
        {
            Group(caption, items.Where(k => sidebarActions.ContainsKey(k)).ToArray());
        }
        private void RegisterNav(string caption, Action action, params UserRole[] roles)
        {
            if (CanAccessMenu(roles)) sidebarActions[caption] = action;
        }
        private void BuildNavigation()
        {
            var home = NavButton("Dashboard", () => modernDashboard.AutoScrollPosition = Point.Empty);
            dashboardNav = home; StyleSidebarButton(home, true); modernMenu.Controls.Add(home);
            home.MouseEnter += (s, e) => CloseHover();
            RegisterNav("Patients", () => PatientsToolStripMenuItem_Click(this, EventArgs.Empty), UserRole.Doctor, UserRole.Nurse, UserRole.Receptionist);
            RegisterNav("Appointments", () => appointmentsToolStripMenuItem_Click(this, EventArgs.Empty), UserRole.Doctor, UserRole.Nurse, UserRole.Receptionist, UserRole.Cashier);
            RegisterNav("Visits", () => listVisitToolStripMenuItem_Click(this, EventArgs.Empty), UserRole.Doctor, UserRole.Nurse);
            RegisterNav("Doctor Station", () => doctorToolStripMenuItem2_Click(this, EventArgs.Empty), UserRole.Doctor, UserRole.Nurse);
            RegisterNav("Nurse Station", () => nurseToolStripMenuItem1_Click(this, EventArgs.Empty), UserRole.Nurse);
            RegisterNav("Laboratory", () => { if (CanAccessMenu(UserRole.Doctor, UserRole.Nurse)) OpenLaboratory(); else OpenReceptionLabRequest(); }, UserRole.Doctor, UserRole.Nurse, UserRole.Receptionist);
            RegisterNav("Billing & Payments", OpenManageBills, UserRole.Cashier);
            RegisterNav("Prescriptions", () => listPrescriptionToolStripMenuItem_Click(this, EventArgs.Empty), UserRole.Doctor, UserRole.Pharmacist);
            RegisterNav("Prescription Dispensing", () => prescriptionDispensingToolStripMenuItem_Click(this, EventArgs.Empty), UserRole.Pharmacist);
            RegisterNav("Direct Sales", () => directMedicinenDispensingToolStripMenuItem_Click(this, EventArgs.Empty), UserRole.Pharmacist);
            RegisterNav("Medicines", () => addNewDrugToolStripMenuItem_Click(this, EventArgs.Empty), UserRole.Pharmacist);
            RegisterNav("Invoices", () => IssueInvoiceToolStripMenuItem_Click(this, EventArgs.Empty), UserRole.Receptionist, UserRole.Cashier);
            RegisterNav("Direct Lab Request", OpenReceptionLabRequest, UserRole.Receptionist);
            RegisterNav("People", () => peopleToolStripMenuItem_Click(this, EventArgs.Empty), UserRole.Admin);
            RegisterNav("Doctors", () => DoctorsStripMenuItem1_Click(this, EventArgs.Empty), UserRole.Admin);
            RegisterNav("Users", () => UsersToolStripMenuItem_Click(this, EventArgs.Empty), UserRole.Admin);
            RegisterNav("Manage Services", () => manageServicesToolStripMenuItem_Click(this, EventArgs.Empty), UserRole.Admin);
            RegisterNav("Appointment Types", () => mangeAppointmentTypeToolStripMenuItem_Click(this, EventArgs.Empty), UserRole.Admin);
            RegisterNav("X-Ray / Radiology", OpenXRay, UserRole.Doctor, UserRole.Nurse);
            Section("Clinic Operations");
            if (CanAccessMenu(UserRole.Doctor, UserRole.Nurse))
            {
                ClinicalGroup("Patient Management", "Patients");
            }
            else
            {
                ClinicalGroup("Patient Management", "Patients", "Appointments", "Visits");
            }
            ClinicalGroup("Clinic Services", "Doctor Station", "Nurse Station", "Laboratory", "Direct Lab Request", "X-Ray / Radiology");
            ClinicalGroup("Billing & Payments", "Billing & Payments", "Invoices");
            ClinicalGroup("Pharmacy", "Prescriptions", "Prescription Dispensing", "Direct Sales", "Medicines");
            if (CanAccessMenu(UserRole.Admin))
            {
                Section("Management");
                ClinicalGroup("Administration", "People", "Doctors", "Users", "Manage Services", "Appointment Types");
                Group("Accounts", "Account Center", "Fixed Assets", "Voucher", "Prepaid", "Petty Cash List");
                Group("Vendors", "Vendor Center", "Purchases Center", "Payment Voucher");
                Group("Inventory", "Inventory Items", "Add New Item", "Item Category", "Item Unit");
                Group("HR", "Human Resource", "Attendance", "Salary Sheet", "Leave Salary", "End Of Services", "Loans", "Final Settlement");
                Group("Reports", "Account Ledger", "Cost Center Summary", "Trial Balance", "Profit and Loss", "Purchase by Vendor Summary");
            }
        }
        private Panel Surface(Color color)
        {
            var p = new BufferedPanel { BackColor = color, FineBorder = color == Color.White, Margin = new Padding(7), Padding = new Padding(16) };
            Round(p);
            return p;
        }
        private Label Caption(string text, float size, Color color, bool bold)
        {
            return new Label { UseMnemonic = false, Text = text, Tag = text, Dock = DockStyle.Top, Height = 34, ForeColor = color, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), TextAlign = ContentAlignment.MiddleLeft };
        }
        private void AddStat(TableLayoutPanel table, int col, string title, Color accent, out Label value)
        {
            var card = Surface(Color.White); card.Dock = DockStyle.Fill;
            card.Padding = new Padding(12);
            var name = Caption(title, 10, Color.FromArgb(75, 91, 113), false);
            name.Dock = DockStyle.None;
            name.Padding = Padding.Empty;
            var number = new Label { Text = "—", ForeColor = ink, Font = new Font("Segoe UI Semibold", 25, FontStyle.Regular), TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };
            value = number;
            var icon = IconTile(col, accent);
            card.Controls.AddRange(new Control[] { name, number, icon });
            Action arrange = () => {
                int w = card.ClientSize.Width, h = card.ClientSize.Height;
                int textWidth = Math.Max(1, w - 82);
                int x = isArabic ? 12 : 70;
                icon.SetBounds(isArabic ? w - 62 : 12, (h - 48) / 2, 48, 48);
                name.SetBounds(x, Math.Max(8, (h - 78) / 2), textWidth, 30);
                number.SetBounds(x, name.Bottom, textWidth, 46);
                name.TextAlign = number.TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
            };
            card.Resize += (a, e) => arrange();
            table.Controls.Add(card, col, 0);
            arrange();
        }
        private TableLayoutPanel Row(int height, params float[] widths)
        {
            var t = new TableLayoutPanel { BackColor = canvas, Dock = DockStyle.Top, Height = height, ColumnCount = widths.Length, RowCount = 1, Padding = new Padding(0, 5, 0, 5) };
            foreach (float width in widths) t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width)); t.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); return t;
        }
        private void RoleCard(TableLayoutPanel row, int index, string title, Color color, Action click)
        {
            var card = Surface(Color.White); card.Dock = DockStyle.Fill;
            card.Padding = new Padding(8);
            var b = NavButton(title, click); b.Text = title; b.Dock = DockStyle.None; b.BackColor = Color.White; b.ForeColor = ink; b.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold); b.TextAlign = ContentAlignment.MiddleCenter; b.FlatAppearance.MouseOverBackColor = color;
            var icon = IconTile(new int[] { 0, 2, 3, 1 }[index], new Color[] { blue, Color.SeaGreen, Color.MediumSlateBlue, Color.DarkOrange }[index]);
            icon.Click += (a, e) => click(); icon.Cursor = Cursors.Hand;
            card.Cursor = Cursors.Hand; card.Click += (a, e) => click();
            card.Controls.Add(b); card.Controls.Add(icon);
            Action arrange = () => {
                int y = Math.Max(8, (card.ClientSize.Height - 84) / 2);
                icon.SetBounds((card.ClientSize.Width - 48) / 2, y, 48, 48);
                b.SetBounds(8, y + 48, Math.Max(1, card.ClientSize.Width - 16), 36);
            };
            card.Resize += (a, e) => arrange();
            row.Controls.Add(card, index, 0); arrange();
        }
        private Label SummaryLine(Panel panel, string title)
        {
            var line = new Panel { Dock = DockStyle.Top, Height = 39, BackColor = Color.White, Padding = new Padding(8, 0, 8, 0) }; var value = new Label { Dock = DockStyle.Right, Width = 100, Text = "—", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = ink, TextAlign = ContentAlignment.MiddleCenter }; var label = Caption(title, 10, ink, false); label.Dock = DockStyle.Fill; line.Controls.Add(label); line.Controls.Add(value); panel.Controls.Add(line); return value;
        }
        private void BuildDashboardRows()
        {
            var welcome = Surface(Color.FromArgb(8, 66, 125));
            welcome.Dock = DockStyle.Top;
            welcome.Height = 112;
            welcome.Padding = new Padding(24, 14, 24, 14);

            modernGreeting = Caption("Welcome Back", 20, Color.White, true);
            modernGreeting.Tag = null;
            modernGreeting.Dock = DockStyle.None;

            var welcomeSubtitle = Caption(
                TranslateDoctorDashboardText("Here's what's happening in your clinic today."),
                11.5F,
                Color.FromArgb(220, 235, 252),
                false);
            welcomeSubtitle.Dock = DockStyle.None;

            modernGreeting.BackColor = Color.Transparent;
            welcomeSubtitle.BackColor = Color.Transparent;
            welcome.Controls.Add(welcomeSubtitle);
            welcome.Controls.Add(modernGreeting);

            Action arrangeWelcome = () =>
            {
                int left = isArabic ? 12 : 28;
                int width = Math.Max(1, welcome.ClientSize.Width - 56);
                modernGreeting.SetBounds(left, 18, width, 42);
                welcomeSubtitle.SetBounds(left, 62, width, 28);
                modernGreeting.TextAlign = welcomeSubtitle.TextAlign =
                    isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
                modernGreeting.RightToLeft = welcomeSubtitle.RightToLeft =
                    isArabic ? RightToLeft.Yes : RightToLeft.No;
            };

            welcome.Resize += (sender, args) => arrangeWelcome();

            welcome.Paint += (sender, args) =>
            {
                Graphics g = args.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var path = CardPath(welcome.ClientRectangle, 18))
                using (var brush = new LinearGradientBrush(
                    welcome.ClientRectangle,
                    Color.FromArgb(7, 49, 101),
                    Color.FromArgb(16, 112, 183),
                    LinearGradientMode.Horizontal))
                {
                    g.SetClip(path);
                    g.FillPath(brush, path);
                    using (var accent = new SolidBrush(Color.FromArgb(190, 54, 184, 244)))
                        g.FillRectangle(accent, isArabic ? welcome.Width - 6 : 24, 24, 5, welcome.Height - 48);
                    g.ResetClip();
                }
            };

            var actions = Surface(Color.White);
            actions.Dock = DockStyle.Fill;

            // Use a normal Panel for the Doctor dashboard so its 3 + 3 layout
            // matches the modern dashboard design. Keep the original
            // FlowLayoutPanel behavior for Admin and all other roles.
            bool isDoctorDashboard =
                CanAccessMenu(UserRole.Doctor) &&
                !CanAccessMenu(UserRole.Admin);
            bool isNurseDashboard =
                CanAccessMenu(UserRole.Nurse) &&
                !CanAccessMenu(UserRole.Doctor) &&
                !CanAccessMenu(UserRole.Admin);

            bool isCashierDashboard =
    CanAccessMenu(UserRole.Cashier) &&
    !CanAccessMenu(UserRole.Admin);

            bool isSimpleRoleDashboard = isDoctorDashboard || isNurseDashboard || isCashierDashboard;

            if (isSimpleRoleDashboard)
            {
                welcome.Height = 132;
                welcome.BackColor = Color.FromArgb(8, 66, 125);
            }

            Control flow = isSimpleRoleDashboard
      ? (Control)new Panel
      {
          Dock = DockStyle.Fill,
          Padding = new Padding(4),
          BackColor = Color.White
      }
      : new BufferedFlow
      {
          Dock = DockStyle.Fill,
          WrapContents = true,
          AutoScroll = false,
          Padding = new Padding(4)
      };

            //var flow = new BufferedFlow { Dock = DockStyle.Fill, WrapContents = true, AutoScroll = false, Padding = new Padding(4) };
            Action<string, Action> add = (title, click) => {
                var b = new SmoothButton
                {
                    Text = TranslateDoctorDashboardText(title),
                    Tag = title,
                    BackColor = isSimpleRoleDashboard ? Color.FromArgb(8, 83, 151) : Color.FromArgb(235, 242, 252),
                    ForeColor = isSimpleRoleDashboard ? Color.White : ink,
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                    Height = 58,
                    Width = 150,
                    Margin = new Padding(6),
                    Cursor = Cursors.Hand,
                    Radius = 12,
                    Outline = isSimpleRoleDashboard ? Color.FromArgb(30, 130, 205) : Color.FromArgb(211, 224, 242),
                    FlatStyle = FlatStyle.Flat,
                    RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No
                };
                b.FlatAppearance.MouseOverBackColor = isSimpleRoleDashboard ? Color.FromArgb(15, 112, 185) : Color.FromArgb(215, 231, 250);
                b.FlatAppearance.MouseDownBackColor = isSimpleRoleDashboard ? Color.FromArgb(5, 59, 111) : Color.FromArgb(195, 216, 244);
                b.Click += (s, e) => click(); flow.Controls.Add(b);
            };

            if (CanAccessMenu(UserRole.Receptionist, UserRole.Cashier))
                add("New Appointment", () => btnAddApp_Click(this, EventArgs.Empty));
            if (CanAccessMenu(UserRole.Doctor, UserRole.Nurse, UserRole.Receptionist)) add("Find Patient", () => btnFindPatient_Click(this, EventArgs.Empty));
            if (CanAccessMenu(UserRole.Cashier)) add("Billing & Payments", OpenManageBills);

            if (CanAccessMenu(UserRole.Receptionist, UserRole.Cashier)) add("Create Invoice", () => IssueInvoiceToolStripMenuItem_Click(this, EventArgs.Empty));
            if (CanAccessMenu(UserRole.Pharmacist)) add("Prescription Dispensing", () => prescriptionDispensingToolStripMenuItem_Click(this, EventArgs.Empty));
            if (CanAccessMenu(UserRole.Receptionist)) add("Lab Request", OpenReceptionLabRequest);
            actions.Controls.Add(flow); actions.Controls.Add(Caption(TranslateDoctorDashboardText("Quick Actions"), 14, ink, true));
            var bottom = Row(154, 100); bottom.Controls.Add(actions, 0, 0); modernDashboard.Controls.Add(bottom);
            bool fittingActions = false;

            Action fitActions = () =>
            {
                if (fittingActions) return;

                fittingActions = true;

                try
                {
                    int available = Math.Max(
                        1,
                        actions.ClientSize.Width
                        - actions.Padding.Horizontal
                        - flow.Padding.Horizontal);

                    int count = flow.Controls.Count;

                    if (count == 0)
                        return;

                    if (isSimpleRoleDashboard)
                    {
                        // Doctor and Nurse: three equal-width buttons.
                        const int columns = 3;
                        const int spacing = 12;
                        const int buttonHeight = 58;

                        int buttonWidth = Math.Max(
                            1,
                            (available - ((columns - 1) * spacing)) / columns);

                        flow.SuspendLayout();

                        try
                        {
                            for (int i = 0; i < count; i++)
                            {
                                Control button = flow.Controls[i];

                                int row = i / columns;
                                int col = i % columns;

                                int rowCount = Math.Min(
                                    columns,
                                    count - (row * columns));

                                int rowWidth =
                                    (rowCount * buttonWidth) +
                                    ((rowCount - 1) * spacing);

                                int startX = (available - rowWidth) / 2;

                                button.SetBounds(
                                    flow.Padding.Left + startX +
                                    col * (buttonWidth + spacing),
                                    flow.Padding.Top +
                                    row * (buttonHeight + spacing),
                                    buttonWidth,
                                    buttonHeight);
                            }
                        }
                        finally
                        {
                            flow.ResumeLayout(true);
                        }

                        int rows = (count + columns - 1) / columns;

                        int flowHeight =
                            rows * buttonHeight +
                            (rows - 1) * spacing +
                            flow.Padding.Vertical;

                        // Include the Surface padding and a little bottom breathing room.
                        // Without this extra space, the second row of Doctor actions is clipped.
                        int roleSectionHeight =
                            actions.Padding.Vertical + 34 + flowHeight + 18;

                        if (bottom.Height != roleSectionHeight)
                            bottom.Height = roleSectionHeight;
                    }
                    else
                    {
                        // Preserve automatic layout for Admin and other roles.
                        int columns = Math.Max(
                            1,
                            Math.Min(count, available / 190));

                        int width = Math.Max(
                            1,
                            available / columns - 12);

                        foreach (Control button in flow.Controls)
                            button.Width = width;

                        int rows = (count + columns - 1) / columns;

                        int height =
                            bottom.Padding.Vertical +
                            actions.Margin.Vertical +
                            actions.Padding.Vertical +
                            34 +
                            flow.Padding.Vertical +
                            rows * 64 +
                            8;

                        if (bottom.Height != height)
                            bottom.Height = height;
                    }
                }
                finally
                {
                    fittingActions = false;
                }
            };

            actions.Resize += (a, e) => fitActions();
            flow.ControlAdded += (a, e) => fitActions();
            fitActions();
            if (CanAccessMenu(UserRole.Admin))
            {
                var roles = Row(126, 25, 25, 25, 25);
                RoleCard(roles, 0, "Doctor Station", Color.FromArgb(222, 239, 255), () => doctorToolStripMenuItem2_Click(this, EventArgs.Empty));
                RoleCard(roles, 1, "Billing & Payments", Color.FromArgb(221, 247, 239), OpenManageBills);
                RoleCard(roles, 2, "Nurse Station", Color.FromArgb(239, 232, 255), () => nurseToolStripMenuItem1_Click(this, EventArgs.Empty));
                RoleCard(roles, 3, "Appointments", Color.FromArgb(255, 240, 222), () => appointmentsToolStripMenuItem_Click(this, EventArgs.Empty));
                modernDashboard.Controls.Add(roles);
                var overview = Row(218, 62, 38); var left = Surface(Color.White); left.Dock = DockStyle.Fill;
                var graph = new Panel { Dock = DockStyle.Fill }; graph.Paint += (a, e) => { if (dashboardStats == null) return; var g = e.Graphics; if (dashboardStats.TodayAppointments == 0 && dashboardStats.ActiveVisits == 0) { TextRenderer.DrawText(g, TranslateText("No appointments or active visits today", "لا توجد مواعيد أو زيارات نشطة اليوم"), new Font("Segoe UI", 11), graph.ClientRectangle, Color.SlateGray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak); return; } g.SmoothingMode = SmoothingMode.AntiAlias; float max = Math.Max(1, Math.Max((float)dashboardStats.TodayAppointments, (float)dashboardStats.ActiveVisits)); string[] names = { TranslateText("Appointments", "المواعيد"), TranslateText("Active Visits", "الزيارات النشطة") }; float[] vals = { (float)dashboardStats.TodayAppointments, (float)dashboardStats.ActiveVisits }; for (int i = 0; i < 2; i++) { int y = 12 + i * 65; int width = Math.Max(1, graph.Width - 24); using (var track = new SolidBrush(pale)) using (var fill = new SolidBrush(i == 0 ? blue : Color.FromArgb(124, 91, 205))) { g.FillRectangle(track, 12, y + 26, width, 12); g.FillRectangle(fill, 12, y + 26, width * vals[i] / max, 12); } TextRenderer.DrawText(g, names[i] + "  ·  " + vals[i].ToString("N0"), Font, new Rectangle(12, y, width, 24), ink, TextFormatFlags.Left); } }; left.Controls.Add(graph); left.Controls.Add(Caption("Clinic Overview", 14, ink, true)); overview.Controls.Add(left, 0, 0);
                var right = Surface(Color.White); right.Dock = DockStyle.Fill; summaryRevenue = SummaryLine(right, "Revenue"); summaryVisits = SummaryLine(right, "Active Visits"); summaryAppointments = SummaryLine(right, "Appointments"); right.Controls.Add(Caption("Today's Summary", 14, ink, true)); overview.Controls.Add(right, 1, 0); modernDashboard.Controls.Add(overview);
                var stats = Row(126, 25, 25, 25, 25); AddStat(stats, 0, "Total Patients", Color.FromArgb(17, 123, 234), out lblTotalPatients); AddStat(stats, 1, "Today's Appointments", Color.FromArgb(100, 76, 210), out lblTodayAppointments); AddStat(stats, 2, "Today's Revenue", Color.FromArgb(0, 145, 110), out lblTodayRevenue); AddStat(stats, 3, "Active Visits", Color.FromArgb(220, 120, 25), out lblActiveVisits); modernDashboard.Controls.Add(stats);
            }
            else
            {
                if (CanAccessMenu(UserRole.Doctor))
                {
                    add("Doctor Station",
    () => doctorToolStripMenuItem2_Click(this, EventArgs.Empty));

                    add("Laboratory", OpenLaboratory);

                    add("X-Ray / Radiology", OpenXRay);

                    add("Prescriptions",
                        () => listPrescriptionToolStripMenuItem_Click(this, EventArgs.Empty));


                    // Use a dedicated three-card row to prevent the Doctor cards
                    // from being clipped by the dashboard's scrolling layout.
                    var doctorStats = new TableLayoutPanel
                    {
                        Dock = DockStyle.Top,
                        Height = 142,
                        Width = Math.Max(1, modernDashboard.ClientSize.Width),
                        BackColor = canvas,
                        ColumnCount = 3,
                        RowCount = 1,
                        Margin = new Padding(0),
                        Padding = new Padding(0, 5, 0, 5),
                        GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                        RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No
                    };
                    doctorStats.ColumnStyles.Clear();
                    doctorStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
                    doctorStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333F));
                    doctorStats.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.334F));
                    doctorStats.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

                    AddStat(doctorStats, 0, TranslateDoctorDashboardText("My Patients"),
                        Color.FromArgb(17, 123, 234), out lblDoctorMyPatients);
                    AddStat(doctorStats, 1, TranslateDoctorDashboardText("Today's Appointments"),
                        Color.FromArgb(100, 76, 210), out lblDoctorTodayAppointments);
                    AddStat(doctorStats, 2, TranslateDoctorDashboardText("Active Visits"),
                        Color.FromArgb(0, 145, 110), out lblDoctorActiveVisits);

                    Color[] doctorCardColors =
                    {
                        Color.FromArgb(231, 242, 255),
                        Color.FromArgb(243, 238, 255),
                        Color.FromArgb(229, 247, 242)
                    };

                    for (int i = 0; i < doctorStats.Controls.Count && i < doctorCardColors.Length; i++)
                    {
                        var card = doctorStats.Controls[i] as BufferedPanel;
                        if (card != null)
                        {
                            card.BackColor = doctorCardColors[i];
                            card.FineBorder = true;
                            card.Invalidate();
                        }
                    }


                    doctorStats.SizeChanged += (sender, args) =>
                    {
                        doctorStats.PerformLayout();
                        foreach (Control card in doctorStats.Controls)
                            card.Visible = true;
                    };

                    modernDashboard.Controls.Add(doctorStats);
                    modernDashboard.Controls.Add(BuildDoctorUpcomingAppointments());

                    int doctorID = clsDoctor.GetDoctorIDByPersonID(
                        clsGlobal.CurrentUser.PersonID);

                    if (doctorID > 0)
                    {
                        dashboardStats =
                            clsDashboard.GetDoctorDashboardStats(doctorID);

                        UpdateDoctorDashboardStats();
                    }
                }

                if (CanAccessMenu(UserRole.Nurse))
                {
                    add("Nurse Station", () => nurseToolStripMenuItem1_Click(this, EventArgs.Empty));

                    // Nurse-only shortcuts use existing screens and handlers.
                    add("Patient List", () => PatientsToolStripMenuItem_Click(this, EventArgs.Empty));
                    add("Lab Requests", OpenLaboratory);
                    add("X-Ray / Radiology", OpenXRay);


                    if (!CanAccessMenu(UserRole.Doctor) && !CanAccessMenu(UserRole.Admin))
                        BuildNurseDashboardRows();


                    if (CanAccessMenu(UserRole.Cashier) &&
    !CanAccessMenu(UserRole.Admin))
                    {
                        BuildCashierDashboardRows();
                    }
                }
            }

            modernDashboard.Controls.Add(welcome);

            UpdateDashboardWelcome();
        }

        // Nurse dashboard follows the same simple structure as the Doctor dashboard:
        // welcome banner, three summary cards, one patient queue panel and quick actions.
        // Live queue/count values are not fabricated; Nurse Station remains the source.



        private void BuildNurseDashboardRows()
        {
            // ==========================================
            // NURSE SUMMARY CARDS - THREE EQUAL COLUMNS
            // ==========================================

            var nurseStats = new TableLayoutPanel
            {
                Name = "nurseStats",
                Dock = DockStyle.Top,
                Height = 142,
                MinimumSize = new Size(0, 142),
                Width = Math.Max(1, modernDashboard.ClientSize.Width),
                BackColor = canvas,
                ColumnCount = 3,
                RowCount = 1,
                Margin = new Padding(0),
                Padding = new Padding(0, 5, 0, 5),
                GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                RightToLeft = RightToLeft.No
            };

            nurseStats.ColumnStyles.Clear();
            nurseStats.RowStyles.Clear();

            nurseStats.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.3333F));

            nurseStats.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.3333F));

            nurseStats.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33.3334F));

            nurseStats.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100F));

            // Card 1 - Today's Patients
            AddStat(
                nurseStats,
                0,
                NurseText("Today's Patients"),
                Color.FromArgb(17, 123, 234),
                out lblNurseTodayPatients);

            // Card 2 - Active Visits
            AddStat(
                nurseStats,
                1,
                NurseText("Active Visits"),
                Color.FromArgb(100, 76, 210),
                out lblNurseActiveVisits);

            // Card 3 - Pending Vitals
            AddStat(
                nurseStats,
                2,
                NurseText("Pending Vitals"),
                Color.FromArgb(0, 145, 110),
                out lblNursePendingVitals);

            // Match the Doctor dashboard's soft blue, violet and green card surfaces.
            Color[] nurseCardColors =
            {
                Color.FromArgb(231, 242, 255),
                Color.FromArgb(243, 238, 255),
                Color.FromArgb(229, 247, 242)
            };

            for (int i = 0; i < nurseStats.Controls.Count && i < nurseCardColors.Length; i++)
            {
                var card = nurseStats.Controls[i] as BufferedPanel;
                if (card != null)
                {
                    card.BackColor = nurseCardColors[i];
                    card.FineBorder = true;
                    card.Invalidate();
                }
            }

            // Recalculate all three columns when the dashboard resizes.
            nurseStats.SizeChanged += (sender, args) =>
            {
                nurseStats.PerformLayout();

                foreach (Control card in nurseStats.Controls)
                {
                    card.Visible = true;
                    card.PerformLayout();
                }
            };

            // ==========================================
            // PATIENT QUEUE SECTION
            // ==========================================

            var queueSection = Surface(Color.White);

            queueSection.Name = "nurseQueueSection";
            queueSection.Dock = DockStyle.Top;
            queueSection.Height = 270;
            queueSection.Padding = new Padding(16);
            queueSection.Margin = new Padding(7);

            var queueTitle = Caption(
                NurseText("Patient Queue / Today's Visits"),
                14,
                ink,
                true);

            queueTitle.Dock = DockStyle.Top;
            queueTitle.Height = 34;

            queueTitle.TextAlign = isArabic
                ? ContentAlignment.MiddleRight
                : ContentAlignment.MiddleLeft;

            queueTitle.RightToLeft = isArabic
                ? RightToLeft.Yes
                : RightToLeft.No;

            // ==========================================
            // PATIENT QUEUE GRID
            // ==========================================

            dgvNursePatientQueue = new DataGridView
            {
                Name = "dgvNursePatientQueue",
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle =
                    DataGridViewCellBorderStyle.SingleHorizontal,
                EnableHeadersVisualStyles = false,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new Font("Segoe UI", 9.5F),
                RowTemplate = { Height = 38 },
                RightToLeft = isArabic
                    ? RightToLeft.Yes
                    : RightToLeft.No
            };

            dgvNursePatientQueue.ColumnHeadersHeight = 38;

            dgvNursePatientQueue.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvNursePatientQueue.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(13, 91, 157),
                    ForeColor = Color.White,
                    SelectionBackColor = Color.FromArgb(13, 91, 157),
                    SelectionForeColor = Color.White,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Alignment = isArabic
                        ? DataGridViewContentAlignment.MiddleRight
                        : DataGridViewContentAlignment.MiddleLeft
                };

            dgvNursePatientQueue.DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(229, 240, 253),
                    ForeColor = ink,
                    Font = new Font("Segoe UI", 9.5F),
                    SelectionBackColor = Color.FromArgb(205, 226, 250),
                    SelectionForeColor = ink,
                    Padding = new Padding(6, 0, 6, 0),
                    Alignment = isArabic
                        ? DataGridViewContentAlignment.MiddleRight
                        : DataGridViewContentAlignment.MiddleLeft
                };

            dgvNursePatientQueue.AlternatingRowsDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.White,
                    ForeColor = ink,
                    SelectionBackColor = Color.FromArgb(205, 226, 250),
                    SelectionForeColor = ink,
                    Padding = new Padding(6, 0, 6, 0),
                    Alignment = isArabic
                        ? DataGridViewContentAlignment.MiddleRight
                        : DataGridViewContentAlignment.MiddleLeft
                };

            dgvNursePatientQueue.Columns.Clear();

            dgvNursePatientQueue.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Patient",
                    HeaderText = NurseText("Patient"),
                    FillWeight = 30
                });

            dgvNursePatientQueue.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "VisitType",
                    HeaderText = NurseText("Visit Type"),
                    FillWeight = 25
                });

            dgvNursePatientQueue.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "DateTime",
                    HeaderText = NurseText("Date & Time"),
                    FillWeight = 25
                });

            dgvNursePatientQueue.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Status",
                    HeaderText = NurseText("Status"),
                    FillWeight = 20
                });

            // ==========================================
            // EMPTY QUEUE MESSAGE
            // ==========================================

            lblNurseQueueNote = new Label
            {
                Dock = DockStyle.Fill,
                Text = NurseText(
                    "Open Nurse Station to view the live patient queue and record vitals."),
                ForeColor = Color.FromArgb(105, 121, 143),
                Font = new Font("Segoe UI", 10F),
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(24),
                RightToLeft = isArabic
                    ? RightToLeft.Yes
                    : RightToLeft.No
            };

            queueSection.Controls.Add(dgvNursePatientQueue);
            queueSection.Controls.Add(lblNurseQueueNote);
            queueSection.Controls.Add(queueTitle);

            // ==========================================
            // ADD SECTIONS TO DASHBOARD
            // ==========================================

            // Remove old Nurse dashboard sections if rebuilding.
            for (int i = modernDashboard.Controls.Count - 1; i >= 0; i--)
            {
                Control control = modernDashboard.Controls[i];

                if (control.Name == "nurseStats" ||
                    control.Name == "nurseQueueSection")
                {
                    modernDashboard.Controls.Remove(control);
                    control.Dispose();
                }
            }

            // Add queue first and summary cards afterward.
            modernDashboard.Controls.Add(queueSection);
            modernDashboard.Controls.Add(nurseStats);

            //nurseStats.PerformLayout();

            // Refresh the dashboard values.
            UpdateNurseDashboardData();
        }

        private void BuildCashierDashboardRows()
        {
            var cashierStats = Row(142, 25, 25, 25, 25);
            cashierStats.Name = "cashierStats";

            AddStat(
                cashierStats,
                0,
                TranslateDoctorDashboardText("Today's Collection"),
                Color.FromArgb(17, 123, 234),
                out Label lblCollection);

            AddStat(
                cashierStats,
                1,
                TranslateDoctorDashboardText("Pending Payments"),
                Color.FromArgb(100, 76, 210),
                out Label lblPendingPayments);

            AddStat(
                cashierStats,
                2,
                TranslateDoctorDashboardText("Total Transactions"),
                Color.FromArgb(0, 145, 110),
                out Label lblTransactions);

            AddStat(
                cashierStats,
                3,
                TranslateDoctorDashboardText("Outstanding Balance"),
                Color.FromArgb(220, 120, 25),
                out Label lblOutstanding);

            Color[] cardColors =
            {
        Color.FromArgb(231, 242, 255),
        Color.FromArgb(243, 238, 255),
        Color.FromArgb(229, 247, 242),
        Color.FromArgb(255, 242, 226)
    };

            for (int i = 0;
                 i < cashierStats.Controls.Count && i < cardColors.Length;
                 i++)
            {
                var card = cashierStats.Controls[i] as BufferedPanel;

                if (card != null)
                {
                    card.BackColor = cardColors[i];
                    card.FineBorder = true;
                    card.Invalidate();
                }
            }

            cashierStats.SizeChanged += (sender, args) =>
            {
                cashierStats.PerformLayout();

                foreach (Control card in cashierStats.Controls)
                {
                    card.Visible = true;
                    card.PerformLayout();
                }
            };

            modernDashboard.Controls.Add(cashierStats);
        }

        private void UpdateNurseDashboardData()
        {
            try
            {
                DateTime today = DateTime.Today;

                // 1. Today's distinct patients.
                DataTable appointments = clsAppointment.GetAllAppointments();

                int todayPatients = 0;

                if (appointments != null &&
                    appointments.Columns.Contains("AppointmentDate") &&
                    appointments.Columns.Contains("PatientID"))
                {
                    todayPatients = appointments.AsEnumerable()
                        .Where(row =>
                            row["AppointmentDate"] != DBNull.Value &&
                            Convert.ToDateTime(row["AppointmentDate"]).Date == today &&
                            row["PatientID"] != DBNull.Value)
                        .Select(row => Convert.ToInt32(row["PatientID"]))
                        .Distinct()
                        .Count();
                }

                // 2. Get existing visits.
                DataTable visits = clsVisit.GetAllVisits();

                int activeVisitCount = 0;

                var activeStatuses = new HashSet<string>(
                    StringComparer.OrdinalIgnoreCase)
        {
            "INQUEUE",
            "WAITINGFORVITALS",
            "READYFORDOCTOR",
            "PROGRESS",
            "INPROGRESS"
        };

                DataRow[] todayVisits = new DataRow[0];

                if (visits != null &&
                    visits.Columns.Contains("VisitDate"))
                {
                    todayVisits = visits.AsEnumerable()
                        .Where(row =>
                            row["VisitDate"] != DBNull.Value &&
                            Convert.ToDateTime(row["VisitDate"]).Date == today)
                        .ToArray();

                    if (visits.Columns.Contains("StatusText"))
                    {
                        activeVisitCount = todayVisits
                            .Where(row =>
                            {
                                if (row["StatusText"] == DBNull.Value)
                                    return false;

                                string status = Convert
                                    .ToString(row["StatusText"]);

                                // Treat spaces, underscores and hyphens equally.
                                status = new string(
                                    status.Where(char.IsLetterOrDigit)
                                          .ToArray());

                                return activeStatuses.Contains(status);
                            })
                            .Select(row =>
                                visits.Columns.Contains("VisitID") &&
                                row["VisitID"] != DBNull.Value
                                    ? Convert.ToString(row["VisitID"])
                                    : null)
                            .Where(id => !string.IsNullOrEmpty(id))
                            .Distinct()
                            .Count();
                    }
                }

                // 3. Existing pending-vitals method.
                DataTable pendingVitals =
                    clsVital.GetPatientsWaitingForVitals();

                int pendingVitalsCount = pendingVitals == null
                    ? 0
                    : pendingVitals.Rows.Count;

                // 4. Update summary cards.
                if (lblNurseTodayPatients != null)
                    lblNurseTodayPatients.Text =
                        todayPatients.ToString("N0");

                if (lblNurseActiveVisits != null)
                    lblNurseActiveVisits.Text =
                        activeVisitCount.ToString("N0");

                if (lblNursePendingVitals != null)
                    lblNursePendingVitals.Text =
                        pendingVitalsCount.ToString("N0");

                // 5. Populate today's visit queue.
                if (dgvNursePatientQueue == null)
                    return;

                dgvNursePatientQueue.Rows.Clear();

                foreach (DataRow row in todayVisits)
                {
                    string patientName = "—";

                    if (visits.Columns.Contains("PatientName") &&
                        row["PatientName"] != DBNull.Value)
                    {
                        patientName = Convert.ToString(row["PatientName"]);
                    }

                    string visitType = "—";

                    if (appointments != null &&
                        visits.Columns.Contains("AppointmentID") &&
                        appointments.Columns.Contains("AppointmentID") &&
                        appointments.Columns.Contains("TypeName") &&
                        row["AppointmentID"] != DBNull.Value)
                    {
                        string appointmentID =
                            Convert.ToString(row["AppointmentID"]);

                        DataRow appointment = appointments.AsEnumerable()
                            .FirstOrDefault(a =>
                                a["AppointmentID"] != DBNull.Value &&
                                Convert.ToString(a["AppointmentID"]) == appointmentID);

                        if (appointment != null &&
                            appointment["TypeName"] != DBNull.Value)
                        {
                            visitType =
                                Convert.ToString(appointment["TypeName"]);
                        }
                    }

                    DateTime visitDate =
                        Convert.ToDateTime(row["VisitDate"]);

                    string status = "—";

                    if (visits.Columns.Contains("StatusText") &&
                        row["StatusText"] != DBNull.Value)
                    {
                        object statusValue = row["StatusText"];

                        if (int.TryParse(Convert.ToString(statusValue), out int statusID))
                        {
                            status = Enum.IsDefined(typeof(enAppointmentStatus), statusID)
                                ? ((enAppointmentStatus)statusID).ToString()
                                : "Unknown";

                            switch (status)
                            {
                                case "InQueue":
                                    status = "In Queue";
                                    break;

                                case "Progress":
                                    status = "In Progress";
                                    break;

                                case "Waiting_For_Vitals":
                                    status = "Waiting for Vitals";
                                    break;

                                case "Ready_For_Doctor":
                                    status = "Ready for Doctor";
                                    break;

                                case "In_Billing":
                                    status = "In Billing";
                                    break;
                            }
                        }
                        else
                        {
                            status = Convert.ToString(statusValue);
                        }
                    }

                    status = NurseText(status);
                    dgvNursePatientQueue.Rows.Add(
                        patientName,
                        visitType,
                        visitDate.ToString("dd-MMM-yyyy hh:mm tt"),
                        NurseText(status));
                }

                if (lblNurseQueueNote != null)
                {
                    lblNurseQueueNote.Text =
                        NurseText("No visits found for today.");

                    lblNurseQueueNote.Visible =
                        dgvNursePatientQueue.Rows.Count == 0;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(
                    "Nurse Dashboard Loading Error: " + ex);

                if (lblNurseTodayPatients != null)
                    lblNurseTodayPatients.Text = "—";

                if (lblNurseActiveVisits != null)
                    lblNurseActiveVisits.Text = "—";

                if (lblNursePendingVitals != null)
                    lblNursePendingVitals.Text = "—";

                if (lblNurseQueueNote != null)
                {
                    lblNurseQueueNote.Text =
                        NurseText("Unable to load today's visits.");

                    lblNurseQueueNote.Visible = true;
                }
            }
        }

        private string NurseText(string text)
        {
            if (!isArabic) return text;
            switch (text)
            {
                case "No visits found for today.":
                    return "لا توجد زيارات لهذا اليوم.";

                case "Unable to load today's visits.":
                    return "تعذر تحميل زيارات اليوم.";
                case "Today's Patients": return "مرضى اليوم";
                case "Active Visits": return "الزيارات النشطة";
                case "Pending Vitals": return "العلامات الحيوية المعلقة";
                case "Lab Requests": return "طلبات المختبر";
                case "X-Ray Requests": return "طلبات الأشعة";
                case "Patient Queue / Today's Visits": return "قائمة انتظار المرضى / زيارات اليوم";
                case "Patient": return "المريض";
                case "Visit Type": return "نوع الزيارة";
                case "Date & Time": return "التاريخ والوقت";
                case "Status": return "الحالة";
                case "Open Nurse Station to view the live patient queue and record vitals.": return "افتح محطة التمريض لعرض قائمة المرضى المباشرة وتسجيل العلامات الحيوية.";
                case "Next Patient": return "المريض التالي";
                case "Live patient details are available in Nurse Station.": return "تفاصيل المريض المباشرة متاحة في محطة التمريض.";
                case "Open Vitals": return "فتح العلامات الحيوية";
                case "Nurse Workspace": return "مساحة عمل التمريض";
                case "Record Vitals": return "تسجيل العلامات الحيوية";
                case "Patient Visits": return "زيارات المرضى";
                case "Patient List": return "قائمة المرضى";
                case "Patient History": return "السجل الطبي للمريض";
                case "Welcome Back": return "مرحباً بعودتك";
                case "Nurse": return "الممرض";
                default: return text;
            }
        }

        private string TranslateDoctorDashboardText(string text)
        {
            if (!isArabic) return text;

            switch (text)
            {
                case "Welcome Back": return "مرحباً بعودتك";
                case "Doctor": return "الطبيب";
                case "Here's what's happening in your clinic today.": return "إليك ما يحدث في عيادتك اليوم.";
                case "My Patients": return "مرضاي";
                case "Today's Appointments": return "مواعيد اليوم";
                case "Active Visits": return "الزيارات النشطة";
                case "Upcoming Appointments": return "المواعيد القادمة";
                case "Patient": return "المريض";
                case "Date & Time": return "التاريخ والوقت";
                case "Status": return "الحالة";
                case "No upcoming appointments": return "لا توجد مواعيد قادمة";
                case "New Appointment": return "موعد جديد";
                case "Find Patient": return "البحث عن مريض";
                case "Doctor Station": return "محطة الطبيب";
                case "Quick Actions": return "إجراءات سريعة";
                default: return text;
            }
        }

        private void UpdateDashboardWelcome()
        {
            if (modernGreeting == null || clsGlobal.CurrentUser == null)
                return;

            string personName = clsGlobal.CurrentUser.PersonInfo == null
                ? string.Empty
                : clsGlobal.CurrentUser.PersonInfo.Name;

            string roleTitle = string.Empty;

            if (CanAccessMenu(UserRole.Doctor))
            {
                roleTitle = isArabic ? "د." : "Dr.";
            }
            else if (CanAccessMenu(UserRole.Nurse))
            {
                roleTitle = isArabic ? "الممرضة" : "Nurse";
            }
            else if (CanAccessMenu(UserRole.Admin))
            {
                roleTitle = isArabic ? "مدير النظام" : "Admin";
            }
            else if (CanAccessMenu(UserRole.Receptionist))
            {
                roleTitle = isArabic ? "موظف الاستقبال" : "Receptionist";
            }
            else if (CanAccessMenu(UserRole.Cashier))
            {
                roleTitle = isArabic ? "أمين الصندوق" : "Cashier";
            }
            else if (CanAccessMenu(UserRole.Pharmacist))
            {
                roleTitle = isArabic ? "الصيدلي" : "Pharmacist";
            }

            string greeting = isArabic
                ? "مرحباً بعودتك"
                : "Welcome Back";

            string displayName = string.IsNullOrWhiteSpace(personName)
                ? roleTitle
                : roleTitle + " " + personName;

            modernGreeting.Text = greeting + ", " + displayName;

            modernGreeting.RightToLeft = isArabic
                ? RightToLeft.Yes
                : RightToLeft.No;

            modernGreeting.TextAlign = isArabic
                ? ContentAlignment.MiddleRight
                : ContentAlignment.MiddleLeft;
        }
        private string GetDashboardRoleTitle(string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
                return string.Empty;

            switch (roleName.Trim().ToLowerInvariant())
            {
                case "admin":
                case "administrator":
                    return isArabic ? "مدير النظام" : "Admin";

                case "doctor":
                    return isArabic ? "د." : "Dr.";

                case "nurse":
                    return isArabic ? "الممرض" : "Nurse";

                case "receptionist":
                    return isArabic ? "موظف الاستقبال" : "Receptionist";

                case "cashier":
                    return isArabic ? "أمين الصندوق" : "Cashier";

                case "pharmacist":
                    return isArabic ? "الصيدلي" : "Pharmacist";

                default:
                    return roleName;
            }
        }

        private Control BuildDoctorUpcomingAppointments()
        {
            var section = Surface(Color.White);
            section.Dock = DockStyle.Top;
            section.Height = 260;
            section.Padding = new Padding(18);
            section.Margin = new Padding(0, 12, 0, 12);

            var heading = Caption("▦  " + TranslateDoctorDashboardText("Upcoming Appointments"), 15, ink, true);
            heading.Dock = DockStyle.Top;
            heading.Height = 34;
            heading.TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;

            dgvDoctorUpcomingAppointments = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false,
                RowHeadersVisible = false,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal,
                EnableHeadersVisualStyles = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                Font = new Font("Segoe UI", 9.5F),
                RowTemplate = { Height = 36 }
            };
            dgvDoctorUpcomingAppointments.ColumnHeadersHeight = 42;
            dgvDoctorUpcomingAppointments.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(13, 91, 157),
                ForeColor = Color.White,
                SelectionBackColor = Color.FromArgb(13, 91, 157),
                SelectionForeColor = Color.White,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Alignment = isArabic ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 10, 0)
            };
            dgvDoctorUpcomingAppointments.DefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.FromArgb(229, 240, 253),
                ForeColor = ink,
                SelectionBackColor = Color.FromArgb(205, 226, 250),
                SelectionForeColor = ink,
                Padding = new Padding(10, 0, 10, 0)
            };
            dgvDoctorUpcomingAppointments.AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
            {
                BackColor = Color.White,
                ForeColor = ink,
                SelectionBackColor = Color.FromArgb(205, 226, 250),
                SelectionForeColor = ink,
                Padding = new Padding(10, 0, 10, 0)
            };
            dgvDoctorUpcomingAppointments.Columns.Add(new DataGridViewTextBoxColumn { Name = "PatientName", HeaderText = TranslateDoctorDashboardText("Patient"), DataPropertyName = "PatientName", FillWeight = 40 });
            dgvDoctorUpcomingAppointments.Columns.Add(new DataGridViewTextBoxColumn { Name = "AppointmentDate", HeaderText = TranslateDoctorDashboardText("Date & Time"), DataPropertyName = "AppointmentDate", FillWeight = 35, DefaultCellStyle = new DataGridViewCellStyle { Format = "dd MMM yyyy, hh:mm tt" } });
            dgvDoctorUpcomingAppointments.Columns.Add(new DataGridViewTextBoxColumn { Name = "AppointmentStatus", HeaderText = TranslateDoctorDashboardText("Status"), DataPropertyName = "AppointmentStatus", FillWeight = 25 });

            section.Controls.Add(dgvDoctorUpcomingAppointments);
            section.Controls.Add(heading);
            RefreshDoctorUpcomingAppointments();
            return section;
        }

        private void RefreshDoctorUpcomingAppointments()
        {
            if (dgvDoctorUpcomingAppointments == null || dgvDoctorUpcomingAppointments.IsDisposed || clsGlobal.CurrentUser == null) return;

            try
            {
                int doctorID = clsDoctor.GetDoctorIDByPersonID(clsGlobal.CurrentUser.PersonID);
                DataTable source = doctorID > 0 ? clsAppointment.GetAppointmentsByDoctorID(doctorID) : new DataTable();

                DataTable display = new DataTable();
                display.Columns.Add("PatientName", typeof(string));
                display.Columns.Add("AppointmentDate", typeof(DateTime));
                display.Columns.Add("AppointmentStatus", typeof(string));

                var upcoming = new List<DataRow>();
                DateTime now = DateTime.Now;
                foreach (DataRow row in source.Rows)
                {
                    if (row["AppointmentDate"] == DBNull.Value) continue;
                    DateTime appointmentDate = Convert.ToDateTime(row["AppointmentDate"]);
                    string status = Convert.ToString(row["AppointmentStatusText"]);
                    if (appointmentDate < now ||
                        string.Equals(status, "Cancelled", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(status, "Completed", StringComparison.OrdinalIgnoreCase)) continue;
                    upcoming.Add(row);
                }

                foreach (DataRow row in upcoming.OrderBy(r => Convert.ToDateTime(r["AppointmentDate"])).Take(5))
                {
                    string status = Convert.ToString(row["AppointmentStatusText"]);
                    display.Rows.Add(Convert.ToString(row["PatientName"]),
                        Convert.ToDateTime(row["AppointmentDate"]),
                        isArabic ? TranslationClass.Translate(status, true) : status);
                }

                dgvDoctorUpcomingAppointments.DataSource = null;
                dgvDoctorUpcomingAppointments.DataSource = display;
                dgvDoctorUpcomingAppointments.RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Doctor Upcoming Appointments Error: " + ex.Message);
            }
        }

        private void UpdateDoctorDashboardStats()
        {
            if (dashboardStats == null)
                return;

            if (lblDoctorMyPatients != null)
                lblDoctorMyPatients.Text = dashboardStats.MyPatients.ToString("N0");

            if (lblDoctorTodayAppointments != null)
                lblDoctorTodayAppointments.Text =
                    dashboardStats.DoctorTodayAppointments.ToString("N0");

            if (lblDoctorActiveVisits != null)
                lblDoctorActiveVisits.Text =
                    dashboardStats.DoctorActiveVisits.ToString("N0");

            if (modernDashboard != null)
                modernDashboard.Invalidate(true);
        }
    }
}
