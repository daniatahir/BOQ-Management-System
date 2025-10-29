using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms.DataVisualization.Charting;
namespace BOQ
{
    public partial class progress : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;
        private int _projectId;

        public progress(int projectId)
        {
            InitializeComponent();
            _projectId = projectId;

            // Chart setup (once)
            SetupFinancialChart();
            SetupPhysicalChart();
        }

        private void financialProgress_Load(object sender, EventArgs e)
        {
            LoadFinancialProgress();
            LoadPhysicalProgress();
        }
        public void RefreshProgress()
        {
            LoadFinancialProgress();
            LoadPhysicalProgress();
        }
        #region Financial

        private void SetupFinancialChart()
        {
            chartFinancial.Series.Clear();
            chartFinancial.ChartAreas.Clear();

            var area = new ChartArea("finArea");
            area.Area3DStyle.Enable3D = false;
            chartFinancial.ChartAreas.Add(area);

            var s = new Series("Financial")
            {
                ChartType = SeriesChartType.Pie,
                ChartArea = "finArea",
                IsValueShownAsLabel = true,
            };
            chartFinancial.Series.Add(s);
            chartFinancial.Legends.Clear(); // optional
        }

        private void LoadFinancialProgress()
        {
            string sql = @"
                SELECT 
                    p.projectname,
                    CAST(p.projectcost AS decimal(18,2)) AS projectcost,
                    CAST(ISNULL(SUM(b.amount), 0) AS decimal(18,2)) AS total_billed
                FROM project p
                LEFT JOIN bill b ON b.projectid = p.projectid
                WHERE p.projectid = @pid
                GROUP BY p.projectname, p.projectcost;";

            string projectName = "";
            decimal projectCost = 0m, totalBilled = 0m;

            using (var conn = new SqlConnection(connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@pid", _projectId);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (r.Read())
                    {
                        projectName = r["projectname"].ToString();
                        projectCost = (decimal)r["projectcost"];
                        totalBilled = (decimal)r["total_billed"];
                    }
                }
            }

        decimal remaining = projectCost - totalBilled;
            if (remaining< 0) remaining = 0; // clamp for overrun visualization (optional)
            decimal pct = projectCost > 0 ? Math.Min(100, Math.Max(0, (totalBilled / projectCost) * 100)) : 0;
        // Labels
       // lblprojectname.Text   = $"Project: {projectName}";
            lblCost.Text       = $"Cost: {projectCost:N2}";
            lblBilled.Text     = $"Spent: {totalBilled:N2}";
            lblRemaining.Text  = $"Remaining: {remaining:N2}";
            lblFinPrg.Text     = $"Financial Progress: {pct:N2}%";
            // Progress bar
            progressFinancial.Value = (int) Math.Round(pct, MidpointRounding.AwayFromZero);
           // progressFinancial.Maximum = (int)projectCost;
            //progressFinancial.Value = (int)Math.Min(totalBilled, projectCost);
            // Chart
            chartFinancial.Series.Clear();
            chartFinancial.ChartAreas[0].Area3DStyle.Enable3D = true;

            Series series = new Series("Financial");
            series.ChartType = SeriesChartType.Pie;

            // Add two slices (spent vs remaining)
            series.Points.AddXY("Spent", totalBilled);
            series.Points.AddXY("Remaining", remaining);

            // Assign different colors explicitly
            series.Points[0].Color = Color.Green;   // Spent
            series.Points[1].Color = Color.YellowGreen;     // Remaining

            // Show labels with percentage
            series["PieLabelStyle"] = "Outside";
            series.Points[0].Label = $"Spent:({(totalBilled / projectCost * 100):0.##}%)";
            series.Points[1].Label = $"Remaining:({(remaining / projectCost * 100):0.##}%)";

            chartFinancial.Series.Add(series);
        }

        #endregion

        #region Physical

        private void SetupPhysicalChart()
        {
            chartPhysical.Series.Clear();
            chartPhysical.ChartAreas.Clear();
            chartPhysical.Legends.Clear();

            var area = new ChartArea("physArea");
            area.AxisX.Interval = 1;
            area.AxisX.MajorGrid.Enabled = false;
            area.AxisY.MajorGrid.Enabled = true;
            chartPhysical.ChartAreas.Add(area);

            var sCompleted = new Series("Completed")
            {
                ChartType = SeriesChartType.Column,
                ChartArea = "physArea",
                IsValueShownAsLabel = true
            };
            var sRemaining = new Series("Remaining")
            {
                ChartType = SeriesChartType.Column,
                ChartArea = "physArea",
                IsValueShownAsLabel = true
            };

            chartPhysical.Series.Add(sCompleted);
            chartPhysical.Series.Add(sRemaining);
        }

        private void LoadPhysicalProgress()
        {
            var dt = new DataTable();
            string sql = @"
                   ;WITH Q AS (
    SELECT 
        s.sectionName,
        CAST(b.quantity AS decimal(18,3)) AS TotalQty,
        CAST(
            CASE 
                WHEN ub.updated_quantity IS NULL THEN b.quantity
                WHEN ISNUMERIC(ub.updated_quantity) = 0 THEN b.quantity
                WHEN TRY_CAST(ub.updated_quantity AS decimal(18,3)) < 0 THEN 0
                ELSE TRY_CAST(ub.updated_quantity AS decimal(18,3))
            END AS decimal(18,3)
        ) AS RemainingQty
    FROM boq b
    JOIN section s ON s.sectionID = b.sectionID
    LEFT JOIN updated_boq ub ON ub.boqid = b.boqid
    WHERE b.projectid = @pid
)
SELECT
    sectionName,
    SUM(TotalQty)                AS TotalQty,
    SUM(TotalQty - RemainingQty) AS CompletedQty,
    SUM(RemainingQty)            AS RemainingQty
FROM Q
GROUP BY sectionName
ORDER BY sectionName;
";

            using (var conn = new SqlConnection(connStr))
            using (var da = new SqlDataAdapter(sql, conn))
            {
                da.SelectCommand.Parameters.AddWithValue("@pid", _projectId);
                da.Fill(dt);
            }

            // Overall physical %
            decimal totalQty = 0m, completedQty = 0m, remainingQty = 0m;
            foreach (DataRow r in dt.Rows)
            {
                totalQty += r.Field<decimal>("TotalQty");
                completedQty += r.Field<decimal>("CompletedQty");
                remainingQty += r.Field<decimal>("RemainingQty");

            }
            decimal physPct = totalQty > 0 ? Math.Min(100, Math.Max(0, (completedQty / totalQty) * 100)) : 0;
            lblPhyPrg.Text = $"Physical Progress: {physPct:N2}%";
            lbltotal.Text = $"Total of Quantities: {totalQty}";
            lblcomp.Text = $"Completed: {completedQty}";
            lblremain.Text = $"Remaining: {remainingQty}";
            progressPhysical.Value = (int)Math.Round(physPct, MidpointRounding.AwayFromZero);
            // Chart bind (section-wise)
            chartPhysical.Series.Clear();
            chartPhysical.ChartAreas[0].AxisX.Interval = 1;

            Series series = new Series("Physical");
            series.ChartType = SeriesChartType.Column;

            int colorIndex = 0;
            Color[] colors = { Color.Blue, Color.Green, Color.Orange, Color.Purple, Color.Brown, Color.Red };

            foreach (DataRow row in dt.Rows)
            {
                string section = row["sectionName"].ToString();
                decimal completed = row["CompletedQty"] == DBNull.Value ? 0 : Convert.ToDecimal(row["CompletedQty"]);
                if (completed < 0) completed = 0;


                DataPoint dp = new DataPoint();
                dp.AxisLabel = section;
                dp.YValues = new double[] { (double)completed };

                // Assign a different color from the array
                dp.Color = colors[colorIndex % colors.Length];

                dp.Label = $"{completed}"; // show amount on top
                series.Points.Add(dp);

                colorIndex++;
            }

            chartPhysical.Series.Add(series);
        }

        #endregion

        private void groupBox2_Enter(object sender, EventArgs e)
        {

        }
    }
}
