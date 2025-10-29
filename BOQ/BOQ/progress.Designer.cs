namespace BOQ
{
    partial class progress
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(progress));
            this.label1 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lblremain = new System.Windows.Forms.Label();
            this.lblcomp = new System.Windows.Forms.Label();
            this.lbltotal = new System.Windows.Forms.Label();
            this.chartPhysical = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.progressPhysical = new System.Windows.Forms.ProgressBar();
            this.lblPhyPrg = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.chartFinancial = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.progressFinancial = new System.Windows.Forms.ProgressBar();
            this.lblCost = new System.Windows.Forms.Label();
            this.lblBilled = new System.Windows.Forms.Label();
            this.lblRemaining = new System.Windows.Forms.Label();
            this.lblFinPrg = new System.Windows.Forms.Label();
            this.tableLayoutPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartPhysical)).BeginInit();
            this.groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartFinancial)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.Location = new System.Drawing.Point(369, 36);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(227, 50);
            this.label1.TabIndex = 22;
            this.label1.Text = "PROGRESS";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 2;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel1.Controls.Add(this.groupBox1, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.groupBox2, 0, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(941, 504);
            this.tableLayoutPanel1.TabIndex = 23;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lblremain);
            this.groupBox1.Controls.Add(this.lblcomp);
            this.groupBox1.Controls.Add(this.lbltotal);
            this.groupBox1.Controls.Add(this.chartPhysical);
            this.groupBox1.Controls.Add(this.progressPhysical);
            this.groupBox1.Controls.Add(this.lblPhyPrg);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.ForeColor = System.Drawing.Color.Firebrick;
            this.groupBox1.Location = new System.Drawing.Point(473, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(465, 498);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Physical";
            // 
            // lblremain
            // 
            this.lblremain.AutoSize = true;
            this.lblremain.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblremain.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblremain.Location = new System.Drawing.Point(22, 185);
            this.lblremain.Name = "lblremain";
            this.lblremain.Size = new System.Drawing.Size(44, 20);
            this.lblremain.TabIndex = 41;
            this.lblremain.Text = "Code";
            // 
            // lblcomp
            // 
            this.lblcomp.AutoSize = true;
            this.lblcomp.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblcomp.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblcomp.Location = new System.Drawing.Point(22, 147);
            this.lblcomp.Name = "lblcomp";
            this.lblcomp.Size = new System.Drawing.Size(44, 20);
            this.lblcomp.TabIndex = 40;
            this.lblcomp.Text = "Code";
            // 
            // lbltotal
            // 
            this.lbltotal.AutoSize = true;
            this.lbltotal.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbltotal.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lbltotal.Location = new System.Drawing.Point(22, 104);
            this.lbltotal.Name = "lbltotal";
            this.lbltotal.Size = new System.Drawing.Size(44, 20);
            this.lbltotal.TabIndex = 39;
            this.lbltotal.Text = "Code";
            // 
            // chartPhysical
            // 
            this.chartPhysical.BackColor = System.Drawing.Color.WhiteSmoke;
            chartArea1.Name = "ChartArea1";
            this.chartPhysical.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartPhysical.Legends.Add(legend1);
            this.chartPhysical.Location = new System.Drawing.Point(26, 302);
            this.chartPhysical.Name = "chartPhysical";
            this.chartPhysical.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Chocolate;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartPhysical.Series.Add(series1);
            this.chartPhysical.Size = new System.Drawing.Size(382, 190);
            this.chartPhysical.TabIndex = 38;
            this.chartPhysical.Text = "chart1";
            // 
            // progressPhysical
            // 
            this.progressPhysical.Location = new System.Drawing.Point(26, 266);
            this.progressPhysical.Name = "progressPhysical";
            this.progressPhysical.Size = new System.Drawing.Size(382, 23);
            this.progressPhysical.TabIndex = 38;
            // 
            // lblPhyPrg
            // 
            this.lblPhyPrg.AutoSize = true;
            this.lblPhyPrg.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPhyPrg.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblPhyPrg.Location = new System.Drawing.Point(22, 243);
            this.lblPhyPrg.Name = "lblPhyPrg";
            this.lblPhyPrg.Size = new System.Drawing.Size(44, 20);
            this.lblPhyPrg.TabIndex = 38;
            this.lblPhyPrg.Text = "Code";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.chartFinancial);
            this.groupBox2.Controls.Add(this.progressFinancial);
            this.groupBox2.Controls.Add(this.lblCost);
            this.groupBox2.Controls.Add(this.lblBilled);
            this.groupBox2.Controls.Add(this.lblRemaining);
            this.groupBox2.Controls.Add(this.lblFinPrg);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox2.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.ForeColor = System.Drawing.Color.Firebrick;
            this.groupBox2.Location = new System.Drawing.Point(3, 3);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(464, 498);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Financial";
            this.groupBox2.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // chartFinancial
            // 
            this.chartFinancial.BackColor = System.Drawing.Color.WhiteSmoke;
            chartArea2.Name = "ChartArea1";
            this.chartFinancial.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chartFinancial.Legends.Add(legend2);
            this.chartFinancial.Location = new System.Drawing.Point(41, 295);
            this.chartFinancial.Name = "chartFinancial";
            this.chartFinancial.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.Berry;
            series2.ChartArea = "ChartArea1";
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartFinancial.Series.Add(series2);
            this.chartFinancial.Size = new System.Drawing.Size(382, 190);
            this.chartFinancial.TabIndex = 37;
            this.chartFinancial.Text = "chart1";
            // 
            // progressFinancial
            // 
            this.progressFinancial.Location = new System.Drawing.Point(41, 266);
            this.progressFinancial.Name = "progressFinancial";
            this.progressFinancial.Size = new System.Drawing.Size(382, 23);
            this.progressFinancial.TabIndex = 36;
            // 
            // lblCost
            // 
            this.lblCost.AutoSize = true;
            this.lblCost.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCost.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblCost.Location = new System.Drawing.Point(37, 104);
            this.lblCost.Name = "lblCost";
            this.lblCost.Size = new System.Drawing.Size(44, 20);
            this.lblCost.TabIndex = 35;
            this.lblCost.Text = "Code";
            // 
            // lblBilled
            // 
            this.lblBilled.AutoSize = true;
            this.lblBilled.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBilled.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblBilled.Location = new System.Drawing.Point(37, 147);
            this.lblBilled.Name = "lblBilled";
            this.lblBilled.Size = new System.Drawing.Size(44, 20);
            this.lblBilled.TabIndex = 33;
            this.lblBilled.Text = "Code";
            // 
            // lblRemaining
            // 
            this.lblRemaining.AutoSize = true;
            this.lblRemaining.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRemaining.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblRemaining.Location = new System.Drawing.Point(37, 185);
            this.lblRemaining.Name = "lblRemaining";
            this.lblRemaining.Size = new System.Drawing.Size(44, 20);
            this.lblRemaining.TabIndex = 32;
            this.lblRemaining.Text = "Code";
            // 
            // lblFinPrg
            // 
            this.lblFinPrg.AutoSize = true;
            this.lblFinPrg.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFinPrg.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblFinPrg.Location = new System.Drawing.Point(37, 243);
            this.lblFinPrg.Name = "lblFinPrg";
            this.lblFinPrg.Size = new System.Drawing.Size(44, 20);
            this.lblFinPrg.TabIndex = 31;
            this.lblFinPrg.Text = "Code";
            // 
            // progress
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(941, 504);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "progress";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Construction Billing & BOQ Compliance System";
            this.Load += new System.EventHandler(this.financialProgress_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartPhysical)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartFinancial)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.Label lblBilled;
        private System.Windows.Forms.Label lblRemaining;
        private System.Windows.Forms.Label lblFinPrg;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartFinancial;
        private System.Windows.Forms.ProgressBar progressFinancial;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartPhysical;
        private System.Windows.Forms.ProgressBar progressPhysical;
        private System.Windows.Forms.Label lblPhyPrg;
        private System.Windows.Forms.Label lblremain;
        private System.Windows.Forms.Label lblcomp;
        private System.Windows.Forms.Label lbltotal;
    }
}