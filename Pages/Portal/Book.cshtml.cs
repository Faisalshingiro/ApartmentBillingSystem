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
    public class BookModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IList<Apartment> AvailableApartments { get; set; } = new List<Apartment>();

        [TempData]
        public string Message { get; set; }

        public async Task OnGetAsync()
        {
            AvailableApartments = await _context.Apartments
                .Where(a => !a.IsOccupied)
                .ToListAsync();
        }
    }
}
