using System.Collections.ObjectModel;

namespace AutoService.Client.Models;

public sealed class OrderModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Number { get; set; } = string.Empty;
    public Guid ClientId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public Guid CarId { get; set; }
    public string CarDisplay { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime ScheduledFor { get; set; }
    public string Status { get; set; } = string.Empty;
    public ObservableCollection<OrderLineModel> Items { get; set; } = new();

    public decimal TotalAmount => Items.Sum(x => x.LineTotal);
    public string TotalLabel => $"{TotalAmount:N0} ₽";
    public string CreatedAtLabel => CreatedAt.ToString("dd.MM.yyyy HH:mm");
    public string ScheduledForLabel => ScheduledFor.ToString("dd.MM.yyyy");

    public OrderModel Clone()
    {
        return new OrderModel
        {
            Id = Id,
            Number = Number,
            ClientId = ClientId,
            ClientName = ClientName,
            CarId = CarId,
            CarDisplay = CarDisplay,
            CreatedAt = CreatedAt,
            ScheduledFor = ScheduledFor,
            Status = Status,
            Items = new ObservableCollection<OrderLineModel>(Items.Select(x => x.Clone()))
        };
    }
}
