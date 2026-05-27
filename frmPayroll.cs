namespace MzansiTechPayrollSystem
{
    public partial class frmPayroll : Form
    {
        public frmPayroll()
        {
            InitializeComponent();
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblGrossPay_Click(object sender, EventArgs e)
        {

        }

        private void lblName_Click(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // Validation

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter contractor name.");
                return;
            }

            if (!decimal.TryParse(txtHours.Text, out decimal hoursWorked))
            {
                MessageBox.Show("Hours worked must be numeric.");
                return;
            }

            if (hoursWorked < 0)
            {
                MessageBox.Show("Hours worked cannot be negative.");
                return;
            }

            if (!int.TryParse(txtDependents.Text, out int dependents))
            {
                MessageBox.Show("Dependents must be numeric.");
                return;
            }

            if (dependents < 0 || dependents > 10)
            {
                MessageBox.Show("Dependents must be between 0 and 10.");
                return;
            }

            // Create calculator object
            payrollCalculator calc = new payrollCalculator();

            // Calculations
            decimal grossPay = calc.CalculateGrossPay(hoursWorked);
            decimal uif = calc.CalculateUIF(grossPay);
            decimal membership = calc.CalculateMembershipFee(grossPay);
            decimal paye = calc.CalculatePAYE(grossPay, dependents);
            decimal totalDeductions = calc.CalculateTotalDeductions(grossPay, dependents);
            decimal netPay = calc.CalculateNetPay(grossPay, dependents);

            // Display results
            txtGrossPay.Text = grossPay.ToString("C");
            txtUIF.Text = uif.ToString("C");
            txtMembership.Text = membership.ToString("C");
            txtPAYE.Text = paye.ToString("C");
            txtTotalDeductions.Text = totalDeductions.ToString("C");
            txtNetPay.Text = netPay.ToString("C");
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Clear();
            txtHours.Clear();
            txtDependents.Clear();

            txtGrossPay.Clear();
            txtUIF.Clear();
            txtMembership.Clear();
            txtPAYE.Clear();
            txtTotalDeductions.Clear();
            txtNetPay.Clear();

            txtName.Focus();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
