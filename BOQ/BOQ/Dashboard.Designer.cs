namespace BOQ
{
    partial class Dashboard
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Dashboard));
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.project_dropdown = new System.Windows.Forms.ComboBox();
            this.addbtn = new System.Windows.Forms.Button();
            this.selectbtn = new System.Windows.Forms.Button();
            this.btnShowProjects = new System.Windows.Forms.Button();
            this.btnSections = new System.Windows.Forms.Button();
            this.btnCategory = new System.Windows.Forms.Button();
            this.btnFinPrg = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnUsers = new System.Windows.Forms.Button();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 36F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label1.Location = new System.Drawing.Point(130, 177);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(201, 65);
            this.label1.TabIndex = 0;
            this.label1.Text = "Projects";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label2.Location = new System.Drawing.Point(114, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(407, 47);
            this.label2.TabIndex = 1;
            this.label2.Text = "Construction Billing and";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Palatino Linotype", 26.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label3.Location = new System.Drawing.Point(114, 64);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(425, 47);
            this.label3.TabIndex = 2;
            this.label3.Text = "BOQ Compliance System";
            // 
            // project_dropdown
            // 
            this.project_dropdown.BackColor = System.Drawing.Color.LightGray;
            this.project_dropdown.DropDownHeight = 125;
            this.project_dropdown.ForeColor = System.Drawing.Color.MidnightBlue;
            this.project_dropdown.FormattingEnabled = true;
            this.project_dropdown.IntegralHeight = false;
            this.project_dropdown.Location = new System.Drawing.Point(337, 203);
            this.project_dropdown.Name = "project_dropdown";
            this.project_dropdown.Size = new System.Drawing.Size(184, 21);
            this.project_dropdown.TabIndex = 3;
            // 
            // addbtn
            // 
            this.addbtn.BackColor = System.Drawing.Color.LightGray;
            this.addbtn.ForeColor = System.Drawing.Color.MidnightBlue;
            this.addbtn.Location = new System.Drawing.Point(141, 267);
            this.addbtn.Name = "addbtn";
            this.addbtn.Size = new System.Drawing.Size(75, 23);
            this.addbtn.TabIndex = 4;
            this.addbtn.Text = "Add new";
            this.addbtn.UseVisualStyleBackColor = false;
            this.addbtn.Click += new System.EventHandler(this.addbtn_Click);
            // 
            // selectbtn
            // 
            this.selectbtn.BackColor = System.Drawing.Color.Firebrick;
            this.selectbtn.Font = new System.Drawing.Font("Perpetua Titling MT", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.selectbtn.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.selectbtn.Location = new System.Drawing.Point(446, 267);
            this.selectbtn.Name = "selectbtn";
            this.selectbtn.Size = new System.Drawing.Size(75, 23);
            this.selectbtn.TabIndex = 5;
            this.selectbtn.Text = "Select";
            this.selectbtn.UseVisualStyleBackColor = false;
            this.selectbtn.Click += new System.EventHandler(this.selectbtn_Click);
            // 
            // btnShowProjects
            // 
            this.btnShowProjects.BackColor = System.Drawing.Color.LightGray;
            this.btnShowProjects.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnShowProjects.Location = new System.Drawing.Point(141, 296);
            this.btnShowProjects.Name = "btnShowProjects";
            this.btnShowProjects.Size = new System.Drawing.Size(115, 23);
            this.btnShowProjects.TabIndex = 6;
            this.btnShowProjects.Text = "Show All Projects";
            this.btnShowProjects.UseVisualStyleBackColor = false;
            this.btnShowProjects.Click += new System.EventHandler(this.btnShowProjects_Click);
            // 
            // btnSections
            // 
            this.btnSections.BackColor = System.Drawing.Color.LightGray;
            this.btnSections.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnSections.Location = new System.Drawing.Point(141, 354);
            this.btnSections.Name = "btnSections";
            this.btnSections.Size = new System.Drawing.Size(115, 23);
            this.btnSections.TabIndex = 7;
            this.btnSections.Text = "Manage Sections";
            this.btnSections.UseVisualStyleBackColor = false;
            this.btnSections.Click += new System.EventHandler(this.btnSections_Click);
            // 
            // btnCategory
            // 
            this.btnCategory.BackColor = System.Drawing.Color.LightGray;
            this.btnCategory.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnCategory.Location = new System.Drawing.Point(141, 383);
            this.btnCategory.Name = "btnCategory";
            this.btnCategory.Size = new System.Drawing.Size(115, 23);
            this.btnCategory.TabIndex = 8;
            this.btnCategory.Text = "Manage Category";
            this.btnCategory.UseVisualStyleBackColor = false;
            this.btnCategory.Click += new System.EventHandler(this.btnCategory_Click);
            // 
            // btnFinPrg
            // 
            this.btnFinPrg.BackColor = System.Drawing.Color.LightGray;
            this.btnFinPrg.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnFinPrg.Location = new System.Drawing.Point(141, 325);
            this.btnFinPrg.Name = "btnFinPrg";
            this.btnFinPrg.Size = new System.Drawing.Size(115, 23);
            this.btnFinPrg.TabIndex = 9;
            this.btnFinPrg.Text = "Financial Progress";
            this.btnFinPrg.UseVisualStyleBackColor = false;
            this.btnFinPrg.Click += new System.EventHandler(this.btnFinPrg_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblWelcome.ForeColor = System.Drawing.Color.Firebrick;
            this.lblWelcome.Location = new System.Drawing.Point(285, 135);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(61, 23);
            this.lblWelcome.TabIndex = 10;
            this.lblWelcome.Text = "Projects";
            // 
            // btnUsers
            // 
            this.btnUsers.BackColor = System.Drawing.Color.LightGray;
            this.btnUsers.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btnUsers.Location = new System.Drawing.Point(141, 412);
            this.btnUsers.Name = "btnUsers";
            this.btnUsers.Size = new System.Drawing.Size(115, 23);
            this.btnUsers.TabIndex = 11;
            this.btnUsers.Text = "Manage Users";
            this.btnUsers.UseVisualStyleBackColor = false;
            this.btnUsers.Click += new System.EventHandler(this.btnUsers_Click);
            // 
            // pictureBox4
            // 
            this.pictureBox4.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(598, 374);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(44, 44);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox4.TabIndex = 17;
            this.pictureBox4.TabStop = false;
            this.pictureBox4.Click += new System.EventHandler(this.pictureBox4_Click);
            // 
            // Dashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(663, 456);
            this.Controls.Add(this.pictureBox4);
            this.Controls.Add(this.btnUsers);
            this.Controls.Add(this.lblWelcome);
            this.Controls.Add(this.btnFinPrg);
            this.Controls.Add(this.btnCategory);
            this.Controls.Add(this.btnSections);
            this.Controls.Add(this.btnShowProjects);
            this.Controls.Add(this.selectbtn);
            this.Controls.Add(this.addbtn);
            this.Controls.Add(this.project_dropdown);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Dashboard";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Construction Billing & BOQ Compliance System";
            this.Load += new System.EventHandler(this.Dashboard_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox project_dropdown;
        private System.Windows.Forms.Button addbtn;
        private System.Windows.Forms.Button selectbtn;
        private System.Windows.Forms.Button btnShowProjects;
        private System.Windows.Forms.Button btnSections;
        private System.Windows.Forms.Button btnCategory;
        private System.Windows.Forms.Button btnFinPrg;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnUsers;
        private System.Windows.Forms.PictureBox pictureBox4;
    }
}