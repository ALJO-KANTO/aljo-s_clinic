using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Clinic.Login
{
    partial class frmLogin
    {
        private Label lblBrand;
        private Label lblUserCaption;
        private Label lblPasswordCaption;
        private IContainer components = null;
        private SplitContainer splitContainer1;
        private ClinicGradientPanel leftPanel, rightPanel;
        private ClinicRoundedPanel loginCard, passwordField;
        private Label lblWelcome, lblSystem, lblSlogan, lblVersion, lblLoginTitle, lblSubtitle;
        private Label lblAppointmentsTitle, lblAppointmentsDesc;
        private Label lblPatientsTitle, lblPatientsDesc;
        private Label lblReportsTitle, lblReportsDesc;
        private Label lblNewUser, lblForgot, lblEye;
        private TextBox txtUserName, txtPassword;
        private CheckBox chkRememberMe;
        private ClinicGradientButton btnLogin;
        private ClinicOutlineButton btnRegister;
        private Button btnClose;
        private ErrorProvider errorProvider1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblBrand = new System.Windows.Forms.Label();
            this.lblUserCaption = new System.Windows.Forms.Label();
            this.lblPasswordCaption = new System.Windows.Forms.Label();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLogin));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.leftPanel = new Clinic.Login.ClinicGradientPanel();
            this.lblVersion = new System.Windows.Forms.Label();
            this.lblReportsDesc = new System.Windows.Forms.Label();
            this.lblReportsTitle = new System.Windows.Forms.Label();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new Clinic.Login.ClinicQualityPictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.lblSystem = new System.Windows.Forms.Label();
            this.lblSlogan = new System.Windows.Forms.Label();
            this.lblAppointmentsTitle = new System.Windows.Forms.Label();
            this.lblAppointmentsDesc = new System.Windows.Forms.Label();
            this.lblPatientsTitle = new System.Windows.Forms.Label();
            this.lblPatientsDesc = new System.Windows.Forms.Label();
            this.rightPanel = new Clinic.Login.ClinicGradientPanel();
            this.btnClose = new System.Windows.Forms.Button();
            this.loginCard = new Clinic.Login.ClinicRoundedPanel();
            this.btnRegister = new Clinic.Login.ClinicOutlineButton();
            this.lblNewUser = new System.Windows.Forms.Label();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.lblLoginTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.userField = new Clinic.Login.ClinicRoundedPanel();
            this.picUser = new System.Windows.Forms.PictureBox();
            this.txtUserName = new System.Windows.Forms.TextBox();
            this.passwordField = new Clinic.Login.ClinicRoundedPanel();
            this.picLock = new System.Windows.Forms.PictureBox();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.lblEye = new System.Windows.Forms.Label();
            this.chkRememberMe = new System.Windows.Forms.CheckBox();
            this.lblForgot = new System.Windows.Forms.Label();
            this.btnLogin = new Clinic.Login.ClinicGradientButton();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.leftPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.rightPanel.SuspendLayout();
            this.loginCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.userField.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUser)).BeginInit();
            this.passwordField.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLock)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            this.lblBrand.Name = "lblBrand";
            this.lblBrand.Text = "+  CLINIC";
            this.lblBrand.Font = new System.Drawing.Font("Segoe UI", 19F, System.Drawing.FontStyle.Bold);
            this.lblBrand.ForeColor = System.Drawing.Color.FromArgb(18, 139, 160);
            this.lblBrand.Location = new System.Drawing.Point(45, 23);
            this.lblBrand.Size = new System.Drawing.Size(250, 42);
            this.lblUserCaption.Name = "lblUserCaption";
            this.lblUserCaption.Text = "Username";
            this.lblUserCaption.Location = new System.Drawing.Point(35, 113);
            this.lblUserCaption.Size = new System.Drawing.Size(440, 24);
            this.lblUserCaption.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblUserCaption.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            this.lblPasswordCaption.Name = "lblPasswordCaption";
            this.lblPasswordCaption.Text = "Password";
            this.lblPasswordCaption.Location = new System.Drawing.Point(35, 208);
            this.lblPasswordCaption.Size = new System.Drawing.Size(440, 24);
            this.lblPasswordCaption.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPasswordCaption.ForeColor = System.Drawing.Color.FromArgb(51, 65, 85);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.IsSplitterFixed = true;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.rightPanel);
            this.splitContainer1.Panel1MinSize = 0;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.leftPanel);
            this.splitContainer1.Panel2MinSize = 0;
            this.splitContainer1.Size = new System.Drawing.Size(1200, 640);
            this.splitContainer1.SplitterDistance = 530;
            this.splitContainer1.SplitterWidth = 1;
            this.splitContainer1.TabIndex = 0;
            // 
            // leftPanel
            // 
            this.leftPanel.BackColor = System.Drawing.Color.FromArgb(234, 246, 242);
            this.leftPanel.Controls.Add(this.pictureBox2);
            this.leftPanel.Controls.Add(this.lblVersion);
            this.leftPanel.Controls.Add(this.lblReportsDesc);
            this.leftPanel.Controls.Add(this.lblReportsTitle);
            this.leftPanel.Controls.Add(this.pictureBox6);
            this.leftPanel.Controls.Add(this.pictureBox5);
            this.leftPanel.Controls.Add(this.pictureBox3);
            this.leftPanel.Controls.Add(this.pictureBox1);
            this.leftPanel.Controls.Add(this.lblWelcome);
            this.leftPanel.Controls.Add(this.lblSystem);
            this.leftPanel.Controls.Add(this.lblSlogan);
            this.leftPanel.Controls.Add(this.lblAppointmentsTitle);
            this.leftPanel.Controls.Add(this.lblAppointmentsDesc);
            this.leftPanel.Controls.Add(this.lblPatientsTitle);
            this.leftPanel.Controls.Add(this.lblPatientsDesc);
            this.leftPanel.Decorate = false;
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftPanel.EndColor = System.Drawing.Color.FromArgb(234, 246, 242);
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Size = new System.Drawing.Size(669, 640);
            this.leftPanel.StartColor = System.Drawing.Color.FromArgb(234, 246, 242);
            this.leftPanel.TabIndex = 0;
            // 
            // lblVersion
            // 
            this.lblVersion.BackColor = System.Drawing.Color.Transparent;
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(82, 108, 105);
            this.lblVersion.Location = new System.Drawing.Point(44, 604);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(220, 25);
            this.lblVersion.TabIndex = 14;
            this.lblVersion.Text = "Version 1.0";
            this.lblVersion.Visible = false;
            // 
            // lblReportsDesc
            // 
            this.lblReportsDesc.BackColor = System.Drawing.Color.Transparent;
            this.lblReportsDesc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblReportsDesc.ForeColor = System.Drawing.Color.FromArgb(82, 108, 105);
            this.lblReportsDesc.Location = new System.Drawing.Point(44, 511);
            this.lblReportsDesc.Name = "lblReportsDesc";
            this.lblReportsDesc.Size = new System.Drawing.Size(420, 28);
            this.lblReportsDesc.TabIndex = 13;
            this.lblReportsDesc.Text = "Insights for improved care";
            this.lblReportsDesc.Visible = false;
            // 
            // lblReportsTitle
            // 
            this.lblReportsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblReportsTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblReportsTitle.ForeColor = System.Drawing.Color.FromArgb(18, 61, 56);
            this.lblReportsTitle.Location = new System.Drawing.Point(44, 482);
            this.lblReportsTitle.Name = "lblReportsTitle";
            this.lblReportsTitle.Size = new System.Drawing.Size(420, 28);
            this.lblReportsTitle.TabIndex = 12;
            this.lblReportsTitle.Text = "Reports & Analytics";
            this.lblReportsTitle.Visible = false;
            // 
            // pictureBox6
            // 
            this.pictureBox6.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox6.BackgroundImage = null;
            this.pictureBox6.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox6.Location = new System.Drawing.Point(85, 550);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(56, 43);
            this.pictureBox6.TabIndex = 19;
            this.pictureBox6.TabStop = false;
            this.pictureBox6.Visible = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox5.BackgroundImage = null;
            this.pictureBox5.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox5.Location = new System.Drawing.Point(85, 496);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(56, 43);
            this.pictureBox5.TabIndex = 18;
            this.pictureBox5.TabStop = false;
            this.pictureBox5.Visible = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox3.BackgroundImage = null;
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox3.Location = new System.Drawing.Point(371, 35);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(213, 152);
            this.pictureBox3.TabIndex = 17;
            this.pictureBox3.TabStop = false;
            this.pictureBox3.Visible = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::Clinic.Properties.Resources.ClinicLoginPhoto;
            this.pictureBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(669, 640);
            this.pictureBox2.TabIndex = 16;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Visible = true;
            // 
            // pictureBox1
            // 
            this.pictureBox1.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox1.BackgroundImage = null;
            this.pictureBox1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox1.Location = new System.Drawing.Point(85, 447);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(56, 43);
            this.pictureBox1.TabIndex = 15;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Visible = false;
            // 
            // lblWelcome
            // 
            this.lblWelcome.BackColor = System.Drawing.Color.Transparent;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 19F);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(18, 139, 160);
            this.lblWelcome.Location = new System.Drawing.Point(42, 95);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(420, 40);
            this.lblWelcome.TabIndex = 2;
            this.lblWelcome.Text = "Welcome To";
            this.lblWelcome.Visible = false;
            // 
            // lblSystem
            // 
            this.lblSystem.BackColor = System.Drawing.Color.Transparent;
            this.lblSystem.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold);
            this.lblSystem.ForeColor = System.Drawing.Color.FromArgb(18, 61, 56);
            this.lblSystem.Location = new System.Drawing.Point(40, 140);
            this.lblSystem.Name = "lblSystem";
            this.lblSystem.Size = new System.Drawing.Size(440, 100);
            this.lblSystem.TabIndex = 3;
            this.lblSystem.Text = "Clinic Management\nSystem";
            this.lblSystem.Visible = false;
            // 
            // lblSlogan
            // 
            this.lblSlogan.BackColor = System.Drawing.Color.Transparent;
            this.lblSlogan.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblSlogan.ForeColor = System.Drawing.Color.FromArgb(82, 108, 105);
            this.lblSlogan.Location = new System.Drawing.Point(44, 253);
            this.lblSlogan.Name = "lblSlogan";
            this.lblSlogan.Size = new System.Drawing.Size(420, 55);
            this.lblSlogan.TabIndex = 4;
            this.lblSlogan.Text = "PROFESSIONAL CARE   |   BETTER HEALTH   |   BRIGHTER TOMORROW";
            this.lblSlogan.Visible = false;
            // 
            // lblAppointmentsTitle
            // 
            this.lblAppointmentsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblAppointmentsTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblAppointmentsTitle.ForeColor = System.Drawing.Color.FromArgb(18, 61, 56);
            this.lblAppointmentsTitle.Location = new System.Drawing.Point(44, 330);
            this.lblAppointmentsTitle.Name = "lblAppointmentsTitle";
            this.lblAppointmentsTitle.Size = new System.Drawing.Size(420, 28);
            this.lblAppointmentsTitle.TabIndex = 6;
            this.lblAppointmentsTitle.Text = "Manage Appointments";
            this.lblAppointmentsTitle.Visible = false;
            // 
            // lblAppointmentsDesc
            // 
            this.lblAppointmentsDesc.BackColor = System.Drawing.Color.Transparent;
            this.lblAppointmentsDesc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblAppointmentsDesc.ForeColor = System.Drawing.Color.FromArgb(82, 108, 105);
            this.lblAppointmentsDesc.Location = new System.Drawing.Point(44, 359);
            this.lblAppointmentsDesc.Name = "lblAppointmentsDesc";
            this.lblAppointmentsDesc.Size = new System.Drawing.Size(420, 28);
            this.lblAppointmentsDesc.TabIndex = 7;
            this.lblAppointmentsDesc.Text = "Efficient scheduling for better service";
            this.lblAppointmentsDesc.Visible = false;
            // 
            // lblPatientsTitle
            // 
            this.lblPatientsTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblPatientsTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblPatientsTitle.ForeColor = System.Drawing.Color.FromArgb(18, 61, 56);
            this.lblPatientsTitle.Location = new System.Drawing.Point(44, 406);
            this.lblPatientsTitle.Name = "lblPatientsTitle";
            this.lblPatientsTitle.Size = new System.Drawing.Size(420, 28);
            this.lblPatientsTitle.TabIndex = 9;
            this.lblPatientsTitle.Text = "Patient Management";
            this.lblPatientsTitle.Visible = false;
            // 
            // lblPatientsDesc
            // 
            this.lblPatientsDesc.BackColor = System.Drawing.Color.Transparent;
            this.lblPatientsDesc.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblPatientsDesc.ForeColor = System.Drawing.Color.FromArgb(82, 108, 105);
            this.lblPatientsDesc.Location = new System.Drawing.Point(44, 435);
            this.lblPatientsDesc.Name = "lblPatientsDesc";
            this.lblPatientsDesc.Size = new System.Drawing.Size(420, 28);
            this.lblPatientsDesc.TabIndex = 10;
            this.lblPatientsDesc.Text = "Comprehensive patient records";
            this.lblPatientsDesc.Visible = false;
            // 
            // rightPanel
            // 
            this.rightPanel.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.rightPanel.Controls.Add(this.lblBrand);
            this.rightPanel.Controls.Add(this.btnClose);
            this.rightPanel.Controls.Add(this.loginCard);
            this.rightPanel.Decorate = false;
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.EndColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.rightPanel.Location = new System.Drawing.Point(0, 0);
            this.rightPanel.Name = "rightPanel";
            this.rightPanel.Size = new System.Drawing.Size(530, 640);
            this.rightPanel.StartColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.rightPanel.TabIndex = 0;
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnClose.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.CausesValidation = false;
            this.btnClose.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.btnClose.Location = new System.Drawing.Point(486, 24);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(34, 34);
            this.btnClose.TabIndex = 0;
            this.btnClose.Text = "×";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // loginCard
            // 
            this.loginCard.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.loginCard.BorderColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.loginCard.Controls.Add(this.lblUserCaption);
            this.loginCard.Controls.Add(this.lblPasswordCaption);
            this.loginCard.Controls.Add(this.btnRegister);
            this.loginCard.Controls.Add(this.lblNewUser);
            this.loginCard.Controls.Add(this.pictureBox4);
            this.loginCard.Controls.Add(this.lblLoginTitle);
            this.loginCard.Controls.Add(this.lblSubtitle);
            this.loginCard.Controls.Add(this.userField);
            this.loginCard.Controls.Add(this.passwordField);
            this.loginCard.Controls.Add(this.chkRememberMe);
            this.loginCard.Controls.Add(this.lblForgot);
            this.loginCard.Controls.Add(this.btnLogin);
            this.loginCard.CornerRadius = 12;
            this.loginCard.Location = new System.Drawing.Point(10, 86);
            this.loginCard.Name = "loginCard";
            this.loginCard.Size = new System.Drawing.Size(510, 520);
            this.loginCard.TabIndex = 1;
            // 
            // btnRegister
            // 
            this.btnRegister.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.btnRegister.CornerRadius = 10;
            this.btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRegister.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(124)))), ((int)(((byte)(173)))));
            this.btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRegister.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnRegister.ForeColor = System.Drawing.Color.FromArgb(18, 139, 160);
            this.btnRegister.Location = new System.Drawing.Point(35, 451);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(440, 48);
            this.btnRegister.TabIndex = 4;
            this.btnRegister.Text = "✚  Register Account";
            this.btnRegister.UseVisualStyleBackColor = false;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // lblNewUser
            // 
            this.lblNewUser.BackColor = System.Drawing.Color.Transparent;
            this.lblNewUser.Font = new System.Drawing.Font("Segoe UI", 10.5F);
            this.lblNewUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(109)))), ((int)(((byte)(138)))), ((int)(((byte)(160)))));
            this.lblNewUser.Location = new System.Drawing.Point(35, 412);
            this.lblNewUser.Name = "lblNewUser";
            this.lblNewUser.Size = new System.Drawing.Size(440, 34);
            this.lblNewUser.TabIndex = 6;
            this.lblNewUser.Text = "New to the system?";
            this.lblNewUser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pictureBox4
            // 
            this.pictureBox4.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox4.BackgroundImage = null;
            this.pictureBox4.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox4.Location = new System.Drawing.Point(246, 16);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(153, 101);
            this.pictureBox4.TabIndex = 18;
            this.pictureBox4.TabStop = false;
            this.pictureBox4.Visible = false;
            // 
            // lblLoginTitle
            // 
            this.lblLoginTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblLoginTitle.Font = new System.Drawing.Font("Segoe UI", 27F, System.Drawing.FontStyle.Bold);
            this.lblLoginTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(27)))), ((int)(((byte)(52)))));
            this.lblLoginTitle.Location = new System.Drawing.Point(35, 12);
            this.lblLoginTitle.Name = "lblLoginTitle";
            this.lblLoginTitle.Size = new System.Drawing.Size(440, 54);
            this.lblLoginTitle.TabIndex = 1;
            this.lblLoginTitle.Text = "Welcome back";
            this.lblLoginTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(71, 85, 105);
            this.lblSubtitle.Location = new System.Drawing.Point(35, 65);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(440, 36);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Access your clinic management system";
            this.lblSubtitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // userField
            // 
            this.userField.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.userField.BorderColor = System.Drawing.Color.FromArgb(160, 178, 191);
            this.userField.Controls.Add(this.picUser);
            this.userField.Controls.Add(this.txtUserName);
            this.userField.CornerRadius = 8;
            this.userField.Location = new System.Drawing.Point(35, 139);
            this.userField.Name = "userField";
            this.userField.Size = new System.Drawing.Size(440, 54);
            this.userField.TabIndex = 3;
            // 
            // picUser
            // 
            this.picUser.BackColor = System.Drawing.Color.Transparent;
            this.picUser.BackgroundImage = null;
            this.picUser.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.picUser.Location = new System.Drawing.Point(20, 20);
            this.picUser.Name = "picUser";
            this.picUser.Size = new System.Drawing.Size(54, 33);
            this.picUser.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picUser.TabIndex = 0;
            this.picUser.TabStop = false;
            this.picUser.Visible = false;
            // 
            // txtUserName
            // 
            this.txtUserName.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtUserName.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtUserName.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtUserName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(55)))), ((int)(((byte)(79)))));
            this.txtUserName.Location = new System.Drawing.Point(18, 15);
            this.txtUserName.Name = "txtUserName";
            this.txtUserName.Size = new System.Drawing.Size(400, 28);
            this.txtUserName.TabIndex = 0;
            this.txtUserName.Validating += new System.ComponentModel.CancelEventHandler(this.TextBoxValiditin);
            // 
            // passwordField
            // 
            this.passwordField.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.passwordField.BorderColor = System.Drawing.Color.FromArgb(160, 178, 191);
            this.passwordField.Controls.Add(this.picLock);
            this.passwordField.Controls.Add(this.txtPassword);
            this.passwordField.Controls.Add(this.lblEye);
            this.passwordField.CornerRadius = 8;
            this.passwordField.Location = new System.Drawing.Point(35, 234);
            this.passwordField.Name = "passwordField";
            this.passwordField.Size = new System.Drawing.Size(440, 54);
            this.passwordField.TabIndex = 4;
            // 
            // picLock
            // 
            this.picLock.BackColor = System.Drawing.Color.Transparent;
            this.picLock.BackgroundImage = null;
            this.picLock.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.picLock.Location = new System.Drawing.Point(20, 19);
            this.picLock.Name = "picLock";
            this.picLock.Size = new System.Drawing.Size(54, 33);
            this.picLock.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.picLock.TabIndex = 0;
            this.picLock.TabStop = false;
            this.picLock.Visible = false;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(255, 255, 255);
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 13F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(55)))), ((int)(((byte)(79)))));
            this.txtPassword.Location = new System.Drawing.Point(18, 15);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(350, 28);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.UseSystemPasswordChar = true;
            this.txtPassword.Validating += new System.ComponentModel.CancelEventHandler(this.TextBoxValiditin);
            // 
            // lblEye
            // 
            this.lblEye.BackColor = System.Drawing.Color.Transparent;
            this.lblEye.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblEye.Font = new System.Drawing.Font("Segoe UI", 18F);
            this.lblEye.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(112)))), ((int)(((byte)(135)))));
            this.lblEye.Location = new System.Drawing.Point(389, 5);
            this.lblEye.Name = "lblEye";
            this.lblEye.Size = new System.Drawing.Size(43, 44);
            this.lblEye.TabIndex = 2;
            this.lblEye.Text = "◉";
            this.lblEye.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblEye.Click += new System.EventHandler(this.lblEye_Click);
            // 
            // chkRememberMe
            // 
            this.chkRememberMe.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.chkRememberMe.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(48)))), ((int)(((byte)(70)))));
            this.chkRememberMe.Location = new System.Drawing.Point(35, 300);
            this.chkRememberMe.Name = "chkRememberMe";
            this.chkRememberMe.Size = new System.Drawing.Size(205, 32);
            this.chkRememberMe.TabIndex = 2;
            this.chkRememberMe.Text = "Remember Me";
            // 
            //// lblForgot
            //// 
            //this.lblForgot.BackColor = System.Drawing.Color.Transparent;
            //this.lblForgot.Font = new System.Drawing.Font("Segoe UI", 11F);
            //this.lblForgot.ForeColor = System.Drawing.Color.FromArgb(18, 139, 160);
            //this.lblForgot.Location = new System.Drawing.Point(255, 300);
            //this.lblForgot.Name = "lblForgot";
            //this.lblForgot.Size = new System.Drawing.Size(220, 32);
            //this.lblForgot.TabIndex = 5;
            //this.lblForgot.Text = "Forgot Password?";
            //this.lblForgot.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(18, 139, 160);
            this.btnLogin.CornerRadius = 10;
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.EndColor = System.Drawing.Color.FromArgb(18, 139, 160);
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(35, 350);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(440, 52);
            this.btnLogin.StartColor = System.Drawing.Color.FromArgb(12, 119, 139);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "➜  Login";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.NeverBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // frmLogin
            // 
            this.AcceptButton = this.btnLogin;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(247)))), ((int)(((byte)(252)))));
            this.CancelButton = this.btnClose;
            this.ClientSize = new System.Drawing.Size(1200, 640);
            this.Controls.Add(this.splitContainer1);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximumSize = new System.Drawing.Size(1200, 640);
            this.MinimumSize = new System.Drawing.Size(1200, 640);
            this.Name = "frmLogin";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Clinic Management System - Login";
            this.Load += new System.EventHandler(this.frmLogin_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.leftPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.rightPanel.ResumeLayout(false);
            this.loginCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.userField.ResumeLayout(false);
            this.userField.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picUser)).EndInit();
            this.passwordField.ResumeLayout(false);
            this.passwordField.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLock)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);

        }

        private PictureBox pictureBox1;
        private ClinicQualityPictureBox pictureBox2;
        private PictureBox pictureBox3;
        private PictureBox pictureBox4;
        private PictureBox pictureBox6;
        private PictureBox pictureBox5;
        private ClinicRoundedPanel userField;
        private PictureBox picUser;
        private PictureBox picLock;
    }

    // Designer-safe custom drawing. No changes to frmLogin.cs are required.
    public class ClinicGradientPanel : Panel
    {
        public Color StartColor { get; set; } = Color.FromArgb(0, 72, 93);
        public Color EndColor { get; set; } = Color.FromArgb(0, 32, 55);
        public bool Decorate { get; set; }
        public ClinicGradientPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (Width <= 0 || Height <= 0) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (var brush = new LinearGradientBrush(ClientRectangle, StartColor, EndColor,
                                                        LinearGradientMode.ForwardDiagonal))
                g.FillRectangle(brush, ClientRectangle);
            if (Decorate)
            {
                using (var path = new GraphicsPath())
                {
                    path.AddEllipse(Width / 2 - 170, -Height / 3, Width, Height + 360);
                    using (var b = new SolidBrush(Color.FromArgb(19, Color.White)))
                        g.FillPath(b, path);
                }
                using (var pen = new Pen(Color.FromArgb(50, 33, 217, 232), 2f))
                {
                    g.DrawArc(pen, Width / 2, -Height / 2, Width, Height * 2, 75, 165);
                    g.DrawArc(pen, Width / 2 + 28, -Height / 2, Width, Height * 2, 75, 165);
                }
            }
        }
    }

    public class ClinicRoundedPanel : Panel
    {
        public int CornerRadius { get; set; } = 18;
        public Color BorderColor { get; set; } = Color.FromArgb(194, 226, 239);
        public ClinicRoundedPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 4 || Height < 4) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var path = ClinicShapes.Rounded(new Rectangle(1, 1, Width - 3, Height - 3), CornerRadius))
            using (var pen = new Pen(BorderColor, 1.5f))
                e.Graphics.DrawPath(pen, path);
        }
        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            if (Width < 4 || Height < 4) return;
            using (var path = ClinicShapes.Rounded(new Rectangle(0, 0, Width, Height), CornerRadius))
            { var old = Region; Region = new Region(path); if (old != null) old.Dispose(); }
        }
    }

    internal static class ClinicShapes
    {
        internal static GraphicsPath Rounded(Rectangle r, int radius)
        {
            var p = new GraphicsPath();
            int d = Math.Max(1, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();
            return p;
        }
    }

    public class ClinicGradientButton : Button
    {
        public Color StartColor { get; set; } = Color.FromArgb(0, 197, 165);
        public Color EndColor { get; set; } = Color.FromArgb(0, 68, 192);
        public int CornerRadius { get; set; } = 16;
        private bool hovering;
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hovering = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hovering = false; Invalidate(); }
        public ClinicGradientButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : BackColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var p = ClinicShapes.Rounded(new Rectangle(0, 0, Width - 1, Height - 1), CornerRadius))
            using (var b = new LinearGradientBrush(ClientRectangle, StartColor, EndColor,
                                                    LinearGradientMode.Horizontal))
            {
                e.Graphics.FillPath(b, p);
                if (!Enabled) using (var dim = new SolidBrush(Color.FromArgb(110, Color.White)))
                    e.Graphics.FillPath(dim, p);
            }
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }

    public class ClinicOutlineButton : Button
    {
        public int CornerRadius { get; set; } = 13;
        private bool hovering;
        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hovering = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hovering = false; Invalidate(); }
        public ClinicOutlineButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent != null ? Parent.BackColor : BackColor);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var p = ClinicShapes.Rounded(new Rectangle(1, 1, Width - 3, Height - 3), CornerRadius))
            using (var b = new SolidBrush(hovering ? Color.FromArgb(235, 247, 245) : BackColor))
            using (var pen = new Pen(Color.FromArgb(190, 215, 210), 1.2f))
            {
                e.Graphics.FillPath(b, p);
                e.Graphics.DrawPath(pen, p);
            }
            TextRenderer.DrawText(e.Graphics, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }

    public class ClinicQualityPictureBox : PictureBox
    {
        public bool ArabicQuote { get; set; }
        public ClinicQualityPictureBox()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }
        protected override void OnPaint(PaintEventArgs e)
        {
            if (Width < 100 || Height < 100) { base.OnPaint(e); return; }
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.Clear(Color.FromArgb(28, 69, 77));
            if (Image != null)
            {
                float scale = Math.Max((float)Width / Image.Width, (float)Height / Image.Height);
                float w = Image.Width * scale, h = Image.Height * scale;
                using (var attributes = new System.Drawing.Imaging.ImageAttributes())
                {
                    attributes.SetWrapMode(WrapMode.TileFlipXY);
                    g.DrawImage(Image, Rectangle.Round(new RectangleF((Width - w) / 2, (Height - h) * 0.28f, w, h)),
                        0, 0, Image.Width, Image.Height, GraphicsUnit.Pixel, attributes);
                }
            }
            Rectangle shade = new Rectangle(0, Height / 2, Width, Height - Height / 2);
            using (var gradient = new LinearGradientBrush(shade, Color.FromArgb(0, 12, 30, 42),
                       Color.FromArgb(150, 12, 30, 42), LinearGradientMode.Vertical))
                g.FillRectangle(gradient, shade);
            int margin = Math.Max(20, Width / 20);
            int cardHeight = Math.Min(158, Height / 2);
            Rectangle card = new Rectangle(margin, Height - cardHeight - margin, Width - 2 * margin, cardHeight);
            using (var path = ClinicShapes.Rounded(card, 18))
            using (var glass = new LinearGradientBrush(card, Color.FromArgb(210, 23, 43, 57),
                         Color.FromArgb(235, 16, 37, 48), LinearGradientMode.ForwardDiagonal))
            using (var edge = new Pen(Color.FromArgb(100, Color.White), 1f))
            {
                g.FillPath(glass, path);
                g.DrawPath(edge, path);
            }
            using (var accent = new SolidBrush(Color.FromArgb(125, 225, 216)))
            using (var white = new SolidBrush(Color.White))
            using (var quoteFont = new Font("Segoe UI", 15F, FontStyle.Regular))
            using (var authorFont = new Font("Segoe UI", 12F, FontStyle.Bold))
            using (var format = new StringFormat())
            {
                format.Alignment = ArabicQuote ? StringAlignment.Far : StringAlignment.Near;
                format.LineAlignment = StringAlignment.Center;
                if (ArabicQuote) { format.FormatFlags = StringFormatFlags.DirectionRightToLeft; format.Alignment = StringAlignment.Near; }
                g.FillRectangle(accent, ArabicQuote ? card.Right - 66 : card.Left + 24, card.Top + 22, 42, 3);
                string quote = ArabicQuote ? "\u201cالشفاء مسألة وقت، ولكنه أحياناً مسألة فرصة أيضاً.\u201d" :
                    "\u201cHealing is a matter of time, but it is sometimes also a matter of opportunity.\u201d";
                g.DrawString(quote, quoteFont, white, new RectangleF(card.Left + 24, card.Top + 32, card.Width - 48, card.Height - 82), format);
                g.DrawString(ArabicQuote ? "— أبقراط" : "— Hippocrates", authorFont, accent,
                    new RectangleF(card.Left + 24, card.Bottom - 46, card.Width - 48, 28), format);
            }
        }
    }
}
