using Clinic.global_classes;
using Clinic_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic.Patient
{
    public partial class frmListPatient : Form
    {
        // سحب البيانات من طبقة الـ Business مرة واحدة عند الإقلاع
        private DataTable _dtAllPatients = clsPatient.GetAllPatients();
        private bool _doctorViewOnly = false;

        public frmListPatient() : this(false)
        {
        }

        public frmListPatient(bool doctorViewOnly)
        {
            // Set the role BEFORE creating the dashboard layout.
            _doctorViewOnly = doctorViewOnly;

            InitializeComponent();

            ClinicLanguageManager.ApplyToForm(this);

            ApplyPatientDashboardDesign();
            ApplyPatientLanguage();
            FixPatientGridHeaders();
            ApplyPatientActionButtonLanguage();

            if (_doctorViewOnly)
            {
                ApplyDoctorReadOnlyMode();
            }
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void _ResetDefault()
        {
            _dtAllPatients = clsPatient.GetAllPatients();

            if (_dtAllPatients == null || _dtAllPatients.Columns.Count == 0)
            {
                return;
            }

            if (_dtAllPatients.Columns.Contains("PatientID"))
            {
                _dtAllPatients.PrimaryKey =
                    new DataColumn[]
                    {
                _dtAllPatients.Columns["PatientID"]
                    };
            }

            dgvPatient.DataSource = _dtAllPatients;
            lblRecordsCount.Text =
                _dtAllPatients.DefaultView.Count.ToString();
        }
        private void frmListPatient_Load(object sender, EventArgs e)
        {
            _ResetDefault();

            if (_dtAllPatients == null ||
                _dtAllPatients.Columns.Count == 0)
                return;

            cbFilterBy.SelectedIndex = 0;
            dgvPatient.AutoSizeColumnsMode =
    DataGridViewAutoSizeColumnsMode.Fill;

            dgvPatient.Columns["PatientID"].FillWeight = 12;
            dgvPatient.Columns["PersonID"].FillWeight = 12;
            dgvPatient.Columns["FullName"].FillWeight = 22;
            dgvPatient.Columns["MedicalHistory"].FillWeight = 25;
            dgvPatient.Columns["EmergencyContact"].FillWeight = 18;
            dgvPatient.Columns["CreatedDate"].FillWeight = 18;
            SetColumn("PatientID", "Patient ID", 100);
            SetColumn("PersonID", "Person ID", 100);
            SetColumn("FullName", "Full Name", 220);
            SetColumn("MedicalHistory", "Medical History", 180);
            SetColumn("CountryName", "Country", 120);
            SetColumn("BloodTypeName", "Blood Type", 100);
            SetColumn("CreatedDate", "Created Date", 150);
            SetColumn("EmergencyContact", "Emergency Contact", 150);
            ApplyPatientLanguage();
        }
        private void FixPatientGridHeaders()
        {
            bool isArabic = TranslationClass.IsArabic;

            dgvPatient.ColumnHeadersVisible = true;
            dgvPatient.EnableHeadersVisualStyles = false;

            dgvPatient.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            dgvPatient.ColumnHeadersHeight = 48;

            dgvPatient.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(8, 95, 161);

            dgvPatient.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.White;

            dgvPatient.ColumnHeadersDefaultCellStyle.SelectionBackColor =
                Color.FromArgb(8, 95, 161);

            dgvPatient.ColumnHeadersDefaultCellStyle.SelectionForeColor =
                Color.White;

            dgvPatient.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);

            dgvPatient.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvPatient.ColumnHeadersDefaultCellStyle.WrapMode =
                DataGridViewTriState.True;

            dgvPatient.RightToLeft = isArabic
                ? RightToLeft.Yes
                : RightToLeft.No;

            dgvPatient.ScrollBars = ScrollBars.Both;

            dgvPatient.Parent?.PerformLayout();
            dgvPatient.Invalidate();
        }
        private void SetColumn(string columnName, string header, int width)
        {
            if (!dgvPatient.Columns.Contains(columnName))
                return;

            DataGridViewColumn column = dgvPatient.Columns[columnName];

            column.HeaderText = TranslationClass.Translate(
                header,
                TranslationClass.IsArabic);

            // CHANGED: Ensure header text is not empty.
            if (string.IsNullOrWhiteSpace(column.HeaderText))
                column.HeaderText = header;

            column.Width = width;
            column.MinimumWidth = 65;
        }
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool IsNone = cbFilterBy.Text == "None";
            bool IsBloodType = cbFilterBy.Text == "Blood Type";

            txtFilterValue.Visible = !IsBloodType && !IsNone;
            cbBloodType.Visible = IsBloodType && !IsNone;

            // إعادة تعيين الفلتر عند تغيير العمود المراد البحث به
            _dtAllPatients.DefaultView.RowFilter = "";
            lblRecordsCount.Text = _dtAllPatients.DefaultView.Count.ToString();

            if (txtFilterValue.Visible)
            {
                txtFilterValue.Text = string.Empty;
                txtFilterValue.Focus();
            }
            else if (cbBloodType.Visible)
            {
                cbBloodType.SelectedIndex = 0; // حقل "All" واجهة افتراضية
                cbBloodType.Focus();
            }
            else
            {
                cbFilterBy.Focus();
            }
        }

        private void cbBloodType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_dtAllPatients == null) return;

            string FilterValue = cbBloodType.Text;

            if (FilterValue == "All")
                _dtAllPatients.DefaultView.RowFilter = "";
            else
                _dtAllPatients.DefaultView.RowFilter = string.Format("[BloodTypeName] = '{0}'", FilterValue);

            lblRecordsCount.Text = _dtAllPatients.DefaultView.Count.ToString();
        }

        private void txtFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            // ربط الاختيارات بأسماء حقول الـ SQL الدقيقة بما فيها حقل الـ Country الجديد
            switch (cbFilterBy.Text)
            {
                case "Patient ID":
                    FilterColumn = "PatientID";
                    break;
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "Medical History":
                    FilterColumn = "MedicalHistory";
                    break;
                case "Country":  // الحقل الجديد الذي قمت بإضافته في الـ ComboBox
                    FilterColumn = "CountryName";
                    break;
                case "Emergency Contact":
                    FilterColumn = "EmergencyContact";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllPatients.DefaultView.RowFilter = "";
                lblRecordsCount.Text = _dtAllPatients.DefaultView.Count.ToString();
                return;
            }

            if (FilterColumn == "PatientID" || FilterColumn == "PersonID")
            {
                if (int.TryParse(txtFilterValue.Text.Trim(), out _))
                {
                    _dtAllPatients.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtFilterValue.Text.Trim());
                }
                else
                {
                    _dtAllPatients.DefaultView.RowFilter = "1=0"; // إخفاء الصفوف عند إدخال نص في حقل رقمي
                }
            }
            else
            {
                if (!_dtAllPatients.Columns.Contains(FilterColumn))
                {
                    return;
                }
                // حماية وتطهير النص المدخل باستخدام Replace لمنع مشاكل الـ (') وتأمين البحث في الحقول النصية ومنها الدول
                _dtAllPatients.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtFilterValue.Text.Trim().Replace("'", "''"));
            }

            lblRecordsCount.Text = _dtAllPatients.DefaultView.Count.ToString();
        }

        private void txtFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (cbFilterBy.Text == "Patient ID" || cbFilterBy.Text == "Person ID")
            {
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
            }
        }




        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_doctorViewOnly) return;
            if (dgvPatient.CurrentRow == null) return;

            int PatientID = (int)dgvPatient.CurrentRow.Cells[0].Value;
            frmAddUpdatePatient frm = new frmAddUpdatePatient(PatientID);
            frm.DataBack += _DataBackToUpdate;
            frm.ShowDialog();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvPatient.CurrentRow == null) return;

            int PatientID = (int)dgvPatient.CurrentRow.Cells["PatientID"].Value;
            frmPatientInfo frm = new frmPatientInfo(PatientID);
            frm.ShowDialog();
        }


        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_doctorViewOnly) return;

            if (dgvPatient.CurrentRow == null)
                return;

            int PatientID = (int)dgvPatient.CurrentRow.Cells["PatientID"].Value;

            bool isArabic = TranslationClass.IsArabic;

            string title = isArabic
                ? "تأكيد الحذف"
                : "Confirm Delete";

            string message = isArabic
                ? $"هل أنت متأكد أنك تريد حذف المريض [{PatientID}]؟"
                : $"Are you sure you want to delete Patient [{PatientID}]?";

            MessageBoxOptions options = isArabic
                ? MessageBoxOptions.RtlReading | MessageBoxOptions.RightAlign
                : (MessageBoxOptions)0;

            DialogResult result = MessageBox.Show(
                message,
                title,
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2,
                options
            );

            if (result == DialogResult.OK)
            {
                clsPatient patient = clsPatient.FindPatientByID(PatientID);

                if (patient == null)
                    return;

                if (patient.DeletePatient())
                {
                    MessageBox.Show(
                        isArabic
                            ? "تم حذف المريض بنجاح."
                            : "Patient Deleted Successfully.",
                        isArabic ? "تم بنجاح" : "Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information,
                        MessageBoxDefaultButton.Button1,
                        options
                    );

                    _DataBackToDelete(PatientID);
                }
                else
                {
                    MessageBox.Show(
                        isArabic
                            ? "لم يتم حذف المريض لوجود بيانات مرتبطة به في النظام."
                            : "Patient was not deleted because it has data linked to it in the system.",
                        isArabic ? "خطأ" : "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error,
                        MessageBoxDefaultButton.Button1,
                        options
                    );
                }
            }
        }


        // ================== الـ DataBack Mechanism لسرعة وكفاءة التحديث بالذاكرة محلياً ==================

        private void _DataBackToAdd(object sender, int PatientID)
        {
            _ResetDefault();
        }

        private void _DataBackToUpdate(object sender, int PatientID)
        {
            DataRow UpdatePatienRow = clsPatient.GetPatientByID(PatientID);
            if (UpdatePatienRow != null)
            {
                _dtAllPatients.UpsertRow(UpdatePatienRow, PatientID);
            }
            lblRecordsCount.Text = _dtAllPatients.DefaultView.Count.ToString();
        }

        private void _DataBackToDelete(int PatientID)
        {
            DataRow row = _dtAllPatients.Rows.Find(PatientID);
            if (row != null)
            {
                _dtAllPatients.Rows.Remove(row);
                _dtAllPatients.AcceptChanges();
                lblRecordsCount.Text = _dtAllPatients.DefaultView.Count.ToString();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void addNewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (_doctorViewOnly) return;

            frmAddUpdatePatient frm = new frmAddUpdatePatient();
            frm.DataBack += _DataBackToAdd;
            frm.ShowDialog();
        }

        private void findToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmFindPatient frm = new frmFindPatient();
            frm.ShowDialog();
        }

        private void btnAddPatient_Click(object sender, EventArgs e)
        {
            if (_doctorViewOnly) return;

            frmAddUpdatePatient frm = new frmAddUpdatePatient();
            frm.DataBack += _DataBackToAdd;
            frm.ShowDialog();
        }
        private void ApplyPatientLanguage()
        {
            bool isArabic = TranslationClass.IsArabic;

            this.RightToLeft = isArabic
                ? RightToLeft.Yes
                : RightToLeft.No;

            this.RightToLeftLayout = isArabic;

            // Do not manually change control.Left positions.
            TranslatePatientControls(this);

            TranslatePatientMenuItems(cmsPeople.Items, isArabic);

            SetColumn("PatientID", "Patient ID", 100);
            SetColumn("PersonID", "Person ID", 100);
            SetColumn("FullName", "Full Name", 220);
            SetColumn("MedicalHistory", "Medical History", 180);
            SetColumn("CountryName", "Country", 120);
            SetColumn("BloodTypeName", "Blood Type", 100);
            SetColumn("CreatedDate", "Created Date", 150);
            SetColumn("EmergencyContact", "Emergency Contact", 150);

            dgvPatient.RightToLeft = isArabic
                ? RightToLeft.Yes
                : RightToLeft.No;

            dgvPatient.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvPatient.DefaultCellStyle.Alignment =
                isArabic
                ? DataGridViewContentAlignment.MiddleRight
                : DataGridViewContentAlignment.MiddleLeft;

            ApplyPatientActionButtonLanguage();
        }

        private void TranslatePatientControls(Control parent)
        {
            bool isArabic = TranslationClass.IsArabic;

            foreach (Control control in parent.Controls)
            {
                // ComboBox items are handled separately to preserve filter logic.
                if (!(control is ComboBox))
                {
                    string originalText = control.Text;

                    string translatedText =
                        TranslationClass.Translate(originalText, isArabic);

                    if (!string.Equals(originalText, translatedText,
                        StringComparison.Ordinal))
                    {
                        control.Text = translatedText;
                    }
                }

                if (control is Label)
                {
                    Label label = (Label)control;

                    label.RightToLeft = isArabic
                        ? RightToLeft.Yes
                        : RightToLeft.No;

                    label.TextAlign = isArabic
    ? System.Drawing.ContentAlignment.MiddleCenter
    : System.Drawing.ContentAlignment.MiddleLeft;
                }

                if (control is Button)
                {
                    control.RightToLeft = isArabic
                        ? RightToLeft.Yes
                        : RightToLeft.No;
                }

                if (control.HasChildren)
                {
                    TranslatePatientControls(control);
                }
            }
        }

        private void TranslatePatientMenuItems(
            ToolStripItemCollection items,
            bool isArabic)
        {
            foreach (ToolStripItem item in items)
            {
                string english = item.Text;

                // Remove the accelerator marker for dictionary lookup.
                string lookupText = english.Replace("&", "");

                string translated =
                    TranslationClass.Translate(lookupText, isArabic);

                if (isArabic && translated != lookupText)
                {
                    item.Text = translated;
                }
                else if (!isArabic)
                {
                    // Restore the original menu caption.
                    if (item == showDetailsToolStripMenuItem)
                        item.Text = "&Show Details";
                    else if (item == toolStripMenuItem1)
                        item.Text = "Patient";
                    else if (item == addNewToolStripMenuItem)
                        item.Text = "Add &New ";
                    else if (item == findToolStripMenuItem)
                        item.Text = "Find";
                    else if (item == editToolStripMenuItem)
                        item.Text = "&Edit";
                    else if (item == deleteToolStripMenuItem)
                        item.Text = "&Delete";
                }

                if (item is ToolStripMenuItem)
                {
                    ToolStripMenuItem menuItem = (ToolStripMenuItem)item;

                    if (menuItem.DropDownItems.Count > 0)
                    {
                        TranslatePatientMenuItems(
                            menuItem.DropDownItems,
                            isArabic);
                    }
                }
            }
        }




        private void ApplyPatientActionButtonLanguage()
        {
            bool isArabic = TranslationClass.IsArabic;

            ApplyButtonLanguageRecursive(this, isArabic);
        }

        private void ApplyButtonLanguageRecursive(Control parent, bool isArabic)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Button btn)
                {
                    string text = btn.Text
                        .Replace("\r", " ")
                        .Replace("\n", " ")
                        .Trim();

                    if (text.IndexOf("Update", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.Contains("تحديث بيانات المريض"))
                    {
                        btn.Text = isArabic
                            ? "تحديث بيانات\nالمريض"
                            : "Update\nPatient";
                    }
                    else if (text.IndexOf("Add New", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             text.Contains("إضافة مريض جديد"))
                    {
                        btn.Text = isArabic
                            ? "إضافة مريض جديد"
                            : "Add New\nPatient";
                    }
                    else if (text.IndexOf("Delete", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             text.Contains("حذف المريض"))
                    {
                        btn.Text = isArabic
                            ? "حذف المريض"
                            : "Delete\nPatient";
                    }
                    else if (text.IndexOf("View Details", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             text.Contains("عرض التفاصيل"))
                    {
                        btn.Text = isArabic
                            ? "عرض التفاصيل"
                            : "View\nDetails";
                    }

                    btn.RightToLeft = isArabic
                        ? RightToLeft.Yes
                        : RightToLeft.No;

                    btn.TextAlign = ContentAlignment.MiddleCenter;
                }

                if (control.HasChildren)
                {
                    ApplyButtonLanguageRecursive(control, isArabic);
                }
            }
        }
        private void ApplyDoctorReadOnlyMode()
        {
            btnAddPatient.Visible = false;
            addNewToolStripMenuItem.Visible = false;
            editToolStripMenuItem.Visible = false;
            deleteToolStripMenuItem.Visible = false;

            // Keep patient search and viewing available.
            showDetailsToolStripMenuItem.Visible = true;
            findToolStripMenuItem.Visible = true;

            HidePatientEditButtons(this);
        }

        private void HidePatientEditButtons(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is Button)
                {
                    string text = control.Text
                        .Replace("\r", " ")
                        .Replace("\n", " ")
                        .Trim();

                    if (text.IndexOf("Add New", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.IndexOf("Update", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.IndexOf("Delete", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        text.Contains("إضافة") ||
                        text.Contains("تحديث") ||
                        text.Contains("حذف"))
                    {
                        control.Visible = false;
                    }
                }

                if (control.HasChildren)
                {
                    HidePatientEditButtons(control);
                }
            }
        }
    }
}