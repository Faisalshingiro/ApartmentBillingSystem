using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;

namespace ApartmentBillingSystem.Pages.Bills
{
    public class GenerateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public GenerateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public DateTime BillingMonth { get; set; } = new DateTime(DateTime.Now.Year, DateTime.Now.Month, 1);

        [BindProperty]
        public decimal DefaultRent { get; set; } = 500;

        [BindProperty]
        public decimal DefaultWater { get; set; } = 50;

        [BindProperty]
        public decimal DefaultElectricity { get; set; } = 100;

        [BindProperty]
        public decimal DefaultInternet { get; set; } = 30;

        [BindProperty]
        public decimal DefaultSecurityFee { get; set; } = 20;

        [BindProperty]
        public int DaysUntilDue { get; set; } = 7;

        public IList<Tenant> ActiveTenants { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync()
        {
            ActiveTenants = await _context.Tenants
                .Where(t => t.IsActive && t.CheckOutDate == null)
                .OrderBy(t => t.FullName)
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                ActiveTenants = await _context.Tenants
                    .Where(t => t.IsActive && t.CheckOutDate == null)
                    .OrderBy(t => t.FullName)
                    .ToListAsync();
                return Page();
            }

            var activeTenants = await _context.Tenants
                .Where(t => t.IsActive && t.CheckOutDate == null)
                .ToListAsync();

            var billingMonthStart = new DateTime(BillingMonth.Year, BillingMonth.Month, 1);
            var dueDate = billingMonthStart.AddMonths(1).AddDays(DaysUntilDue - 1);

            int billsCreated = 0;

            foreach (var tenant in activeTenants)
            {
                // Check if bill already exists for this tenant and month
                var existingBill = await _context.Bills
                    .FirstOrDefaultAsync(b => b.TenantId == tenant.Id && 
                                             b.BillingMonth.Year == BillingMonth.Year &&
                                             b.BillingMonth.Month == BillingMonth.Month);

                if (existingBill == null)
                {
                    var bill = new Bill
                    {
                        TenantId = tenant.Id,
                        BillingMonth = billingMonthStart,
                        Rent = DefaultRent,
                        Water = DefaultWater,
                        Electricity = DefaultElectricity,
                        Internet = DefaultInternet,
                        SecurityFee = DefaultSecurityFee,
                        OtherCharges = 0,
                        TotalAmount = DefaultRent + DefaultWater + DefaultElectricity + DefaultInternet + DefaultSecurityFee,
                        DueDate = dueDate,
                        IsPaid = false,
                        CreatedDate = DateTime.Now
                    };

                    _context.Bills.Add(bill);
                    billsCreated++;
                }
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Successfully generated {billsCreated} bill(s) for {BillingMonth:MMMM yyyy}.";
            return RedirectToPage("./Index");
        }
    }
}


