
namespace YamyProject
{
    partial class HeaderUC
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();

            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblFormName = new Guna.UI2.WinForms.Guna2Button();
            this.btnClose = new Guna.UI2.WinForms.Guna2Button();

            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();

            // pnlHeader
            this.pnlHeader.BackColor =
                System.Drawing.Color.FromArgb(20, 53, 96);

            this.pnlHeader.Controls.Add(this.lblFormName);
            this.pnlHeader.Controls.Add(this.btnClose);

            this.pnlHeader.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.pnlHeader.Location =
                new System.Drawing.Point(0, 0);

            this.pnlHeader.Name = "pnlHeader";

            this.pnlHeader.Size =
                new System.Drawing.Size(844, 75);

            this.pnlHeader.TabIndex = 5;

            // lblFormName
            this.lblFormName.BackColor =
                System.Drawing.Color.Transparent;

            this.lblFormName.BorderColor =
                System.Drawing.Color.Transparent;

            this.lblFormName.DisabledState.BorderColor =
                System.Drawing.Color.DarkGray;

            this.lblFormName.DisabledState.CustomBorderColor =
                System.Drawing.Color.DarkGray;

            this.lblFormName.DisabledState.FillColor =
                System.Drawing.Color.FromArgb(169, 169, 169);

            this.lblFormName.DisabledState.ForeColor =
                System.Drawing.Color.FromArgb(141, 141, 141);

            this.lblFormName.Dock =
                System.Windows.Forms.DockStyle.Fill;

            this.lblFormName.FillColor =
                System.Drawing.Color.Transparent;

            this.lblFormName.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    18F,
                    System.Drawing.FontStyle.Bold,
                    System.Drawing.GraphicsUnit.Point,
                    0);

            this.lblFormName.ForeColor =
                System.Drawing.Color.White;

            this.lblFormName.HoverState.FillColor =
                System.Drawing.Color.Transparent;

            this.lblFormName.Location =
                new System.Drawing.Point(0, 0);

            this.lblFormName.Name = "lblFormName";

            this.lblFormName.Size =
                new System.Drawing.Size(844, 75);

            this.lblFormName.TabIndex = 3;

            this.lblFormName.Text = "Title";

            this.lblFormName.TextAlign =
                System.Windows.Forms.HorizontalAlignment.Center;

            this.lblFormName.Click +=
                new System.EventHandler(this.lblFormName_Click);

            this.lblFormName.MouseDoubleClick +=
                new System.Windows.Forms.MouseEventHandler(
                    this.lblFormName_MouseDoubleClick);

            // btnClose
            this.btnClose.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Right;

            this.btnClose.BackColor =
                System.Drawing.Color.Transparent;

            this.btnClose.BorderColor =
                System.Drawing.Color.Transparent;

            this.btnClose.BorderRadius = 5;
            this.btnClose.BorderThickness = 0;

            this.btnClose.DisabledState.BorderColor =
                System.Drawing.Color.DarkGray;

            this.btnClose.DisabledState.CustomBorderColor =
                System.Drawing.Color.DarkGray;

            this.btnClose.DisabledState.FillColor =
                System.Drawing.Color.FromArgb(169, 169, 169);

            this.btnClose.DisabledState.ForeColor =
                System.Drawing.Color.FromArgb(141, 141, 141);

            this.btnClose.FillColor =
                System.Drawing.Color.Transparent;

            this.btnClose.Font =
                new System.Drawing.Font(
                    "Segoe UI",
                    14F,
                    System.Drawing.FontStyle.Bold);

            this.btnClose.ForeColor =
                System.Drawing.Color.White;

            this.btnClose.Image =
                global::Clinic.Properties.Resources.closeN;

            this.btnClose.ImageSize =
                new System.Drawing.Size(38, 38);

            this.btnClose.Location =
                new System.Drawing.Point(788, 13);

            this.btnClose.Name = "btnClose";

            this.btnClose.Size =
                new System.Drawing.Size(48, 48);

            this.btnClose.TabIndex = 3;

            this.btnClose.Click +=
                new System.EventHandler(this.btnClose_Click);

            // HeaderUC
            this.AutoScaleDimensions =
                new System.Drawing.SizeF(8F, 16F);

            this.AutoScaleMode =
                System.Windows.Forms.AutoScaleMode.Font;

            this.BackColor =
                System.Drawing.Color.FromArgb(20, 53, 96);

            this.Controls.Add(this.pnlHeader);

            this.Margin =
                new System.Windows.Forms.Padding(4, 2, 4, 2);

            this.Name = "HeaderUC";

            this.Size =
                new System.Drawing.Size(844, 75);

            this.MouseDoubleClick +=
                new System.Windows.Forms.MouseEventHandler(
                    this.HeaderUC_MouseDoubleClick);

            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private Guna.UI2.WinForms.Guna2Button lblFormName;
        private Guna.UI2.WinForms.Guna2Button btnClose;
    }
}
