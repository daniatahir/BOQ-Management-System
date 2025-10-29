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
    public partial class addboq : Form
    {
        string connStr = ConfigurationManager.ConnectionStrings["BOQConnection"].ConnectionString;
        private int? boqidToUpdate = null;
        private int projectId;

        int currentProjectId;

        public addboq(int projectId)
        {
            InitializeComponent();
            
            currentProjectId = projectId;

        }
        public addboq(int boqid, int projId)
        {
            InitializeComponent();
            boqidToUpdate = boqid;
            projectId = projId;
            LoadBoqForUpdate(boqid);
        }
        // A dictionary that connects spoken words to your textboxes
        

        private void LoadBoqForUpdate(int boqid)
        {
            string query = @"SELECT b.boqid, b.sno, b.code, b.description, b.quantity, b.unit, b.rate,
                            ub.updated_quantity, ub.updated_rate, ub.updated_amount, ub.updated_description as updated_description,
                            b.sectionID, b.categoryID, b.is_schedule
                     FROM boq b
                     LEFT JOIN updated_boq ub ON ub.boqid = b.boqid
                     WHERE b.boqid = @boqid";

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@boqid", boqid);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        txtsno.Text = reader["sno"].ToString();
                        txtcode.Text = reader["code"].ToString();
                        txtdescription.Text = reader["updated_description"]?.ToString() ?? reader["description"].ToString();
                        txtquantity.Text = reader["updated_quantity"]?.ToString() ?? reader["quantity"].ToString();
                        txtunit.Text = reader["unit"].ToString();
                        txtrate.Text = reader["updated_rate"]?.ToString() ?? reader["rate"].ToString();

                        dropdown_category.SelectedValue = Convert.ToInt32(reader["categoryID"]);
                        dropdown_section.SelectedValue = Convert.ToInt32(reader["sectionID"]);
                        dropdownType.SelectedItem = (bool)reader["is_schedule"] ? "Schedule" : "Non-Schedule";
                    }
                }
            }

            btnsave.Text = "Update";  // Change button text
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void addboq_Load(object sender, EventArgs e)
        {
            string queryCategories = "SELECT categoryID, categoryName FROM category WHERE IsActive = 1";
            string querySections = "SELECT sectionID, sectionName FROM section WHERE IsActive = 1";
            
            using (SqlConnection connection = new SqlConnection(connStr))
            {
                SqlDataAdapter adapterCategories = new SqlDataAdapter(queryCategories, connection);
                DataTable dtCategories = new DataTable();
                adapterCategories.Fill(dtCategories);

                dropdown_category.DisplayMember = "CategoryName";
                dropdown_category.ValueMember = "CategoryID";
                dropdown_category.DataSource = dtCategories;

                SqlDataAdapter adapterSections = new SqlDataAdapter(querySections, connection);
                DataTable dtSections = new DataTable();
                adapterSections.Fill(dtSections);

                dropdown_section.DisplayMember = "SectionName";
                dropdown_section.ValueMember = "SectionID";
                dropdown_section.DataSource = dtSections;
            }
            dropdownType.Items.Add("Schedule");
            dropdownType.Items.Add("Non-Schedule");
        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                if (boqidToUpdate.HasValue)
                {
                    // 🔹 Update existing record in updated_boq only
                    string query = @"UPDATE updated_boq
                         SET updated_quantity = @qty,
                             updated_rate = @rate,
                             updated_amount = @amt,
                             updated_description = @desc
                         WHERE boqid = @boqid;

                         IF @@ROWCOUNT = 0
                         BEGIN
                             INSERT INTO updated_boq (boqid, updated_quantity, updated_rate, updated_amount, updated_description)
                             VALUES (@boqid, @qty, @rate, @amt, @desc)
                         END";

                    decimal qty = decimal.Parse(txtquantity.Text);
                    decimal rate = decimal.Parse(txtrate.Text);
                    decimal amt = qty * rate;

                    using (SqlConnection conn = new SqlConnection(connStr))
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@boqid", boqidToUpdate.Value);
                        cmd.Parameters.AddWithValue("@qty", qty);
                        cmd.Parameters.AddWithValue("@rate", rate);
                        cmd.Parameters.AddWithValue("@amt", amt);
                        cmd.Parameters.AddWithValue("@desc", txtdescription.Text);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("BOQ updated successfully.");
                    this.Close();
                }
                else
                {
                    var categoryId = (int)dropdown_category.SelectedValue;
                    var sectionId = (int)dropdown_section.SelectedValue;
                    var isSchedule = dropdownType.SelectedItem.ToString() == "Schedule";

                    string query = @"
        INSERT INTO boq 
        (sno, projectid, categoryID, sectionID, code, description, quantity, unit, rate, is_schedule) 
        VALUES (@sNo, @proj, @cat, @sec, @code, @desc, @qty, @unit, @rate, @sched);
        SELECT SCOPE_IDENTITY();";   // return the inserted boqid

                    using (SqlConnection conn = new SqlConnection(connStr))
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@proj", currentProjectId);
                        cmd.Parameters.AddWithValue("@cat", categoryId);
                        cmd.Parameters.AddWithValue("@sec", sectionId);

                        cmd.Parameters.AddWithValue("@sNo", string.IsNullOrWhiteSpace(txtsno.Text) ? (object)DBNull.Value : txtsno.Text);
                        cmd.Parameters.AddWithValue("@code", string.IsNullOrWhiteSpace(txtcode.Text) ? (object)DBNull.Value : txtcode.Text);
                        cmd.Parameters.AddWithValue("@desc", txtdescription.Text);

                        double quantity;
                        if (string.IsNullOrWhiteSpace(txtquantity.Text) || !double.TryParse(txtquantity.Text, out quantity))
                        {
                            MessageBox.Show("Please enter a valid numeric quantity.");
                            return;
                        }
                        cmd.Parameters.AddWithValue("@qty", quantity);

                        cmd.Parameters.AddWithValue("@unit", string.IsNullOrWhiteSpace(txtunit.Text) ? (object)DBNull.Value : txtunit.Text);

                        double rate;
                        if (string.IsNullOrWhiteSpace(txtrate.Text) || !double.TryParse(txtrate.Text, out rate))
                        {
                            MessageBox.Show("Please enter a valid numeric rate.");
                            return;
                        }
                        cmd.Parameters.AddWithValue("@rate", rate);

                        cmd.Parameters.AddWithValue("@sched", isSchedule);

                        conn.Open();
                        int boqId = Convert.ToInt32(cmd.ExecuteScalar());  // inserted boqid

                        // Insert into updated_boq as well
                        string insertUpdated = @"
            INSERT INTO updated_boq (boqid, updated_description, updated_quantity, updated_rate, updated_amount) 
            VALUES (@boqid, @desc, @uQty, @uRate, @uAmount)";
                        using (SqlCommand cmd2 = new SqlCommand(insertUpdated, conn))
                        {
                            cmd2.Parameters.AddWithValue("@boqid", boqId);
                            cmd2.Parameters.AddWithValue("@desc", txtdescription.Text);
                            cmd2.Parameters.AddWithValue("@uQty", quantity);
                            cmd2.Parameters.AddWithValue("@uRate", rate);
                            cmd2.Parameters.AddWithValue("@uAmount", quantity * rate);
                            cmd2.ExecuteNonQuery();
                        }

                        MessageBox.Show("BOQ item saved with updated quantities and rates.");
                    }
                }
            }
            catch (Exception ex)
            {
                // Any SQL or validation error comes here
                MessageBox.Show("Error: " + ex.Message, "Save Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
            /*
            var categoryId = (int)dropdown_category.SelectedValue;
            var sectionId = (int)dropdown_section.SelectedValue;
            var isSchedule = dropdownType.SelectedItem.ToString() == "Schedule";

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();

                try
                {
                    // Insert into boq and get new boqid
                    string query = @"
                INSERT INTO boq (sno, projectid, categoryID, sectionID, code, description, quantity, unit, rate, is_schedule) 
                OUTPUT INSERTED.boqid 
                VALUES (@sNo, @proj, @cat, @sec, @code, @desc, @qty, @unit, @rate, @sched)";

                    int newBoqId;
                    using (SqlCommand cmd = new SqlCommand(query, conn, tran))
                    {
                        cmd.Parameters.AddWithValue("@proj", currentProjectId);
                        cmd.Parameters.AddWithValue("@cat", categoryId);
                        cmd.Parameters.AddWithValue("@sec", sectionId);

                        // S.No
                        if (string.IsNullOrWhiteSpace(txtsno.Text))
                            cmd.Parameters.AddWithValue("@sNo", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@sNo", txtsno.Text);

                        // Code
                        if (string.IsNullOrWhiteSpace(txtcode.Text))
                            cmd.Parameters.AddWithValue("@code", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@code", txtcode.Text);

                        // Description
                        cmd.Parameters.AddWithValue("@desc", txtdescription.Text);

                        // Quantity
                        double quantity;
                        if (string.IsNullOrWhiteSpace(txtquantity.Text))
                        {
                            cmd.Parameters.AddWithValue("@qty", DBNull.Value);
                            quantity = 0;
                        }
                        else if (!double.TryParse(txtquantity.Text, out quantity))
                        {
                            MessageBox.Show("Please enter a valid numeric quantity.");
                            return;
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@qty", quantity);
                        }

                        // Unit
                        if (string.IsNullOrWhiteSpace(txtunit.Text))
                            cmd.Parameters.AddWithValue("@unit", DBNull.Value);
                        else
                            cmd.Parameters.AddWithValue("@unit", txtunit.Text);

                        // Rate
                        double rate;
                        if (string.IsNullOrWhiteSpace(txtrate.Text))
                        {
                            cmd.Parameters.AddWithValue("@rate", DBNull.Value);
                        }
                        else if (!double.TryParse(txtrate.Text, out rate))
                        {
                            MessageBox.Show("Please enter a valid rate.");
                            return;
                        }
                        else
                        {
                            cmd.Parameters.AddWithValue("@rate", rate);
                        }

                        cmd.Parameters.AddWithValue("@sched", isSchedule);

                        // Execute and get new boqid
                        newBoqId = (int)cmd.ExecuteScalar();
                    }

                    // Insert into updated_boq
                    string insertUpdated = @"
                            INSERT INTO updated_boq (boqid, updated_quantity, updated_rate, updated_amount) 
                            VALUES (@boqid, @uQty, @uRate, @uAmount)";
                    using (SqlCommand cmdUpdated = new SqlCommand(insertUpdated, conn, tran))
                    {
                        cmdUpdated.Parameters.AddWithValue("@boqid", newBoqId);
                        cmdUpdated.Parameters.AddWithValue("@uQty", string.IsNullOrWhiteSpace(txtquantity.Text) ? 0 : Convert.ToDouble(txtquantity.Text));
                        cmdUpdated.ExecuteNonQuery();
                    }

                    tran.Commit();
                    MessageBox.Show("BOQ item saved and updated_boq initialized.");
                }
                catch (Exception ex)
                {
                    tran.Rollback();
                    MessageBox.Show("Error saving BOQ: " + ex.Message);
                }
            }
            var categoryId = (int)dropdown_category.SelectedValue;
            var sectionId = (int)dropdown_section.SelectedValue;
            var isSchedule = dropdownType.SelectedItem.ToString() == "Schedule";

            string query = "INSERT INTO boq (sno,projectid, categoryID, sectionID, code, description, quantity, unit, rate, is_schedule) " +
                       "VALUES (@sNo,@proj, @cat, @sec, @code, @desc, @qty, @unit, @rate, @sched)";

            using (SqlConnection conn = new SqlConnection(connStr)) 
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@proj", currentProjectId); // Use the selected project ID
                cmd.Parameters.AddWithValue("@cat", categoryId);
                cmd.Parameters.AddWithValue("@sec", sectionId);
                if (string.IsNullOrWhiteSpace(txtsno.Text))
                {
                    cmd.Parameters.AddWithValue("@sNo", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@sNo", txtsno.Text);
                }
                if (string.IsNullOrWhiteSpace(txtcode.Text))
                {
                    cmd.Parameters.AddWithValue("@code", DBNull.Value);
                }
                else
                {
                    cmd.Parameters.AddWithValue("@code", txtcode.Text);
                }
                cmd.Parameters.AddWithValue("@desc", txtdescription.Text);
                if (string.IsNullOrWhiteSpace(txtquantity.Text))
                {
                    cmd.Parameters.AddWithValue("@qty", DBNull.Value);
                }
                else
                {
                    double quantity;
                    if (!double.TryParse(txtquantity.Text, out quantity))
                    {
                        MessageBox.Show("Please enter a valid numeric quantity.");
                        return;
                    }
                    cmd.Parameters.AddWithValue("@qty", quantity);
                }
                if (string.IsNullOrWhiteSpace(txtunit.Text))
                {
                    cmd.Parameters.AddWithValue("@unit", DBNull.Value);
                }
                else
                {
                   
                    cmd.Parameters.AddWithValue("@unit", txtunit.Text);
                }
                if (string.IsNullOrWhiteSpace(txtrate.Text))
                {
                    cmd.Parameters.AddWithValue("@rate", DBNull.Value);
                }
                else
                {
                    double quantity;
                    if (!double.TryParse(txtrate.Text, out quantity))
                    {
                        MessageBox.Show("Please enter a valid rate.");
                        return;
                    }
                    cmd.Parameters.AddWithValue("@rate", quantity);
                }
                cmd.Parameters.AddWithValue("@sched", isSchedule);


                conn.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show("BOQ item saved.");
            }*/

        

        private void dropdown_category_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dropdown_section_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        
    }
}
