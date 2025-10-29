using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Data.SqlClient;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BOQ
{
    public partial class boq : Form
    {
        int currentProjectId;

        public boq(int projectId)
        {
            InitializeComponent();
            currentProjectId = projectId;

        }


        private void boq_Load(object sender, EventArgs e)
        {
        }

        private void btnori_Click(object sender, EventArgs e)
        {
            this.Hide();
            OriginalBOQ o = new OriginalBOQ(currentProjectId);
            o.Show();
        }

        private void btnupd_Click(object sender, EventArgs e)
        {
            this.Hide();
            UpdatedBOQ u = new UpdatedBOQ(currentProjectId);
            u.Show();
        }
    }
}
