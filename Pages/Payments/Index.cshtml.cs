using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;

namespace ApartmentBillingSystem.Pages.Payments
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Payment> Payments { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Payments = await _context.Payments
                .Include(p => p.Tenant)
                .Include(p => p.Bill)
                .OrderByDescending(p => p.PaymentDate)
                .ToListAsync();
        }
    }
}


