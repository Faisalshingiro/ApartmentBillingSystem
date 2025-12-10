// Pages/Receipts/ViewReceipt.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ApartmentBillingSystem.Pages.Receipts
{
    public class ViewReceiptModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public ViewReceiptModel(ApplicationDbContext context)
        {
            _context = context;
            QuestPDF.Settings.License = LicenseType.Community;
        }

        // Add these properties
        public Payment Payment { get; set; }
        public string ReceiptNumber { get; set; }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Payment = await _context.Payments
                .Include(p => p.Tenant)
                .Include(p => p.Bill)
                    .ThenInclude(b => b.Tenant)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Payment == null)
            {
                return NotFound();
            }

            // Generate or get receipt number
            ReceiptNumber = await _context.Receipts
                .Where(r => r.PaymentId == id)
                .Select(r => r.ReceiptNumber)
                .FirstOrDefaultAsync() ?? GenerateReceiptNumber();

            return Page();
        }

        public async Task<IActionResult> OnGetDownloadPdf(int id)
        {
            Payment = await _context.Payments
                .Include(p => p.Tenant)
                .Include(p => p.Bill)
                    .ThenInclude(b => b.Tenant)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (Payment == null)
            {
                return NotFound();
            }

            ReceiptNumber = await _context.Receipts
                .Where(r => r.PaymentId == id)
                .Select(r => r.ReceiptNumber)
                .FirstOrDefaultAsync() ?? GenerateReceiptNumber();

            var receipt = new Receipt
            {
                ReceiptNumber = ReceiptNumber,
                IssueDate = DateTime.Now,
                PaymentId = id,
                Payment = Payment
            };

            var pdfBytes = receipt.GeneratePdf();
            return File(pdfBytes, "application/pdf", $"Receipt-{ReceiptNumber}.pdf");
        }

        private string GenerateReceiptNumber()
        {
            return $"RCPT-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
        }
    }
}