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

namespace BOQ
{
    public partial class FinancialProgress : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;

        public FinancialProgress()
        {
            InitializeComponent();
        }

        private void FinancialProgress_Load(object sender, EventArgs e)
        {
            LoadFinancialSummary();
        }
        private void LoadFinancialSummary()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string sql = @"
                SELECT 
                    p.projectid,
                    p.projectname,                   
                    c.contractorName,
                    p.projectcost,
                    ISNULL(SUM(b.amount), 0) AS WorkDone,
                    (p.projectcost - ISNULL(SUM(b.amount), 0)) AS Remaining,
                    CASE 
                        WHEN p.projectcost = 0 THEN 0
                        ELSE (ISNULL(SUM(b.amount), 0) / p.projectcost) * 100
                    END AS ProgressPct
                FROM project p
                LEFT JOIN bill b ON p.projectid = b.projectid
                LEFT JOIN contractors c ON p.projectid = c.projectid   -- ✅ add contractor
                GROUP BY p.projectid, p.projectname, p.projectcost, c.contractorName
            ";


                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                foreach (DataRow r in dt.Rows)
                {
                    r["ProgressPct"] = Math.Round(Convert.ToDecimal(r["ProgressPct"]), 3);
                }
                // Show table
                dataGridViewSummary.DataSource = dt;

                // Add S.No dynamically
                for (int i = 0; i < dataGridViewSummary.Rows.Count; i++)
                {
                    dataGridViewSummary.Rows[i].HeaderCell.Value = (i + 1).ToString();
                }
                dataGridViewSummary.Columns["projectid"].HeaderText = "Sno";
                dataGridViewSummary.Columns["projectname"].HeaderText = "Project Name";
                dataGridViewSummary.Columns["contractorName"].HeaderText = "Contractor";
                dataGridViewSummary.Columns["projectcost"].HeaderText = "Total Cost";
                dataGridViewSummary.Columns["WorkDone"].HeaderText = "Work Done";
                dataGridViewSummary.Columns["Remaining"].HeaderText = "Remaining";
                dataGridViewSummary.Columns["ProgressPct"].HeaderText = "Progress %";



            }
            if (!dataGridViewSummary.Columns.Contains("ShowBtn"))
            {
                DataGridViewButtonColumn btnCol = new DataGridViewButtonColumn();
                btnCol.HeaderText = "Action";
                btnCol.Name = "ShowBtn";
                btnCol.Text = "Show";
                btnCol.UseColumnTextForButtonValue = true;
                dataGridViewSummary.Columns.Add(btnCol);
            }

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridViewSummary.Rows.Count == 0)
                {
                    MessageBox.Show("No data to print.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Choose file location
                SaveFileDialog saveDialog = new SaveFileDialog();
                saveDialog.Filter = "PDF files (*.pdf)|*.pdf";
                saveDialog.FileName = "FinancialProgress_" + DateTime.Now.ToString("yyyyMMdd_HHmm") + ".pdf";

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = saveDialog.FileName;

                    var doc = Document.Create(container =>
                    {
                        container.Page(page =>
                        {
                            page.Size(PageSizes.A4);
                            page.Margin(40);
                            page.DefaultTextStyle(x => x.FontSize(10));

                            page.Header()
                                .Text("LASBELA UNIVERSITY OF AGRICULTURE, WATER AND MARINE SCIENCE,UTHAL,BALOCHISTAN\t\t\t\t\t\t\t\r\nSUMMARY FOR FINANCIAL  STATUS\t\t\t\t\t\t\t\r\n\n\n\n")
                                .SemiBold().FontSize(16).AlignCenter();

                            page.Content().Column(col =>
                            {
                                col.Item().Text("Generated On: " + DateTime.Now.ToString("dd-MMM-yyyy hh:mm tt\n\n\n"))
                                           .FontSize(10).AlignRight();

                                // Table
                                col.Item().Table(table =>
                                {
                                    // Define columns (equal to DataGridView columns count)
                                    table.ColumnsDefinition(columns =>
                                    {
                                        for (int i = 0; i < dataGridViewSummary.Columns.Count; i++)
                                            columns.RelativeColumn();
                                    });

                                    // Add Header Row
                                    table.Header(header =>
                                    {
                                        foreach (DataGridViewColumn column in dataGridViewSummary.Columns)
                                        {
                                            header.Cell().Element(CellStyle)
                                                  .Text(column.HeaderText).SemiBold();
                                        }
                                    });

                                    // Add Data Rows
                                    int sno = 1;
                                    foreach (DataGridViewRow row in dataGridViewSummary.Rows)
                                    {
                                        if (!row.IsNewRow)
                                        {
                                            table.Cell().Element(CellStyle).Text(sno.ToString());  // ✅ S.No
                                            table.Cell().Element(CellStyle).Text(row.Cells["projectname"].Value?.ToString() ?? "");
                                            table.Cell().Element(CellStyle).Text(row.Cells["contractorName"].Value?.ToString() ?? "");  // ✅ Contractor
                                            table.Cell().Element(CellStyle).Text(row.Cells["projectcost"].Value?.ToString() ?? "");
                                            table.Cell().Element(CellStyle).Text(row.Cells["WorkDone"].Value?.ToString() ?? "");
                                            table.Cell().Element(CellStyle).Text(row.Cells["Remaining"].Value?.ToString() ?? "");
                                            table.Cell().Element(CellStyle).Text(row.Cells["ProgressPct"].Value?.ToString() + " %");
                                            sno++;
                                        }
                                    }


                                    // Cell styling method
                                    static QuestPDF.Infrastructure.IContainer CellStyle(QuestPDF.Infrastructure.IContainer container) =>
                                        container.Padding(4)
                                                 .BorderBottom(1)
                                                 .BorderColor(Colors.Grey.Lighten2);
                                });

                            });

                            page.Footer()
                                .AlignCenter()
                                .Text("Generated by BOQ Management System")
                                .FontSize(10).Italic();
                        });
                    });

                    // Save PDF
                    doc.GeneratePdf(filePath);

                    MessageBox.Show("PDF saved successfully at: " + filePath, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error generating PDF: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dataGridViewSummary_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dataGridViewSummary.Columns["ShowBtn"].Index)
            {
                // Get projectId from selected row
                int projectId = Convert.ToInt32(((DataRowView)dataGridViewSummary.Rows[e.RowIndex].DataBoundItem)["projectid"]);
                string projectName = dataGridViewSummary.Rows[e.RowIndex].Cells["projectname"].Value.ToString();

                var frm = new SectionWiseProgress(projectId, projectName);
                frm.ShowDialog();
            }
        }
    }
}
