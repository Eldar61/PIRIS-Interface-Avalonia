using System.Collections.ObjectModel;

namespace AutoService.Client.Models;

public sealed class ClientModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public ObservableCollection<CarModel> Cars { get; set; } = new();

    public ClientModel Clone()
    {
        return new ClientModel
        {
            Id = Id,
            FullName = FullName,
            Phone = Phone,
            Email = Email,
            Cars = new ObservableCollection<CarModel>(Cars.Select(x => x.Clone()))
        };
    }
}
