using AutoService.Client.Services;

namespace AutoService.Client;

public sealed class AppServices
{
    public AppServices()
    {
        DataStore = new MockDataStore();
        AuthService = new MockAuthService();
        ExcelExportService = new ExcelExportService();
    }

    public IDataStore DataStore { get; }
    public IAuthService AuthService { get; }
    public IExcelExportService ExcelExportService { get; }
}
