using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;

namespace ApartmentBillingSystem.Pages.Tenants
{
    public class DetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public DetailsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public Tenant Tenant { get; set; } = default!;

        public IList<Bill> Bills { get; set; } = default!;

        public decimal TotalOutstanding { get; set; }

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null || _context.Tenants == null)
            {
                return NotFound();
            }

            var tenant = await _context.Tenants.FirstOrDefaultAsync(m => m.Id == id);
            if (tenant == null)
            {
                return NotFound();
            }
            Tenant = tenant;

            Bills = await _context.Bills
                .Where(b => b.TenantId == id)
                .OrderByDescending(b => b.BillingMonth)
                .ToListAsync();

            TotalOutstanding = Bills.Where(b => !b.IsPaid).Sum(b => b.RemainingBalance);

            return Page();
        }
    }
}

