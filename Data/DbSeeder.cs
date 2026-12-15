using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Constants;
using SkillSlot.Models;
using SkillSlot.Models.Enums;

namespace SkillSlot.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await dbContext.Database.MigrateAsync();
        var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        string[] roles = [RoleNames.Student, RoleNames.Admin];
        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        if (await dbContext.WorkshopCategories.AnyAsync())
        {
            return;
        }

        var programming = new WorkshopCategory
        {
            Name = "Программирование",
            Description = "Практические занятия по C#, Python и веб-разработке."
        };
        var design = new WorkshopCategory
        {
            Name = "Дизайн и UI",
            Description = "Прототипирование интерфейсов, типографика и дизайн-системы."
        };
        var gameDev = new WorkshopCategory
        {
            Name = "Игры и 3D",
            Description = "Основы игровых движков, логика сцен и 3D-моделирование."
        };

        dbContext.WorkshopCategories.AddRange(programming, design, gameDev);
        await dbContext.SaveChangesAsync();

        var trainer1 = new Trainer
        {
            FullName = "Александр Коваленко",
            Specialization = "ASP.NET Core и базы данных",
            IsActive = true
        };
        var trainer2 = new Trainer
        {
            FullName = "Мария Савченко",
            Specialization = "UX/UI дизайн и Figma",
            IsActive = true
        };
        var trainer3 = new Trainer
        {
            FullName = "Игорь Бондарь",
            Specialization = "Python и автоматизация",
            IsActive = true
        };

        dbContext.Trainers.AddRange(trainer1, trainer2, trainer3);
        await dbContext.SaveChangesAsync();

        var workshop1 = new Workshop
        {
            WorkshopCategoryId = programming.Id,
            Title = "Быстрый старт на Python",
            Description = "Практический интенсив для старта в Python: разберём переменные, условия, циклы, работу со списками и словарями, напишем функции и соберём рабочий консольный трекер задач с сохранением в файл. Подходит для новичков без опыта.",
            DurationMinutes = 90,
            IsPublished = true
        };
        var workshop2 = new Workshop
        {
            WorkshopCategoryId = programming.Id,
            Title = "Веб-приложения на ASP.NET Core",
            Description = "Пошагово соберём полноценное веб-приложение на ASP.NET Core Razor Pages: настроим маршрутизацию, серверную валидацию форм, подключим SQLite через Entity Framework Core, разберём миграции и внедрение зависимостей (DI).",
            DurationMinutes = 120,
            IsPublished = true
        };
        var workshop3 = new Workshop
        {
            WorkshopCategoryId = design.Id,
            Title = "Прототип лендинга в Figma",
            Description = "Спроектируем современный адаптивный лендинг в Figma с нуля: настроим модульную сетку, типографику, Auto Layout, соберём переиспользуемые компоненты и базовый UI-кит, готовый к передаче в разработку.",
            DurationMinutes = 90,
            IsPublished = true
        };
        var workshop4 = new Workshop
        {
            WorkshopCategoryId = gameDev.Id,
            Title = "Черновик мастер-класса по 3D",
            Description = "Неопубликованный мастер-класс для проверки скрытия черновиков в публичном каталоге.",
            DurationMinutes = 60,
            IsPublished = false
        };

        dbContext.Workshops.AddRange(workshop1, workshop2, workshop3, workshop4);
        await dbContext.SaveChangesAsync();

        var baseUtc = DateTime.UtcNow.Date.AddDays(2).AddHours(14);

        var sessions = new[]
        {
            new WorkshopSession
            {
                WorkshopId = workshop1.Id,
                TrainerId = trainer3.Id,
                StartsAtUtc = baseUtc,
                EndsAtUtc = baseUtc.AddMinutes(workshop1.DurationMinutes),
                Capacity = 15,
                RoomName = "Ауд. 204",
                Status = SessionStatus.Scheduled
            },
            new WorkshopSession
            {
                WorkshopId = workshop2.Id,
                TrainerId = trainer1.Id,
                StartsAtUtc = baseUtc.AddDays(1),
                EndsAtUtc = baseUtc.AddDays(1).AddMinutes(workshop2.DurationMinutes),
                Capacity = 12,
                RoomName = "Лаб. 310",
                Status = SessionStatus.Scheduled
            },
            new WorkshopSession
            {
                WorkshopId = workshop3.Id,
                TrainerId = trainer2.Id,
                StartsAtUtc = baseUtc.AddDays(2).AddHours(2),
                EndsAtUtc = baseUtc.AddDays(2).AddHours(2).AddMinutes(workshop3.DurationMinutes),
                Capacity = 10,
                RoomName = "Ауд. 108",
                Status = SessionStatus.Scheduled
            }
        };

        dbContext.WorkshopSessions.AddRange(sessions);
        await dbContext.SaveChangesAsync();
    }
}
