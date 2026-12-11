using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using Clinic_DataAccess;

using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.IO;
namespace Clinic.Medical_Services.Radiology
{
    internal static class XRayUi
    {
        internal static readonly Color Navy = Color.FromArgb(13, 57, 111), Blue = Color.FromArgb(21, 111, 213), Teal = Color.FromArgb(0, 133, 156), Green = Color.FromArgb(0, 139, 98), Purple = Color.FromArgb(99, 76, 178), Ink = Color.FromArgb(28, 45, 72), Page = Color.FromArgb(234, 244, 252);
        internal static bool Arabic { get { return TranslationClass.IsArabic; } }
        static readonly Dictionary<string, string> local = new Dictionary<string, string>{
            {"X-Ray / Radiology Management","إدارة الأشعة"},{"X-ray requests, imaging studies, billing and patient results","طلبات الأشعة والفحوصات والفوترة ونتائج المرضى"},
            {"Active X-Ray Tests","فحوصات الأشعة النشطة"},{"Total Requests","إجمالي الطلبات"},{"Pending","قيد الانتظار"},{"In Progress","قيد التنفيذ"},{"Completed","مكتمل"},{"Pending Billing","بانتظار الفوترة"},{"Paid Today","مدفوع اليوم"},
            {"New X-Ray Request","طلب أشعة جديد"},{"Manage X-Ray Tests","إدارة فحوصات الأشعة"},{"Send to Billing","إرسال إلى الفوترة"},{"Record Payment","تسجيل دفعة"},{"Payment History","سجل المدفوعات"},{"Enter Result","إدخال النتيجة"},{"View Report","عرض التقرير"},{"View Image","عرض الصورة"},{"Refresh","تحديث"},{"Close","إغلاق"},
            {"Search","بحث"},{"Status","الحالة"},{"Payment Status","حالة الدفع"},{"Dates","التواريخ"},{"All","الكل"},{"Ordered","مطلوب"},{"Cancelled","ملغى"},{"Unbilled","غير مفوتر"},{"Unpaid","غير مدفوع"},{"Partial","مدفوع جزئياً"},{"Paid","مدفوع"},{"Not configured","غير مهيأ"},
            {"Request ID","رقم الطلب"},{"Visit ID","رقم الزيارة"},{"Bill ID","رقم الفاتورة"},{"Patient Name","اسم المريض"},{"Test Name","اسم الفحص"},{"Saved Test Price","سعر الفحص المحفوظ"},{"Bill Total","إجمالي الفاتورة"},{"Paid Amount","المبلغ المدفوع"},{"Balance Due","الرصيد المستحق"},{"Requested At","تاريخ الطلب"},{"Edit","تعديل"},{"Cancel","إلغاء"},{"Image","الصورة"},
            {"Patient / Visit","المريض / الزيارة"},{"X-Ray Test","فحص الأشعة"},{"Clinical Notes","ملاحظات سريرية"},{"Price","السعر"},{"Active","نشط"},{"Save Test","حفظ الفحص"},{"New","جديد"},{"Deactivate","إلغاء التفعيل"},{"Test ID","رقم الفحص"},{"Save Changes","حفظ التغييرات"},{"Create Request","إنشاء الطلب"},{"Edit X-Ray Request","تعديل طلب الأشعة"},
            {"Findings","النتائج"},{"Impression","الانطباع التشخيصي"},{"Attach Image...","إرفاق صورة..."},{"Mark In Progress","بدء الفحص"},{"Complete Report","إكمال التقرير"},{"X-Ray Report","تقرير الأشعة"},{"Print Report","طباعة التقرير"},{"Payment Method","طريقة الدفع"},{"Amount","المبلغ"},{"Reference","المرجع"},{"Cash","نقداً"},{"Card","بطاقة"},{"Bank Transfer","تحويل بنكي"},{"Confirm Payment","تأكيد الدفع"},{"Payment ID","رقم الدفعة"},{"Paid At","تاريخ الدفع"},{"Received By","استلمها"},{"Test price (estimate)","سعر الفحص التقديري"},
            {"Billing integration is not configured.","لم يتم إعداد الربط مع الفوترة."},{"Sandbox billing - testing only","فوترة تجريبية - للاختبار فقط"},{"Select a request.","يرجى تحديد طلب."},{"Please complete radiology payment before entering results.","يرجى إكمال دفع رسوم الأشعة قبل إدخال النتائج."},{"Only ordered requests can be edited.","يمكن تعديل الطلبات المطلوبة فقط."},{"Cancel this X-Ray request?","هل تريد إلغاء طلب الأشعة؟"},{"Billed requests cannot be edited or cancelled here.","لا يمكن تعديل أو إلغاء الطلبات المفوترة من هنا."},{"No available image is attached to this request.","لا توجد صورة مرفقة متاحة لهذا الطلب."},{"Error","خطأ"},{"Confirm","تأكيد"},{"Select a patient visit and test.","يرجى اختيار زيارة المريض والفحص."},{"Findings and impression are required.","النتائج والانطباع التشخيصي مطلوبان."},{"Bill not found.","الفاتورة غير موجودة."},{"Payment exceeds balance.","تتجاوز الدفعة الرصيد المستحق."},{"Payment reference is required.","مرجع الدفع مطلوب."},{"Billing permission is required.","صلاحية الفوترة مطلوبة."},{"Request is busy.","الطلب قيد المعالجة."},{"Send request to billing first.","يرجى إرسال الطلب إلى الفوترة أولاً."},{"Enter a valid test name and price.","يرجى إدخال اسم الفحص وسعر صحيح."},{"Request not found.","لم يتم العثور على الطلب."},{"Deactivate selected test?","هل تريد إلغاء تفعيل الفحص المحدد؟"},{"Confirm payment?","هل تريد تأكيد الدفع؟"},{"Only ordered requests can be cancelled.","يمكن إلغاء الطلبات المطلوبة فقط."},{"Completed or cancelled reports cannot be overwritten.",
 "لا يمكن استبدال التقارير المكتملة أو الملغاة."},

{"Radiology Report", "تقرير الأشعة"},

{"Print Preview", "معاينة الطباعة"},

{"Department of Radiology", "قسم الأشعة"},

{"Patient Information", "معلومات المريض"},

{"Examination Details", "تفاصيل الفحص"},

{"Final Impression", "الانطباع التشخيصي النهائي"},

{"Report Status", "حالة التقرير"},

{"Final Report", "التقرير النهائي"},

{"Final Radiology Report", "تقرير الأشعة النهائي"},

{"Examination Not Completed", "لم يكتمل الفحص"},

{"Authorized Signature", "التوقيع المعتمد"},

{"Printed At", "تاريخ الطباعة"},

{"No valid printer is configured.",
 "لم يتم إعداد طابعة صالحة."},

{"Only completed examinations with findings and impression can be printed.",
 "يمكن طباعة الفحوصات المكتملة التي تحتوي على النتائج والانطباع التشخيصي فقط."}
};

        internal static string T(string s) { if (!Arabic || string.IsNullOrEmpty(s)) return s; string a; return local.TryGetValue(s, out a) ? a : TranslationClass.Translate(s, true); }
        internal static void Run(Form owner, Action action) { try { action(); } catch (Exception ex) { System.Diagnostics.Trace.TraceError(ex.ToString()); MessageBox.Show(owner, T(ex.Message), T("Error"), MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, Arabic ? MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading : (MessageBoxOptions)0); } }
        internal static bool Confirm(Form owner, string text) { return MessageBox.Show(owner, T(text), T("Confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, Arabic ? MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading : (MessageBoxOptions)0) == DialogResult.Yes; }
        internal static void Init(Form f, string title, int w, int h) { f.Text = T(title); f.StartPosition = FormStartPosition.CenterParent; f.ClientSize = new Size(w, h); f.MinimumSize = new Size(Math.Min(w, 680), Math.Min(h, 450)); f.BackColor = Page; f.Font = new Font("Segoe UI", 10); f.RightToLeft = Arabic ? RightToLeft.Yes : RightToLeft.No; f.RightToLeftLayout = Arabic; }
        internal static Label Label(string text) { return new Label { Text = T(text), Dock = DockStyle.Fill, TextAlign = Arabic ? ContentAlignment.MiddleRight : ContentAlignment.MiddleLeft, ForeColor = Ink, Font = new Font("Segoe UI", 10, FontStyle.Bold), Margin = new Padding(6) }; }
        internal static Button Button(string text, Color color) { var b = new Button { Text = T(text), BackColor = color, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Height = 42, AutoSize = true, MinimumSize = new Size(105, 42), Padding = new Padding(12, 0, 12, 0), Margin = new Padding(4), Cursor = Cursors.Hand, UseVisualStyleBackColor = false }; b.FlatAppearance.BorderSize = 0; return b; }
        internal static FlowLayoutPanel Flow() { return new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, WrapContents = true, Padding = new Padding(7), BackColor = Color.White, FlowDirection = FlowDirection.LeftToRight }; }
        internal static TableLayoutPanel Root(Form f, params int[] heights) { var r = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = heights.Length, Padding = new Padding(14), BackColor = Page }; r.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100)); foreach (int h in heights) r.RowStyles.Add(h < 0 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, h)); f.Controls.Add(r); return r; }



        internal static Control Header(string title, string subtitle)
        {
            bool isArabic = TranslationClass.IsArabic;

            var panel = new GradientPanel
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 0, 9),
                Padding = new Padding(18, 7, 18, 7),
                RightToLeft = isArabic
                    ? RightToLeft.Yes
                    : RightToLeft.No
            };

            var t = new Label
            {
                Text = T(title),
                AutoSize = false,
                Dock = DockStyle.Top,
                Height = 38,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 19, FontStyle.Bold),
                BackColor = Color.Transparent,

                RightToLeft = isArabic
                    ? RightToLeft.Yes
                    : RightToLeft.No,

                TextAlign = isArabic
                    ? ContentAlignment.MiddleCenter
                    : ContentAlignment.MiddleLeft
            };

            var s = new Label
            {
                Text = T(subtitle),
                AutoSize = false,
                Dock = DockStyle.Fill,
                ForeColor = Color.FromArgb(217, 234, 255),
                BackColor = Color.Transparent,

                RightToLeft = isArabic
                    ? RightToLeft.Yes
                    : RightToLeft.No,

                TextAlign = isArabic
                    ? ContentAlignment.MiddleCenter
                    : ContentAlignment.MiddleLeft
            };

            panel.Controls.Add(s);
            panel.Controls.Add(t);

            return panel;
        }



        internal static TableLayoutPanel Fields(int rows) { var t = new TableLayoutPanel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(14), ColumnCount = 2, RowCount = rows }; t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29)); t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 71)); for (int i = 0; i < rows; i++) t.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows)); return t; }
        internal static void Field(TableLayoutPanel t, int row, string name, Control c) { c.Dock = DockStyle.Fill; c.Margin = new Padding(5, 9, 5, 9); t.Controls.Add(Label(name), 0, row); t.Controls.Add(c, 1, row); }
        internal static ComboBox Combo() { return new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList }; }
        internal static TextBox Text(bool multiline = false) { return new TextBox { Multiline = multiline, ScrollBars = multiline ? ScrollBars.Vertical : ScrollBars.None }; }
        internal static NumericUpDown Money() { return new NumericUpDown { DecimalPlaces = 2, Maximum = 999999999999M, ThousandsSeparator = true }; }
        internal static DataGridView Grid() { var g = new BufferedGrid { Dock = DockStyle.Fill, BackgroundColor = Color.White, BorderStyle = BorderStyle.None, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AllowUserToResizeRows = false, RowHeadersVisible = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoGenerateColumns = false, EnableHeadersVisualStyles = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None, ScrollBars = ScrollBars.Both, ColumnHeadersHeight = 44, GridColor = Color.FromArgb(223, 233, 246) }; g.ColumnHeadersDefaultCellStyle.BackColor = Navy; g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White; g.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold); g.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; g.DefaultCellStyle.ForeColor = Ink; g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(201, 226, 250); g.DefaultCellStyle.SelectionForeColor = Ink; g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(241, 248, 254); g.RowTemplate.Height = 39; return g; }
        internal static void Column(DataGridView g, string key, string title, int width, string format = null) { var c = new DataGridViewTextBoxColumn { Name = key, DataPropertyName = key, HeaderText = T(title), Width = width, MinimumWidth = 60, SortMode = DataGridViewColumnSortMode.Automatic }; if (format != null) c.DefaultCellStyle.Format = format; g.Columns.Add(c); }
        internal static void ActionColumn(DataGridView g, string key, string title, int width) { g.Columns.Add(new DataGridViewButtonColumn { Name = key, HeaderText = T(title), Text = T(title), UseColumnTextForButtonValue = true, Width = width, FlatStyle = FlatStyle.Flat, SortMode = DataGridViewColumnSortMode.NotSortable }); }
        internal static DataRow Row(DataGridView g) { var view = g.CurrentRow == null ? null : g.CurrentRow.DataBoundItem as DataRowView; return view == null ? null : view.Row; }
        internal static string S(DataRow r, string key) { return r == null || !r.Table.Columns.Contains(key) ? "" : Convert.ToString(r[key]); }
        internal static int Id(DataRow r, string key) { int id; return int.TryParse(S(r, key), out id) ? id : 0; }
        internal static Image LoadImage(string path) { using (var stream = File.OpenRead(path)) using (var im = Image.FromStream(stream)) return new Bitmap(im); }
        internal static void SetImage(PictureBox box, string path) { var old = box.Image; box.Image = null; if (old != null) old.Dispose(); if (!string.IsNullOrWhiteSpace(path) && File.Exists(path)) box.Image = LoadImage(path); }
        internal static void FormatStatus(DataGridView g, DataGridViewCellFormattingEventArgs e) { if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Value == null) return; string key = g.Columns[e.ColumnIndex].Name; if (key != "Status" && key != "PaymentStatus") return; string raw = Convert.ToString(e.Value); e.Value = T(raw); e.FormattingApplied = true; e.CellStyle.ForeColor = raw == "Paid" || raw == "Completed" ? Green : raw == "Unpaid" || raw == "Cancelled" ? Color.Firebrick : raw == "Partial" || raw == "Ordered" ? Color.DarkOrange : Blue; }
        sealed class BufferedGrid : DataGridView { public BufferedGrid() { DoubleBuffered = true; } }
        sealed class GradientPanel : Panel { protected override void OnPaintBackground(PaintEventArgs e) { if (ClientRectangle.Width <= 0 || ClientRectangle.Height <= 0) return; using (var b = new LinearGradientBrush(ClientRectangle, Blue, Navy, 0f)) e.Graphics.FillRectangle(b, ClientRectangle); } }
    }
}
