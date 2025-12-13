using Xunit;
using ApartmentBillingSystem.UnitTests.Models;

namespace ApartmentBillingSystem.UnitTests.Models
{
    public class ApartmentTests
    {
        [Fact]
        public void Apartment_CanBeCreated_WithDefaultValues()
        {
            // Arrange & Act
            var apartment = new Apartment();

            // Assert
            Assert.Equal(0, apartment.Id);
            Assert.Equal(string.Empty, apartment.RoomNumber);
            Assert.Equal(0, apartment.Floor);
            Assert.Equal(0m, apartment.RentAmount);
            Assert.False(apartment.IsOccupied);
            Assert.Null(apartment.Description);
            Assert.Null(apartment.ImageUrl);
            Assert.Equal("Single Room", apartment.RoomType);
        }

        [Fact]
        public void Apartment_CanSetProperties()
        {
            // Arrange
            var apartment = new Apartment();

            // Act
            apartment.Id = 1;
            apartment.RoomNumber = "A101";
            apartment.Floor = 1;
            apartment.RentAmount = 500m;
            apartment.IsOccupied = true;
            apartment.Description = "Cozy single room";
            apartment.ImageUrl = "https://example.com/image.jpg";
            apartment.RoomType = "Studio";

            // Assert
            Assert.Equal(1, apartment.Id);
            Assert.Equal("A101", apartment.RoomNumber);
            Assert.Equal(1, apartment.Floor);
            Assert.Equal(500m, apartment.RentAmount);
            Assert.True(apartment.IsOccupied);
            Assert.Equal("Cozy single room", apartment.Description);
            Assert.Equal("https://example.com/image.jpg", apartment.ImageUrl);
            Assert.Equal("Studio", apartment.RoomType);
        }

        [Theory]
        [InlineData("A101", 1, 500.00)]
        [InlineData("B205", 2, 750.50)]
        [InlineData("C301", 3, 1200.75)]
        public void Apartment_AcceptsValidData(string roomNumber, int floor, decimal rentAmount)
        {
            // Arrange & Act
            var apartment = new Apartment
            {
                RoomNumber = roomNumber,
                Floor = floor,
                RentAmount = rentAmount
            };

            // Assert
            Assert.Equal(roomNumber, apartment.RoomNumber);
            Assert.Equal(floor, apartment.Floor);
            Assert.Equal(rentAmount, apartment.RentAmount);
        }
    }
}
