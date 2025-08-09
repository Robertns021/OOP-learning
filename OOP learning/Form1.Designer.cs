namespace OOP_learning
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ownerTxt = new System.Windows.Forms.TextBox();
            this.amountNum = new System.Windows.Forms.NumericUpDown();
            this.bankGrid = new System.Windows.Forms.DataGridView();
            this.createBtn = new System.Windows.Forms.Button();
            this.addBtn = new System.Windows.Forms.Button();
            this.withdrawBtn = new System.Windows.Forms.Button();
            this.ownerLbl = new System.Windows.Forms.Label();
            this.amountLbl = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.amountNum)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bankGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // ownerTxt
            // 
            this.ownerTxt.Location = new System.Drawing.Point(72, 25);
            this.ownerTxt.Name = "ownerTxt";
            this.ownerTxt.Size = new System.Drawing.Size(125, 23);
            this.ownerTxt.TabIndex = 0;
            // 
            // amountNum
            // 
            this.amountNum.Location = new System.Drawing.Point(72, 86);
            this.amountNum.Name = "amountNum";
            this.amountNum.Size = new System.Drawing.Size(125, 23);
            this.amountNum.TabIndex = 1;
            // 
            // bankGrid
            // 
            this.bankGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.bankGrid.Location = new System.Drawing.Point(224, 25);
            this.bankGrid.Name = "bankGrid";
            this.bankGrid.RowTemplate.Height = 25;
            this.bankGrid.Size = new System.Drawing.Size(240, 150);
            this.bankGrid.TabIndex = 2;
            // 
            // createBtn
            // 
            this.createBtn.Location = new System.Drawing.Point(91, 54);
            this.createBtn.Name = "createBtn";
            this.createBtn.Size = new System.Drawing.Size(84, 26);
            this.createBtn.TabIndex = 3;
            this.createBtn.Text = "Create";
            this.createBtn.UseVisualStyleBackColor = true;
            this.createBtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // addBtn
            // 
            this.addBtn.Location = new System.Drawing.Point(224, 181);
            this.addBtn.Name = "addBtn";
            this.addBtn.Size = new System.Drawing.Size(81, 26);
            this.addBtn.TabIndex = 4;
            this.addBtn.Text = "Deposit";
            this.addBtn.UseVisualStyleBackColor = true;
            // 
            // withdrawBtn
            // 
            this.withdrawBtn.Location = new System.Drawing.Point(383, 181);
            this.withdrawBtn.Name = "withdrawBtn";
            this.withdrawBtn.Size = new System.Drawing.Size(81, 26);
            this.withdrawBtn.TabIndex = 5;
            this.withdrawBtn.Text = "Withdraw";
            this.withdrawBtn.UseVisualStyleBackColor = true;
            // 
            // ownerLbl
            // 
            this.ownerLbl.AutoSize = true;
            this.ownerLbl.Location = new System.Drawing.Point(21, 28);
            this.ownerLbl.Name = "ownerLbl";
            this.ownerLbl.Size = new System.Drawing.Size(45, 15);
            this.ownerLbl.TabIndex = 6;
            this.ownerLbl.Text = "Owner:";
            // 
            // amountLbl
            // 
            this.amountLbl.AutoSize = true;
            this.amountLbl.Location = new System.Drawing.Point(12, 88);
            this.amountLbl.Name = "amountLbl";
            this.amountLbl.Size = new System.Drawing.Size(54, 15);
            this.amountLbl.TabIndex = 7;
            this.amountLbl.Text = "Amount:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(480, 227);
            this.Controls.Add(this.amountLbl);
            this.Controls.Add(this.ownerLbl);
            this.Controls.Add(this.withdrawBtn);
            this.Controls.Add(this.addBtn);
            this.Controls.Add(this.createBtn);
            this.Controls.Add(this.bankGrid);
            this.Controls.Add(this.amountNum);
            this.Controls.Add(this.ownerTxt);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.amountNum)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bankGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private TextBox ownerTxt;
        private NumericUpDown amountNum;
        private DataGridView bankGrid;
        private Button createBtn;
        private Button addBtn;
        private Button withdrawBtn;
        private Label ownerLbl;
        private Label amountLbl;
    }
}