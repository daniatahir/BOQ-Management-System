using QuestPDF.Infrastructure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using QuestPDF.Fluent;
using QuestPDF.Helpers;

namespace BOQ
{
    public partial class ProjectSummaryForm : Form
    {
        public ProjectSummaryForm()
        {
            InitializeComponent();
        }
        private readonly int _projectId;
        private readonly ProjectSummaryService _svc;

        public ProjectSummaryForm(int projectId)
        {
            InitializeComponent();
            _projectId = projectId;
            _svc = new ProjectSummaryService(ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString);
        }

       
        private void ProjectSummaryForm_Load(object sender, EventArgs e)
        {
            rtbSummary.Text = _svc.BuildSummary(_projectId);
        }

        private void btnRefresh_Click_1(object sender, EventArgs e)
        {
            rtbSummary.Text = _svc.BuildSummary(_projectId);
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            var text = rtbSummary.Text;
            if (string.IsNullOrWhiteSpace(text))
            {
                MessageBox.Show("Please refresh to generate summary first.");
                return;
            }

            string billsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "BOQ Project", "Reports");
            Directory.CreateDirectory(billsFolder);
            string file = Path.Combine(billsFolder, $"Report Project_{_projectId}.pdf");
            Directory.CreateDirectory(Path.GetDirectoryName(file));

            QuestPDF.Settings.License = LicenseType.Community;

            Document.Create(c =>
            {
                c.Page(p =>
                {
                    p.Size(PageSizes.A4);
                    p.Margin(20);
                    p.Content().Text(text).FontSize(11);
                    p.Header().AlignCenter().Text("PROJECT REPORT\n\n");
                    p.Footer().AlignCenter().Text("Construction Billing & BOQ Compliance System — AI Generated Report");
                });
            }).GeneratePdf(file);

            System.Diagnostics.Process.Start("explorer.exe", file);
        }

        private void btnnRefresh_Click(object sender, EventArgs e)
        {
            rtbSummary.Text = _svc.BuildSummary(_projectId);
        }
    }
}
