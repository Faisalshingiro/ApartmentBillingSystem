using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;

namespace ApartmentBillingSystem.Pages.Reports
{
    public class TenantBalancesModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public TenantBalancesModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<TenantBalanceData> TenantBalances { get; set; } = new();

        public decimal TotalOutstanding { get; set; }

        public class TenantBalanceData
        {
            public Tenant Tenant { get; set; } = null!;
            public decimal TotalBilled { get; set; }
            public decimal TotalPaid { get; set; }
            public decimal OutstandingBalance { get; set; }
            public int OverdueBillCount { get; set; }
        }

        public async Task OnGetAsync()
        {
            var tenants = await _context.Tenants
                .Where(t => t.IsActive)
                .Include(t => t.Bills)
                    .ThenInclude(b => b.Payments)
                .ToListAsync();

            TenantBalances = tenants
                .Select(t => new TenantBalanceData
                {
                    Tenant = t,
                    TotalBilled = t.Bills.Sum(b => b.TotalAmount),
                    TotalPaid = t.Bills.SelectMany(b => b.Payments).Sum(p => p.Amount),
                    OutstandingBalance = t.Bills.Sum(b => b.TotalAmount) - 
                                        t.Bills.SelectMany(b => b.Payments).Sum(p => p.Amount),
                    OverdueBillCount = t.Bills.Count(b => !b.IsPaid && b.DueDate < DateTime.Now.Date)
                })
                .Where(tb => tb.OutstandingBalance > 0)
                .OrderByDescending(tb => tb.OutstandingBalance)
                .ToList();

            TotalOutstanding = TenantBalances.Sum(tb => tb.OutstandingBalance);
        }
    }
}

