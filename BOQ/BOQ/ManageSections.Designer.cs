namespace BOQ
{
    partial class ManageSections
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ManageSections));
            this.label2 = new System.Windows.Forms.Label();
            this.txtSection = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnaddSection = new System.Windows.Forms.Button();
            this.dataGridSections = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridSections)).BeginInit();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label2.Location = new System.Drawing.Point(25, 96);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(146, 22);
            this.label2.TabIndex = 21;
            this.label2.Text = "Enter Section Name";
            // 
            // txtSection
            // 
            this.txtSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSection.Location = new System.Drawing.Point(30, 125);
            this.txtSection.Name = "txtSection";
            this.txtSection.Size = new System.Drawing.Size(182, 26);
            this.txtSection.TabIndex = 17;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Perpetua Titling MT", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label1.Location = new System.Drawing.Point(164, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 38);
            this.label1.TabIndex = 18;
            this.label1.Text = "SECTIONS";
            // 
            // btnaddSection
            // 
            this.btnaddSection.BackColor = System.Drawing.Color.Firebrick;
            this.btnaddSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.btnaddSection.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnaddSection.Location = new System.Drawing.Point(345, 108);
            this.btnaddSection.Name = "btnaddSection";
            this.btnaddSection.Size = new System.Drawing.Size(142, 44);
            this.btnaddSection.TabIndex = 22;
            this.btnaddSection.Text = "ADD";
            this.btnaddSection.UseVisualStyleBackColor = false;
            this.btnaddSection.Click += new System.EventHandler(this.btnaddSection_Click);
            // 
            // dataGridSections
            // 
            this.dataGridSections.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridSections.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridSections.Location = new System.Drawing.Point(30, 170);
            this.dataGridSections.Name = "dataGridSections";
            this.dataGridSections.Size = new System.Drawing.Size(457, 244);
            this.dataGridSections.TabIndex = 23;
            this.dataGridSections.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridSections_CellContentClick);
            // 
            // ManageSections
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(513, 426);
            this.Controls.Add(this.dataGridSections);
            this.Controls.Add(this.btnaddSection);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtSection);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ManageSections";
            this.Text = "Construction Billing & BOQ Compliance System";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridSections)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSection;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnaddSection;
        private System.Windows.Forms.DataGridView dataGridSections;
    }
}