using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BOQ.Login;

namespace BOQ
{

    public partial class OriginalBOQ : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;

        int currentProjectId;
        public OriginalBOQ(int projectid)
        {
            InitializeComponent();
            currentProjectId = projectid;
        }
        public void LoadBOQ()
        {
            string query = @"
        SELECT b.boqid, b.sno, b.code, b.description, 
                c.categoryName, s.sectionName,
               b.rate,b.quantity,b.amount
        FROM boq b
        LEFT JOIN project p ON b.projectid = p.projectid
        LEFT JOIN category c ON b.categoryID = c.categoryID
        LEFT JOIN section s ON b.sectionID = s.sectionID
        WHERE b.projectid = @proj";

            using (SqlDataAdapter da = new SqlDataAdapter(query, connStr))
            {
                da.SelectCommand.Parameters.AddWithValue("@proj", currentProjectId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridOrginal.DataSource = dt;
                DataView dv = dt.DefaultView;
                dv.Sort = "sno ASC";
                dataGridOrginal.DataSource = dv.ToTable();
                if (!dataGridOrginal.Columns.Contains("Delete"))
                {
                    DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
                    btnDelete.HeaderText = "Delete";
                    btnDelete.Name = "Delete";
                    btnDelete.Text = "Delete";
                    btnDelete.UseColumnTextForButtonValue = true;
                    dataGridOrginal.Columns.Add(btnDelete);
                }
                if (!dataGridOrginal.Columns.Contains("btnUpdate"))
                {
                    DataGridViewButtonColumn btnUpdate = new DataGridViewButtonColumn();
                    btnUpdate.Name = "btnUpdate";
                    btnUpdate.HeaderText = "Update";
                    btnUpdate.Text = "Update";
                    btnUpdate.UseColumnTextForButtonValue = true;
                    dataGridOrginal.Columns.Add(btnUpdate);
                }

            }
        }
        private void OriginalBOQ_Load(object sender, EventArgs e)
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

                cmbSections.DisplayMember = "SectionName";
                cmbSections.ValueMember = "SectionID";
                cmbSections.DataSource = dt;
            }
            LoadBOQ();
            if (LoggedInUser.Role == "User")
            {
                // Hide reverse bill and edit bill buttons
                if (dataGridOrginal.Columns.Contains("Delete"))
                    dataGridOrginal.Columns["Delete"].Visible = false;

                if (dataGridOrginal.Columns.Contains("btnUpdate"))
                    dataGridOrginal.Columns["btnUpdate"].Visible = false;
            }
        }
        private void LoadBOQ(int? sectionId = null)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
            SELECT b.boqid,b.sno, b.code, b.description, b.quantity, b.unit, b.rate, 
                   c.categoryName, s.sectionName,
                   (b.quantity * b.rate) AS amount
            FROM boq b
            JOIN category c ON c.categoryID = b.categoryID
            JOIN section s ON s.sectionID = b.sectionID
            WHERE b.projectid = @pid";

                if (sectionId.HasValue)
                    query += " AND b.sectionID = @secId";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@pid", currentProjectId);

                if (sectionId.HasValue)
                    cmd.Parameters.AddWithValue("@secId", sectionId.Value);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridOrginal.DataSource = dt;
            }
        }

        private void dataGridOrginal_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridOrginal.Columns[e.ColumnIndex].Name == "Delete")
            {
                var snoValue = dataGridOrginal.Rows[e.RowIndex].Cells["code"].Value.ToString();

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete BOQ with Code '{snoValue}'?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo
                );

                if (result == DialogResult.Yes)
                {
                    int boqidValue = Convert.ToInt32(dataGridOrginal.Rows[e.RowIndex].Cells["boqid"].Value);

                    using (SqlConnection conn = new SqlConnection(connStr))
                    {
                        conn.Open();
                        SqlTransaction tran = conn.BeginTransaction();

                        try
                        {
                            // Delete from updated_boq first
                            string deleteUpdatedBoq = "DELETE FROM updated_boq WHERE boqid = @boqid";
                            using (SqlCommand cmd = new SqlCommand(deleteUpdatedBoq, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@boqid", boqidValue);
                                cmd.ExecuteNonQuery();
                            }

                            // Delete from boq
                            string deleteBoq = "DELETE FROM boq WHERE boqid = @boqid";
                            using (SqlCommand cmd = new SqlCommand(deleteBoq, conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@boqid", boqidValue);
                                cmd.ExecuteNonQuery();
                            }

                            tran.Commit();
                            MessageBox.Show("BOQ item deleted successfully.");
                        }
                        catch (Exception ex)
                        {
                            tran.Rollback();
                            MessageBox.Show("Error deleting BOQ item: " + ex.Message);
                        }
                    }

                    // Refresh grid
                    LoadBOQ();
                }
            }
            if (e.RowIndex >= 0 && dataGridOrginal.Columns[e.ColumnIndex].Name == "btnUpdate")
            {
                // Get BOQID of selected row
                int boqid = Convert.ToInt32(dataGridOrginal.Rows[e.RowIndex].Cells["boqid"].Value);

                // Open addboq form in Update Mode
                addboq frm = new addboq(boqid, currentProjectId);
                frm.ShowDialog();

                // Reload grid after update
                LoadBOQ();
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            LoadBOQ();
        }

        private void btnfilter_Click(object sender, EventArgs e)
        {
            if (cmbSections.SelectedIndex >= 0)
            {
                int sectionId = Convert.ToInt32(cmbSections.SelectedValue);
                LoadBOQ(sectionId);
            }
            else
            {
                MessageBox.Show("Select Section to filter!!");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();

            if (string.IsNullOrEmpty(keyword))
            {
                MessageBox.Show("Please enter something to search.");
                return;
            }

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString))
            {
                try
                {
                    con.Open();
                    string query = @"SELECT b.boqid,b.sno, b.code, b.description, b.quantity, b.unit, b.rate, 
                                       c.categoryName, s.sectionName,
                                       (b.quantity * b.rate) AS amount
                                FROM boq b
                                JOIN category c ON c.categoryID = b.categoryID
                                JOIN section s ON s.sectionID = b.sectionID
                                WHERE b.projectid = @pid
                                        AND (description LIKE @keyword OR code LIKE @keyword)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@pid", currentProjectId);
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dataGridOrginal.DataSource = dt;

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("No records found!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }
    }
}
