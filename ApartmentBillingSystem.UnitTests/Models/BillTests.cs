using Xunit;
using ApartmentBillingSystem.UnitTests.Models;

namespace ApartmentBillingSystem.UnitTests.Models
{
    public class BillTests
    {
        [Fact]
        public void Bill_CanBeCreated_WithDefaultValues()
        {
            // Arrange & Act
            var bill = new Bill();

            // Assert
            Assert.Equal(0, bill.Id);
            Assert.Equal(0, bill.TenantId);
            Assert.Equal(default, bill.BillingMonth);
            Assert.Equal(0m, bill.Rent);
            Assert.Equal(0m, bill.Water);
            Assert.Equal(0m, bill.Electricity);
            Assert.Equal(0m, bill.Internet);
            Assert.Equal(0m, bill.SecurityFee);
            Assert.Equal(0m, bill.OtherCharges);
            Assert.Equal(0m, bill.TotalAmount);
            Assert.False(bill.IsPaid);
            Assert.Equal(PaymentStatus.Unpaid, bill.PaymentStatus);
            Assert.Null(bill.PaymentDate);
            Assert.Equal(default, bill.DueDate);
            Assert.True(bill.CreatedDate > DateTime.MinValue);
            Assert.Null(bill.Notes);
            Assert.NotNull(bill.Payments);
            Assert.Empty(bill.Payments);
        }

        [Fact]
        public void Bill_IsOverdue_ReturnsFalse_WhenPaid()
        {
            // Arrange
            var bill = new Bill
            {
                IsPaid = true,
                DueDate = DateTime.Now.AddDays(-1) // Past due date
            };

            // Act & Assert
            Assert.False(bill.IsOverdue);
        }

        [Fact]
        public void Bill_IsOverdue_ReturnsFalse_WhenNotPaidAndNotDue()
        {
            // Arrange
            var bill = new Bill
            {
                IsPaid = false,
                DueDate = DateTime.Now.AddDays(1) // Future due date
            };

            // Act & Assert
            Assert.False(bill.IsOverdue);
        }

        [Fact]
        public void Bill_IsOverdue_ReturnsTrue_WhenNotPaidAndOverdue()
        {
            // Arrange
            var bill = new Bill
            {
                IsPaid = false,
                DueDate = DateTime.Now.AddDays(-1) // Past due date
            };

            // Act & Assert
            Assert.True(bill.IsOverdue);
        }

        [Fact]
        public void Bill_RemainingBalance_CalculatesCorrectly_WithNoPayments()
        {
            // Arrange
            var bill = new Bill
            {
                TotalAmount = 1000m
            };

            // Act & Assert
            Assert.Equal(1000m, bill.RemainingBalance);
        }

        [Fact]
        public void Bill_RemainingBalance_CalculatesCorrectly_WithPayments()
        {
            // Arrange
            var bill = new Bill
            {
                TotalAmount = 1000m,
                Payments = new List<Payment>
                {
                    new Payment { Amount = 200m },
                    new Payment { Amount = 300m }
                }
            };

            // Act & Assert
            Assert.Equal(500m, bill.RemainingBalance);
        }

        [Theory]
        [InlineData(1000.00, "2023-01-15", "Unknown - January 2023 - $1,000.00")]
        [InlineData(500.50, "2022-12-01", "Unknown - December 2022 - $500.50")]
        [InlineData(0.00, "2023-06-10", "Unknown - June 2023 - $0.00")]
        public void Bill_DisplayName_FormatsCorrectly(decimal totalAmount, string billingMonth, string expectedDisplayName)
        {
            // Arrange
            var bill = new Bill
            {
                TotalAmount = totalAmount,
                BillingMonth = DateTime.Parse(billingMonth)
            };

            // Act & Assert
            Assert.Equal(expectedDisplayName, bill.DisplayName);
        }

        [Fact]
        public void Bill_CanSetPaymentStatus()
        {
            // Arrange
            var bill = new Bill();

            // Act
            bill.PaymentStatus = PaymentStatus.Approved;

            // Assert
            Assert.Equal(PaymentStatus.Approved, bill.PaymentStatus);
        }
    }
}
