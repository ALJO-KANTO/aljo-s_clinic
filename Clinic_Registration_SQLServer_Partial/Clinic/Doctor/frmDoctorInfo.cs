
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Clinic.Doctor
{
    public partial class frmDoctorInfo : Form
    {
        public frmDoctorInfo(int DoctorID)
        {
            InitializeComponent();

            // Form background
            this.BackColor = Color.White;

            // Apply color to the full header containing the title
            if (lblTitle.Parent != null)
            {
                lblTitle.Parent.BackColor = Color.FromArgb(20, 53, 96);
            }

            // Header title styling
            lblTitle.BackColor = Color.Transparent;
            lblTitle.ForeColor = Color.White;
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            bool isArabic = TranslationClass.IsArabic;

            if (isArabic)
            {
                this.RightToLeft = RightToLeft.Yes;
                this.RightToLeftLayout = true;

                lblTitle.Text = "تفاصيل الطبيب";
                btnClose.Text = "إغلاق";
            }
            else
            {
                this.RightToLeft = RightToLeft.No;
                this.RightToLeftLayout = false;

                lblTitle.Text = "Doctor Details";
                btnClose.Text = "Close";
            }

            ctrDoctorCardInfo1.LoadDoctorInfo(DoctorID);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
