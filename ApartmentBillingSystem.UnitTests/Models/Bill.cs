using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ApartmentBillingSystem.UnitTests.Models
{
    public enum PaymentStatus
    {
        Unpaid = 0,
        PaymentSubmitted = 1,
        Approved = 2
    }

    public class Bill
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Tenant")]
        public int TenantId { get; set; }

        [Required]
        [Display(Name = "Billing Month")]
        [DataType(DataType.Date)]
        public DateTime BillingMonth { get; set; }

        [Display(Name = "Rent")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Rent { get; set; }

        [Display(Name = "Water")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Water { get; set; }

        [Display(Name = "Electricity")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Electricity { get; set; }

        [Display(Name = "Internet")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal Internet { get; set; }

        [Display(Name = "Security Fee")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal SecurityFee { get; set; }

        [Display(Name = "Other Charges")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal OtherCharges { get; set; }

        [Display(Name = "Total Amount")]
        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        [Display(Name = "Is Paid")]
        public bool IsPaid { get; set; } = false;

        [Display(Name = "Payment Status")]
        public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Unpaid;

        [Display(Name = "Payment Date")]
        [DataType(DataType.Date)]
        public DateTime? PaymentDate { get; set; }

        [Display(Name = "Due Date")]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Display(Name = "Created Date")]
        public DateTime CreatedDate { get; set; } = DateTime.Now;

        [StringLength(500)]
        [Display(Name = "Notes")]
        public string? Notes { get; set; }

        // Simplified for testing - removing navigation properties
        public virtual ICollection<Payment> Payments { get; set; } = new List<Payment>();

        // Calculated property
        [NotMapped]
        public bool IsOverdue => !IsPaid && DateTime.Now > DueDate;

        [NotMapped]
        public decimal RemainingBalance => TotalAmount - (Payments?.Sum(p => p.Amount) ?? 0);

        [NotMapped]
        public string DisplayName => $"Unknown - {BillingMonth:MMMM yyyy} - ${TotalAmount:N2}";
    }

    // Simplified Payment class for testing
    public class Payment
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
    }
}
