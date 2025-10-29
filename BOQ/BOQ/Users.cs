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
namespace BOQ
{
    public partial class Users : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;

        public Users()
        {
            InitializeComponent();
        }

        private void Users_Load(object sender, EventArgs e)
        {
            LoadUsers();
            dataGridViewUsers.CellClick += dataGridViewUsers_CellContentClick;

        }
        private void LoadUsers()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT userid, username,password, contact, role FROM [dbo].[user]";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridViewUsers.DataSource = dt;
            }

            // Add buttons if not already added
            if (dataGridViewUsers.Columns["btnApprove"] == null)
            {
                DataGridViewButtonColumn btnApprove = new DataGridViewButtonColumn();
                btnApprove.Name = "btnApprove";
                btnApprove.HeaderText = "Approve";
                btnApprove.Text = "Approve";
                btnApprove.UseColumnTextForButtonValue = true;
                dataGridViewUsers.Columns.Add(btnApprove);
            }

            if (dataGridViewUsers.Columns["btnDelete"] == null)
            {
                DataGridViewButtonColumn btnDelete = new DataGridViewButtonColumn();
                btnDelete.Name = "btnDelete";
                btnDelete.HeaderText = "Delete";
                btnDelete.Text = "Delete";
                btnDelete.UseColumnTextForButtonValue = true;
                dataGridViewUsers.Columns.Add(btnDelete);
            }
        }

        private void dataGridViewUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // skip header clicks

            int userId = Convert.ToInt32(dataGridViewUsers.Rows[e.RowIndex].Cells["userid"].Value);

            // Approve Button
            if (dataGridViewUsers.Columns[e.ColumnIndex].Name == "btnApprove")
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "UPDATE [dbo].[user] SET role = 'Admin' WHERE userid = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", userId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("User approved as Admin.");
                LoadUsers();
            }

            // Delete Button
            else if (dataGridViewUsers.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    string query = "DELETE FROM [dbo].[user] WHERE userid = @id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", userId);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                MessageBox.Show("User deleted.");
                LoadUsers();
            }
        }
    }
}
