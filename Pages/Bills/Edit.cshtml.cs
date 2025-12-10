using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;

namespace ApartmentBillingSystem.Pages.Bills
{
    public class EditModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public EditModel(ApplicationDbContext context)
        {
            _context = context;
        }

        [BindProperty]
        public Bill Bill { get; set; } = default!;

        public async Task<IActionResult> OnGetAsync(int? id)
        {
            if (id == null || _context.Bills == null)
            {
                return NotFound();
            }

            var bill = await _context.Bills
                .Include(b => b.Tenant)
                .FirstOrDefaultAsync(m => m.Id == id);
            
            if (bill == null)
            {
                return NotFound();
            }
            Bill = bill;
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                // Reload Tenant navigation property for the view
                var billWithTenant = await _context.Bills
                    .Include(b => b.Tenant)
                    .FirstOrDefaultAsync(b => b.Id == Bill.Id);
                
                if (billWithTenant != null)
                {
                    Bill.Tenant = billWithTenant.Tenant;
                }
                
                return Page();
            }

            // Recalculate total amount
            Bill.TotalAmount = Bill.Rent + Bill.Water + Bill.Electricity + 
                              Bill.Internet + Bill.SecurityFee + Bill.OtherCharges;

            // Check if there are any payments for this bill
            var payments = await _context.Payments
                .Where(p => p.BillId == Bill.Id)
                .ToListAsync();

            var totalPaid = payments.Sum(p => p.Amount);

            // Update payment status based on payments
            if (totalPaid >= Bill.TotalAmount && totalPaid > 0)
            {
                // If payment amount matches or exceeds bill amount, mark as approved
                if (Bill.PaymentStatus == PaymentStatus.PaymentSubmitted)
                {
                    Bill.PaymentStatus = PaymentStatus.Approved;
                }
                Bill.IsPaid = true;
                if (Bill.PaymentDate == null)
                {
                    Bill.PaymentDate = DateTime.Now;
                }
            }
            else if (totalPaid > 0 && Bill.PaymentStatus == PaymentStatus.Unpaid)
            {
                // If there's a payment but not fully paid, mark as submitted
                Bill.PaymentStatus = PaymentStatus.PaymentSubmitted;
                Bill.IsPaid = false;
                Bill.PaymentDate = null;
            }
            // If PaymentStatus is already Approved, keep it that way
            else if (Bill.PaymentStatus != PaymentStatus.Approved)
            {
                Bill.IsPaid = false;
                Bill.PaymentDate = null;
            }

            _context.Attach(Bill).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BillExists(Bill.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            TempData["SuccessMessage"] = "Bill updated successfully!";

            return RedirectToPage("./Index");
        }

        private bool BillExists(int id)
        {
            return (_context.Bills?.Any(e => e.Id == id)).GetValueOrDefault();
        }
    }
}


