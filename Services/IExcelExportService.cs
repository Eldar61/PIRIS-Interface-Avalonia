using AutoService.Client.Models;
using Avalonia.Controls;

namespace AutoService.Client.Services;

public interface IExcelExportService
{
    Task ExportOrdersAsync(Window owner, IEnumerable<OrderModel> orders);
}
