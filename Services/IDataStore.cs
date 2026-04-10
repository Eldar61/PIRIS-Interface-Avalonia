using AutoService.Client.Models;
using System.Collections.ObjectModel;

namespace AutoService.Client.Services;

public interface IDataStore
{
    ObservableCollection<ClientModel> Clients { get; }
    ObservableCollection<ServiceItemModel> Services { get; }
    ObservableCollection<OrderModel> Orders { get; }
    ObservableCollection<EmployeeModel> Employees { get; }

    void SaveClient(ClientModel model);
    void DeleteClient(Guid id);

    void SaveService(ServiceItemModel model);
    void DeleteService(Guid id);

    void SaveOrder(OrderModel model);
    void DeleteOrder(Guid id);

    void SaveEmployee(EmployeeModel model);
    void DeleteEmployee(Guid id);

    string GenerateNextOrderNumber();
}
