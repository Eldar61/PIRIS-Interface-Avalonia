using AutoService.Client.Models;
using System.Collections.ObjectModel;
using System.Globalization;

namespace AutoService.Client.Services;

public sealed class MockDataStore : IDataStore
{
    public ObservableCollection<ClientModel> Clients { get; } = new();
    public ObservableCollection<ServiceItemModel> Services { get; } = new();
    public ObservableCollection<OrderModel> Orders { get; } = new();
    public ObservableCollection<EmployeeModel> Employees { get; } = new();

    public MockDataStore()
    {
        Seed();
    }

    public void SaveClient(ClientModel model)
    {
        Upsert(Clients, model, x => x.Id == model.Id);
    }

    public void DeleteClient(Guid id)
    {
        Delete(Clients, x => x.Id == id);
    }

    public void SaveService(ServiceItemModel model)
    {
        Upsert(Services, model, x => x.Id == model.Id);
    }

    public void DeleteService(Guid id)
    {
        Delete(Services, x => x.Id == id);
    }

    public void SaveOrder(OrderModel model)
    {
        Upsert(Orders, model, x => x.Id == model.Id);
    }

    public void DeleteOrder(Guid id)
    {
        Delete(Orders, x => x.Id == id);
    }

    public void SaveEmployee(EmployeeModel model)
    {
        Upsert(Employees, model, x => x.Id == model.Id);
    }

    public void DeleteEmployee(Guid id)
    {
        Delete(Employees, x => x.Id == id);
    }

    public string GenerateNextOrderNumber()
    {
        var numbers = Orders
            .Select(x => x.Number)
            .Where(x => x.StartsWith("ORD-", StringComparison.OrdinalIgnoreCase))
            .Select(x =>
            {
                var suffix = x.Replace("ORD-", string.Empty, StringComparison.OrdinalIgnoreCase);
                return int.TryParse(suffix, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
                    ? value
                    : 0;
            })
            .ToList();

        var next = (numbers.Count == 0 ? 0 : numbers.Max()) + 1;
        return $"ORD-{next:D4}";
    }

    private static void Upsert<T>(ObservableCollection<T> collection, T item, Func<T, bool> predicate)
    {
        var index = collection
            .Select((value, idx) => new { value, idx })
            .FirstOrDefault(x => predicate(x.value))
            ?.idx;

        if (index is int i)
        {
            collection[i] = item;
        }
        else
        {
            collection.Add(item);
        }
    }

    private static void Delete<T>(ObservableCollection<T> collection, Func<T, bool> predicate)
    {
        var item = collection.FirstOrDefault(predicate);
        if (item is not null)
        {
            collection.Remove(item);
        }
    }

    private void Seed()
    {
        var client1 = new ClientModel
        {
            FullName = "Иван Петров",
            Phone = "+7 (999) 123-45-67",
            Email = "ivan.petrov@mail.ru",
            Cars = new ObservableCollection<CarModel>
            {
                new() { Brand = "Lada", Model = "Granta", PlateNumber = "А111АА77", Year = 2019 },
                new() { Brand = "Kia", Model = "Rio", PlateNumber = "В222ВВ77", Year = 2021 }
            }
        };

        var client2 = new ClientModel
        {
            FullName = "Мария Соколова",
            Phone = "+7 (921) 555-11-22",
            Email = "sokolova.auto@mail.ru",
            Cars = new ObservableCollection<CarModel>
            {
                new() { Brand = "Toyota", Model = "Corolla", PlateNumber = "С333СС77", Year = 2018 }
            }
        };

        var client3 = new ClientModel
        {
            FullName = "Алексей Смирнов",
            Phone = "+7 (903) 222-88-99",
            Email = "asmirnov@mail.ru",
            Cars = new ObservableCollection<CarModel>
            {
                new() { Brand = "BMW", Model = "320", PlateNumber = "D444DD77", Year = 2020 },
                new() { Brand = "Volkswagen", Model = "Tiguan", PlateNumber = "Е555ЕЕ77", Year = 2022 }
            }
        };

        Clients.Add(client1);
        Clients.Add(client2);
        Clients.Add(client3);

        Services.Add(new ServiceItemModel
        {
            Name = "Компьютерная диагностика",
            Category = "Диагностика",
            Price = 1500,
            DurationMinutes = 45,
            Description = "Полная проверка основных электронных систем автомобиля."
        });
        Services.Add(new ServiceItemModel
        {
            Name = "Замена масла и фильтра",
            Category = "ТО",
            Price = 2800,
            DurationMinutes = 60,
            Description = "Регламентная замена масла двигателя и масляного фильтра."
        });
        Services.Add(new ServiceItemModel
        {
            Name = "Замена тормозных колодок",
            Category = "ТО",
            Price = 3500,
            DurationMinutes = 90,
            Description = "Замена передних или задних тормозных колодок."
        });
        Services.Add(new ServiceItemModel
        {
            Name = "Ремонт электрики",
            Category = "Электрика",
            Price = 4200,
            DurationMinutes = 120,
            Description = "Поиск и устранение неисправностей электропроводки."
        });
        Services.Add(new ServiceItemModel
        {
            Name = "Шиномонтаж",
            Category = "Шиномонтаж",
            Price = 2200,
            DurationMinutes = 50,
            Description = "Снятие, монтаж, балансировка и установка колес."
        });
        Services.Add(new ServiceItemModel
        {
            Name = "Полировка кузова",
            Category = "Кузовной ремонт",
            Price = 6800,
            DurationMinutes = 180,
            Description = "Восстановление блеска и защита лакокрасочного покрытия."
        });
        Services.Add(new ServiceItemModel
        {
            Name = "Замена аккумулятора",
            Category = "Электрика",
            Price = 1200,
            DurationMinutes = 25,
            Description = "Снятие старого и установка нового аккумулятора."
        });
        Services.Add(new ServiceItemModel
        {
            Name = "Развал-схождение",
            Category = "Диагностика",
            Price = 3000,
            DurationMinutes = 70,
            Description = "Регулировка углов установки колес."
        });

        var diagnostics = Services.First(x => x.Name == "Компьютерная диагностика");
        var oilChange = Services.First(x => x.Name == "Замена масла и фильтра");
        var pads = Services.First(x => x.Name == "Замена тормозных колодок");
        var wheel = Services.First(x => x.Name == "Шиномонтаж");

        Orders.Add(new OrderModel
        {
            Number = "ORD-0001",
            ClientId = client1.Id,
            ClientName = client1.FullName,
            CarId = client1.Cars[0].Id,
            CarDisplay = client1.Cars[0].DisplayName,
            CreatedAt = DateTime.Now.AddDays(-3),
            ScheduledFor = DateTime.Now.AddDays(1),
            Status = "В работе",
            Items = new ObservableCollection<OrderLineModel>
            {
                new() { ServiceId = diagnostics.Id, ServiceName = diagnostics.Name, Quantity = 1, UnitPrice = diagnostics.Price },
                new() { ServiceId = oilChange.Id, ServiceName = oilChange.Name, Quantity = 1, UnitPrice = oilChange.Price }
            }
        });

        Orders.Add(new OrderModel
        {
            Number = "ORD-0002",
            ClientId = client2.Id,
            ClientName = client2.FullName,
            CarId = client2.Cars[0].Id,
            CarDisplay = client2.Cars[0].DisplayName,
            CreatedAt = DateTime.Now.AddDays(-1),
            ScheduledFor = DateTime.Now.AddDays(2),
            Status = "Новый",
            Items = new ObservableCollection<OrderLineModel>
            {
                new() { ServiceId = pads.Id, ServiceName = pads.Name, Quantity = 1, UnitPrice = pads.Price }
            }
        });

        Orders.Add(new OrderModel
        {
            Number = "ORD-0003",
            ClientId = client3.Id,
            ClientName = client3.FullName,
            CarId = client3.Cars[1].Id,
            CarDisplay = client3.Cars[1].DisplayName,
            CreatedAt = DateTime.Now.AddDays(-5),
            ScheduledFor = DateTime.Now,
            Status = "Готов",
            Items = new ObservableCollection<OrderLineModel>
            {
                new() { ServiceId = wheel.Id, ServiceName = wheel.Name, Quantity = 1, UnitPrice = wheel.Price },
                new() { ServiceId = diagnostics.Id, ServiceName = diagnostics.Name, Quantity = 1, UnitPrice = diagnostics.Price }
            }
        });

        Employees.Add(new EmployeeModel
        {
            FullName = "Сергей Орлов",
            Position = "Мастер-приёмщик",
            Specialization = "Диагностика",
            Phone = "+7 (900) 111-22-33",
            Email = "orlov@autoservice.local",
            Status = "На работе",
            Schedule = CreateStandardSchedule()
        });

        Employees.Add(new EmployeeModel
        {
            FullName = "Дмитрий Лебедев",
            Position = "Автомеханик",
            Specialization = "ТО и тормозная система",
            Phone = "+7 (900) 444-55-66",
            Email = "lebedev@autoservice.local",
            Status = "Занят ремонтом",
            Schedule = CreateStandardSchedule()
        });

        Employees.Add(new EmployeeModel
        {
            FullName = "Артём Волков",
            Position = "Автоэлектрик",
            Specialization = "Электрика",
            Phone = "+7 (900) 777-88-99",
            Email = "volkov@autoservice.local",
            Status = "На работе",
            Schedule = CreateStandardSchedule()
        });

        Employees.Add(new EmployeeModel
        {
            FullName = "Ольга Васильева",
            Position = "Администратор",
            Specialization = "Документооборот",
            Phone = "+7 (900) 222-33-44",
            Email = "vasilieva@autoservice.local",
            Status = "Отпуск",
            Schedule = CreateVacationSchedule()
        });
    }

    private static ObservableCollection<EmployeeScheduleEntry> CreateStandardSchedule()
    {
        return new ObservableCollection<EmployeeScheduleEntry>
        {
            new() { DayName = "Понедельник", StartTime = "09:00", EndTime = "18:00" },
            new() { DayName = "Вторник", StartTime = "09:00", EndTime = "18:00" },
            new() { DayName = "Среда", StartTime = "09:00", EndTime = "18:00" },
            new() { DayName = "Четверг", StartTime = "09:00", EndTime = "18:00" },
            new() { DayName = "Пятница", StartTime = "09:00", EndTime = "18:00" },
            new() { DayName = "Суббота", IsDayOff = true },
            new() { DayName = "Воскресенье", IsDayOff = true }
        };
    }

    private static ObservableCollection<EmployeeScheduleEntry> CreateVacationSchedule()
    {
        return new ObservableCollection<EmployeeScheduleEntry>
        {
            new() { DayName = "Понедельник", IsDayOff = true },
            new() { DayName = "Вторник", IsDayOff = true },
            new() { DayName = "Среда", IsDayOff = true },
            new() { DayName = "Четверг", IsDayOff = true },
            new() { DayName = "Пятница", IsDayOff = true },
            new() { DayName = "Суббота", IsDayOff = true },
            new() { DayName = "Воскресенье", IsDayOff = true }
        };
    }
}
