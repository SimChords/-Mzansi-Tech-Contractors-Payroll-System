using System;

namespace MzansiTechPayrollSystem
{
    public class payrollCalculator
    {
        private const decimal HourlyRate = 950m;

        // Gross Pay Calculation
        public decimal CalculateGrossPay(decimal hoursWorked)
        {
            return hoursWorked * HourlyRate;
        }

        //UIF Deduction Calculation(1%)

        public decimal CalculateUIF(decimal grossPay)
        {
            return grossPay * 0.01m;
        }

        // Membership Fee (13%)

        public decimal CalculateMembershipFee(decimal grossPay)
        {
            return grossPay * 0.13m;
        }

        // PAYE Deduction 

        public decimal CalculatePAYE(decimal grossPay, int dependents)
        {
            decimal dependentRelief =
                grossPay * 0.0575m * dependents;
            return (grossPay - dependentRelief) * 0.25m;
        }

        // Total Deductions
        public decimal CalculateTotalDeductions(decimal grossPay, int dependents)
        {
            decimal uif = CalculateUIF(grossPay);
            decimal membershipFee = CalculateMembershipFee(grossPay);
            decimal paye = CalculatePAYE(grossPay, dependents);

            return uif + membershipFee + paye;
        }

        // Net Pay

        public decimal CalculateNetPay(decimal grossPay, int dependents)
        {
            decimal totalDeductions =
                CalculateTotalDeductions(grossPay, dependents);

            return grossPay - totalDeductions;
        }


    }
}

