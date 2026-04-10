using AutoService.Client.Models;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace AutoService.Client.ViewModels.Editors;

public sealed class EmployeeEditorViewModel : ViewModelBase
{
    private readonly Guid _employeeId;
    private string _fullName = string.Empty;
    private string _position = string.Empty;
    private string _specialization = string.Empty;
    private string _phone = string.Empty;
    private string _email = string.Empty;
    private string _selectedStatus = "На работе";
    private string _validationMessage = string.Empty;

    public EmployeeEditorViewModel(EmployeeModel? source = null)
    {
        _employeeId = source?.Id ?? Guid.NewGuid();
        _fullName = source?.FullName ?? string.Empty;
        _position = source?.Position ?? string.Empty;
        _specialization = source?.Specialization ?? string.Empty;
        _phone = source?.Phone ?? string.Empty;
        _email = source?.Email ?? string.Empty;
        _selectedStatus = source?.Status ?? "На работе";

        StatusOptions = new[] { "На работе", "Занят ремонтом", "Отпуск" };
        Schedule = new ObservableCollection<ScheduleDraft>(
            (source?.Schedule ?? CreateDefaultSchedule())
            .Select(x => new ScheduleDraft
            {
                DayName = x.DayName,
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                IsDayOff = x.IsDayOff
            }));

        SaveCommand = new RelayCommand(Save);
        CancelCommand = new RelayCommand(() => CloseRequested?.Invoke(this, false));
    }

    public event EventHandler<bool>? CloseRequested;

    public IReadOnlyList<string> StatusOptions { get; }
    public ObservableCollection<ScheduleDraft> Schedule { get; }
    public IRelayCommand SaveCommand { get; }
    public IRelayCommand CancelCommand { get; }
    public EmployeeModel? ResultEmployee { get; private set; }
    public string Title => string.IsNullOrWhiteSpace(FullName) ? "Новый сотрудник" : "Редактирование сотрудника";

    public string FullName
    {
        get => _fullName;
        set => SetProperty(ref _fullName, value);
    }

    public string Position
    {
        get => _position;
        set => SetProperty(ref _position, value);
    }

    public string Specialization
    {
        get => _specialization;
        set => SetProperty(ref _specialization, value);
    }

    public string Phone
    {
        get => _phone;
        set => SetProperty(ref _phone, value);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string SelectedStatus
    {
        get => _selectedStatus;
        set => SetProperty(ref _selectedStatus, value);
    }

    public string ValidationMessage
    {
        get => _validationMessage;
        set => SetProperty(ref _validationMessage, value);
    }

    private void Save()
    {
        if (string.IsNullOrWhiteSpace(FullName))
        {
            ValidationMessage = "Укажите ФИО сотрудника.";
            return;
        }

        ResultEmployee = new EmployeeModel
        {
            Id = _employeeId,
            FullName = FullName.Trim(),
            Position = Position.Trim(),
            Specialization = Specialization.Trim(),
            Phone = Phone.Trim(),
            Email = Email.Trim(),
            Status = SelectedStatus,
            Schedule = new ObservableCollection<EmployeeScheduleEntry>(Schedule.Select(x => new EmployeeScheduleEntry
            {
                DayName = x.DayName,
                StartTime = x.StartTime,
                EndTime = x.EndTime,
                IsDayOff = x.IsDayOff
            }))
        };

        ValidationMessage = string.Empty;
        CloseRequested?.Invoke(this, true);
    }

    private static IEnumerable<EmployeeScheduleEntry> CreateDefaultSchedule()
    {
        return new[]
        {
            new EmployeeScheduleEntry { DayName = "Понедельник", StartTime = "09:00", EndTime = "18:00" },
            new EmployeeScheduleEntry { DayName = "Вторник", StartTime = "09:00", EndTime = "18:00" },
            new EmployeeScheduleEntry { DayName = "Среда", StartTime = "09:00", EndTime = "18:00" },
            new EmployeeScheduleEntry { DayName = "Четверг", StartTime = "09:00", EndTime = "18:00" },
            new EmployeeScheduleEntry { DayName = "Пятница", StartTime = "09:00", EndTime = "18:00" },
            new EmployeeScheduleEntry { DayName = "Суббота", IsDayOff = true },
            new EmployeeScheduleEntry { DayName = "Воскресенье", IsDayOff = true }
        };
    }
}

public sealed class ScheduleDraft : ViewModelBase
{
    private string _dayName = string.Empty;
    private string _startTime = "09:00";
    private string _endTime = "18:00";
    private bool _isDayOff;

    public string DayName
    {
        get => _dayName;
        set => SetProperty(ref _dayName, value);
    }

    public string StartTime
    {
        get => _startTime;
        set => SetProperty(ref _startTime, value);
    }

    public string EndTime
    {
        get => _endTime;
        set => SetProperty(ref _endTime, value);
    }

    public bool IsDayOff
    {
        get => _isDayOff;
        set => SetProperty(ref _isDayOff, value);
    }
}
