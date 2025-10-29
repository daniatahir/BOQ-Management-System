using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace BOQ
{
    internal class ProjectSummaryService
    {
        private readonly string _connStr;
        public ProjectSummaryService(string connStr) => _connStr = connStr;

        public string BuildSummary(int projectId)
        {
            // 1) Financials
            decimal projectCost = GetDecimal("SELECT projectcost FROM project WHERE projectid=@id", new SqlParameter("@id", projectId));
            decimal spent = GetDecimal("SELECT ISNULL(SUM(amount),0) FROM bill WHERE projectid=@id", new SqlParameter("@id", projectId));
            decimal remaining = projectCost - spent;
            decimal utilPct = projectCost > 0 ? Math.Min(100, Math.Max(0, (spent / projectCost) * 100m)) : 0;

            // 2) Physical (section-wise)
            var dtPhy = SectionPhysical(projectId);
            decimal totalQty = 0m, completedQty = 0m;
            foreach (DataRow r in dtPhy.Rows)
            {
                totalQty += r.Field<decimal>("TotalQty");
                completedQty += r.Field<decimal>("CompletedQty");
            }
            decimal physPct = totalQty > 0 ? Math.Min(100, Math.Max(0, (completedQty / totalQty) * 100m)) : 0;

            // 3) Recent bills count
            int billsThisMonth = (int)GetDecimal(@"
                SELECT COUNT(*) FROM bill 
                WHERE projectid=@id AND MONTH(date)=MONTH(GETDATE()) AND YEAR(date)=YEAR(GETDATE())",
                new SqlParameter("@id", projectId));

            // 4) Build narrative
            var sb = new StringBuilder();
            sb.AppendLine($"Project Summary (Project ID: {projectId})\n");
            sb.AppendLine($"Financial utilization: {utilPct:F3}%   [Spent: {spent:N0} | Budget: {projectCost:N0} | Remaining: {remaining:N0}]");
            sb.AppendLine($"Physical progress:   {physPct:F3}%   [Completed Qty: {completedQty:N3} / Total Qty: {totalQty:N3}]\n");
            sb.AppendLine($"Bills generated this month: {billsThisMonth}");
            sb.AppendLine();

            sb.AppendLine("Section-wise physical progress:");
            foreach (DataRow r in dtPhy.Rows)
            {
                var sec = r["sectionName"].ToString();
                var tq = r.Field<decimal>("TotalQty");
                var cq = r.Field<decimal>("CompletedQty");
                var pct = tq > 0 ? (cq / tq) * 100m : 0m;
                sb.AppendLine($" • {sec}: {pct:F1}%  (Done {cq:N3} of {tq:N3})");
            }

            // 5) Alerts
            if (utilPct > physPct + 15)  // spending faster than progress
                sb.AppendLine("\nAlert: Financial utilization is significantly ahead of physical progress. Review costs and work output.");
            if (remaining < projectCost * 0.1m)
                sb.AppendLine("Alert: Less than 10% budget remains.");

            return sb.ToString();
        }

        private decimal GetDecimal(string sql, params SqlParameter[] ps)
        {
            using (var conn = new SqlConnection(_connStr))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (ps != null) cmd.Parameters.AddRange(ps);
                conn.Open();
                var o = cmd.ExecuteScalar();
                if (o == DBNull.Value || o == null) return 0m;
                return Convert.ToDecimal(o);
            }
        }

        private DataTable SectionPhysical(int projectId)
        {
            var dt = new DataTable();
            string sql = @"
                ;WITH Q AS (
                    SELECT s.sectionName,
                           CAST(b.quantity AS decimal(18,3)) AS TotalQty,
                           CAST(ub.updated_quantity AS decimal(18,3)) AS UpdatedQty
                    FROM boq b
                    JOIN section s ON s.sectionID = b.sectionID
                    LEFT JOIN updated_boq ub ON ub.boqid = b.boqid
                    WHERE b.projectid = @pid
                )
                SELECT sectionName,
                       SUM(TotalQty) AS TotalQty,
                       SUM(CASE WHEN UpdatedQty IS NULL THEN 0 ELSE (TotalQty - UpdatedQty) END) AS CompletedQty
                FROM Q
                GROUP BY sectionName
                ORDER BY sectionName;";
            using (var conn = new SqlConnection(_connStr))
            using (var da = new SqlDataAdapter(sql, conn))
            {
                da.SelectCommand.Parameters.AddWithValue("@pid", projectId);
                da.Fill(dt);
            }
            return dt;
        }
    }
}
