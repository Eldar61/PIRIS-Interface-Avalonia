using System.Collections.ObjectModel;

namespace AutoService.Client.Models;

public sealed class EmployeeModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string FullName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public ObservableCollection<EmployeeScheduleEntry> Schedule { get; set; } = new();

    public EmployeeModel Clone()
    {
        return new EmployeeModel
        {
            Id = Id,
            FullName = FullName,
            Position = Position,
            Specialization = Specialization,
            Phone = Phone,
            Email = Email,
            Status = Status,
            Schedule = new ObservableCollection<EmployeeScheduleEntry>(Schedule.Select(x => x.Clone()))
        };
    }
}
