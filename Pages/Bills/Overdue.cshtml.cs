using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;

namespace ApartmentBillingSystem.Pages.Bills
{
    public class OverdueModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public OverdueModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Bill> OverdueBills { get; set; } = default!;

        public decimal TotalOverdue { get; set; }

        public async Task OnGetAsync()
        {
            var today = DateTime.Now.Date;
            
            OverdueBills = await _context.Bills
                .Include(b => b.Tenant)
                .Where(b => !b.IsPaid && b.DueDate < today)
                .OrderBy(b => b.DueDate)
                .ThenBy(b => b.Tenant.FullName)
                .ToListAsync();

            TotalOverdue = OverdueBills.Sum(b => b.RemainingBalance);
        }
    }
}


