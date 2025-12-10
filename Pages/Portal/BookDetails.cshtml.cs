using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace ApartmentBillingSystem.Pages.Portal
{
    [Authorize(Roles = "Tenant")]
    public class BookDetailsModel : PageModel
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BookDetailsModel(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public Apartment Apartment { get; set; } = default!;

        [BindProperty]
        [Required]
        [DataType(DataType.Date)]
        public DateTime CheckOutDate { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage("/Account/Login");
            
            // Check if user already booked
            var existingTenant = await _context.Tenants.FirstOrDefaultAsync(t => t.UserId == user.Id && t.ApartmentId != null);
            if (existingTenant != null)
            {
                 return RedirectToPage("./Dashboard");
            }

            Apartment = await _context.Apartments.FindAsync(id);

            if (Apartment == null || Apartment.IsOccupied)
            {
                return RedirectToPage("./Book");
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToPage("/Account/Login");

            Apartment = await _context.Apartments.FindAsync(id);
             if (Apartment == null || Apartment.IsOccupied)
            {
                return RedirectToPage("./Book");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var checkInDate = DateTime.Now.Date;
            if (CheckOutDate <= checkInDate)
            {
                ModelState.AddModelError("CheckOutDate", "Check-out date must be after today.");
                return Page();
            }

            // check existing tenant
            var existingTenant = await _context.Tenants.FirstOrDefaultAsync(t => t.UserId == user.Id);
             if (existingTenant != null && existingTenant.ApartmentId != null)
            {
                return RedirectToPage("./Dashboard");
            }

            // Calculations
            var numberOfNights = (CheckOutDate - checkInDate).Days;
            var roomRate = Apartment.RentAmount; // Daily Rate
            var tax = (roomRate * numberOfNights) * 0.05m;
            var discount = 0m;
            if (numberOfNights >= 7)
            {
                discount = (roomRate * numberOfNights) * 0.10m;
            }
            var totalPrice = (roomRate * numberOfNights) + tax - discount;

            // Create/Update Tenant
            if (existingTenant == null)
            {
                existingTenant = new Models.Tenant
                {
                    UserId = user.Id,
                    FullName = user.FirstName + " " + user.LastName,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber ?? "N/A",
                    ApartmentId = Apartment.Id,
                    RoomNumber = Apartment.RoomNumber,
                    CheckInDate = checkInDate,
                    CheckOutDate = CheckOutDate,
                    IsActive = true
                };
                _context.Tenants.Add(existingTenant);
            }
            else
            {
                existingTenant.ApartmentId = Apartment.Id;
                existingTenant.RoomNumber = Apartment.RoomNumber;
                existingTenant.CheckInDate = checkInDate;
                existingTenant.CheckOutDate = CheckOutDate;
                existingTenant.IsActive = true;
                _context.Tenants.Update(existingTenant);
            }

            // Update Apartment
            Apartment.IsOccupied = true;

            // IMPORTANT: Save tenant first to get the TenantId
            await _context.SaveChangesAsync();

            // Create Bill (now we have a valid TenantId)
             var bill = new Bill
            {
                TenantId = existingTenant.Id,
                BillingMonth = DateTime.Now,
                DueDate = CheckOutDate, // Due by checkout
                Rent = roomRate * numberOfNights, // Base Rent Amount
                Water = 0,
                Electricity = 0,
                Internet = 0,
                SecurityFee = 0,
                OtherCharges = tax - discount, // Tax - Discount
                TotalAmount = totalPrice,
                IsPaid = false,
                PaymentStatus = PaymentStatus.Unpaid,
                Notes = $"Booking for {numberOfNights} nights. Tax: {tax:N2}, Discount: {discount:N2}"
            };
            // Adjust OtherCharges to balance the equation: Rent + Other == Total
            bill.OtherCharges = totalPrice - bill.Rent;

            _context.Bills.Add(bill);

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Booking confirmed! Please complete your payment.";
            
            // Redirect to payment page for the newly created bill
            return RedirectToPage("./Pay", new { id = bill.Id });
        }
    }
}
