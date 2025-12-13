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
            for (int year = currentYear - 5; year <= currentYear + 1; year++)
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

        // Summary properties
        public decimal TotalBilled => RevenueData.Sum(x => x.TotalBilled);
        public decimal TotalPaid => RevenueData.Sum(x => x.TotalPaid);
        public decimal TotalOutstanding => TotalBilled - TotalPaid;
        public decimal OverdueAmount => RevenueData.Sum(x => x.OverdueAmount);

        // Percentage calculations
        public decimal PaidPercentage => TotalBilled > 0 ? TotalPaid / TotalBilled : 0;
        public decimal PendingPercentage => TotalBilled > 0 ? (TotalBilled - TotalPaid - OverdueAmount) / TotalBilled : 0;
        public decimal OverduePercentage => TotalBilled > 0 ? OverdueAmount / TotalBilled : 0;
        public decimal OutstandingPercentage => TotalBilled > 0 ? TotalOutstanding / TotalBilled : 0;

        public class MonthlyRevenueData
        {
            public string Month { get; set; }
            public int BillCount { get; set; }
            public decimal TotalBilled { get; set; }
            public decimal TotalPaid { get; set; }
            public decimal Outstanding => TotalBilled - TotalPaid;
            public decimal OverdueAmount { get; set; }
            public int OverdueCount { get; set; }
        }

        public async Task OnGetAsync()
        {
            var startDate = new DateTime(Year, Month, 1);
            var endDate = startDate.AddMonths(1).AddDays(-1);

            // Get all bills for the selected month
            var bills = await _context.Bills
                .Where(b => b.BillingMonth.Year == Year && (Month == 0 || b.BillingMonth.Month == Month))
                .Include(b => b.Payments)
                .ToListAsync();

            // If no month is selected, group by month
            if (Month == 0)
            {
                RevenueData = bills
                    .GroupBy(b => new { b.BillingMonth.Year, b.BillingMonth.Month })
                    .Select(g => new MonthlyRevenueData
                    {
                        Month = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMMM yyyy"),
                        BillCount = g.Count(),
                        TotalBilled = g.Sum(b => b.TotalAmount),
                        TotalPaid = g.Sum(b => b.Payments.Sum(p => p.Amount)),
                        OverdueAmount = g.Sum(b => b.IsOverdue ? b.RemainingBalance : 0),
                        OverdueCount = g.Count(b => b.IsOverdue)
                    })
                    .OrderBy(x => x.Month)
                    .ToList();
            }
            else
            {
                // For a specific month, show weekly breakdown
                var weeksInMonth = (int)Math.Ceiling((endDate - startDate).TotalDays / 7);

                RevenueData = Enumerable.Range(0, weeksInMonth)
                    .Select(week =>
                    {
                        var weekStart = startDate.AddDays(week * 7);
                        var weekEnd = weekStart.AddDays(7) > endDate ? endDate : weekStart.AddDays(6);
                        var weekBills = bills
                            .Where(b => b.BillingMonth >= weekStart && b.BillingMonth <= weekEnd)
                            .ToList();

                        return new MonthlyRevenueData
                        {
                            Month = $"{weekStart:MMM dd} - {weekEnd:MMM dd, yyyy}",
                            BillCount = weekBills.Count,
                            TotalBilled = weekBills.Sum(b => b.TotalAmount),
                            TotalPaid = weekBills.Sum(b => b.Payments.Sum(p => p.Amount)),
                            OverdueAmount = weekBills.Sum(b => b.IsOverdue ? b.RemainingBalance : 0),
                            OverdueCount = weekBills.Count(b => b.IsOverdue)
                        };
                    })
                    .ToList();
            }
        }

        public async Task<IActionResult> OnGetDownloadPdf()
        {
            await OnGetAsync();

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
                    column.Item().Text(DateTime.Now.ToString("MMMM dd, yyyy"))
                        .FontSize(10).FontColor(Colors.Grey.Medium);
                });

                row.ConstantColumn(100).Height(50).Image("wwwroot/images/logo.png");
            });
        }

        private void ComposeContent(IContainer container)
        {
            container.PaddingVertical(10).Column(column =>
            {
                column.Spacing(10);

                // Summary Section
                column.Item().Row(row =>
                {
                    row.Spacing(10);

                    // Total Billed
                    row.RelativeColumn().Background("#e9f7fe").Padding(10).Column(col =>
                    {
                        col.Item().Text("TOTAL BILLED").FontSize(10).Bold().FontColor(Colors.Blue.Medium);
                        col.Item().Text(TotalBilled.ToString("C")).FontSize(16).Bold();
                        col.Item().Text($"{RevenueData.Sum(x => x.BillCount)} bills").FontSize(10).FontColor(Colors.Grey.Medium);
                    });

                    // Total Paid
                    row.RelativeColumn().Background("#e8f5e9").Padding(10).Column(col =>
                    {
                        col.Item().Text("TOTAL COLLECTED").FontSize(10).Bold().FontColor(Colors.Green.Darken3);
                        col.Item().Text(TotalPaid.ToString("C")).FontSize(16).Bold();
                        col.Item().Text($"{PaidPercentage:P1} collection rate").FontSize(10).FontColor(Colors.Grey.Medium);
                    });

                    // Outstanding
                    row.RelativeColumn().Background("#fff3e0").Padding(10).Column(col =>
                    {
                        col.Item().Text("OUTSTANDING").FontSize(10).Bold().FontColor(Colors.Orange.Darken3);
                        col.Item().Text(TotalOutstanding.ToString("C")).FontSize(16).Bold();
                        col.Item().Text($"{OutstandingPercentage:P1} of total billed").FontSize(10).FontColor(Colors.Grey.Medium);
                    });

                    // Overdue
                    row.RelativeColumn().Background("#ffebee").Padding(10).Column(col =>
                    {
                        col.Item().Text("OVERDUE").FontSize(10).Bold().FontColor(Colors.Red.Darken3);
                        col.Item().Text(OverdueAmount.ToString("C")).FontSize(16).Bold();
                        col.Item().Text($"{RevenueData.Sum(x => x.OverdueCount)} bills").FontSize(10).FontColor(Colors.Grey.Medium);
                    });
                });

                // Add padding to the line
                column.Item().PaddingVertical(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);

                // Details table
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.RelativeColumn(3);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                        columns.RelativeColumn(2);
                    });

                    // Header
                    table.Header(header =>
                    {
                        header.Cell().Element(CellHeaderStyle).Text("Period").SemiBold();
                        header.Cell().Element(CellHeaderStyle).Text("Bills").SemiBold();
                        header.Cell().Element(CellHeaderStyle).AlignRight().Text("Billed").SemiBold();
                        header.Cell().Element(CellHeaderStyle).AlignRight().Text("Paid").SemiBold();
                        header.Cell().Element(CellHeaderStyle).AlignRight().Text("Outstanding").SemiBold();
                    });

                    // Rows
                    foreach (var item in RevenueData)
                    {
                        table.Cell().Element(CellStyle).Text(item.Month);
                        table.Cell().Element(CellStyle).Text(item.BillCount.ToString());
                        table.Cell().Element(CellStyle).AlignRight().Text(item.TotalBilled.ToString("C"));
                        table.Cell().Element(CellStyle).AlignRight().Text(item.TotalPaid.ToString("C"));
                        table.Cell().Element(CellStyle).AlignRight().Text(item.Outstanding.ToString("C"));
                    }

                    // Total
                    table.Cell().ColumnSpan(2).Element(CellFooterStyle).Text("TOTAL").SemiBold();
                    table.Cell().Element(CellFooterStyle).AlignRight().Text(TotalBilled.ToString("C")).SemiBold();
                    table.Cell().Element(CellFooterStyle).AlignRight().Text(TotalPaid.ToString("C")).SemiBold();
                    table.Cell().Element(CellFooterStyle).AlignRight().Text(TotalOutstanding.ToString("C")).SemiBold();
                });

                // Add a notes section with proper padding
                column.Item().Column(notes =>
                {
                    notes.Item().PaddingBottom(5).Text("NOTES").FontSize(12).Bold();
                    notes.Item().Text("* Outstanding amount includes all unpaid and partially paid bills.");
                    notes.Item().Text($"* Report generated on {DateTime.Now:MMMM dd, yyyy} at {DateTime.Now:h:mm tt}");
                });
            });
        }
        private void ComposeFooter(IContainer container)
        {
            container.BorderTop(1).BorderColor(Colors.Grey.Lighten2).PaddingTop(5).Row(row =>
            {
                row.RelativeColumn().Text(t =>
                {
                    t.Span("Page ");
                    t.CurrentPageNumber();
                });
                row.RelativeColumn().AlignRight().Text($"Apartment Billing System | {DateTime.Now.Year}");
            });
        }

        private IContainer CellStyle(IContainer container)
        {
            return container
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Lighten2)
                .PaddingVertical(5);
        }

        private IContainer CellHeaderStyle(IContainer container)
        {
            return container
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Medium)
                .PaddingVertical(5)
                .Background(Colors.Grey.Lighten4);
        }

        private IContainer CellFooterStyle(IContainer container)
        {
            return container
                .BorderTop(1)
                .BorderBottom(1)
                .BorderColor(Colors.Grey.Medium)
                .PaddingVertical(5)
                .Background(Colors.Grey.Lighten4);
        }
    }
}