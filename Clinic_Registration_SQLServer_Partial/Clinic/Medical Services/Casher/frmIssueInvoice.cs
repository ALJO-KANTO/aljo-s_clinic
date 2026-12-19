using Clinic_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic.Medical_Services.Casher
{
    public partial class frmIssueInvoice : Form
    {
        private Label lblPaymentMethods;
        private int _BillID = -1;
        private clsInvoice _Invoice;
        private decimal _RemainingAmount = 0;
        public frmIssueInvoice(int BillID)
        {
            InitializeComponent();
            InitializePaymentMethodsDisplay();
            ApplyInvoiceTheme();
            _BillID = BillID;

            ApplyInvoiceLocalization();

            lbCurrentUser.Text = clsGlobal.PersonName;

            _FillForm();
        }
        public frmIssueInvoice()
        {
            InitializeComponent();
            InitializePaymentMethodsDisplay();
            ApplyInvoiceTheme();

            ApplyInvoiceLocalization();

            lbCurrentUser.Text = clsGlobal.PersonName;
        }
        private string Tr(string text)
        {
            return TranslationClass.Translate(
                text,
                TranslationClass.IsArabic);
        }

        private void ApplyInvoiceLocalization()
        {
            bool isArabic = TranslationClass.IsArabic;

            TranslationHelper.TranslateAnyForm(this, isArabic);

            this.RightToLeft = isArabic
                ? RightToLeft.Yes
                : RightToLeft.No;

            this.RightToLeftLayout = isArabic;

            dgBill.RightToLeft = isArabic
                ? RightToLeft.Yes
                : RightToLeft.No;

            dgBill.ColumnHeadersDefaultCellStyle.Alignment = isArabic
                ? DataGridViewContentAlignment.MiddleRight
                : DataGridViewContentAlignment.MiddleLeft;

            dgBill.DefaultCellStyle.Alignment = isArabic
                ? DataGridViewContentAlignment.MiddleRight
                : DataGridViewContentAlignment.MiddleLeft;

            ApplyInvoiceGridLanguage();
        }
        private void ApplyInvoiceGridLanguage()
        {
            if (dgBill.Columns.Count == 0)
                return;

            //    SetInvoiceColumn("ItemName", "Item Description");
            //    SetInvoiceColumn("Quantity", "Quantity");
            //    SetInvoiceColumn("Price", "Price");
            //    SetInvoiceColumn("Total", "Total");
            //    SetInvoiceColumn("Total", "Total");
            //    SetInvoiceColumn("Total", "Total");
            //}

            //private void SetInvoiceColumn(string columnName, string englishHeader)
            //{
            //    if (!dgBill.Columns.Contains(columnName))
            //        return;
            foreach (DataGridViewColumn colname in dgBill.Columns)
                dgBill.Columns[colname.Name].HeaderText = Tr(colname.HeaderText);
        }
        private void _ResetForm()
        {
            dgBill.DataSource = null;
            lbSubtotal.Text = " 0";
            lbCoPay.Text = " 0";
            lbDiscoutns.Text = " 0";
            lbFinalTotal.Text = " 0";
            lbRemainingAmount.Text = " 0";

            txtInvoiceNumber.Text = "";
            txtInvoiceDate.Text = "";
            txtPatientName.Text = "";
            txtPatientID.Text = "";
            _RemainingAmount = 0;
        }
        private string TranslatePaymentMethod(string method)
        {
            if (!TranslationClass.IsArabic)
                return method;

            return TranslationClass.Translate(method, TranslationClass.IsArabic);
        }

        private string PaymentMethodsTitle()
        {
            return TranslationClass.IsArabic ? "طرق الدفع" : "Payment Methods";
        }

        private void _FillForm()
        {
            _Invoice = clsInvoice.GetInvoice(_BillID);
            if (_Invoice == null)
            {
                MessageBox.Show(
                    TranslationClass.IsArabic
                        ? "الفاتورة غير موجودة أو لا توجد بيانات مرتبطة بها."
                        : "The invoice does not exist or has no associated data.",
                    TranslationClass.IsArabic ? "خطأ" : "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                _ResetForm();
                return;
            }
            dgBill.DataSource = _Invoice.ItemsTable;
            ApplyInvoiceGridLanguage();
            ApplyInvoiceGridBlue();
            lbSubtotal.Text = _Invoice.Subtotal.ToString("N2");
            lbCoPay.Text = _Invoice.PaymentAmount.ToString("N2");
            lbDiscoutns.Text = _Invoice.TotalDiscount.ToString("N2");
            lbFinalTotal.Text = _Invoice.FinalTotal.ToString("N2");
            _RemainingAmount = (_Invoice.FinalTotal - _Invoice.PaymentAmount);
            lbRemainingAmount.Text = _RemainingAmount.ToString("N2");

            txtInvoiceNumber.Text = _Invoice.InvoiceNumber.ToString();
            txtInvoiceDate.Text = _Invoice.InvoiceDate.ToString("dd/MM/yyyy");
            txtPatientName.Text = _Invoice.PatientName.ToString();
            txtPatientID.Text = _Invoice.PatientID.ToString();
            if (_Invoice.PaymentDetailsTable != null &&
    _Invoice.PaymentDetailsTable.Rows.Count > 0)
            {
                string paymentMethods = string.Join(" | ",
                    _Invoice.PaymentDetailsTable.AsEnumerable()
                        .Select(row =>
                            $"{TranslatePaymentMethod(Convert.ToString(row["PaymentMethod"]))}: " +
                            $"{Convert.ToDecimal(row["PaymentAmount"]):N2}"));

                lblPaymentMethods.Text =
                    PaymentMethodsTitle() + ": " + paymentMethods;
            }
            else
            {
                lblPaymentMethods.Text = PaymentMethodsTitle() + ": -";
            }
        }

        private void _PrintInvoiceDirectly()
        {
            try
            {
                PrintDocument pd = new PrintDocument();

                // التوجيه لطابعة الـ PDF الافتراضية في الويندوز
                pd.PrinterSettings.PrinterName = "Microsoft Print to PDF";

                if (!pd.PrinterSettings.IsValid)
                {
                    pd.PrinterSettings.PrinterName = new PrinterSettings().PrinterName;
                }

                pd.PrintPage += new PrintPageEventHandler(_PrintReceiptPage);
                pd.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Printing Error: {ex.Message}", "Printer Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void _PrintReceiptPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            Font fontTitle = new Font("Segoe UI", 14, FontStyle.Bold);
            Font fontHeader = new Font("Segoe UI", 10, FontStyle.Bold);
            Font fontBody = new Font("Segoe UI", 9, FontStyle.Regular);
            Font fontTotal = new Font("Segoe UI", 11, FontStyle.Bold);
            SolidBrush brush = new SolidBrush(Color.Black);

            int startX = 10;
            int startY = 10;
            int offset = 30;

            // ترويسة الفاتورة
            g.DrawString("CLINIC MEDICAL CENTER", fontTitle, brush, startX, startY);
            offset += 25;
            g.DrawString(Tr("Invoice No:") + " " + _Invoice.InvoiceNumber, fontBody, brush, startX, startY + offset);
            offset += 20;
            g.DrawString($"Patient: {_Invoice.PatientName}", fontBody, brush, startX, startY + offset);
            offset += 20;
            g.DrawString($"Date: {_Invoice.InvoiceDate.ToString("yyyy-MM-dd")}", fontBody, brush, startX, startY + offset);
            offset += 20;
            g.DrawString(new string('-', 45), fontBody, brush, startX, startY + offset);

            // هيدر جدول الأدوية والخدمات
            offset += 20;
            g.DrawString("Item Description", fontHeader, brush, startX, startY + offset);
            g.DrawString("Qty", fontHeader, brush, startX + 160, startY + offset);
            g.DrawString(
     Tr("Total"),
     fontHeader,
     brush,
     startX + 210,
     startY + offset
 );

            offset += 20;
            g.DrawString(new string('-', 45), fontBody, brush, startX, startY + offset);

            // طباعة الحقول ديناميكياً من الـ ItemsTable الخاص بك
            // =====================================================
            // PRINT ALL INVOICE ITEMS DYNAMICALLY
            // =====================================================

            if (_Invoice.ItemsTable != null &&
                _Invoice.ItemsTable.Rows.Count > 0)
            {
                foreach (DataRow row in _Invoice.ItemsTable.Rows)
                {
                    if (row.RowState == DataRowState.Deleted)
                        continue;

                    string itemName =
                        Convert.ToString(row["ItemName"]) ?? "";

                    decimal quantity =
                        row["Quantity"] == DBNull.Value
                            ? 0
                            : Convert.ToDecimal(row["Quantity"]);

                    decimal total =
                        row["Total"] == DBNull.Value
                            ? 0
                            : Convert.ToDecimal(row["Total"]);

                    offset += 20;

                    // Item description area
                    RectangleF itemRect = new RectangleF(
                        startX,
                        startY + offset,
                        150,
                        100
                    );

                    SizeF itemSize = g.MeasureString(
                        itemName,
                        fontBody,
                        150
                    );

                    // Print item description
                    g.DrawString(
                        itemName,
                        fontBody,
                        brush,
                        itemRect
                    );

                    // Print quantity
                    g.DrawString(
                        quantity.ToString("0.###"),
                        fontBody,
                        brush,
                        startX + 160,
                        startY + offset
                    );

                    // Print line total
                    g.DrawString(
                        total.ToString("N2"),
                        fontBody,
                        brush,
                        startX + 210,
                        startY + offset
                    );

                    // Adjust spacing for longer item names
                    offset += Math.Max(
                        0,
                        (int)Math.Ceiling(itemSize.Height) - 20
                    );
                }
            }

            offset += 20;
            g.DrawString(new string('-', 45), fontBody, brush, startX, startY + offset);

            // المربع المالي النهائي المأخوذ من الـ Properties الخاصة بك
            offset += 25;
            g.DrawString("Subtotal:", fontBody, brush, startX, startY + offset);
            g.DrawString($" {_Invoice.Subtotal.ToString("N2")}", fontBody, brush, startX + 180, startY + offset);

            offset += 20;
            g.DrawString("Total Discount:", fontBody, brush, startX, startY + offset);
            g.DrawString($" {_Invoice.TotalDiscount.ToString("N2")}", fontBody, brush, startX + 180, startY + offset);

            offset += 20;
            g.DrawString("Final Total:", fontHeader, brush, startX, startY + offset);
            g.DrawString($" {_Invoice.FinalTotal.ToString("N2")}", fontHeader, brush, startX + 180, startY + offset);

            offset += 20;
            g.DrawString("Amount Paid:", fontBody, brush, startX, startY + offset);
            g.DrawString($" {_Invoice.PaymentAmount.ToString("N2")}", fontBody, brush, startX + 180, startY + offset);



            // Print payment methods and their individual amounts
            if (_Invoice.PaymentDetailsTable != null &&
                _Invoice.PaymentDetailsTable.Rows.Count > 0)
            {
                offset += 20;

                g.DrawString(
                    TranslationClass.IsArabic ? "تفاصيل الدفع:" : "Payment Details:",
                    fontHeader, brush, startX, startY + offset);

                foreach (DataRow row in _Invoice.PaymentDetailsTable.Rows)
                {
                    offset += 20;

                    string method = TranslatePaymentMethod(Convert.ToString(row["PaymentMethod"]));
                    decimal amount = Convert.ToDecimal(row["PaymentAmount"]);

                    g.DrawString(method + ":",
                        fontBody, brush, startX, startY + offset);

                    g.DrawString(amount.ToString("N2"),
                        fontBody, brush, startX + 180, startY + offset);
                }
            }
            // طباعة المتبقي إذا كان دفعاً جزئياً
            if (_RemainingAmount > 0)
            {
                offset += 20;
                g.DrawString("Remaining Due:", fontTotal, brush, startX, startY + offset);
                g.DrawString($" {_RemainingAmount.ToString("N2")}", fontTotal, brush, startX + 180, startY + offset);
            }

            // ذيل الفاتورة
            offset += 35;
            g.DrawString("Thank you for choosing our clinic!", fontHeader, brush, startX + 20, startY + offset);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void lbPlaceHolederBillID_Click(object sender, EventArgs e)
        {
            txtSearchByPatientName.Focus();
        }
        private void txtSearchByPatientName_TextChanged(object sender, EventArgs e)
        {
            lbPlaceHoleder.Visible = string.IsNullOrEmpty(txtSearchByPatientName.Text);
        }
        private void txtSearchByPatientName_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }
        private void txtSearchByPatientName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (!string.IsNullOrWhiteSpace(txtSearchByPatientName.Text))
                {
                    _BillID = int.Parse(txtSearchByPatientName.Text);
                    _FillForm();
                }
            }
        }
        private void btnGenerateAndFinalizeInVoice_Click(object sender, EventArgs e)
        {
            if (_Invoice == null)
                return;

            _PrintInvoiceDirectly();
            this.DialogResult = DialogResult.OK;

            if (MessageBox.Show(
                Tr("Do you want to go to the Manage Bills screen?"),
                Tr("Print Receipt"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes)
            {
                clsFormHelper.ShowForm<frmManageBills>();
                this.Close();
            }
        }
        private void btnPreviewInvoice_Click(object sender, EventArgs e)
        {
            if (_Invoice == null)
            {
                MessageBox.Show(
                    Tr("No active invoice loaded to preview."),
                    Tr("Warning"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            PrintPreviewDialog previewDialog = new PrintPreviewDialog();
            PrintDocument pd = new PrintDocument();

            pd.PrintPage += new PrintPageEventHandler(_PrintReceiptPage);

            previewDialog.Document = pd;
            previewDialog.ShowDialog();
        }
        private void btnSaveDraft_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                Tr("Invoice draft remains pending. You can re-open and process it from Bill Management anytime."),
                Tr("Draft Saved"),
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        private void InitializePaymentMethodsDisplay()
        {
            lblPaymentMethods = new Label
            {
                Name = "lblPaymentMethods",
                AutoSize = false,
                Location = new Point(794, 640),
                Size = new Size(465, 30),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Text = "Payment Methods: -",
                RightToLeft = TranslationClass.IsArabic ? RightToLeft.Yes : RightToLeft.No,
                TextAlign = TranslationClass.IsArabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft
            };

            lblPaymentMethods.Text = PaymentMethodsTitle() + ": -";
            this.Controls.Add(lblPaymentMethods);
            lblPaymentMethods.BringToFront();
        }


        private void ApplyInvoiceTheme()
        {
            Color primaryBlue = Color.FromArgb(22, 74, 117);
            Color pageBackground = Color.FromArgb(244, 248, 252);
            Color sectionBackground = Color.White;
            Color lightBlue = Color.FromArgb(232, 241, 251);
            Color textColor = Color.FromArgb(45, 62, 80);
            Color accentColor = Color.FromArgb(0, 150, 136);

            this.BackColor = pageBackground;

            // Apply existing theme
            ApplyThemeRecursive(
                this,
                primaryBlue,
                sectionBackground,
                lightBlue,
                textColor,
                accentColor
            );

            // Header labels
            lblTitle.ForeColor = Color.White;
            lbCurrentUser.ForeColor = Color.White;

            // Apply header text color
            foreach (Control ctrl in GetAllChildControls(this))
            {
                if (ctrl is Label lbl)
                {
                    if (lbl.Name == "lblTitle" ||
                        lbl.Name == "lbCurrentUser" ||
                        lbl.Text.Contains("Current User") ||
                        lbl.Text == clsGlobal.PersonName)
                    {
                        lbl.ForeColor = Color.White;
                    }
                }
            }

            // Change Generate and Finalize Invoice button to heading blue
            foreach (Control ctrl in GetAllChildControls(this))
            {
                if (ctrl is Button btn &&
                    btn.Text.Contains("Generate and Finalize Invoice"))
                {
                    btn.BackColor = primaryBlue;
                    btn.ForeColor = Color.White;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = primaryBlue;
                }
            }
            // Apply heading blue to all invoice action buttons
            Color buttonBlue = Color.FromArgb(22, 74, 117);

            foreach (Control ctrl in GetAllChildControls(this))
            {
                if (ctrl is Button btn)
                {
                    if (btn.Text.Contains("Save Draft") ||
                        btn.Text.Contains("Preview Invoice") ||
                        btn.Text.Contains("Generate and Finalize Invoice"))
                    {
                        btn.BackColor = buttonBlue;
                        btn.ForeColor = Color.White;

                        btn.FlatStyle = FlatStyle.Flat;
                        btn.FlatAppearance.BorderColor = buttonBlue;
                        btn.FlatAppearance.BorderSize = 1;

                        btn.UseVisualStyleBackColor = false;
                    }
                }
            }

            btnGenerateAndFinalizeInVoice.UseVisualStyleBackColor = false;
            btnGenerateAndFinalizeInVoice.BackColor = buttonBlue;
            btnGenerateAndFinalizeInVoice.ForeColor = Color.White;
            btnGenerateAndFinalizeInVoice.FlatStyle = FlatStyle.Flat;
            btnGenerateAndFinalizeInVoice.FlatAppearance.BorderSize = 0;
            btnGenerateAndFinalizeInVoice.FlatAppearance.MouseOverBackColor = buttonBlue;
            btnGenerateAndFinalizeInVoice.FlatAppearance.MouseDownBackColor = buttonBlue;
            btnGenerateAndFinalizeInVoice.Image = null;

            // Keep the item listing blue with white text.
            ApplyInvoiceGridBlue();
        }


        private System.Collections.Generic.IEnumerable<Control>
            GetAllChildControls(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;

                foreach (Control nested in GetAllChildControls(child))
                {
                    yield return nested;
                }
            }
        }


        private void ApplyThemeRecursive(
    Control parent,
    Color primaryBlue,
    Color sectionBackground,
    Color lightBlue,
    Color textColor,
    Color accentColor)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Panel panel)
                {
                    // Top header.
                    if (panel.Dock == DockStyle.Top ||
                        (panel.Height >= 90 && panel.Top <= 10))
                    {
                        panel.BackColor = primaryBlue;

                        foreach (Control child in panel.Controls)
                        {
                            if (child is Label)
                                child.ForeColor = Color.White;
                        }
                    }
                    else
                    {
                        panel.BackColor = sectionBackground;
                    }
                }

                else if (ctrl is GroupBox groupBox)
                {
                    groupBox.BackColor = sectionBackground;
                    groupBox.ForeColor = primaryBlue;
                }

                else if (ctrl is Label label)
                {
                    label.ForeColor = textColor;
                    label.BackColor = Color.Transparent;
                }

                else if (ctrl is TextBox textBox)
                {
                    textBox.BackColor = Color.White;
                    textBox.ForeColor = textColor;
                    textBox.BorderStyle = BorderStyle.FixedSingle;
                }

                else if (ctrl is DataGridView grid)
                {
                    Color tableBlue = Color.FromArgb(22, 74, 117);
                    Color headerBorder = Color.FromArgb(190, 205, 220);

                    // Table background and borders.
                    grid.BackgroundColor = Color.White;
                    grid.BorderStyle = BorderStyle.None;
                    grid.CellBorderStyle = DataGridViewCellBorderStyle.None;
                    grid.EnableHeadersVisualStyles = false;

                    // Column header border settings.
                    grid.ColumnHeadersBorderStyle =
                        DataGridViewHeaderBorderStyle.Single;

                    grid.AdvancedColumnHeadersBorderStyle.Left =
                        DataGridViewAdvancedCellBorderStyle.Single;

                    grid.AdvancedColumnHeadersBorderStyle.Right =
                        DataGridViewAdvancedCellBorderStyle.Single;

                    grid.AdvancedColumnHeadersBorderStyle.Top =
                        DataGridViewAdvancedCellBorderStyle.None;

                    grid.AdvancedColumnHeadersBorderStyle.Bottom =
                        DataGridViewAdvancedCellBorderStyle.Single;
                    // Remove outer border.
                    grid.BorderStyle = BorderStyle.None;

                    // Vertical borders between data columns only.
                    grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical;

                    // Header borders.
                    grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
                    grid.AdvancedColumnHeadersBorderStyle.Left =
                        DataGridViewAdvancedCellBorderStyle.Single;
                    grid.AdvancedColumnHeadersBorderStyle.Right =
                        DataGridViewAdvancedCellBorderStyle.Single;
                    grid.AdvancedColumnHeadersBorderStyle.Top =
                        DataGridViewAdvancedCellBorderStyle.None;
                    grid.AdvancedColumnHeadersBorderStyle.Bottom =
                        DataGridViewAdvancedCellBorderStyle.None;

                    // Border color.
                    grid.GridColor = Color.FromArgb(190, 205, 220);

                    // Header color and text.
                    grid.ColumnHeadersDefaultCellStyle.BackColor = tableBlue;
                    grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                    grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = tableBlue;
                    grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
                    grid.ColumnHeadersDefaultCellStyle.Font =
                        new Font("Segoe UI", 10F, FontStyle.Bold);

                    // Default data cell styling.
                    grid.DefaultCellStyle.BackColor = tableBlue;
                    grid.DefaultCellStyle.ForeColor = Color.White;
                    grid.DefaultCellStyle.SelectionBackColor = tableBlue;
                    grid.DefaultCellStyle.SelectionForeColor = Color.White;

                    // All rows.
                    grid.RowsDefaultCellStyle.BackColor = tableBlue;
                    grid.RowsDefaultCellStyle.ForeColor = Color.White;
                    grid.RowsDefaultCellStyle.SelectionBackColor = tableBlue;
                    grid.RowsDefaultCellStyle.SelectionForeColor = Color.White;

                    // Alternating rows.
                    grid.AlternatingRowsDefaultCellStyle.BackColor = tableBlue;
                    grid.AlternatingRowsDefaultCellStyle.ForeColor = Color.White;
                    grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = tableBlue;
                    grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.White;

                    // New row template.
                    grid.RowTemplate.DefaultCellStyle.BackColor = tableBlue;
                    grid.RowTemplate.DefaultCellStyle.ForeColor = Color.White;
                    grid.RowTemplate.DefaultCellStyle.SelectionBackColor = tableBlue;
                    grid.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.White;

                    // Row headers.
                    grid.RowHeadersVisible = false;

                    // Apply styling to existing rows and cells.
                    foreach (DataGridViewRow row in grid.Rows)
                    {
                        row.DefaultCellStyle.BackColor = tableBlue;
                        row.DefaultCellStyle.ForeColor = Color.White;
                        row.DefaultCellStyle.SelectionBackColor = tableBlue;
                        row.DefaultCellStyle.SelectionForeColor = Color.White;

                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            cell.Style.BackColor = tableBlue;
                            cell.Style.ForeColor = Color.White;
                            cell.Style.SelectionBackColor = tableBlue;
                            cell.Style.SelectionForeColor = Color.White;
                        }
                    }

                    grid.GridColor = headerBorder;
                }

                else if (ctrl is Button button)
                {
                    button.FlatStyle = FlatStyle.Flat;
                    button.FlatAppearance.BorderColor =
                        Color.FromArgb(210, 220, 230);

                    button.BackColor = Color.White;
                    button.ForeColor = primaryBlue;
                }

                // Special primary action button.
                if (ctrl.Name == "btnGenerateAndFinalizeInVoice")
                {
                    ctrl.BackColor = accentColor;
                    ctrl.ForeColor = Color.White;

                    if (ctrl is Button primaryButton)
                    {
                        primaryButton.FlatStyle = FlatStyle.Flat;
                        primaryButton.FlatAppearance.BorderSize = 0;
                    }
                }

                // Apply theme recursively to child controls.
                ApplyThemeRecursive(
                    ctrl,
                    primaryBlue,
                    sectionBackground,
                    lightBlue,
                    textColor,
                    accentColor);
            }
        }
        private void ApplyInvoiceGridBlue()
        {
            Color tableBlue = Color.FromArgb(22, 74, 117);
            Color textWhite = Color.White;

            dgBill.BackgroundColor = Color.White;
            dgBill.BorderStyle = BorderStyle.FixedSingle;
            dgBill.EnableHeadersVisualStyles = false;

            // Column headers
            dgBill.ColumnHeadersDefaultCellStyle.BackColor = tableBlue;
            dgBill.ColumnHeadersDefaultCellStyle.ForeColor = textWhite;
            dgBill.ColumnHeadersDefaultCellStyle.SelectionBackColor = tableBlue;
            dgBill.ColumnHeadersDefaultCellStyle.SelectionForeColor = textWhite;
            dgBill.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            // All data rows
            dgBill.DefaultCellStyle.BackColor = tableBlue;
            dgBill.DefaultCellStyle.ForeColor = textWhite;
            dgBill.DefaultCellStyle.SelectionBackColor = tableBlue;
            dgBill.DefaultCellStyle.SelectionForeColor = textWhite;

            dgBill.RowsDefaultCellStyle.BackColor = tableBlue;
            dgBill.RowsDefaultCellStyle.ForeColor = textWhite;
            dgBill.RowsDefaultCellStyle.SelectionBackColor = tableBlue;
            dgBill.RowsDefaultCellStyle.SelectionForeColor = textWhite;

            // Alternating rows
            dgBill.AlternatingRowsDefaultCellStyle.BackColor = tableBlue;
            dgBill.AlternatingRowsDefaultCellStyle.ForeColor = textWhite;
            dgBill.AlternatingRowsDefaultCellStyle.SelectionBackColor = tableBlue;
            dgBill.AlternatingRowsDefaultCellStyle.SelectionForeColor = textWhite;

            // Override designer row-template styles
            dgBill.RowTemplate.DefaultCellStyle.BackColor = tableBlue;
            dgBill.RowTemplate.DefaultCellStyle.ForeColor = textWhite;
            dgBill.RowTemplate.DefaultCellStyle.SelectionBackColor = tableBlue;
            dgBill.RowTemplate.DefaultCellStyle.SelectionForeColor = textWhite;

            dgBill.RowHeadersDefaultCellStyle.BackColor = tableBlue;
            dgBill.RowHeadersDefaultCellStyle.ForeColor = textWhite;
            dgBill.GridColor = Color.FromArgb(190, 205, 220);

            // Override any styles already assigned to existing cells.
            foreach (DataGridViewRow row in dgBill.Rows)
            {
                row.DefaultCellStyle.BackColor = tableBlue;
                row.DefaultCellStyle.ForeColor = textWhite;
                row.DefaultCellStyle.SelectionBackColor = tableBlue;
                row.DefaultCellStyle.SelectionForeColor = textWhite;

                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Style.BackColor = tableBlue;
                    cell.Style.ForeColor = textWhite;
                    cell.Style.SelectionBackColor = tableBlue;
                    cell.Style.SelectionForeColor = textWhite;
                }
            }
        }
    }
}
