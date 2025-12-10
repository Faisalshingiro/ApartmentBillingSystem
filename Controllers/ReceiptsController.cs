using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Data;
using ApartmentBillingSystem.Models;

namespace ApartmentBillingSystem.Controllers
{
    public class ReceiptsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ReceiptsController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Download(int id)
        {
            var receipt = await _context.Receipts
                .Include(r => r.Payment)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (receipt == null)
            {
                return NotFound();
            }

            var pdfBytes = receipt.GeneratePdf();
            return File(pdfBytes, "application/pdf", $"Receipt-{receipt.ReceiptNumber}.pdf");
        }
    }
}