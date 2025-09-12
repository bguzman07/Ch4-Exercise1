namespace InvoiceTotal
{
    partial class frmInvoiceTotal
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
            txtEnterSubtotal = new TextBox();
            label2 = new Label();
            txtDiscountPct = new TextBox();
            label3 = new Label();
            txtDiscountAmt = new TextBox();
            label4 = new Label();
            txtTotal = new TextBox();
            btnCalculate = new Button();
            btnExit = new Button();
            labelSubtotal = new Label();
            txtSubtotal = new TextBox();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            txtInvoiceNum = new TextBox();
            txtInvoiceTotal = new TextBox();
            txtInvoiceAvg = new TextBox();
            button1 = new Button();
            txtSmInvoice = new TextBox();
            txtLgInvoice = new TextBox();
            label5 = new Label();
            label9 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(24, 24);
            label1.Name = "label1";
            label1.Size = new Size(106, 20);
            label1.TabIndex = 0;
            label1.Text = "Enter &Subtotal:";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtEnterSubtotal
            // 
            txtEnterSubtotal.Location = new Point(150, 20);
            txtEnterSubtotal.Margin = new Padding(3, 4, 3, 4);
            txtEnterSubtotal.Name = "txtEnterSubtotal";
            txtEnterSubtotal.Size = new Size(114, 27);
            txtEnterSubtotal.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(24, 103);
            label2.Name = "label2";
            label2.Size = new Size(122, 20);
            label2.TabIndex = 2;
            label2.Text = "Discount Percent:";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDiscountPct
            // 
            txtDiscountPct.Location = new Point(150, 99);
            txtDiscountPct.Margin = new Padding(3, 4, 3, 4);
            txtDiscountPct.Name = "txtDiscountPct";
            txtDiscountPct.ReadOnly = true;
            txtDiscountPct.Size = new Size(114, 27);
            txtDiscountPct.TabIndex = 3;
            txtDiscountPct.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(24, 141);
            label3.Name = "label3";
            label3.Size = new Size(127, 20);
            label3.TabIndex = 4;
            label3.Text = "Discount Amount:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtDiscountAmt
            // 
            txtDiscountAmt.Location = new Point(150, 137);
            txtDiscountAmt.Margin = new Padding(3, 4, 3, 4);
            txtDiscountAmt.Name = "txtDiscountAmt";
            txtDiscountAmt.ReadOnly = true;
            txtDiscountAmt.Size = new Size(114, 27);
            txtDiscountAmt.TabIndex = 5;
            txtDiscountAmt.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(24, 180);
            label4.Name = "label4";
            label4.Size = new Size(45, 20);
            label4.TabIndex = 6;
            label4.Text = "Total:";
            label4.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(150, 176);
            txtTotal.Margin = new Padding(3, 4, 3, 4);
            txtTotal.Name = "txtTotal";
            txtTotal.ReadOnly = true;
            txtTotal.Size = new Size(114, 27);
            txtTotal.TabIndex = 7;
            txtTotal.TabStop = false;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(292, 305);
            btnCalculate.Margin = new Padding(3, 4, 3, 4);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(86, 31);
            btnCalculate.TabIndex = 2;
            btnCalculate.Text = "&Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(497, 305);
            btnExit.Margin = new Padding(3, 4, 3, 4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(86, 31);
            btnExit.TabIndex = 3;
            btnExit.Text = "E&xit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // labelSubtotal
            // 
            labelSubtotal.AutoSize = true;
            labelSubtotal.Location = new Point(24, 64);
            labelSubtotal.Name = "labelSubtotal";
            labelSubtotal.Size = new Size(68, 20);
            labelSubtotal.TabIndex = 8;
            labelSubtotal.Text = "Subtotal:";
            // 
            // txtSubtotal
            // 
            txtSubtotal.BackColor = SystemColors.Control;
            txtSubtotal.Location = new Point(150, 61);
            txtSubtotal.Name = "txtSubtotal";
            txtSubtotal.Size = new Size(114, 27);
            txtSubtotal.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(302, 64);
            label6.Name = "label6";
            label6.Size = new Size(141, 20);
            label6.TabIndex = 10;
            label6.Text = "Number of invoices:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(302, 103);
            label7.Name = "label7";
            label7.Size = new Size(120, 20);
            label7.TabIndex = 11;
            label7.Text = "Total of invoices:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(302, 141);
            label8.Name = "label8";
            label8.Size = new Size(142, 20);
            label8.TabIndex = 12;
            label8.Text = "Average of invoices:";
            // 
            // txtInvoiceNum
            // 
            txtInvoiceNum.Location = new Point(469, 57);
            txtInvoiceNum.Margin = new Padding(3, 4, 3, 4);
            txtInvoiceNum.Name = "txtInvoiceNum";
            txtInvoiceNum.ReadOnly = true;
            txtInvoiceNum.Size = new Size(114, 27);
            txtInvoiceNum.TabIndex = 13;
            txtInvoiceNum.TabStop = false;
            // 
            // txtInvoiceTotal
            // 
            txtInvoiceTotal.Location = new Point(469, 100);
            txtInvoiceTotal.Margin = new Padding(3, 4, 3, 4);
            txtInvoiceTotal.Name = "txtInvoiceTotal";
            txtInvoiceTotal.ReadOnly = true;
            txtInvoiceTotal.Size = new Size(114, 27);
            txtInvoiceTotal.TabIndex = 14;
            txtInvoiceTotal.TabStop = false;
            // 
            // txtInvoiceAvg
            // 
            txtInvoiceAvg.Location = new Point(469, 138);
            txtInvoiceAvg.Margin = new Padding(3, 4, 3, 4);
            txtInvoiceAvg.Name = "txtInvoiceAvg";
            txtInvoiceAvg.ReadOnly = true;
            txtInvoiceAvg.Size = new Size(114, 27);
            txtInvoiceAvg.TabIndex = 15;
            txtInvoiceAvg.TabStop = false;
            // 
            // button1
            // 
            button1.Location = new Point(395, 305);
            button1.Margin = new Padding(3, 4, 3, 4);
            button1.Name = "button1";
            button1.Size = new Size(86, 31);
            button1.TabIndex = 16;
            button1.Text = "Clear";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // txtSmInvoice
            // 
            txtSmInvoice.Location = new Point(469, 252);
            txtSmInvoice.Margin = new Padding(3, 4, 3, 4);
            txtSmInvoice.Name = "txtSmInvoice";
            txtSmInvoice.ReadOnly = true;
            txtSmInvoice.Size = new Size(114, 27);
            txtSmInvoice.TabIndex = 20;
            txtSmInvoice.TabStop = false;
            // 
            // txtLgInvoice
            // 
            txtLgInvoice.Location = new Point(469, 214);
            txtLgInvoice.Margin = new Padding(3, 4, 3, 4);
            txtLgInvoice.Name = "txtLgInvoice";
            txtLgInvoice.ReadOnly = true;
            txtLgInvoice.Size = new Size(114, 27);
            txtLgInvoice.TabIndex = 19;
            txtLgInvoice.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(302, 255);
            label5.Name = "label5";
            label5.Size = new Size(119, 20);
            label5.TabIndex = 18;
            label5.Text = "Smallest invoice:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(302, 217);
            label9.Name = "label9";
            label9.Size = new Size(111, 20);
            label9.TabIndex = 17;
            label9.Text = "Largest invoice:";
            // 
            // frmInvoiceTotal
            // 
            AcceptButton = btnCalculate;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnExit;
            ClientSize = new Size(604, 365);
            Controls.Add(txtSmInvoice);
            Controls.Add(txtLgInvoice);
            Controls.Add(label5);
            Controls.Add(label9);
            Controls.Add(button1);
            Controls.Add(txtInvoiceAvg);
            Controls.Add(txtInvoiceTotal);
            Controls.Add(txtInvoiceNum);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(txtSubtotal);
            Controls.Add(labelSubtotal);
            Controls.Add(btnExit);
            Controls.Add(btnCalculate);
            Controls.Add(txtTotal);
            Controls.Add(label4);
            Controls.Add(txtDiscountAmt);
            Controls.Add(label3);
            Controls.Add(txtDiscountPct);
            Controls.Add(label2);
            Controls.Add(txtEnterSubtotal);
            Controls.Add(label1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmInvoiceTotal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Invoice Total";
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private Label label1;
        private TextBox txtEnterSubtotal;
        private Label label2;
        private TextBox txtDiscountPct;
        private Label label3;
        private TextBox txtDiscountAmt;
        private Label label4;
        private TextBox txtTotal;
        private Button btnCalculate;
        private Button btnExit;
        private Label labelSubtotal;
        private TextBox txtSubtotal;
        private Label label6;
        private Label label7;
        private Label label8;
        private TextBox txtInvoiceNum;
        private TextBox txtInvoiceTotal;
        private TextBox txtInvoiceAvg;
        private Button button1;
        private TextBox txtSmInvoice;
        private TextBox txtLgInvoice;
        private Label label5;
        private Label label9;
    }
}