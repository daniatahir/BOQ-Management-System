namespace BOQ
{
    partial class NLQForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(NLQForm));
            this.txtQuestion = new System.Windows.Forms.TextBox();
            this.btnrun = new System.Windows.Forms.Button();
            this.lblUnderstanding = new System.Windows.Forms.Label();
            this.gridResults = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).BeginInit();
            this.SuspendLayout();
            // 
            // txtQuestion
            // 
            this.txtQuestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuestion.Location = new System.Drawing.Point(54, 61);
            this.txtQuestion.Name = "txtQuestion";
            this.txtQuestion.Size = new System.Drawing.Size(687, 21);
            this.txtQuestion.TabIndex = 0;
            // 
            // btnrun
            // 
            this.btnrun.BackColor = System.Drawing.Color.Firebrick;
            this.btnrun.Font = new System.Drawing.Font("Palatino Linotype", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnrun.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.btnrun.Location = new System.Drawing.Point(601, 87);
            this.btnrun.Name = "btnrun";
            this.btnrun.Size = new System.Drawing.Size(140, 43);
            this.btnrun.TabIndex = 1;
            this.btnrun.Text = "SEARCH";
            this.btnrun.UseVisualStyleBackColor = false;
            this.btnrun.Click += new System.EventHandler(this.button1_Click);
            // 
            // lblUnderstanding
            // 
            this.lblUnderstanding.AutoSize = true;
            this.lblUnderstanding.ForeColor = System.Drawing.Color.Red;
            this.lblUnderstanding.Location = new System.Drawing.Point(51, 130);
            this.lblUnderstanding.Name = "lblUnderstanding";
            this.lblUnderstanding.Size = new System.Drawing.Size(61, 13);
            this.lblUnderstanding.TabIndex = 2;
            this.lblUnderstanding.Text = ">>>>>>>>>";
            // 
            // gridResults
            // 
            this.gridResults.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.gridResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridResults.Location = new System.Drawing.Point(54, 181);
            this.gridResults.Name = "gridResults";
            this.gridResults.Size = new System.Drawing.Size(687, 243);
            this.gridResults.TabIndex = 3;
            this.gridResults.Visible = false;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.Green;
            this.label1.Location = new System.Drawing.Point(51, 87);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(237, 13);
            this.label1.TabIndex = 4;
            this.label1.Text = "e.g: bill for contrator X , boq for section \'structure\'";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Palatino Linotype", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label2.Location = new System.Drawing.Point(242, 8);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(335, 37);
            this.label2.TabIndex = 5;
            this.label2.Text = "You can Search Smart .. !!";
            // 
            // NLQForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.gridResults);
            this.Controls.Add(this.lblUnderstanding);
            this.Controls.Add(this.btnrun);
            this.Controls.Add(this.txtQuestion);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "NLQForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Construction Billing & BOQ Compliance System";
            ((System.ComponentModel.ISupportInitialize)(this.gridResults)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtQuestion;
        private System.Windows.Forms.Button btnrun;
        private System.Windows.Forms.Label lblUnderstanding;
        private System.Windows.Forms.DataGridView gridResults;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}