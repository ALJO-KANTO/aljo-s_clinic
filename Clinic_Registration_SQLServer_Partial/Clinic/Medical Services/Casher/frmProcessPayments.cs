
using Clinic_Business;
using Clinic_Common;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Data;
using MySql.Data.MySqlClient;
using Clinic_DataAccess;
using System.Windows.Forms;
using System.Globalization;
//test
namespace Clinic.Medical_Services.Casher
{
    public partial class frmProcessPayments : Form
    {
        private int _BillID;



        public frmProcessPayments(int BillID)
        {
            InitializeComponent();

            InitializeAccountPaymentOptions();
            ApplyPaymentTranslations();
            ApplyPaymentTheme();

            lbCurrentUser.Text = clsGlobal.PersonName ?? string.Empty;

            _BillID = BillID;

            LoadPaymentScreenDetails(BillID);
        }

        public frmProcessPayments()
        {
            InitializeComponent();

            InitializeAccountPaymentOptions();
            ApplyPaymentTranslations();
            ApplyPaymentTheme();

            lbCurrentUser.Text = clsGlobal.PersonName ?? string.Empty;
        }


        // Account selector is added in code so the existing Designer remains intact.
        private ComboBox cmbPaymentAccount;
        private Label lblPaymentAccount;
        private DataTable _paymentAccounts;
        private decimal _baseSubtotalBeforeDiscountAndTax;
        private decimal _taxAmount;
        private decimal _alreadyPaid;
        private decimal _originalDiscount;
        private bool _isLoadingPaymentDetails;

        private void InitializeAccountPaymentOptions()
        {
            // All radio buttons MUST share one parent to be mutually exclusive.
            pnlPaymentMethods.Location = new Point(109, 317);
            pnlPaymentMethods.Size = new Size(812, 49);
            pnlPaymentMethods.BackColor = Color.White;
            pnlPaymentMethods.Visible = true;

            pnlPaymentMethods.Controls.Add(rdbCash);
            pnlPaymentMethods.Controls.Add(rdbCreditCard);
            pnlPaymentMethods.Controls.Add(radioButton1);
            pnlPaymentMethods.Controls.Add(rdbBank);
            rdbCash.AutoCheck = true;
            rdbCreditCard.AutoCheck = true;
            radioButton1.AutoCheck = true;
            rdbBank.AutoCheck = true;
            rdbCash.Checked = false;
            rdbCreditCard.Checked = false;
            radioButton1.Checked = false;
            rdbBank.Checked = false;
            rdbCash.Location = new Point(16, 7);
            rdbCreditCard.Location = new Point(168, 7);
            radioButton1.Location = new Point(360, 7);
            rdbBank.Location = new Point(620, 7);
            radioButton1.Paint += radioButton_Paint;
            rdbCash.CheckedChanged += RadioB_CheckedChanged;
            rdbCreditCard.CheckedChanged += RadioB_CheckedChanged;
            rdbBank.CheckedChanged += RadioB_CheckedChanged;
            radioButton1.CheckedChanged += RadioB_CheckedChanged;
            pictureBox1.Visible = false; // remove old Payment App image
            rdbBank.Text = "Bank";
            rdbBank.CheckedChanged += PaymentAccountMethodChanged;
            rdbCash.CheckedChanged += PaymentAccountMethodChanged;
            rdbCreditCard.CheckedChanged += PaymentAccountMethodChanged;
            radioButton1.CheckedChanged += PaymentAccountMethodChanged;

            lblPaymentAccount = new Label
            {
                Name = "lblPaymentAccount",
                Text = "Account Name",
                ForeColor = Color.FromArgb(22, 74, 117),
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                AutoSize = true,
                Location = new Point(125, 375)
            };
            cmbPaymentAccount = new ComboBox
            {
                Name = "cmbPaymentAccount",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 11F),
                Location = new Point(310, 373),
                Size = new Size(340, 34),
                BackColor = Color.White,
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat
            };
            panel6.Visible = false; // remove the divider beside Account Name
            label16.Visible = false; // duplicate Amount to Pay label
            lbAmmountToPay.Visible = false; // duplicate Amount to Pay value
            label4.Text = "Amount to Pay";

            Controls.Add(lblPaymentAccount);
            Controls.Add(cmbPaymentAccount);
            lblPaymentAccount.BringToFront();
            cmbPaymentAccount.BringToFront();
            LoadAllPaymentAccounts();
            cmbPaymentAccount.SelectedIndex = -1;
            btnConfirmPayment.Enabled = false;
            txtDiscount.TextChanged -= txtDiscount_TextChanged;
            txtDiscount.TextChanged += txtDiscount_TextChanged;
            txtAmountReceived.TextChanged -= txtAmountReceived_TextChanged;
            txtAmountReceived.TextChanged += txtAmountReceived_TextChanged;
        }

        private static readonly Color ThemeBlue = Color.FromArgb(22, 74, 117);
        private static readonly Color ThemeLightBlue = Color.FromArgb(235, 243, 250);

        // Applies the invoice page white-and-blue theme without changing payment logic.
        private void ApplyPaymentTheme()
        {
            BackColor = Color.White;
            ForeColor = Color.FromArgb(35, 45, 55);

            panTitle.BackColor = ThemeBlue;
            lblTitle.ForeColor = Color.White;
            label5.ForeColor = Color.White;
            lbCurrentUser.ForeColor = Color.White;
            btnExit.ForeColor = Color.White;
            btnExit.BackColor = ThemeBlue;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderColor = Color.White;

            panel1.BackColor = Color.White;
            panel4.BackColor = ThemeLightBlue;
            panel4.ForeColor = Color.FromArgb(35, 45, 55);
            lbPlaceHolederBillID.BackColor = Color.White;
            lbPlaceHolederBillID.ForeColor = Color.Gray;
            pnlPaymentMethods.BackColor = Color.White;

            foreach (Control control in Controls)
                ApplyPaymentControlTheme(control);

            // Explicitly style every form-level label. These controls are on
            // white panels, so white Designer ForeColor values make them disappear.
            foreach (Label label in new[]
            {
                label1, label2, label4, label6, label7, label8, label9,
                label10, label12, label13, label14, label15, label16,
                label17, label18, label19, lblSubtotal, lblDiscount,
                lblFinalPaymentDue, lbAmmountToPay, lblTax, lblMedicines,
                lblAppoinmentFees, lblServices, lblFinalTotal,
                lblPaymentAmmount, lblPayment, lbTotalBillAmount
            })
            {
                label.ForeColor = ThemeBlue;
                label.BackColor = Color.Transparent;
            }

            // Keep the title bar and its text white after recursive styling.
            panTitle.BackColor = ThemeBlue;
            lblTitle.ForeColor = Color.White;
            label5.ForeColor = Color.White;
            lbCurrentUser.ForeColor = Color.White;
            btnExit.ForeColor = Color.White;
            btnExit.BackColor = ThemeBlue;
            lbPlaceHolederBillID.ForeColor = Color.Gray;

            foreach (Panel separator in new[] { panel2, panel3, panel5, panel6, panel7, panel8, panel9 })
                separator.BackColor = ThemeBlue;

            foreach (TextBox textBox in new[] { txtSerachByBillID, txtAmountToPay, txtAmountReceived, txtDiscount })
            {
                textBox.BackColor = Color.White;
                textBox.ForeColor = Color.Black;
                textBox.BorderStyle = BorderStyle.FixedSingle;
            }

            foreach (RadioButton radio in new[] { rdbCash, rdbCreditCard, rdbBank, radioButton1 })
            {
                radio.ForeColor = ThemeBlue;
                radio.BackColor = Color.White;
                radio.Invalidate();
            }

            if (lblPaymentAccount != null)
                lblPaymentAccount.ForeColor = ThemeBlue;

            if (cmbPaymentAccount != null)
            {
                cmbPaymentAccount.BackColor = Color.White;
                cmbPaymentAccount.ForeColor = Color.Black;
                cmbPaymentAccount.FlatStyle = FlatStyle.Flat;
            }

            btnConfirmPayment.BackColor = ThemeBlue;
            btnConfirmPayment.ForeColor = Color.White;
            btnConfirmPayment.FlatStyle = FlatStyle.Flat;
            btnConfirmPayment.FlatAppearance.BorderSize = 0;

            dgvBillDetails.BackgroundColor = Color.White;
            dgvBillDetails.BorderStyle = BorderStyle.None;
            dgvBillDetails.EnableHeadersVisualStyles = false;
            dgvBillDetails.ColumnHeadersDefaultCellStyle.BackColor = ThemeBlue;
            dgvBillDetails.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvBillDetails.ColumnHeadersDefaultCellStyle.SelectionBackColor = ThemeBlue;
            dgvBillDetails.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgvBillDetails.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvBillDetails.DefaultCellStyle.BackColor = Color.White;
            dgvBillDetails.DefaultCellStyle.ForeColor = Color.FromArgb(35, 45, 55);
            dgvBillDetails.DefaultCellStyle.SelectionBackColor = ThemeLightBlue;
            dgvBillDetails.DefaultCellStyle.SelectionForeColor = Color.FromArgb(35, 45, 55);
            dgvBillDetails.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(247, 250, 253);
            dgvBillDetails.GridColor = Color.FromArgb(215, 226, 237);
            dgvBillDetails.RowTemplate.DefaultCellStyle.BackColor = Color.White;
            dgvBillDetails.RowTemplate.DefaultCellStyle.ForeColor = Color.FromArgb(35, 45, 55);
            dgvBillDetails.RowTemplate.DefaultCellStyle.SelectionBackColor = ThemeLightBlue;
            dgvBillDetails.RowTemplate.DefaultCellStyle.SelectionForeColor = Color.FromArgb(35, 45, 55);
        }

        private void ApplyPaymentControlTheme(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Label label)
                    label.ForeColor = ThemeBlue;
                else if (control is TextBox textBox)
                {
                    textBox.BackColor = Color.White;
                    textBox.ForeColor = Color.Black;
                }
                else if (control is RadioButton radio)
                {
                    radio.ForeColor = ThemeBlue;
                    radio.BackColor = Color.White;
                }
                else if (control is Panel panel && panel != panTitle && panel != panel4)
                    panel.BackColor = Color.White;

                if (control.HasChildren)
                    ApplyPaymentControlTheme(control);
            }
        }

        private void LoadAllPaymentAccounts()
        {
            _paymentAccounts = new DataTable();
            using (var connection = new MySqlConnection(clsDataAccessSettings.ConnectionString))
            using (var command = new MySqlCommand(
                "SELECT id, name FROM tbl_coa_level_4 ORDER BY name, id", connection))
            using (var adapter = new MySqlDataAdapter(command))
            {
                adapter.Fill(_paymentAccounts);
            }
            cmbPaymentAccount.DisplayMember = "name";
            cmbPaymentAccount.ValueMember = "id";
            cmbPaymentAccount.DataSource = _paymentAccounts;
            cmbPaymentAccount.SelectedIndex = -1;
        }

        private void PaymentAccountMethodChanged(
      object sender, EventArgs e)
        {
            if (cmbPaymentAccount == null ||
                _paymentAccounts == null)
                return;

            string accountKey;

            if (rdbCash.Checked)
            {
                accountKey = "Default Account For Cash";
            }
            else if (rdbBank.Checked ||
                     rdbCreditCard.Checked)
            {
                accountKey = "Default Account For Bank";
            }
            else if (radioButton1.Checked)
            {
                accountKey = "Insurance";
            }
            else
            {
                cmbPaymentAccount.SelectedIndex = -1;
                return;
            }

            int selectedId =
                BindCombos.SelectDefaultLevelAccount(
                    accountKey);

            cmbPaymentAccount.SelectedIndex = -1;

            if (selectedId > 0)
            {
                cmbPaymentAccount.SelectedValue =
                    selectedId;
            }

            txtAmountReceived_TextChanged(
                null, null);
        }

        private readonly Dictionary<Control, string> _originalTexts =
            new Dictionary<Control, string>();

        private readonly Dictionary<DataGridViewColumn, string> _originalHeaders =
            new Dictionary<DataGridViewColumn, string>();

        private string T(string text)
        {
            return TranslationClass.Translate(
                text,
                TranslationClass.IsArabic);
        }

        private void ApplyPaymentTranslations()
        {
            bool arabic = TranslationClass.IsArabic;

            SuspendLayout();

            try
            {
                RightToLeft = arabic
                    ? RightToLeft.Yes
                    : RightToLeft.No;

                RightToLeftLayout = arabic;

                TranslateControls(this, arabic);
                TranslateBillGridHeaders();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        private void TranslateControls(Control parent, bool arabic)
        {
            foreach (Control control in parent.Controls)
            {
                // Do not translate user-entered values.
                bool translatable =
                    control is Label ||
                    control is Button ||
                    control is CheckBox ||
                    control is RadioButton ||
                    control is GroupBox;

                if (translatable)
                {
                    if (!_originalTexts.ContainsKey(control))
                        _originalTexts[control] = control.Text;

                    string english = _originalTexts[control];

                    if (!string.IsNullOrWhiteSpace(english))
                    {
                        control.Text = arabic
                            ? T(english)
                            : english;
                    }

                    control.RightToLeft = arabic
                        ? RightToLeft.Yes
                        : RightToLeft.No;

                    if (control is Label label)
                    {
                        // Preserve centered labels.
                        if (label.TextAlign != ContentAlignment.MiddleCenter)
                        {
                            label.TextAlign = arabic
                                ? ContentAlignment.MiddleRight
                                : ContentAlignment.MiddleLeft;
                        }
                    }
                }

                if (control.HasChildren)
                    TranslateControls(control, arabic);
            }
        }

        private void TranslateBillGridHeaders()
        {
            if (dgvBillDetails == null)
                return;

            bool arabic = TranslationClass.IsArabic;

            foreach (DataGridViewColumn column in dgvBillDetails.Columns)
            {
                if (!_originalHeaders.ContainsKey(column))
                    _originalHeaders[column] = column.HeaderText;

                string english = _originalHeaders[column];

                column.HeaderText = arabic
                    ? T(english)
                    : english;
            }

            dgvBillDetails.RightToLeft = arabic
                ? RightToLeft.Yes
                : RightToLeft.No;

            dgvBillDetails.ColumnHeadersDefaultCellStyle.Alignment =
                arabic
                    ? DataGridViewContentAlignment.MiddleRight
                    : DataGridViewContentAlignment.MiddleLeft;
        }


        private void ShowTranslatedMessage(
            string message,
            string title,
            MessageBoxIcon icon)
        {
            MessageBox.Show(
                T(message),
                T(title),
                MessageBoxButtons.OK,
                icon);
        }

        private void LoadPaymentScreenDetails(int billID)
        {
            try
            {
                _isLoadingPaymentDetails = true;
                clsBillingService paymentSummary = new clsBillingService(billID);

                if (!paymentSummary.IsFound)
                {
                    ShowTranslatedMessage("Bill not found. Bill ID: " + billID, "Bill Not Found", MessageBoxIcon.Warning);
                    btnConfirmPayment.Enabled = false;
                    return;
                }

                txtSerachByBillID.Text = paymentSummary.BillNumber;
                DataTable billRows = paymentSummary.BillDetailsTable;
                decimal gridTotal = 0m;
                decimal medicineTotal = 0m;
                decimal servicesTotal = 0m;
                decimal labTotal = 0m;
                decimal appointmentTotal = 0m;

                if (billRows != null)
                {
                    foreach (DataRow row in billRows.Rows)
                    {
                        if (!billRows.Columns.Contains("Total") || row["Total"] == DBNull.Value) continue;
                        decimal lineTotal = Convert.ToDecimal(row["Total"]);
                        gridTotal += lineTotal;
                        string itemType = billRows.Columns.Contains("ItemType") ? Convert.ToString(row["ItemType"]) : string.Empty;
                        switch ((itemType ?? string.Empty).Trim().ToLowerInvariant())
                        {
                            case "medicine": medicineTotal += lineTotal; break;
                            case "service": servicesTotal += lineTotal; break;
                            case "laboratory":
                            case "lab": labTotal += lineTotal; break;
                            case "appointment": appointmentTotal += lineTotal; break;
                        }
                    }
                }

                _baseSubtotalBeforeDiscountAndTax = paymentSummary.TotalBeforeDiscountAndTax > 0m
                    ? paymentSummary.TotalBeforeDiscountAndTax : gridTotal;
                _taxAmount = paymentSummary.TotalTax;
                _alreadyPaid = paymentSummary.PaymentAmount;

                if (_baseSubtotalBeforeDiscountAndTax <= 0m)
                    _baseSubtotalBeforeDiscountAndTax = gridTotal;

                lblSubtotal.Text = _baseSubtotalBeforeDiscountAndTax.ToString("N2");
                lblMedicines.Text = (paymentSummary.MedicinesTotal > 0m ? paymentSummary.MedicinesTotal : medicineTotal).ToString("N2");
                lblServices.Text = (paymentSummary.ServicesTotal > 0m ? paymentSummary.ServicesTotal : servicesTotal + labTotal).ToString("N2");
                lblAppoinmentFees.Text = (paymentSummary.AppointmentFees > 0m ? paymentSummary.AppointmentFees : appointmentTotal).ToString("N2");
                lblTax.Text = _taxAmount.ToString("N2");
                lblPaymentAmmount.Text = _alreadyPaid.ToString("N2");

                // Existing bill discount is the starting value; user edits are previewed locally.
                _originalDiscount = paymentSummary.TotalDiscount;

                txtDiscount.Text = _originalDiscount.ToString(
                    "N2",
                    CultureInfo.InvariantCulture
                );

                UpdateDiscountAndPaymentTotals();
                dgvBillDetails.DataSource = billRows;
                foreach (DataGridViewColumn column in dgvBillDetails.Columns)
                {
                    if (string.Equals(column.Name, "Price", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(column.Name, "Total", StringComparison.OrdinalIgnoreCase))
                        column.DefaultCellStyle.Format = "N2";
                }
                TranslateBillGridHeaders();
                UpdateDiscountAndPaymentTotals();
            }
            catch (Exception ex)
            {
                btnConfirmPayment.Enabled = false;
                MessageBox.Show(ex.GetBaseException().Message, T("Unable to Load Payment Details"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isLoadingPaymentDetails = false;
                UpdateConfirmPaymentAvailability();
            }
        }

        private void txtDiscount_TextChanged(object sender, EventArgs e)
        {
            if (_isLoadingPaymentDetails) return;
            UpdateDiscountAndPaymentTotals();
        }

        private bool UpdateDiscountAndPaymentTotals()
        {
            if (!TryGetDiscount(out decimal discount))
            {
                btnConfirmPayment.Enabled = false;
                return false;
            }

            decimal finalTotal =
                _baseSubtotalBeforeDiscountAndTax
                - discount
                + _taxAmount;

            finalTotal = Math.Max(finalTotal, 0m);

            decimal balanceDue = Math.Max(
                finalTotal - _alreadyPaid, 0m);

            lblDiscount.Text = discount.ToString("N2");
            lblFinalTotal.Text = finalTotal.ToString("N2");
            lbTotalBillAmount.Text = finalTotal.ToString("N2");
            lblFinalPaymentDue.Text = balanceDue.ToString("N2");

            txtAmountToPay.Text = balanceDue.ToString("N2");

            UpdatePaymentStatusText();
            UpdateConfirmPaymentAvailability();

            return true;
        }

        private void UpdatePaymentStatusText()
        {
            if (!decimal.TryParse(txtAmountToPay.Text.Trim(), out decimal due) ||
                !decimal.TryParse(txtAmountReceived.Text.Trim(), out decimal received)) return;

            if (received > due && !(rdbCash.Checked))
            {
                lblChangeDue.Text = T("Amount cannot exceed the required total!");
                lblChangeDue.ForeColor = Color.DarkRed;
            }
            else if (received >= due)
            {
                lblChangeDue.Text = T("Change to return") + ": " + Math.Max(received - due, 0m).ToString("N2");
                lblChangeDue.ForeColor = Color.Green;
            }
            else
            {
                lblChangeDue.Text = T("Remaining Debt") + ": " + Math.Max(due - received, 0m).ToString("N2");
                lblChangeDue.ForeColor = Color.OrangeRed;
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lbPlaceHolederBillID_Click(
            object sender, EventArgs e)
        {
            txtSerachByBillID.Focus();
        }

        private void radioButton_Paint(
            object sender, PaintEventArgs e)
        {
            RadioButton radioButton = (RadioButton)sender;

            e.Graphics.Clear(Color.White);

            e.Graphics.SmoothingMode =
                System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            using (Brush textBrush = new SolidBrush(Color.FromArgb(22, 74, 117)))
            {
                e.Graphics.DrawString(
                    radioButton.Text,
                    radioButton.Font,
                    textBrush,
                    20,
                    0);
            }

            Rectangle outerCircle =
                new Rectangle(2, 4, 14, 14);

            using (Brush bgBrush =
                   new SolidBrush(Color.White))
            using (Pen borderPen =
                   new Pen(Color.FromArgb(22, 74, 117), 1.5f))
            {
                e.Graphics.FillEllipse(bgBrush, outerCircle);
                e.Graphics.DrawEllipse(borderPen, outerCircle);
            }

            if (radioButton.Checked)
            {
                Rectangle innerDot =
                    new Rectangle(6, 8, 6, 6);

                using (Brush dotBrush =
                       new SolidBrush(ThemeBlue))
                {
                    e.Graphics.FillEllipse(dotBrush, innerDot);
                }
            }
        }

        private void txtSerachByBillID_TextChanged(
            object sender, EventArgs e)
        {
            lbPlaceHolederBillID.Visible =
                string.IsNullOrEmpty(txtSerachByBillID.Text);
        }

        private void frmProcessPayments_Load(
            object sender, EventArgs e)
        {
            ApplyPaymentTranslations();
            ApplyPaymentTheme();
            lbCurrentUser.Text = clsGlobal.PersonName ?? string.Empty;
            UpdateConfirmPaymentAvailability();
        }

        private void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            if (!ValidateChildren())
            {
                ShowTranslatedMessage(
                    "Please fill all required fields correctly.",
                    "Validation Error",
                    MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (_BillID <= 0)
                {
                    ShowTranslatedMessage("Invalid Bill ID.", "Payment Error", MessageBoxIcon.Warning);
                    return;
                }

                clsBillingService summary = new clsBillingService(_BillID);
                if (!summary.IsFound)
                {
                    ShowTranslatedMessage("Bill not found.", "Payment Error", MessageBoxIcon.Warning);
                    return;
                }

                if (!UpdateDiscountAndPaymentTotals()) return;

                if (!TryGetDiscount(out decimal discount))
                {
                    ShowTranslatedMessage(
                        "Enter a valid discount amount.",
                        "Input Error",
                        MessageBoxIcon.Warning);
                    return;
                }
                decimal discountedTotal = Math.Max(
                    _baseSubtotalBeforeDiscountAndTax - discount + _taxAmount, 0m);
                decimal balanceDue = Math.Max(discountedTotal - _alreadyPaid, 0m);
                bool discountChanged = discount != _originalDiscount;

                // A discount-only save is valid when it closes the outstanding balance.
                // It must not create a zero-value payment or journal entry.
                if (balanceDue <= 0m)
                {
                    if (!discountChanged)
                    {
                        ShowTranslatedMessage(
                            "This bill has no outstanding balance.",
                            "Payment Error",
                            MessageBoxIcon.Information);
                        return;
                    }

                    if (MessageBox.Show(
                            T("Are you sure you want to save this invoice discount?"),
                            T("Confirm Discount"),
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question) != DialogResult.Yes)
                        return;

                    btnConfirmPayment.Enabled = false;
                    clsPayment discountUpdate = new clsPayment
                    {
                        BillID = _BillID,
                        PaymentAmount = 0m,
                        DiscountedTotal = discountedTotal,
                        PaymentMethod = "Cash",
                        CreatedByUserID = clsGlobal.CurrentUser.UserID,
                        Status = enPaymetnStatus.Paid
                    };

                    if (!discountUpdate.Save())
                    {
                        ShowTranslatedMessage("Unable to save invoice discount.", "Payment Error", MessageBoxIcon.Error);
                        return;
                    }

                    ShowTranslatedMessage("Invoice discount has been saved successfully.", "Success", MessageBoxIcon.Information);
                    _originalDiscount = discount;
                    return;
                }

                if (!(rdbCash.Checked || rdbCreditCard.Checked || rdbBank.Checked || radioButton1.Checked))
                {
                    ShowTranslatedMessage("Select a payment method.", "Payment Error", MessageBoxIcon.Warning);
                    return;
                }

                string cleanAmountReceived = (txtAmountReceived.Text ?? string.Empty).Replace("$", "").Trim();
                if (!decimal.TryParse(cleanAmountReceived, out decimal amountReceived) || amountReceived <= 0m)
                {
                    ShowTranslatedMessage("Enter a valid payment amount.", "Input Error", MessageBoxIcon.Warning);
                    return;
                }

                string paymentMethod = rdbCash.Checked ? "Cash"
                    : rdbBank.Checked ? "Bank"
                    : rdbCreditCard.Checked ? "Credit Card"
                    : radioButton1.Checked ? "Insurance" : string.Empty;

                if (paymentMethod == "Insurance")
                {
                    string message = TranslationClass.IsArabic
                        ? "هل تم استلام مبلغ التأمين فعلياً من شركة التأمين؟"
                        : "Has the payment actually been received from the insurance company?";
                    string title = TranslationClass.IsArabic ? "دفعة التأمين" : "Insurance Payment";
                    if (MessageBox.Show(message, title, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                        return;
                }

                if (cmbPaymentAccount.SelectedValue == null ||
                    !int.TryParse(Convert.ToString(cmbPaymentAccount.SelectedValue), out int debitAccountId) ||
                    debitAccountId <= 0)
                {
                    ShowTranslatedMessage("Select a valid account name.", "Accounting Configuration", MessageBoxIcon.Warning);
                    return;
                }

                int creditAccountId = BindCombos.SelectDefaultLevelAccount("Patient");
                if (creditAccountId <= 0)
                {
                    ShowTranslatedMessage("Patient account is not configured.", "Accounting Configuration", MessageBoxIcon.Warning);
                    return;
                }
                if (debitAccountId == creditAccountId)
                {
                    ShowTranslatedMessage("Debit and credit accounts cannot be the same.", "Accounting Configuration", MessageBoxIcon.Warning);
                    return;
                }

                if (paymentMethod != "Cash" && amountReceived > balanceDue)
                {
                    ShowTranslatedMessage("Non-cash payment cannot exceed the amount due.", "Input Error", MessageBoxIcon.Warning);
                    return;
                }

                decimal actualPayment = Math.Min(amountReceived, balanceDue);
                decimal minimumRequired = balanceDue * 0.70m;
                if (actualPayment < minimumRequired)
                {
                    string message = TranslationClass.IsArabic
                        ? "الحد الأدنى المطلوب للدفع هو 70٪: " + minimumRequired.ToString("N2")
                        : "Minimum required payment is 70%: " + minimumRequired.ToString("N2");
                    MessageBox.Show(message, T("Policy Restriction"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (MessageBox.Show(
                        T("Are you sure you want to confirm this payment?"),
                        T("Confirm Payment"),
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                btnConfirmPayment.Enabled = false;
                clsPayment payment = new clsPayment
                {
                    BillID = _BillID,
                    PaymentMethod = paymentMethod,
                    DebitAccountID = debitAccountId,
                    CreditAccountID = creditAccountId,
                    PaymentAmount = actualPayment,
                    DiscountedTotal = discountedTotal,
                    PaymentDate = DateTime.Now,
                    CreatedByUserID = clsGlobal.CurrentUser.UserID,
                    Status = (_alreadyPaid + actualPayment) >= discountedTotal
                        ? enPaymetnStatus.Paid : enPaymetnStatus.Partial
                };

                if (!payment.Save())
                {
                    ShowTranslatedMessage("Unable to save payment.", "Payment Error", MessageBoxIcon.Error);
                    return;
                }

                decimal changeToReturn = Math.Max(amountReceived - balanceDue, 0m);
                string successMessage = T("Payment has been processed successfully!");
                if (changeToReturn > 0m)
                    successMessage += Environment.NewLine + T("Change to return") + ": " + changeToReturn.ToString("N2");
                MessageBox.Show(successMessage, T("Success"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                _originalDiscount = discount;
                txtAmountReceived.Clear();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex);
                ShowTranslatedMessage(ex.GetBaseException().Message, "Payment Database Error", MessageBoxIcon.Error);
            }
            finally
            {
                if (_BillID > 0) LoadPaymentScreenDetails(_BillID);
            }
        }

        private void txtAmountReceived_TextChanged(object sender, EventArgs e)
        {
            UpdatePaymentStatusText();
            UpdateConfirmPaymentAvailability();
        }

        private void txtAmountToPay_TextChanged(object sender, EventArgs e)
        {
            UpdateConfirmPaymentAvailability();
        }

        private void UpdateConfirmPaymentAvailability()
        {
            bool validDiscount =
     TryGetDiscount(out decimal discount);

            if (!validDiscount)
            {
                btnConfirmPayment.Enabled = false;
                return;
            }

            decimal finalTotal = Math.Max(
                _baseSubtotalBeforeDiscountAndTax
                - discount
                + _taxAmount, 0m);

            decimal due = Math.Max(
                finalTotal - _alreadyPaid, 0m);

            bool discountChanged = discount != _originalDiscount;

            // Allow saving a discount that closes the outstanding balance.
            if (due <= 0m)
            {
                btnConfirmPayment.Enabled = discountChanged;
                return;
            }

            bool methodSelected =
                rdbCash.Checked ||
                rdbCreditCard.Checked ||
                rdbBank.Checked ||
                radioButton1.Checked;

            bool validReceived = decimal.TryParse(
                txtAmountReceived.Text.Trim(),
                out decimal received) && received > 0m;

            bool accountSelected =
                cmbPaymentAccount != null &&
                cmbPaymentAccount.SelectedValue != null;

            bool paymentWithinLimit =
                rdbCash.Checked || received <= due;

            bool meetsPolicy =
                validReceived && received >= due * 0.70m;

            btnConfirmPayment.Enabled =
                methodSelected &&
                validReceived &&
                accountSelected &&
                paymentWithinLimit &&
                meetsPolicy;
        }

        private void RadioB_CheckedChanged(
            object sender, EventArgs e)
        {
            if (sender is RadioButton radio && radio.Checked)
                PaymentAccountMethodChanged(sender, e);

            txtAmountReceived_TextChanged(null, null);
            UpdateConfirmPaymentAvailability();
        }
        private bool TryGetDiscount(out decimal discount)
        {
            discount = 0m;

            string value = (txtDiscount.Text ?? string.Empty)
                .Replace("AED", "")
                .Replace("$", "")
                .Trim();

            if (string.IsNullOrWhiteSpace(value))
                return true;

            bool parsed =
                decimal.TryParse(
                    value,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out discount)
                ||
                decimal.TryParse(
                    value,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out discount);

            return parsed &&
                   discount >= 0m &&
                   discount <= _baseSubtotalBeforeDiscountAndTax;
        }
    }
}
