using Clinic_DataAccess;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace Clinic.Medical_Services.Radiology
{
    public partial class frmXRayPaymentHistory : Form
    {
        private readonly int id;

        public frmXRayPaymentHistory(int requestId)
        {
            id = requestId;

            InitializeComponent();

            ConfigureGrid();

            Shown += (s, e) =>
                XRayUi.Run(this, LoadRows);

            refresh.Click += (s, e) =>
                XRayUi.Run(this, LoadRows);

            close.Click += (s, e) => Close();

            grid.CellFormatting += Grid_CellFormatting;
        }

        // =============================================
        // CONFIGURE PAYMENT HISTORY GRID
        // =============================================

        private void ConfigureGrid()
        {
            grid.AutoGenerateColumns = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.ReadOnly = true;
            grid.MultiSelect = false;

            grid.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.RowTemplate.Height = 38;

            grid.Columns.Clear();

            AddColumn(
                "PaymentID",
                "Payment ID",
                "PaymentID",
                65);

            AddColumn(
                "BillID",
                "Bill ID",
                "BillID",
                65);

            AddColumn(
                "Amount",
                "Amount",
                "PaymentAmount",
                110,
                "N2");

            AddColumn(
                "Method",
                "Payment Method",
                "PaymentMethod",
                120);

            AddColumn(
                "AccountID",
                "Debit Account ID",
                "DebitAccountID",
                100);

            AddColumn(
                "PaidAt",
                "Paid At",
                "PaymentDate",
                150,
                "dd/MM/yyyy HH:mm");

            AddColumn(
                "ReceivedBy",
                "Received By (ID)",
                "CreatedByUserID",
                100);
        }

        // =============================================
        // ADD GRID COLUMN
        // =============================================

        private void AddColumn(
            string name,
            string header,
            string property,
            float fillWeight,
            string format = "")
        {
            var column = new DataGridViewTextBoxColumn
            {
                Name = name,

                HeaderText = XRayUi.T(header),

                DataPropertyName = property,

                FillWeight = fillWeight,

                MinimumWidth = 65,

                ReadOnly = true
            };

            column.DefaultCellStyle.NullValue = "-";

            if (!string.IsNullOrEmpty(format))
            {
                column.DefaultCellStyle.Format = format;
            }

            grid.Columns.Add(column);
        }

        // =============================================
        // LOAD PAYMENT HISTORY
        // =============================================

        private void LoadRows()
        {
            if (id <= 0)
            {
                throw new InvalidOperationException(
                    XRayUi.T("Invalid X-Ray request."));
            }

            var bill = RadiologyDatabase.Bill(id);

            if (bill == null)
            {
                throw new InvalidOperationException(
                    XRayUi.T("Bill not found."));
            }

            DataTable payments =
                RadiologyDatabase.PaymentHistory(id);

            grid.DataSource = null;
            grid.DataSource = payments;

            summary.Text =
                XRayUi.T("Bill ID") +
                ": " + bill.BillID +

                "   |   " +

                XRayUi.T("Paid Amount") +
                ": " + bill.Paid.ToString("N2") +

                "   |   " +

                XRayUi.T("Balance Due") +
                ": " + bill.Balance.ToString("N2") +

                "   |   " +

                XRayUi.T("Payments") +
                ": " + payments.Rows.Count;

            grid.ClearSelection();
            grid.Invalidate();
        }

        // =============================================
        // TRANSLATE PAYMENT METHOD
        // =============================================

        private void Grid_CellFormatting(
            object sender,
            DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 ||
                e.ColumnIndex < 0 ||
                e.Value == null ||
                e.Value == DBNull.Value)
            {
                return;
            }

            string columnName =
                grid.Columns[e.ColumnIndex].Name;

            if (columnName == "Method")
            {
                e.Value = XRayUi.T(
                    Convert.ToString(e.Value));

                e.FormattingApplied = true;
            }

            if (columnName == "Amount")
            {
                e.CellStyle.ForeColor =
                    Color.FromArgb(0, 128, 96);
            }
        }
    }
}