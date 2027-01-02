
using System;
using System.Drawing;
using System.Windows.Forms;
using System.Collections.Generic;

namespace YamyProject
{
    public partial class HeaderUC : UserControl
    {
        private string _originalHeaderText = "";
        private bool _arabicLayout = false;

        private readonly Dictionary<Control, Rectangle> _originalBounds =
            new Dictionary<Control, Rectangle>();

        private int _originalHeaderWidth = 0;
        private Random random = new Random();
        private Point previousLocation;

        public HeaderUC()
        {
            InitializeComponent();

            this.Height = 60;
            this.MinimumSize = new Size(0, 60);
            pnlHeader.Dock = DockStyle.Fill;

            pnlHeader.Dock = DockStyle.Fill;
            pnlHeader.BackColor = Color.FromArgb(20, 53, 96);

            btnClose.Visible = true;
            btnClose.Size = new Size(48, 48);
            btnClose.ImageSize = new Size(38, 38);

            lblFormName.Dock = DockStyle.Fill;
            lblFormName.Font = new Font(
                "Segoe UI",
                18F,
                FontStyle.Bold,
                GraphicsUnit.Point);

            lblFormName.ForeColor = Color.White;
            lblFormName.TextAlign = HorizontalAlignment.Center;

            _originalHeaderText = lblFormName.Text;

            this.Load += (s, e) =>
            {
                CaptureHeaderLayout();
                ApplyLanguage();
            };

            this.Resize += (s, e) =>
            {
                if (IsHandleCreated)
                    ApplyHeaderDirection();
            };
        }

        private void HeaderUC_MouseDoubleClick(
            object sender, MouseEventArgs e)
        {
            if (this.ParentForm != null)
            {
                if (this.ParentForm.Dock == DockStyle.Fill)
                {
                    this.ParentForm.Dock = DockStyle.None;
                    previousLocation = this.ParentForm.Location;
                }
                else
                {
                    this.ParentForm.Dock = DockStyle.Fill;
                }
            }
        }

        private void ApplyLanguage()
        {
            string english = _originalHeaderText;

            if (string.IsNullOrWhiteSpace(english))
                english = lblFormName.Text;

            string translated = Clinic.TranslationClass.Translate(
                english.Trim(),
                _arabicLayout);

            lblFormName.Text = translated;

            lblFormName.RightToLeft = _arabicLayout
                ? RightToLeft.Yes
                : RightToLeft.No;

            lblFormName.TextAlign = HorizontalAlignment.Center;

            ApplyHeaderDirection();
        }

        public string FormText
        {
            get { return lblFormName.Text; }
            set
            {
                _originalHeaderText = value;
                ApplyLanguage();
            }
        }

        public string HeaderText
        {
            get { return lblFormName.Text; }
            set
            {
                _originalHeaderText = value;
                ApplyLanguage();
            }
        }

        public bool ArabicLayout
        {
            get { return _arabicLayout; }
            set
            {
                _arabicLayout = value;

                if (IsHandleCreated)
                    ApplyLanguage();
            }
        }

        private void CaptureHeaderLayout()
        {
            if (_originalBounds.Count > 0)
                return;

            _originalHeaderWidth = ClientSize.Width;
            _originalBounds[btnClose] = btnClose.Bounds;
        }

        private void ApplyHeaderDirection()
        {
            if (pnlHeader.ClientSize.Width <= 0)
                return;

            SuspendLayout();
            pnlHeader.SuspendLayout();

            try
            {
                pnlHeader.Dock = DockStyle.Fill;
                pnlHeader.BackColor = Color.FromArgb(20, 53, 96);

                btnClose.Visible = true;
                btnClose.Size = new Size(48, 48);
                btnClose.ImageSize = new Size(38, 38);

                // Keep X on the far right in both languages.
                btnClose.Anchor =
                    AnchorStyles.Top | AnchorStyles.Right;

                btnClose.Left =
                    pnlHeader.ClientSize.Width - btnClose.Width - 8;

                btnClose.Top =
                    (pnlHeader.ClientSize.Height - btnClose.Height) / 2;

                lblFormName.Dock = DockStyle.Fill;
                lblFormName.RightToLeft = _arabicLayout
                    ? RightToLeft.Yes
                    : RightToLeft.No;

                lblFormName.TextAlign = HorizontalAlignment.Center;

                btnClose.BringToFront();
            }
            finally
            {
                pnlHeader.ResumeLayout(true);
                ResumeLayout(true);
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            BeginInvoke(new Action(() =>
            {
                CaptureHeaderLayout();
                btnClose.Visible = true;
                ApplyLanguage();
            }));
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            var parentForm = this.ParentForm;

            if (parentForm != null)
                parentForm.Close();
        }

        private void btnMinimize_Click(object sender, EventArgs e)
        {
            var parentForm = this.ParentForm;

            if (parentForm != null)
                parentForm.WindowState = FormWindowState.Minimized;
        }

        private void btnMaximize_Click(object sender, EventArgs e)
        {
            try
            {
                var parentForm = this.ParentForm;

                if (parentForm != null)
                {
                    if (parentForm.Dock == DockStyle.Fill)
                    {
                        parentForm.Dock = DockStyle.None;

                        Rectangle screenBounds =
                            Screen.PrimaryScreen.WorkingArea;

                        int randomX = random.Next(
                            screenBounds.Left,
                            screenBounds.Right - parentForm.Width);

                        int randomY = random.Next(
                            screenBounds.Top,
                            screenBounds.Bottom - parentForm.Height);

                        parentForm.Location = new Point(randomX, randomY);
                    }
                    else
                    {
                        parentForm.Dock = DockStyle.Fill;
                    }
                }
            }
            catch (Exception ex)
            {
                ex.ToString();
            }
        }

        private void lblFormName_MouseDoubleClick(
            object sender, MouseEventArgs e)
        {
            if (this.ParentForm != null)
            {
                if (this.ParentForm.Dock == DockStyle.Fill)
                {
                    this.ParentForm.Dock = DockStyle.None;

                    int screenWidth =
                        Screen.PrimaryScreen.WorkingArea.Width;

                    int screenHeight =
                        Screen.PrimaryScreen.WorkingArea.Height;

                    int x = (screenWidth - this.ParentForm.Width) / 2;
                    int y = (screenHeight - this.ParentForm.Height) / 2;

                    this.ParentForm.Location = new Point(x, y);
                }
                else
                {
                    this.ParentForm.Dock = DockStyle.Fill;
                }
            }
        }

        private void lblFormName_Click(object sender, EventArgs e)
        {
        }
    }
}
