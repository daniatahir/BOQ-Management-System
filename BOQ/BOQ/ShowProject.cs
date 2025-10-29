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

namespace BOQ
{
    public partial class ShowProject : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;

        public ShowProject()
        {
            InitializeComponent();
        }
        private void LoadProjects()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = @"
            SELECT 
                p.projectid, 
                p.projectname, 
                p.location, 
                p.projectcost, 
                c.contractorname, 
                c.contact, 
                c.email
            FROM project p
            INNER JOIN contractors c ON p.projectid = c.projectid";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridViewShowProjects.DataSource = dt;

                // Add Delete Button Column if not exists
                if (!dataGridViewShowProjects.Columns.Contains("Delete"))
                {
                    DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
                    btnDelete.Name = "Delete"; // <-- Important
                    btnDelete.HeaderText = "Action";
                    btnDelete.Text = "Delete";
                    btnDelete.UseColumnTextForButtonValue = true;
                    dataGridViewShowProjects.Columns.Add(btnDelete);
                }
                if (dataGridViewShowProjects.Columns["btnEdit"] == null)
                {
                    DataGridViewButtonColumn btnEdit = new DataGridViewButtonColumn();
                    btnEdit.HeaderText = "Action";
                    btnEdit.Text = "Edit";
                    btnEdit.UseColumnTextForButtonValue = true;
                    btnEdit.Name = "btnEdit";
                    dataGridViewShowProjects.Columns.Add(btnEdit);
                }
            }
        }

        private void ShowProject_Load(object sender, EventArgs e)
        {
            LoadProjects();
        }

        private void dataGridViewShowProjects_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridViewShowProjects.Columns[e.ColumnIndex].Name == "Delete")
            {
                int projectId = Convert.ToInt32(dataGridViewShowProjects.Rows[e.RowIndex].Cells["projectid"].Value);

                DialogResult result = MessageBox.Show("Are you sure you want to delete this project?", "Confirm Delete", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    DeleteProject(projectId);
                    LoadProjects(); // Refresh after delete
                }
            }
            if (e.ColumnIndex == dataGridViewShowProjects.Columns["btnEdit"].Index && e.RowIndex >= 0)
            {
                // Fetch Project Details
                int projectId = Convert.ToInt32(dataGridViewShowProjects.Rows[e.RowIndex].Cells["projectid"].Value);
                string projectName = dataGridViewShowProjects.Rows[e.RowIndex].Cells["projectname"].Value.ToString();
                string location = dataGridViewShowProjects.Rows[e.RowIndex].Cells["location"].Value.ToString();
                decimal totalCost = Convert.ToDecimal(dataGridViewShowProjects.Rows[e.RowIndex].Cells["projectcost"].Value);
                string constructorname = dataGridViewShowProjects.Rows[e.RowIndex].Cells["contractorname"].Value.ToString();
                string contact = dataGridViewShowProjects.Rows[e.RowIndex].Cells["contact"].Value.ToString();
                string email = dataGridViewShowProjects.Rows[e.RowIndex].Cells["email"].Value.ToString();


                // Open AddProject Form in Edit Mode
                addProject editForm = new addProject(projectId, projectName, location, totalCost,constructorname,contact,email);
                editForm.ShowDialog();

                // Reload Projects after Edit
                LoadProjects();
            }

        }
        private void DeleteProject(int projectId)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();

                // 1. Delete from Bill Table
                string deleteBill = "DELETE FROM bill WHERE projectid = @projId";
                using (SqlCommand cmd = new SqlCommand(deleteBill, conn))
                {
                    cmd.Parameters.AddWithValue("@projId", projectId);
                    cmd.ExecuteNonQuery();
                }

                // 2. Delete from BOQ Table
                string deleteBoq = "DELETE FROM boq WHERE projectid = @projId";
                using (SqlCommand cmd = new SqlCommand(deleteBoq, conn))
                {
                    cmd.Parameters.AddWithValue("@projId", projectId);
                    cmd.ExecuteNonQuery();
                }

                // 3. Delete from Contractors Table
                string deleteContractor = "DELETE FROM contractors WHERE projectid = @projId";
                using (SqlCommand cmd = new SqlCommand(deleteContractor, conn))
                {
                    cmd.Parameters.AddWithValue("@projId", projectId);
                    cmd.ExecuteNonQuery();
                }

                // 4. Finally Delete from Projects Table
                string deleteProject = "DELETE FROM project WHERE projectid = @projId";
                using (SqlCommand cmd = new SqlCommand(deleteProject, conn))
                {
                    cmd.Parameters.AddWithValue("@projId", projectId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
}
