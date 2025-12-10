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
    public class PaymentsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public PaymentsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IList<Bill> Bills { get; set; } = new List<Bill>();

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return;

            var tenant = await _context.Tenants
                .FirstOrDefaultAsync(t => t.UserId == user.Id);

            if (tenant != null)
            {
                // Query bills directly from database to ensure fresh data
                Bills = await _context.Bills
                    .Where(b => b.TenantId == tenant.Id)
                    .OrderByDescending(b => b.BillingMonth)
                    .ToListAsync();
            }
        }
    }
}
