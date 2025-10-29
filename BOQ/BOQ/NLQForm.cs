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


namespace BOQ
{
    public partial class NLQForm : Form
    {
        public NLQForm()
        {
            InitializeComponent();
        }
        public NLQForm(int? projectIdContext = null)
        {
            InitializeComponent();
            _nlq = new NaturalLanguageQueryService(ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString);
            _projectIdContext = projectIdContext; // pass a project Id if you want queries scoped to a project
        }
        private readonly NaturalLanguageQueryService _nlq;
        private readonly int? _projectIdContext;
        private void button1_Click(object sender, EventArgs e)
        {
            var (desc, table) = _nlq.Execute(txtQuestion.Text, _projectIdContext);
            lblUnderstanding.Text = "-> "+desc;
            gridResults.Visible = true;
            gridResults.DataSource = table;
        }
    }
}
