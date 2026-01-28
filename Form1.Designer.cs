namespace OOP_Training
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
            label1 = new Label();
            OwnerTxt = new TextBox();
            AmountNum = new NumericUpDown();
            BankAccountGrid = new DataGridView();
            DepositBtn = new Button();
            WithdrawBtn = new Button();
            CreataAccountBtn = new Button();
            label2 = new Label();
            Interest = new Label();
            InterestRateNum = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)AmountNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)InterestRateNum).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(40, 39);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(89, 32);
            label1.TabIndex = 0;
            label1.Text = "Owner:";
            // 
            // OwnerTxt
            // 
            OwnerTxt.Location = new Point(183, 36);
            OwnerTxt.Margin = new Padding(5, 6, 5, 6);
            OwnerTxt.Name = "OwnerTxt";
            OwnerTxt.Size = new Size(217, 35);
            OwnerTxt.TabIndex = 2;
            // 
            // AmountNum
            // 
            AmountNum.Location = new Point(183, 252);
            AmountNum.Margin = new Padding(5, 6, 5, 6);
            AmountNum.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            AmountNum.Minimum = new decimal(new int[] { 999999999, 0, 0, int.MinValue });
            AmountNum.Name = "AmountNum";
            AmountNum.Size = new Size(206, 35);
            AmountNum.TabIndex = 3;
            // 
            // BankAccountGrid
            // 
            BankAccountGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BankAccountGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BankAccountGrid.Location = new Point(442, 36);
            BankAccountGrid.Margin = new Padding(5, 6, 5, 6);
            BankAccountGrid.Name = "BankAccountGrid";
            BankAccountGrid.Size = new Size(442, 198);
            BankAccountGrid.TabIndex = 4;
            // 
            // DepositBtn
            // 
            DepositBtn.Location = new Point(442, 246);
            DepositBtn.Margin = new Padding(5, 6, 5, 6);
            DepositBtn.Name = "DepositBtn";
            DepositBtn.Size = new Size(220, 47);
            DepositBtn.TabIndex = 5;
            DepositBtn.Text = "Deposit";
            DepositBtn.UseVisualStyleBackColor = true;
            DepositBtn.Click += DepositBtn_Click;
            // 
            // WithdrawBtn
            // 
            WithdrawBtn.Location = new Point(664, 246);
            WithdrawBtn.Margin = new Padding(5, 6, 5, 6);
            WithdrawBtn.Name = "WithdrawBtn";
            WithdrawBtn.Size = new Size(220, 47);
            WithdrawBtn.TabIndex = 6;
            WithdrawBtn.Text = "Withdraw";
            WithdrawBtn.UseVisualStyleBackColor = true;
            WithdrawBtn.Click += WithdrawBtn_Click;
            // 
            // CreataAccountBtn
            // 
            CreataAccountBtn.Location = new Point(183, 150);
            CreataAccountBtn.Margin = new Padding(5, 6, 5, 6);
            CreataAccountBtn.Name = "CreataAccountBtn";
            CreataAccountBtn.Size = new Size(217, 54);
            CreataAccountBtn.TabIndex = 7;
            CreataAccountBtn.Text = "Create Account";
            CreataAccountBtn.UseVisualStyleBackColor = true;
            CreataAccountBtn.Click += CreataAccountBtn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(40, 257);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(93, 30);
            label2.TabIndex = 8;
            label2.Text = "Amount:";
            // 
            // Interest
            // 
            Interest.AutoSize = true;
            Interest.Location = new Point(40, 102);
            Interest.Name = "Interest";
            Interest.Size = new Size(166, 30);
            Interest.TabIndex = 9;
            Interest.Text = "Interest Rate (%)";
            // 
            // InterestRateNum
            // 
            InterestRateNum.Location = new Point(343, 97);
            InterestRateNum.Name = "InterestRateNum";
            InterestRateNum.Size = new Size(57, 35);
            InterestRateNum.TabIndex = 10;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(895, 316);
            Controls.Add(InterestRateNum);
            Controls.Add(Interest);
            Controls.Add(label2);
            Controls.Add(CreataAccountBtn);
            Controls.Add(WithdrawBtn);
            Controls.Add(DepositBtn);
            Controls.Add(BankAccountGrid);
            Controls.Add(AmountNum);
            Controls.Add(OwnerTxt);
            Controls.Add(label1);
            Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(5, 6, 5, 6);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)AmountNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)InterestRateNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox OwnerTxt;
        private NumericUpDown AmountNum;
        private DataGridView BankAccountGrid;
        private Button DepositBtn;
        private Button WithdrawBtn;
        private Button CreataAccountBtn;
        private Label label2;
        private Label Interest;
        private NumericUpDown InterestRateNum;
    }
}
