using Clinic_Business;
using Clinic_Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic.Medical_Services.Visit
{
    public partial class frmAddUpdateMedicineToPrescription : Form
    {
        public event Action<object> DataBack;
        public enum enMode { AddNew = 1, Update = 2, ShowVisit = 3 }
        private enMode _Mode = enMode.AddNew;
        private DataRow _Row;
        private DataTable _dtMedicines;
        private decimal _TaxRate = 0.0m;
        private decimal _price = 0.0m;
        public frmAddUpdateMedicineToPrescription(
      ref DataTable dtMedicines)
        {
            InitializeComponent();

            _dtMedicines = dtMedicines;
            _Mode = enMode.AddNew;

            isArabic = TranslationClass.IsArabic;

            ApplyLanguageLayout();
        }
        public frmAddUpdateMedicineToPrescription(
      ref DataTable dtMedicines, DataRow Row)
        {
            InitializeComponent();

            _Mode = enMode.Update;
            _dtMedicines = dtMedicines;
            _Row = Row;

            isArabic = TranslationClass.IsArabic;

            ApplyLanguageLayout();
        }
        private void ApplyLanguageLayout()
        {
            SuspendLayout();

            btnClose.CausesValidation = false;

            errorProvider1.RightToLeft = isArabic;
            // Translate all existing controls.
            TranslationHelper.TranslateAnyForm(this, isArabic);

            // Form direction.
            RightToLeft = isArabic
                ? RightToLeft.Yes
                : RightToLeft.No;

            RightToLeftLayout = isArabic;

            // Apply alignment to input controls.
            ApplyControlAlignment(this);

            // Keep medicine title centered.
            lblTitle.TextAlign =
                ContentAlignment.MiddleCenter;

            // Form title.
            Text = T(
                _Mode == enMode.AddNew
                    ? "Add New Medicine"
                    : "Update Medicine Info");

            ResumeLayout(true);
        }
        private void ApplyControlAlignment(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                control.RightToLeft = isArabic
                    ? RightToLeft.Yes
                    : RightToLeft.No;

                if (control is TextBox textBox)
                {
                    textBox.TextAlign = isArabic
                        ? HorizontalAlignment.Right
                        : HorizontalAlignment.Left;
                }
                else if (control is NumericUpDown numeric)
                {
                    numeric.TextAlign =
                        HorizontalAlignment.Center;
                }
                else if (control is ComboBox comboBox)
                {
                    comboBox.RightToLeft = isArabic
                        ? RightToLeft.Yes
                        : RightToLeft.No;
                }
                else if (control is Label label)
                {
                    label.TextAlign = isArabic
                        ? ContentAlignment.MiddleRight
                        : ContentAlignment.MiddleLeft;
                }
                else if (control is Button button)
                {
                    button.TextAlign =
                        ContentAlignment.MiddleCenter;
                }

                if (control.HasChildren &&
                    !(control is NumericUpDown) &&
                    !(control is ComboBox))
                {
                    ApplyControlAlignment(control);
                }
            }
        }
        private void _FillMedicensInCheckBox()
        {
            DataTable dtMedicines = new DataTable();

            string query = @"
        SELECT
            id AS MedicineID,
            name AS MedicineName,
            COALESCE(sales_price, 0) AS MedicinePrice,
            0 AS TaxRate
        FROM tbl_items
        WHERE TRIM(type) IN ('11', '11 - Inventory Part')
          AND state = 0
          AND active = 0
        ORDER BY name;";

            try
            {
                using (MySql.Data.MySqlClient.MySqlConnection connection =
                    Clinic_DataAccess.ClinicDatabase.GetConnection())
                {
                    using (MySql.Data.MySqlClient.MySqlDataAdapter adapter =
                        new MySql.Data.MySqlClient.MySqlDataAdapter(
                            query, connection))
                    {
                        adapter.Fill(dtMedicines);
                    }
                }

                cbMedicines.DataSource = null;
                cbMedicines.DisplayMember = "MedicineName";
                cbMedicines.ValueMember = "MedicineID";
                cbMedicines.DataSource = dtMedicines;

                if (dtMedicines.Rows.Count > 0)
                {
                    cbMedicines.SelectedIndex = 0;
                }
                else
                {
                    _price = 0m;
                    _TaxRate = 0m;

                    lblMedicinePrice.Text = "0.00";

                    ShowTranslatedMessage(
                        T("No medicines found.") + "\n\n" +
                        T("Please register medicines in Item Master and verify their item type and active status."),
                        "Medicine List",
                        MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                cbMedicines.DataSource = null;

                _price = 0m;
                _TaxRate = 0m;

                lblMedicinePrice.Text = "0.00";

                ShowTranslatedMessage(
                    T("Unable to load medicines:") +
                    "\n" + ex.Message,
                    "Database Error",
                    MessageBoxIcon.Error);
            }
        }
        private DialogResult ShowTranslatedMessage(
    string message,
    string title,
    MessageBoxIcon icon = MessageBoxIcon.Information)
        {
            MessageBoxOptions options = isArabic
                ? MessageBoxOptions.RightAlign |
                  MessageBoxOptions.RtlReading
                : (MessageBoxOptions)0;

            return MessageBox.Show(
                this,
                T(message),
                T(title),
                MessageBoxButtons.OK,
                icon,
                MessageBoxDefaultButton.Button1,
                options);
        }
        private void _ResetDefaultValues()
        {
            _FillMedicensInCheckBox();

            if (cbMedicines.Items.Count > 0)
                cbMedicines.SelectedIndex = 0;

            NUDQuantity.Value = 1;

            txtDosage.Text = "";
            txtInstructions.Text = "";

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = T("Add New Medicine");
            }
            else if (_Mode == enMode.Update)
            {
                lblTitle.Text = T("Update Medicine Info");
            }

            this.Text = lblTitle.Text;
        }

        private void _LoadData()
        {
            if (_Row == null)
            {
                this.Close();
                return;

            }
            cbMedicines.SelectedValue = _Row["MedicineID"];
            NUDQuantity.Value = Convert.ToInt32(_Row["Quantity"]);
            nudFrequency.Value = Convert.ToInt32(_Row["Frequency"]);
            txtDosage.Text = _Row["Dosage"].ToString();
            txtDiscount.Text = _Row["DiscountAmount"].ToString();
            txtInstructions.Text = _Row["Instructions"] == DBNull.Value || _Row["Instructions"] == null ? "" : _Row["Instructions"].ToString();

        }

        private void frmAddUpdateMedicineToPrescription_Load(object sender, EventArgs e)
        {
            _ResetDefaultValues();
            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void txtDosage_Validating(
     object sender, CancelEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDosage.Text))
            {
                e.Cancel = true;

                errorProvider1.SetError(
                    txtDosage,
                    T("This field is required."));
            }
            else
            {
                errorProvider1.SetError(txtDosage, null);
            }
        }

        private void cbMedicines_SelectedIndexChanged(
       object sender, EventArgs e)
        {
            _price = 0m;
            _TaxRate = 0m;

            lblMedicinePrice.Text = "0.00";

            if (cbMedicines.DataSource == null ||
                cbMedicines.SelectedValue == null)
            {
                return;
            }

            if (!int.TryParse(
                cbMedicines.SelectedValue.ToString(),
                out int selectedID))
            {
                return;
            }

            DataTable medicines =
                cbMedicines.DataSource as DataTable;

            if (medicines == null)
                return;

            DataRow[] foundRows = medicines.Select(
                $"MedicineID = {selectedID}");

            if (foundRows.Length == 0)
                return;

            _price = Convert.ToDecimal(
                foundRows[0]["MedicinePrice"]);

            _TaxRate = Convert.ToDecimal(
                foundRows[0]["TaxRate"]);

            decimal totalPrice =
                _price + (_price * (_TaxRate / 100m));

            lblMedicinePrice.Text = totalPrice.ToString("F2");
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            // ==========================================
            // VALIDATE REQUIRED FIELDS
            // ==========================================

            if (!ValidateChildren())
            {
                ShowTranslatedMessage(
                    "Please fill all required fields correctly.",
                    "Validation Error",
                    MessageBoxIcon.Warning);

                return;
            }

            // ==========================================
            // VALIDATE MEDICINE
            // ==========================================

            int selectedMedicineID;

            if (cbMedicines.SelectedValue == null ||
                !int.TryParse(
                    cbMedicines.SelectedValue.ToString(),
                    out selectedMedicineID) ||
                selectedMedicineID <= 0)
            {
                ShowTranslatedMessage(
                    "Please select a medicine first.",
                    "Notice",
                    MessageBoxIcon.Information);

                return;
            }

            int requestedQuantity = (int)NUDQuantity.Value;

            // ==========================================
            // VALIDATE QUANTITY AND FREQUENCY
            // ==========================================

            if (requestedQuantity <= 0 ||
                nudFrequency.Value <= 0)
            {
                ShowTranslatedMessage(
                    "Quantity and frequency must be greater than zero.",
                    "Validation Error",
                    MessageBoxIcon.Warning);

                return;
            }

            // ==========================================
            // VALIDATE DISCOUNT
            // ==========================================

            decimal discount;

            if (!decimal.TryParse(txtDiscount.Text, out discount)
                || discount < 0)
            {
                ShowTranslatedMessage(
                    "Please enter a valid discount amount.",
                    "Validation Error",
                    MessageBoxIcon.Warning);

                return;
            }

            if (!clsDiscount.ValidateDiscount(
                clsGlobal.CurrentUser.RoleID,
                clsDiscount.enTargetType.Medicine,
                discount))
            {
                ShowTranslatedMessage(
                    "Discount exceeds your allowed limit or is invalid for this role.",
                    "Unauthorized",
                    MessageBoxIcon.Error);

                return;
            }

            // ==========================================
            // VALIDATE STOCK
            // ==========================================

            if (clsGlobal.CurrentUser.RoleID ==
                (int)UserRole.Pharmacist)
            {
                if (!clsMedicine.IsMedicineAvailable(
                    selectedMedicineID,
                    requestedQuantity))
                {
                    ShowTranslatedMessage(
                        "This medicine is not available in the required quantity or is out of stock.",
                        "Insufficient Stock",
                        MessageBoxIcon.Warning);

                    return;
                }
            }

            // ==========================================
            // ADD NEW MEDICINE
            // ==========================================

            if (_Mode == enMode.AddNew)
            {
                if (_dtMedicines.Select(
                    $"MedicineID = {selectedMedicineID}")
                    .Length > 0)
                {
                    ShowTranslatedMessage(
                        "This Medicine has already been added.",
                        "Warning",
                        MessageBoxIcon.Warning);

                    return;
                }

                DataRow newRow = _dtMedicines.NewRow();

                newRow["MedicineID"] = selectedMedicineID;
                newRow["SavedMedicineName"] = cbMedicines.Text;
                newRow["Quantity"] = requestedQuantity;
                newRow["Frequency"] = nudFrequency.Value;
                newRow["SavedMedicinePrice"] = _price;
                newRow["Dosage"] = txtDosage.Text;
                newRow["Instructions"] = txtInstructions.Text;
                newRow["DiscountAmount"] = discount;
                newRow["TaxRate"] = _TaxRate;

                _dtMedicines.Rows.Add(newRow);
            }

            // ==========================================
            // UPDATE EXISTING MEDICINE
            // ==========================================

            else if (_Mode == enMode.Update)
            {
                if (_Row == null)
                {
                    ShowTranslatedMessage(
                        "Medicine record not found.",
                        "Error",
                        MessageBoxIcon.Error);

                    return;
                }

                bool duplicateExists = _dtMedicines
                    .Select($"MedicineID = {selectedMedicineID}")
                    .Any(row => row != _Row);

                if (duplicateExists)
                {
                    ShowTranslatedMessage(
                        "This Medicine is already in the list. Cannot update to a duplicate medicine.",
                        "Warning",
                        MessageBoxIcon.Warning);

                    return;
                }

                _Row["MedicineID"] = selectedMedicineID;
                _Row["SavedMedicineName"] = cbMedicines.Text;
                _Row["Quantity"] = requestedQuantity;
                _Row["Frequency"] = nudFrequency.Value;
                _Row["SavedMedicinePrice"] = _price;
                _Row["Dosage"] = txtDosage.Text;
                _Row["Instructions"] = txtInstructions.Text;
                _Row["DiscountAmount"] = discount;
                _Row["TaxRate"] = _TaxRate;
            }
            else
            {
                return;
            }

            // ==========================================
            // RETURN DATA
            // ==========================================

            DataBack?.Invoke(this);

            Close();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void txtDiscount_KeyPress(object sender, KeyPressEventArgs e)
        {
            // السماح فقط بالأرقام، أزرار التحكم (BackSpace)، والفاصلة
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != '.')
            {
                e.Handled = true;
            }

            // منع تكرار الفاصلة العشرية
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }
        private bool isArabic = false;

        private string T(string text)
        {
            return TranslationClass.Translate(text, isArabic);
        }
        private void txtDiscount_Leave(object sender, EventArgs e)
        {
            decimal value;
            if (decimal.TryParse(txtDiscount.Text, out value))
            {
                txtDiscount.Text = value.ToString("F2");
            }
            else
            {
                // إذا كان الحقل فارغاً أو خطأ، اجعله صفر
                txtDiscount.Text = "0.00";
            }
        }
        private void btnNewMedicine_Click(object sender, EventArgs e)
        {
            using (YamyProject.frmViewItem frm =
                new YamyProject.frmViewItem(0))
            {
                frm.ShowDialog(this);
            }

            _FillMedicensInCheckBox();
        }
    }
}
