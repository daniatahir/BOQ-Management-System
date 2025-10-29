using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Configuration;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BOQ.Login;

namespace BOQ
{
    public partial class Dashboard2 : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;
        int currentProjectId;

        public Dashboard2()
        {
            InitializeComponent();
        }
        public Dashboard2(int projectId)
        {
            InitializeComponent();
            currentProjectId = projectId;
            LoadProjectInfo(); // Optional: show project name etc.
        }
        private void LoadProjectInfo()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT projectname FROM project WHERE projectid = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", currentProjectId);

                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    label1.Text = reader["projectname"].ToString();
                }
                conn.Close();
            }
        }
        private void LoadProjectStats()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // 1) Project completion %
                string sqlProgress = @"
            ;WITH Q AS (
                SELECT 
                    b.boqid,
                    CAST(b.quantity AS decimal(18,2)) AS TotalQty,
                    CAST(u.updated_quantity AS decimal(18,2)) AS UpdatedQty
                FROM boq b
                LEFT JOIN updated_boq u ON u.boqid = b.boqid
                WHERE b.projectid = @pid
            )
            SELECT 
                SUM(TotalQty) AS TotalQty,
                SUM(CASE WHEN UpdatedQty IS NULL THEN 0 ELSE (TotalQty - UpdatedQty) END) AS CompletedQty
            FROM Q;";

                using (SqlCommand cmd = new SqlCommand(sqlProgress, conn))
                {
                    cmd.Parameters.AddWithValue("@pid", currentProjectId);
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        if (r.Read() && r["TotalQty"] != DBNull.Value)
                        {
                            decimal total = Convert.ToDecimal(r["TotalQty"]);
                            decimal completed = Convert.ToDecimal(r["CompletedQty"]);
                            decimal pct = total > 0 ? (completed / total) * 100 : 0;

                            lblProjectCompleted.Text = $"{pct:N0}%";
                        }
                        else
                        {
                            lblProjectCompleted.Text = "0%";
                        }
                    }
                }

                // 2) Total bills generated
                string sqlBills = "SELECT COUNT(DISTINCT billid / 1000) FROM bill WHERE projectid = @pid";
                using (SqlCommand cmd = new SqlCommand(sqlBills, conn))
                {
                    cmd.Parameters.AddWithValue("@pid", currentProjectId);

                    object result = cmd.ExecuteScalar();
                    int count = (result != DBNull.Value && result != null) ? Convert.ToInt32(result) : 0;

                    lblBillsGenerated.Text = count.ToString();
                }
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {
            addboq b = new addboq(currentProjectId);

            b.ShowDialog();
        }

        private void Dashboard2_Load(object sender, EventArgs e)
        {
           lblWelcome.Text= $"Welcome, {LoggedInUser.Name}";
            LoadProjectStats();
        }

        private void label7_Click(object sender, EventArgs e)
        {
            boq b = new boq(currentProjectId);
            b.Show();
            b.BringToFront();
        }

        private void label6_Click(object sender, EventArgs e)
        {
            bills b = new bills(currentProjectId);
            b.Show();
            b.BringToFront();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            generatebill gb = new generatebill(currentProjectId);
            gb.Show();
            gb.BringToFront();
        }

        private void label5_Click(object sender, EventArgs e)
        {
            contractor_info c = new contractor_info(currentProjectId);
            c.Show();
            c.BringToFront();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            progress p = new progress(currentProjectId);
            p.Show();
            p.BringToFront();
        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            new ProjectSummaryForm(currentProjectId).Show();

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            new NLQForm(currentProjectId).Show();

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Dashboard l = new Dashboard();
            this.Hide();
            l.Show();
        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Dashboard d = new Dashboard();
            this.Hide();
            d.Show();
        }
    }
}
