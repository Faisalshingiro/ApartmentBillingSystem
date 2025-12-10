// Pages/Reports/MonthlyRevenue.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ApartmentBillingSystem.Data;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System.Globalization;

namespace ApartmentBillingSystem.Pages.Reports
{
    public class MonthlyRevenueModel : PageModel
    {
        private readonly ApplicationDbContext _context;

        public MonthlyRevenueModel(ApplicationDbContext context)
        {
            _context = context;
            QuestPDF.Settings.License = LicenseType.Community;

            // Initialize months
            for (int i = 1; i <= 12; i++)
            {
                Months.Add(new SelectListItem
                {
                    Value = i.ToString(),
                    Text = CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(i)
                });
            }

            // Initialize years (current year and 5 years back)
            var currentYear = DateTime.Now.Year;
            for (int year = currentYear - 5; year <= currentYear; year++)
            {
                Years.Add(new SelectListItem
                {
                    Value = year.ToString(),
                    Text = year.ToString()
                });
            }
        }

        [BindProperty(SupportsGet = true)]
        public int Year { get; set; } = DateTime.Now.Year;

        [BindProperty(SupportsGet = true)]
        public int Month { get; set; } = DateTime.Now.Month;

        public List<MonthlyRevenueData> RevenueData { get; set; } = new();
        public List<SelectListItem> Months { get; } = new();
        public List<SelectListItem> Years { get; } = new();

        // Add these properties
        public decimal TotalBilled => RevenueData.Sum(x => x.TotalBilled);
        public decimal TotalPaid => RevenueData.Sum(x => x.TotalPaid);
        public decimal TotalOutstanding => TotalBilled - TotalPaid;

        public class MonthlyRevenueData
        {
            public string Month { get; set; }
            public int BillCount { get; set; }
            public decimal TotalBilled { get; set; }
            public decimal TotalPaid { get; set; }
            public decimal Outstanding => TotalBilled - TotalPaid;
        }

        public async Task OnGetAsync()
        {
            var startDate = new DateTime(Year, Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            // Get all bills for the selected month
            var bills = await _context.Bills
                .Where(b => b.BillingMonth.Year == Year && b.BillingMonth.Month == Month)
                .Include(b => b.Payments)
                .ToListAsync();

            // Group by month and calculate totals
            RevenueData = bills
                .GroupBy(b => new { b.BillingMonth.Year, b.BillingMonth.Month })
                .Select(g => new MonthlyRevenueData
                {
                    Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM yyyy"),
                    BillCount = g.Count(),
                    TotalBilled = g.Sum(b => b.TotalAmount),
                    TotalPaid = g.Sum(b => b.Payments.Sum(p => p.Amount))
                })
                .OrderBy(x => x.Month)
                .ToList();
        }

        public async Task<IActionResult> OnGetDownloadPdf()
        {
            await OnGetAsync(); // Load the data first

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    page.Header().Element(ComposeHeader);
                    page.Content().Element(ComposeContent);
                    page.Footer().Element(ComposeFooter);
                });
            });

            var pdfBytes = document.GeneratePdf();
            return File(pdfBytes, "application/pdf",
                $"MonthlyRevenue-{CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(Month)}-{Year}.pdf");
        }

        private void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeColumn().Column(column =>
                {
                    column.Item().Text("MONTHLY REVENUE REPORT")
                        .FontSize(20).Bold().FontColor(Colors.Blue.Medium);
                    column.Item().Text($"{CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(Month)} {Year}")
                        .FontSize(14).SemiBold();
                });
            });
        }

        private void ComposeContent(IContainer container)
        {
            container.PaddingVertical(10).Column(column =>
            {
                column.Spacing(5);

                // Summary
                column.Item().Row(row =>
                {
                    row.RelativeColumn().Column(col =>
                    {
                        col.Item().Text("Total Billed:").SemiBold();
                        col.Item().Text(TotalBilled.ToString("C"));
                    });
                    row.RelativeColumn().Column(col =>
                    {
                        col.Item().Text("Total Paid:").SemiBold();
                        col.Item().Text(TotalPaid.ToString("C"));
                    });
                    row.RelativeColumn().Column(col =>
                    {
                        col.Item().Text("Outstanding:").SemiBold();
                        col.Item().Text(TotalOutstanding.ToString("C"));
                    });
                });

                column.Item().PaddingVertical(10).LineHorizontal(1).LineColor(Colors.Grey.Medium);

                // Details table
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                    });

                    // Header
                    table.Header(header =>
                    {
                        header.Cell().Element(CellStyle).Text("Month").SemiBold();
                        header.Cell().Element(CellStyle).Text("Bills").SemiBold();
                        header.Cell().Element(CellStyle).Text("Billed").SemiBold();
                        header.Cell().Element(CellStyle).Text("Paid").SemiBold();
                    });

                    // Rows
                    foreach (var item in RevenueData)
                    {
                        table.Cell().Element(CellStyle).Text(item.Month);
                        table.Cell().Element(CellStyle).Text(item.BillCount.ToString());
                        table.Cell().Element(CellStyle).Text(item.TotalBilled.ToString("C"));
                        table.Cell().Element(CellStyle).Text(item.TotalPaid.ToString("C"));
                    }

                    // Total
                    table.Cell().ColumnSpan(2).Element(CellStyle).Text("TOTAL").SemiBold();
                    table.Cell().Element(CellStyle).Text(TotalBilled.ToString("C")).SemiBold();
                    table.Cell().Element(CellStyle).Text(TotalPaid.ToString("C")).SemiBold();
                });
            });
        }

        private void ComposeFooter(IContainer container)
        {
            container.AlignCenter().Text(text =>
            {
                text.Span("Page ");
                text.CurrentPageNumber();
                text.Span(" of ");
                text.TotalPages();
            });
        }

        private IContainer CellStyle(IContainer container)
        {
            return container
                .Border(1)
                .BorderColor(Colors.Grey.Lighten2)
                .Padding(5);
        }
    }
}