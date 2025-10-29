using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.IO;
using System.Diagnostics;

namespace BOQ
{
    public partial class SectionWiseProgress : Form
    {
        private int projectId;
        private string projectName;

        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;

        public SectionWiseProgress()
        {
            InitializeComponent();
        }
        public SectionWiseProgress(int projId,string projName)
        {
            InitializeComponent();
            this.projectId = projId;
            this.projectName = projName;
        }
        private void SectionWiseProgress_Load(object sender, EventArgs e)
        {
            LoadSectionWiseData(projectId);
        }
        private void LoadSectionWiseData(int projectId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"
                        ;WITH SectionCost AS (
                        SELECT s.sectionName,
                               SUM(CAST(u.updated_quantity AS DECIMAL(18,2)) * CAST(u.updated_rate AS DECIMAL(18,2))) AS SectionTotal
                        FROM updated_boq u
                        JOIN boq bq ON u.boqid = bq.boqid
                        JOIN section s ON bq.sectionID = s.sectionID
                        WHERE bq.projectid = @pid
                        GROUP BY s.sectionName
                    ),
                    SectionWork AS (
                        SELECT s.sectionName,
                               SUM(b.amount) AS WorkDone
                        FROM bill b
                        JOIN boq bq ON b.code = bq.code AND b.projectid = bq.projectid
                        JOIN section s ON bq.sectionID = s.sectionID
                        WHERE b.projectid = @pid
                        GROUP BY s.sectionName
                    )
                    SELECT 
                        sc.sectionName,
                        sc.SectionTotal,
                        ISNULL(sw.WorkDone, 0) AS WorkDone,
                        sc.SectionTotal - ISNULL(sw.WorkDone, 0) AS Remaining,
                        CASE WHEN sc.SectionTotal = 0 THEN 0
                             ELSE (ISNULL(sw.WorkDone, 0) / sc.SectionTotal) * 100 END AS ProgressPct
                    FROM SectionCost sc
                    LEFT JOIN SectionWork sw ON sc.sectionName = sw.sectionName
                    ORDER BY sc.sectionName;
                                ";

                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@pid", projectId);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewSummary.DataSource = dt;

                // Column headers
                dataGridViewSummary.Columns["sectionName"].HeaderText = "Section";
                dataGridViewSummary.Columns["WorkDone"].HeaderText = "Work Done";
                dataGridViewSummary.Columns["SectionTotal"].HeaderText = "Total Cost";
                dataGridViewSummary.Columns["Remaining"].HeaderText = "Remaining";
                dataGridViewSummary.Columns["ProgressPct"].HeaderText = "Progress %";
            }
        }


        private void btnPrint_Click(object sender, EventArgs e)
        {
            var grid = dataGridViewSummary;

            if (grid == null || grid.Columns.Count == 0 || grid.Rows.Count == 0)
            {
                MessageBox.Show("No data available to print.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PDF files (*.pdf)|*.pdf";
                sfd.FileName = $"SectionProgress_Project_{projectId}_{DateTime.Now:yyyyMMdd_HHmm}.pdf";

                if (sfd.ShowDialog() != DialogResult.OK) return;
                string filePath = sfd.FileName;

                try
                {
                    var doc = Document.Create(container =>
                    {
                        container.Page(page =>
                        {
                            page.Size(PageSizes.A4);
                            page.Margin(30);
                            page.DefaultTextStyle(x => x.FontSize(10));

                            // Header (title)
                            page.Header()
                                .PaddingBottom(5)
                                .Column(col =>
                                {
                                    col.Item().Text("LASBELA UNIVERSITY OF AGRICULTURE, WATER AND MARINE SCIENCE, UTHAL, BALOCHISTAN\n")
                                        .FontSize(12).Bold().AlignCenter();
                                    col.Item().Text("Section-wise Financial Progress\n\n")
                                        .FontSize(14).Bold().AlignCenter();
                                    col.Item().AlignCenter().Text($"Project: {projectName}\n\n")
                                   .FontSize(11).Italic().FontColor(QuestPDF.Helpers.Colors.Blue.Medium);
                                });

                            // Content (date + table)
                            page.Content().PaddingVertical(5).Column(content =>
                            {
                                content.Item().Text($"Generated: {DateTime.Now:dd-MMM-yyyy HH:mm}\n").AlignRight().FontSize(9);

                                content.Item().Element(containerTable =>
                                {
                                    containerTable.Table(table =>
                                    {
                                        // 1) Columns definition (one RelativeColumn per DataGridView column)
                                        table.ColumnsDefinition(columns =>
                                        {
                                            foreach (DataGridViewColumn col in grid.Columns)
                                            {
                                                columns.RelativeColumn();
                                            }
                                        });

                                        // 2) Header row
                                        table.Header(header =>
                                        {
                                            foreach (DataGridViewColumn col in grid.Columns)
                                            {
                                                header.Cell().Element(CellStyle).Text(col.HeaderText).Bold();
                                            }
                                        });

                                        // 3) Data rows - use table.Cell() here (NOT header.Cell())
                                        foreach (DataGridViewRow row in grid.Rows)
                                        {
                                            if (row.IsNewRow) continue;

                                            foreach (DataGridViewCell cell in row.Cells)
                                            {
                                                // format numbers nicely if you want:
                                                string text = cell.Value == null ? "" : cell.Value.ToString();
                                                table.Cell().Element(CellStyle).Text(text);
                                            }
                                        }
                                    });
                                });
                            });

                            // Footer
                            page.Footer().AlignCenter().Text("Generated by BOQ Management System").FontSize(9);
                        });
                    });

                    doc.GeneratePdf(filePath);

                    // Open folder / file
                    Process.Start("explorer.exe", $"/select,\"{filePath}\"");
                    MessageBox.Show("PDF saved: " + filePath, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error generating PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }

            // local helper for styling cells
            static QuestPDF.Infrastructure.IContainer CellStyle(QuestPDF.Infrastructure.IContainer container)
            {
                return container.Padding(4).BorderBottom(1).BorderColor(QuestPDF.Helpers.Colors.Grey.Lighten2);
            }
        }
        }
}
