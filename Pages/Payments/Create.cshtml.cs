using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;
using ApartmentBillingSystem.Helpers;

namespace ApartmentBillingSystem.Pages.Payments
{
    public class CreateModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public CreateModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Payment Payment { get; set; } = default!;

        [BindProperty]
        public int? BillId { get; set; }

        public Bill? Bill { get; set; }

        public async Task<IActionResult> OnGetAsync(int? billId)
        {
            if (billId != null)
            {
                Bill = await _context.Bills
                    .Include(b => b.Tenant)
                    .FirstOrDefaultAsync(b => b.Id == billId);

                if (Bill != null)
                {
                    Payment = new Payment
                    {
                        BillId = Bill.Id,
                        TenantId = Bill.TenantId,
                        PaymentDate = DateTime.Now
                    };
                    BillId = billId;
                }
            }

            var unpaidBills = await _context.Bills
                .Include(b => b.Tenant)
                .Where(b => !b.IsPaid)
                .OrderByDescending(b => b.BillingMonth)
                .ToListAsync();

            ViewData["BillId"] = new SelectList(unpaidBills.Select(b => new { 
                b.Id, 
                DisplayName = $"{b.Tenant.FullName} - {b.BillingMonth:MMMM yyyy} - {CurrencyHelper.FormatRWF(b.TotalAmount)}" 
            }), "Id", "DisplayName");

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid || _context.Payments == null || Payment == null)
            {
                var unpaidBills = await _context.Bills
                    .Include(b => b.Tenant)
                    .Where(b => !b.IsPaid)
                    .OrderByDescending(b => b.BillingMonth)
                    .ToListAsync();

                ViewData["BillId"] = new SelectList(unpaidBills.Select(b => new { 
                    b.Id, 
                    DisplayName = $"{b.Tenant.FullName} - {b.BillingMonth:MMMM yyyy} - {CurrencyHelper.FormatRWF(b.TotalAmount)}" 
                }), "Id", "DisplayName");
                return Page();
            }

            // Get tenant ID from bill if not set
            if (Payment.TenantId == 0 && Payment.BillId > 0)
            {
                var tenantBill = await _context.Bills.FindAsync(Payment.BillId);
                if (tenantBill != null)
                {
                    Payment.TenantId = tenantBill.TenantId;
                }
            }

            Payment.CreatedDate = DateTime.Now;
            _context.Payments.Add(Payment);

            // Update bill payment status
            var bill = await _context.Bills
                .Include(b => b.Payments)
                .FirstOrDefaultAsync(b => b.Id == Payment.BillId);

            if (bill != null)
            {
                var totalPaid = bill.Payments.Sum(p => p.Amount) + Payment.Amount;
                bill.IsPaid = totalPaid >= bill.TotalAmount;
                if (bill.IsPaid && bill.PaymentDate == null)
                {
                    bill.PaymentDate = DateTime.Now;
                }
            }

            await _context.SaveChangesAsync();

            return RedirectToPage("./Index");
        }
    }
}

