using Clinic_Business;
using Clinic_DataAccess;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Reflection;
using System.Resources;
using System.Windows.Forms;
using YamyProject.Localization;

namespace Clinic.Login
{
    public partial class frmLogin : Form
    {
        public static Dictionary<string, int> defaultAccounts;

        private Button btnTranslateLogin;

        public frmLogin()
        {
            InitializeComponent();
            this.VisibleChanged += (s, e) =>
            {
                if (this.Visible && btnTranslateLogin != null)
                {
                    RefreshLanguage();
                }
            };
            ClinicLanguageManager.Initialize();

            this.TopMost = false;

            ApplyVisualEffects();
            CreateTranslateButton();
            ApplyLoginLanguage();
            Shown += (s, e) => ApplyLoginLanguage();
        }

        private void CreateTranslateButton()
        {
            btnTranslateLogin = new Button
            {
                Name = "btnTranslateLogin",
                Size = new Size(110, 32),
                Location = new Point(rightPanel.ClientSize.Width - 160, 25),
                Anchor = AnchorStyles.Top | AnchorStyles.Right,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(235, 247, 244),
                ForeColor = Color.FromArgb(15, 118, 110),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                TabStop = false
            };

            btnTranslateLogin.FlatAppearance.BorderSize = 1;
            btnTranslateLogin.FlatAppearance.BorderColor = Color.FromArgb(203, 225, 224);
            btnTranslateLogin.FlatAppearance.MouseOverBackColor = Color.FromArgb(215, 239, 235);
            btnTranslateLogin.UseVisualStyleBackColor = false;

            btnTranslateLogin.Click += (s, e) =>
            {
                ClinicLanguageManager.SetLanguage(!ClinicLanguageManager.IsArabic);

                ApplyLoginLanguage();

                foreach (Form form in Application.OpenForms)
                {
                    if (form is frmRegister register)
                    {
                        register.ApplyRegistrationLanguage();
                    }
                }
            };

            rightPanel.Controls.Add(btnTranslateLogin);
            btnTranslateLogin.BringToFront();
            btnClose.BringToFront();
        }
        public void RefreshLoginLanguage()
        {
            ApplyLoginLanguage();
        }
        private void ApplyLoginLanguage()
        {
            // Translate login form controls
            LoginRegistrationLanguage.Apply(this);

            bool arabic = TranslationClass.IsArabic;
            LocalizationManager.SetLanguage(arabic ? "ar" : "en");
            // Language toggle button
            if (btnTranslateLogin == null) return;
            btnTranslateLogin.Text = arabic
                ? "English"
                : "العربية";

            lblUserCaption.Text = arabic ? "اسم المستخدم" : "Username";
            lblPasswordCaption.Text = arabic ? "كلمة المرور" : "Password";
            lblUserCaption.TextAlign = lblPasswordCaption.TextAlign = arabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
            // Username input direction
            txtUserName.RightToLeft = arabic
                ? RightToLeft.Yes
                : RightToLeft.No;

            // Password remains left-to-right
            txtPassword.RightToLeft = RightToLeft.No;

            // Label alignment

            lblLoginTitle.Text = arabic ? "مرحباً بعودتك" : "Welcome back";
            lblLoginTitle.TextAlign = arabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;
            lblSubtitle.TextAlign = arabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft;

            // Refresh custom-painted buttons
            lblEye.Text = "";
            lblEye.Invalidate();
            ((ClinicQualityPictureBox)pictureBox2).ArabicQuote = arabic;
            pictureBox2.Invalidate();
            btnLogin.Invalidate();
            btnRegister.Invalidate();
        }
        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible && btnTranslateLogin != null)
                ApplyLoginLanguage();
        }

        private void ApplyVisualEffects()
        {
            lblForgot.Cursor = Cursors.Hand;
            txtUserName.Enter += (sender, args) => { userField.BorderColor = Color.FromArgb(12, 119, 132); userField.Invalidate(); };
            txtUserName.Leave += (sender, args) => { userField.BorderColor = Color.FromArgb(160, 178, 191); userField.Invalidate(); };
            txtPassword.Enter += (sender, args) => { passwordField.BorderColor = Color.FromArgb(12, 119, 132); passwordField.Invalidate(); };
            txtPassword.Leave += (sender, args) => { passwordField.BorderColor = Color.FromArgb(160, 178, 191); passwordField.Invalidate(); };
            pictureBox2.BringToFront();
            txtUserName.Top = (userField.Height - txtUserName.Height) / 2;
            txtPassword.Top = (passwordField.Height - txtPassword.Height) / 2;
            lblLoginTitle.UseCompatibleTextRendering = false;
            lblSubtitle.UseCompatibleTextRendering = false;
            lblUserCaption.UseCompatibleTextRendering = false;
            lblPasswordCaption.UseCompatibleTextRendering = false;
            lblEye.Text = "";
            lblEye.Paint += (sender, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                int x = lblEye.Width / 2, y = lblEye.Height / 2;
                using (var pen = new Pen(Color.FromArgb(86, 112, 135), 1.7f))
                using (var path = new GraphicsPath())
                {
                    path.AddBezier(x - 10, y, x - 4, y - 9, x + 4, y - 9, x + 10, y);
                    path.AddBezier(x + 10, y, x + 4, y + 9, x - 4, y + 9, x - 10, y);
                    e.Graphics.DrawPath(pen, path);
                    e.Graphics.DrawEllipse(pen, x - 3, y - 3, 6, 6);
                    if (txtPassword.UseSystemPasswordChar) e.Graphics.DrawLine(pen, x - 10, y + 8, x + 10, y - 8);
                }
            };
        }

        private static GraphicsPath RoundedPath(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.Left, r.Top, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        //private void LoadClinicArtwork()
        //{
        //    // Prefer the image already embedded in Properties.Resources; fall back to Resources files.
        //    Image brain = FindImage("High Tech", "Brain", "Technology");
        //    Image logo = FindImage("Medical Medicine Logo", "Clinic Logo", "1780023857231");
        //    Image hermes = FindImage("Staff Of Hermes", "Caduceus", "Asclepius");
        //    if (brain != null) picBrain.Image = MakeTransparentWhite(brain, 0.85f);
        //    if (logo != null) picClinicLogo.Image = MakeTransparentWhite(logo, 1f);
        //    if (hermes != null) picHermes.Image = MakeTransparentWhite(hermes, 1f);
        //    try { picUser.Image = global::Clinic.Properties.Resources.Person_32; } catch { }
        //    try { picLock.Image = global::Clinic.Properties.Resources.Password_32; } catch { }
        //    if (picUser.Image == null) picUser.BackColor = Color.FromArgb(218, 244, 251);
        //    if (picLock.Image == null) picLock.BackColor = Color.FromArgb(218, 244, 251);
        //}

        private static Image FindImage(params string[] terms)
        {
            // Resource keys often differ from the original downloaded filenames.
            try
            {
                var asm = typeof(frmLogin).Assembly;
                foreach (string resourceName in asm.GetManifestResourceNames())
                {
                    if (!resourceName.EndsWith(".resources", StringComparison.OrdinalIgnoreCase)) continue;
                    try
                    {
                        var rm = new ResourceManager(resourceName.Substring(0, resourceName.Length - 10), asm);
                        ResourceSet set = rm.GetResourceSet(System.Globalization.CultureInfo.InvariantCulture, true, false);
                        if (set == null) continue;
                        foreach (DictionaryEntry entry in set)
                        {
                            string key = Convert.ToString(entry.Key);
                            foreach (string term in terms)
                                if (Normalize(key).Contains(Normalize(term)) && entry.Value is Image)
                                    return new Bitmap((Image)entry.Value);
                        }
                    }
                    catch (Exception) { }
                }
            }
            catch (Exception) { }
            try
            {
                string dir = AppDomain.CurrentDomain.BaseDirectory;
                for (int i = 0; i < 8 && !string.IsNullOrEmpty(dir); i++)
                {
                    string resources = Path.Combine(dir, "Resources");
                    if (Directory.Exists(resources))
                        foreach (string path in Directory.GetFiles(resources))
                        {
                            string name = Path.GetFileNameWithoutExtension(path);
                            foreach (string term in terms)
                                if (Normalize(name).Contains(Normalize(term)))
                                {
                                    using (Image source = Image.FromFile(path)) return new Bitmap(source);
                                }
                        }
                    DirectoryInfo parent = Directory.GetParent(dir);
                    dir = parent == null ? null : parent.FullName;
                }
            }
            catch (Exception) { }
            return null;
        }

        private static string Normalize(string text)
        {
            var chars = new System.Text.StringBuilder();
            foreach (char c in text)
                if (char.IsLetterOrDigit(c)) chars.Append(char.ToLowerInvariant(c));
            return chars.ToString();
        }

        private static Bitmap MakeTransparentWhite(Image source, float opacity)
        {
            Bitmap input = new Bitmap(source);
            Bitmap output = new Bitmap(input.Width, input.Height, PixelFormat.Format32bppArgb);
            // Remove only near-white canvas; leave all saturated logo colors intact.
            for (int y = 0; y < input.Height; y++)
                for (int x = 0; x < input.Width; x++)
                {
                    Color c = input.GetPixel(x, y);
                    int a = c.A;
                    int min = Math.Min(c.R, Math.Min(c.G, c.B));
                    if (min >= 250) a = 0;
                    else if (min > 235) a = a * (250 - min) / 15;
                    a = (int)(a * opacity);
                    output.SetPixel(x, y, Color.FromArgb(a, c.R, c.G, c.B));
                }
            input.Dispose();
            return output;
        }

        private void lblEye_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
            lblEye.Text = "";
            lblEye.Invalidate();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using (var register = new frmRegister()) register.ShowDialog(this);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                ShowError("Please fill all required fields.", "Validation Error");
                return;
            }

            string username = txtUserName.Text.Trim();
            string password = txtPassword.Text;

            string hashedPassword = clsGlobal.ComputeHash(password);

            try
            {
                // Authenticate against the existing application user database.
                clsUser user = clsUser.FindByUsernameAndPassword(
                    username, hashedPassword);

                if (user == null)
                {
                    ShowError(
                        "Invalid Username or Password.\n\n" +
                        "Please verify that your account is registered " +
                        "and active in the Clinic Management System.",
                        "Wrong Credentials");

                    return;
                }

                if (!user.IsActive)
                {
                    ShowError("Your account is not active.", "Inactive Account");
                    return;
                }

                if (user.PersonInfo == null || user.RoleInfo == null)
                {
                    ShowError(
                        "Your account is missing its person or role record.",
                        "Account Setup Required");
                    return;
                }

                clsGlobal.CurrentUser = user;
                clsGlobal.PersonName = user.PersonInfo.Name;

                clsGlobal.SaveUserCredentialsToRegistry(
                    chkRememberMe.Checked ? username : "",
                    chkRememberMe.Checked ? password : "");

                frmMain mainForm = new frmMain(this);

                mainForm.FormClosed += (s, args) =>
                {
                    if (!this.IsDisposed)
                    {
                        clsGlobal.CurrentUser = null;
                        this.Show();
                        this.Activate();
                    }
                };

                mainForm.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Login failed:\n\n" + ex.Message,
                    "Login Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ShowError(string message, string title)
        {
            txtUserName.Focus();
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        public void RefreshLanguage()
        {
            string language =
                Clinic.Properties.Settings.Default.ApplicationLanguage
                ?? "en";

            bool isArabic = language.Equals(
                "ar",
                StringComparison.OrdinalIgnoreCase);

            TranslationClass.IsArabic = isArabic;

            this.SuspendLayout();

            try
            {
                TranslationHelper.TranslateAnyForm(this, isArabic);

                this.Text = isArabic
                    ? "تسجيل الدخول"
                    : "Login";
            }
            finally
            {
                this.ResumeLayout(true);
                ApplyLoginLanguage();
            }
        }
        private void frmLogin_Load(object sender, EventArgs e)
        {
            defaultAccounts = BindCombos.LoadDefaultAccounts();

            string username = string.Empty, password = string.Empty;
            if (clsGlobal.GetStoredCredentialFromRegistry(ref username, ref password))
            {
                txtUserName.Text = username;
                txtPassword.Text = password;
                chkRememberMe.Checked = true;
            }
            else
            {
                chkRememberMe.Checked = false;
                txtPassword.Text = "";
                txtUserName.Text = "";
                txtUserName.Focus();
            }
        }

        private void btnClose_Click(object sender, EventArgs e) { Close(); }

        private void TextBoxValiditin(object sender, CancelEventArgs e)
        {
            TextBox box = sender as TextBox;
            if (box == null) return;
            e.Cancel = string.IsNullOrWhiteSpace(box.Text);
            errorProvider1.SetError(box, e.Cancel ? "This field is required." : "");
        }
    }
}
