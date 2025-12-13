using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApartmentBillingSystem.UnitTests.Models
{
    public class Apartment
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Room Number")]
        public string RoomNumber { get; set; } = string.Empty;

        [Display(Name = "Floor")]
        public int Floor { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Rent Amount")]
        public decimal RentAmount { get; set; }

        [Display(Name = "Is Occupied")]
        public bool IsOccupied { get; set; } = false;

        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Image URL")]
        public string? ImageUrl { get; set; }

        [Display(Name = "Room Type")]
        public string RoomType { get; set; } = "Single Room"; // Default
    }
}
