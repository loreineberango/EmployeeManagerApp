using System;
using EmployeeManagerApp.Models;
using NUnit.Framework;

namespace EmployeeManagerApp.Tests
{
    [TestFixture]
    public class EmployeeTests
    {
        [Test]
        public void CalculateAnnualBonus_ValidSalary_ReturnsTenPercent()
        {
            var employee = new Employee { FullName = "Juan Dela Cruz", Department = "IT", Salary = 50000m };

            var bonus = employee.CalculateAnnualBonus();

            Assert.That(bonus, Is.EqualTo(5000m));
        }

        [Test]
        public void CalculateAnnualBonus_ZeroSalary_ReturnsZero()
        {
            var employee = new Employee { FullName = "Maria Santos", Department = "HR", Salary = 0m };

            var bonus = employee.CalculateAnnualBonus();

            Assert.That(bonus, Is.EqualTo(0m));
        }

        [Test]
        public void CalculateAnnualBonus_NegativeSalary_ThrowsArgumentException()
        {
            var employee = new Employee { FullName = "Test User", Department = "QA", Salary = -100m };

            Assert.Throws<ArgumentException>(() => employee.CalculateAnnualBonus());
        }
    }
}