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
    public partial class ManageCategory : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;

        public ManageCategory()
        {
            InitializeComponent();
            LoadCategories();
            dataGridCategory.CellContentClick += dataGridCategory_CellContentClick;

        }
        private void LoadCategories()
        {
            string query = "SELECT categoryID, categoryName FROM category WHERE IsActive = 1";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridCategory.DataSource = dt;

                if (!dataGridCategory.Columns.Contains("btnDelete"))
                {
                    DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
                    btnDelete.HeaderText = "Action";
                    btnDelete.Text = "Delete";
                    btnDelete.UseColumnTextForButtonValue = true;
                    btnDelete.Name = "btnDelete";
                    dataGridCategory.Columns.Add(btnDelete);
                }
            }

        }
        private void DeleteSection(int sectionId)
        {
            string query = "UPDATE category SET IsActive = 0 WHERE categoryID = @id";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@id", sectionId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Category deactivated successfully.");
        }
        private void ManageCategory_Load(object sender, EventArgs e)
        {

        }

        private void btnaddCategory_Click(object sender, EventArgs e)
        {
            string sectionName = txtCategory.Text.Trim();

            if (string.IsNullOrEmpty(sectionName))
            {
                MessageBox.Show("Please enter a Category Name.");
                return;
            }

            string insertQuery = "INSERT INTO category (categoryName) VALUES (@name)";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
            {
                cmd.Parameters.AddWithValue("@name", sectionName);
                conn.Open();
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Category Added Successfully.");
            txtCategory.Clear();
            LoadCategories();
        }

        private void dataGridCategory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridCategory.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                int sectionId = Convert.ToInt32(dataGridCategory.Rows[e.RowIndex].Cells["categoryID"].Value);

                DialogResult result = MessageBox.Show("Are you sure you want to delete this category?", "Confirm Delete", MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    DeleteSection(sectionId);
                    LoadCategories(); // Refresh DataGridView
                }
            }
        }
    }
}
