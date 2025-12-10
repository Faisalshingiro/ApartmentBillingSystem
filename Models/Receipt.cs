using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ApartmentBillingSystem.Models
{
    public class Receipt
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [Display(Name = "Payment")]
        public int PaymentId { get; set; }

        [Required]
        [Display(Name = "Receipt Number")]
        [StringLength(20)]
        public string ReceiptNumber { get; set; } = GenerateReceiptNumber();

        [Required]
        [Display(Name = "Issue Date")]
        public DateTime IssueDate { get; set; } = DateTime.Now;

        [Display(Name = "Notes")]
        [StringLength(500)]
        public string? Notes { get; set; }

        // Navigation properties
        [ForeignKey("PaymentId")]
        public virtual Payment Payment { get; set; } = null!;

        // Helper method to generate receipt number
        public static string GenerateReceiptNumber()
        {
            return $"RCPT-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
        }

        public byte[] GeneratePdf()
        {
            QuestPDF.Settings.License = LicenseType.Community;

            var document = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(2, Unit.Centimetre);
                    page.PageColor(Colors.White);
                    page.DefaultTextStyle(x => x.FontSize(12));

                    // Header
                    page.Header().Element(ComposeHeader);

                    // Content
                    page.Content().Element(ComposeContent);

                    // Footer
                    page.Footer().Element(ComposeFooter);
                });
            });

            return document.GeneratePdf();
        }

        private void ComposeHeader(IContainer container)
        {
            container.Row(row =>
            {
                row.RelativeColumn().Column(column =>
                {
                    column.Item().Text("APARTMENT BILLING SYSTEM")
                        .FontSize(20).Bold().FontColor(Colors.Blue.Medium);
                    column.Item().Text("123 Apartment Complex, City").FontSize(10);
                    column.Item().Text($"Receipt: {ReceiptNumber}").FontSize(10);
                });
            });
        }

        private void ComposeContent(IContainer container)
        {
            container.PaddingVertical(10).Column(column =>
            {
                column.Spacing(5);

                // Title
                column.Item().Text("PAYMENT RECEIPT").FontSize(16).SemiBold();
                column.Item().Text($"Date: {IssueDate:dd MMMM yyyy}").FontSize(12);

                // Divider
                column.Item().PaddingVertical(10).LineHorizontal(1).LineColor(Colors.Grey.Medium);

                // Payment Details
                column.Item().Text("PAYMENT DETAILS").SemiBold().FontSize(12);

                // Grid for details
                column.Item().Table(table =>
                {
                    table.ColumnsDefinition(columns =>
                    {
                        columns.ConstantColumn(100);
                        columns.RelativeColumn();
                    });

                    table.Cell().Element(CellStyle).Text("Receipt Number:");
                    table.Cell().Element(CellStyle).Text(ReceiptNumber);

                    table.Cell().Element(CellStyle).Text("Payment Date:");
                    table.Cell().Element(CellStyle).Text(IssueDate.ToString("dd/MM/yyyy hh:mm tt"));

                    table.Cell().Element(CellStyle).Text("Payment Method:");
                    table.Cell().Element(CellStyle).Text(Payment?.PaymentMethod ?? "N/A");

                    table.Cell().Element(CellStyle).Text("Amount Paid:");
                    table.Cell().Element(CellStyle).Text(Payment?.Amount.ToString("C") ?? "$0.00").Bold();

                    if (!string.IsNullOrEmpty(Notes))
                    {
                        table.Cell().ColumnSpan(2).Element(CellStyle).Text("Notes:");
                        table.Cell().ColumnSpan(2).Element(CellStyle).Text(Notes);
                    }
                });

                // Thank you message
                column.Item().PaddingTop(20).Text("Thank you for your payment!").Italic();
            });
        }

        private void ComposeFooter(IContainer container)
        {
            container.AlignCenter().Text(text =>
            {
                text.Span("Page ");
                text.CurrentPageNumber();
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