using CommunityToolkit.Mvvm.Input;

namespace AutoService.Client.ViewModels;

public sealed class MainWindowViewModel : ViewModelBase
{
    private string _currentSection = "Клиенты";
    private object _currentSectionViewModel;

    public MainWindowViewModel(AppServices services, string currentUser)
    {
        CurrentUser = currentUser;
        Clients = new ClientsViewModel(services.DataStore);
        Services = new ServicesViewModel(services.DataStore);
        Orders = new OrdersViewModel(services.DataStore, services.ExcelExportService);
        Employees = new EmployeesViewModel(services.DataStore);

        _currentSectionViewModel = Clients;
        ExitCommand = new RelayCommand(() => ExitRequested?.Invoke(this, EventArgs.Empty));
    }

    public event EventHandler? ExitRequested;

    public string CurrentUser { get; }
    public ClientsViewModel Clients { get; }
    public ServicesViewModel Services { get; }
    public OrdersViewModel Orders { get; }
    public EmployeesViewModel Employees { get; }

    public IRelayCommand ExitCommand { get; }

    public string CurrentSection
    {
        get => _currentSection;
        private set
        {
            if (SetProperty(ref _currentSection, value))
            {
                OnPropertyChanged(nameof(CurrentSectionTitle));
            }
        }
    }

    public string CurrentSectionTitle => CurrentSection;

    public object CurrentSectionViewModel
    {
        get => _currentSectionViewModel;
        private set => SetProperty(ref _currentSectionViewModel, value);
    }

    public void NavigateTo(string sectionName)
    {
        CurrentSection = sectionName;
        CurrentSectionViewModel = sectionName switch
        {
            "Клиенты" => Clients,
            "Услуги" => Services,
            "Заказы" => Orders,
            "Сотрудники" => Employees,
            _ => Clients
        };
    }
}
