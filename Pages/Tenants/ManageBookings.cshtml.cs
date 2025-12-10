using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace ApartmentBillingSystem.Pages.Tenants
{
    [Authorize(Roles = "Admin")]
    public class ManageBookingsModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ManageBookingsModel(ApplicationDbContext context)
        {
            _context = context;
        }

        public IList<Tenant> Tenants { get; set; } = new List<Tenant>();

        public async Task OnGetAsync()
        {
            Tenants = await _context.Tenants
                .Include(t => t.Apartment)
                .OrderByDescending(t => t.CreatedDate)
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostClearBookingAsync(int id)
        {
            var tenant = await _context.Tenants
                .Include(t => t.Apartment)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tenant == null)
            {
                return NotFound();
            }

            // Clear the booking but keep the tenant record
            if (tenant.ApartmentId != null)
            {
                var apartment = await _context.Apartments.FindAsync(tenant.ApartmentId);
                if (apartment != null)
                {
                    apartment.IsOccupied = false;
                }
            }

            tenant.ApartmentId = null;
            tenant.RoomNumber = null;
            tenant.CheckInDate = null;
            tenant.CheckOutDate = null;
            tenant.IsActive = false;

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Booking cleared for {tenant.FullName}. They can now book a new apartment.";

            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var tenant = await _context.Tenants
                .Include(t => t.Apartment)
                .Include(t => t.Bills)
                .Include(t => t.Payments)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (tenant == null)
            {
                return NotFound();
            }

            // Free up the apartment
            if (tenant.ApartmentId != null)
            {
                var apartment = await _context.Apartments.FindAsync(tenant.ApartmentId);
                if (apartment != null)
                {
                    apartment.IsOccupied = false;
                }
            }

            // Delete related bills and payments
            _context.Bills.RemoveRange(tenant.Bills);
            _context.Payments.RemoveRange(tenant.Payments);
            _context.Tenants.Remove(tenant);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Tenant {tenant.FullName} and all related data deleted successfully.";

            return RedirectToPage();
        }
    }
}
