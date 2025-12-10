using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApartmentBillingSystem.Pages.Bills
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Bill> Bills { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Bills = await _context.Bills
                .Include(b => b.Tenant)
                .OrderByDescending(b => b.BillingMonth)
                .ThenBy(b => b.Tenant.FullName)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostApprovePaymentAsync(int id)
        {
            var bill = await _context.Bills.FindAsync(id);

            if (bill == null)
            {
                return NotFound();
            }

            if (bill.PaymentStatus == PaymentStatus.PaymentSubmitted)
            {
                bill.PaymentStatus = PaymentStatus.Approved;
                bill.IsPaid = true;
                bill.PaymentDate = DateTime.Now;

                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Payment approved for {bill.BillingMonth:MMMM yyyy} bill.";
            }

            return RedirectToPage();
        }
    }
}


