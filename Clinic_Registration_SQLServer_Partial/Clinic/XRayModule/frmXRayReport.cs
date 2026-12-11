using Clinic_DataAccess;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace Clinic.Medical_Services.Radiology
{
    public partial class frmXRayReport : Form
    {
        private readonly int id;

        private DataRow reportData;

        private Button btnPrintReport;
        private Button btnPrintPreview;

        private readonly PrintDocument printDocument =
            new PrintDocument();

        private readonly List<ReportSection> sections =
            new List<ReportSection>();

        private int sectionIndex;
        private int characterIndex;

        private bool reportReady;

        private sealed class ReportSection
        {
            public string Text { get; set; }
            public bool Heading { get; set; }
        }

        public frmXRayReport(int requestId)
        {
            id = requestId;

            InitializeComponent();

            InitializeReportButtons();
            InitializePrinting();

            Shown += (s, e) =>
                XRayUi.Run(this, LoadReport);

            close.Click += (s, e) => Close();
        }

        // ==============================================
        // INITIALIZE REPORT BUTTONS
        // ==============================================

        private void InitializeReportButtons()
        {
            btnPrintPreview = XRayUi.Button(
                "Print Preview",
                XRayUi.Blue);

            btnPrintReport = XRayUi.Button(
                "Print Report",
                XRayUi.Green);

            btnPrintPreview.Enabled = false;
            btnPrintReport.Enabled = false;

            var footer = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 65,
                BackColor = Color.White,
                Padding = new Padding(10, 5, 10, 5),

                FlowDirection = XRayUi.Arabic
                    ? FlowDirection.RightToLeft
                    : FlowDirection.LeftToRight,

                WrapContents = false,
                AutoScroll = true
            };

            footer.Controls.Add(btnPrintPreview);
            footer.Controls.Add(btnPrintReport);

            Controls.Add(footer);

            footer.BringToFront();

            btnPrintPreview.Click += (s, e) =>
                XRayUi.Run(this, ShowPrintPreview);

            btnPrintReport.Click += (s, e) =>
                XRayUi.Run(this, PrintReport);
        }

        // ==============================================
        // LOAD REPORT
        // ==============================================

        private void LoadReport()
        {
            reportReady = false;

            btnPrintReport.Enabled = false;
            btnPrintPreview.Enabled = false;

            reportData = RadiologyDatabase.Request(id);

            if (reportData == null)
            {
                throw new InvalidOperationException(
                    "Request not found.");
            }

            string status = GetValue("Status");

            string findings = GetValue("Findings");

            string impression = GetValue("Impression");

            reportReady =
                status.Equals(
                    "Completed",
                    StringComparison.OrdinalIgnoreCase)
                && !string.IsNullOrWhiteSpace(findings)
                && !string.IsNullOrWhiteSpace(impression);

            string nl = Environment.NewLine;

            report.Text =
                XRayUi.T("Radiology Report")
                + nl + nl

                + XRayUi.T("Request ID")
                + ": " + id + nl

                + XRayUi.T("Visit ID")
                + ": " + GetValue("VisitID") + nl

                + XRayUi.T("Patient Name")
                + ": " + GetValue("PatientName") + nl

                + XRayUi.T("Test Name")
                + ": " + GetValue("TestName") + nl

                + XRayUi.T("Status")
                + ": " + XRayUi.T(status) + nl

                + nl

                + XRayUi.T("Clinical Notes")
                + nl
                + DisplayValue("ClinicalNotes")

                + nl + nl

                + XRayUi.T("Findings")
                + nl
                + DisplayValue("Findings")

                + nl + nl

                + XRayUi.T("Final Impression")
                + nl
                + DisplayValue("Impression")

                + nl + nl

                + XRayUi.T("Report Status")
                + ": "
                + XRayUi.T(
                    reportReady
                        ? "Final Report"
                        : "Examination Not Completed");

            report.RightToLeft = XRayUi.Arabic
                ? RightToLeft.Yes
                : RightToLeft.No;

            btnPrintPreview.Enabled = reportReady;
            btnPrintReport.Enabled = reportReady;

            XRayUi.SetImage(
                preview,
                GetValue("ImagePath"));
        }

        // ==============================================
        // DATABASE VALUE HELPERS
        // ==============================================

        private string GetValue(string column)
        {
            return XRayUi.S(reportData, column);
        }

        private string DisplayValue(string column)
        {
            string value = GetValue(column);

            return string.IsNullOrWhiteSpace(value)
                ? "—"
                : value;
        }

        private void ValidateReport()
        {
            // Reload from database before printing.
            LoadReport();

            if (!reportReady)
            {
                throw new InvalidOperationException(
                    "Only completed examinations with findings "
                    + "and impression can be printed.");
            }
        }

        // ==============================================
        // INITIALIZE PRINT DOCUMENT
        // ==============================================

        private void InitializePrinting()
        {
            printDocument.DocumentName =
                "Radiology Report - " + id;

            printDocument.DefaultPageSettings.Landscape =
                false;

            printDocument.DefaultPageSettings.Margins =
                new Margins(55, 55, 55, 55);

            printDocument.BeginPrint += (s, e) =>
            {
                sectionIndex = 0;
                characterIndex = 0;

                BuildReportSections();
            };

            printDocument.PrintPage += PrintDocumentPage;
        }

        private void ConfigurePaper()
        {
            foreach (PaperSize paper in
                printDocument.PrinterSettings.PaperSizes)
            {
                if (paper.Kind == PaperKind.A4)
                {
                    printDocument.DefaultPageSettings
                        .PaperSize = paper;

                    break;
                }
            }
        }

        // ==============================================
        // BUILD REPORT CONTENT
        // ==============================================

        private void AddHeading(string title)
        {
            sections.Add(new ReportSection
            {
                Text = XRayUi.T(title),
                Heading = true
            });
        }

        private void AddText(string text)
        {
            sections.Add(new ReportSection
            {
                Text = string.IsNullOrWhiteSpace(text)
                    ? "—"
                    : text,

                Heading = false
            });
        }

        private void AddField(string title, string value)
        {
            AddText(
                XRayUi.T(title) + ": " + value);
        }

        private void BuildReportSections()
        {
            sections.Clear();

            AddHeading("Patient Information");

            AddField(
                "Request ID",
                id.ToString());

            AddField(
                "Visit ID",
                DisplayValue("VisitID"));

            AddField(
                "Patient Name",
                DisplayValue("PatientName"));

            AddField(
                "Requested At",
                DisplayValue("RequestedAt"));

            AddHeading("Examination Details");

            AddField(
                "Test Name",
                DisplayValue("TestName"));

            AddField(
                "Status",
                XRayUi.T(GetValue("Status")));

            AddHeading("Clinical Notes");

            AddText(
                DisplayValue("ClinicalNotes"));

            AddHeading("Findings");

            AddText(
                DisplayValue("Findings"));

            AddHeading("Final Impression");

            AddText(
                DisplayValue("Impression"));

            AddHeading("Report Status");

            AddText(
                XRayUi.T("Final Report"));

            AddHeading("Authorized Signature");

            AddText(
                "________________________________");

            AddField(
                "Printed At",
                DateTime.Now.ToString(
                    "dd MMM yyyy HH:mm"));
        }

        // ==============================================
        // PRINT PREVIEW
        // ==============================================

        private void ShowPrintPreview()
        {
            ValidateReport();

            if (!printDocument.PrinterSettings.IsValid)
            {
                throw new InvalidOperationException(
                    "No valid printer is configured.");
            }

            ConfigurePaper();

            using (var dialog = new PrintPreviewDialog())
            {
                dialog.Document = printDocument;

                dialog.WindowState =
                    FormWindowState.Maximized;

                dialog.PrintPreviewControl.Zoom = 0.85;

                dialog.ShowDialog(this);
            }
        }

        // ==============================================
        // PRINT REPORT
        // ==============================================

        private void PrintReport()
        {
            ValidateReport();

            using (var dialog = new PrintDialog())
            {
                dialog.Document = printDocument;

                dialog.UseEXDialog = true;

                if (dialog.ShowDialog(this)
                    != DialogResult.OK)
                {
                    return;
                }

                ConfigurePaper();

                printDocument.Print();
            }
        }

        // ==============================================
        // DRAW PRINTABLE REPORT
        // ==============================================

        private void PrintDocumentPage(
            object sender,
            PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            Rectangle bounds = e.MarginBounds;

            float x = bounds.Left;
            float y = bounds.Top;
            float width = bounds.Width;

            float bottom = bounds.Bottom - 40;

            using (var titleFont =
                new Font(
                    "Segoe UI", 22, FontStyle.Bold))

            using (var subtitleFont =
                new Font(
                    "Segoe UI", 11, FontStyle.Regular))

            using (var headingFont =
                new Font(
                    "Segoe UI", 12, FontStyle.Bold))

            using (var bodyFont =
                new Font(
                    "Segoe UI", 11, FontStyle.Regular))

            using (var footerFont =
                new Font(
                    "Segoe UI", 9, FontStyle.Regular))

            using (var navy =
                new SolidBrush(XRayUi.Navy))

            using (var ink =
                new SolidBrush(Color.FromArgb(
                    35, 45, 60)))

            using (var gray =
                new SolidBrush(Color.DimGray))

            using (var line =
                new Pen(XRayUi.Navy, 2))

            using (var center = new StringFormat())

            using (var bodyFormat = new StringFormat())
            {
                center.Alignment =
                    StringAlignment.Center;

                bodyFormat.Alignment =
                    StringAlignment.Near;

                bodyFormat.FormatFlags =
                    StringFormatFlags.LineLimit;

                if (XRayUi.Arabic)
                {
                    bodyFormat.FormatFlags |=
                        StringFormatFlags.DirectionRightToLeft;
                }

                // ======================================
                // REPORT HEADER
                // ======================================

                g.DrawString(
                    XRayUi.T("Radiology Report"),
                    titleFont,
                    navy,
                    new RectangleF(x, y, width, 45),
                    center);

                y += 45;

                g.DrawString(
                    XRayUi.T(
                        "Department of Radiology"),
                    subtitleFont,
                    gray,
                    new RectangleF(x, y, width, 30),
                    center);

                y += 35;

                g.DrawLine(
                    line, x, y, x + width, y);

                y += 18;

                g.DrawString(
                    XRayUi.T("Request ID")
                    + ": " + id
                    + "  |  "
                    + GetValue("PatientName"),

                    bodyFont,
                    ink,

                    new RectangleF(
                        x, y, width, 40),

                    bodyFormat);

                y += 45;

                // ======================================
                // REPORT SECTIONS
                // ======================================

                while (sectionIndex < sections.Count)
                {
                    ReportSection section =
                        sections[sectionIndex];

                    Font font = section.Heading
                        ? headingFont
                        : bodyFont;

                    Brush brush = section.Heading
                        ? navy
                        : ink;

                    float remainingHeight = bottom - y;

                    if (remainingHeight < 35)
                        break;

                    if (section.Heading &&
                        remainingHeight < 65)
                    {
                        break;
                    }

                    string remainingText =
                        section.Text.Substring(
                            characterIndex);

                    int charactersFitted;
                    int linesFilled;

                    SizeF measured = g.MeasureString(
                        remainingText,
                        font,

                        new SizeF(
                            width,
                            remainingHeight),

                        bodyFormat,

                        out charactersFitted,
                        out linesFilled);

                    if (charactersFitted <= 0)
                        break;

                    string printableText =
                        remainingText.Substring(
                            0, charactersFitted);

                    g.DrawString(
                        printableText,
                        font,
                        brush,

                        new RectangleF(
                            x,
                            y,
                            width,
                            remainingHeight),

                        bodyFormat);

                    y += measured.Height + 8;

                    characterIndex += charactersFitted;

                    if (characterIndex >=
                        section.Text.Length)
                    {
                        sectionIndex++;
                        characterIndex = 0;

                        if (!section.Heading)
                            y += 8;
                    }
                    else
                    {
                        break;
                    }
                }

                // ======================================
                // REPORT FOOTER
                // ======================================

                g.DrawLine(
                    line,
                    x,
                    bounds.Bottom - 28,
                    x + width,
                    bounds.Bottom - 28);

                g.DrawString(
                    XRayUi.T("Final Radiology Report"),
                    footerFont,
                    gray,

                    new RectangleF(
                        x,
                        bounds.Bottom - 22,
                        width,
                        25),

                    center);

                e.HasMorePages =
                    sectionIndex < sections.Count;
            }
        }

        // ==============================================
        // RELEASE RESOURCES
        // ==============================================

        protected override void OnFormClosed(
            FormClosedEventArgs e)
        {
            if (preview.Image != null)
            {
                preview.Image.Dispose();
                preview.Image = null;
            }

            printDocument.Dispose();

            base.OnFormClosed(e);
        }
    }
}