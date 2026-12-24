
using Clinic_Business;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Globalization;

namespace Clinic.Medical_Services.Casher
{
    public partial class frmMedicineSalesReturn : Form
    {
        private int _BillID = -1;
        private DataTable _dtReturnItems;
        private clsSalesReturn _SalesReturn;

        private NumericUpDown _qtyNumericUpDown = new NumericUpDown();

        private readonly Dictionary<Control, string> _originalTexts =
            new Dictionary<Control, string>();
        private string _RefundItemType = "All";
        // Keeps compatibility with any existing code that opens the form
        // without specifying an item category.
        public frmMedicineSalesReturn(int BillID) : this(BillID, "All")
        {
        }

        public frmMedicineSalesReturn(int BillID, string refundItemType)
        {
            InitializeComponent();

            _BillID = BillID;
            _RefundItemType = string.IsNullOrWhiteSpace(refundItemType)
                ? "All"
                : refundItemType.Trim();

            txtBillIDSearch.Enter += txtBillIDSearch_Enter;
            txtBillIDSearch.Leave += txtBillIDSearch_Leave;

            _qtyNumericUpDown.Minimum = 0;
            _qtyNumericUpDown.Visible = false;
            _qtyNumericUpDown.BorderStyle = BorderStyle.None;
            _qtyNumericUpDown.ValueChanged += QtyNumericUpDown_ValueChanged;
            _qtyNumericUpDown.Leave += QtyNumericUpDown_Leave;

            dgvReturnItems.Controls.Add(_qtyNumericUpDown);

            dgvReturnItems.SelectionChanged += dgvReturnItems_SelectionChanged;
            dgvReturnItems.Paint += dgvReturnItems_Paint;
            dgvReturnItems.Scroll += (s, ev) => _ShowUpDownOnCurrentCell();
            dgvReturnItems.DataError += (s, ev) =>
            {
                ev.ThrowException = false;
            };

            dgvReturnItems.CellValueChanged += dgvReturnItems_CellValueChanged;
            dgvReturnItems.CellBeginEdit += dgvReturnItems_CellBeginEdit;
            dgvReturnItems.CellValidating += dgvReturnItems_CellValidating;
            dgvReturnItems.CellFormatting += dgvReturnItems_CellFormatting;

            ApplyReturnTranslations();
        }

        private void frmMedicineSalesReturn_Load(object sender, EventArgs e)
        {
            ApplyReturnTranslations();

            if (_BillID != -1)
            {
                txtBillIDSearch.Text = _BillID.ToString();
                _LoadBillData(_BillID);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBillIDSearch.Text) ||
                !int.TryParse(txtBillIDSearch.Text.Trim(), out int billID))
            {
                MessageBox.Show(
                    T("Please enter a valid Bill ID."),
                    T("Warning"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            _LoadBillData(billID);
        }

        // =========================================================
        // LOAD BILL: MEDICINE + LABORATORY + X-RAY
        // =========================================================

        private void _LoadBillData(int billID)
        {
            try
            {
                _qtyNumericUpDown.Visible = false;

                if (!clsSalesReturn.IsBillPaidOrPartiallyPaid(billID))
                {
                    MessageBox.Show(
                        T("Cannot process return. This bill is either unpaid, cancelled, or does not exist."),
                        T("Access Denied"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    _ResetForm();
                    return;
                }

                clsSalesReturn.clsBillMasterInfo billMaster;

                DataTable medicineItems =
                    clsSalesReturn.GetBillCompleteDetails(
                        billID, out billMaster);

                if (!billMaster.IsFound)
                {
                    MessageBox.Show(
                        T("Bill was not found."),
                        T("Error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);

                    _ResetForm();
                    return;
                }

                DataTable labItems =
                    clsSalesReturn.GetLabRefundDetails(billID);

                DataTable xrayItems =
    clsSalesReturn.GetXRayRefundDetails(billID);

                if (medicineItems == null)
                    medicineItems = new DataTable();

                // Common columns for both item types.
                AddColumnIfMissing(medicineItems, "ItemType", typeof(string));
                AddColumnIfMissing(medicineItems, "LabRequestID", typeof(int));
                AddColumnIfMissing(medicineItems, "MaxRefundable", typeof(decimal));
                AddColumnIfMissing(medicineItems, "RefundAmount", typeof(decimal));
                AddColumnIfMissing(medicineItems, "RefundReason", typeof(string));
                AddColumnIfMissing(medicineItems, "QtyReturned", typeof(int));
                AddColumnIfMissing(medicineItems, "XRayRequestID", typeof(int));

                // Initialize existing medicine rows.
                foreach (DataRow row in medicineItems.Rows)
                {
                    row["ItemType"] = "Medicine";
                    row["LabRequestID"] = DBNull.Value;

                    // Preserve MaxRefundable returned by the SQL query.
                    if (row["MaxRefundable"] == DBNull.Value)
                        row["MaxRefundable"] = 0m;

                    row["RefundAmount"] = 0m;
                    row["RefundReason"] = DBNull.Value;

                    if (row["QtyReturned"] == DBNull.Value)
                        row["QtyReturned"] = 0;
                }

                // Append laboratory rows.
                if (labItems != null)
                {
                    foreach (DataRow labRow in labItems.Rows)
                    {
                        DataRow newRow = medicineItems.NewRow();

                        newRow["ItemType"] = "Laboratory";
                        newRow["LabRequestID"] = labRow["LabRequestID"];

                        if (medicineItems.Columns.Contains("PrescriptionDetailsID"))
                            newRow["PrescriptionDetailsID"] = DBNull.Value;

                        if (medicineItems.Columns.Contains("MedicineID"))
                            newRow["MedicineID"] = DBNull.Value;

                        newRow["SavedMedicineName"] =
                            labRow["SavedMedicineName"];

                        newRow["QtyBought"] = 1;
                        newRow["QtyReturnedBefore"] =
                            labRow["QtyReturnedBefore"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(labRow["QtyReturnedBefore"]); newRow["UnitPrice"] = labRow["UnitPrice"];
                        newRow["TaxRate"] = 0;

                        newRow["PrescriptionStatus"] =
                            labRow["PrescriptionStatus"];

                        newRow["MaxRefundable"] =
                            labRow["MaxRefundable"];

                        newRow["QtyReturned"] = 0;
                        newRow["RefundAmount"] = 0m;
                        newRow["RefundReason"] = DBNull.Value;

                        medicineItems.Rows.Add(newRow);
                    }
                }

                // Append X-Ray rows.
                if (xrayItems != null)
                {
                    foreach (DataRow xrayRow in xrayItems.Rows)
                    {
                        DataRow newRow = medicineItems.NewRow();

                        newRow["ItemType"] = "XRay";
                        newRow["XRayRequestID"] = xrayRow["XRayRequestID"];

                        newRow["LabRequestID"] = DBNull.Value;

                        if (medicineItems.Columns.Contains("PrescriptionDetailsID"))
                            newRow["PrescriptionDetailsID"] = DBNull.Value;

                        if (medicineItems.Columns.Contains("MedicineID"))
                            newRow["MedicineID"] = DBNull.Value;

                        newRow["SavedMedicineName"] =
                            xrayRow["SavedMedicineName"];

                        newRow["QtyBought"] = 1;

                        newRow["QtyReturnedBefore"] =
                            xrayRow["QtyReturnedBefore"] == DBNull.Value
                                ? 0
                                : Convert.ToInt32(xrayRow["QtyReturnedBefore"]);

                        newRow["UnitPrice"] = xrayRow["UnitPrice"];
                        newRow["TaxRate"] = 0;
                        newRow["PrescriptionStatus"] = xrayRow["PrescriptionStatus"];
                        newRow["MaxRefundable"] = xrayRow["MaxRefundable"];

                        newRow["QtyReturned"] = 0;
                        newRow["RefundAmount"] = 0m;
                        newRow["RefundReason"] = DBNull.Value;

                        medicineItems.Rows.Add(newRow);
                    }
                }
                // Show only the category selected in Bill Management.
                if (!string.IsNullOrWhiteSpace(_RefundItemType) &&
                    !string.Equals(_RefundItemType, "All",
                        StringComparison.OrdinalIgnoreCase))
                {
                    for (int i = medicineItems.Rows.Count - 1; i >= 0; i--)
                    {
                        string itemType =
                            Convert.ToString(medicineItems.Rows[i]["ItemType"]);

                        if (!string.Equals(
                            itemType,
                            _RefundItemType,
                            StringComparison.OrdinalIgnoreCase))
                        {
                            medicineItems.Rows.RemoveAt(i);
                        }
                    }
                }
                if (medicineItems.Rows.Count == 0)
                {
                    MessageBox.Show(
                        T("No returnable items were found for this bill."),
                        T("Information"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    _ResetForm();
                    return;
                }

                _BillID = billID;
                _dtReturnItems = medicineItems;

                lblBillNumber.Text = billMaster.BillNumber;
                lblBillDate.Text = billMaster.BillDate.ToString("dd/MM/yyyy");
                lblPatientName.Text = billMaster.PatientName;

                dgvReturnItems.DataSource = _dtReturnItems;

                _SetupDataGridViewColumns();
                SetupLaboratoryColumns();
                TranslateReturnGridHeaders();

                _CalculateTotalRefund();
                _ShowUpDownOnCurrentCell();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    T("Sales Return Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void AddColumnIfMissing(
            DataTable table, string columnName, Type type)
        {
            if (!table.Columns.Contains(columnName))
                table.Columns.Add(columnName, type);
        }

        private bool IsLaboratoryRow(DataGridViewRow row)
        {
            return row.Cells["ItemType"].Value != null &&
                   string.Equals(
                       row.Cells["ItemType"].Value.ToString(),
                       "Laboratory",
                       StringComparison.OrdinalIgnoreCase);
        }

        private bool IsXRayRow(DataGridViewRow row)
        {
            return row.Cells["ItemType"].Value != null &&
                   string.Equals(
                       row.Cells["ItemType"].Value.ToString(),
                       "XRay",
                       StringComparison.OrdinalIgnoreCase);
        }

        // =========================================================
        // GRID SETUP
        // =========================================================

        private void _SetupDataGridViewColumns()
        {
            HideColumn("PrescriptionDetailsID");
            HideColumn("MedicineID");
            HideColumn("TaxRate");
            HideColumn("LabRequestID");
            HideColumn("QtyReturnedBefore");
            HideColumn("PaidAllocation");
            HideColumn("XRayRequestID");

            // Quantity is no longer used for refund entry.
            HideColumn("QtyReturned");

            if (dgvReturnItems.Columns.Contains("SavedMedicineName"))
            {
                var column = dgvReturnItems.Columns["SavedMedicineName"];
                column.HeaderText = T("Item Name");
                column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                column.MinimumWidth = 220;
                column.ReadOnly = true;
            }

            SetColumn("QtyBought", T("Qty Bought"), 100, true);
            SetColumn("QtyReturnedBefore", T("Qty Returned Before"), 140, true);
            SetColumn("UnitPrice", T("Unit Price"), 110, true);
            SetColumn("ItemType", T("Item Type"), 100, true);
            SetColumn("PrescriptionStatus", T("Status"), 120, true);
            SetColumn("MaxRefundable", "Maximum Refundable", 140, true);

            dgvReturnItems.SelectionMode =
                DataGridViewSelectionMode.CellSelect;

            dgvReturnItems.AllowUserToAddRows = false;
            dgvReturnItems.RowHeadersVisible = false;
        }

        private void HideColumn(string columnName)
        {
            if (dgvReturnItems.Columns.Contains(columnName))
                dgvReturnItems.Columns[columnName].Visible = false;
        }

        private void SetColumn(
            string name, string header, int width, bool readOnly)
        {
            if (!dgvReturnItems.Columns.Contains(name))
                return;

            var column = dgvReturnItems.Columns[name];

            column.HeaderText = header;
            column.Width = width;
            column.ReadOnly = readOnly;
        }

        private void SetupLaboratoryColumns()
        {
            if (dgvReturnItems.Columns.Contains("RefundAmount"))
            {
                var amountColumn = dgvReturnItems.Columns["RefundAmount"];
                amountColumn.HeaderText = T("Refund Amount");
                amountColumn.Width = 130;
                amountColumn.ReadOnly = false;
                amountColumn.DefaultCellStyle.Format = "F2";
            }

            if (dgvReturnItems.Columns.Contains("RefundReason"))
            {
                var reasonColumn = dgvReturnItems.Columns["RefundReason"];
                reasonColumn.HeaderText = T("Refund Reason");
                reasonColumn.Width = 200;
                reasonColumn.ReadOnly = false;
            }

            foreach (DataGridViewRow row in dgvReturnItems.Rows)
            {
                if (row.IsNewRow)
                    continue;

                // Quantity is no longer used for either refund type.
                if (dgvReturnItems.Columns.Contains("QtyReturned"))
                    row.Cells["QtyReturned"].ReadOnly = true;

                decimal maxAmount = GetCellDecimal(row, "MaxRefundable");
                decimal previousQty = GetCellDecimal(row, "QtyReturnedBefore");

                bool alreadyFullyRefunded;

                alreadyFullyRefunded = previousQty > 0m;

                row.Cells["RefundAmount"].ReadOnly = alreadyFullyRefunded;
                row.Cells["RefundReason"].ReadOnly = alreadyFullyRefunded;

                row.Cells["RefundAmount"].Value = 0m;
                row.Cells["RefundReason"].Value = DBNull.Value;

                row.Cells["RefundAmount"].ToolTipText = alreadyFullyRefunded
                    ? T("This item has already been fully refunded.")
                    : T("Maximum refundable amount: ") + maxAmount.ToString("F2");

                if (alreadyFullyRefunded)
                {
                    row.Cells["RefundAmount"].Style.BackColor = Color.Gainsboro;
                    row.Cells["RefundReason"].Style.BackColor = Color.Gainsboro;
                }
            }
        }

        private decimal GetCellDecimal(DataGridViewRow row, string columnName)
        {
            if (!dgvReturnItems.Columns.Contains(columnName))
                return 0m;

            object value = row.Cells[columnName].Value;
            return value == null || value == DBNull.Value
                ? 0m
                : Convert.ToDecimal(value);
        }

        private bool IsLaboratoryAlreadyRefunded(DataGridViewRow row)
        {
            if (!IsLaboratoryRow(row) && !IsXRayRow(row))
                return false;

            decimal previousQty = GetCellDecimal(row, "QtyReturnedBefore");
            return previousQty > 0m;
        }

        private void dgvReturnItems_CellBeginEdit(
     object sender, DataGridViewCellCancelEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            DataGridViewRow row = dgvReturnItems.Rows[e.RowIndex];
            string columnName = dgvReturnItems.Columns[e.ColumnIndex].Name;

            if ((IsLaboratoryRow(row) || IsXRayRow(row)) &&
                IsLaboratoryAlreadyRefunded(row))
            {
                e.Cancel = true;
                return;
            }

            // Both Medicine and Laboratory use amount-based refunds.
            e.Cancel = columnName != "RefundAmount" &&
                       columnName != "RefundReason";
        }

        private void dgvReturnItems_CellFormatting(
      object sender,
      DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            if (dgvReturnItems.Columns[e.ColumnIndex].Name != "PrescriptionStatus")
                return;

            object returnedValue =
                dgvReturnItems.Rows[e.RowIndex].Cells["QtyReturnedBefore"].Value;

            decimal returned = 0;

            if (returnedValue != null && returnedValue != DBNull.Value)
            {
                decimal.TryParse(
                    returnedValue.ToString(),
                    out returned);
            }

            e.Value = returned > 0
                ? T("Refunded")
                : T("Not Refunded");

            e.FormattingApplied = true;
        }
        private void dgvReturnItems_CellValueChanged(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                _CalculateTotalRefund();
        }

        private void dgvReturnItems_CellValidating(
      object sender,
      DataGridViewCellValidatingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            string columnName =
                dgvReturnItems.Columns[e.ColumnIndex].Name;

            if (columnName != "RefundAmount" &&
                columnName != "RefundReason")
                return;

            DataGridViewRow row = dgvReturnItems.Rows[e.RowIndex];

            // Already-refunded laboratory items cannot be edited.
            // Do not cancel validation, so the user can leave the cell
            // and close the form normally.
            if ((IsLaboratoryRow(row) || IsXRayRow(row)) &&
                IsLaboratoryAlreadyRefunded(row))
            {
                return;
            }

            if (columnName == "RefundAmount")
            {
                string value = Convert.ToString(e.FormattedValue);

                if (!decimal.TryParse(
                    value,
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal amount))
                {
                    e.Cancel = true;

                    MessageBox.Show(
                        T("Please enter a valid refund amount."),
                        T("Invalid Amount"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                decimal maximum = Convert.ToDecimal(
                    row.Cells["MaxRefundable"].Value ?? 0m);

                if (amount < 0 || amount > maximum)
                {
                    e.Cancel = true;

                    MessageBox.Show(
                        T("Refund amount cannot exceed the maximum refundable amount: ") +
                        maximum.ToString("F2"),
                        T("Invalid Amount"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }
            }

            if (columnName == "RefundReason")
            {
                decimal refundAmount = 0m;

                decimal.TryParse(
                    Convert.ToString(row.Cells["RefundAmount"].Value),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out refundAmount);

                string reason =
                    Convert.ToString(e.FormattedValue)?.Trim();

                if (refundAmount > 0 &&
                    string.IsNullOrWhiteSpace(reason))
                {
                    e.Cancel = true;

                    MessageBox.Show(
                        T("Please provide a refund reason."),
                        T("Refund Reason Required"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
        }

        // =========================================================
        // MEDICINE QUANTITY CONTROL
        // =========================================================

        private void _ShowUpDownOnCurrentCell()
        {
            // Quantity-based refund entry is no longer used.
            _qtyNumericUpDown.Visible = false;
        }

        private void dgvReturnItems_SelectionChanged(
            object sender, EventArgs e)
        {
            _ShowUpDownOnCurrentCell();
        }

        private void dgvReturnItems_Paint(
            object sender, PaintEventArgs e)
        {
            if (_qtyNumericUpDown.Visible)
                _ShowUpDownOnCurrentCell();
        }

        private void QtyNumericUpDown_ValueChanged(
            object sender, EventArgs e)
        {
            if (dgvReturnItems.CurrentCell != null &&
                dgvReturnItems.CurrentCell.OwningColumn.Name == "QtyReturned")
            {
                dgvReturnItems.CurrentCell.Value =
                    (int)_qtyNumericUpDown.Value;

                _CalculateTotalRefund();
            }
        }

        private void QtyNumericUpDown_Leave(
            object sender, EventArgs e)
        {
            // Keep the quantity selector visible while its cell is selected.
        }

        // =========================================================
        // CALCULATE REFUND
        // =========================================================

        private void _CalculateTotalRefund()
        {
            decimal totalRefund = 0m;

            foreach (DataGridViewRow row in dgvReturnItems.Rows)
            {
                if (row.IsNewRow)
                    continue;

                decimal refundAmount =
                    row.Cells["RefundAmount"].Value == null ||
                    row.Cells["RefundAmount"].Value == DBNull.Value
                        ? 0m
                        : Convert.ToDecimal(
                            row.Cells["RefundAmount"].Value);

                totalRefund += refundAmount;
            }

            lblTotalRefundAmount.Text = totalRefund.ToString("F2");
        }

        // =========================================================
        // CONFIRM RETURN
        // =========================================================

        private void btnConfirmReturn_Click(object sender, EventArgs e)
        {
            try
            {
                _qtyNumericUpDown.Visible = false;

                if (_BillID == -1)
                {
                    MessageBox.Show(
                        T("Please search and load a valid bill first."),
                        T("Warning"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (_dtReturnItems == null ||
                    dgvReturnItems.Rows.Count == 0)
                {
                    MessageBox.Show(
                        T("No return items are available."),
                        T("Warning"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (dgvReturnItems.IsCurrentCellInEditMode)
                    dgvReturnItems.EndEdit();

                dgvReturnItems.CommitEdit(
                    DataGridViewDataErrorContexts.Commit);

                _CalculateTotalRefund();

                bool hasMedicine = false;
                bool hasLaboratory = false;
                bool hasXRay = false;

                foreach (DataGridViewRow row in dgvReturnItems.Rows)
                {
                    if (row.IsNewRow)
                        continue;

                    decimal amount = GetCellDecimal(row, "RefundAmount");

                    if (amount <= 0)
                        continue;

                    if (IsLaboratoryRow(row))
                        hasLaboratory = true;
                    else if (IsXRayRow(row))
                        hasXRay = true;
                    else
                        hasMedicine = true;
                }

                if (!hasMedicine && !hasLaboratory && !hasXRay)
                {
                    MessageBox.Show(
                        T("Please enter a valid refund amount first."),
                        T("Warning"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // Process only one item category at a time.
                int selectedCategories =
                    (hasMedicine ? 1 : 0) +
                    (hasLaboratory ? 1 : 0) +
                    (hasXRay ? 1 : 0);

                if (selectedCategories > 1)
                {
                    MessageBox.Show(
                        T("Please process medicine, laboratory and X-Ray refunds separately. Complete one category first, then process the other."),
                        T("Separate Returns Required"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    return;
                }

                string selectedType =
                    hasLaboratory ? "Laboratory" :
                    hasXRay ? "XRay" :
                    "Medicine";

                DataTable selectedItems =
                    CreateSelectedItemsTable(selectedType);

                if (selectedItems.Rows.Count == 0)
                {
                    MessageBox.Show(
                        T("No valid items were selected."),
                        T("Warning"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                decimal totalRefund = CalculateSelectedTotal(
                    selectedItems, hasLaboratory);

                if (totalRefund <= 0)
                    return;

                string confirmationMessage =
                    hasLaboratory
                        ? T("Are you sure you want to confirm this laboratory refund?")
                        : hasXRay
                            ? T("Are you sure you want to confirm this X-Ray refund?")
                            : T("Are you sure you want to confirm this medicine refund?");

                DialogResult confirmation = MessageBox.Show(
                    confirmationMessage,
                    T("Confirm Refund"),
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmation != DialogResult.Yes)
                    return;

                _SalesReturn = new clsSalesReturn
                {
                    BillID = _BillID,
                    TotalRefund = totalRefund,
                    CashierID = clsGlobal.CurrentUser.UserID
                };

                bool saved;

                if (hasLaboratory)
                {
                    saved = _SalesReturn.SaveLaboratoryRefund(selectedItems);
                }
                else if (hasXRay)
                {
                    saved = _SalesReturn.SaveXRayRefund(selectedItems);
                }
                else
                {
                    saved = _SalesReturn.SaveMedicineRefund(selectedItems);
                }

                if (saved)
                {
                    string successMessage =
                        hasLaboratory
                            ? T("Laboratory refund saved successfully.")
                            : hasXRay
                                ? T("X-Ray refund saved successfully.")
                                : T("Medicine refund saved successfully.");

                    MessageBox.Show(
                        successMessage +
                        Environment.NewLine +
                        T("Return Receipt ID: ") +
                        _SalesReturn.ReturnID,
                        T("Success"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    _LoadBillData(_BillID);
                }
                else
                {
                    MessageBox.Show(
                        T("Failed to save the refund. Please contact the system administrator."),
                        T("Error"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    T("Sales Refund Error"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private DataTable CreateSelectedItemsTable(string itemType)
        {
            DataTable selected = _dtReturnItems.Clone();

            foreach (DataRow sourceRow in _dtReturnItems.Rows)
            {
                string rowType = Convert.ToString(sourceRow["ItemType"]);

                if (!string.Equals(
                    rowType,
                    itemType,
                    StringComparison.OrdinalIgnoreCase))
                    continue;

                decimal amount =
                    sourceRow["RefundAmount"] == DBNull.Value
                        ? 0m
                        : Convert.ToDecimal(sourceRow["RefundAmount"]);

                if (amount <= 0)
                    continue;

                string reason =
                    Convert.ToString(sourceRow["RefundReason"])?.Trim();

                if (string.IsNullOrWhiteSpace(reason))
                    throw new Exception(
                        T("Please provide a refund reason for every selected item."));

                selected.ImportRow(sourceRow);
            }

            return selected;
        }

        private decimal CalculateSelectedTotal(
     DataTable selectedItems, bool laboratory)
        {
            decimal total = 0m;

            foreach (DataRow row in selectedItems.Rows)
            {
                decimal refundAmount =
                    row["RefundAmount"] == DBNull.Value
                        ? 0m
                        : Convert.ToDecimal(row["RefundAmount"]);

                total += refundAmount;
            }

            return total;
        }

        // =========================================================
        // ARABIC TRANSLATION
        // =========================================================

        private string T(string english)
        {
            return TranslationClass.Translate(
                english,
                TranslationClass.IsArabic);
        }

        private string TranslateReturnText(string value)
        {
            if (!TranslationClass.IsArabic ||
                string.IsNullOrWhiteSpace(value))
                return value;

            string normalized =
                System.Text.RegularExpressions.Regex.Replace(
                    value.Replace("\r", " ").Replace("\n", " "),
                    @"\s+", " ").Trim();

            string translated = T(normalized);

            if (translated != normalized)
                return translated;

            foreach (var item in TranslationClass.sidebarTranslations
                         .OrderByDescending(x => x.Key.Length))
            {
                translated =
                    System.Text.RegularExpressions.Regex.Replace(
                        translated,
                        System.Text.RegularExpressions.Regex.Escape(item.Key),
                        _ => item.Value,
                        System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            }

            return translated;
        }

        private void ApplyReturnTranslations()
        {
            bool arabic = TranslationClass.IsArabic;

            SuspendLayout();

            try
            {
                Text = arabic
                    ? "مرتجعات المبيعات"
                    : "Sales Return System";

                RightToLeft = arabic
                    ? RightToLeft.Yes
                    : RightToLeft.No;

                // Preserve the existing form layout.
                RightToLeftLayout = false;

                TranslateReturnControls(this, arabic);
                TranslateReturnGridHeaders();
            }
            finally
            {
                ResumeLayout(true);
            }
        }

        private void TranslateReturnControls(
            Control parent, bool arabic)
        {
            foreach (Control control in parent.Controls)
            {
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

                    control.Text = arabic
                        ? TranslateReturnText(english)
                        : english;

                    control.RightToLeft = arabic
                        ? RightToLeft.Yes
                        : RightToLeft.No;
                }

                if (control.HasChildren)
                    TranslateReturnControls(control, arabic);
            }
        }


        private void TranslateReturnGridHeaders()
        {
            bool arabic = TranslationClass.IsArabic;

            dgvReturnItems.RightToLeft = arabic
                ? RightToLeft.Yes
                : RightToLeft.No;

            var headers = new Dictionary<string, string>
    {
        { "SavedMedicineName", "Item Name" },
        { "QtyBought", "Qty Bought" },
        { "QtyReturnedBefore", "Qty Returned Before" },
        { "UnitPrice", "Unit Price" },
        { "PrescriptionStatus", "Status" },
        { "QtyReturned", "Qty Returned" },
        { "ItemType", "Item Type" },
        { "MaxRefundable", "Maximum Refundable" },
        { "RefundAmount", "Refund Amount" },
        { "RefundReason", "Refund Reason" }
    };

            foreach (var item in headers)
            {
                if (!dgvReturnItems.Columns.Contains(item.Key))
                    continue;

                string headerText;

                if (arabic && item.Key == "SavedMedicineName")
                    headerText = "اسم الصنف";
                else if (arabic && item.Key == "MaxRefundable")
                    headerText = "الحد الأقصى للمبلغ القابل للاسترداد";
                else
                    headerText = arabic
                        ? T(item.Value)
                        : item.Value;

                if (item.Key == "RefundAmount" ||
                    item.Key == "RefundReason")
                {
                    headerText += " ✎";
                }

                dgvReturnItems.Columns[item.Key].HeaderText = headerText;
            }

            dgvReturnItems.ColumnHeadersDefaultCellStyle.Alignment =
                arabic
                    ? DataGridViewContentAlignment.MiddleRight
                    : DataGridViewContentAlignment.MiddleLeft;
        }

        // =========================================================
        // RESET / CLOSE
        // =========================================================

        private void _ResetForm()
        {
            _BillID = -1;
            _dtReturnItems = null;

            dgvReturnItems.DataSource = null;

            lblBillNumber.Text = "---";
            lblBillDate.Text = "---";
            lblPatientName.Text = "---";
            lblTotalRefundAmount.Text = "0.00";

            _qtyNumericUpDown.Visible = false;
        }


        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void txtBillIDSearch_Enter(object sender, EventArgs e)
        {
            pnlSearchGlow.BackColor = Color.Cyan;
        }

        private void txtBillIDSearch_Leave(object sender, EventArgs e)
        {
            pnlSearchGlow.BackColor = Color.FromArgb(23, 73, 74);
        }
    }
}
