namespace AutoService.Client.Models;

public sealed class CarModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string PlateNumber { get; set; } = string.Empty;
    public int Year { get; set; }

    public string DisplayName => $"{Brand} {Model} • {PlateNumber}";
    public string YearLabel => $"Год: {Year}";

    public CarModel Clone()
    {
        return new CarModel
        {
            Id = Id,
            Brand = Brand,
            Model = Model,
            PlateNumber = PlateNumber,
            Year = Year
        };
    }
}
