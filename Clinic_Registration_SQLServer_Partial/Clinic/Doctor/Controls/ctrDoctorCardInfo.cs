
using Clinic_Business;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Clinic.Controls
{
    public partial class ctrDoctorCardInfo : UserControl
    {
        private int _DoctorID;
        private clsDoctor _Doctor;

        private bool IsArabic
        {
            get { return TranslationClass.IsArabic; }
        }

        private string T(string text)
        {
            return TranslationClass.Translate(text, IsArabic);
        }

        public ctrDoctorCardInfo()
        {
            InitializeComponent();

            // Translate static labels when the control loads.
            TranslateStaticLabels();
        }

        public int DoctorID
        {
            get { return _DoctorID; }
        }

        public clsDoctor SelectedDoctor
        {
            get { return _Doctor; }
        }

        private void TranslateStaticLabels()
        {
            if (!IsArabic)
                return;

            // Translate all static labels.
            // Add the actual designer label names here
            // after checking ctrDoctorCardInfo.Designer.cs.

            foreach (Control ctrl in GetAllControls(this))
            {
                if (ctrl is Label)
                {
                    string originalText = ctrl.Tag as string;

                    if (originalText == null)
                    {
                        originalText = ctrl.Text;
                        ctrl.Tag = originalText;
                    }

                    ctrl.Text = T(originalText);
                    ctrl.RightToLeft = RightToLeft.Yes;
                    ((Label)ctrl).TextAlign = ContentAlignment.MiddleCenter;
                }

                if (ctrl is GroupBox)
                {
                    ctrl.Text = T(ctrl.Text);
                    ctrl.RightToLeft = RightToLeft.Yes;
                }
            }
            if (IsArabic)
            {
                foreach (Control ctrl in GetAllControls(this))
                {
                    if (ctrl is Label lbl)
                    {
                        if (lbl.Text.Contains("Doctor ID"))
                            lbl.Text = "رقم الطبيب";

                        else if (lbl.Text.Contains("Consultation Fees"))
                            lbl.Text = "رسوم الاستشارة";
                    }
                }
            }
        }

        private System.Collections.Generic.IEnumerable<Control>
            GetAllControls(Control parent)
        {
            foreach (Control child in parent.Controls)
            {
                yield return child;

                foreach (Control nested in GetAllControls(child))
                    yield return nested;
            }
        }

        public void ResetDoctorInfo()
        {
            _Doctor = null;
            _DoctorID = -1;

            ctrlPersonCard1.ResetPersonInfo();

            lblDoctorID.Text = "[???]";
            lblSpecialization.Text = "[???]";
            lblActiveStatus.Text = "[???]";
            lblConsultationFees.Text = "[???]";
            lblLicenseNo.Text = "[???]";

            dgvShifts.DataSource = null;
        }

        private void _LoadDoctorInfo()
        {
            if (_Doctor == null)
                return;

            _DoctorID = _Doctor.DoctorID;

            ctrlPersonCard1.LoadPersonInfo(_Doctor.PersonID);

            lblDoctorID.Text = _Doctor.DoctorID.ToString();

            string specialization = _Doctor.GetSpecializations();

            lblSpecialization.Text =
                string.IsNullOrWhiteSpace(specialization) ||
                specialization == "No Specialization Found"
                ? T("No Specialization Found")
                : specialization;

            lblActiveStatus.Text = T(
                _Doctor.IsActive ? "Active" : "Inactive"
            );

            lblActiveStatus.ForeColor = _Doctor.IsActive
                ? Color.Green
                : Color.Red;

            lblConsultationFees.Text =
                _Doctor.ConsultationFees.ToString("N2");

            lblLicenseNo.Text = _Doctor.LicenseNumber;

            _LoadDoctorShiftInfo();
        }

        private void _LoadDoctorShiftInfo()
        {
            if (_Doctor.dtWorkDays == null)
                return;

            dgvShifts.DataSource = _Doctor.dtWorkDays;

            if (_Doctor.dtWorkDays.Rows.Count == 0)
                return;

            dgvShifts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvShifts.RightToLeft = IsArabic
                ? RightToLeft.Yes
                : RightToLeft.No;

            dgvShifts.Columns["DayID"].Visible = false;

            dgvShifts.Columns["DayName"].HeaderText = T("Day");

            dgvShifts.Columns["StartTime"].HeaderText = T("Start Time");

            dgvShifts.Columns["EndTime"].HeaderText = T("End Time");

            dgvShifts.Columns["DayName"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvShifts.Columns["StartTime"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvShifts.Columns["EndTime"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            dgvShifts.ColumnHeadersDefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleCenter;

            // Translate working day names.
            dgvShifts.CellFormatting -= dgvShifts_CellFormatting;
            dgvShifts.CellFormatting += dgvShifts_CellFormatting;
        }

        private void dgvShifts_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (!IsArabic || e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            if (dgvShifts.Columns[e.ColumnIndex].Name == "DayName"
                && e.Value != null)
            {
                e.Value = T(e.Value.ToString());
                e.FormattingApplied = true;
            }
        }

        public void LoadDoctorInfo(int DoctorID)
        {
            _Doctor = clsDoctor.FindDoctorByID(DoctorID);

            if (_Doctor == null)
            {
                MessageBox.Show(
                    T("Doctor not found."),
                    T("Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );

                ResetDoctorInfo();
                return;
            }

            _LoadDoctorInfo();
        }
    }
}
