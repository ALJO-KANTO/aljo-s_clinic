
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
        private readonly Color navy = Color.FromArgb(13, 33, 60);
        private readonly Color ink = Color.FromArgb(25, 42, 62);
        private readonly Color blue = Color.FromArgb(32, 91, 185);
        private readonly Color canvas = Color.FromArgb(245, 247, 250);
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
                case "Dashboard":
                    return "⌂";

                case "Patient Management":
                case "Patients":
                case "People":
                case "Users":
                case "Doctors":
                    return "♙";

                case "HR":
                    return "♟";

                case "Administration":
                    return "⚙";

                case "Clinic Services":
                    return "✚";

                case "Pharmacy":
                case "Medicines":
                case "Prescriptions":
                case "Prescription Dispensing":
                    return "⚕";

                case "Billing & Payments":
                case "Accounts":
                case "Invoices":
                    return "▤";

                case "Vendors":
                    return "▣";

                case "Inventory":
                    return "▦";

                case "Reports":
                    return "▥";

                case "Appointments":
                case "Appointment Types":
                    return "▣";

                case "Doctor Station":
                case "Nurse Station":
                case "Visits":
                    return "✚";

                case "Laboratory":
                case "Direct Lab Request":
                    return "◇";

                default:
                    return "•";
            }
        }

        // Shared GDI+ geometry. The rectangle origin is intentionally preserved.
        private static GraphicsPath CardPath(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int w = Math.Max(1, r.Width - 1), h = Math.Max(1, r.Height - 1);
            int d = Math.Max(0, Math.Min(radius * 2, Math.Min(w, h)));
            if (d < 2) { path.AddRectangle(new Rectangle(r.X, r.Y, w, h)); return path; }
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.X + w - d, r.Y, d, d, 270, 90);
            path.AddArc(r.X + w - d, r.Y + h - d, d, d, 0, 90);
            path.AddArc(r.X, r.Y + h - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        private static Color Mix(Color a, Color b, float amount)
        {
            return Color.FromArgb((int)(a.R + (b.R - a.R) * amount),
                (int)(a.G + (b.G - a.G) * amount),
                (int)(a.B + (b.B - a.B) * amount));
        }

        // Use one continuous, almost-flat navy surface across the entire navigation.
        private static void PaintSidebarSurface(Graphics g, Control control)
        {
            int offsetY = 0;
            Control root = control;
            while (root != null && !(root is BufferedPanel && ((BufferedPanel)root).SidebarSurface))
            { offsetY += root.Top; root = root.Parent; }
            int height = Math.Max(1, root == null ? control.Height : root.Height);
            using (var b = new LinearGradientBrush(new Rectangle(0, -offsetY, Math.Max(1, control.Width), height),
              Color.FromArgb(16, 34, 57),
              Color.FromArgb(39, 100, 148),
                LinearGradientMode.Vertical))
                g.FillRectangle(b, control.ClientRectangle);
        }

        // One restrained contact shadow, used on the banner only.
        private static void DrawSoftShadow(Graphics g, Rectangle face, int radius)
        {
            Rectangle shadow = face; shadow.Offset(0, 2);
            using (var p = CardPath(shadow, radius))
            using (var b = new SolidBrush(Color.FromArgb(10, 25, 43, 62))) g.FillPath(b, p);
        }

        // Decorative ECG line, not a patient measurement. No clip-art, glow or bevel.
        private static void PaintMedicalArtwork(Graphics g, Rectangle area)
        {
            if (area.Width < 80 || area.Height < 50) return;
            var state = g.Save();
            try
            {
                g.SetClip(area, CombineMode.Intersect);
                g.TranslateTransform(area.X + area.Width * .5f, area.Y + area.Height * .5f);
                float scale = Math.Min(area.Width / 270f, area.Height / 120f);
                g.ScaleTransform(scale, scale);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using (var grid = new Pen(Color.FromArgb(18, Color.White), 1f))
                {
                    for (int x = -120; x <= 120; x += 20) g.DrawLine(grid, x, -45, x, 45);
                    for (int y = -40; y <= 40; y += 20) g.DrawLine(grid, -120, y, 120, y);
                }
                using (var line = new Pen(Color.FromArgb(135, 194, 225, 249), 2.2f))
                {
                    line.StartCap = line.EndCap = LineCap.Round; line.LineJoin = LineJoin.Round;
                    g.DrawLines(line, new[] { new Point(-120, 8), new Point(-83, 8), new Point(-68, -7),
                        new Point(-53, 8), new Point(-29, 8), new Point(-14, 27), new Point(2, -39),
                        new Point(16, 31), new Point(29, 8), new Point(55, 8), new Point(72, -5),
                        new Point(87, 8), new Point(120, 8) });
                }
            }
            finally { g.Restore(state); }
        }

        private Panel IconTile(int kind, Color accent)
        {
            var tile = new Panel { BackColor = Color.Transparent, Margin = Padding.Empty };
            tile.Paint += (sender, e) => {
                var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
                if (tile.Width < 8 || tile.Height < 8) return;
                var state = g.Save();
                float scale = Math.Min(1f, Math.Min(tile.Width, tile.Height) / 44f);
                g.TranslateTransform((tile.Width - 44 * scale) / 2f, (tile.Height - 44 * scale) / 2f);
                g.ScaleTransform(scale, scale);
                int x = 2, y = 2;
                using (var b = new SolidBrush(Mix(Color.White, accent, .09f)))
                using (var p = CardPath(new Rectangle(x, y, 40, 40), 12)) g.FillPath(b, p);
                using (var pen = new Pen(accent, 1.8F))
                {
                    pen.StartCap = pen.EndCap = LineCap.Round; pen.LineJoin = LineJoin.Round;
                    g.TranslateTransform(x + 8, y + 8);
                    if (kind == 0) { g.DrawEllipse(pen, 8, 2, 8, 8); g.DrawArc(pen, 3, 12, 18, 13, 180, 180); }
                    else if (kind == 1) { g.DrawRectangle(pen, 3, 5, 18, 16); g.DrawLine(pen, 3, 10, 21, 10); g.DrawLine(pen, 8, 2, 8, 7); g.DrawLine(pen, 16, 2, 16, 7); }
                    else if (kind == 2) { g.DrawRectangle(pen, 2, 5, 20, 14); g.DrawEllipse(pen, 9, 8, 6, 8); }
                    else { g.DrawLines(pen, new Point[] { new Point(1, 12), new Point(6, 12), new Point(10, 4), new Point(14, 20), new Point(18, 12), new Point(23, 12) }); }
                    g.Restore(state);
                }
            }; return tile;
        }
        private sealed class BufferedPanel : Panel
        {
            public int CornerRadius { get; set; }
            public bool FineBorder { get; set; }
            public bool SidebarSurface { get; set; }
            public bool Hero { get; set; }
            public bool Flyout { get; set; }
            public bool ArtworkRtl { get; set; }
            public Color Accent { get; set; }
            public bool Hovered { get; set; }
            public BufferedPanel()
            {
                DoubleBuffered = true; ResizeRedraw = true; BorderStyle = BorderStyle.None;
                SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.SupportsTransparentBackColor, true);
            }
            protected override void OnSizeChanged(EventArgs e)
            {
                base.OnSizeChanged(e);

                // Apply the region only to the sidebar. Child panels and dashboard
                // cards retain their original rendering and layout.
                if (SidebarSurface && CornerRadius > 0 && Width > 2 && Height > 2)
                {
                    using (var outline = CardPath(ClientRectangle, CornerRadius))
                        Region = new Region(outline);
                }
            }

            protected override void OnPaintBackground(PaintEventArgs e)
            {
                var g = e.Graphics;
                if (SidebarSurface && Width > 0 && Height > 0)
                {
                    var sidebarState = g.Save();
                    try
                    {
                        g.SmoothingMode = SmoothingMode.AntiAlias;
                        PaintSidebarSurface(g, this);

                        // A restrained inner hairline defines the floating edge.
                      
                    }
                    finally { g.Restore(sidebarState); }
                    return;
                }
                if (CornerRadius <= 0 || Parent == null || Width < 8 || Height < 8)
                { base.OnPaintBackground(e); return; }

                // Flyouts overlap other windows: never render a fake parent-colour rectangle.
                // A real WinForms Region clips their exterior corners instead.
                if (!Flyout)
                {
                    var bg = g.Save();
                    try
                    {
                        g.TranslateTransform(-Left, -Top);
                        using (var pe = new PaintEventArgs(g, new Rectangle(Left, Top, Width, Height)))
                            InvokePaintBackground(Parent, pe);
                    }
                    finally { g.Restore(bg); }
                }

                var state = g.Save();
                try
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    var face = Flyout ? ClientRectangle : new Rectangle(0, 0, Width, Height - (Hero ? 2 : 0));
                    if (Hero) DrawSoftShadow(g, face, CornerRadius);
                    using (var path = CardPath(face, CornerRadius))
                    {
                        var clip = g.Save();
                        g.SetClip(path, CombineMode.Intersect);
                        if (Hero)
                        {
                            using (var b = new LinearGradientBrush(face, Color.FromArgb(24, 52, 87),
                                Color.FromArgb(38, 76, 115), 0f)) g.FillRectangle(b, face);
                            int artWidth = Math.Min(280, face.Width / 3);
                            if (face.Width >= 420)
                                PaintMedicalArtwork(g, new Rectangle(ArtworkRtl ? 12 : face.Right - artWidth - 16, face.Top, artWidth, face.Height));
                        }
                        else
                        {
                            Color fill = Hovered && !Accent.IsEmpty ? Mix(Color.White, Accent, .022f) : BackColor;
                            using (var b = new SolidBrush(fill)) g.FillRectangle(b, face);
                        }
                        g.Restore(clip);
                        if (FineBorder || Flyout)
                            using (var p = new Pen(Hovered && !Accent.IsEmpty ? Color.FromArgb(178, 200, 227) : Color.FromArgb(221, 227, 235)))
                                g.DrawPath(p, path);
                    }
                }
                finally { g.Restore(state); }
            }
        }

        private sealed class PremiumBrandLabel : Label
        {
            public PremiumBrandLabel()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            }
            protected override void OnPaint(PaintEventArgs e)
            {
                if (Width < 40 || Height < 40)
                {
                    base.OnPaint(e);
                    return;
                }

                var g = e.Graphics;
                var state = g.Save();

                try
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;

                    bool rtl = RightToLeft == RightToLeft.Yes;

                    int x = rtl ? Width - 50 : 9;
                    int y = (Height - 39) / 2 - 3;

                    var r = new Rectangle(x, y, 39, 39);

                    using (var path = CardPath(r, 12))
                    using (var brush = new SolidBrush(Color.FromArgb(45, 111, 185)))
                    {
                        g.FillPath(brush, path);
                    }

                    using (var pen = new Pen(Color.White, 4.5f))
                    {
                        pen.StartCap = pen.EndCap = LineCap.Round;
                        g.DrawLine(pen, x + 11, y + 19, x + 28, y + 19);
                        g.DrawLine(pen, x + 19, y + 11, x + 19, y + 28);
                    }

                    string title = (Text ?? "").Replace("✚", "").Trim();

                    var rect = new Rectangle(
                        rtl ? 5 : 57,
                        5,
                        Math.Max(1, Width - 63),
                        Height - 15
                    );

                    TextRenderer.DrawText(
                        g,
                        title,
                        Font,
                        rect,
                        Color.White,
                        TextFormatFlags.WordBreak |
                        TextFormatFlags.VerticalCenter |
                        TextFormatFlags.NoPrefix |
                        TextFormatFlags.PreserveGraphicsClipping |
                        (rtl
                            ? TextFormatFlags.RightToLeft | TextFormatFlags.Right
                            : TextFormatFlags.Left)
                    );

                    using (var p = new Pen(Color.FromArgb(46, 156, 192, 232)))
                    {
                        g.DrawLine(p, 10, Height - 2, Width - 10, Height - 2);
                    }
                }
                finally
                {
                    g.Restore(state);
                }
            }
        }

        private sealed class BufferedFlow : FlowLayoutPanel
        {
            public bool SidebarSurface { get; set; }
            public BufferedFlow() { DoubleBuffered = true; ResizeRedraw = true; }
            protected override void OnPaintBackground(PaintEventArgs e)
            {
                if (SidebarSurface && Width > 0 && Height > 0) PaintSidebarSurface(e.Graphics, this);
                else base.OnPaintBackground(e);
            }
        }

        private sealed class SmoothButton : Button
        {
            public int Radius = 10;
            public Color Outline = Color.Transparent;
            public Color Accent = Color.Empty;
            public string ActionGlyph;
            public bool Quiet;
            public bool ShowChevron;
            private bool over, down;
            public SmoothButton()
            {
                SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                    ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                    ControlStyles.SupportsTransparentBackColor, true);
                SetStyle(ControlStyles.Opaque, false);
            }
            protected override void OnPaintBackground(PaintEventArgs e)
            {
                if (Parent == null) { base.OnPaintBackground(e); return; }
                var g = e.Graphics;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit; 
                var state = g.Save();
                try
                {
                    g.TranslateTransform(-Left, -Top);
                    using (var pe = new PaintEventArgs(g, new Rectangle(Left, Top, Width, Height)))
                        InvokePaintBackground(Parent, pe);
                }
                finally { g.Restore(state); }
            }
            protected override void OnMouseEnter(EventArgs e) { over = true; base.OnMouseEnter(e); Invalidate(); }
            protected override void OnMouseLeave(EventArgs e) { over = down = false; base.OnMouseLeave(e); Invalidate(); }
            protected override void OnMouseDown(MouseEventArgs e) { down = true; base.OnMouseDown(e); Invalidate(); }
            protected override void OnMouseUp(MouseEventArgs e) { down = false; base.OnMouseUp(e); Invalidate(); }
            protected override void OnPaint(PaintEventArgs e)
            {
                var g = e.Graphics;
                if (Width < 8 || Height < 8) return;
                var state = g.Save();
                try
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    var face = new Rectangle(0, 0, Width, Height);
                    Color fill = down ? FlatAppearance.MouseDownBackColor : over ? FlatAppearance.MouseOverBackColor : BackColor;
                    if (fill.IsEmpty) fill = BackColor;
                    if (!Enabled) fill = Color.FromArgb(238, 241, 245);
                    using (var path = CardPath(face, Radius))
                    using (var brush = new SolidBrush(fill))
                    {
                        if (!Quiet || over || down) g.FillPath(brush, path);
                        if (Outline != Color.Transparent && !Quiet)
                            using (var pen = new Pen(over && !Accent.IsEmpty ? Accent : Outline)) g.DrawPath(pen, path);
                    }
                    bool rtl = RightToLeft == RightToLeft.Yes;
                    int inset = 10;
                    if (!string.IsNullOrEmpty(ActionGlyph) && Width >= 115)
                    {
                        int x = rtl ? Width - 35 : 10, y = (Height - 25) / 2;
                        Color ac = Accent.IsEmpty ? Color.FromArgb(36, 94, 165) : Accent;

                        using (var f = new Font("Segoe UI Symbol", 13f))
                        {
                            TextRenderer.DrawText(
                                g,
                                ActionGlyph,
                                f,
                                new Rectangle(x, y, 25, 25),
                                ac,
                                TextFormatFlags.HorizontalCenter |
                                TextFormatFlags.VerticalCenter |
                                TextFormatFlags.NoPadding
                            );
                        }

                        inset = 38;
                    }
                    var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
                    if (rtl) flags |= TextFormatFlags.Right | TextFormatFlags.RightToLeft;
                    else flags |= (inset > 10 || TextAlign == ContentAlignment.MiddleLeft) ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter;
                    int trailing = ShowChevron && Width > 65 ? 23 : 8;
                    TextRenderer.DrawText(g, Text, Font, new Rectangle(rtl ? trailing : inset, 3,
                        Math.Max(1, Width - inset - trailing), Height - 6), Enabled ? ForeColor : Color.SlateGray, flags);
                    if (ShowChevron && Width > 65)
                    {
                        int cx = rtl ? 11 : Width - 12, cy = Height / 2, direction = rtl ? -1 : 1;
                        using (var p = new Pen(Color.FromArgb(107, 130, 157), 1.6f))
                        {
                            p.StartCap = p.EndCap = LineCap.Round;
                            g.DrawLines(p, new[] { new Point(cx - direction * 3, cy - 4), new Point(cx + direction, cy), new Point(cx - direction * 3, cy + 4) });
                        }
                    }
                    if (Focused && ShowFocusCues && Width > 16 && Height > 16)
                        ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(face, -5, -5));
                }
                finally { g.Restore(state); }
            }
        }

        private void Round(Control c, int radius = 12)
        {
            if (c is BufferedPanel panel)
            {
                panel.CornerRadius = 0;

                Action applyRoundedRegion = () =>
                {
                    if (panel.Width < 3 || panel.Height < 3)
                        return;

                    float d = Math.Min(radius * 2f,
                        Math.Min(panel.Width, panel.Height));

                    using (var path = new GraphicsPath())
                    {
                        path.AddArc(0, 0, d, d, 180, 90);
                        path.AddArc(panel.Width - d, 0, d, d, 270, 90);
                        path.AddArc(panel.Width - d, panel.Height - d, d, d, 0, 90);
                        path.AddArc(0, panel.Height - d, d, d, 90, 90);
                        path.CloseFigure();

                        Region oldRegion = panel.Region;
                        panel.Region = new Region(path);

                        if (oldRegion != null)
                            oldRegion.Dispose();
                    }
                };

                panel.Resize += (s, e) => applyRoundedRegion();
                applyRoundedRegion();
                panel.Invalidate();

                return;
            }

            // Keep your existing code for other controls below this point.
        }

        private void Section(string title)
        {
            var label = new Label
            {
                Text = isArabic ? title : title.ToUpper(),
                Tag = title,
                Height = 28,
                ForeColor = Color.FromArgb(205, 225, 245),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Padding = new Padding(12, 0, 0, 0),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent,
                Margin = new Padding(3, 8, 3, 2)
            };

            modernMenu.Controls.Add(label);
        }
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
                modernHeader = new BufferedPanel { BackColor = Color.White };
                modernHeader.Paint += (a, e) => { using (var p = new Pen(Color.FromArgb(221, 231, 242))) e.Graphics.DrawLine(p, 0, modernHeader.Height - 1, modernHeader.Width, modernHeader.Height - 1); };
                // Floating navigation surface with a real rounded WinForms window region.
                modernSidebar = new BufferedPanel
                {
                    BackColor = sidebarNavy,
                    SidebarSurface = true,
                    CornerRadius = 22
                };
                modernDashboard = new BufferedPanel { BackColor = canvas, AutoScroll = true, Padding = new Padding(16, 12, 16, 12) };
                Controls.Add(modernRoot);
                modernRoot.Controls.Add(modernDashboard);
                modernRoot.Controls.Add(modernSidebar);
                modernRoot.Controls.Add(modernHeader);
                modernRoot.BringToFront();
                modernUser = new Label { Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = ink, AutoSize = false };
                modernAccountRole = new Label { Font = new Font("Segoe UI", 9), ForeColor = Color.SlateGray, AutoSize = false };
                modernHeader.Controls.Add(modernUser);
                modernHeader.Controls.Add(modernAccountRole);
                dashboardHeading = Caption("Clinic Dashboard", 17, ink, true); dashboardHeading.Dock = DockStyle.None; modernHeader.Controls.Add(dashboardHeading);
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
                var brand = modernBrand = new PremiumBrandLabel { Dock = DockStyle.None, Height = 76, Text = "✚  Clinic Management", ForeColor = Color.White, Font = new Font("Segoe UI", 11, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter };
                Font = new Font("Segoe UI", 11F, FontStyle.Bold);
ForeColor = Color.White;
                modernMenu = new BufferedFlow { Dock = DockStyle.None, SidebarSurface = true, BackColor = sidebarNavy, FlowDirection = FlowDirection.TopDown, WrapContents = false, AutoScroll = true, Padding = new Padding(8, 8, 8, 8) };
                modernSidebar.Controls.Add(modernMenu);
                modernSidebar.Controls.Add(brand);
                brand.BackColor = Color.Transparent;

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

                int side = Math.Min(300, Math.Max(240, w / 4));
                side = Math.Min(side, Math.Max(1, w - 120));
                int sidebarGutter = Math.Max(0, Math.Min(10, Math.Min((side - 1) / 2, (h - 1) / 2)));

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

                // Equal gutters on all sides; mirrored automatically for Arabic.
                modernSidebar.SetBounds(
                    isArabic ? w - side + sidebarGutter : sidebarGutter,
                    sidebarGutter,
                    Math.Max(1, side - sidebarGutter * 2),
                    Math.Max(1, h - sidebarGutter * 2));

                int inner = Math.Max(1, modernSidebar.ClientSize.Width - 28);

                modernBrand.SetBounds(
                    14,
                    9,
                    inner,
                    62);

                modernMenu.SetBounds(
                    8,
                    78,
                    Math.Max(
                        1,
                        modernSidebar.ClientSize.Width - 16),
                    Math.Max(
                        1,
                        modernSidebar.ClientSize.Height - 90));

                modernBrand.RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No;
                modernBrand.Invalidate();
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
            menu.Padding = new Padding(6, 6, 6, 0);
            int count = Math.Max(1, menu.Controls.Count);
            int height = Math.Min(44, Math.Max(36, (menu.ClientSize.Height - 12 - count * 4) / count));
            int requiredHeight = menu.Controls.Cast<Control>().Sum(c => (c is Label ? 26 : height) + 4);
            int scrollReserve = requiredHeight + menu.Padding.Vertical > menu.ClientSize.Height ? SystemInformation.VerticalScrollBarWidth : 0;
            foreach (Control c in menu.Controls)
            {
                c.Margin = new Padding(0, 2, 0, 2);
                c.Size = new Size(Math.Max(1, menu.ClientSize.Width - menu.Padding.Horizontal - scrollReserve), c is Label ? 26 : height);
                if (c is Button b) b.Invalidate();
            }
            menu.ResumeLayout(true);
        }

        private Button NavButton(string caption, Action action)
        {
            var b = new Button
            {
                UseMnemonic = false,
                Text = NavGlyph(caption) + "    " + caption,
                Tag = caption,
                Height = 42,
                Width = 210,
                Margin = new Padding(3, 3, 3, 3),
                Padding = new Padding(10, 0, 8, 0),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(250, 252, 255),
                Font = new Font("Segoe UI", 10.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };

            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.Transparent;
            b.FlatAppearance.MouseDownBackColor = Color.Transparent;

            if (action != null)
                b.Click += (s, e) => action();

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
            hoverPanel = new BufferedPanel { BackColor = Color.White, Flyout = true, FineBorder = true, Padding = new Padding(6), AutoScroll = true };
            int width = Math.Min(260, Math.Max(120, modernRoot.ClientSize.Width - 12)), y = 7;
            foreach (string key in items)
            {
                if (!sidebarActions.TryGetValue(key, out Action action)) continue;
                var b = new SmoothButton
                {
                    Radius = 5,
                    Quiet = true,
                    RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No,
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
                b.SetBounds(7, y, width - 14, 35); y += 36;
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(215, 231, 250); b.Click += (a, e) => { CloseHover(); action(); };
                hoverPanel.Controls.Add(b);
            }
            if (y == 7) { CloseHover(); return; }
            Point p = modernRoot.PointToClient(head.PointToScreen(Point.Empty));
            int x = isArabic ? modernSidebar.Left - width + 2 : modernSidebar.Right - 2;
            int popupHeight = Math.Min(y + 7, Math.Max(24, modernRoot.ClientSize.Height - 8));
            hoverPanel.SetBounds(Math.Max(0, Math.Min(x, modernRoot.Width - width)),
                Math.Max(0, Math.Min(p.Y, modernRoot.Height - popupHeight)), width, popupHeight);
            modernRoot.Controls.Add(hoverPanel); Round(hoverPanel, 8);
            using (var shape = CardPath(hoverPanel.ClientRectangle, 8)) hoverPanel.Region = new Region(shape);
            hoverPanel.BringToFront();
            hoverTimer.Start();
        }
        private readonly Color sidebarNavy = Color.FromArgb(13, 33, 60);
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
            b.UseVisualStyleBackColor = false;
            b.FlatStyle = FlatStyle.Flat;
            b.FlatAppearance.BorderSize = 0;

            b.BackColor = active
                ? Color.FromArgb(43, 91, 143)
                : Color.Transparent;

            b.ForeColor = Color.FromArgb(225, 237, 250);

            b.FlatAppearance.MouseOverBackColor = Color.Transparent;
            b.FlatAppearance.MouseDownBackColor = Color.Transparent;

            b.TextAlign = ContentAlignment.MiddleLeft;
            b.Cursor = Cursors.Hand;

            Round(b, 9);

            b.Resize += (s, e) => Round(b, 9);

            b.MouseEnter += (s, e) =>
            {
                b.BackColor = Color.FromArgb(37, 76, 119);
                b.ForeColor = Color.White;
                b.Invalidate();
            };

            b.MouseLeave += (s, e) =>
            {
                b.BackColor = active
                    ? Color.FromArgb(43, 91, 143)
                    : Color.Transparent;

                b.ForeColor = Color.FromArgb(225, 237, 250);
                b.Invalidate();
            };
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
            ClinicalGroup("Patient Management", "Patients", "Appointments", "Visits");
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
            var p = new BufferedPanel { BackColor = color, FineBorder = color == Color.White, Margin = new Padding(6), Padding = new Padding(16, 11, 16, 13) };
            Round(p, 10);
            return p;
        }
        private Label Caption(string text, float size, Color color, bool bold)
        {
            return new Label { BackColor = Color.Transparent, UseMnemonic = false, Text = text, Tag = text, Dock = DockStyle.Top, Height = 34, ForeColor = color, Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular), TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft };
        }
        private void AddStat(TableLayoutPanel table, int col, string title, Color accent, out Label value)
        {
            var card = (BufferedPanel)Surface(Color.White);
            card.Accent = accent; card.ArtworkRtl = isArabic; card.Dock = DockStyle.Fill;
            var name = Caption(title, 11, Color.FromArgb(45, 55, 72), false);
            name.Dock = DockStyle.None; name.AutoEllipsis = true;
            var number = new Label
            {
                BackColor = Color.Transparent,
                Text = "—",
                ForeColor = ink,
                Font = new Font("Segoe UI Semibold", 27f),
                AutoEllipsis = true
            };
            value = number;
            // Cache fonts so frequent live-stat refreshes and resize events do not leak GDI handles.
            var numberFonts = new[] { number.Font, new Font("Segoe UI Semibold", 23f),
                new Font("Segoe UI Semibold", 19f), new Font("Segoe UI Semibold", 15f),
                new Font("Segoe UI Semibold", 12f) };
            Action fitNumber = () =>
            {
                if (number.Width < 5 || number.Height < 5 || number.IsDisposed) return;
                Font selected = numberFonts[numberFonts.Length - 1];
                foreach (Font candidate in numberFonts)
                {
                    Size measured = TextRenderer.MeasureText(number.Text, candidate, Size.Empty,
                        TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
                    if (measured.Width <= number.Width - 5 && measured.Height <= number.Height)
                    { selected = candidate; break; }
                }
                if (number.Font != selected) number.Font = selected;
            };
            number.TextChanged += (a, e) => fitNumber();
            number.SizeChanged += (a, e) => fitNumber();
            number.Disposed += (a, e) => { foreach (Font f in numberFonts) f.Dispose(); };
            var icon = IconTile(col, accent);
            card.Controls.AddRange(new Control[] { name, number, icon });
            Action arrange = () =>
            {
                int w = card.ClientSize.Width, h = card.ClientSize.Height;
                card.ArtworkRtl = isArabic;
                bool compact = w < 155;
                int iconWidth = compact ? 34 : 45;
                int x = 16, textWidth = Math.Max(1, w - 32);
                icon.SetBounds(isArabic ? 13 : Math.Max(0, w - 15 - iconWidth), 12, iconWidth, iconWidth);
                icon.Visible = w >= 155;
                name.SetBounds(isArabic && icon.Visible ? x + iconWidth + 5 : x, 13,
                    Math.Max(1, textWidth - (icon.Visible ? iconWidth + 5 : 0)), Math.Min(43, Math.Max(22, h / 3)));
                int numberY = Math.Max(name.Bottom + 2, h - 55);
                number.SetBounds(x, numberY, textWidth, Math.Max(1, Math.Min(44, h - numberY - 9)));
                name.TextAlign = number.TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
                card.Invalidate();
            };
            card.Resize += (a, e) => arrange();
            table.Controls.Add(card, col, 0); arrange();
        }

        private TableLayoutPanel Row(int height, params float[] widths)
        {
            var t = new TableLayoutPanel
            {
                BackColor = canvas,
                Dock = DockStyle.Top,
                Height = height,
                ColumnCount = widths.Length,
                RowCount = 1,
                Padding = new Padding(0, 3, 0, 3),
                RightToLeft = RightToLeft.No
            };
            foreach (float width in widths) t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
            t.RowStyles.Add(new RowStyle(SizeType.Percent, 100)); return t;
        }

        private void RoleCard(TableLayoutPanel row, int index, string title, Color color, Action click)
        {
            var card = (BufferedPanel)Surface(Color.White);
            card.Dock = DockStyle.Fill;
            var accents = new[] { blue, Color.FromArgb(0, 140, 115), Color.FromArgb(110, 85, 194), Color.FromArgb(199, 114, 39) };
            Color ac = accents[index];
            card.Accent = ac; card.ArtworkRtl = isArabic;
            var b = new SmoothButton
            {
                Text = TranslateAdminNav(title),
                Tag = title,
                ForeColor = ink,
                BackColor = Color.White,
                Quiet = true,
                ShowChevron = true,
                RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No,
                TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft,
                Outline = Color.Transparent,
                Accent = ac,
                Radius = 10,
                Font = new Font("Segoe UI Semibold", 10f),
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Mix(Color.White, ac, .045f);
            b.FlatAppearance.MouseDownBackColor = Mix(Color.White, ac, .09f);
            b.Click += (a, e) => click();
            var icon = IconTile(new[] { 0, 2, 3, 1 }[index], ac);
            icon.Click += (a, e) => click(); icon.Cursor = Cursors.Hand;
            card.Cursor = Cursors.Hand; card.Click += (a, e) => click();
            card.Controls.Add(b); card.Controls.Add(icon);
            EventHandler hover = (a, e) => { card.Hovered = true; card.Invalidate(true); };
            EventHandler leave = (a, e) => { card.Hovered = card.ClientRectangle.Contains(card.PointToClient(Cursor.Position)); card.Invalidate(true); };
            foreach (Control c in new Control[] { card, icon, b }) { c.MouseEnter += hover; c.MouseLeave += leave; }
            Action arrange = () =>
            {
                int w = card.ClientSize.Width, h = card.ClientSize.Height;
                card.ArtworkRtl = isArabic;
                bool hasIcon = w >= 142;
                icon.Visible = hasIcon;
                icon.SetBounds(isArabic ? Math.Max(0, w - 55) : 12, Math.Max(0, (h - 44) / 2), 44, 44);
                int inset = hasIcon ? 58 : 7;
                b.RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No;
                b.TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
                b.SetBounds(isArabic ? 6 : inset, 6, Math.Max(1, w - inset - 6), Math.Max(1, h - 12));
                card.Invalidate();
            };
            card.Resize += (a, e) => arrange();
            row.Controls.Add(card, index, 0); arrange();
        }

        private Label SummaryLine(Panel panel, string title)
        {
            var line = new Panel { Dock = DockStyle.Top, Height = 33, BackColor = Color.White, Padding = new Padding(8, 0, 8, 0) }; var value = new Label { BackColor = Color.Transparent, Dock = DockStyle.Right, Width = 100, Text = "—", Font = new Font("Segoe UI", 12, FontStyle.Bold), ForeColor = ink, TextAlign = ContentAlignment.MiddleCenter }; var label = Caption(title, 10, ink, false); label.Dock = DockStyle.Fill; value.Dock = isArabic ? DockStyle.Left : DockStyle.Right; label.AutoEllipsis = true; line.Controls.Add(label); line.Controls.Add(value); line.Paint += (sender, e) => { using (var pen = new Pen(Color.FromArgb(235, 240, 247))) e.Graphics.DrawLine(pen, 8, line.Height - 1, Math.Max(8, line.Width - 8), line.Height - 1); }; panel.Controls.Add(line); return value;
        }
        private string QuickActionGlyph(string title)
        {
            switch (title)
            {
                case "New Appointment": return "+";
                case "Find Patient": return "⌕";
                case "Create Invoice": return "▤";
                case "Lab Request": case "Lab Requests": return "◇";
                case "X-Ray / Radiology": return "⊞";
                case "Patient List": case "Patient History": return "≡";
                default: return NavGlyph(title);
            }
        }

        private void BuildDashboardRows()
        {
            var welcome = (BufferedPanel)Surface(Color.FromArgb(20, 53, 96));
            welcome.Hero = true; welcome.ArtworkRtl = isArabic; welcome.Dock = DockStyle.Fill;
            modernGreeting = Caption(TranslateDoctorDashboardText("Welcome Back"), 21, Color.White, true);
            modernGreeting.Tag = null; modernGreeting.Dock = DockStyle.None; modernGreeting.AutoEllipsis = true;
            var subtitle = Caption(TranslateDoctorDashboardText("Here's what's happening in your clinic today."), 11,
                Color.FromArgb(220, 237, 254), false);
            subtitle.Dock = DockStyle.None; subtitle.AutoEllipsis = true;
            welcome.Controls.Add(subtitle); welcome.Controls.Add(modernGreeting);
            Action arrangeHero = () =>
            {
                int w = welcome.ClientSize.Width;
                int art = w >= 420 ? Math.Min(280, (w - 7) / 3) + 12 : 0;
                int x = isArabic ? art + 24 : 24;
                int textWidth = Math.Max(1, w - art - 48);
                welcome.ArtworkRtl = isArabic;
                modernGreeting.SetBounds(x, 17, textWidth, 45);
                subtitle.SetBounds(x, 61, textWidth, 31);
                modernGreeting.TextAlign = subtitle.TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
                welcome.Invalidate(true);
            };
            welcome.Resize += (a, e) => arrangeHero();

            var actions = Surface(Color.White); actions.Dock = DockStyle.Fill;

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
            bool isSimpleRoleDashboard = isDoctorDashboard || isNurseDashboard;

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
          BackColor = Color.White,
          FlowDirection = isArabic ? FlowDirection.RightToLeft : FlowDirection.LeftToRight,
          AutoScroll = false,
          Padding = new Padding(4)
      };

            //var flow = new BufferedFlow { Dock = DockStyle.Fill, WrapContents = true, AutoScroll = false, Padding = new Padding(4) };
            Action<string, Action> add = (title, click) => {
                var b = new SmoothButton { Text = TranslateDoctorDashboardText(title), Tag = title, BackColor = Color.White, ForeColor = ink, Font = new Font("Segoe UI Semibold", 10F), Height = 46, Width = 150, Margin = new Padding(6), Cursor = Cursors.Hand, Radius = 7, Accent = blue, ActionGlyph = QuickActionGlyph(title), Outline = Color.FromArgb(216, 225, 235), FlatStyle = FlatStyle.Flat, RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No };
                b.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 245, 252);
                b.FlatAppearance.MouseDownBackColor = Color.FromArgb(226, 237, 250);
                b.Click += (s, e) => click(); flow.Controls.Add(b);
            };
            if (CanAccessMenu(UserRole.Doctor, UserRole.Nurse, UserRole.Receptionist, UserRole.Cashier)) add("New Appointment", () => btnAddApp_Click(this, EventArgs.Empty));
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
                        int columns = Math.Max(1, Math.Min(3, available / 150));
                        const int spacing = 12;
                        const int buttonHeight = 46;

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
                                    (isArabic ? rowCount - 1 - col : col) * (buttonWidth + spacing),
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

                        int roleSectionHeight = bottom.Padding.Vertical + actions.Margin.Vertical + actions.Padding.Vertical + 34 + flowHeight + 8;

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
                            rows * 58 +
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
                var roles = Row(94, 25, 25, 25, 25);
                RoleCard(roles, 0, "Doctor Station", Color.FromArgb(222, 239, 255), () => doctorToolStripMenuItem2_Click(this, EventArgs.Empty));
                RoleCard(roles, 1, "Billing & Payments", Color.FromArgb(221, 247, 239), OpenManageBills);
                RoleCard(roles, 2, "Nurse Station", Color.FromArgb(239, 232, 255), () => nurseToolStripMenuItem1_Click(this, EventArgs.Empty));
                RoleCard(roles, 3, "Appointments", Color.FromArgb(255, 240, 222), () => appointmentsToolStripMenuItem_Click(this, EventArgs.Empty));
                modernDashboard.Controls.Add(roles);
                var overview = Row(194, 62, 38); var left = Surface(Color.White); left.Dock = DockStyle.Fill;
                var graph = new Panel { Dock = DockStyle.Fill, BackColor = Color.Transparent };
                graph.Paint += (a, e) =>
                {
                    if (dashboardStats == null || graph.Width < 35 || graph.Height < 35) return;
                    var g = e.Graphics;
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    float max = Math.Max(1, Math.Max((float)dashboardStats.TodayAppointments, (float)dashboardStats.ActiveVisits));
                    string[] names = { TranslateText("Appointments", "المواعيد"), TranslateText("Active Visits", "الزيارات النشطة") };
                    float[] vals = { (float)dashboardStats.TodayAppointments, (float)dashboardStats.ActiveVisits };
                    for (int i = 0; i < 2; i++)
                    {
                        int stride = Math.Min(54, Math.Max(31, graph.Height / 2));
                        int y = 3 + i * stride;
                        int width = Math.Max(1, graph.Width - 16);
                        int barY = y + 25, barH = Math.Min(13, Math.Max(1, graph.Height - barY - 2));
                        Color accent = i == 0 ? blue : Color.FromArgb(124, 91, 205);
                        var track = new Rectangle(8, barY, width, barH);
                        using (var p = CardPath(track, 7))
                        using (var brush = new SolidBrush(Color.FromArgb(235, 241, 250))) g.FillPath(brush, p);
                        int fillWidth = Math.Min(width, Math.Max(0, (int)(width * vals[i] / max)));
                        if (fillWidth > 1 && barH > 1)
                        {
                            var bar = new Rectangle(isArabic ? 8 + width - fillWidth : 8, barY, fillWidth, barH);
                            using (var p = CardPath(bar, 7))
                            using (var br = new SolidBrush(accent)) g.FillPath(br, p);
                        }
                        TextRenderer.DrawText(g, names[i] + "  ·  " + vals[i].ToString("N0"), Font,
                            new Rectangle(8, y, width, 24), ink, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
                            (isArabic ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : TextFormatFlags.Left));
                    }
                };
                left.Controls.Add(graph); left.Controls.Add(Caption("Clinic Overview", 14, ink, true));
                overview.Controls.Add(left, 0, 0);
                var right = Surface(Color.White); right.Dock = DockStyle.Fill; summaryRevenue = SummaryLine(right, "Revenue"); summaryVisits = SummaryLine(right, "Active Visits"); summaryAppointments = SummaryLine(right, "Appointments"); right.Controls.Add(Caption("Today's Summary", 14, ink, true)); overview.Controls.Add(right, 1, 0); modernDashboard.Controls.Add(overview);
                var stats = Row(126, 25, 25, 25, 25); AddStat(stats, 0, "Total Patients", Color.FromArgb(17, 123, 234), out lblTotalPatients); AddStat(stats, 1, "Today's Appointments", Color.FromArgb(100, 76, 210), out lblTodayAppointments); AddStat(stats, 2, "Today's Revenue", Color.FromArgb(0, 145, 110), out lblTodayRevenue); AddStat(stats, 3, "Active Visits", Color.FromArgb(220, 120, 25), out lblActiveVisits); modernDashboard.Controls.Add(stats);
            }
            else
            {
                if (CanAccessMenu(UserRole.Doctor))
                {
                    add("Doctor Station", () => doctorToolStripMenuItem2_Click(this, EventArgs.Empty));

                    // Use a dedicated three-card row to prevent the Doctor cards
                    // from being clipped by the dashboard's scrolling layout.
                    var doctorStats = new TableLayoutPanel
                    {
                        Dock = DockStyle.Top,
                        Height = 148,
                        Width = Math.Max(1, modernDashboard.ClientSize.Width),
                        BackColor = canvas,
                        ColumnCount = 3,
                        RowCount = 1,
                        Margin = new Padding(0),
                        Padding = new Padding(0, 5, 0, 5),
                        GrowStyle = TableLayoutPanelGrowStyle.FixedSize,
                        RightToLeft = RightToLeft.No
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
                    add("Patient History", () => btnFindPatient_Click(this, EventArgs.Empty));

                    if (!CanAccessMenu(UserRole.Doctor) && !CanAccessMenu(UserRole.Admin))
                        BuildNurseDashboardRows();
                }
            }

            var welcomeRow = Row(122, 100);
            welcome.Dock = DockStyle.Fill;
            welcomeRow.Controls.Add(welcome, 0, 0);
            arrangeHero();
            modernDashboard.Controls.Add(welcomeRow);

            if (CanAccessMenu(UserRole.Doctor))
                UpdateDoctorWelcome();
            else if (CanAccessMenu(UserRole.Nurse) && modernGreeting != null)
            {
                modernGreeting.Text = NurseText("Welcome Back") + ", " + NurseText("Nurse");
                modernGreeting.RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No;
                modernGreeting.TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
            }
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
                Height = 148,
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

            dgvNursePatientQueue.GridColor = Color.FromArgb(229, 236, 245);
            dgvNursePatientQueue.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 254);
            dgvNursePatientQueue.ColumnHeadersHeight = 40;

            dgvNursePatientQueue.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvNursePatientQueue.ColumnHeadersDefaultCellStyle =
                new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(235, 242, 252),
                    ForeColor = ink,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Alignment = isArabic
                        ? DataGridViewContentAlignment.MiddleRight
                        : DataGridViewContentAlignment.MiddleLeft
                };

            dgvNursePatientQueue.DefaultCellStyle =
                new DataGridViewCellStyle
                {
                    ForeColor = ink,
                    Font = new Font("Segoe UI", 9.5F),
                    SelectionBackColor = Color.FromArgb(225, 237, 252),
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

        private void UpdateDoctorWelcome()
        {
            if (modernGreeting == null || clsGlobal.CurrentUser == null) return;

            string doctorName = clsGlobal.CurrentUser.PersonInfo == null
                ? string.Empty : clsGlobal.CurrentUser.PersonInfo.Name;

            string greeting = TranslateDoctorDashboardText("Welcome Back");
            modernGreeting.Text = string.IsNullOrWhiteSpace(doctorName)
                ? greeting + ", " + TranslateDoctorDashboardText("Doctor")
                : greeting + ", " + (isArabic ? "د. " : "Dr. ") + doctorName;
            modernGreeting.RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No;
            modernGreeting.TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
        }

        private Control BuildDoctorUpcomingAppointments()
        {
            var section = Surface(Color.White);
            section.Dock = DockStyle.Top;
            section.Height = 270;
            section.Padding = new Padding(16);

            var heading = Caption(TranslateDoctorDashboardText("Upcoming Appointments"), 14, ink, true);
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
            dgvDoctorUpcomingAppointments.RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No;
            dgvDoctorUpcomingAppointments.GridColor = Color.FromArgb(229, 236, 245);
            dgvDoctorUpcomingAppointments.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 254);
            dgvDoctorUpcomingAppointments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDoctorUpcomingAppointments.ColumnHeadersHeight = 40;
            dgvDoctorUpcomingAppointments.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            { BackColor = Color.FromArgb(221, 234, 250), ForeColor = ink, Font = new Font("Segoe UI", 9F, FontStyle.Bold), Alignment = isArabic ? DataGridViewContentAlignment.MiddleRight : DataGridViewContentAlignment.MiddleLeft };
            dgvDoctorUpcomingAppointments.DefaultCellStyle = new DataGridViewCellStyle
            { ForeColor = ink, SelectionBackColor = Color.FromArgb(225, 237, 252), SelectionForeColor = ink, Padding = new Padding(6, 0, 6, 0) };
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
