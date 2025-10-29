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

namespace BOQ
{
    public partial class UpdatedBOQ : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;

        int currentProjectId;
        public UpdatedBOQ(int projectId )
        {
            InitializeComponent();
            currentProjectId = projectId;
        }

        private void UpdatedBOQ_Load(object sender, EventArgs e)
        {
            string sectionquery = "SELECT sectionID, sectionName FROM section WHERE IsActive = 1";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlDataAdapter da = new SqlDataAdapter(sectionquery, conn))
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
            // Updated BOQ Grid
            string query = @"
        SELECT b.sno, b.code, b.description, u.updated_description,
               b.quantity, u.updated_quantity,
               b.rate,u.updated_rate,b.amount, u.updated_amount, p.projectname
        FROM boq b
        LEFT JOIN updated_boq u ON b.boqid = u.boqid
        LEFT JOIN project p ON b.projectid = p.projectid
        WHERE b.projectid = @proj
";


            using (SqlDataAdapter da = new SqlDataAdapter(query, connStr))
            {
                da.SelectCommand.Parameters.AddWithValue("@proj", currentProjectId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                datagridviw_Updated.DataSource = dt;
            }
        }
        private void LoadUpdatedBOQ(int? sectionId = null)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
            SELECT b.sno, b.code, b.description,b.quantity, ub.updated_quantity, b.unit, b.rate, 
                   c.categoryName, s.sectionName, 
                   (ub.updated_quantity * b.rate) AS amount
            FROM updated_boq ub
            JOIN boq b ON ub.boqid = b.boqid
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

                datagridviw_Updated.DataSource = dt;
            }
        }

        private void btnfilter_Click(object sender, EventArgs e)
        {
            if (cmbSections.SelectedIndex >= 0)
            {
                int sectionId = Convert.ToInt32(cmbSections.SelectedValue);
                LoadUpdatedBOQ(sectionId);
            }
            else
            {
                // Load all if nothing selected
                LoadUpdatedBOQ();
            }
        }

        private void btnShowAll_Click(object sender, EventArgs e)
        {
            string sectionquery = "SELECT sectionID, sectionName FROM section WHERE IsActive = 1";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlDataAdapter da = new SqlDataAdapter(sectionquery, conn))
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
            // Updated BOQ Grid
            string query = @"
                SELECT b.sno, b.code, b.description, u.updated_description,
                       b.quantity, u.updated_quantity,
                       b.rate,b.amount, u.updated_rate, p.projectname
                FROM boq b
                LEFT JOIN updated_boq u ON b.boqid = u.boqid
                LEFT JOIN project p ON b.projectid = p.projectid
                WHERE b.projectid = @proj
";


            using (SqlDataAdapter da = new SqlDataAdapter(query, connStr))
            {
                da.SelectCommand.Parameters.AddWithValue("@proj", currentProjectId);

                DataTable dt = new DataTable();
                da.Fill(dt);
                datagridviw_Updated.DataSource = dt;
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
                    string query = @"SELECT b.sno, b.code, b.description, u.updated_description,
                                    b.quantity, u.updated_quantity,
                                    b.rate, b.amount, u.updated_rate, p.projectname
                             FROM boq b
                             LEFT JOIN updated_boq u ON b.boqid = u.boqid
                             LEFT JOIN project p ON b.projectid = p.projectid
                             WHERE b.projectid = @proj
                               AND (b.description LIKE @keyword 
                                    OR u.updated_description LIKE @keyword 
                                    OR b.code LIKE @keyword)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@proj", currentProjectId); // yahan tum apna selected project ID dalogi
                    cmd.Parameters.AddWithValue("@keyword", "%" + keyword + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    datagridviw_Updated.DataSource = dt;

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
