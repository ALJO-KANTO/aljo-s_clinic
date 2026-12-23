using Clinic;
using Clinic.global_classes;
using Clinic_DataAccess;
using Guna.UI2.WinForms;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using YamyProject.Localization;

namespace YamyProject
{
    public partial class frmPettyCashBalanceDetailEMP : Form
    {
        int id;
        public frmPettyCashBalanceDetailEMP(int _id = 0)
        {
            InitializeComponent();
            LocalizationManager.LocalizeForm(this);
            headerUC1.FormText = this.Text;
            this.id = _id;
        }

        bool EnableApproval = false;

        private void frmPettyCashBalanceDetailEMP_Load(object sender, EventArgs e)
        {
            BindCombos.PopulateEmployees(cmbEmployee);
            DateTime dated = DateTime.Now;
            lblDate.Text = DateTime.Now.Date.ToString("dd/MM/yyyy");
            lblTime.Text = DateTime.Now.ToString("hh:mm:tt");
            var barcodeS = Utilities.GeneralSettingsState("ENABLE PETTYCASH APPROVAL");
            if (!string.IsNullOrEmpty(barcodeS) && int.Parse(barcodeS) > 0)
            {
                EnableApproval = true;
            }
            else
            {
                EnableApproval = false;
            }
            loadCompany();
            LoadData();
            ApplyPettyCashArabicUI();
        }
        // UI-only Arabic translation and positioning. No transaction values or logic are changed.
        private void ApplyPettyCashArabicUI()
        {
            bool arabic = (Clinic.Properties.Settings.Default.ApplicationLanguage ?? "en")
                .StartsWith("ar", StringComparison.OrdinalIgnoreCase);

            headerUC1.ArabicLayout = arabic;
            if (!arabic) return; // Leave the Designer's English layout untouched.

            this.Text = "تفاصيل رصيد العهدة النقدية للموظف";
            headerUC1.FormText = this.Text;

            TranslatePettyCashCaptions(this);

            // Change visual order and headings, never column Names or cell Values.
            dgvSales.RightToLeft = RightToLeft.Yes;
            dgvSales.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            foreach (DataGridViewColumn col in dgvSales.Columns)
            {
                if (col.Name == "id") continue;
                col.HeaderText = PettyCashArabicCaption(col.Name);
            }

            // Mirror only the ordinary, fixed-position toolbar controls.
            // Avoid changing Dock, Anchor, event handlers or input values.
            MirrorPettyCashToolbar(this);
        }

        private static string PettyCashArabicCaption(string english)
        {
            switch ((english ?? "").Trim())
            {
                case "Petty Cash Balance Detail EMP": return "تفاصيل رصيد العهدة النقدية للموظف";
                case "Petty Cash Summary": return "ملخص العهدة النقدية";
                case "All Transactions": return "جميع المعاملات";
                case "All Transaction": return "جميع المعاملات";
                case "Customize Report": return "تخصيص التقرير";
                case "Comment On Report": return "التعليق على التقرير";
                case "Petty Cash Report": return "تقرير العهدة النقدية";
                case "Dates": return "التواريخ";
                case "Sort By": return "ترتيب حسب";
                case "Show Columns": return "إظهار الأعمدة";
                case "Show Columns ": return "إظهار الأعمدة";
                case "Comment On": return "إضافة تعليق";
                case "Memorize": return "حفظ التقرير";
                case "Print": return "طباعة";
                case "Print ▼": return "طباعة ▼";
                case "Excel": return "إكسل";
                case "From": return "من";
                case "To": return "إلى";
                case "From:": return "من:";
                case "To:": return "إلى:";
                case "Employee": return "الموظف";
                case "Employee Code": return "رمز الموظف";
                case "Type": return "النوع";
                case "Date": return "التاريخ";
                case "Num": return "الرقم";
                case "Reference": return "المرجع";
                case "Ref": return "المرجع";
                case "Description": return "الوصف";
                case "Account": return "الحساب";
                case "Amount": return "المبلغ";
                case "Balance": return "الرصيد";
                case "Vat": return "ضريبة القيمة المضافة";
                case "Total": return "الإجمالي";
                case "Status": return "الحالة";
                case "Company Name": return "اسم الشركة";
                case "Search": return "بحث";
                case "Refresh": return "تحديث";
                default: return Clinic.TranslationClass.Translate(english, true);
            }
        }

        private static void TranslatePettyCashCaptions(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                // Keep company/employee names, dates, user inputs and dropdown
                // selection values exactly as supplied by the database.
                if (c is Label || c is Button || c is CheckBox ||
                    c is GroupBox || c is RadioButton ||
                    c is Guna2HtmlLabel || c is Guna2Button)
                {
                    if (c != null && !string.IsNullOrWhiteSpace(c.Text))
                    {
                        string translated = PettyCashArabicCaption(c.Text);
                        if (translated != c.Text) c.Text = translated;
                    }
                    c.RightToLeft = RightToLeft.Yes;
                }
                if (c.HasChildren && !(c is DataGridView))
                    TranslatePettyCashCaptions(c);
            }
        }

        private static void MirrorPettyCashToolbar(Control parent)
        {
            // Only mirror controls inside a top toolbar-type container, not the
            // whole report: prevents the large report body from being displaced.
            foreach (Control child in parent.Controls)
            {
                if (child is FlowLayoutPanel || child is TableLayoutPanel)
                {
                    child.RightToLeft = RightToLeft.Yes;
                    continue;
                }
                if (child.HasChildren && !(child is HeaderUC))
                    MirrorPettyCashToolbar(child);
            }
        }

        private void loadCompany()
        {
            using (var reader = ClinicDatabase.ExecuteReader("SELECT name FROM tbl_company"))
            {
                if (reader.Read() && reader["name"] != DBNull.Value)
                {
                    guna2HtmlLabel8.Text = reader["name"].ToString();
                }
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            // Get company name from DB
            string companyName = guna2HtmlLabel8.Text;

            // Create PDF document
            Document doc = new Document();
            Section section = doc.AddSection();
            section.PageSetup.TopMargin = Unit.FromCentimeter(1);
            section.PageSetup.LeftMargin = Unit.FromCentimeter(1);
            section.PageSetup.RightMargin = Unit.FromCentimeter(1);
            section.PageSetup.BottomMargin = Unit.FromCentimeter(1);

            // Header Table (Time/Date + Company Info)
            Table headerTable = section.AddTable();
            headerTable.Borders.Width = 0;
            headerTable.AddColumn("5cm");
            headerTable.AddColumn("8cm");
            headerTable.AddColumn("5cm");

            Row headerRow = headerTable.AddRow();

            // Left cell - Time and Date
            Paragraph left = headerRow.Cells[0].AddParagraph();
            left.Format.Font.Name = "Times New Roman";
            left.Format.Font.Size = 10;
            left.Format.Alignment = ParagraphAlignment.Left;
            headerRow.Cells[0].VerticalAlignment = VerticalAlignment.Top;
            left.AddText("Time: " + DateTime.Now.ToString("hh:mm tt") + "\n");
            left.AddText("Date: " + DateTime.Now.ToString("dd/MM/yyyy"));

            // Center cell - Company Info
            Paragraph center = headerRow.Cells[1].AddParagraph();
            center.Format.Font.Name = "Times New Roman";
            center.Format.Alignment = ParagraphAlignment.Center;
            center.AddFormattedText(companyName.ToUpper() + "\n", TextFormat.Bold).Font.Size = 12;
            center.AddFormattedText("Petty Cash Summary\n", TextFormat.Bold).Font.Size = 10;
            center.AddFormattedText("All Transactions", TextFormat.NotBold).Font.Size = 9;

            headerRow.Cells[1].VerticalAlignment = VerticalAlignment.Top;

            // Bold black line
            Paragraph line = section.AddParagraph();
            line.Format.Borders.Bottom.Width = 2;
            line.Format.SpaceAfter = "0.5cm";

            // Create table for report data
            Table dataTable = section.AddTable();
            dataTable.Borders.Width = 0.5;
            dataTable.Format.Font.Name = "Times New Roman";

            if (EnableApproval)
            {
                // Define table columns with refined widths
                dataTable.AddColumn("2.0cm"); // Ref (smaller)
                dataTable.AddColumn("2.5cm"); // Date
                dataTable.AddColumn("5.0cm"); // Description
                dataTable.AddColumn("4.0cm"); // Account
                dataTable.AddColumn("3.0cm"); // Amount
                dataTable.AddColumn("2.5cm"); // Status

                // Header row
                Row header = dataTable.AddRow();
                string[] headers = { "Ref", "Date", "Description", "Account", "Amount", "Status" };
                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = header.Cells[i];
                    cell.AddParagraph(headers[i]);
                    cell.Format.Font.Bold = true;
                    cell.Format.Font.Size = 9;
                    cell.Borders.Bottom.Width = 0.5;
                    cell.Format.Alignment = (i == 4) ? ParagraphAlignment.Right : ParagraphAlignment.Left;
                }

                // Data rows
                decimal totalAmount = 0;
                foreach (DataGridViewRow row in dgvSales.Rows)
                {
                    if (row.IsNewRow) continue;

                    string reference = row.Cells["Reference"]?.Value?.ToString() ?? "";
                    string date = row.Cells["Date"]?.Value?.ToString() ?? "";
                    string description = row.Cells["Description"]?.Value?.ToString() ?? "";
                    string account = row.Cells["Account"]?.Value?.ToString() ?? "";
                    string amountStr = row.Cells["Amount"]?.Value?.ToString()?.Replace("◀", "").Trim() ?? "0";
                    string _status = row.Cells["Status"]?.Value?.ToString() ?? "";
                    string status = string.IsNullOrEmpty(_status) ? "No" : int.Parse(_status) == 1 ? "Ok" : "No";

                    if (account.ToUpper().Contains("TOTAL")) continue;

                    Row dataRow = dataTable.AddRow();
                    dataRow.Cells[0].AddParagraph(reference).Format.Font.Size = 9;
                    dataRow.Cells[1].AddParagraph(date).Format.Font.Size = 9;
                    dataRow.Cells[2].AddParagraph(description).Format.Font.Size = 9;
                    dataRow.Cells[3].AddParagraph(account).Format.Font.Size = 9;
                    dataRow.Cells[4].AddParagraph(amountStr).Format.Alignment = ParagraphAlignment.Right;
                    dataRow.Cells[5].AddParagraph(status).Format.Font.Size = 9;

                    decimal amt;
                    decimal.TryParse(amountStr, out amt);
                    totalAmount += amt;
                }

                // Total row
                Row totalRow = dataTable.AddRow();
                totalRow.Cells[3].AddParagraph("TOTAL").Format.Font.Bold = true;
                Paragraph totalAmountCell = totalRow.Cells[4].AddParagraph(totalAmount.ToString("N2"));
                totalAmountCell.Format.Font.Bold = true;
                totalAmountCell.Format.Font.Underline = Underline.Single;
                totalRow.Cells[4].Format.Alignment = ParagraphAlignment.Right;
                totalRow.Cells[5].AddParagraph(""); // Leave Status cell blank

            }
            else
            {
                dataTable.AddColumn("3.5cm"); // Type
                dataTable.AddColumn("2.5cm"); // Date
                dataTable.AddColumn("2.5cm"); // Num
                dataTable.AddColumn("4.5cm"); // Account
                dataTable.AddColumn("3cm");   // Amount
                dataTable.AddColumn("3cm");   // Balance

                // Header row
                Row header = dataTable.AddRow();
                string[] headers = { "Type", "Date", "Num", "Account", "Amount", "Balance" };
                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = header.Cells[i];
                    cell.AddParagraph(headers[i]);
                    cell.Format.Font.Bold = true;
                    cell.Format.Font.Size = 9;
                    cell.Borders.Bottom.Width = 0.5;
                    cell.Format.Alignment = (i >= 4) ? ParagraphAlignment.Right : ParagraphAlignment.Left;
                }

                // Data rows
                decimal totalAmount = 0;
                foreach (DataGridViewRow row in dgvSales.Rows)
                {
                    if (row.IsNewRow) continue;

                    string type = row.Cells["Type"]?.Value?.ToString() ?? "";
                    string date = row.Cells["Date"]?.Value?.ToString() ?? "";
                    string num = row.Cells["Num"]?.Value?.ToString() ?? "";
                    string account = row.Cells["Account"]?.Value?.ToString() ?? "";
                    string amountStr = row.Cells["Amount"]?.Value?.ToString()?.Replace("◀", "").Trim() ?? "0";
                    string balance = row.Cells["Balance"]?.Value?.ToString()?.Replace("◀", "").Trim() ?? "0";

                    if (account.ToUpper().Contains("TOTAL")) continue;

                    Row dataRow = dataTable.AddRow();
                    dataRow.Cells[0].AddParagraph(type).Format.Font.Size = 9;
                    dataRow.Cells[1].AddParagraph(date).Format.Font.Size = 9;
                    dataRow.Cells[2].AddParagraph(num).Format.Font.Size = 9;
                    dataRow.Cells[3].AddParagraph(account).Format.Font.Size = 9;
                    dataRow.Cells[4].AddParagraph(amountStr).Format.Alignment = ParagraphAlignment.Right;
                    dataRow.Cells[5].AddParagraph(balance).Format.Alignment = ParagraphAlignment.Right;
                    decimal amt;
                    decimal.TryParse(amountStr, out amt);
                    totalAmount += amt;
                }

                // Total row
                Row totalRow = dataTable.AddRow();
                totalRow.Cells[3].AddParagraph("TOTAL").Format.Font.Bold = true;
                Paragraph totalAmountCell = totalRow.Cells[4].AddParagraph(totalAmount.ToString("N2"));
                totalAmountCell.Format.Font.Bold = true;
                totalAmountCell.Format.Font.Underline = Underline.Single;
                totalRow.Cells[4].Format.Alignment = ParagraphAlignment.Right;
                totalRow.Cells[5].AddParagraph(""); // Leave balance cell blank
            }

            // Export
            PdfDocumentRenderer renderer = new PdfDocumentRenderer(true);
            renderer.Document = doc;
            renderer.RenderDocument();

            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Title = "Save PDF";
                saveDialog.Filter = "PDF files (*.pdf)|*.pdf";
                saveDialog.FileName = "PettyCashDetails.pdf";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    renderer.PdfDocument.Save(saveDialog.FileName);
                    Process.Start("explorer.exe", saveDialog.FileName);
                }
            }
        }
        private void LoadData(int empId = 0)
        {
            dgvSales.Rows.Clear();

            string query = "";
            if (!EnableApproval)
            {
                if (dgvSales.Columns.Count == 0)
                {
                    dgvSales.Columns.Add("id", "");
                    dgvSales.Columns.Add("Type", "Type");
                    dgvSales.Columns.Add("Date", "Date");
                    dgvSales.Columns.Add("Num", "Num");
                    dgvSales.Columns.Add("Account", "Account");
                    dgvSales.Columns.Add("Amount", "Amount");
                    dgvSales.Columns.Add("Balance", "Balance");
                    LocalizationManager.LocalizeDataGridViewHeaders(dgvSales);

                    dgvSales.Columns["Amount"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvSales.Columns["Balance"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvSales.Columns["Account"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvSales.Columns["Amount"].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, FontStyle.Regular);
                    dgvSales.Columns["Account"].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, FontStyle.Regular);


                    dgvSales.Columns["id"].Visible = false;
                    dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvSales.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, FontStyle.Bold);
                    dgvSales.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
                    dgvSales.EnableHeadersVisualStyles = false;
                    dgvSales.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
                    dgvSales.DefaultCellStyle.BackColor = System.Drawing.Color.White;
                    dgvSales.GridColor = System.Drawing.Color.LightGray;
                    dgvSales.BorderStyle = System.Windows.Forms.BorderStyle.None;
                    dgvSales.CellBorderStyle = DataGridViewCellBorderStyle.None;
                    dgvSales.RowHeadersVisible = false;
                }

                decimal totalAmount = 0, totalBalance = 0;


                query = @"
                            SELECT 
                                DATE_FORMAT(t.date, '%Y-%m-%d') AS `Date`,
                                t.transaction_id,

                                CASE 
                                    WHEN t.type = 'Petty Cash Request' THEN 
                                        (SELECT CONCAT('Petty Cash Approval - REF - ', pr.request_ref)
                                         FROM tbl_petty_cash_request pr 
                                         WHERE pr.id = t.transaction_id
                                         LIMIT 1)
                                    WHEN t.type = 'Petty Cash Submission' THEN 
                                        'Petty Cash Submission NO.'
                                    WHEN t.type = 'Employee Petty Cash Payment' THEN 
                                        'Employee Petty Cash Payment'
                                    ELSE ''
                                END AS `Num`,

                                t.type AS `Type`,
                                coa.code AS `A/C CODE`,
                                coa.name AS `A/C NAME`,
                                (t.credit - t.debit) AS `Amount`,
                                SUM(t.credit - t.debit) OVER (
                                    PARTITION BY t.hum_id
                                    ORDER BY t.date, t.id
                                ) AS `Balance`

                            FROM 
                                tbl_transaction t
                            JOIN 
                                tbl_coa_level_4 coa ON t.account_id = coa.id
                            ";

                // Optional JOIN for employee filtering
                if (empId > 0)
                {
                    query += @"
                                                    JOIN tbl_petty_cash_submition ps ON ps.id = t.transaction_id
                                                    JOIN tbl_employee e ON ps.name = e.id
                                                    ";
                }

                query += @"
                                                WHERE t.hum_id = @hum_id
                                                  AND t.type IN ('Petty Cash Request', 'Petty Cash Submission', 'Employee Petty Cash Payment')
                                                    AND t.date >= @startDate AND t.date <= @endDate
                                            ";

                // Optional WHERE for employee
                List<MySqlParameter> parameters = new List<MySqlParameter>
                {
                    ClinicDatabase.CreateParameterNew("hum_id", id),
                    ClinicDatabase.CreateParameterNew("startDate", dateTimePicker1.Value.Date),
                    ClinicDatabase.CreateParameterNew("endDate", dateTimePicker2.Value.Date)
                };

                if (empId > 0)
                {
                    query += " AND e.id = @empCode";
                    parameters.Add(ClinicDatabase.CreateParameterNew("empCode", empId.ToString()));
                }

                query += " ORDER BY t.date, t.id";
                using (MySqlDataReader reader = ClinicDatabase.ExecuteReader(query, parameters.ToArray()))
                {
                    while (reader.Read())
                    {
                        if (reader["Date"] == DBNull.Value)
                            continue;

                        decimal amount = Convert.ToDecimal(reader["AMOUNT"]);
                        decimal balance = Convert.ToDecimal(reader["BALANCE"]);


                        int rowIndex = dgvSales.Rows.Add(reader["transaction_id"].ToString(), reader["Type"].ToString(), reader["date"].ToString(), reader["Num"].ToString(), reader["A/C NAME"].ToString(), Utilities.FormatDecimal(reader["AMOUNT"]), balance.ToString("N2") + " ◀");
                        dgvSales.Rows[rowIndex].DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
                        dgvSales.Rows[rowIndex].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, FontStyle.Regular);

                        totalAmount += amount;
                        totalBalance += balance;
                    }
                }

                // Add total row
                int totalRow = dgvSales.Rows.Add(null, null, null, null, "TOTAL", totalAmount.ToString("N2")/*, totalAmount.ToString("N2")*/);
                dgvSales.Rows[totalRow].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, FontStyle.Bold | FontStyle.Underline);
                dgvSales.Rows[totalRow].DefaultCellStyle.BackColor = System.Drawing.Color.Gainsboro;
                dgvSales.Rows[totalRow].DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
                dgvSales.Columns["id"].Visible = false;
                dgvSales.Rows[totalRow].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvSales.Rows[totalRow].Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            else
            {
                dgvSales.Columns.Clear();
                if (dgvSales.Columns.Count == 0)
                {
                    dgvSales.Columns.Add("id", "");
                    dgvSales.Columns.Add("Reference", "Reference");
                    dgvSales.Columns.Add("Date", "Date");
                    dgvSales.Columns.Add("Description", "Description");
                    dgvSales.Columns.Add("Account", "Account");
                    dgvSales.Columns.Add("Amount", "Amount");
                    dgvSales.Columns.Add("Vat", "Vat");
                    dgvSales.Columns.Add("Total", "Total");
                    dgvSales.Columns.Add("Status", "Status");
                    LocalizationManager.LocalizeDataGridViewHeaders(dgvSales);

                    dgvSales.Columns["Amount"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
                    dgvSales.Columns["Account"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
                    dgvSales.Columns["Amount"].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, FontStyle.Regular);
                    dgvSales.Columns["Vat"].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, FontStyle.Regular);
                    dgvSales.Columns["Total"].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, FontStyle.Regular);
                    dgvSales.Columns["Account"].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, FontStyle.Regular);

                    dgvSales.Columns["id"].Visible = false;
                    dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgvSales.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, FontStyle.Bold);
                    dgvSales.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.LightGray;
                    dgvSales.EnableHeadersVisualStyles = false;
                    dgvSales.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
                    dgvSales.DefaultCellStyle.BackColor = System.Drawing.Color.White;
                    dgvSales.GridColor = System.Drawing.Color.LightGray;
                    dgvSales.BorderStyle = System.Windows.Forms.BorderStyle.None;
                    dgvSales.CellBorderStyle = DataGridViewCellBorderStyle.None;
                    dgvSales.RowHeadersVisible = false;
                }

                decimal totalAmount = 0, totalVat = 0, totalTotal = 0;
                List<MySqlParameter> parameters = new List<MySqlParameter>
                {
                    ClinicDatabase.CreateParameterNew("startDate", dateTimePicker1.Value.Date),
                    ClinicDatabase.CreateParameterNew("endDate", dateTimePicker2.Value.Date)
                };
                query = @"
                        SELECT 
                            p.id,
                            p.id AS Reference,
                            p.voucher_date AS `Date`,
                            pd.description AS Description,
                            e.name AS Account,
                            pd.amount AS Amount,
                            pd.vatP AS Vat,
                            pd.total AS Total,
                            p.status AS Status
                        FROM 
                            tbl_petty_cash p
                        INNER JOIN 
                            tbl_employee e ON p.employee_id = e.id
                        INNER JOIN 
                            tbl_petty_cash_details pd ON pd.petty_cash_id = p.id
                        INNER JOIN 
                            tbl_petty_cash_card pcc ON CAST(pcc.name AS UNSIGNED) = e.id
                        WHERE ";
                if (empId > 0)
                {
                    query += " e.id = @empId AND";
                    parameters.Add(ClinicDatabase.CreateParameterNew("empId", empId.ToString()));
                }
                query += @" p.voucher_date >= @startDate AND p.voucher_date <= @endDate
                        ORDER BY p.voucher_date, p.id
                    ";

                using (MySqlDataReader reader = ClinicDatabase.ExecuteReader(query, parameters.ToArray()))
                {
                    while (reader.Read())
                    {
                        if (reader["Date"] == DBNull.Value)
                            continue;

                        decimal amount = Convert.ToDecimal(reader["Amount"]);
                        decimal vat = Convert.ToDecimal(reader["Vat"]);
                        decimal total = Convert.ToDecimal(reader["Total"]);
                        string _status = reader["Status"]?.ToString() ?? "";
                        string status = string.IsNullOrEmpty(_status) ? "No" : int.Parse(_status) == 1 ? "Ok" : "No";
                        int rowIndex = dgvSales.Rows.Add(
                            reader["id"].ToString(),
                            reader["Reference"].ToString(),
                            Convert.ToDateTime(reader["Date"]).ToString("yyyy-MM-dd"),
                            reader["Description"].ToString(),
                            reader["Account"].ToString(),
                            amount.ToString("N2"),
                            vat.ToString("N2"),
                            total.ToString("N2"),
                            status
                        );

                        dgvSales.Rows[rowIndex].DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
                        dgvSales.Rows[rowIndex].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, FontStyle.Regular);

                        totalAmount += amount;
                        totalVat += vat;
                        totalTotal += amount;
                    }
                }

                // Add total row
                int totalRow = dgvSales.Rows.Add(null, null, null, null, "TOTAL", totalAmount.ToString("N2"), totalVat.ToString("N2"), totalTotal.ToString("N2"), null);
                dgvSales.Rows[totalRow].DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 8F, FontStyle.Bold | FontStyle.Underline);
                dgvSales.Rows[totalRow].DefaultCellStyle.BackColor = System.Drawing.Color.Gainsboro;
                dgvSales.Rows[totalRow].DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
                dgvSales.Columns["id"].Visible = false;
                dgvSales.Rows[totalRow].Cells[1].Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
                dgvSales.Rows[totalRow].Cells[2].Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
        }

        private void dgvSales_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvSales_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                if (dgvSales.Rows[e.RowIndex].Cells["id"].Value != null)
                {
                    int _id = int.Parse(dgvSales.Rows[e.RowIndex].Cells["id"].Value.ToString());
                    if (EnableApproval)
                    {
                        //if(_type == "Petty Cash") { }
                        frmMain.openChildForm(new frmViewPettyCashVoucher(_id));
                    }
                    else
                    {
                        var _type = dgvSales.Rows[e.RowIndex].Cells["Type"].Value.ToString();
                        if (_type == "Petty Cash Request")
                        {
                            frmMain.openChildForm(new frmPettyCashRequest(_id));
                        }
                        else if (_type == "Petty Cash Submission")
                        {
                            frmMain.openChildForm(new frmPettyCashSubmission(_id));
                        }
                        else if (_type == "Employee Petty Cash Payment")
                        {
                            frmMain.openChildForm(new frmViewPaymentVoucher(_id));

                        }
                    }
                }
            }
        }
        private void btn_Excel_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog saveDialog = new SaveFileDialog())
            {
                saveDialog.Filter = "Excel Files (*.xlsx)|*.xlsx";
                saveDialog.Title = "Save Excel File";
                saveDialog.FileName = "PettyCashDetails.xlsx";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    var excelApp = new Microsoft.Office.Interop.Excel.Application();
                    excelApp.Visible = false;
                    var workbook = excelApp.Workbooks.Add(Type.Missing);
                    var worksheet = (Microsoft.Office.Interop.Excel.Worksheet)workbook.Sheets[1];
                    worksheet.Name = "Petty Cash Details";

                    // Merge and format header row (Date)
                    Microsoft.Office.Interop.Excel.Range headerRange = worksheet.Range["A1", "G1"];
                    headerRange.Merge();
                    headerRange.Value = DateTime.Now.ToString("MMM dd, yy");
                    headerRange.Font.Bold = true;
                    headerRange.Font.Name = "Times New Roman";
                    headerRange.Font.Size = 10;
                    headerRange.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignCenter;
                    if (EnableApproval)
                    {
                        // Adding Column Headers
                        worksheet.Cells[2, 1] = "ID";
                        worksheet.Cells[2, 2] = "Ref";
                        worksheet.Cells[2, 3] = "Date";
                        worksheet.Cells[2, 4] = "Description";
                        worksheet.Cells[2, 5] = "Account";
                        worksheet.Cells[2, 6] = "Amount";
                        worksheet.Cells[2, 7] = "Status";

                        int rowIndex = 3;
                        foreach (DataGridViewRow row in dgvSales.Rows)
                        {
                            if (row.IsNewRow) continue;

                            string id = row.Cells["id"].Value?.ToString();
                            string reference = row.Cells["Reference"].Value?.ToString();
                            string date = row.Cells["Date"].Value?.ToString();
                            string description = row.Cells["Description"].Value?.ToString();
                            string account = row.Cells["Account"].Value?.ToString();
                            string amount = row.Cells["Total"].Value?.ToString();
                            string _status = row.Cells["Status"].Value?.ToString() ?? "";
                            string status = string.IsNullOrEmpty(_status) ? "No" : int.Parse(_status) == 1 ? "Ok" : "No";

                            worksheet.Cells[rowIndex, 1] = id;
                            worksheet.Cells[rowIndex, 2] = reference;
                            worksheet.Cells[rowIndex, 3] = date;
                            worksheet.Cells[rowIndex, 4] = description;
                            worksheet.Cells[rowIndex, 5] = account;
                            worksheet.Cells[rowIndex, 6] = amount;
                            worksheet.Cells[rowIndex, 7] = status;

                            // Formatting
                            var accountCell = worksheet.Cells[rowIndex, 5];
                            var amountCell = worksheet.Cells[rowIndex, 6];

                            accountCell.Font.Name = "Times New Roman";
                            amountCell.Font.Name = "Times New Roman";

                            if (!string.IsNullOrEmpty(account) && account.ToUpper().Contains("TOTAL"))
                            {
                                accountCell.Font.Size = 10;
                                accountCell.Font.Bold = true;

                                amountCell.Font.Size = 10;
                                amountCell.Font.Bold = true;
                                amountCell.Font.Underline = Microsoft.Office.Interop.Excel.XlUnderlineStyle.xlUnderlineStyleDouble;
                            }
                            else
                            {
                                accountCell.Font.Size = 10;
                                accountCell.Font.Bold = true;

                                amountCell.Font.Size = 9;
                            }

                            amountCell.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;

                            rowIndex++;
                        }

                        // Auto-fit columns
                        for (int col = 1; col <= 7; col++)
                        {
                            worksheet.Columns[col].AutoFit();
                        }
                    }
                    else
                    {
                        // Adding Column Headers
                        worksheet.Cells[2, 1] = "ID";
                        worksheet.Cells[2, 2] = "Type";
                        worksheet.Cells[2, 3] = "Date";
                        worksheet.Cells[2, 4] = "Num";
                        worksheet.Cells[2, 5] = "Account";
                        worksheet.Cells[2, 6] = "Amount";
                        worksheet.Cells[2, 7] = "Balance";

                        int rowIndex = 3;
                        foreach (DataGridViewRow row in dgvSales.Rows)
                        {
                            if (row.IsNewRow) continue;

                            string id = row.Cells["id"].Value?.ToString();
                            string type = row.Cells["Type"].Value?.ToString();
                            string date = row.Cells["Date"].Value?.ToString();
                            string num = row.Cells["Num"].Value?.ToString();
                            string account = row.Cells["Account"].Value?.ToString();
                            string amount = row.Cells["Total"].Value?.ToString();
                            string balance = row.Cells["Balance"].Value?.ToString();

                            worksheet.Cells[rowIndex, 1] = id;
                            worksheet.Cells[rowIndex, 2] = type;
                            worksheet.Cells[rowIndex, 3] = date;
                            worksheet.Cells[rowIndex, 4] = num;
                            worksheet.Cells[rowIndex, 5] = account;
                            worksheet.Cells[rowIndex, 6] = amount;
                            worksheet.Cells[rowIndex, 7] = balance;

                            // Formatting the cells
                            var accountCell = worksheet.Cells[rowIndex, 5];
                            var amountCell = worksheet.Cells[rowIndex, 6];

                            accountCell.Font.Name = "Times New Roman";
                            amountCell.Font.Name = "Times New Roman";

                            // If account contains 'TOTAL', apply special formatting
                            if (account.ToUpper().Contains("TOTAL"))
                            {
                                accountCell.Font.Size = 10;
                                accountCell.Font.Bold = true;

                                amountCell.Font.Size = 10;
                                amountCell.Font.Bold = true;
                                amountCell.Font.Underline = Microsoft.Office.Interop.Excel.XlUnderlineStyle.xlUnderlineStyleDouble;
                            }
                            else
                            {
                                accountCell.Font.Size = 10;
                                accountCell.Font.Bold = true;

                                amountCell.Font.Size = 9;
                            }

                            amountCell.HorizontalAlignment = Microsoft.Office.Interop.Excel.XlHAlign.xlHAlignRight;

                            rowIndex++;
                        }

                        worksheet.Columns[1].AutoFit();
                        worksheet.Columns[2].AutoFit();
                        worksheet.Columns[3].AutoFit();
                        worksheet.Columns[4].AutoFit();
                        worksheet.Columns[5].AutoFit();
                        worksheet.Columns[6].AutoFit();
                        worksheet.Columns[7].AutoFit();
                    }

                    // Save the workbook and close
                    workbook.SaveAs(saveDialog.FileName);
                    workbook.Close();
                    excelApp.Quit();

                    MessageBox.Show("Excel exported successfully!", "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void guna2ShadowPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lstAccountSuggestions_Click(object sender, EventArgs e)
        {
            if (lstAccountSuggestions.SelectedItem != null && lstAccountSuggestions.Tag is Guna2TextBox targetTextBox)
            {
                string selected = lstAccountSuggestions.SelectedItem.ToString();
                string selectedCode = "";// selected.Split('-')[0].Trim();

                if (lstAccountSuggestions.SelectedItem is ItemSuggestion item)
                {
                    selectedCode = item.Code;
                }

                targetTextBox.Text = selectedCode;
                lstAccountSuggestions.Visible = false;

                // Trigger TextChanged manually if needed
                targetTextBox.Focus();
                targetTextBox.SelectionStart = targetTextBox.Text.Length;

                using (MySqlDataReader reader = ClinicDatabase.ExecuteReader("select id from tbl_employee where code =@code",
                    ClinicDatabase.CreateParameterNew("code", selectedCode)))
                    if (reader.Read())
                        cmbEmployee.SelectedValue = int.Parse(reader["id"].ToString());
            }
        }

        private void txtEmployeeCode_TextChanged(object sender, EventArgs e)
        {
            if (txtEmployeeCode.Focused)
            {
                string input = txtEmployeeCode.Text.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    lstAccountSuggestions.Visible = false;
                    return;
                }
                string query = @"SELECT code, name FROM tbl_employee 
                         WHERE code LIKE @search OR name LIKE @search LIMIT 20";

                DataTable dt = ClinicDatabase.ExecuteDataTable(query, ClinicDatabase.CreateParameterNew("@search", "%" + input + "%"));

                lstAccountSuggestions.Items.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    lstAccountSuggestions.Items.Add(new ItemSuggestion { Code = row["code"].ToString(), Name = row["name"].ToString() });
                }
                if (lstAccountSuggestions.Items.Count > 0)
                {
                    Point locationOnForm = txtEmployeeCode.Parent.PointToScreen(txtEmployeeCode.Location);
                    Point locationRelativeToForm = this.PointToClient(locationOnForm);

                    lstAccountSuggestions.SetBounds(
                        locationRelativeToForm.X,
                        locationRelativeToForm.Y + txtEmployeeCode.Height,
                        txtEmployeeCode.Width + 100,
                        120
                    );

                    lstAccountSuggestions.Tag = txtEmployeeCode;
                    lstAccountSuggestions.Visible = true;
                    lstAccountSuggestions.BringToFront();
                }
                else
                {
                    lstAccountSuggestions.Visible = false;
                }
            }
        }

        private void cmbEmployee_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbEmployee.SelectedValue != null && cmbEmployee.SelectedValue is int empId)
            {
                if (cmbEmployee.Focused || txtEmployeeCode.Text.Trim() != "")
                {
                    int eId = cmbEmployee.SelectedValue is int id ? id : 0;
                    if (eId > 0)
                    {
                        LoadData(eId);
                    }
                }
            }
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                DateRangeHelper.SetDateRange(comboBox1.SelectedItem.ToString(), dateTimePicker1, dateTimePicker2);
                LoadData();
            }
        }
    }
}
