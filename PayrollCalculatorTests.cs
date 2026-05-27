using Microsoft.VisualStudio.TestTools.UnitTesting;
using MzansiTechPayrollSystem;

namespace MzansiTechPayrollSystem.Tests
{
    [TestClass]
    public class PayrollCalculatorTests
    {
        public TestContext TestContext { get; set; }

        private payrollCalculator calculator;

        [TestInitialize]
        public void Setup()
        {
            calculator = new payrollCalculator();
        }

        [TestMethod]
        [TestCategory("Gross Pay")]
        public void CalculateGrossPay_ShouldReturn38000()
        {
            Assert.AreEqual(38000m,
                calculator.CalculateGrossPay(40));
        }

        [TestMethod]
        [TestCategory("UIF")]
        public void CalculateUIFDeduction_ShouldReturn380()
        {
            Assert.AreEqual(380m,
                calculator.CalculateUIF(38000m));
        }

        [TestMethod]
        [TestCategory("Membership")]
        public void CalculateMembershipFee_ShouldReturn4940()
        {
            Assert.AreEqual(4940m,
                calculator.CalculateMembershipFee(38000m));
        }

        [TestMethod]
        [TestCategory("PAYE")]
        public void CalculatePAYE_ShouldReturn8407Point50()
        {
            Assert.AreEqual(8407.50m,
                calculator.CalculatePAYE(38000m, 2));
        }

        [TestMethod]
        [TestCategory("Net Pay")]
        public void CalculateNetPay_ShouldReturn24272Point50()
        {
            Assert.AreEqual(24272.50m,
                calculator.CalculateNetPay(38000m, 2));
        }
    }
}