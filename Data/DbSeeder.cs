using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SkillSlot.Models;

namespace SkillSlot.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        var db = services.GetRequiredService<ApplicationDbContext>();
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        foreach (var role in new[] { "Student", "Admin" })
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));

        if (await db.WorkshopCategories.AnyAsync()) return;

        var programming = new WorkshopCategory { Name = "Программирование", Description = "Практические занятия по IT" };
        var design = new WorkshopCategory { Name = "Дизайн", Description = "Творческие мастер-классы" };
        db.WorkshopCategories.AddRange(programming, design);
        await db.SaveChangesAsync();

        var workshops = new[]
        {
            new Workshop { WorkshopCategoryId = programming.Id, Title = "Основы C#", Description = "Знакомство с языком C# и создание первой программы.", DurationMinutes = 90, IsPublished = true },
            new Workshop { WorkshopCategoryId = programming.Id, Title = "Создание веб-сайта", Description = "Основы HTML, CSS и ASP.NET Core на практике.", DurationMinutes = 120, IsPublished = true },
            new Workshop { WorkshopCategoryId = design.Id, Title = "Основы графического дизайна", Description = "Композиция, цвет и визуальная коммуникация.", DurationMinutes = 60, IsPublished = true }
        };
        db.Workshops.AddRange(workshops);
        db.Trainers.AddRange(
            new Trainer { FullName = "Александр Иванов", Specialization = "C# и .NET" },
            new Trainer { FullName = "Мария Петрова", Specialization = "Веб-дизайн" });
        await db.SaveChangesAsync();

        var trainers = await db.Trainers.ToListAsync();
        var now = DateTime.UtcNow;
        db.WorkshopSessions.AddRange(
            new WorkshopSession { WorkshopId = workshops[0].Id, TrainerId = trainers[0].Id, StartsAtUtc = now.AddDays(1), EndsAtUtc = now.AddDays(1).AddMinutes(90), Capacity = 10, RoomName = "Аудитория 101" },
            new WorkshopSession { WorkshopId = workshops[1].Id, TrainerId = trainers[0].Id, StartsAtUtc = now.AddDays(2), EndsAtUtc = now.AddDays(2).AddMinutes(120), Capacity = 8, RoomName = "Аудитория 102" },
            new WorkshopSession { WorkshopId = workshops[2].Id, TrainerId = trainers[1].Id, StartsAtUtc = now.AddDays(3), EndsAtUtc = now.AddDays(3).AddMinutes(60), Capacity = 12, RoomName = "Студия 2" });
        await db.SaveChangesAsync();
    }
}
