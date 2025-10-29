using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BOQ.generatebill;
using static System.Runtime.CompilerServices.RuntimeHelpers;
using System.Diagnostics;
using System.IO;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using IContainer = QuestPDF.Infrastructure.IContainer;
using iTextSharp.text.pdf;
using static BOQ.Login;

namespace BOQ
{
    public partial class bills : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;
        int currentProjectID;
        public bills(int projectID)
        {
            InitializeComponent();
            currentProjectID = projectID;
        }
        private DataTable billsDataTable;
        

        private static IContainer CellStyle(IContainer container)
        {
            return container.Border(1).Padding(5).AlignMiddle().AlignCenter();
        }
        

        private void dataGridViewbills_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // header

            // We bound one row per BILL (grouped). So grab the billid from this row:
            //int billId = Convert.ToInt32(dataGridViewbills.Rows[e.RowIndex].Cells["BillNo"].Value);
            object cellValue = dataGridViewbills.Rows[e.RowIndex].Cells["BillNo"].Value;
            if (cellValue == null || cellValue == DBNull.Value)
            {
                MessageBox.Show("Bill number not found for this row.");
                return;
            }
            int billId = Convert.ToInt32(cellValue);

            // Get the bound DataRow for convenience (it contains contractor/project info
            // because LoadBills() selects those columns).
            DataRowView drv = dataGridViewbills.Rows[e.RowIndex].DataBoundItem as DataRowView;
            if (drv == null) return;
            DataRow row = drv.Row;

            // WHICH BUTTON?
            if (e.ColumnIndex == dataGridViewbills.Columns["GeneratePDF"].Index)
            {
                // Build a DataTable of all line items for this bill, then generate a multi-item PDF
                DataTable billItems = GetBillItemsDataTable(billId);
                var contractorProjectInfo = GetContractorAndProjectInfo(currentProjectID);

                // Uses the PDF helper you already have in generatebill.cs
                generatebill.PDFHelper.GenerateProfessionalInvoicePDF(
                    billId,
                    contractorProjectInfo.contractorName,
                        contractorProjectInfo.contact,
                        contractorProjectInfo.email,
                        contractorProjectInfo.projectName,
                        contractorProjectInfo.projectLocation,
                    billItems, SessionManager.CurrentUserName
                );
            }
            else if (e.ColumnIndex == dataGridViewbills.Columns["btnReverse"].Index)
            {
                // Reverse ENTIRE bill (all items) and delete it
                ReverseBill(billId);
                LoadBills();
            }
            else if (e.ColumnIndex == dataGridViewbills.Columns["btnEdit"].Index)
            {
                // A simple edit flow: reverse whole bill, then open Generate Bill blank
                // (you can re-add items and re-generate).
                ReverseBill(billId);
                var gb = new generatebill(currentProjectID);   // open empty form
                gb.ShowDialog();
                LoadBills();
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
        private DataTable GetBillItemsDataTable(int billId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlDataAdapter da = new SqlDataAdapter(@"
        SELECT 
            code      AS [Code],
            description AS [Description],
            CAST(quantity AS float) AS [Quantity],
            CAST(rate     AS float) AS [Rate],
            CAST(amount   AS decimal(18,2)) AS [Amount]
        FROM bill
        WHERE (billid / 1000) = @BillID AND projectid = @ProjectID
        ORDER BY code;", conn))
            {
                da.SelectCommand.Parameters.AddWithValue("@BillID", billId);
                da.SelectCommand.Parameters.AddWithValue("@ProjectID", currentProjectID);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
        private void ReverseBill(int billId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // Get all bill items for the billId
                    string getBillItems = "SELECT code, quantity FROM bill WHERE (billid / 1000) = @BillID AND projectid = @ProjectID";
                    List<(string code, float qty)> items = new List<(string, float)>();

                    using (SqlCommand cmd = new SqlCommand(getBillItems, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@BillID", billId);
                        cmd.Parameters.AddWithValue("@ProjectID", currentProjectID);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                items.Add((reader["code"].ToString(), Convert.ToSingle(reader["quantity"])));
                            }
                        }
                    }

                    // Reverse quantities in updated_boq
                    foreach (var item in items)
                    {
                        string updateQtyQuery = @"
                        UPDATE ub
                        SET ub.updated_quantity = ub.updated_quantity + @ReversedQty
                        FROM updated_boq ub
                        INNER JOIN boq b ON ub.boqid = b.boqid
                        WHERE b.code = @Code AND b.projectid = @ProjectID";

                        using (SqlCommand cmd = new SqlCommand(updateQtyQuery, conn, tran))
                        {
                            cmd.Parameters.AddWithValue("@ReversedQty", item.qty);
                            cmd.Parameters.AddWithValue("@Code", item.code);
                            cmd.Parameters.AddWithValue("@ProjectID", currentProjectID);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    // Delete all rows for this billId
                    string deleteBillQuery = "DELETE FROM bill WHERE (billid / 1000) = @BillID";
                    using (SqlCommand cmd = new SqlCommand(deleteBillQuery, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@BillID", billId);
                        cmd.ExecuteNonQuery();
                    }

                    tran.Commit();
                }
                catch
                {
                    tran.Rollback();
                    MessageBox.Show("Error reversing bill.");
                }
            }
        }

        private void LoadBills()
        {
            string query = @"
        SELECT 
            (b.billid / 1000) AS BillNo,
            p.projectname,
            p.location,
            c.contractorname,
            c.contact,
            c.email,
            CONVERT(date, MIN(b.date))  AS billdate,     
            SUM(b.amount)               AS totalamount,   
            COUNT(*)                    AS itemscount     
            FROM bill b
            INNER JOIN project     p ON b.projectid = p.projectid
            INNER JOIN contractors c ON c.projectid = p.projectid
            WHERE b.projectid = @ProjectID
            GROUP BY 
                (b.billid / 1000), p.projectname, p.location, 
                c.contractorname, c.contact, c.email
            ORDER BY BillNo DESC;";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                da.SelectCommand.Parameters.AddWithValue("@ProjectID", currentProjectID);

                billsDataTable = new DataTable();
                da.Fill(billsDataTable);

                // Bind a clean set of visible columns for the grid (one row per bill)
                dataGridViewbills.AutoGenerateColumns = true;
                dataGridViewbills.DataSource = billsDataTable.DefaultView.ToTable(
                    false,
                    "BillNo", "projectname", "contractorname", "billdate", "itemscount", "totalamount"
                );

                // Add action buttons once
                if (!dataGridViewbills.Columns.Contains("GeneratePDF"))
                {
                    var btnPdf = new DataGridViewButtonColumn
                    {
                        HeaderText = "PDF",
                        Text = "Generate PDF",
                        UseColumnTextForButtonValue = true,
                        Name = "GeneratePDF",
                        AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                    };
                    dataGridViewbills.Columns.Add(btnPdf);
                }
               
                if (!dataGridViewbills.Columns.Contains("btnReverse"))
                {
                    var btnReverse = new DataGridViewButtonColumn
                    {
                        HeaderText = "Reverse",
                        Text = "Reverse",
                        UseColumnTextForButtonValue = true,
                        Name = "btnReverse",
                        AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
                    };
                    dataGridViewbills.Columns.Add(btnReverse);
                }

                // Optional: nicer column headers / formats
                dataGridViewbills.Columns["BillNo"].HeaderText = "Bill #";
                dataGridViewbills.Columns["projectname"].HeaderText = "Project";
                dataGridViewbills.Columns["contractorname"].HeaderText = "Contractor";
                dataGridViewbills.Columns["billdate"].HeaderText = "Date";
                dataGridViewbills.Columns["itemscount"].HeaderText = "Items";
                dataGridViewbills.Columns["totalamount"].HeaderText = "Total (PKR)";

                // Format total amount and date
                dataGridViewbills.Columns["totalamount"].DefaultCellStyle.Format = "N2";
                dataGridViewbills.Columns["billdate"].DefaultCellStyle.Format = "dd-MMM-yyyy";
            }
        }

        private void bills_Load(object sender, EventArgs e)
        {
            LoadBills();
            if (LoggedInUser.Role == "User")
            {
                // Hide reverse bill and edit bill buttons
                if (dataGridViewbills.Columns.Contains("btnReverse"))
                    dataGridViewbills.Columns["btnReverse"].Visible = false;
            }
        }
    }
}
