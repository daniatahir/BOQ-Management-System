using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.CompilerServices.RuntimeHelpers;


using System.Diagnostics;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using IContainer = QuestPDF.Infrastructure.IContainer;
using iTextSharp.text.pdf;
using System.Reflection;
using DocumentFormat.OpenXml.Office.Word;

namespace BOQ
{
    public partial class generatebill : Form
    {
        private int _projectID;
        private int _billID;
        private bool _isEditMode;
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;
        int currentProjectID;
        public generatebill(int projectID)
        {
            InitializeComponent();
            numericUpDownQuantity.Maximum = 1000000;   // allow large quantities
            numericUpDownQuantity.DecimalPlaces = 2;   // optional
            numericUpDownQuantity.Increment = 1;
            currentProjectID = projectID;
            lblCode.Visible = false;
            lblDescription.Visible = false;
            lblSection.Visible = false;
            lblCategory.Visible = false;
            lblQuantity.Visible = false;
            lblRate.Visible = false;
            lblProjectName.Visible = false;
            lblEnterQuantity.Visible = false;
            numericUpDownQuantity.Visible = false;
            btnAdd.Visible = false;
            dataGridViewBillItems.Visible = false;
            btnGenrateBill.Visible = false;
            DataTable billItemsTable = new DataTable();
            billItemsTable.Columns.Add("Code");
            billItemsTable.Columns.Add("Description");
            billItemsTable.Columns.Add("Quantity", typeof(decimal));
            billItemsTable.Columns.Add("Rate", typeof(float));
            billItemsTable.Columns.Add("Amount", typeof(decimal));
            dataGridViewBillItems.DataSource = billItemsTable;
            _isEditMode = false;
        }
        public generatebill(int projectID, string code, string quantity, string rate, string description, int billID)
        {
            InitializeComponent();
            _projectID = projectID;
            _billID = billID;
            _isEditMode = true;

            // Pre-fill form fields
            txtCodeSearch.Text = code;
            lblCode.Text = code;
            lblQuantity.Text = quantity;
            lblRate.Text = rate;
            lblDescription.Text = description;
        }
        private void generatebill_Load(object sender, EventArgs e)
        {
            LoadSections();
        }
        private static Random rnd = new Random();
        private HashSet<int> generatedIds = new HashSet<int>();

        private int GenerateUniqueBillID()
        {
            int billId;
            bool exists;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                do
                {
                    billId = rnd.Next(100000, 9999999);

                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM bill WHERE billid = @billid", conn))
                    {
                        cmd.Parameters.AddWithValue("@billid", billId);
                        exists = (int)cmd.ExecuteScalar() > 0;
                    }

                } while (exists);
            }

            return billId;
        }



        private void button1_Click(object sender, EventArgs e)
        {
            string input = txtCodeSearch.Text.Trim();
            int selectedSectionId = Convert.ToInt32(dropdownSection.SelectedValue);

            if (string.IsNullOrEmpty(input))
            {
                MessageBox.Show("Please enter a search term.");
                return;
            }

            if (selectedSectionId == 0)
            {
                MessageBox.Show("Please select a Section.");
                return;
            }

            string query = @"
                    SELECT b.boqid, b.code, ub.updated_description, s.sectionName, c.categoryName, ub.updated_quantity, ub.updated_rate, p.projectname
                    FROM boq b
                    INNER JOIN section s ON b.sectionID = s.sectionID
                    INNER JOIN category c ON b.categoryID = c.categoryID
                    INNER JOIN project p ON b.projectid = p.projectid
                    INNER JOIN updated_boq ub ON b.boqid = ub.boqid
                    WHERE b.sectionID = @sectionId AND ";

            if (rbSearchbycode.Checked)
            {
                query += "b.code = @input";
            }
            else if (rbSearchbyDescription.Checked)
            {
                query += "ub.updated_description LIKE '%' + @input + '%'";
            }

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@sectionId", selectedSectionId);
                cmd.Parameters.AddWithValue("@input", input);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Capture BOQID for later use in updates
                        int currentBoqId = Convert.ToInt32(reader["boqid"]);

                        // Populate Labels
                        lblCode.Text = reader["code"].ToString();
                        lblDescription.Text = reader["updated_description"].ToString();
                        lblSection.Text = reader["sectionName"].ToString();
                        lblCategory.Text = reader["categoryName"].ToString();
                        lblQuantity.Text = reader["updated_quantity"].ToString();
                        lblRate.Text = reader["updated_rate"].ToString();
                        lblProjectName.Text = reader["projectname"].ToString();

                        // Make Controls Visible
                        MakeControlsVisible();
                    }
                    else
                    {
                        MessageBox.Show("No item found in the selected section.");
                    }
                }
            }
        }

        private void MakeControlsVisible()
        {
            lblCode.Visible = true;
            lblDescription.Visible = true;
            lblSection.Visible = true;
            lblCategory.Visible = true;
            lblQuantity.Visible = true;
            lblRate.Visible = true;
            lblProjectName.Visible = true;
            lblEnterQuantity.Visible = true;
            numericUpDownQuantity.Visible = true;
            btnAdd.Visible = true;
            dataGridViewBillItems.Visible = true;
            btnGenrateBill.Visible = true;
            txtBillID.Visible = true;
            lblBillID.Visible = true;
            lblunique.Visible = true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            float enteredQty = float.Parse(numericUpDownQuantity.Text);
            float availableQty = float.Parse(lblQuantity.Text);
            float rate = float.Parse(lblRate.Text);
            float amount = enteredQty * rate;

            if (enteredQty > availableQty)
            {
                DialogResult result = MessageBox.Show("Entered quantity exceeds available quantity. Do you want to continue?", "Warning", MessageBoxButtons.YesNo);
                if (result == DialogResult.No)
                {
                    return;
                }
                else
                {
                    // Show negative quantity
                    float overConsumedQty = availableQty - enteredQty;
                    lblQuantity.Text = overConsumedQty.ToString();
                }
            }
            else
            {
                lblQuantity.Text = (availableQty - enteredQty).ToString();
            }

            // Add to DataGridView
            DataTable dt = (DataTable)dataGridViewBillItems.DataSource;
            dt.Rows.Add(lblCode.Text, lblDescription.Text, enteredQty, rate, amount);

        }
        private void LoadSections()
        {
            string query = "SELECT sectionID, sectionName FROM section WHERE IsActive = 1";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Add default selection at top
                DataRow dr = dt.NewRow();
                dr["SectionID"] = 0;
                dr["SectionName"] = "-- Select Section --";
                dt.Rows.InsertAt(dr, 0);

                dropdownSection.DisplayMember = "SectionName";
                dropdownSection.ValueMember = "SectionID";
                dropdownSection.DataSource = dt;
            }

        }

        private (string contractorName, string contact, string email, string projectName, string projectLocation) GetContractorAndProjectInfo(int projectId)
        {
            string contractorName = "", contact = "", email = "", projectName = "", location = "";

            string query = @"
                    SELECT c.contractorname, c.contact, c.email, p.projectname, p.location
                    FROM contractors c
                    INNER JOIN project p ON c.projectid = p.projectid
                    WHERE p.projectid = @projId";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@projId", projectId);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        contractorName = reader["contractorname"].ToString();
                        contact = reader["contact"].ToString();
                        email = reader["email"].ToString();
                        projectName = reader["projectname"].ToString();
                        location = reader["location"].ToString();
                    }
                }
            }

            return (contractorName, contact, email, projectName, location);
        }

        public static class PDFHelper
        {
            public static void GenerateProfessionalInvoicePDF(int billId, string contractorName, string contact, string email, string projectName, string projectLocation, DataTable billItems,string generatedby)
            {
                //var filePath = $@"F:\BOQ PROJECT\Bills\Invoice_{billId}.pdf";
                //Directory.CreateDirectory(Path.GetDirectoryName(filePath));
              /*  string billsFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                    "BOQ Project",
                    "Bills"
                );
                Directory.CreateDirectory(billsFolder);
              */

                string billsFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "BOQ Project", "Bills");
                Directory.CreateDirectory(billsFolder);
                string filePath = Path.Combine(billsFolder, $"Invoice_{billId}.pdf");

                Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(20);
                        page.DefaultTextStyle(x => x.FontSize(10));
                        page.Content().PaddingVertical(10).Column(contentCol =>
                        {
                            var assembly = Assembly.GetExecutingAssembly();
                            using (Stream stream = assembly.GetManifestResourceStream("BOQ.logo.png"))  // Namespace.filename
                            {
                                if (stream != null)
                                {
                                    contentCol.Item().Height(50).Image(stream);
                                }
                                else
                                {
                                    contentCol.Item().Height(50).Text("LOGO").Bold(); // fallback
                                }
                            }
                            // Title
                            contentCol.Item().AlignCenter().Text($"INVOICE / BILL\n\n\n").Bold().FontSize(20).FontColor(Colors.Black);

                            // Bill Number and Date
                            contentCol.Item().Row(row =>
                            {
                                row.RelativeItem().Text($"Bill No: {billId}").Bold();
                                row.RelativeItem().AlignRight().Text($"Date: {DateTime.Now:dd-MM-yyyy}");
                            });

                            // Project & Contractor Info Box
                            contentCol.Item().PaddingVertical(10).Border(1).Padding(10).Column(col =>
                            {
                                col.Item().Text($"Project Name: {projectName}");
                                col.Item().Text($"Location: {projectLocation}");
                                col.Item().Text($"Contractor: {contractorName}");
                                col.Item().Text($"Contact: {contact}");
                                col.Item().Text($"Email: {email}");
                            });

                            // BOQ Items Table
                            contentCol.Item().PaddingVertical(10).Element(BuildProfessionalTable(billItems));

                            // Total Amount
                            decimal totalAmount = Convert.ToDecimal(billItems.Compute("SUM(Amount)", ""));
                            contentCol.Item().AlignRight().Text($"Total Amount: {totalAmount} PKR").Bold().FontSize(14);
                            contentCol.Item().PaddingTop(10).Text($"Generated By: {generatedby}")
                   .Italic().FontSize(10).FontColor(Colors.Grey.Darken2);
                            // Signature Section
                            contentCol.Item().PaddingVertical(20).Row(row =>
                            {
                                row.RelativeItem().AlignLeft().Text("Prepared By: ______________");
                                row.RelativeItem().AlignRight().Text("Approved By: ______________");
                            });
                        });

                        // Footer Note
                        page.Footer().AlignCenter().Text("Approved by Quantity Surveyor EA Consulting Private Limited.");
                    });
                }).GeneratePdf(filePath);

                System.Diagnostics.Process.Start("explorer.exe", filePath);
            }
        }

        private static Action<IContainer> BuildProfessionalTable(DataTable billItems)
        {
            return container =>
            {
                container.Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(1); // Code
                        columns.RelativeColumn(3); // Description
                        columns.RelativeColumn(1); // Quantity
                        columns.RelativeColumn(1); // Rate
                        columns.RelativeColumn(1); // Amount
                    });

                    // Table Header
                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("Code").Bold();
                        header.Cell().Element(CellStyle).Text("Description").Bold();
                        header.Cell().Element(CellStyle).Text("Quantity").Bold();
                        header.Cell().Element(CellStyle).Text("Rate").Bold();
                        header.Cell().Element(CellStyle).Text("Amount").Bold();
                    });

                    // Table Rows
                    foreach (DataRow dr in billItems.Rows)
                    {
                        table.Cell().Element(CellStyle).Text(dr["Code"].ToString());
                        table.Cell().Element(CellStyle).Text(dr["Description"].ToString());
                        table.Cell().Element(CellStyle).Text(dr["Quantity"].ToString());
                        table.Cell().Element(CellStyle).Text(dr["Rate"].ToString());
                        table.Cell().Element(CellStyle).Text(dr["Amount"].ToString());
                    }
                });
            };
        }

        private static IContainer CellStyle(IContainer container)
        {
            return container.Border(1).Padding(5).AlignMiddle().AlignCenter();
        }
        


        private void btnGenrateBill_Click(object sender, EventArgs e)
        {

           // int basebillId = GenerateUniqueBillID(); // Same ID for all items in this bill
            int counter = 1;
            int basebillId = int.Parse(txtBillID.Text);
            // ✅ Step 1: BillID Validation
            if (string.IsNullOrWhiteSpace(txtBillID.Text))
            {
                MessageBox.Show("Bill ID cannot be empty. Please enter a valid Bill ID.");
                return;
            }

            if (!int.TryParse(txtBillID.Text, out  basebillId))
            {
                MessageBox.Show("Invalid Bill ID. Please enter numbers only.");
                return;
            }
                string generatedBy = SessionManager.CurrentUserName;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlCommand cmdOn = new SqlCommand("SET IDENTITY_INSERT bill ON", conn))
                {
                    cmdOn.ExecuteNonQuery();
                }
                    string checkkQuery = "SELECT COUNT(*) FROM bill WHERE billid / 1000 = @billid";
                    using (SqlCommand cmdCheck = new SqlCommand(checkkQuery, conn))
                    {
                        cmdCheck.Parameters.AddWithValue("@billid", basebillId);
                        int exists = (int)cmdCheck.ExecuteScalar();

                        if (exists > 0)
                        {
                            MessageBox.Show($"Bill ID {basebillId} already exists. Please enter a unique Bill ID.");
                            return; // stop here
                        }
                    }
                    foreach (DataGridViewRow row in dataGridViewBillItems.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                        int rowBillId = basebillId * 1000 + counter;
                        counter++;

                            string code = row.Cells[0].Value.ToString();
                        string fullDescription = row.Cells[1].Value.ToString();
                        float quantity = float.Parse(row.Cells[2].Value.ToString());
                            float rate = float.Parse(row.Cells[3].Value.ToString());
                            float amount = float.Parse(row.Cells[4].Value.ToString());

                        // Insert into bill table with billId
                        string insertBill = @"
                            INSERT INTO bill (billid, code, section, description, date, time, quantity, rate, amount, projectid)
                            VALUES (@billid, @code, @section, @description, GETDATE(), CONVERT(VARCHAR, GETDATE(), 108),
                                    @quantity, @rate, @amount, @projectid)";

                        string shortDescription;

                        if (fullDescription.Length > 500)   // database ki limit
                        {
                            shortDescription = fullDescription.Substring(0, 497) + "...";
                        }
                        else
                        {
                            shortDescription = fullDescription;
                        }

                        // Use this shortDescription when inserting into bill table

                        using (SqlCommand cmd = new SqlCommand(insertBill, conn))
                            {
                                cmd.Parameters.AddWithValue("@billid", rowBillId);
                                cmd.Parameters.AddWithValue("@code", code);
                                cmd.Parameters.AddWithValue("@section", lblSection.Text);
                                cmd.Parameters.AddWithValue("@description", shortDescription);
                                cmd.Parameters.AddWithValue("@quantity", quantity);
                                cmd.Parameters.AddWithValue("@rate", rate);
                                cmd.Parameters.AddWithValue("@amount", amount);
                                cmd.Parameters.AddWithValue("@projectid", currentProjectID);
                                cmd.ExecuteNonQuery();
                            }

                        // Update quantity in updated_boq
                        string updateQty = @"
                        UPDATE ub
                        SET ub.updated_quantity = ub.updated_quantity - @qty
                        FROM updated_boq ub
                        INNER JOIN boq b ON ub.boqid = b.boqid
                        WHERE b.code = @code AND b.projectid = @projectid";


                        using (SqlCommand cmdUpdate = new SqlCommand(updateQty, conn))
                            {
                                cmdUpdate.Parameters.AddWithValue("@qty", quantity);
                                cmdUpdate.Parameters.AddWithValue("@code", code);
                                cmdUpdate.Parameters.AddWithValue("@projectid", currentProjectID);
                                cmdUpdate.ExecuteNonQuery();
                            }
                        }
                    }
                using (SqlCommand cmdOff = new SqlCommand("SET IDENTITY_INSERT bill OFF", conn))
                {
                    cmdOff.ExecuteNonQuery();
                }
                var contractorProjectInfo = GetContractorAndProjectInfo(currentProjectID);
                    DataTable billItems = (DataTable)dataGridViewBillItems.DataSource;
                    PDFHelper.GenerateProfessionalInvoicePDF(
                        basebillId,
                        contractorProjectInfo.contractorName,
                        contractorProjectInfo.contact,
                        contractorProjectInfo.email,
                        contractorProjectInfo.projectName,
                        contractorProjectInfo.projectLocation,
                        billItems, SessionManager.CurrentUserName
                    );

                    MessageBox.Show("Bill Generated Successfully.");
                    dataGridViewBillItems.DataSource = null;
                
            }
        }

        private void dataGridViewBillItems_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}