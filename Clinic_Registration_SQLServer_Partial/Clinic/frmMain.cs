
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
namespace Clinic
{
    public partial class frmMain : Form
    {

        private frmLogin _frmLogin;
        private bool _layoutInProgress;
        private clsDashboard dashboardStats;
        private int dashboardRefreshCounter = 0;
        private Label lblTotalPatients;
        private Label lblTodayAppointments;
        private Label lblTodayRevenue;
        private Label lblActiveVisits;

        private Label lblNurseTodayPatients;
        private Label lblNurseActiveVisits;
        private Label lblNursePendingVitals;
        private DataGridView dgvNursePatientQueue;
        private Label lblNurseQueueNote;

        public frmMain(frmLogin frmLogin)
        {
            DoubleBuffered = true;

            SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.OptimizedDoubleBuffer |
                ControlStyles.ResizeRedraw,
                true);

            SuspendLayout();

            try
            {
                InitializeComponent();

                this.DoubleBuffered = true;
                this.SetStyle(
                    ControlStyles.OptimizedDoubleBuffer |
                    ControlStyles.AllPaintingInWmPaint,
                    true
                );

                _frmLogin = frmLogin;

                string language =
                    Clinic.Properties.Settings.Default
                        .ApplicationLanguage ?? "en";

                isArabic = language.Equals(
                    "ar",
                    StringComparison.OrdinalIgnoreCase);

                listPrescriptionToolStripMenuItem.Click -=
                    listPrescriptionToolStripMenuItem_Click;

                listPrescriptionToolStripMenuItem.Click +=
                    listPrescriptionToolStripMenuItem_Click;

                AddXRayMenu();

                if (LicenseManager.UsageMode !=
                    LicenseUsageMode.Designtime)
                {
                    if (clsGlobal.CurrentUser != null &&
                        clsGlobal.CurrentUser.RoleID ==
                        (int)UserRole.Admin)
                    {
                        dashboardStats =
                            clsDashboard.GetDashboardStats();
                    }

                    BuildModernDashboardDesign();

                    RemoveProfitAndLossDetailMenu();

                    BindMigratedAdminSubmenus();

                    AddTranslateButton();

                    ChangeDashboardLanguage(false);

                    ApplyDashboardRoleVisibility();

                    UIPerformanceHelper.EnableDoubleBuffering(this);

                    if (modernMenu != null)
                        modernMenu.AutoScrollPosition = Point.Empty;

                    if (modernDashboard != null)
                        modernDashboard.AutoScrollPosition = Point.Empty;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Dashboard Initialization Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                throw;
            }
            finally
            {
                ResumeLayout(true);
            }
        }
        private void AddXRayDashboardButton()
        {
            if (modernSidebar == null || !CanAccessMenu(UserRole.Doctor, UserRole.Nurse))
                return;

            FlowLayoutPanel menu = null;

            foreach (Control container in modernSidebar.Controls)
            {
                FlowLayoutPanel flow = container as FlowLayoutPanel;

                if (flow != null)
                {
                    menu = flow;
                    break;
                }
            }

            if (menu == null)
            {
                MessageBox.Show(
                    "Modern sidebar menu container was not found.");
                return;
            }

            if (menu.Controls.ContainsKey("btnXRay"))
                return;

            Button btnXRay = new Button
            {
                Name = "btnXRay",
                UseMnemonic = false,
                Text = "   🩻    X-Ray / Radiology",
                Tag = "X-Ray / Radiology",
                Height = 38,
                Width = Math.Max(180, menu.ClientSize.Width - 28),
                Margin = new Padding(3, 2, 3, 2),
                BackColor = navy,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F),
                TextAlign = ContentAlignment.MiddleLeft,
                Cursor = Cursors.Hand
            };

            btnXRay.FlatAppearance.BorderSize = 0;

            btnXRay.Click += (s, e) => OpenXRay();

            menu.Controls.Add(btnXRay);
            SizeModernMenu(menu);
        }
        private ToolStripMenuItem xrayToolStripMenuItem;

        private void AddXRayMenu()
        {
            if (xrayToolStripMenuItem != null)
                return;

            xrayToolStripMenuItem = new ToolStripMenuItem
            {
                Name = "xrayToolStripMenuItem",
                Text = "X-Ray / Radiology",
                Tag = "X-Ray / Radiology"
            };

            xrayToolStripMenuItem.Click += (s, e) => OpenXRay();

            servicesToolStripMenuItem.DropDownItems.Add(
                xrayToolStripMenuItem);
        }

        private void OpenXRay()
        {
            OpenIfAuthorized(
                () =>
                {
                    if (clsGlobal.CurrentUser == null)
                        return;

                    int roleID = clsGlobal.CurrentUser.RoleID;

                    // DOCTOR
                    if (roleID == (int)UserRole.Doctor)
                    {
                        int doctorID = clsDoctor.GetDoctorIDByPersonID(
                            clsGlobal.CurrentUser.PersonID);

                        if (doctorID <= 0)
                        {
                            MessageBox.Show("Doctor profile not found.");
                            return;
                        }

                        using (frmXRay frm = new frmXRay(
                            () => false,
                            () => false,
                            doctorID))
                        {
                            frm.ShowDialog(this);
                        }
                    }
                    // NURSE
                    else if (roleID == (int)UserRole.Nurse)
                    {
                        using (frmXRay frm = new frmXRay(
                            () => false,
                            () => false,
                            true))
                        {
                            frm.ShowDialog(this);
                        }
                    }
                    // ADMIN
                    else if (roleID == (int)UserRole.Admin)
                    {
                        using (frmXRay frm = new frmXRay(
                            () => CanAccessMenu(UserRole.Admin),
                            () => CanAccessMenu(UserRole.Admin)))
                        {
                            frm.ShowDialog(this);
                        }
                    }
                },
                UserRole.Admin,
                UserRole.Doctor,
                UserRole.Nurse
            );
        }

        private void OpenReceptionLabRequest()
        {
            OpenIfAuthorized(
                () =>
                {
                    try
                    {
                        using (frmLaboratory frm = new frmLaboratory())
                        {
                            frm.StartPosition =
                                FormStartPosition.CenterParent;

                            frm.ShowDialog(this);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            ex.ToString(),
                            "Unable to Open Laboratory Request",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error
                        );
                    }
                },
                UserRole.Admin,
                UserRole.Receptionist
            );
        }
        private void OpenLaboratory()
        {
            OpenIfAuthorized(
                () =>
                {
                    if (clsGlobal.CurrentUser == null)
                        return;

                    int currentRole = clsGlobal.CurrentUser.RoleID;

                    if (currentRole == (int)UserRole.Doctor)
                    {
                        int doctorID = clsDoctor.GetDoctorIDByPersonID(
                            clsGlobal.CurrentUser.PersonID);

                        if (doctorID <= 0)
                        {
                            MessageBox.Show("Doctor profile not found.");
                            return;
                        }

                        using (frmLaboratory frm = new frmLaboratory(doctorID))
                        {
                            frm.ShowDialog(this);
                        }
                    }
                    else if (currentRole == (int)UserRole.Nurse)
                    {
                        using (frmLaboratory frm = new frmLaboratory(true))
                        {
                            frm.ShowDialog(this);
                        }
                    }
                    else
                    {
                        using (frmLaboratory frm = new frmLaboratory())
                        {
                            frm.ShowDialog(this);
                        }
                    }
                },
                UserRole.Admin,
                UserRole.Doctor,
                UserRole.Nurse
            );
        }
        private void OpenManageBills()
        {
            if (!CanAccessMenu(UserRole.Cashier))
            {
                MessageBox.Show(
                    "You do not have permission to access Billing & Payments.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                using (frmManageBills frm = new frmManageBills())
                {
                    frm.ShowDialog(this);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.ToString(),
                    "Unable to Open Billing Payments",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
        private void IssueInvoiceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    using (frmIssueInvoice frm = new frmIssueInvoice())
                    {
                        frm.ShowDialog(this);
                    }
                },
                UserRole.Receptionist,
                UserRole.Cashier
            );
        }
        private void frmMain_Load(object sender, EventArgs e)
        {
            if (clsGlobal.CurrentUser == null)
                return;

            SuspendLayout();

            try
            {
                string roleName =
                    clsGlobal.CurrentUser.RoleInfo.RoleName;

                lblUser.Text = $"User : {roleName}";

                BindDataTable.FetchData();

                BindCombos.ClearCache();

                if (modernUser != null)
                {
                    modernUser.Text = roleName;

                    if (modernAccountRole != null)
                        modernAccountRole.Text = roleName;
                }

                LayoutModernShell();
            }
            finally
            {
                ResumeLayout(true);
            }

            timer1.Start();
        }
        private Button btnTranslate;
        private bool isArabic = false;

        private void AddTranslateButton()
        {
            if (modernHeader == null)
                return;

            btnTranslate = new SmoothButton
            {
                Radius = 10,
                Outline = Color.Transparent,
                Name = "btnTranslate",
                Text = isArabic ? "English" : "العربية",
                RightToLeft = RightToLeft.No,
                AccessibleName = "Switch language",
                Size = new Size(96, 44),
                BackColor = Color.White,
                ForeColor = ink,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Regular),
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };

            btnTranslate.FlatAppearance.BorderSize = 0;
            btnTranslate.FlatAppearance.BorderColor = Color.FromArgb(90, 110, 140);
            btnTranslate.FlatAppearance.MouseOverBackColor = Color.FromArgb(28, 48, 76);
            btnTranslate.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 35, 65);
            btnTranslate.BackColor = navy;
            btnTranslate.ForeColor = Color.White;
            btnTranslate.UseVisualStyleBackColor = false;

            modernHeader.Controls.Add(btnTranslate);


            btnTranslate.Click += BtnTranslate_Click;
            PositionTranslateButton();
        }
        private void PositionTranslateButton()
        {
            if (btnTranslate == null ||
                modernHeader == null ||
                modernHeader.IsDisposed)
                return;

            btnTranslate.Anchor = AnchorStyles.Top | AnchorStyles.Left;

            btnTranslate.Size = new Size(96, 44);

            btnTranslate.Top = (modernHeader.ClientSize.Height - btnTranslate.Height) / 2;

            // English: right side
            // Arabic: left side
            btnTranslate.Left = isArabic
                ? 20
                : Math.Max(20, modernHeader.ClientSize.Width
                                - btnTranslate.Width - 20);

            btnTranslate.BringToFront();
        }
        private bool _changingLanguage = false;

        private void BtnTranslate_Click(object sender, EventArgs e)
        {
            if (_changingLanguage)
                return;

            _changingLanguage = true;

            try
            {
                bool newArabic = !ClinicLanguageManager.IsArabic;

                // Save the new language.
                ClinicLanguageManager.SetLanguage(newArabic);

                Clinic.Properties.Settings.Default.ApplicationLanguage =
                    newArabic ? "ar" : "en";

                Clinic.Properties.Settings.Default.Save();

                TranslationClass.IsArabic = newArabic;

                // Use the existing logout functionality.
                signOutToolStripMenuItem_Click(
                    this, EventArgs.Empty);
            }
            finally
            {
                _changingLanguage = false;
            }
        }
        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListPeople frm = new frmListPeople();
            frm.ShowDialog();
        }

        private void UsersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    using (frmlistUser frm = new frmlistUser())
                    {
                        frm.ShowDialog(this);
                    }
                },
                UserRole.Admin
            );
        }

        private void PatientsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    bool isClinicalUser =
                        clsGlobal.CurrentUser.RoleID == (int)UserRole.Doctor ||
                        clsGlobal.CurrentUser.RoleID == (int)UserRole.Nurse;

                    using (frmListPatient frm = new frmListPatient(isClinicalUser))
                    {
                        UIPerformanceHelper.ShowOptimizedDialog(frm, this);
                    }
                },
                UserRole.Doctor,
                UserRole.Nurse,
                UserRole.Receptionist
            );
        }

        private void currentUserInfoToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            frmUserInfo frm = new frmUserInfo(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void Password32ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmChangePassword frm = new frmChangePassword(clsGlobal.CurrentUser.UserID);
            frm.ShowDialog();
        }

        private void btnSearchPat_Click(object sender, EventArgs e)
        {
            OpenFindDoctor();
        }

        private void btnFindDoctor_Click(object sender, EventArgs e)
        {
            OpenFindDoctor();
        }

        private void OpenFindDoctor()
        {
            OpenIfAuthorized(
                () =>
                {
                    using (frmFindDoctor frm = new frmFindDoctor())
                    {
                        frm.ShowDialog(this);
                    }
                },
                UserRole.Doctor,
                UserRole.Nurse,
                UserRole.Receptionist
            );
        }

        private void btnFindPatient_Click(object sender, EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    using (frmFindPatient frm = new frmFindPatient())
                    {
                        frm.ShowDialog(this);
                    }
                },
                UserRole.Doctor,
                UserRole.Nurse,
                UserRole.Receptionist
            );
        }

        private void DoctorsStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    using (frmListDoctors frm = new frmListDoctors())
                    {
                        frm.ShowDialog(this);
                    }
                },
                UserRole.Admin
            );
        }

        private void mangeAppointmentTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListAppointmentType frm = new frmListAppointmentType();
            frm.ShowDialog();
        }

        private void manageServicesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    using (frmListServicesType frm = new frmListServicesType())
                    {
                        frm.ShowDialog(this);
                    }
                },
                UserRole.Admin
            );
        }

        private void appointmentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    using (frmListAppointmets frm = new frmListAppointmets())
                    {
                        frm.ShowDialog(this);
                    }
                },
                UserRole.Doctor,
                UserRole.Nurse,
                UserRole.Receptionist,
                UserRole.Cashier
            );
        }

        private void btnAddApp_Click(object sender, EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    using (frmAddUpdateAppointment frm =
                        new frmAddUpdateAppointment())
                    {
                        frm.ShowDialog(this);
                    }
                },
                UserRole.Doctor,
                UserRole.Nurse,
                UserRole.Receptionist,
                UserRole.Cashier
            );
        }

        private void doctorToolStripMenuItem2_Click(
       object sender,
       EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    using (frmDoctor frm = new frmDoctor())
                    {
                        UIPerformanceHelper.ShowOptimizedDialog(
                            frm, this);
                    }
                },
                UserRole.Doctor,
                UserRole.Nurse
            );
        }
        private bool IsDashboardActive()
        {
            return !IsDisposed &&
                   Visible &&
                   Form.ActiveForm == this &&
                   WindowState != FormWindowState.Minimized;
        }
        private void nurseToolStripMenuItem1_Click(
     object sender,
     EventArgs e)
        {
            using (frmNurse frm = new frmNurse())
            {
                UIPerformanceHelper.ShowOptimizedDialog(
                    frm);
            }
        }

        private void listVisitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    using (frmListVisits frm = new frmListVisits())
                    {
                        frm.ShowDialog(this);
                    }
                },
                UserRole.Doctor,
                UserRole.Nurse
            );
        }
        private void directMedicinenDispensingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    using (frmDirictSales frm =
                        new frmDirictSales())
                    {
                        frm.ShowDialog(this);
                    }
                },
                UserRole.Pharmacist
            );
        }

        private void prescriptionDispensingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    using (frmPrescriptionDispnsing frm =
                        new frmPrescriptionDispnsing())
                    {
                        frm.ShowDialog(this);
                    }
                },
                UserRole.Pharmacist
            );
        }

        private void listPrescriptionToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    try
                    {
                        using (frmAllPrescriptions frm = new frmAllPrescriptions())
                        {
                            frm.ShowDialog(this);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(
                            ex.ToString(),
                            "Unable to Open Prescriptions",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                },
                UserRole.Doctor,
                UserRole.Pharmacist
            );
        }
        private void inClinicDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    using (frmPrescriptionDispnsing frm =
                        new frmPrescriptionDispnsing())
                    {
                        frm.ShowDialog(this);
                    }
                },
                UserRole.Pharmacist
            );
        }
        private void addNewDrugToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenIfAuthorized(
                () =>
                {
                    using (frmManageDrugs frm = new frmManageDrugs())
                    {
                        frm.ShowDialog(this);
                    }
                },
                UserRole.Pharmacist
            );
        }
        private bool CanShowDashboard(UserRole role)
        {
            if (clsGlobal.CurrentUser == null)
                return false;

            int currentRoleId = clsGlobal.CurrentUser.RoleID;

            // Admin can see every role dashboard.
            if (currentRoleId == (int)UserRole.Admin)
                return true;

            // Other users see only their assigned role.
            return currentRoleId == (int)role;
        }

        private bool CanAccessMenu(params UserRole[] allowedRoles)
        {
            if (clsGlobal.CurrentUser == null)
                return false;

            int currentRoleId = clsGlobal.CurrentUser.RoleID;

            // Admin can access all menus.
            if (currentRoleId == (int)UserRole.Admin)
                return true;

            foreach (UserRole role in allowedRoles)
            {
                if (currentRoleId == (int)role)
                    return true;
            }

            return false;
        }

        private void OpenIfAuthorized(Action openForm, params UserRole[] allowedRoles)
        {
            if (!CanAccessMenu(allowedRoles))
            {
                MessageBox.Show(
                    "You do not have permission to access this module.",
                    "Access Denied",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            openForm?.Invoke();
        }

        private string TranslateText(string english, string arabic)
        {
            return isArabic ? arabic : english;
        }
        private void ChangeDashboardLanguage(bool toggle = true)
        {
            if (toggle)
            {
                ClinicLanguageManager.SetLanguage(!ClinicLanguageManager.IsArabic);
            }

            isArabic = ClinicLanguageManager.IsArabic;

            TranslationClass.IsArabic = isArabic;

            if (btnTranslate != null)
            {
                btnTranslate.Text = isArabic ? "English" : "العربية";
            }

            TranslateSidebar();
            TranslateDashboardWelcome();
            TranslateRoleDashboard();
            TranslateModernHeader();

            ApplyDashboardLanguageLayout();
            ApplySidebarLanguageLayout();
            ApplyModernHeaderLayout();
            LayoutModernShell();
            modernDashboard?.PerformLayout();
        }
        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!IsDashboardActive())
                return;
            timer1.Interval = 1000;
            lblDateTime.Text = DateTime.Now.ToString();

            dashboardRefreshCounter++;

            // Refresh dashboard every 60 seconds
            if (dashboardRefreshCounter >= 60)
            {
                dashboardRefreshCounter = 0;

                try
                {
                    if (clsGlobal.CurrentUser == null)
                        return;

                    if (CanAccessMenu(UserRole.Admin))
                    {
                        // Existing Admin refresh - unchanged
                        dashboardStats = clsDashboard.GetDashboardStats();

                        if (dashboardStats != null)
                            UpdateDashboardStats();
                    }
                    else if (CanAccessMenu(UserRole.Doctor))
                    {
                        // Refresh logged-in Doctor statistics
                        int doctorID = clsDoctor.GetDoctorIDByPersonID(
                            clsGlobal.CurrentUser.PersonID);

                        if (doctorID > 0)
                        {
                            dashboardStats =
                                clsDashboard.GetDoctorDashboardStats(doctorID);

                            if (dashboardStats != null)
                                UpdateDoctorDashboardStats();
                        }

                        // Refresh Upcoming Appointments
                        RefreshDoctorUpcomingAppointments();
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine(
                        "Dashboard Refresh Error: " + ex.Message);
                }
            }
        }

        private void UpdateDashboardStats()
        {
            if (dashboardStats == null)
                return;

            if (lblTotalPatients != null)
                lblTotalPatients.Text = dashboardStats.TotalPatients.ToString("N0");

            if (lblTodayAppointments != null)
                lblTodayAppointments.Text = dashboardStats.TodayAppointments.ToString("N0");

            if (lblTodayRevenue != null)
                lblTodayRevenue.Text = dashboardStats.TodayRevenue.ToString("N2");

            if (lblActiveVisits != null)
                lblActiveVisits.Text = dashboardStats.ActiveVisits.ToString("N0");
            if (summaryAppointments != null) summaryAppointments.Text = dashboardStats.TodayAppointments.ToString("N0");
            if (summaryVisits != null) summaryVisits.Text = dashboardStats.ActiveVisits.ToString("N0");
            if (summaryRevenue != null) summaryRevenue.Text = dashboardStats.TodayRevenue.ToString("N2");
            if (modernDashboard != null) modernDashboard.Invalidate(true);
        }

        private void TranslateSidebar()
        {
            if (modernMenu == null) return;
            modernBrand.Text = TranslateText("✚  Clinic Management", "✚  إدارة العيادة");
            foreach (Control control in modernMenu.Controls)
            {
                string key = control.Tag as string;
                if (string.IsNullOrEmpty(key)) continue;
                string caption = TranslateAdminNav(key);
                if (control is Button button)
                {
                    button.Text = NavGlyph(key) + "    " + caption;
                    button.UseMnemonic = false;
                    button.RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No;
                    button.TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
                }
                else control.Text = caption;
            }
        }

        private void TranslateAdminGroup(Panel group)
        {
            foreach (Control control in group.Controls)
            {
                Button header = control as Button;
                if (header != null)
                {
                    string caption = header.Tag as string ?? "";
                    string translated = TranslateAdminNav(caption);
                    string symbol = caption == "Accounts" ? "▤" :
                        caption == "Vendors" ? "🛒" :
                        caption == "Inventory" ? "⬡" :
                        caption == "Reports" ? "▥" : "♙";
                    header.UseMnemonic = false;
                    header.Text = "   " + NavGlyph(caption) + "    " + translated + "  ▾";
                    header.TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
                    header.RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No;
                }
                FlowLayoutPanel submenu = control as FlowLayoutPanel;
                if (submenu != null)
                {
                    foreach (Control item in submenu.Controls)
                    {
                        Label sectionHeading = item as Label;
                        if (sectionHeading != null)
                        {
                            string headingKey = sectionHeading.Tag as string ?? sectionHeading.Text;
                            sectionHeading.Text = TranslateAdminNav(headingKey);
                            sectionHeading.TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
                            sectionHeading.RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No;
                            continue;
                        }
                        Button b = item as Button;
                        if (b == null) continue;
                        string english = b.Tag as string ?? "";
                        b.Text = isArabic
    ? TranslateAdminNav(english) + "  ─┤"
    : "│  ├─  " + TranslateAdminNav(english);
                        b.TextAlign = isArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
                        b.RightToLeft = isArabic ? RightToLeft.Yes : RightToLeft.No;
                    }
                }
            }
        }

        private string TranslateAdminNav(string english)
        {
            if (!isArabic) return english;
            switch (english)
            {
                case "Clinic Operations": return "عمليات العيادة";
                case "Management": return "الإدارة";
                case "Patient Management": return "إدارة المرضى";
                case "Pharmacy": return "الصيدلية";
                case "Clinic Services": return "خدمات العيادة";
                case "Administration": return "الإدارة";
                case "Accountant": return "المحاسبة";
                case "Employee": return "الموظفون";
                case "PettyCash": return "المصروفات النثرية";
                //case "Purchase": return "المشتريات";
                case "Vendor": return "الموردون";
                case "Reports": return "التقارير";
                case "Account Ledger": return "دفتر الأستاذ";
                case "Cost Center Summary": return "ملخص مراكز التكلفة";
                case "Trial Balance": return "ميزان المراجعة";
                case "Profit and Loss": return "الأرباح والخسائر";
                case "Purchase": return "المشتريات";
                case "Purchase by Vendor Summary": return "ملخص المشتريات حسب المورد";
                case "Accounts": return "الحسابات";
                case "Account Center": return "مركز الحسابات";
                case "Fixed Assets": return "الأصول الثابتة";
                case "Voucher": return "السندات";
                case "Prepaid": return "المدفوعات المقدمة";
                case "Petty Cash List": return "قائمة المصروفات النثرية";
                case "Vendors": return "الموردون";
                case "Vendor Center": return "مركز الموردين";
                case "Purchases Center": return "مركز المشتريات";
                case "Locations": return "المواقع";
                case "Receipts": return "الإيصالات";
                case "Purchase Invoice": return "فاتورة الشراء";
                case "Payment Voucher": return "سند صرف";
                case "Inventory": return "المخزون";
                case "Inventory Items": return "أصناف المخزون";
                case "Add New Item": return "إضافة صنف جديد";
                case "Item Category": return "فئات الأصناف";
                case "Item Unit": return "وحدات الأصناف";
                case "Inventory Center": return "مركز المخزون";
                case "Stock": return "المخزون";
                case "HR": return "الموارد البشرية";
                case "Human Resource": return "إدارة الموارد البشرية";
                case "Attendance": return "الحضور";
                case "Salary Sheet": return "كشف الرواتب";
                case "Leave Salary": return "راتب الإجازة";
                case "End Of Services": return "نهاية الخدمة";
                case "Loans": return "القروض";
                case "Final Settlement": return "التسوية النهائية";
                default: return TranslationClass.sidebarTranslations.TryGetValue(english, out string translated) ? translated : TranslationClass.Translate(english, true);
            }
        }

        private void TranslateDashboardWelcome()
        {
            if (modernGreeting == null || clsGlobal.CurrentUser == null)
                return;

            string roleName = clsGlobal.CurrentUser.RoleInfo != null
                ? clsGlobal.CurrentUser.RoleInfo.RoleName
                : string.Empty;

            string personName = clsGlobal.CurrentUser.PersonInfo != null
                ? clsGlobal.CurrentUser.PersonInfo.Name
                : string.Empty;

            string roleTitle;

            switch (roleName.Trim().ToLowerInvariant())
            {
                case "doctor":
                    roleTitle = isArabic ? "د." : "Dr.";
                    break;

                case "nurse":
                    roleTitle = isArabic ? "الممرضة" : "Nurse";
                    break;

                case "admin":
                case "administrator":
                    roleTitle = isArabic ? "مدير النظام" : "Admin";
                    break;

                case "receptionist":
                    roleTitle = isArabic ? "موظف الاستقبال" : "Receptionist";
                    break;

                case "cashier":
                    roleTitle = isArabic ? "أمين الصندوق" : "Cashier";
                    break;

                case "pharmacist":
                    roleTitle = isArabic ? "الصيدلي" : "Pharmacist";
                    break;

                default:
                    roleTitle = TranslationClass.Translate(roleName, isArabic);
                    break;
            }

            string welcome = TranslationClass.Translate("Welcome Back", isArabic);

            string displayName = string.IsNullOrWhiteSpace(personName)
                ? roleTitle
                : roleTitle + " " + personName;

            modernGreeting.Text = welcome + ", " + displayName;

            modernGreeting.RightToLeft = isArabic
                ? RightToLeft.Yes
                : RightToLeft.No;

            modernGreeting.TextAlign = isArabic
                ? ContentAlignment.MiddleRight
                : ContentAlignment.MiddleLeft;
        }

        private void TranslateRoleDashboard()
        {
            if (modernDashboard == null)
                return;

            TranslateRoleControls(modernDashboard);
        }

        private void TranslateRoleControls(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                string english = control.Tag as string;

                if (!string.IsNullOrWhiteSpace(english) &&
                    (control is Label || control is Button))
                {
                    string lookupText = english
                        .Replace("\r", "")
                        .Replace("\n", " ")
                        .Trim();

                    control.Text = TranslationClass.Translate(
                        lookupText, isArabic);
                }

                if (control.HasChildren)
                    TranslateRoleControls(control);
            }
        }
        private void TranslateModernHeader()
        {
            if (modernHeader == null || modernHeader.IsDisposed)
                return;

            foreach (Control control in modernHeader.Controls)
            {
                string english = control.Tag as string;

                if (string.IsNullOrWhiteSpace(english))
                    continue;

                string translated =
                    TranslationClass.Translate(english, isArabic);

                if (control is TextBox)
                {
                    TextBox textBox = (TextBox)control;

                    // Only translate the placeholder when the box is empty.
                    if (string.IsNullOrEmpty(textBox.Text))
                        textBox.Text = translated;

                    textBox.RightToLeft = isArabic
                        ? RightToLeft.Yes
                        : RightToLeft.No;
                }
                else if (control is Label || control is Button)
                {
                    control.Text = translated;

                    if (control is Label label)
                    {
                        label.TextAlign = isArabic
                            ? ContentAlignment.MiddleRight
                            : ContentAlignment.MiddleLeft;
                    }
                }
            }

            // Translate the logged-in role without changing its identity.
            if (modernUser != null &&
                clsGlobal.CurrentUser != null)
            {
                string roleName =
                    clsGlobal.CurrentUser.RoleInfo.RoleName;

                string translatedRole =
                    TranslationClass.Translate(roleName, isArabic);

                modernUser.Text = translatedRole;

                if (modernAccountRole != null) modernAccountRole.Text = translatedRole;
            }
        }

        private void ApplyDashboardLanguageLayout()
        {
            if (modernDashboard == null || modernDashboard.IsDisposed)
                return;

            modernDashboard.SuspendLayout();

            try
            {
                foreach (Control section in modernDashboard.Controls)
                {
                    // Mirror all TableLayoutPanel columns.
                    if (section is TableLayoutPanel table)
                    {
                        MirrorDashboardTable(table);
                    }

                    // Mirror manually positioned controls.
                    if (section is Panel panel && !(section is TableLayoutPanel))
                    {
                        MirrorDashboardPanel(panel);
                    }

                    ApplyDashboardTextAlignment(section);
                }
                foreach (Control section in modernDashboard.Controls)
                {
                    if (section is TableLayoutPanel table)
                    {
                        foreach (Control card in table.Controls)
                        {
                            if (card is Panel)
                            {
                                card.Width = card.Width + 1;
                                card.Width = card.Width - 1;
                            }
                        }
                    }
                }
            }
            finally
            {
                modernDashboard.ResumeLayout(true);
            }
        }

        // ---------------------------------------------------------
        // Mirror table columns without changing control events
        // ---------------------------------------------------------
        private void MirrorDashboardTable(TableLayoutPanel table)
        {
            table.SuspendLayout();

            try
            {
                var controls = table.Controls
                    .Cast<Control>()
                    .ToList();

                foreach (Control control in controls)
                {
                    if (!dashboardOriginalColumns.ContainsKey(control))
                    {
                        dashboardOriginalColumns[control] =
                            table.GetColumn(control);
                        dashboardOriginalRows[control] = table.GetRow(control);
                    }
                }

                foreach (Control control in controls)
                    if (!dashboardOriginalRows.ContainsKey(control))
                        dashboardOriginalRows[control] = table.GetRow(control);

                // Remove first so swapping columns cannot cause conflicts.
                foreach (Control control in controls)
                    table.Controls.Remove(control);

                foreach (Control control in controls)
                {
                    int originalColumn = dashboardOriginalColumns[control];

                    int targetColumn = isArabic
                        ? table.ColumnCount - 1 - originalColumn
                        : originalColumn;

                    int row = 0;

                    // Preserve original row using a separate dictionary.
                    if (!dashboardOriginalRows.ContainsKey(control))
                        dashboardOriginalRows[control] = table.GetRow(control);

                    row = dashboardOriginalRows[control];

                    table.Controls.Add(control, targetColumn, row);

                    MirrorNestedDashboardControls(control);
                }
            }
            finally
            {
                table.ResumeLayout(true);
            }
        }

        private readonly Dictionary<Control, int>
            dashboardOriginalRows = new Dictionary<Control, int>();
        private readonly Dictionary<Control, int>
            dashboardOriginalColumns = new Dictionary<Control, int>();

        private void MirrorNestedDashboardControls(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                if (child is TableLayoutPanel table)
                {
                    MirrorDashboardTable(table);
                }
                else
                {
                    MirrorNestedDashboardControls(child);
                }
            }
        }

        // ---------------------------------------------------------
        // Mirror manually positioned controls inside panels
        // ---------------------------------------------------------
        private readonly Dictionary<Control, int>
            dashboardOriginalLeft = new Dictionary<Control, int>();

        private void MirrorDashboardPanel(Panel panel)
        {
            panel.SuspendLayout();

            try
            {
                foreach (Control control in panel.Controls)
                {
                    // Docked controls are managed by WinForms.
                    if (control.Dock != DockStyle.None)
                    {
                        if (control is FlowLayoutPanel flow)
                        {
                            flow.FlowDirection = isArabic
                                ? FlowDirection.RightToLeft
                                : FlowDirection.LeftToRight;
                        }

                        continue;
                    }

                    if (control == modernGreeting || control.Tag as string == "Here's what's happening in your clinic today." || control.Tag as string == "✚")
                        continue;
                    if (!dashboardOriginalLeft.ContainsKey(control))
                    {
                        dashboardOriginalLeft[control] = control.Left;
                    }

                    int englishLeft = dashboardOriginalLeft[control];

                    control.Left = isArabic
                        ? panel.ClientSize.Width - englishLeft - control.Width
                        : englishLeft;
                }
            }
            finally
            {
                panel.ResumeLayout(true);
            }
        }

        // ---------------------------------------------------------
        // Text alignment
        // ---------------------------------------------------------
        private void ApplyDashboardTextAlignment(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Label label)
                {
                    label.RightToLeft = isArabic
                        ? RightToLeft.Yes
                        : RightToLeft.No;

                    if (label.TextAlign != ContentAlignment.MiddleCenter &&
                        label.TextAlign != ContentAlignment.TopCenter &&
                        label.TextAlign != ContentAlignment.BottomCenter)
                    {
                        label.TextAlign = isArabic
                            ? ContentAlignment.MiddleRight
                            : ContentAlignment.MiddleLeft;
                    }

                    if (label.Dock == DockStyle.Top &&
                        label.Parent is Panel)
                    {
                        label.Padding = isArabic
                            ? new Padding(0, 5, 17, 0)
                            : new Padding(17, 5, 0, 0);
                    }
                }
                else if (control is Button button)
                {
                    button.RightToLeft = isArabic
                        ? RightToLeft.Yes
                        : RightToLeft.No;
                }

                if (control is FlowLayoutPanel flow)
                {
                    if (flow.FlowDirection == FlowDirection.LeftToRight ||
                        flow.FlowDirection == FlowDirection.RightToLeft)
                    {
                        flow.FlowDirection = isArabic
                            ? FlowDirection.RightToLeft
                            : FlowDirection.LeftToRight;
                    }
                }

                if (control.HasChildren)
                    ApplyDashboardTextAlignment(control);
            }
        }
        public static void openChildForm(Form frm)
        {
            // new dialog form
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.ShowDialog();
        }

        public static void LoadFormIntoPanel(Form frm)
        {
            openChildForm(frm);
        }

        // Added navigation only. Existing sidebar design and role rules remain unchanged.
        private void BindMigratedAdminSubmenus()
        {
            if (modernSidebar == null ||
                clsGlobal.CurrentUser == null ||
                clsGlobal.CurrentUser.RoleID != (int)UserRole.Admin)
                return;

            var forms = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    { "Account Ledger", "frmAccountLedger" },
                    { "Cost Center Summary", "frmCostCenterSummary" },
                    { "Trial Balance", "MasterTrialBalance" },
                    { "Profit and Loss", "ProfitandLossReport" },
                    { "Purchase by Vendor Summary", "frmPurchaseByVendorSummary" },
                    { "Account Center", "MasterChartOfAccount" },
                    { "Fixed Assets", "MasterFixedAssets" },
                    { "Voucher", "MasterJournalVoucher" },
                    { "Prepaid", "MasterAdvancePaymentVoucher" },
                    { "Petty Cash List", "MasterPettyCash" },
                    { "Vendor Center", "MasterVendor" },
                    { "Purchases Center", "MasterPurchases" },
                    { "Payment Voucher", "MasterPaymentVoucher" },
                    { "Inventory Items", "MasterInventory" },
                    { "Add New Item", "frmViewItem" },
                    { "Item Category", "MasterItemCategory" },
                    { "Item Unit", "MasterItemUnit" },
                    { "Human Resource", "MasterEmployee" },
                    { "Attendance", "MasterAttendanceSheet" },
                    { "Salary Sheet", "frmSalarySheet" },
                    { "Leave Salary", "frmLeaveSalary" },
                    { "End Of Services", "frmEndOfService" },
                    { "Loans", "MasterLoan" },
                    { "Final Settlement", "MasterFinalSettlement" }
                };

            foreach (var entry in forms)
            {
                string target = entry.Value;
                sidebarActions[entry.Key] = () => OpenMigratedAdminForm(target);
            }
        }
        private void RemoveProfitAndLossDetailMenu()
        {
            if (modernSidebar == null)
                return;

            foreach (Control container in modernSidebar.Controls)
            {
                foreach (Control menu in container.Controls)
                {
                    RemoveProfitAndLossDetailRecursive(menu);
                }
            }
        }

        private void RemoveProfitAndLossDetailRecursive(Control parent)
        {
            foreach (Control control in parent.Controls.Cast<Control>().ToList())
            {
                if (control is Button button &&
                    (button.Tag as string == "Profit and Loss Detail" ||
                     button.AccessibleDescription == "ProfitandLossDetailReport"))
                {
                    parent.Controls.Remove(button);
                    button.Dispose();
                    continue;
                }

                RemoveProfitAndLossDetailRecursive(control);
            }
        }
        private void ApplySidebarLanguageLayout()
        {
            if (modernSidebar == null || modernRoot == null)
                return;

            modernRoot.SuspendLayout();
            modernSidebar.SuspendLayout();

            try
            {
                // Arabic: sidebar on right.
                // English: sidebar on left.
                modernSidebar.Dock = DockStyle.None;

                modernSidebar.RightToLeft = isArabic
                    ? RightToLeft.Yes
                    : RightToLeft.No;

                foreach (Control container in modernSidebar.Controls)
                {
                    FlowLayoutPanel menu = container as FlowLayoutPanel;

                    if (menu == null)
                        continue;

                    menu.RightToLeft = isArabic
                        ? RightToLeft.Yes
                        : RightToLeft.No;

                    menu.Padding = new Padding(8);

                    foreach (Control control in menu.Controls)
                    {
                        if (control is Button button)
                        {
                            button.TextAlign = isArabic
                                ? ContentAlignment.MiddleRight
                                : ContentAlignment.MiddleLeft;
                        }

                        if (control is Label label)
                        {
                            label.TextAlign = isArabic
                                ? ContentAlignment.MiddleRight
                                : ContentAlignment.MiddleLeft;
                        }

                        if (control is Panel group &&
                            group.Name.StartsWith("adminGroup"))
                        {
                            foreach (Control child in group.Controls)
                            {
                                if (child is Button header)
                                {
                                    header.TextAlign = isArabic
                                        ? ContentAlignment.MiddleRight
                                        : ContentAlignment.MiddleLeft;
                                }

                                if (child is FlowLayoutPanel submenu)
                                {
                                    submenu.RightToLeft = isArabic
                                        ? RightToLeft.Yes
                                        : RightToLeft.No;

                                    submenu.Padding = isArabic
                                        ? new Padding(0, 5, 15, 5)
                                        : new Padding(15, 5, 0, 5);

                                    foreach (Control item in submenu.Controls)
                                    {
                                        if (item is Button subButton)
                                        {
                                            subButton.TextAlign = isArabic
                                                ? ContentAlignment.MiddleRight
                                                : ContentAlignment.MiddleLeft;
                                        }

                                        if (item is Label subLabel)
                                        {
                                            subLabel.TextAlign = isArabic
                                                ? ContentAlignment.MiddleRight
                                                : ContentAlignment.MiddleLeft;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                // Preserve the full-width header above both sidebar and content.
                LayoutModernShell();
                foreach (FlowLayoutPanel menu in modernSidebar.Controls.OfType<FlowLayoutPanel>())
                    SizeModernMenu(menu);
            }
            finally
            {
                modernSidebar.ResumeLayout(true);
                modernRoot.ResumeLayout(true);
            }
        }
        private void ApplyModernHeaderLayout()
        {
            PositionTranslateButton();
            PositionAccountHeader();
        }

        private void ApplyDashboardRoleVisibility()
        {
            if (clsGlobal.CurrentUser == null || modernDashboard == null)
                return;

            bool isAdmin =
                clsGlobal.CurrentUser.RoleID == (int)UserRole.Admin;

            bool isDoctor =
                clsGlobal.CurrentUser.RoleID == (int)UserRole.Doctor;

            // Hide existing global statistics for non-admin users.
            foreach (Control control in GetAllDashboardControls(modernDashboard))
            {
                if (!(control is Label label))
                    continue;

                string title = (label.Tag as string ?? label.Text)
                    .Trim()
                    .ToLowerInvariant();

                if (title == "total patients" ||
                    title == "today's revenue" ||
                    title == "today's appointments" ||
                    title == "active visits")
                {
                    // Hide the card containing this title.
                    Control card = label.Parent;

                    if (card != null && card != modernDashboard)
                        card.Visible = isAdmin;
                }
            }
            ApplyClinicalPatientMenuVisibility();
            // Doctor and other staff dashboards should use
            // their own role-specific cards, not global statistics.
        }

        private System.Collections.Generic.IEnumerable<Control>
            GetAllDashboardControls(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;

                foreach (Control nested in GetAllDashboardControls(child))
                    yield return nested;
            }
        }

        private void OpenMigratedAdminForm(string className)
        {
            OpenIfAuthorized(() =>
            {
                try
                {
                    var matches = AppDomain.CurrentDomain.GetAssemblies()
                        .SelectMany(assembly =>
                        {
                            try
                            {
                                return assembly.GetTypes();
                            }
                            catch (System.Reflection.ReflectionTypeLoadException ex)
                            {
                                return ex.Types.Where(t => t != null);
                            }
                        })
                        .Where(t =>
                            t != null &&
                            t.Name.Equals(className, StringComparison.Ordinal) &&
                            typeof(Form).IsAssignableFrom(t) &&
                            !t.IsAbstract)
                        .ToList();

                    if (matches.Count != 1)
                    {
                        MessageBox.Show(
                            matches.Count == 0
                                ? "Form not found: " + className
                                : "Multiple forms named " + className +
                                  ". Specify its namespace.",
                            "Navigation",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    Type formType = matches[0];

                    // Transactions: the journal supports a parameterless Reports entry point.
                    // Transactions report requires transaction ID and type.
                    if (formType.Name == "MasterTransactionJournal")
                    {
                        using (Form report = (Form)Activator.CreateInstance(
                            formType, new object[] { "", "" }))
                        {
                            report.StartPosition = FormStartPosition.CenterParent;
                            report.ShowDialog(this);
                        }

                        return;
                    }

                    // Profit and Loss Detail requires report type and date parameters.
                    if (formType.Name == "ProfitandLossDetailReport")
                    {
                        using (Form report = (Form)Activator.CreateInstance(
                            formType, new object[] { "detail", "", "" }))
                        {
                            report.StartPosition = FormStartPosition.CenterParent;
                            report.ShowDialog(this);
                        }

                        return;
                    }

                    // Profit and Loss and Balance Sheet require a report type.
                    if (formType.Name == "ProfitandLossReport" ||
                        formType.Name == "frmBalanceSheetReport")
                    {
                        using (Form report = (Form)Activator.CreateInstance(
                            formType, new object[] { "standard" }))
                        {
                            report.StartPosition = FormStartPosition.CenterParent;
                            report.ShowDialog(this);
                        }

                        return;
                    }

                    // Transactions report requires transaction ID and type.
                    // Empty values represent navigation without a selected transaction;
                    // verify that the target form supports this mode.
                    if (formType.Name == "MasterTransactionJournal")
                    {
                        using (Form report = (Form)Activator.CreateInstance(
                            formType, new object[] { "", "" }))
                        {
                            report.StartPosition = FormStartPosition.CenterParent;
                            report.ShowDialog(this);
                        }

                        return;
                    }

                    // Existing navigation logic remains unchanged.
                    var constructor = formType.GetConstructor(Type.EmptyTypes);

                    Form form = null;

                    if (constructor != null)
                    {
                        form = (Form)constructor.Invoke(null);
                    }
                    else
                    {
                        // Try a public constructor where every parameter is optional.
                        var optionalConstructor = formType
                            .GetConstructors()
                            .FirstOrDefault(c =>
                                c.GetParameters().All(p => p.IsOptional));

                        if (optionalConstructor != null)
                        {
                            object[] parameters = optionalConstructor
                                .GetParameters()
                                .Select(p => p.DefaultValue)
                                .ToArray();

                            form = (Form)optionalConstructor.Invoke(parameters);
                        }
                    }

                    if (form == null)
                    {
                        var constructors = formType.GetConstructors()
                            .Select(c =>
                                "(" + string.Join(", ",
                                    c.GetParameters().Select(p =>
                                        p.ParameterType.Name + " " + p.Name)) + ")");

                        MessageBox.Show(
                            "Cannot open: " + className +
                            Environment.NewLine +
                            Environment.NewLine +
                            "This form requires constructor parameters." +
                            Environment.NewLine +
                            Environment.NewLine +
                            "Available constructors:" +
                            Environment.NewLine +
                            string.Join(Environment.NewLine, constructors),
                            "Form Constructor Required",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    using (form)
                    {
                        form.StartPosition = FormStartPosition.CenterParent;
                        form.ShowDialog(this);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        ex.ToString(),
                        "Unable to Open Form",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }

            }, UserRole.Admin);
        }
        private void ApplyClinicalPatientMenuVisibility()
        {
            if (clsGlobal.CurrentUser == null || modernSidebar == null)
                return;

            int roleID = clsGlobal.CurrentUser.RoleID;

            bool isClinicalUser =
                roleID == (int)UserRole.Doctor ||
                roleID == (int)UserRole.Nurse;

            foreach (Control control in modernSidebar.Controls)
                ApplyPatientMenuVisibilityRecursive(control, isClinicalUser);
        }

        private void ApplyPatientMenuVisibilityRecursive(Control parent, bool isClinicalUser)
        {
            foreach (Control control in parent.Controls)
            {
                string menuText = control.Tag as string ?? "";

                if (isClinicalUser &&
                    (menuText == "Appointments" || menuText == "Visits"))
                {
                    control.Visible = false;
                }

                if (control.HasChildren)
                    ApplyPatientMenuVisibilityRecursive(control, isClinicalUser);
            }
        }
    }
}
