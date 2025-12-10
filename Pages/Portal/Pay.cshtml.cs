using System.ComponentModel.DataAnnotations;
using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ApartmentBillingSystem.Pages.Portal
{
    [Authorize(Roles = "Tenant")]
    public class PayModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PayModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Bill Bill { get; set; }

        [BindProperty]
        public PaymentInputModel Input { get; set; }

        public class PaymentInputModel
        {
            [Required]
            [Display(Name = "Cardholder Name")]
            public string CardHolderName { get; set; }

            [Required]
            [StringLength(19, MinimumLength = 13, ErrorMessage = "Card number must be between 13-19 digits")]
            [Display(Name = "Card Number")]
            public string CardNumber { get; set; }

            [Required]
            [Display(Name = "Expiry Date (MM/YY)")]
            public string ExpiryDate { get; set; }

            [Required]
            [StringLength(4, MinimumLength = 3, ErrorMessage = "CVV must be 3 or 4 digits")]
            public string CVV { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var tenant = await _context.Tenants.FirstOrDefaultAsync(t => t.UserId == user.Id);
            if (tenant == null) return NotFound();

            Bill = await _context.Bills.FirstOrDefaultAsync(b => b.Id == id && b.TenantId == tenant.Id);

            if (Bill == null || Bill.IsPaid)
            {
                return RedirectToPage("./Payments");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            var tenant = await _context.Tenants.FirstOrDefaultAsync(t => t.UserId == user.Id);
            if (tenant == null) return NotFound();

            Bill = await _context.Bills.FirstOrDefaultAsync(b => b.Id == id && b.TenantId == tenant.Id);

            if (Bill == null) return NotFound();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Simulate Payment Processing
            // In real app, call Stripe/PayPal here.

            // Create Payment Record
            var payment = new Payment
            {
                TenantId = tenant.Id,
                BillId = Bill.Id,
                Amount = Bill.TotalAmount, // Paying full amount
                PaymentDate = DateTime.Now,
                PaymentMethod = "Credit Card",
                Notes = "Payment submitted - Awaiting admin approval"
            };

            _context.Payments.Add(payment);

            // Update Bill - Mark as payment submitted (not yet approved)
            Bill.PaymentStatus = PaymentStatus.PaymentSubmitted;
            
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Payment submitted successfully! Awaiting admin approval.";

            return RedirectToPage("./Payments");
        }
    }
}
