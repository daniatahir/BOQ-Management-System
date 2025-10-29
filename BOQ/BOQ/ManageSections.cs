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
    public partial class ManageSections : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;

        public ManageSections()
        {
            InitializeComponent();
            LoadSections();
            dataGridSections.CellContentClick += dataGridSections_CellContentClick;
        }
        private void LoadSections()
        {
            string query = "SELECT sectionID, sectionName FROM section WHERE IsActive = 1";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridSections.DataSource = dt;

                if (!dataGridSections.Columns.Contains("btnDelete"))
                {
                    DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
                    btnDelete.HeaderText = "Action";
                    btnDelete.Text = "Delete";
                    btnDelete.UseColumnTextForButtonValue = true;
                    btnDelete.Name = "btnDelete";
                    dataGridSections.Columns.Add(btnDelete);
                }
            }
            
        }
        private void DeleteSection(int sectionId)
        {
            string query = "UPDATE section SET IsActive = 0 WHERE sectionID = @id";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", sectionId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Section deactivated successfully.");
        }

        private void btnaddSection_Click(object sender, EventArgs e)
        {
            string sectionName = txtSection.Text.Trim();

            if (string.IsNullOrEmpty(sectionName))
            {
                MessageBox.Show("Please enter a Section Name.");
                return;
            }

            string insertQuery = "INSERT INTO section (sectionName) VALUES (@name)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
            {
                cmd.Parameters.AddWithValue("@name", sectionName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Section Added Successfully.");
            txtSection.Clear();
            LoadSections();
        }

        private void dataGridSections_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridSections.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                int sectionId = Convert.ToInt32(dataGridSections.Rows[e.RowIndex].Cells["sectionID"].Value);

                DialogResult result = MessageBox.Show("Are you sure you want to delete this section?", "Confirm Delete", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    DeleteSection(sectionId);
                    LoadSections(); // Refresh DataGridView
                }
            }
        }
    }
}
