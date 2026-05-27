namespace MzansiTechPayrollSystem
{
    partial class frmPayroll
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
            lblHeading = new Label();
            grpInput = new GroupBox();
            txtDependents = new TextBox();
            lblDependents = new Label();
            txtHours = new TextBox();
            lblHours = new Label();
            lblName = new Label();
            txtName = new TextBox();
            grpOutput = new GroupBox();
            txtNetPay = new TextBox();
            lblNetPay = new Label();
            txtTotalDeductions = new TextBox();
            lblTotalDeductions = new Label();
            txtMembership = new TextBox();
            lblMembership = new Label();
            txtPAYE = new TextBox();
            lblPAYE = new Label();
            txtUIF = new TextBox();
            lblUIF = new Label();
            txtGrossPay = new TextBox();
            lblGrossPay = new Label();
            btnCalculate = new Button();
            btnReset = new Button();
            btnExit = new Button();
            grpInput.SuspendLayout();
            grpOutput.SuspendLayout();
            SuspendLayout();
            // 
            // lblHeading
            // 
            lblHeading.Font = new Font("Microsoft Sans Serif", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblHeading.Location = new Point(154, 20);
            lblHeading.Name = "lblHeading";
            lblHeading.Size = new Size(475, 25);
            lblHeading.TabIndex = 0;
            lblHeading.Text = "MZANSI TECH CONTRACTORS PAYROLL SYSTEM";
            lblHeading.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpInput
            // 
            grpInput.Controls.Add(txtDependents);
            grpInput.Controls.Add(lblDependents);
            grpInput.Controls.Add(txtHours);
            grpInput.Controls.Add(lblHours);
            grpInput.Controls.Add(lblName);
            grpInput.Controls.Add(txtName);
            grpInput.Location = new Point(43, 93);
            grpInput.Name = "grpInput";
            grpInput.Size = new Size(326, 225);
            grpInput.TabIndex = 1;
            grpInput.TabStop = false;
            grpInput.Text = "Contractor Details";
            // 
            // txtDependents
            // 
            txtDependents.Location = new Point(195, 149);
            txtDependents.Name = "txtDependents";
            txtDependents.Size = new Size(125, 27);
            txtDependents.TabIndex = 5;
            // 
            // lblDependents
            // 
            lblDependents.AutoSize = true;
            lblDependents.Location = new Point(16, 153);
            lblDependents.Name = "lblDependents";
            lblDependents.Size = new Size(165, 20);
            lblDependents.TabIndex = 4;
            lblDependents.Text = "Number of Dependents";
            // 
            // txtHours
            // 
            txtHours.Location = new Point(195, 101);
            txtHours.Name = "txtHours";
            txtHours.Size = new Size(125, 27);
            txtHours.TabIndex = 3;
            // 
            // lblHours
            // 
            lblHours.AutoSize = true;
            lblHours.Location = new Point(30, 104);
            lblHours.Name = "lblHours";
            lblHours.Size = new Size(103, 20);
            lblHours.TabIndex = 2;
            lblHours.Text = "Hours Worked";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(22, 48);
            lblName.Name = "lblName";
            lblName.Size = new Size(123, 20);
            lblName.TabIndex = 1;
            lblName.Text = "Contractor Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(195, 48);
            txtName.Name = "txtName";
            txtName.Size = new Size(125, 27);
            txtName.TabIndex = 0;
            txtName.TextChanged += txtName_TextChanged;
            // 
            // grpOutput
            // 
            grpOutput.Controls.Add(txtNetPay);
            grpOutput.Controls.Add(lblNetPay);
            grpOutput.Controls.Add(txtTotalDeductions);
            grpOutput.Controls.Add(lblTotalDeductions);
            grpOutput.Controls.Add(txtMembership);
            grpOutput.Controls.Add(lblMembership);
            grpOutput.Controls.Add(txtPAYE);
            grpOutput.Controls.Add(lblPAYE);
            grpOutput.Controls.Add(txtUIF);
            grpOutput.Controls.Add(lblUIF);
            grpOutput.Controls.Add(txtGrossPay);
            grpOutput.Controls.Add(lblGrossPay);
            grpOutput.Location = new Point(439, 93);
            grpOutput.Name = "grpOutput";
            grpOutput.Size = new Size(268, 308);
            grpOutput.TabIndex = 2;
            grpOutput.TabStop = false;
            grpOutput.Text = "Payroll Results";
            // 
            // txtNetPay
            // 
            txtNetPay.Location = new Point(137, 270);
            txtNetPay.Name = "txtNetPay";
            txtNetPay.ReadOnly = true;
            txtNetPay.Size = new Size(125, 27);
            txtNetPay.TabIndex = 11;
            // 
            // lblNetPay
            // 
            lblNetPay.AutoSize = true;
            lblNetPay.Location = new Point(28, 277);
            lblNetPay.Name = "lblNetPay";
            lblNetPay.Size = new Size(59, 20);
            lblNetPay.TabIndex = 10;
            lblNetPay.Text = "Net Pay";
            // 
            // txtTotalDeductions
            // 
            txtTotalDeductions.Location = new Point(137, 226);
            txtTotalDeductions.Name = "txtTotalDeductions";
            txtTotalDeductions.ReadOnly = true;
            txtTotalDeductions.Size = new Size(125, 27);
            txtTotalDeductions.TabIndex = 9;
            // 
            // lblTotalDeductions
            // 
            lblTotalDeductions.AutoSize = true;
            lblTotalDeductions.Location = new Point(6, 233);
            lblTotalDeductions.Name = "lblTotalDeductions";
            lblTotalDeductions.Size = new Size(121, 20);
            lblTotalDeductions.TabIndex = 8;
            lblTotalDeductions.Text = "Total Deductions";
            // 
            // txtMembership
            // 
            txtMembership.Location = new Point(137, 186);
            txtMembership.Name = "txtMembership";
            txtMembership.ReadOnly = true;
            txtMembership.Size = new Size(125, 27);
            txtMembership.TabIndex = 7;
            // 
            // lblMembership
            // 
            lblMembership.AutoSize = true;
            lblMembership.Location = new Point(15, 193);
            lblMembership.Name = "lblMembership";
            lblMembership.Size = new Size(119, 20);
            lblMembership.TabIndex = 6;
            lblMembership.Text = "Membership Fee";
            // 
            // txtPAYE
            // 
            txtPAYE.Location = new Point(137, 142);
            txtPAYE.Name = "txtPAYE";
            txtPAYE.ReadOnly = true;
            txtPAYE.Size = new Size(125, 27);
            txtPAYE.TabIndex = 5;
            // 
            // lblPAYE
            // 
            lblPAYE.AutoSize = true;
            lblPAYE.Location = new Point(15, 149);
            lblPAYE.Name = "lblPAYE";
            lblPAYE.Size = new Size(114, 20);
            lblPAYE.TabIndex = 4;
            lblPAYE.Text = "PAYE Deduction";
            // 
            // txtUIF
            // 
            txtUIF.Location = new Point(137, 90);
            txtUIF.Name = "txtUIF";
            txtUIF.ReadOnly = true;
            txtUIF.Size = new Size(125, 27);
            txtUIF.TabIndex = 3;
            // 
            // lblUIF
            // 
            lblUIF.AutoSize = true;
            lblUIF.Location = new Point(15, 97);
            lblUIF.Name = "lblUIF";
            lblUIF.Size = new Size(103, 20);
            lblUIF.TabIndex = 2;
            lblUIF.Text = "UIF Deduction";
            // 
            // txtGrossPay
            // 
            txtGrossPay.Location = new Point(137, 37);
            txtGrossPay.Name = "txtGrossPay";
            txtGrossPay.ReadOnly = true;
            txtGrossPay.Size = new Size(125, 27);
            txtGrossPay.TabIndex = 1;
            txtGrossPay.TextChanged += textBox1_TextChanged;
            // 
            // lblGrossPay
            // 
            lblGrossPay.AutoSize = true;
            lblGrossPay.Location = new Point(15, 44);
            lblGrossPay.Name = "lblGrossPay";
            lblGrossPay.RightToLeft = RightToLeft.No;
            lblGrossPay.Size = new Size(71, 20);
            lblGrossPay.TabIndex = 0;
            lblGrossPay.Text = "Gross Pay";
            lblGrossPay.Click += lblGrossPay_Click;
            // 
            // btnCalculate
            // 
            btnCalculate.Location = new Point(43, 347);
            btnCalculate.Name = "btnCalculate";
            btnCalculate.Size = new Size(94, 29);
            btnCalculate.TabIndex = 3;
            btnCalculate.Text = "Calculate";
            btnCalculate.UseVisualStyleBackColor = true;
            btnCalculate.Click += btnCalculate_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(154, 347);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(94, 29);
            btnReset.TabIndex = 4;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(265, 347);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(94, 29);
            btnExit.TabIndex = 5;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // frmPayroll
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Gray;
            ClientSize = new Size(800, 450);
            Controls.Add(btnExit);
            Controls.Add(btnReset);
            Controls.Add(btnCalculate);
            Controls.Add(grpOutput);
            Controls.Add(grpInput);
            Controls.Add(lblHeading);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MinimizeBox = false;
            Name = "frmPayroll";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mzansi Tech Contractors Payroll System";
            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();
            grpOutput.ResumeLayout(false);
            grpOutput.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblHeading;
        private GroupBox grpInput;
        private Label lblName;
        private TextBox txtName;
        private TextBox txtDependents;
        private Label lblDependents;
        private TextBox txtHours;
        private Label lblHours;
        private Label label1;
        private GroupBox grpOutput;
        private Label lblUIF;
        private TextBox txtGrossPay;
        private Label lblGrossPay;
        private Label lblMembership;
        private TextBox txtPAYE;
        private Label lblPAYE;
        private TextBox txtUIF;
        private TextBox txtTotalDeductions;
        private Label lblTotalDeductions;
        private TextBox txtMembership;
        private TextBox txtNetPay;
        private Label lblNetPay;
        private Button btnCalculate;
        private Button btnReset;
        private Button btnExit;
    }
}
