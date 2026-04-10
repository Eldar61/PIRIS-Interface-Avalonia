using AutoService.Client.Models;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using ClosedXML.Excel;

namespace AutoService.Client.Services;

public sealed class ExcelExportService : IExcelExportService
{
    public async Task ExportOrdersAsync(Window owner, IEnumerable<OrderModel> orders)
    {
        var file = await owner.StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
        {
            Title = "Сохранить Excel-файл с заказами",
            SuggestedFileName = $"orders-{DateTime.Now:yyyyMMdd-HHmm}",
            DefaultExtension = "xlsx",
            ShowOverwritePrompt = true,
            FileTypeChoices = new[]
            {
                new FilePickerFileType("Excel Workbook")
                {
                    Patterns = new[] { "*.xlsx" }
                }
            }
        });

        if (file is null)
        {
            return;
        }

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Заказы");

        sheet.Cell(1, 1).Value = "№ заказа";
        sheet.Cell(1, 2).Value = "Клиент";
        sheet.Cell(1, 3).Value = "Автомобиль";
        sheet.Cell(1, 4).Value = "Дата создания";
        sheet.Cell(1, 5).Value = "Плановая дата";
        sheet.Cell(1, 6).Value = "Статус";
        sheet.Cell(1, 7).Value = "Услуги";
        sheet.Cell(1, 8).Value = "Итог";

        var row = 2;
        foreach (var order in orders)
        {
            sheet.Cell(row, 1).Value = order.Number;
            sheet.Cell(row, 2).Value = order.ClientName;
            sheet.Cell(row, 3).Value = order.CarDisplay;
            sheet.Cell(row, 4).Value = order.CreatedAtLabel;
            sheet.Cell(row, 5).Value = order.ScheduledForLabel;
            sheet.Cell(row, 6).Value = order.Status;
            sheet.Cell(row, 7).Value = string.Join("; ", order.Items.Select(x => $"{x.ServiceName} x{x.Quantity}"));
            sheet.Cell(row, 8).Value = order.TotalAmount;
            row++;
        }

        sheet.Range(1, 1, 1, 8).Style.Font.Bold = true;
        sheet.Column(8).Style.NumberFormat.Format = "# ##0";
        sheet.Columns().AdjustToContents();

        await using var stream = await file.OpenWriteAsync();
        workbook.SaveAs(stream);
        await stream.FlushAsync();
    }
}
