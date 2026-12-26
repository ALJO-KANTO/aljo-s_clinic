
using System.IO;
using Clinic.global_classes;
using Clinic.Medical_Services.Casher;
using Clinic_DataAccess;
using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Clinic.Medical_Services.Radiology
{
    public partial class frmXRay : Form
    {
        DataTable data;
        bool busy;

        private int? _doctorID;
        private bool _isDoctor;

        readonly string[] statuses =
        {
            "All", "Ordered", "In Progress", "Completed", "Cancelled"
        };

        readonly string[] payments =
        {
            "All", "Unbilled", "Unpaid", "Partial", "Paid",
            "Refunded", "Cancelled", "Payment Error", "Not configured"
        };

        public frmXRay()
        {
            InitializeComponent();

            foreach (var s in statuses)
                cmbStatus.Items.Add(XRayUi.T(s));

            foreach (var s in payments)
                cmbPayment.Items.Add(XRayUi.T(s));

            cmbStatus.SelectedIndex = 0;
            cmbPayment.SelectedIndex = 0;

            txtSearch.TextChanged += (s, e) => Filter();
            cmbStatus.SelectedIndexChanged += (s, e) => Filter();
            cmbPayment.SelectedIndexChanged += (s, e) => Filter();
            chkDates.CheckedChanged += (s, e) => Filter();
            dtFrom.ValueChanged += (s, e) => Filter();
            dtTo.ValueChanged += (s, e) => Filter();

            dgvRequests.SelectionChanged += (s, e) => UpdateButtons();

            dgvRequests.CellFormatting +=
                (s, e) => XRayUi.FormatStatus(dgvRequests, e);

            dgvRequests.CellContentClick += GridClick;

            btnNew.Click += (s, e) =>
            {
                if (_isDoctor)
                    return;

                Run(() =>
                {
                    using (var f = new frmXRayRequest())
                    {
                        if (f.ShowDialog(this) == DialogResult.OK)
                            Reload();
                    }
                });
            };

            btnTests.Click += (s, e) =>
            {
                if (_isDoctor)
                    return;

                Run(() =>
                {
                    using (var f = new frmXRayTests())
                        f.ShowDialog(this);

                    Reload();
                });
            };

            btnBilling.Click += (s, e) => Run(Billing);
            btnPay.Click += (s, e) => Run(Payment);
            btnHistory.Click += (s, e) => Run(History);
            btnResult.Click += (s, e) => Run(Result);
            btnReport.Click += (s, e) => Run(Report);
            btnImage.Click += (s, e) => Run(ImageView);
            btnRefresh.Click += (s, e) => Run(Reload);
            btnClose.Click += (s, e) => Close();

            Shown += (s, e) => Run(Reload);

            UpdateButtons();
        }

        // Existing constructor retained for Admin and other roles.
        public frmXRay(
            Func<bool> billingPermission,
            Func<bool> paymentPermission) : this()
        {
            ConfigureRadiologyBilling(
                billingPermission,
                paymentPermission);

            UpdateButtons();
        }

        // Doctor-specific constructor.
        public frmXRay(
            Func<bool> billingPermission,
            Func<bool> paymentPermission,
            int doctorID) : this(
                billingPermission,
                paymentPermission)
        {
            if (doctorID <= 0)
                throw new ArgumentException("Invalid doctor ID.");

            _doctorID = doctorID;
            _isDoctor = true;
         
            HideDoctorAdministrativeActions();

            UpdateButtons();
        }

        private void HideDoctorAdministrativeActions()
        {
            btnNew.Visible = false;
            btnTests.Visible = false;
            btnBilling.Visible = false;
            btnPay.Visible = false;
            btnHistory.Visible = false;

            if (dgvRequests.Columns.Contains("EditAction"))
                dgvRequests.Columns["EditAction"].Visible = false;

            if (dgvRequests.Columns.Contains("CancelAction"))
                dgvRequests.Columns["CancelAction"].Visible = false;
        }
        private void HideNurseAdministrativeActions()
        {
            btnNew.Visible = false;
            btnTests.Visible = false;
            btnBilling.Visible = false;
            btnPay.Visible = false;
            btnHistory.Visible = false;

            if (dgvRequests.Columns.Contains("EditAction"))
                dgvRequests.Columns["EditAction"].Visible = false;

            if (dgvRequests.Columns.Contains("CancelAction"))
                dgvRequests.Columns["CancelAction"].Visible = false;
        }

        void Run(Action a)
        {
            XRayUi.Run(this, a);
        }

        int SelectedId()
        {
            int id = XRayUi.Id(
                XRayUi.Row(dgvRequests),
                "XRayRequestID");

            if (id <= 0)
                throw new InvalidOperationException("Select a request.");

            return id;
        }

        void Reload()
        {
            busy = true;

            try
            {
                // Doctor receives only their own requests.
                // Admin and other roles receive all requests.
                data = RadiologyDatabase.Requests(_doctorID);

                stats[0].Text =
                    RadiologyDatabase.Tests(true).Rows.Count.ToString();

                stats[1].Text = data.Rows.Count.ToString();

                for (int i = 2; i <= 4; i++)
                {
                    stats[i].Text = data.AsEnumerable()
                        .Count(r =>
                            XRayUi.S(r, "Status") == statuses[i - 1])
                        .ToString();
                }

                stats[5].Text =
                    RadiologyDatabase.BillingConfigured
                    ? data.AsEnumerable().Count(r =>
                        XRayUi.S(r, "PaymentStatus") == "Unbilled" &&
                        XRayUi.S(r, "Status") != "Cancelled").ToString()
                    : "—";

                stats[6].Text =
                    RadiologyDatabase.BillingConfigured
                    ? data.AsEnumerable()
                        .Where(r =>
                            XRayUi.S(r, "PaymentStatus") == "Paid" &&
                            Convert.ToBoolean(r["PaidToday"]))
                        .Select(r => r["BillID"])
                        .Distinct()
                        .Count()
                        .ToString()
                    : "—";

                notice.Text = XRayUi.T(
                    !RadiologyDatabase.BillingConfigured
                        ? "Billing integration is not configured."
                        : RadiologyDatabase.IsSandbox
                            ? "Sandbox billing - testing only"
                            : "");

                dgvRequests.Columns["SavedTestPrice"].Visible =
                    RadiologyDatabase.IsSandbox;
            }
            finally
            {
                busy = false;
            }

            Filter();
        }

        void Filter()
        {
            if (busy || data == null)
                return;

            string q = txtSearch.Text.Trim();

            string st =
                statuses[Math.Max(0, cmbStatus.SelectedIndex)];

            string pay =
                payments[Math.Max(0, cmbPayment.SelectedIndex)];

            var rows = data.AsEnumerable().Where(r =>
                (st == "All" || XRayUi.S(r, "Status") == st) &&

                (pay == "All" ||
                 XRayUi.S(r, "PaymentStatus") == pay) &&

                (q.Length == 0 ||
                 new[]
                 {
                     "XRayRequestID",
                     "PatientName",
                     "TestName",
                     "BillID",
                     "VisitID"
                 }.Any(k =>
                     XRayUi.S(r, k).IndexOf(
                         q,
                         StringComparison.OrdinalIgnoreCase) >= 0)) &&

                (!chkDates.Checked ||
                 (r["RequestedAt"] != DBNull.Value &&
                  Convert.ToDateTime(r["RequestedAt"]).Date >= dtFrom.Value.Date &&
                  Convert.ToDateTime(r["RequestedAt"]).Date <= dtTo.Value.Date))
            );

            DataTable shown = data.Clone();

            foreach (var r in rows)
                shown.ImportRow(r);

            dgvRequests.DataSource = shown;

            UpdateButtons();
        }

        private void UpdateButtons()
        {
            if (btnBilling == null)
                return;

            DataRow row = XRayUi.Row(dgvRequests);

            bool has = row != null;

            string status = XRayUi.S(row, "Status");

            string paymentStatus =
                XRayUi.S(row, "PaymentStatus");

            int billID = XRayUi.Id(row, "BillID");

            bool billed = billID > 0;

            bool configured =
                RadiologyDatabase.BillingConfigured &&
                !RadiologyDatabase.IsSandbox;

            bool active =
                has && status != "Cancelled";

            bool validBill =
                paymentStatus != "Cancelled" &&
                paymentStatus != "Refunded" &&
                paymentStatus != "Payment Error";

            btnBilling.Enabled =
                active &&
                configured &&
                validBill &&
                RadiologyDatabase.CanBill;

            btnPay.Enabled =
                active &&
                configured &&
                billed &&
                RadiologyDatabase.CanPay &&
                (
                    paymentStatus == "Unpaid" ||
                    paymentStatus == "Partial"
                );

            btnHistory.Enabled =
                has &&
                configured &&
                billed &&
                RadiologyDatabase.CanBill;

            btnResult.Enabled =
                active &&
                paymentStatus == "Paid" &&
                (
                    status == "Ordered" ||
                    status == "In Progress"
                );

            btnReport.Enabled = has;

            btnImage.Enabled =
                has &&
                !string.IsNullOrWhiteSpace(
                    XRayUi.S(row, "ImagePath"));

            btnBilling.Text = billed
                ? XRayUi.T("View Bill")
                : XRayUi.T("Send to Billing");

            btnPay.Text =
                XRayUi.T("Record Payment");

            if (_isDoctor)
                HideDoctorAdministrativeActions();
            HideNurseAdministrativeActions();
        }

        private void ConfigureRadiologyBilling(
            Func<bool> billingPermission,
            Func<bool> paymentPermission)
        {
            RadiologyDatabase.ConfigureBilling(
                new RadiologyDatabase.RadiologyClinicBilling(),

                () => clsGlobal.CurrentUser != null
                    ? clsGlobal.CurrentUser.UserID
                    : 0,

                billingPermission,
                paymentPermission
            );
        }

        void GridClick(
            object sender,
            DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            Run(() =>
            {
                dgvRequests.CurrentCell =
                    dgvRequests.Rows[e.RowIndex].Cells[e.ColumnIndex];

                switch (dgvRequests.Columns[e.ColumnIndex].Name)
                {
                    case "ImageAction":
                        ImageView();
                        break;

                    case "ViewAction":
                        Report();
                        break;

                    case "EditAction":
                        if (!_isDoctor)
                            Edit();
                        break;

                    case "CancelAction":
                        if (!_isDoctor)
                            Cancel();
                        break;
                }
            });
        }

        private void Billing()
        {
            if (_isDoctor)
                throw new InvalidOperationException(
                    "You do not have permission to access billing.");

            if (!RadiologyDatabase.BillingConfigured ||
                RadiologyDatabase.IsSandbox)
            {
                throw new InvalidOperationException(
                    "Radiology billing is not configured.");
            }

            if (!RadiologyDatabase.CanBill)
            {
                throw new InvalidOperationException(
                    "Billing permission is required.");
            }

            int requestID = SelectedId();

            int billID =
                RadiologyDatabase.SendToBilling(requestID);

            if (billID <= 0)
            {
                throw new InvalidOperationException(
                    "Unable to generate the X-Ray bill.");
            }

            RadiologyDatabase.ValidateRadiologyBill(billID);

            using (var frm = new frmManageBills(billID))
            {
                frm.ShowDialog(this);
            }

            Reload();
        }

        private void Payment()
        {
            if (_isDoctor)
                throw new InvalidOperationException(
                    "You do not have permission to record payments.");

            if (!RadiologyDatabase.BillingConfigured ||
                RadiologyDatabase.IsSandbox)
            {
                throw new InvalidOperationException(
                    "Radiology billing is not configured.");
            }

            if (!RadiologyDatabase.CanPay)
            {
                throw new InvalidOperationException(
                    "Payment permission is required.");
            }

            int requestID = SelectedId();

            RadiologyBill bill =
                RadiologyDatabase.Bill(requestID);

            if (bill == null || bill.BillID <= 0)
            {
                throw new InvalidOperationException(
                    "Please send the request to billing first.");
            }

            if (bill.Status != "Unpaid" &&
                bill.Status != "Partial")
            {
                throw new InvalidOperationException(
                    "This invoice is not available for payment.");
            }

            RadiologyDatabase.ValidateRadiologyBill(bill.BillID);

            if (bill.Balance <= 0)
            {
                throw new InvalidOperationException(
                    "There is no outstanding balance.");
            }

            using (var frm = new frmProcessPayments(bill.BillID))
            {
                frm.ShowDialog(this);
            }

            Reload();
        }

        void History()
        {
            if (_isDoctor)
                throw new InvalidOperationException(
                    "You do not have permission to view payment history.");

            using (var f =
                new frmXRayPaymentHistory(SelectedId()))
            {
                f.ShowDialog(this);
            }

            Reload();
        }

        void Edit()
        {
            if (_isDoctor)
                return;

            int id = SelectedId();

            if (XRayUi.S(XRayUi.Row(dgvRequests), "Status") != "Ordered")
                throw new InvalidOperationException(
                    "Only ordered requests can be edited.");

            if (!RadiologyDatabase.BillingConfigured ||
                RadiologyDatabase.Bill(id) != null)
            {
                throw new InvalidOperationException(
                    "Billed requests cannot be edited or cancelled here.");
            }

            using (var f = new frmXRayRequest(id))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    Reload();
            }
        }

        void Cancel()
        {
            if (_isDoctor)
                return;

            int id = SelectedId();

            if (XRayUi.S(XRayUi.Row(dgvRequests), "Status") != "Ordered")
                throw new InvalidOperationException(
                    "Only ordered requests can be cancelled.");

            if (!XRayUi.Confirm(this, "Cancel this X-Ray request?"))
                return;

            if (!RadiologyDatabase.CancelRequest(id))
                throw new InvalidOperationException(
                    "Request could not be cancelled.");

            Reload();
        }

        void Result()
        {
            using (var f = new frmXRayResult(SelectedId()))
            {
                if (f.ShowDialog(this) == DialogResult.OK)
                    Reload();
            }
        }

        void Report()
        {
            using (var f = new frmXRayReport(SelectedId()))
            {
                f.ShowDialog(this);
            }
        }

        void ImageView()
        {
            var r = RadiologyDatabase.Request(SelectedId());

            string path = XRayUi.S(r, "ImagePath");

            if (!File.Exists(path))
                throw new InvalidOperationException(
                    "No available image is attached to this request.");

            using (var f = new Form())
            using (var box = new PictureBox
            {
                Dock = DockStyle.Fill,
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = LoadUnlockedImage(path)
            })
            {
                XRayUi.Init(f, "View Image", 900, 680);

                f.Controls.Add(box);

                try
                {
                    f.ShowDialog(this);
                }
                finally
                {
                    box.Image.Dispose();
                    box.Image = null;
                }
            }
        }

        internal static Image LoadUnlockedImage(string path)
        {
            return XRayUi.LoadImage(path);
        }
    }
}
