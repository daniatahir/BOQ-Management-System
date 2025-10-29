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
    public partial class Login : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;

        public static class LoggedInUser
        {
            public static int UserId;
            public static string Name;
            public static string Password;
            public static string Role;
        }
        public Login()
        {
            InitializeComponent();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void check_pass_CheckedChanged(object sender, EventArgs e)
        {
            if (check_pass.Checked)
            {
                password.UseSystemPasswordChar = false;
            }
            else
            {
                password.UseSystemPasswordChar = true;
            }
        }

        private void login_btn_Click(object sender, EventArgs e)
        {
            string userName = username.Text.Trim();
            string passWord = password.Text.Trim();
            if (string.IsNullOrEmpty(userName))
            {
                MessageBox.Show("Please enter your name.");
                return;
            }
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                string query = "SELECT userid, role FROM [dbo].[user] WHERE username=@name AND password=@pass";
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@name", username.Text.Trim());
                    cmd.Parameters.AddWithValue("@pass", password.Text.Trim());

                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        LoggedInUser.UserId = reader.GetInt32(0);
                        LoggedInUser.Name = username.Text;
                        LoggedInUser.Role = reader.GetString(1);

                        SessionManager.CurrentUserName = username.Text.Trim();

                        this.Hide();
                        Dashboard dash = new Dashboard();
                        dash.Show();
                    }
                    else
                    {
                        MessageBox.Show("Invalid credentials.");
                    }
                }
            }
        }

        private void password_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {
            register r = new register();
            this.Hide();
            r.Show();
        }
    }
}
