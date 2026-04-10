namespace AutoService.Client.Models;

public sealed class ServiceItemModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int DurationMinutes { get; set; }
    public string Description { get; set; } = string.Empty;

    public string PriceLabel => $"{Price:N0} ₽";
    public string DurationLabel => $"{DurationMinutes} мин";

    public ServiceItemModel Clone()
    {
        return new ServiceItemModel
        {
            Id = Id,
            Name = Name,
            Category = Category,
            Price = Price,
            DurationMinutes = DurationMinutes,
            Description = Description
        };
    }
}
