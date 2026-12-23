using Clinic_Business;
using Clinic_Common;
using Clinic_DataAccess;
using MySql.Data.MySqlClient;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace Clinic
{
    public partial class frmMain
    {
        private Label modernBrand;
        private Button modernAccount;
        private TextBox modernSearch;
        private Panel modernRoot;
        private Panel modernSidebar;
        private Panel modernHeader;
        private Panel modernContent;
        private FlowLayoutPanel modernDashboard;
        private Label modernClock;
        private Label modernGreeting;
        private Label modernUser;
        private readonly Color navy = Color.FromArgb(7, 59, 96);
        private readonly Color ink = Color.FromArgb(10, 53, 91);
        private readonly Color cyan = Color.FromArgb(11, 96, 156);
        private readonly Color canvasColor = Color.FromArgb(239, 247, 252);

        private static Label TextLabel(string text, float size, Color color, bool bold = false)
        {
            return new Label
            {
                Text = text,
                Tag = text,
                AutoSize = false,
                ForeColor = color,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                TextAlign = ContentAlignment.MiddleLeft,
                BackColor = Color.Transparent
            };
        }

        private static Panel Rounded(Color color, int radius = 16)
        {
            Panel panel = new Panel { BackColor = color, Margin = new Padding(0) };
            panel.Resize += (s, e) =>
            {
                if (panel.Width <= 0 || panel.Height <= 0) return;
                using (GraphicsPath p = new GraphicsPath())
                {
                    int r = Math.Min(radius * 2, Math.Min(panel.Width, panel.Height));
                    p.AddArc(0, 0, r, r, 180, 90);
                    p.AddArc(panel.Width - r - 1, 0, r, r, 270, 90);
                    p.AddArc(panel.Width - r - 1, panel.Height - r - 1, r, r, 0, 90);
                    p.AddArc(0, panel.Height - r - 1, r, r, 90, 90);
                    p.CloseFigure();
                    var old = panel.Region;
                    panel.Region = new Region(p);
                    if (old != null) old.Dispose();
                }
            };
            return panel;
        }

        private static void Place(Panel parent, Control child, int x, int y, int w, int h)
        {
            child.SetBounds(x, y, w, h);
            parent.Controls.Add(child);
        }

        private Button MakeNav(string symbol, string caption, Action action, bool selected = false)
        {
            Button b = new Button
            {
                Text = "   " + symbol + "    " + caption,
                Tag = caption,
                TextAlign = ContentAlignment.MiddleLeft,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                BackColor = selected ? Color.FromArgb(11, 96, 156) : navy,
                Font = new Font("Segoe UI", 10F, selected ? FontStyle.Bold : FontStyle.Regular),
                Height = 36,
                Width = 216,
                Margin = new Padding(4, 1, 4, 1),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = Color.FromArgb(18, 79, 126);
            if (action != null) b.Click += (s, e) => action();
            return b;
        }

        private void BuildModernDashboardDesign()
        {
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.None;
            // Keep designer controls and their event handlers intact, but do not show the old UI.
            msMainMenue.Visible = false;
            tsQuick.Visible = false;
            pictureBox1.Visible = false;
            pnlCard1.Visible = false;
            pnlCard2.Visible = false;
            pnlCard3.Visible = false;
            statusStrip1.Visible = false;

            Text = "Clinic Management System";

            // Remove default Windows title bar and border
            FormBorderStyle = FormBorderStyle.None;
            ControlBox = false;
            MinimizeBox = false;
            MaximizeBox = false;

            // Keep the dashboard maximized
            WindowState = FormWindowState.Maximized;

            BackColor = canvasColor;
            MinimumSize = new Size(1000, 650);
            modernRoot = new Panel { Dock = DockStyle.Fill, BackColor = canvasColor };
            Controls.Add(modernRoot);
            modernRoot.BringToFront();

            // Small toolbar for the Translate button only.
            // No clinic title, search box, Account button or user label.
            modernHeader = new Panel
            {
                Name = "modernHeader",
                Dock = DockStyle.None,
                Height = 64,
                BackColor = Color.FromArgb(6, 45, 77)
            };

            modernRoot.Controls.Add(modernHeader);

            modernHeader.Resize += (s, e) =>
            {
                PositionTranslateButton();
                PositionAccountHeader();
            };
            BuildAccountHeader();
            modernBrand = TextLabel("Clinic Dashboard", 15F, Color.White, true);
            modernBrand.SetBounds(22, 8, 250, 48);
            modernHeader.Controls.Add(modernBrand);
            // Create the sidebar before accessing it
            modernSidebar = new Panel
            {
                Name = "modernSidebar",
                Dock = DockStyle.None,
                Width = 250,
                BackColor = navy,
                AutoScroll = false
            };

            modernRoot.Controls.Add(modernSidebar);
            modernSidebar.BringToFront();
            // The header spans the whole window, including the sidebar.
            modernHeader.BringToFront();
            FlowLayoutPanel menu = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                BackColor = navy,
                Padding = new Padding(8, 16, 0, 12)
            };
            modernSidebar.Controls.Add(menu);
            menu.Controls.Add(MakeNav("⌂", "Dashboard", () => modernDashboard.AutoScrollPosition = new Point(0, 0), true));
            if (CanAccessMenu(UserRole.Admin, UserRole.Doctor, UserRole.Nurse, UserRole.Receptionist, UserRole.Cashier))
                AddMenuHeading(menu, "Main");
            if (CanAccessMenu(UserRole.Doctor, UserRole.Nurse, UserRole.Receptionist))
            {
                menu.Controls.Add(MakeNav("♙", "Patients", () => PatientsToolStripMenuItem_Click(this, EventArgs.Empty)));
            }
            if (CanAccessMenu(UserRole.Doctor, UserRole.Nurse, UserRole.Receptionist, UserRole.Cashier))
            {
                menu.Controls.Add(MakeNav("▦", "Appointments", () => appointmentsToolStripMenuItem_Click(this, EventArgs.Empty)));
            }
            if (CanAccessMenu(UserRole.Doctor, UserRole.Nurse))
            {
                menu.Controls.Add(MakeNav("✚", "Visits", () => listVisitToolStripMenuItem_Click(this, EventArgs.Empty)));
                menu.Controls.Add(MakeNav("▤", "Medical Records", () => doctorToolStripMenuItem2_Click(this, EventArgs.Empty)));
            }
            if (CanAccessMenu(UserRole.Admin, UserRole.Doctor, UserRole.Pharmacist, UserRole.Cashier))
                AddMenuHeading(menu, "Clinic Services");
            if (CanAccessMenu(UserRole.Cashier))
            {
                menu.Controls.Add(MakeNav("▣", "Billing & Payments", () => OpenManageBills()));
            }
            if (CanAccessMenu(UserRole.Cashier))
            {
                menu.Controls.Add(MakeNav("🧾", "Invoices", () => IssueInvoiceToolStripMenuItem_Click(this, EventArgs.Empty)));
            }
            if (CanAccessMenu(UserRole.Doctor, UserRole.Pharmacist))
            {
                menu.Controls.Add(MakeNav("✚", "Prescriptions", () => listPrescriptionToolStripMenuItem_Click(this, EventArgs.Empty)));
            }

            if (CanAccessMenu(UserRole.Doctor))
            {
                menu.Controls.Add(
                    MakeNav("⚗", "Laboratory", () =>
                    {
                        OpenLaboratory();
                    })
                );
            }
            if (CanAccessMenu(UserRole.Receptionist))
            {
                menu.Controls.Add(
                    MakeNav(
                        "⚗",
                        "Direct Lab Request",
                        () => OpenReceptionLabRequest()
                    )
                );
            }
            // ERP-style expandable groups: visible only to Administrator.
            if (clsGlobal.CurrentUser != null &&
                clsGlobal.CurrentUser.RoleID == (int)UserRole.Admin)
            {
                AddAdminNavigationGroups(menu);
            }

            // Administrator gets expandable accounting reports; retain the existing
            // Reports entry for Cashier without granting access to accounting reports.
            if (clsGlobal.CurrentUser != null &&
                clsGlobal.CurrentUser.RoleID == (int)UserRole.Admin)
            {
                AddAdminGroup(menu, "▥", "Reports", new string[]
                {
                    "Accountant|Account Ledger|frmAccountLedger",
                    "Accountant|Balance Sheet|frmBalanceSheetReport",
                    "Accountant|Cost Center Summary|frmCostCenterSummary",
                    "Accountant|Trial Balance|MasterTrialBalance",
                    "Accountant|Transactions|MasterTransactionJournal",
                    "Accountant|Profit and Loss Detail|ProfitandLossDetailReport",
                    "Accountant|Profit and Loss|ProfitandLossReport",
                    "Employee|Employee Balance Details|frmEmployeeBalanceDetails",
                    "Employee|Employee Balance Summary|frmEmployeeBalanceSummary",
                    "Employee|Employee Salary Report|frmEmployeeSalaryReport",
                    "Inventory|Physical Inventory Worksheet|frmMedicineStockReport",
                    "PettyCash|Petty Cash Balance Detail EMP|frmPettyCashBalanceDetailEMP",
                    "PettyCash|Petty Cash Balance Details|frmPettyCashBalanceDetails",
                    "PettyCash|Petty Cash Detail EMP Transaction|frmPettyCashDetailEMPTransactions",
                    "Purchase|Purchase by Vendor Details|frmPurchaseByVendorDetails",
                    "Purchase|Purchase by Vendor Summary|frmPurchaseByVendorSummary",
                    "Vendor|Vendor Balance Details|frmVendorBalanceDetails",
                    "Vendor|Vendor Summary|frmVendorSummary"
                });
            }
            // Cashier reports are hidden until a dedicated report screen is connected.
            // Do not show navigation buttons without an action.
            if (CanAccessMenu(UserRole.Admin))
                AddMenuHeading(menu, "Administration");
            if (CanAccessMenu(UserRole.Admin))
            {
                menu.Controls.Add(MakeNav("♙", "Users", () => UsersToolStripMenuItem_Click(this, EventArgs.Empty)));
            }
            if (CanAccessMenu(UserRole.Admin))
                menu.Controls.Add(MakeNav("⚑", "Doctors", () => DoctorsStripMenuItem1_Click(this, EventArgs.Empty)));
            if (CanAccessMenu(UserRole.Admin))
                menu.Controls.Add(MakeNav("⚙", "Manage Services", () => manageServicesToolStripMenuItem_Click(this, EventArgs.Empty)));

            Button signOutNav = MakeNav("↪", "Sign Out", () => signOutToolStripMenuItem_Click(this, EventArgs.Empty));
            menu.Controls.Add(signOutNav);
            // frmMain.cs adds X-Ray after this method. Keep Sign Out last.
            menu.ControlAdded += (sender, args) =>
            {
                if (args.Control != signOutNav && menu.Controls.Contains(signOutNav))
                    menu.Controls.SetChildIndex(signOutNav, menu.Controls.Count - 1);
            };

            modernContent = new Panel { Dock = DockStyle.None, BackColor = canvasColor };
            modernRoot.Controls.Add(modernContent);
            modernContent.SendToBack();
            modernSidebar.BringToFront();
            modernHeader.BringToFront();
            modernDashboard = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(18, 14, 18, 14),
                BackColor = canvasColor
            };
            modernContent.Controls.Add(modernDashboard);
            BuildDashboardRows();
            modernDashboard.Resize += (s, e) => ResizeDashboardRows();
            modernRoot.Resize += (s, e) => LayoutModernShell();
            Shown += (s, e) => LayoutModernShell();
            SizeChanged += (s, e) => LayoutModernShell();
            menu.ControlAdded += (s, e) => SizeModernMenu(menu);
            menu.Resize += (s, e) => SizeModernMenu(menu);
            LayoutModernShell();
            ResumeLayout(true);
        }
        private ContextMenuStrip modernAccountMenu;
        private Label modernAccountRole;

        private string HeaderTranslate(string text)
        {
            return TranslationClass.Translate(
                text,
                TranslationClass.IsArabic);
        }

        private void BuildAccountHeader()
        {
            modernAccount = new Button
            {
                Name = "modernAccount",
                Text = "Account  ▼",
                Tag = "Account",
                Width = 145,
                Height = 38,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(231, 240, 252),
                ForeColor = ink,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };

            modernAccount.FlatAppearance.BorderSize = 0;

            modernHeader.Controls.Add(modernAccount);

            modernUser = new Label
            {
                Name = "modernUser",
                AutoSize = false,
                Width = 200,
                Height = 22,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.White,
                TextAlign = ContentAlignment.MiddleRight
            };

            modernAccountRole = new Label
            {
                Name = "modernAccountRole",
                AutoSize = false,
                Width = 200,
                Height = 18,
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.FromArgb(211, 229, 247),
                TextAlign = ContentAlignment.MiddleRight
            };

            modernHeader.Controls.Add(modernUser);
            modernHeader.Controls.Add(modernAccountRole);

            modernAccountMenu = new ContextMenuStrip
            {
                Font = new Font("Segoe UI", 10F),
                ShowImageMargin = false
            };

            modernAccount.Click += (s, e) =>
            {
                RefreshAccountHeader();

                modernAccountMenu.Show(
                    modernAccount,
                    new Point(0, modernAccount.Height));
            };

            RefreshAccountHeader();
            PositionAccountHeader();
        }

        private void RefreshAccountHeader()
        {
            string userName = clsGlobal.CurrentUser == null
                ? "Unknown"
                : clsGlobal.CurrentUser.UserName;

            string role = clsGlobal.CurrentUser == null
                ? ""
                : Enum.GetName(
                    typeof(UserRole),
                    clsGlobal.CurrentUser.RoleID) ?? "";

            modernUser.Text = userName;
            modernAccountRole.Text = HeaderTranslate(role);

            modernAccount.Text =
                HeaderTranslate("Account") + "  ▼";

            modernAccountMenu.Items.Clear();

            ToolStripMenuItem profileItem =
                new ToolStripMenuItem(HeaderTranslate("My Account"));

            profileItem.Click += (s, e) =>
            {
                MessageBox.Show(
                    "Username: " + userName +
                    "\nRole: " + role,
                    HeaderTranslate("My Account"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            };

            ToolStripMenuItem passwordItem =
                new ToolStripMenuItem(
                    HeaderTranslate("Change Password"));

            passwordItem.Click += (s, e) =>
                Password32ToolStripMenuItem_Click(this, EventArgs.Empty);

            ToolStripMenuItem logoutItem =
                new ToolStripMenuItem(HeaderTranslate("Logout"));

            logoutItem.Click += (s, e) =>
            {
                signOutToolStripMenuItem_Click(
                    this,
                    EventArgs.Empty);
            };

            modernAccountMenu.Items.Add(profileItem);
            modernAccountMenu.Items.Add(passwordItem);
            modernAccountMenu.Items.Add(
                new ToolStripSeparator());
            modernAccountMenu.Items.Add(logoutItem);
        }

        private void PositionAccountHeader()
        {
            if (modernHeader == null ||
                modernAccount == null ||
                modernUser == null ||
                modernAccountRole == null)
                return;

            bool arabic = TranslationClass.IsArabic;

            modernAccount.Size = new Size(145, 38);
            modernAccount.Top = 13;

            modernUser.AutoSize = false;
            modernUser.Size = new Size(170, 22);
            modernUser.Font = new Font(
                "Segoe UI", 10F, FontStyle.Bold);

            modernAccountRole.AutoSize = false;
            modernAccountRole.Size = new Size(170, 18);
            modernAccountRole.Font = new Font(
                "Segoe UI", 8.5F, FontStyle.Regular);

            modernUser.AutoEllipsis = true;
            modernAccountRole.AutoEllipsis = true;

            modernUser.Top = 12;
            modernAccountRole.Top = 35;

            int spacing = 14;
            int translateWidth = btnTranslate != null
                ? btnTranslate.Width
                : 115;

            if (arabic)
            {
                modernAccount.Left = translateWidth + 35;

                modernUser.Left =
                    modernAccount.Right + spacing;

                modernAccountRole.Left = modernUser.Left;

                modernUser.TextAlign =
                    ContentAlignment.MiddleLeft;

                modernAccountRole.TextAlign =
                    ContentAlignment.MiddleLeft;
            }
            else
            {
                modernAccount.Left =
                    modernHeader.ClientSize.Width
                    - translateWidth
                    - modernAccount.Width
                    - 35;

                modernUser.Left =
                    modernAccount.Left
                    - modernUser.Width
                    - spacing;

                modernAccountRole.Left = modernUser.Left;

                modernUser.TextAlign =
                    ContentAlignment.MiddleRight;

                modernAccountRole.TextAlign =
                    ContentAlignment.MiddleRight;
            }

            modernUser.BringToFront();
            modernAccountRole.BringToFront();
            modernAccount.BringToFront();
        }
        private static void AddMenuHeading(FlowLayoutPanel menu, string heading)
        {
            Label label = TextLabel(heading, 9.5f, Color.FromArgb(175, 208, 239));
            label.Tag = heading;
            label.Width = 216; label.Height = 30;
            label.Padding = new Padding(15, 13, 0, 0);
            menu.Controls.Add(label);
        }

        // Admin-only accordion navigation. Child pages will be connected later.
        private Panel expandedAdminGroup;
        private Button expandedAdminHeader;
        private readonly Color adminNavSelected = Color.FromArgb(11, 96, 156);
        private readonly Color adminNavBackground = Color.FromArgb(7, 59, 96);

        private void AddAdminNavigationGroups(FlowLayoutPanel menu)
        {
            AddAdminGroup(menu, "▤", "Accounts", new string[]
            {
                "Account Center", "Fixed Assets", "Voucher",
                "Prepaid", "Petty Cash List"
            });

            AddAdminGroup(menu, "🛒", "Vendors", new string[]
            {
                "Vendor Center", "Purchases Center", "Payment Voucher"
            });

            AddAdminGroup(menu, "⬡", "Inventory", new string[]
 {
    "Inventory Items", "Add New Item", "Item Category"
 });

            AddAdminGroup(menu, "♙", "HR", new string[]
            {
                "Human Resource", "Attendance", "Salary Sheet",
                "Leave Salary", "End Of Services", "Loans",
                "Final Settlement", "Payment Voucher"
            });
        }

        private void AddAdminGroup(FlowLayoutPanel menu, string symbol,
            string caption, string[] pages)
        {
            Panel group = new Panel
            {
                Name = "adminGroup" + caption.Replace(" ", ""),
                Width = 226,
                Height = 47,
                Margin = new Padding(3, 2, 3, 2),
                BackColor = adminNavBackground,
                Tag = caption
            };

            Button header = new Button
            {
                Name = "btnAdmin" + caption.Replace(" ", ""),
                Text = "   " + symbol + "    " + caption + "  ▾",
                Tag = caption,
                Dock = DockStyle.Top,
                Height = 45,
                FlatStyle = FlatStyle.Flat,
                BackColor = adminNavBackground,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };
            header.FlatAppearance.BorderSize = 0;
            header.FlatAppearance.MouseOverBackColor = adminNavSelected;

            FlowLayoutPanel children = new FlowLayoutPanel
            {
                Name = "subMenu" + caption.Replace(" ", ""),
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = false,
                BackColor = Color.FromArgb(6, 45, 77),
                Padding = new Padding(15, 5, 0, 5),
                Visible = false
            };

            string lastReportFolder = null;
            foreach (string entry in pages)
            {
                string page = entry;
                string targetForm = null;
                if (caption == "Reports")
                {
                    string[] parts = entry.Split(new[] { '|' }, 3);
                    if (parts.Length != 3) continue;
                    string folder = parts[0];
                    page = parts[1];
                    targetForm = parts[2];

                    if (!string.Equals(lastReportFolder, folder, StringComparison.Ordinal))
                    {
                        Label folderHeading = new Label
                        {
                            Name = "lblReport" + folder + "Heading",
                            Tag = folder,
                            Text = folder,
                            Width = 194,
                            Height = 28,
                            Margin = new Padding(0, 3, 0, 2),
                            ForeColor = Color.FromArgb(175, 208, 239),
                            Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                            TextAlign = ContentAlignment.MiddleLeft
                        };
                        children.Controls.Add(folderHeading);
                        lastReportFolder = folder;
                    }
                }

                Button item = new Button
                {
                    Name = "btn" + caption.Replace(" ", "") + page.Replace(" ", ""),
                    Text = "│  ├─  " + page,
                    Tag = page,
                    AccessibleDescription = targetForm, // Exact target form class for report navigation
                    Width = 194,
                    Height = 36,
                    Margin = new Padding(0, 1, 0, 1),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(6, 45, 77),
                    ForeColor = Color.FromArgb(223, 229, 245),
                    Font = new Font("Segoe UI", 9F),
                    TextAlign = ContentAlignment.MiddleLeft,
                    Cursor = Cursors.Hand
                };
                item.FlatAppearance.BorderSize = 0;
                item.FlatAppearance.MouseOverBackColor = Color.FromArgb(18, 79, 126);
                children.Controls.Add(item);
            }

            // Dock order: child fills the area below the fixed header.
            group.Controls.Add(children);
            group.Controls.Add(header);

            header.Click += (sender, args) =>
            {
                bool open = !children.Visible;

                if (expandedAdminGroup != null && expandedAdminGroup != group)
                {
                    FlowLayoutPanel previousChildren = null;
                    foreach (Control c in expandedAdminGroup.Controls)
                    {
                        previousChildren = c as FlowLayoutPanel;
                        if (previousChildren != null) break;
                    }
                    if (previousChildren != null) previousChildren.Visible = false;
                    expandedAdminGroup.Height = 47;
                    if (expandedAdminHeader != null)
                        expandedAdminHeader.BackColor = adminNavBackground;
                }

                children.Visible = open;
                group.Height = open
                    ? 47 + children.Padding.Vertical + children.Controls.Cast<Control>().Sum(c => c.Height + c.Margin.Vertical)
                    : 47;
                header.BackColor = open ? adminNavSelected : adminNavBackground;
                expandedAdminGroup = open ? group : null;
                expandedAdminHeader = open ? header : null;
                menu.PerformLayout();
            };

            menu.Controls.Add(group);
        }

        private void BuildDashboardRows()
        {
            Panel welcome = Rounded(Color.FromArgb(6, 45, 77));
            welcome.Height = 82;
            welcome.Margin = new Padding(0, 0, 0, 16);

            modernGreeting = TextLabel("", 18F, Color.White, true);
            modernGreeting.AutoSize = false;
            modernGreeting.AutoEllipsis = false;

            Place(welcome, modernGreeting, 24, 8, 550, 42);
            Label welcomeDescription = TextLabel(
             "Here's what's happening in your clinic today.",
             11,
             Color.FromArgb(211, 229, 247));

            Place(welcome, welcomeDescription, 24, 45, 600, 26);
            Label medical = TextLabel("✚", 32, Color.FromArgb(185, 220, 250));
            medical.TextAlign = ContentAlignment.MiddleCenter;
            medical.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            Place(welcome, medical, 720, 10, 100, 72);
            welcome.Resize += (s, e) =>
            {
                medical.Left = isArabic
                    ? 28
                    : Math.Max(0, welcome.Width - 124);

                welcomeDescription.Width = Math.Max(1, welcome.Width - 160);
                welcomeDescription.Left = isArabic ? 124 : 24;
                modernGreeting.Width = Math.Max(1, welcome.Width - 160);
                modernGreeting.Left = isArabic
                    ? Math.Max(28, welcome.Width - modernGreeting.Width - 28)
                    : 28;
            };
            modernDashboard.Controls.Add(welcome);


            bool isAdmin = clsGlobal.CurrentUser != null &&
                           clsGlobal.CurrentUser.RoleID == (int)UserRole.Admin;

            // Only Admin can see clinic-wide statistics.
            if (isAdmin)
            {
                if (dashboardStats == null)
                {
                    dashboardStats = clsDashboard.GetDashboardStats();
                }

                if (dashboardStats != null)
                {
                    TableLayoutPanel stats = new TableLayoutPanel
                    {
                        Name = "adminDashboardStats",
                        Height = 108,
                        ColumnCount = 4,
                        RowCount = 1,
                        Margin = new Padding(0, 0, 0, 16)
                    };

                    for (int i = 0; i < 4; i++)
                    {
                        stats.ColumnStyles.Add(
                            new ColumnStyle(SizeType.Percent, 25F));
                    }

                    AddStat(stats, 0, "♙", "Total Patients",
                        dashboardStats.TotalPatients.ToString("N0"),
                        Color.FromArgb(17, 123, 234),
                        lbl => lblTotalPatients = lbl);

                    AddStat(stats, 1, "▦", "Today's Appointments",
                        dashboardStats.TodayAppointments.ToString("N0"),
                        Color.FromArgb(3, 177, 110),
                        lbl => lblTodayAppointments = lbl);

                    AddStat(stats, 2, "💵", "Today's Revenue",
                        dashboardStats.TodayRevenue.ToString("0.00"),
                        Color.FromArgb(190, 38, 202),
                        lbl => lblTodayRevenue = lbl);

                    AddStat(stats, 3, "♡", "Active Visits",
                        dashboardStats.ActiveVisits.ToString("N0"),
                        Color.FromArgb(246, 137, 22),
                        lbl => lblActiveVisits = lbl);

                    modernDashboard.Controls.Add(stats);
                }
            }

            TableLayoutPanel roleRows = new TableLayoutPanel
            {
                ColumnCount = isAdmin ? 2 : 1,
                RowCount = isAdmin ? 2 : 1,
                Height = isAdmin ? 400 : 200,
                Margin = new Padding(0, 0, 0, 16),
                GrowStyle = TableLayoutPanelGrowStyle.AddRows
            };
            //roleRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            //roleRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            //roleRows.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            //roleRows.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

            if (isAdmin)
            {
                roleRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                roleRows.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
                for (int i = 0; i < 2; i++)
                {
                    roleRows.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
                }
            }
            else
            {
                roleRows.ColumnStyles.Add(
                    new ColumnStyle(SizeType.Percent, 100F));

                roleRows.RowStyles.Add(
                    new RowStyle(SizeType.Percent, 100F));
            }
            if (CanShowDashboard(UserRole.Doctor))
            {
                roleRows.Controls.Add(
                    RoleCard("✚", "Doctor Role Dashboard", Color.FromArgb(0, 121, 246),
                            new string[] { "Visits\nDashboard", "Medical\nRecords", "Find\nPatient", "Diagnosis\nNotes" },
                            new Action[] { () => listVisitToolStripMenuItem_Click(this, EventArgs.Empty),
                                () => doctorToolStripMenuItem2_Click(this, EventArgs.Empty),
                                () => btnFindPatient_Click(this, EventArgs.Empty),
                                () => doctorToolStripMenuItem2_Click(this, EventArgs.Empty) }
                    ), 0, 0);
            }
            if (false && CanShowDashboard(UserRole.Nurse))
            {
                roleRows.Controls.Add(
                    RoleCard("✚", "Nurse Role Dashboard", Color.FromArgb(15, 118, 110),
                        new string[] { "Nurse\nStation" },
                        new Action[] { () => OpenIfAuthorized(
                            () => nurseToolStripMenuItem1_Click(this, EventArgs.Empty), UserRole.Nurse) }
                    ), 0, isAdmin ? 2 : 0);
            }
            if (CanShowDashboard(UserRole.Receptionist))
            {
                roleRows.Controls.Add(
                    RoleCard(
                        "♙",
                        "Receptionist Role Dashboard",
                        Color.FromArgb(170, 93, 35),

                        new string[]
                        {
                "Register\nNew Patient",
                "Schedule\nAppointment",
                "Appointment\nQueue",
                "Patient\nCheck-in",
                "Direct Lab\nRequest"
                        },

                        new Action[]
                        {
                () => PatientsToolStripMenuItem_Click(
                    this, EventArgs.Empty),

                () => btnAddApp_Click(
                    this, EventArgs.Empty),

                () => appointmentsToolStripMenuItem_Click(
                    this, EventArgs.Empty),

                () => appointmentsToolStripMenuItem_Click(
                    this, EventArgs.Empty),

                () => OpenReceptionLabRequest()
                        }
                    ),
                    isAdmin ? 1 : 0, isAdmin ? 1 : 0
                );
            }
            if (CanShowDashboard(UserRole.Pharmacist))
            {
                roleRows.Controls.Add(RoleCard("✚", "Pharmacist Role Dashboard", Color.FromArgb(104, 76, 170),
                new string[] { "All\nPrescriptions", "In-Clinic\nDoctor\nPrescription", "Add New\nDrug", "Direct Medicine\nDispensing" },
                new Action[]
                {
                    () => listPrescriptionToolStripMenuItem_Click(this, EventArgs.Empty),
                    () => inClinicDoctorToolStripMenuItem_Click(this, EventArgs.Empty),
                    () => addNewDrugToolStripMenuItem_Click(this, EventArgs.Empty),
                    () => directMedicinenDispensingToolStripMenuItem_Click(this, EventArgs.Empty)
                }), 0, isAdmin ? 1 : 0);
            }
            if (CanShowDashboard(UserRole.Cashier))
            {
                roleRows.Controls.Add(RoleCard(
                     "$",
                     "Cashier Role Dashboard",
                     Color.FromArgb(0, 169, 116),
                     new string[]
                     {
                        "Manage\nBills",
                        "Process\nPayments",
                        "Issue\nInvoice",
                        "Check in\nAppointment"
                     },
                     new Action[]
                     {
                        () => OpenManageBills(),
                        () => OpenManageBills(),
                        () => IssueInvoiceToolStripMenuItem_Click(this, EventArgs.Empty),
                        () => appointmentsToolStripMenuItem_Click(this, EventArgs.Empty)
                     }
                 ), isAdmin ? 1 : 0, 0);
            }

            if (roleRows.Controls.Count > 0)
                modernDashboard.Controls.Add(roleRows);
            else
                roleRows.Dispose();

            Panel actions = Rounded(Color.White);
            actions.Height = 122; actions.Margin = new Padding(0, 0, 0, 12);
            Place(actions, TextLabel("Quick Actions", 15, ink, true), 20, 8, 500, 38);
            FlowLayoutPanel quick = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 72, Padding = new Padding(10, 0, 0, 0) };
            actions.Controls.Add(quick);
            if (CanAccessMenu(UserRole.Receptionist))
            {
                QuickButton(quick, "Register New Patient", () => PatientsToolStripMenuItem_Click(this, EventArgs.Empty));
            }
            if (CanAccessMenu(UserRole.Receptionist))
            {
                QuickButton(quick, "New Appointment", () => btnAddApp_Click(this, EventArgs.Empty));
            }

            if (CanAccessMenu(UserRole.Doctor, UserRole.Nurse, UserRole.Receptionist))
            {
                QuickButton(quick, "Find Patient", () => btnFindPatient_Click(this, EventArgs.Empty));
            }
            if (false && CanAccessMenu(UserRole.Nurse))
            {
                QuickButton(quick, "Nurse Station", () => OpenIfAuthorized(
                    () => nurseToolStripMenuItem1_Click(this, EventArgs.Empty), UserRole.Nurse));
            }
            if (CanAccessMenu(UserRole.Cashier))
            {
                QuickButton(quick, "Manage Bills", () => OpenManageBills());
            }
            if (CanAccessMenu(UserRole.Pharmacist))
            {
                QuickButton(quick, "All Prescriptions", () => listPrescriptionToolStripMenuItem_Click(this, EventArgs.Empty));
            }
            if (CanAccessMenu(UserRole.Admin))
            {
                QuickButton(quick, "Manage Users", () => UsersToolStripMenuItem_Click(this, EventArgs.Empty));
            }


            if (quick.Controls.Count > 0)
            {
                modernDashboard.Controls.Add(actions);
            }
            else
            {
                actions.Dispose();
            }

            Panel footer = Rounded(Color.White); footer.Height = 44;
            modernClock = TextLabel(DateTime.Now.ToString("dddd, dd MMMM yyyy  hh:mm tt"), 12, ink, true);
            Place(footer, modernClock, 20, 3, 600, 38);
            modernDashboard.Controls.Add(footer);
            ResizeDashboardRows();
        }

        private bool layingOutModernShell;
        private void LayoutModernShell()
        {
            if (layingOutModernShell || modernRoot == null || modernContent == null || modernSidebar == null) return;
            layingOutModernShell = true;
            modernRoot.SuspendLayout();
            try
            {
                int w = modernRoot.ClientSize.Width;
                int h = modernRoot.ClientSize.Height;
                int side = w >= 1250 ? 240 : 218;
                modernRoot.RightToLeft = RightToLeft.No;
                modernSidebar.Visible = true;
                modernHeader.Dock = DockStyle.None;
                modernSidebar.Dock = DockStyle.None;
                modernContent.Dock = DockStyle.None;
                modernHeader.SetBounds(isArabic ? 0 : side, 0, Math.Max(1, w - side), 64);
                if (modernBrand != null) { modernBrand.Left = isArabic ? Math.Max(0, modernHeader.Width - 270) : 20; modernBrand.Width = Math.Max(1, Math.Min(250, modernHeader.Width - 520)); }
                modernSidebar.SetBounds(isArabic ? Math.Max(0, w - side) : 0, 0, side, h);
                modernContent.SetBounds(isArabic ? 0 : side, 64, Math.Max(1, w - side), Math.Max(1, h - 64));
                modernSidebar.BringToFront();
                modernHeader.BringToFront();
                foreach (FlowLayoutPanel menu in modernSidebar.Controls.OfType<FlowLayoutPanel>()) SizeModernMenu(menu);
                ResizeDashboardRows();
                PositionTranslateButton();
                PositionAccountHeader();
            }
            finally { try { modernRoot.ResumeLayout(true); } finally { layingOutModernShell = false; } }
        }

        private bool sizingModernMenu;
        private void SizeModernMenu(FlowLayoutPanel menu)
        {
            if (sizingModernMenu) return;
            sizingModernMenu = true;
            try
            {
                int width = Math.Max(1, menu.ClientSize.Width - menu.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 8);
                foreach (Control c in menu.Controls)
                {
                    c.Width = Math.Max(1, width - c.Margin.Horizontal);
                    foreach (FlowLayoutPanel sub in c.Controls.OfType<FlowLayoutPanel>())
                        foreach (Control item in sub.Controls)
                            item.Width = Math.Max(1, c.Width - sub.Padding.Horizontal - item.Margin.Horizontal - 4);
                }
            }
            finally { sizingModernMenu = false; }
        }

        private bool resizingDashboardRows;
        private void ResizeDashboardRows()
        {
            if (modernDashboard == null || resizingDashboardRows) return;
            resizingDashboardRows = true;
            try
            {
                int w = Math.Max(1, modernDashboard.ClientSize.Width - modernDashboard.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth - 4);
                foreach (Control c in modernDashboard.Controls)
                {
                    c.Width = w;
                    if (c is TableLayoutPanel table && table.Name != "adminDashboardStats")
                        table.Height = table.RowCount * 220;
                    foreach (Control child in c.Controls)
                    {
                        FlowLayoutPanel flow = child as FlowLayoutPanel;
                        if (flow == null) continue;
                        int count = Math.Max(1, flow.Controls.Count);
                        int columns = Math.Min(count, Math.Max(1, (w - 32) / 150));
                        int width = Math.Max(80, (w - 32) / columns - 8);
                        foreach (Control button in flow.Controls) button.Width = width;
                        flow.Height = ((count + columns - 1) / columns) * 56 + 4;
                        c.Height = flow.Height + 48;
                    }
                }
            }
            finally { resizingDashboardRows = false; }
        }

        private static void AddStat(TableLayoutPanel row, int index, string symbol,
            string title, string value, Color accent, Action<Label> registerValueLabel = null)
        {
            Panel card = Rounded(Color.White);
            card.Dock = DockStyle.Fill; card.Margin = new Padding(6, 0, 6, 0);
            Label icon = TextLabel(symbol, 26, accent, true);
            icon.TextAlign = ContentAlignment.MiddleCenter;
            Place(card, icon, 12, 16, 44, 44);
            Label titleLabel = TextLabel(title, 10, Color.FromArgb(25, 64, 107), true);
            titleLabel.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            Place(card, titleLabel, 65, 10, 135, 30);
            Label valueLabel = TextLabel(value, 23, Color.FromArgb(9, 38, 77), true);
            valueLabel.Anchor = AnchorStyles.Left | AnchorStyles.Top;
            // After creating your value label:
            valueLabel.Tag = null;
            registerValueLabel?.Invoke(valueLabel);

            Place(card, valueLabel, 65, 42, 135, 45);
            card.Resize += (s, e) =>
            {
                bool arabic = TranslationClass.IsArabic;

                icon.Left = arabic
                    ? card.Width - icon.Width - 12
                    : 12;

                titleLabel.Left = arabic ? 12 : 65;
                valueLabel.Left = arabic ? 12 : 65;

                titleLabel.Width = Math.Max(70, card.Width - 77);
                valueLabel.Width = Math.Max(70, card.Width - 77);

                titleLabel.TextAlign = arabic
                    ? ContentAlignment.MiddleRight
                    : ContentAlignment.MiddleLeft;

                valueLabel.TextAlign = arabic
                    ? ContentAlignment.MiddleRight
                    : ContentAlignment.MiddleLeft;
            }; row.Controls.Add(card, index, 0);

        }

        private Panel RoleCard(string symbol, string title, Color accent, string[] labels, Action[] actions)
        {
            Panel card = Rounded(Color.White);
            card.Dock = DockStyle.Fill; card.Margin = new Padding(6, 0, 6, 12);
            Label heading = TextLabel(symbol + "   " + title, 12, ink, true);
            heading.Dock = DockStyle.Top; heading.Height = 46;
            heading.Padding = new Padding(17, 5, 0, 0);
            heading.Tag = title;
            heading.ForeColor = accent;
            card.Controls.Add(heading);

            int buttonCount = labels.Length;
            TableLayoutPanel buttons = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = (buttonCount + 1) / 2,
                Padding = new Padding(12, 0, 12, 12)
            };
            //for (int i = 0; i < 4; i++) 
            //    buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));

            for (int i = 0; i < 2; i++)
                buttons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            for (int i = 0; i < buttons.RowCount; i++)
                buttons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F / buttons.RowCount));

            for (int i = 0; i < labels.Length; i++)
            {
                Action action = actions[i];
                Button button = new Button
                {
                    Text = labels[i].Replace("\n", " "),
                    Tag = labels[i],
                    Dock = DockStyle.Fill,
                    Margin = new Padding(3),
                    FlatStyle = FlatStyle.Flat,
                    BackColor = Color.FromArgb(240, 246, 253),
                    ForeColor = ink,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    Cursor = Cursors.Hand
                };
                button.FlatAppearance.BorderSize = 1;
                button.FlatAppearance.BorderColor = Color.FromArgb(207, 224, 241);
                button.TextAlign = ContentAlignment.MiddleCenter;
                button.FlatAppearance.MouseOverBackColor = Color.FromArgb(220, 235, 250);
                if (action != null) button.Click += (s, e) => action();
                else { button.Enabled = false; button.ForeColor = Color.Gray; }
                buttons.Controls.Add(button, i % 2, i / 2);
            }
            card.Controls.Add(buttons);
            buttons.BringToFront();
            // Explicit bounds prevent the heading from covering the first row.
            buttons.Dock = DockStyle.None;
            heading.Dock = DockStyle.None;
            Action arrange = () => {
                heading.SetBounds(12, 4, Math.Max(1, card.ClientSize.Width - 24), 40);
                buttons.SetBounds(8, 48, Math.Max(1, card.ClientSize.Width - 16), Math.Max(1, card.ClientSize.Height - 56));
            };
            card.Resize += (s, e) => arrange();
            arrange();
            return card;
        }

        private static void QuickButton(FlowLayoutPanel container, string title, Action action)
        {
            Button b = new Button
            {
                Text = "＋  " + title,
                Tag = title,
                Width = 145,
                Height = 48,
                Margin = new Padding(4),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(231, 240, 252),
                ForeColor = Color.FromArgb(10, 53, 91),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += (s, e) => action();
            container.Controls.Add(b);
        }
    }
}
