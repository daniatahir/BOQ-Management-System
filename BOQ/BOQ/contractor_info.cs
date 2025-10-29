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
    public partial class contractor_info : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;
        int currentProjectId;

        public contractor_info(int projectid)
        {
            InitializeComponent();
            currentProjectId = projectid;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void dropdown_type_Click(object sender, EventArgs e)
        {

        }

        private void contractor_info_Load(object sender, EventArgs e)
        {
            string query = @"
            SELECT c.contractorname, c.contact, c.email, p.projectname
            FROM contractors c
            INNER JOIN project p ON c.projectid = p.projectid
            WHERE c.projectid = @projId";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@projId", currentProjectId);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        labelproject.Text = reader["projectname"].ToString();
                        labelname.Text = reader["contractorname"].ToString();
                        labelcontact.Text = reader["contact"].ToString();
                        labelemail.Text = reader["email"].ToString();
                    }
                    else
                    {
                        MessageBox.Show("No contractor found for this project.");
                        this.Close();
                    }
                }
            }
        }

        private void LoadContractorInfo(int projectId)
        {
            
        }
    }
}
