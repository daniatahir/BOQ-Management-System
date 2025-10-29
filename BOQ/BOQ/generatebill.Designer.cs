namespace BOQ
{
    partial class generatebill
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(generatebill));
            this.lblCategory = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.lblDescription = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.txtCodeSearch = new System.Windows.Forms.TextBox();
            this.lblCode = new System.Windows.Forms.Label();
            this.lblQuantity = new System.Windows.Forms.Label();
            this.lblSection = new System.Windows.Forms.Label();
            this.lblRate = new System.Windows.Forms.Label();
            this.numericUpDownQuantity = new System.Windows.Forms.NumericUpDown();
            this.lblEnterQuantity = new System.Windows.Forms.Label();
            this.btnAdd = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.btnSearch = new System.Windows.Forms.Button();
            this.dataGridViewBillItems = new System.Windows.Forms.DataGridView();
            this.lblProjectName = new System.Windows.Forms.Label();
            this.btnGenrateBill = new System.Windows.Forms.Button();
            this.rbSearchbycode = new System.Windows.Forms.RadioButton();
            this.rbSearchbyDescription = new System.Windows.Forms.RadioButton();
            this.dropdownSection = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.txtBillID = new System.Windows.Forms.TextBox();
            this.lblBillID = new System.Windows.Forms.Label();
            this.lblunique = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownQuantity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBillItems)).BeginInit();
            this.SuspendLayout();
            // 
            // lblCategory
            // 
            this.lblCategory.AutoSize = true;
            this.lblCategory.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCategory.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblCategory.Location = new System.Drawing.Point(80, 287);
            this.lblCategory.Name = "lblCategory";
            this.lblCategory.Size = new System.Drawing.Size(69, 20);
            this.lblCategory.TabIndex = 24;
            this.lblCategory.Text = "Category";
            this.lblCategory.Visible = false;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Palatino Linotype", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label8.Location = new System.Drawing.Point(80, 90);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(154, 26);
            this.label8.TabIndex = 23;
            this.label8.Text = "Search BOQ item";
            // 
            // lblDescription
            // 
            this.lblDescription.Font = new System.Drawing.Font("Palatino Linotype", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDescription.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblDescription.Location = new System.Drawing.Point(197, 222);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(677, 45);
            this.lblDescription.TabIndex = 22;
            this.lblDescription.Text = "Description";
            this.lblDescription.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Palatino Linotype", 27.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label1.Location = new System.Drawing.Point(303, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(318, 50);
            this.label1.TabIndex = 21;
            this.label1.Text = "GENERATE BILL";
            // 
            // txtCodeSearch
            // 
            this.txtCodeSearch.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txtCodeSearch.Location = new System.Drawing.Point(85, 119);
            this.txtCodeSearch.Multiline = true;
            this.txtCodeSearch.Name = "txtCodeSearch";
            this.txtCodeSearch.Size = new System.Drawing.Size(385, 21);
            this.txtCodeSearch.TabIndex = 29;
            // 
            // lblCode
            // 
            this.lblCode.AutoSize = true;
            this.lblCode.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCode.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblCode.Location = new System.Drawing.Point(80, 222);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(44, 20);
            this.lblCode.TabIndex = 30;
            this.lblCode.Text = "Code";
            this.lblCode.Visible = false;
            // 
            // lblQuantity
            // 
            this.lblQuantity.AutoSize = true;
            this.lblQuantity.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuantity.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblQuantity.Location = new System.Drawing.Point(495, 287);
            this.lblQuantity.Name = "lblQuantity";
            this.lblQuantity.Size = new System.Drawing.Size(132, 20);
            this.lblQuantity.TabIndex = 31;
            this.lblQuantity.Text = "Available Quantity";
            this.lblQuantity.Visible = false;
            // 
            // lblSection
            // 
            this.lblSection.AutoSize = true;
            this.lblSection.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSection.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblSection.Location = new System.Drawing.Point(314, 287);
            this.lblSection.Name = "lblSection";
            this.lblSection.Size = new System.Drawing.Size(58, 20);
            this.lblSection.TabIndex = 32;
            this.lblSection.Text = "Section";
            this.lblSection.Visible = false;
            // 
            // lblRate
            // 
            this.lblRate.AutoSize = true;
            this.lblRate.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblRate.Location = new System.Drawing.Point(745, 287);
            this.lblRate.Name = "lblRate";
            this.lblRate.Size = new System.Drawing.Size(72, 20);
            this.lblRate.TabIndex = 34;
            this.lblRate.Text = "Unit Rate";
            this.lblRate.Visible = false;
            // 
            // numericUpDownQuantity
            // 
            this.numericUpDownQuantity.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.numericUpDownQuantity.Location = new System.Drawing.Point(78, 378);
            this.numericUpDownQuantity.Name = "numericUpDownQuantity";
            this.numericUpDownQuantity.Size = new System.Drawing.Size(122, 24);
            this.numericUpDownQuantity.TabIndex = 36;
            // 
            // lblEnterQuantity
            // 
            this.lblEnterQuantity.AutoSize = true;
            this.lblEnterQuantity.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEnterQuantity.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblEnterQuantity.Location = new System.Drawing.Point(73, 349);
            this.lblEnterQuantity.Name = "lblEnterQuantity";
            this.lblEnterQuantity.Size = new System.Drawing.Size(122, 22);
            this.lblEnterQuantity.TabIndex = 37;
            this.lblEnterQuantity.Text = "Enter Quantity";
            // 
            // btnAdd
            // 
            this.btnAdd.BackColor = System.Drawing.Color.MidnightBlue;
            this.btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.75F, System.Drawing.FontStyle.Bold);
            this.btnAdd.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnAdd.Location = new System.Drawing.Point(733, 367);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(84, 35);
            this.btnAdd.TabIndex = 38;
            this.btnAdd.Text = "Add";
            this.btnAdd.UseVisualStyleBackColor = false;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label11.Location = new System.Drawing.Point(252, 287);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(16, 20);
            this.label11.TabIndex = 39;
            this.label11.Text = "|";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label12.Location = new System.Drawing.Point(155, 222);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(16, 20);
            this.label12.TabIndex = 40;
            this.label12.Text = "|";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label14.Location = new System.Drawing.Point(691, 287);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(16, 20);
            this.label14.TabIndex = 42;
            this.label14.Text = "|";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Palatino Linotype", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label15.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label15.Location = new System.Drawing.Point(455, 287);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(16, 20);
            this.label15.TabIndex = 43;
            this.label15.Text = "|";
            // 
            // btnSearch
            // 
            this.btnSearch.BackColor = System.Drawing.Color.Firebrick;
            this.btnSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.btnSearch.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSearch.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.75F, System.Drawing.FontStyle.Bold);
            this.btnSearch.ForeColor = System.Drawing.Color.White;
            this.btnSearch.Location = new System.Drawing.Point(472, 160);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(139, 31);
            this.btnSearch.TabIndex = 45;
            this.btnSearch.Text = "Search";
            this.btnSearch.UseVisualStyleBackColor = false;
            this.btnSearch.Click += new System.EventHandler(this.button1_Click);
            // 
            // dataGridViewBillItems
            // 
            this.dataGridViewBillItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridViewBillItems.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.DisplayedCells;
            this.dataGridViewBillItems.BackgroundColor = System.Drawing.Color.WhiteSmoke;
            this.dataGridViewBillItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridViewBillItems.GridColor = System.Drawing.Color.LightGray;
            this.dataGridViewBillItems.Location = new System.Drawing.Point(76, 429);
            this.dataGridViewBillItems.Name = "dataGridViewBillItems";
            this.dataGridViewBillItems.Size = new System.Drawing.Size(741, 171);
            this.dataGridViewBillItems.TabIndex = 46;
            this.dataGridViewBillItems.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridViewBillItems_CellContentClick);
            // 
            // lblProjectName
            // 
            this.lblProjectName.AutoSize = true;
            this.lblProjectName.Font = new System.Drawing.Font("Palatino Linotype", 14.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblProjectName.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblProjectName.Location = new System.Drawing.Point(700, 80);
            this.lblProjectName.Name = "lblProjectName";
            this.lblProjectName.Size = new System.Drawing.Size(117, 26);
            this.lblProjectName.TabIndex = 47;
            this.lblProjectName.Text = "Project Name";
            // 
            // btnGenrateBill
            // 
            this.btnGenrateBill.BackColor = System.Drawing.Color.Firebrick;
            this.btnGenrateBill.Font = new System.Drawing.Font("Microsoft Sans Serif", 12.75F, System.Drawing.FontStyle.Bold);
            this.btnGenrateBill.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnGenrateBill.Location = new System.Drawing.Point(256, 606);
            this.btnGenrateBill.Name = "btnGenrateBill";
            this.btnGenrateBill.Size = new System.Drawing.Size(391, 48);
            this.btnGenrateBill.TabIndex = 48;
            this.btnGenrateBill.Text = "Generate Bill";
            this.btnGenrateBill.UseVisualStyleBackColor = false;
            this.btnGenrateBill.Click += new System.EventHandler(this.btnGenrateBill_Click);
            // 
            // rbSearchbycode
            // 
            this.rbSearchbycode.AutoSize = true;
            this.rbSearchbycode.Font = new System.Drawing.Font("Perpetua", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbSearchbycode.ForeColor = System.Drawing.Color.MidnightBlue;
            this.rbSearchbycode.Location = new System.Drawing.Point(86, 160);
            this.rbSearchbycode.Name = "rbSearchbycode";
            this.rbSearchbycode.Size = new System.Drawing.Size(106, 21);
            this.rbSearchbycode.TabIndex = 49;
            this.rbSearchbycode.TabStop = true;
            this.rbSearchbycode.Text = "Search by code";
            this.rbSearchbycode.UseVisualStyleBackColor = true;
            // 
            // rbSearchbyDescription
            // 
            this.rbSearchbyDescription.AutoSize = true;
            this.rbSearchbyDescription.Font = new System.Drawing.Font("Perpetua", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rbSearchbyDescription.ForeColor = System.Drawing.Color.MidnightBlue;
            this.rbSearchbyDescription.Location = new System.Drawing.Point(213, 160);
            this.rbSearchbyDescription.Name = "rbSearchbyDescription";
            this.rbSearchbyDescription.Size = new System.Drawing.Size(143, 21);
            this.rbSearchbyDescription.TabIndex = 50;
            this.rbSearchbyDescription.TabStop = true;
            this.rbSearchbyDescription.Text = "Search by Description";
            this.rbSearchbyDescription.UseVisualStyleBackColor = true;
            // 
            // dropdownSection
            // 
            this.dropdownSection.ForeColor = System.Drawing.Color.MidnightBlue;
            this.dropdownSection.FormattingEnabled = true;
            this.dropdownSection.Location = new System.Drawing.Point(490, 119);
            this.dropdownSection.Name = "dropdownSection";
            this.dropdownSection.Size = new System.Drawing.Size(121, 21);
            this.dropdownSection.TabIndex = 51;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Palatino Linotype", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.IndianRed;
            this.label7.Location = new System.Drawing.Point(745, 267);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(62, 17);
            this.label7.TabIndex = 58;
            this.label7.Text = "Unit Rate";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Palatino Linotype", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.Color.IndianRed;
            this.label10.Location = new System.Drawing.Point(314, 267);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(48, 17);
            this.label10.TabIndex = 56;
            this.label10.Text = "Section";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("Palatino Linotype", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label16.ForeColor = System.Drawing.Color.IndianRed;
            this.label16.Location = new System.Drawing.Point(495, 267);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(115, 17);
            this.label16.TabIndex = 55;
            this.label16.Text = "Available Quantity";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("Palatino Linotype", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label17.ForeColor = System.Drawing.Color.IndianRed;
            this.label17.Location = new System.Drawing.Point(80, 202);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(35, 17);
            this.label17.TabIndex = 54;
            this.label17.Text = "Code";
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Palatino Linotype", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.ForeColor = System.Drawing.Color.IndianRed;
            this.label18.Location = new System.Drawing.Point(80, 267);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(58, 17);
            this.label18.TabIndex = 53;
            this.label18.Text = "Category";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Palatino Linotype", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.ForeColor = System.Drawing.Color.IndianRed;
            this.label19.Location = new System.Drawing.Point(197, 202);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(71, 17);
            this.label19.TabIndex = 52;
            this.label19.Text = "Description";
            // 
            // txtBillID
            // 
            this.txtBillID.ForeColor = System.Drawing.Color.MidnightBlue;
            this.txtBillID.Location = new System.Drawing.Point(450, 367);
            this.txtBillID.Multiline = true;
            this.txtBillID.Name = "txtBillID";
            this.txtBillID.Size = new System.Drawing.Size(161, 22);
            this.txtBillID.TabIndex = 59;
            this.txtBillID.Visible = false;
            // 
            // lblBillID
            // 
            this.lblBillID.AutoSize = true;
            this.lblBillID.Font = new System.Drawing.Font("Palatino Linotype", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBillID.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblBillID.Location = new System.Drawing.Point(340, 367);
            this.lblBillID.Name = "lblBillID";
            this.lblBillID.Size = new System.Drawing.Size(104, 22);
            this.lblBillID.TabIndex = 60;
            this.lblBillID.Text = "Enter Bill ID";
            this.lblBillID.Visible = false;
            // 
            // lblunique
            // 
            this.lblunique.AutoSize = true;
            this.lblunique.Font = new System.Drawing.Font("Arial Rounded MT Bold", 8.25F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblunique.ForeColor = System.Drawing.Color.Firebrick;
            this.lblunique.Location = new System.Drawing.Point(447, 392);
            this.lblunique.Name = "lblunique";
            this.lblunique.Size = new System.Drawing.Size(183, 12);
            this.lblunique.TabIndex = 61;
            this.lblunique.Text = "* Bill ID should be unique always";
            this.lblunique.Visible = false;
            // 
            // generatebill
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.ClientSize = new System.Drawing.Size(886, 679);
            this.Controls.Add(this.lblunique);
            this.Controls.Add(this.lblBillID);
            this.Controls.Add(this.txtBillID);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label16);
            this.Controls.Add(this.label17);
            this.Controls.Add(this.label18);
            this.Controls.Add(this.label19);
            this.Controls.Add(this.dropdownSection);
            this.Controls.Add(this.rbSearchbyDescription);
            this.Controls.Add(this.rbSearchbycode);
            this.Controls.Add(this.btnGenrateBill);
            this.Controls.Add(this.lblProjectName);
            this.Controls.Add(this.dataGridViewBillItems);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.lblEnterQuantity);
            this.Controls.Add(this.numericUpDownQuantity);
            this.Controls.Add(this.lblRate);
            this.Controls.Add(this.lblSection);
            this.Controls.Add(this.lblQuantity);
            this.Controls.Add(this.lblCode);
            this.Controls.Add(this.txtCodeSearch);
            this.Controls.Add(this.lblCategory);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "generatebill";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Construction Billing & BOQ Compliance System";
            this.Load += new System.EventHandler(this.generatebill_Load);
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownQuantity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewBillItems)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtCodeSearch;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.Label lblSection;
        private System.Windows.Forms.Label lblRate;
        private System.Windows.Forms.NumericUpDown numericUpDownQuantity;
        private System.Windows.Forms.Label lblEnterQuantity;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.DataGridView dataGridViewBillItems;
        private System.Windows.Forms.Label lblProjectName;
        private System.Windows.Forms.Button btnGenrateBill;
        private System.Windows.Forms.RadioButton rbSearchbycode;
        private System.Windows.Forms.RadioButton rbSearchbyDescription;
        private System.Windows.Forms.ComboBox dropdownSection;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.TextBox txtBillID;
        private System.Windows.Forms.Label lblBillID;
        private System.Windows.Forms.Label lblunique;
    }
}