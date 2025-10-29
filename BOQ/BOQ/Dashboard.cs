using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Configuration;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BOQ.Login;

namespace BOQ
{
    public partial class Dashboard : Form
    {
      
        string connStr;


        public Dashboard()
        {
            InitializeComponent();
            try
            {
                string rawConnStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;
                string localAppDataPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                connStr = rawConnStr.Replace("|LocalAppData|", localAppDataPath);

                // Optionally test connection
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Connection failed: " + ex.Message);
            }
            try
            {
                System.Diagnostics.Process.Start("sqllocaldb", "start MSSQLLocalDB");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Failed to start LocalDB: " + ex.Message);
            }

        }
        private void Dashboard_Load(object sender, EventArgs e)
        {
            LoadProjectsIntoComboBox();
        }

        private void addbtn_Click(object sender, EventArgs e)
        {
            addProject p = new addProject();
            p.Show();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string projectName = ((TextBox)this.Controls["txtProjectName"]).Text;
                string location = ((TextBox)this.Controls["txtLocation"]).Text;
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "INSERT INTO project (projectname,location) VALUES (@name, @location)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", projectName);
                        cmd.Parameters.AddWithValue("@location", location);
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                }
                MessageBox.Show(projectName+" Project saved successfully!");

                LoadProjectsIntoComboBox();

                this.Controls.RemoveByKey("txtProjectName");
                this.Controls.RemoveByKey("txtLocation");
                this.Controls.RemoveByKey("btnSave");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void LoadProjectsIntoComboBox()
        {
            project_dropdown.Items.Clear();
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT projectname FROM project";
                using(SqlCommand cmd= new SqlCommand(query, conn))
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        project_dropdown.Items.Add(reader["projectname"].ToString());
                    }
                    conn.Close();
                }
            }
        }

        private void selectbtn_Click(object sender, EventArgs e)
        {
            string selectedProject = project_dropdown.SelectedItem.ToString();

            int projectId = GetProjectIdByName(selectedProject); // Helper method below

            /* ProjectDashboard dash = new ProjectDashboard(projectId);
            this.Hide();
             dash.Show();*/
            Dashboard2 dash = new Dashboard2(projectId);
            this.Hide();
            dash.Show();
        }
        private int GetProjectIdByName(string name)
        {
            int id = 0;
            using(SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT projectid FROM project WHERE projectname = @name";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", name);
                conn.Open();
                id = (int)cmd.ExecuteScalar();
            }
            return id;
        }

        private void Dashboard_Load_1(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {LoggedInUser.Name} -> ({LoggedInUser.Role})";

            if (LoggedInUser.Role == "User")
            {
                btnCategory.Visible = false;
                btnSections.Visible = false;
                btnFinPrg.Visible = false;
                btnShowProjects.Visible = false;
                addbtn.Visible = false;
                btnUsers.Visible = false;
            }
            LoadProjectsIntoComboBox();
        }

        private void btnShowProjects_Click(object sender, EventArgs e)
        {
            ShowProject sp = new ShowProject();
            sp.ShowDialog();
        }

        private void btnSections_Click(object sender, EventArgs e)
        {
            ManageSections m = new ManageSections();
            m.ShowDialog();
        }

        private void btnCategory_Click(object sender, EventArgs e)
        {
            ManageCategory c = new ManageCategory();
            c.ShowDialog();
        }

        private void btnFinPrg_Click(object sender, EventArgs e)
        {
            FinancialProgress f = new FinancialProgress();
            f.ShowDialog();        }

        private void btnUsers_Click(object sender, EventArgs e)
        {
            Users u = new Users();
            u.ShowDialog();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Login l = new Login();
            this.Hide();
            l.Show();
        }
    }
}



/*
 
     

*/
