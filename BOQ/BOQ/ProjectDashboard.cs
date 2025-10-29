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

namespace BOQ
{
    public partial class ProjectDashboard : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;


        public ProjectDashboard()
        {
            InitializeComponent();
        }

        private void ProjectDashboard_Load(object sender, EventArgs e)
        {

        }
        int currentProjectId;
        public ProjectDashboard(int projectId)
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

        private void boqbtn_Click(object sender, EventArgs e)
        {
            addboq b = new addboq(currentProjectId);
            
            b.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void billsbtn_Click(object sender, EventArgs e)
        {
            bills b = new bills(currentProjectId);
            b.Show();
            b.BringToFront();

        }

        private void generatebillbtn_Click(object sender, EventArgs e)
        {
            generatebill gb = new generatebill(currentProjectId);
            gb.Show();
            gb.BringToFront();
        }

        private void contractorbtn_Click(object sender, EventArgs e)
        {
            contractor_info c = new contractor_info(currentProjectId);
            c.Show();
            c.BringToFront();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            boq b = new boq(currentProjectId);
            b.Show();
            b.BringToFront();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            progress p = new progress(currentProjectId);
            p.Show();
            p.BringToFront();

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Dashboard d = new Dashboard();
            this.Hide();
            d.Show();
        }

        private void pictureBox4_Click_1(object sender, EventArgs e)
        {
            Login l = new Login();
              this.Hide();
              l.Show();
        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            new NLQForm(currentProjectId).Show();


        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {
            new ProjectSummaryForm(currentProjectId).Show();

        }
    }
}
