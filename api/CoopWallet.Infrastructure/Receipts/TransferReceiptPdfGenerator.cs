using CoopWallet.Application.Abstractions;
using CoopWallet.Application.Dto;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace CoopWallet.Infrastructure.Receipts;

public sealed class TransferReceiptPdfGenerator : ITransferReceiptPdfGenerator
{
    static TransferReceiptPdfGenerator()
    {
        QuestPDF.Settings.License = LicenseType.Community;
    }

    public byte[] Generate(TransferReceiptResponse receipt)
    {
        return Document.Create(document =>
        {
            document.Page(page =>
            {
                page.Size(210, 297, Unit.Millimetre);
                page.Margin(20, Unit.Millimetre);
                page.DefaultTextStyle(style => style.FontSize(10).FontColor(Colors.Grey.Darken2));
                page.Header().Text("CoopWallet · Comprobante de transferencia")
                    .SemiBold().FontSize(18).FontColor(Colors.Blue.Darken2);
                page.Content().Column(column =>
                {
                    column.Spacing(8);
                    column.Item().Text($"Referencia: {receipt.Reference}").SemiBold().FontSize(12);
                    column.Item().Text($"Fecha UTC: {receipt.ConfirmedAtUtc:yyyy-MM-dd HH:mm:ss}");
                    column.Item().Table(table =>
                    {
                        table.ColumnsDefinition(columns =>
                        {
                            columns.RelativeColumn(2);
                            columns.RelativeColumn(3);
                        });
                        table.Cell().Element(container => WriteCell(container, "Cuenta de origen", bold: true));
                        table.Cell().Element(container => WriteCell(container, receipt.SourceAccountNumber));
                        table.Cell().Element(container => WriteCell(container, "Cuenta de destino", bold: true));
                        table.Cell().Element(container => WriteCell(container, receipt.DestinationAccountNumber));
                        table.Cell().Element(container => WriteCell(container, "Monto", bold: true));
                        table.Cell().Element(container => WriteCell(container, $"HNL {receipt.Amount:N2}", bold: true));
                        table.Cell().Element(container => WriteCell(container, "Descripción", bold: true));
                        table.Cell().Element(container => WriteCell(container, receipt.Description));
                        table.Cell().Element(container => WriteCell(container, "Saldo origen después", bold: true));
                        table.Cell().Element(container => WriteCell(container, $"HNL {receipt.SourceBalanceAfter:N2}"));
                        table.Cell().Element(container => WriteCell(container, "Saldo destino después", bold: true));
                        table.Cell().Element(container => WriteCell(container, $"HNL {receipt.DestinationBalanceAfter:N2}"));
                    });
                    column.Item().PaddingTop(15).Text("Comprobante académico generado por CoopWallet. No constituye un comprobante bancario firmado digitalmente.")
                        .FontSize(8).FontColor(Colors.Grey.Medium);
                });
                page.Footer().AlignCenter().Text($"CoopWallet · {receipt.TransferId}");
            });
        }).GeneratePdf();
    }

    private static void WriteCell(IContainer container, string value, bool bold = false)
    {
        var text = container.Padding(6).Border(0.5f).BorderColor(Colors.Grey.Lighten2).Text(value);
        if (bold)
        {
            text.SemiBold();
        }
    }
}
