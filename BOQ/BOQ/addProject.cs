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

namespace BOQ
{
    public partial class addProject : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;
        private int editProjectId = 0; // Class-level variable

        public addProject()
        {
            InitializeComponent();
        }
        public addProject(int projectId, string projectName, string location, decimal totalCost,string constructorname, string contact, string email)
        {
            InitializeComponent();
            editProjectId = projectId;

            // Prefill fields
            txtprojectname.Text = projectName;
            txtprojectloc.Text = location;
            txtprojectcost.Text = totalCost.ToString();
            txtcontractorname.Text = constructorname;
            txtcontractorcontact.Text = contact;
            txtcontractoremail.Text = email;

            // Change Button Text to "Update"
            btnaddproject.Text = "Update";
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnaddproject_Click(object sender, EventArgs e)
        {
            string projectName = txtprojectname.Text;
            string location = txtprojectloc.Text;
            decimal cost = Convert.ToDecimal(txtprojectcost.Text);

            string contractorName = txtcontractorname.Text;
            string contact = txtcontractorcontact.Text;
            string email = txtcontractoremail.Text;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                if (editProjectId == 0) // ADD MODE
                {
                    // Insert into Projects table
                    string insertProject = "INSERT INTO project (projectname, location, projectcost) VALUES (@pName, @loc, @cost); SELECT SCOPE_IDENTITY();";
                    using (SqlCommand cmd = new SqlCommand(insertProject, conn))
                    {
                        cmd.Parameters.AddWithValue("@pName", projectName);
                        cmd.Parameters.AddWithValue("@loc", location);
                        cmd.Parameters.AddWithValue("@cost", cost);
                        editProjectId = Convert.ToInt32(cmd.ExecuteScalar());  // Capture inserted ProjectID
                    }

                    // Insert into Contractors table
                    string insertContractor = "INSERT INTO contractors (projectid, projectname, contractorname, contact, email) " +
                               "VALUES (@projId, @projName, @cName, @contact, @email)";
                    using (SqlCommand cmd = new SqlCommand(insertContractor, conn))
                    {
                        cmd.Parameters.AddWithValue("@projId", editProjectId);
                        cmd.Parameters.AddWithValue("@projName", projectName);
                        cmd.Parameters.AddWithValue("@cName", contractorName);
                        cmd.Parameters.AddWithValue("@contact", contact);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Project and Contractor added successfully.");
                    Dashboard d = new Dashboard();
                    this.Hide();
                    d.Show();
                }
                else // EDIT MODE
                {
                    // Update Project Table
                    string updateProject = "UPDATE project SET projectname = @pName, location = @loc, projectcost = @cost WHERE projectid = @projId";
                    using (SqlCommand cmd = new SqlCommand(updateProject, conn))
                    {
                        cmd.Parameters.AddWithValue("@pName", projectName);
                        cmd.Parameters.AddWithValue("@loc", location);
                        cmd.Parameters.AddWithValue("@cost", cost);
                        cmd.Parameters.AddWithValue("@projId", editProjectId);
                        cmd.ExecuteNonQuery();
                    }

                    // Update Contractors Table
                    string updateContractor = "UPDATE contractors SET projectname = @projName, contractorname = @cName, contact = @contact, email = @email WHERE projectid = @projId";
                    using (SqlCommand cmd = new SqlCommand(updateContractor, conn))
                    {
                        cmd.Parameters.AddWithValue("@projId", editProjectId);
                        cmd.Parameters.AddWithValue("@projName", projectName);
                        cmd.Parameters.AddWithValue("@cName", contractorName);
                        cmd.Parameters.AddWithValue("@contact", contact);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Project and Contractor updated successfully.");
                }
            }

            this.Close();
        }

        private void addProject_Load(object sender, EventArgs e)
        {

        }
    }
}
