namespace AutoService.Client.Models;

public sealed class OrderLineModel
{
    public Guid ServiceId { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public decimal LineTotal => Quantity * UnitPrice;
    public string UnitPriceLabel => $"{UnitPrice:N0} ₽";
    public string LineTotalLabel => $"{LineTotal:N0} ₽";

    public OrderLineModel Clone()
    {
        return new OrderLineModel
        {
            ServiceId = ServiceId,
            ServiceName = ServiceName,
            Quantity = Quantity,
            UnitPrice = UnitPrice
        };
    }
}
