using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;

namespace ApartmentBillingSystem.Pages
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public int ActiveTenantsCount { get; set; }
        public int TotalBillsCount { get; set; }
        public int OverdueBillsCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public decimal TotalOutstanding { get; set; }
        public decimal TotalPaid { get; set; }
        public IList<Bill> RecentBills { get; set; } = default!;
        public IList<Bill> OverdueBills { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            if (!User.Identity.IsAuthenticated)
            {
                return Page();
            }

            if (User.IsInRole("Tenant"))
            {
                return RedirectToPage("/Portal/Dashboard");
            }

            ActiveTenantsCount = await _context.Tenants.CountAsync(t => t.IsActive);

            var bills = await _context.Bills
                .Include(b => b.Payments)
                .ToListAsync();

            TotalBillsCount = bills.Count;
            OverdueBillsCount = bills.Count(b => !b.IsPaid && b.DueDate < DateTime.Now.Date);
            TotalRevenue = bills.Sum(b => b.TotalAmount);
            TotalPaid = bills.SelectMany(b => b.Payments).Sum(p => p.Amount);
            TotalOutstanding = TotalRevenue - TotalPaid;

            RecentBills = await _context.Bills
                .Include(b => b.Tenant)
                .OrderByDescending(b => b.CreatedDate)
                .Take(5)
                .ToListAsync();

            OverdueBills = await _context.Bills
                .Include(b => b.Tenant)
                .Where(b => !b.IsPaid && b.DueDate < DateTime.Now.Date)
                .OrderBy(b => b.DueDate)
                .Take(5)
                .ToListAsync();

            return Page();
        }
    }
}
