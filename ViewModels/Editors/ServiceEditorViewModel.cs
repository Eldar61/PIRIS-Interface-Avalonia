using AutoService.Client.Models;
using CommunityToolkit.Mvvm.Input;

namespace AutoService.Client.ViewModels.Editors;

public sealed class ServiceEditorViewModel : ViewModelBase
{
    private readonly Guid _serviceId;
    private string _name = string.Empty;
    private string _selectedCategory = "Диагностика";
    private string _priceText = string.Empty;
    private string _durationText = string.Empty;
    private string _description = string.Empty;
    private string _validationMessage = string.Empty;

    public ServiceEditorViewModel(ServiceItemModel? source = null)
    {
        _serviceId = source?.Id ?? Guid.NewGuid();
        _name = source?.Name ?? string.Empty;
        _selectedCategory = source?.Category ?? "Диагностика";
        _priceText = source?.Price.ToString("0.##") ?? string.Empty;
        _durationText = source?.DurationMinutes.ToString() ?? "60";
        _description = source?.Description ?? string.Empty;

        Categories = new[] { "Диагностика", "Ремонт", "ТО", "Электрика", "Шиномонтаж", "Кузовной ремонт" };
        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(() => CloseRequested?.Invoke(this, false));
    }

    public event EventHandler<bool>? CloseRequested;

    public IReadOnlyList<string> Categories { get; }
    public IRelayCommand SaveCommand { get; }
    public IRelayCommand CancelCommand { get; }
    public ServiceItemModel? ResultService { get; private set; }
    public string Title => string.IsNullOrWhiteSpace(Name) ? "Новая услуга" : "Редактирование услуги";

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value);
    }

    public string SelectedCategory
    {
        get => _selectedCategory;
        set => SetProperty(ref _selectedCategory, value);
    }

    public string PriceText
    {
        get => _priceText;
        set => SetProperty(ref _priceText, value);
    }

    public string DurationText
    {
        get => _durationText;
        set => SetProperty(ref _durationText, value);
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value);
    }

    public string ValidationMessage
    {
        get => _validationMessage;
        set => SetProperty(ref _validationMessage, value);
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            ValidationMessage = "Укажите название услуги.";
            return;
        }

        if (!decimal.TryParse(PriceText.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var price))
        {
            ValidationMessage = "Цена должна быть числом.";
            return;
        }

        if (!int.TryParse(DurationText, out var duration))
        {
            ValidationMessage = "Длительность должна быть числом.";
            return;
        }

        ResultService = new ServiceItemModel
        {
            Id = _serviceId,
            Name = Name.Trim(),
            Category = SelectedCategory,
            Price = price,
            DurationMinutes = duration,
            Description = Description.Trim()
        };

        ValidationMessage = string.Empty;
        CloseRequested?.Invoke(this, true);
    }
}
