using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
using System.Text.RegularExpressions;

namespace BOQ
{
    internal class NaturalLanguageQueryService
    {
        private readonly string _connStr;
        public NaturalLanguageQueryService(string connStr) => _connStr = connStr;

        public (string description, DataTable table) Execute(string text, int? projectIdContext = null)
        {
            if (string.IsNullOrWhiteSpace(text))
                return ("Please type a question.", new DataTable());

            text = text.ToLower().Trim();

            // 1) Bills for contractor X last N months
            var m1 = Regex.Match(text, @"bills? for contractor (?<name>.+?) last (?<n>\d+) months?");
            if (m1.Success)
            {
                string contractor = m1.Groups["name"].Value.Trim();
                int months = int.Parse(m1.Groups["n"].Value);
                string sql = @"
                    SELECT b.billid, b.code, b.quantity, b.rate, b.amount, b.date,
                           p.projectname, c.contractorname
                    FROM bill b
                    JOIN project p ON p.projectid = b.projectid
                    JOIN contractors c ON c.projectid = p.projectid
                    WHERE c.contractorname LIKE '%' + @name + '%'
                      AND b.date >= DATEADD(MONTH, -@months, CAST(GETDATE() as date))
                    ORDER BY b.date DESC;";
                return ($"Bills for contractor like '{contractor}' in last {months} months",
                         Fill(sql, new SqlParameter("@name", contractor), new SqlParameter("@months", months)));
            }

            // 2) BOQ in section X (optional by project)
            var m2 = Regex.Match(text, @"boq (in|for) section (?<sec>.+)");
            if (m2.Success)
            {
                string section = m2.Groups["sec"].Value.Trim();
                string sql = @"
                    SELECT b.boqid, s.sectionName, c.categoryName, b.code, b.description, b.quantity, b.unit, b.rate
                    FROM boq b
                    JOIN section s ON s.sectionID = b.sectionID
                    JOIN category c ON c.categoryID = b.categoryID
                    WHERE 
                        (
                            s.sectionName LIKE '%' + @sec + '%' 
                            OR DIFFERENCE(sectionName, @sec) >= 3
                        )
                      AND (@pid IS NULL OR b.projectid = @pid)
                    ORDER BY b.boqid DESC;";
                return ($"BOQ items in section like '{section}'" + (projectIdContext != null ? $" (Project {projectIdContext})" : ""),
                        Fill(sql, new SqlParameter("@sec", section), new SqlParameter("@pid", (object?)projectIdContext ?? DBNull.Value)));
            }

            // 3) Total spent for project X between dates
            var m3 = Regex.Match(text, @"total (spent|amount) (for|on) project (?<pname>.+?) from (?<from>\d{4}-\d{2}-\d{2}) to (?<to>\d{4}-\d{2}-\d{2})");
            if (m3.Success)
            {
                string pname = m3.Groups["pname"].Value.Trim();
                DateTime from = DateTime.Parse(m3.Groups["from"].Value);
                DateTime to = DateTime.Parse(m3.Groups["to"].Value);
                string sql = @"
                    SELECT p.projectname, SUM(b.amount) AS TotalSpent
                    FROM bill b
                    JOIN project p ON p.projectid = b.projectid
                    WHERE p.projectname LIKE '%' + @pname + '%'
                      AND CAST(b.date AS date) BETWEEN @from AND @to
                    GROUP BY p.projectname;";
                return ($"Total spent for project like '{pname}' between {from:yyyy-MM-dd} and {to:yyyy-MM-dd}",
                        Fill(sql, new SqlParameter("@pname", pname), new SqlParameter("@from", from), new SqlParameter("@to", to)));
            }

            // 4) Bills between 2 dates (uses context project if provided)
            var m4 = Regex.Match(text, @"bills (from|between) (?<from>\d{4}-\d{2}-\d{2}) (and|to) (?<to>\d{4}-\d{2}-\d{2})");
            if (m4.Success)
            {
                DateTime from = DateTime.Parse(m4.Groups["from"].Value);
                DateTime to = DateTime.Parse(m4.Groups["to"].Value);
                string sql = @"
                    SELECT b.billid, b.code, b.quantity, b.rate, b.amount, b.date, p.projectname
                    FROM bill b
                    JOIN project p ON p.projectid = b.projectid
                    WHERE CAST(b.date AS date) BETWEEN @from AND @to
                      AND (@pid IS NULL OR b.projectid = @pid)
                    ORDER BY b.date DESC;";
                return ($"Bills from {from:yyyy-MM-dd} to {to:yyyy-MM-dd}" + (projectIdContext != null ? $" (Project {projectIdContext})" : ""),
                        Fill(sql, new SqlParameter("@from", from), new SqlParameter("@to", to), new SqlParameter("@pid", (object?)projectIdContext ?? DBNull.Value)));
            }

            // 5) Fallback
            return ("Sorry, I couldn't understand that. Try: 'bills for contractor ali last 3 months' or 'boq in section structure'.", new DataTable());
        }

        private DataTable Fill(string sql, params SqlParameter[] ps)
        {
            var dt = new DataTable();
            using (var conn = new SqlConnection(_connStr))
            using (var da = new SqlDataAdapter(sql, conn))
            {
                if (ps != null)
                    da.SelectCommand.Parameters.AddRange(ps);
                da.Fill(dt);
            }
            return dt;
        }
    }
}
