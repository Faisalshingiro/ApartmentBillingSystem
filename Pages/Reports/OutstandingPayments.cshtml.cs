using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;

namespace ApartmentBillingSystem.Pages.Reports
{
    public class OutstandingPaymentsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public OutstandingPaymentsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Bill> OutstandingBills { get; set; } = default!;

        public decimal TotalOutstanding { get; set; }
        public int OverdueCount { get; set; }
        public int PendingCount { get; set; }

        public async Task OnGetAsync()
        {
            OutstandingBills = await _context.Bills
                .Include(b => b.Tenant)
                .Include(b => b.Payments)
                .Where(b => !b.IsPaid)
                .OrderBy(b => b.DueDate)
                .ThenBy(b => b.Tenant.FullName)
                .ToListAsync();

            TotalOutstanding = OutstandingBills.Sum(b => b.RemainingBalance);
            OverdueCount = OutstandingBills.Count(b => b.IsOverdue);
            PendingCount = OutstandingBills.Count(b => !b.IsOverdue);
        }
    }
}


