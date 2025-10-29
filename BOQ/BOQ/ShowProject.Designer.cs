namespace BOQ
{
    partial class ShowProject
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ShowProject));
            this.dataGridViewShowProjects = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewShowProjects)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridViewShowProjects
            // 
            this.dataGridViewShowProjects.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewShowProjects.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewShowProjects.Location = new System.Drawing.Point(12, 121);
            this.dataGridViewShowProjects.Name = "dataGridViewShowProjects";
            this.dataGridViewShowProjects.RowTemplate.Height = 30;
            this.dataGridViewShowProjects.Size = new System.Drawing.Size(648, 265);
            this.dataGridViewShowProjects.TabIndex = 0;
            this.dataGridViewShowProjects.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewShowProjects_CellContentClick);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label1.Location = new System.Drawing.Point(192, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(295, 50);
            this.label1.TabIndex = 2;
            this.label1.Text = "ALL PROJECTS";
            // 
            // ShowProject
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(672, 398);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridViewShowProjects);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ShowProject";
            this.Text = "Construction Billing & BOQ Compliance System";
            this.Load += new System.EventHandler(this.ShowProject_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewShowProjects)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridViewShowProjects;
        private System.Windows.Forms.Label label1;
    }
}