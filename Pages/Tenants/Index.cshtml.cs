using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;

namespace ApartmentBillingSystem.Pages.Tenants
{
    public class IndexModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public IndexModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Tenant> Tenants { get; set; } = default!;

        public async Task OnGetAsync()
        {
            Tenants = await _context.Tenants
                .OrderBy(t => t.FullName)
                .ToListAsync();
        }
    }
}


