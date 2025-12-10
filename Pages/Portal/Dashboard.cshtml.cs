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
    public class DashboardModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public DashboardModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Models.Tenant? CurrentTenant { get; set; }
        public Bill? LatestBill { get; set; }
        public Apartment? MyApartment { get; set; }

        public async Task OnGetAsync()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return;

            // Find Tenant record linked to this User
            CurrentTenant = await _context.Tenants
                .Include(t => t.Apartment)
                .FirstOrDefaultAsync(t => t.UserId == user.Id);

            if (CurrentTenant != null)
            {
                MyApartment = CurrentTenant.Apartment;
                
                // Query bills directly from database to ensure fresh data
                LatestBill = await _context.Bills
                    .Where(b => b.TenantId == CurrentTenant.Id)
                    .OrderByDescending(b => b.BillingMonth)
                    .FirstOrDefaultAsync();
            }
        }
    }
}
