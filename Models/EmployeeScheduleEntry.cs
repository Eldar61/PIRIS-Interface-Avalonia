namespace AutoService.Client.Models;

public sealed class EmployeeScheduleEntry
{
    public string DayName { get; set; } = string.Empty;
    public string StartTime { get; set; } = "09:00";
    public string EndTime { get; set; } = "18:00";
    public bool IsDayOff { get; set; }

    public string TimeRange => IsDayOff ? "Выходной" : $"{StartTime} – {EndTime}";

    public EmployeeScheduleEntry Clone()
    {
        return new EmployeeScheduleEntry
        {
            DayName = DayName,
            StartTime = StartTime,
            EndTime = EndTime,
            IsDayOff = IsDayOff
        };
    }
}
