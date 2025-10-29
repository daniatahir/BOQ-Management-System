using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace BOQ
{
    public partial class Start : Form
    {
        private bool TestDatabase()
        {
            try
            {
                using (var conn = new SqlConnection(ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString))
                {
                    conn.Open(); // if this succeeds, DB attached and accessible
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Cannot open database. Please ensure the application was installed correctly. Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        public Start()
        {
            InitializeComponent();
            
            
        }

        private void Start_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Login login=new Login();
            this.Hide();
            login.Show();
        }
    }
}
