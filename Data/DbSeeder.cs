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
        var userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        string[] roles = [RoleNames.Student, RoleNames.Admin];
        foreach (var roleName in roles)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        var adminEmailsRaw = Environment.GetEnvironmentVariable("ADMIN_EMAIL") ?? string.Empty;
        var adminEmails = adminEmailsRaw
            .Split([',', ';'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var adminPassword = Environment.GetEnvironmentVariable("ADMIN_PASSWORD");
        var adminFullName = Environment.GetEnvironmentVariable("ADMIN_FULLNAME")?.Trim();

        foreach (var adminEmail in adminEmails)
        {
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser is null && !string.IsNullOrWhiteSpace(adminPassword))
            {
                adminUser = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = string.IsNullOrWhiteSpace(adminFullName) ? adminEmail.Split('@')[0] : adminFullName,
                    CreatedAtUtc = DateTime.UtcNow
                };
                var created = await userManager.CreateAsync(adminUser, adminPassword);
                if (!created.Succeeded)
                {
                    adminUser = null;
                }
            }

            if (adminUser is not null)
            {
                if (!await userManager.IsInRoleAsync(adminUser, RoleNames.Student))
                {
                    await userManager.AddToRoleAsync(adminUser, RoleNames.Student);
                }
                if (!await userManager.IsInRoleAsync(adminUser, RoleNames.Admin))
                {
                    await userManager.AddToRoleAsync(adminUser, RoleNames.Admin);
                }
            }
        }

        if (await dbContext.WorkshopCategories.AnyAsync())
        {
            return;
        }

        var programming = new WorkshopCategory
        {
            Name = "Программирование",
            Description = "Практические занятия по C#, Python, TypeScript и серверной разработке."
        };
        var design = new WorkshopCategory
        {
            Name = "Дизайн и UI",
            Description = "Прототипирование интерфейсов, типографика, дизайн-системы и моушн."
        };
        var gameDev = new WorkshopCategory
        {
            Name = "Игры и 3D",
            Description = "Основы игровых движков, логика сцен, шейдеры и 3D-моделирование."
        };
        var dataAi = new WorkshopCategory
        {
            Name = "Данные и AI",
            Description = "SQL-аналитика, машинное обучение, работа с LLM и автоматизация данных."
        };
        var security = new WorkshopCategory
        {
            Name = "Кибербезопасность",
            Description = "Безопасность веб-приложений, сетей, аутентификации и анализ уязвимостей."
        };
        var mobile = new WorkshopCategory
        {
            Name = "Мобильная разработка",
            Description = "Создание мобильных приложений под iOS и Android на современных стеках."
        };

        dbContext.WorkshopCategories.AddRange(programming, design, gameDev, dataAi, security, mobile);
        await dbContext.SaveChangesAsync();

        var t1 = new Trainer { FullName = "Александр Коваленко", Specialization = "ASP.NET Core и базы данных", IsActive = true };
        var t2 = new Trainer { FullName = "Мария Савченко", Specialization = "UX/UI дизайн и Figma", IsActive = true };
        var t3 = new Trainer { FullName = "Игорь Бондарь", Specialization = "Python, автоматизация и AI", IsActive = true };
        var t4 = new Trainer { FullName = "Елена Ткаченко", Specialization = "Frontend, React и TypeScript", IsActive = true };
        var t5 = new Trainer { FullName = "Дмитрий Мельник", Specialization = "Unity, Blender и 3D-графика", IsActive = true };
        var t6 = new Trainer { FullName = "Артём Кравченко", Specialization = "AppSec, сети и Linux", IsActive = true };

        dbContext.Trainers.AddRange(t1, t2, t3, t4, t5, t6);
        await dbContext.SaveChangesAsync();

        var workshops = new[]
        {
            new Workshop
            {
                WorkshopCategoryId = programming.Id,
                Title = "Быстрый старт на Python",
                Description = "Практический интенсив для старта в Python: разберём переменные, условия, циклы, списки и словари, напишем функции и соберём консольный трекер задач с сохранением в файл. Применяется в автоматизации, бэкенде и аналитике.",
                DurationMinutes = 90,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = programming.Id,
                Title = "Веб-приложения на ASP.NET Core",
                Description = "Соберём полноценное веб-приложение на ASP.NET Core Razor Pages: маршрутизация, валидация форм, SQLite через Entity Framework Core, миграции и Dependency Injection. Применяется в корпоративных порталах и SaaS-сервисах.",
                DurationMinutes = 120,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = design.Id,
                Title = "Прототип лендинга в Figma",
                Description = "Спроектируем адаптивный лендинг в Figma с нуля: модульная сетка, типографика, Auto Layout, компоненты и базовый UI-кит для передачи в разработку. Применяется в продуктовом и веб-дизайне.",
                DurationMinutes = 90,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = programming.Id,
                Title = "REST API на C# и Minimal API",
                Description = "Создадим быстрый HTTP API на .NET: маршруты, DTO, Swagger/OpenAPI, обработка ошибок и работа с SQLite. Применяется для мобильных бэкендов, микросервисов и интеграций.",
                DurationMinutes = 120,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = programming.Id,
                Title = "TypeScript и современный React",
                Description = "Разберём строгую типизацию пропсов, кастомные хуки, работу с REST API и управление состоянием на примере интерактивной доски задач. Применяется в разработке SPA-интерфейсов.",
                DurationMinutes = 120,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = programming.Id,
                Title = "Git и командная разработка",
                Description = "Освоим ветвление, Pull Request, разрешение merge-конфликтов, revert, rebase и код-ревью на реальном командном репозитории. Необходимо каждому разработчику в команде.",
                DurationMinutes = 90,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = programming.Id,
                Title = "Docker для разработчика",
                Description = "Напишем Dockerfile и docker-compose.yml для веб-приложения и базы данных, разберём тома, сети и переменные окружения. Применяется для одинакового запуска проектов на любом сервере.",
                DurationMinutes = 120,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = dataAi.Id,
                Title = "SQL и проектирование баз данных",
                Description = "Научимся проектировать нормализованные таблицы, первичные и внешние ключи, индексы, JOIN-запросы и транзакции. Применяется в любом бэкенде, аналитике и финтехе.",
                DurationMinutes = 120,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = dataAi.Id,
                Title = "Анализ данных в Python и Pandas",
                Description = "Загрузим реальный датасет продаж, очистим пропуски, посчитаем метрики по группам и построим наглядные графики. Применяется в бизнес-аналитике, маркетинге и Data Science.",
                DurationMinutes = 90,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = dataAi.Id,
                Title = "Интеграция LLM и AI-агентов в веб",
                Description = "Подключим языковую модель через API, настроим системные промпты, structured output и простой RAG-поиск по документам. Применяется в саппорт-ботах и умных ассистентах.",
                DurationMinutes = 120,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = design.Id,
                Title = "Дизайн-системы и токены в Figma",
                Description = "Соберём масштабируемую систему переменных цвета, отступов и типографики, настроим светлую и тёмную темы и интерактивные состояния компонентов. Применяется в крупных цифровых продуктах.",
                DurationMinutes = 120,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = design.Id,
                Title = "Адаптивная вёрстка CSS Grid и Flexbox",
                Description = "Сверстаем сложную редакционную сетку без фреймворков: резиновые колонки, clamp-типографика, мобильная навигация и доступность. Применяется во всех веб-проектах.",
                DurationMinutes = 90,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = design.Id,
                Title = "Микроанимации интерфейсов в CSS",
                Description = "Разберём кривые ускорения, плавные переходы, состояния загрузки и prefers-reduced-motion без потери производительности. Применяется для оживления сайтов и веб-приложений.",
                DurationMinutes = 60,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = gameDev.Id,
                Title = "Первая 2D-игра на Unity и C#",
                Description = "Создадим 2D-платформер с физикой, управлением персонажем, сбором предметов, счётчиком очков и экраном завершения. Применяется в инди-геймдеве и прототипировании игр.",
                DurationMinutes = 150,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = gameDev.Id,
                Title = "3D-моделирование объектов в Blender",
                Description = "Освоим полигональное моделирование, модификаторы, базовые материалы и постановку студийного света на примере стилизованной сцены. Применяется в играх, моушн-дизайне и визуализации.",
                DurationMinutes = 120,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = gameDev.Id,
                Title = "Освещение и материалы в 3D-сценах",
                Description = "Настроим PBR-материалы, HDRI-освещение, объёмный туман и рендер-композицию для атмосферной картинки. Применяется в архитектурной и игровой визуализации.",
                DurationMinutes = 90,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = security.Id,
                Title = "Основы веб-безопасности (OWASP Top 10)",
                Description = "На учебном стенде разберём SQL-инъекции, XSS, CSRF и IDOR, а затем закроем каждую уязвимость на уровне кода ASP.NET Core. Применяется в аудите и безопасной разработке.",
                DurationMinutes = 120,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = security.Id,
                Title = "Linux, терминал и базовый DevOps",
                Description = "Поработаем с правами доступа, systemd-сервисами, SSH-ключами, nginx reverse proxy и логами на виртуальной машине Linux. Применяется при деплое и администрировании серверов.",
                DurationMinutes = 90,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = mobile.Id,
                Title = "Мобильное приложение на Flutter",
                Description = "Соберём кроссплатформенный экран каталога и детальной карточки на Dart и Flutter с навигацией и адаптивными виджетами. Применяется для быстрой разработки под iOS и Android.",
                DurationMinutes = 120,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = mobile.Id,
                Title = "Основы Telegram-ботов на Python",
                Description = "Напишем интерактивного Telegram-бота на aiogram с кнопками, состояниями FSM и хранением заявок в SQLite. Применяется для автоматизации записи, уведомлений и мини-сервисов.",
                DurationMinutes = 90,
                IsPublished = true
            },
            new Workshop
            {
                WorkshopCategoryId = gameDev.Id,
                Title = "Черновик мастер-класса по 3D",
                Description = "Неопубликованный мастер-класс для проверки скрытия черновиков в публичном каталоге.",
                DurationMinutes = 60,
                IsPublished = false
            }
        };

        dbContext.Workshops.AddRange(workshops);
        await dbContext.SaveChangesAsync();

        var baseUtc = DateTime.UtcNow.Date.AddDays(2).AddHours(14);
        var trainers = new[] { t3, t1, t2, t1, t4, t6, t6, t1, t3, t3, t2, t4, t2, t5, t5, t5, t6, t6, t4, t3 };
        var rooms = new[]
        {
            "Ауд. 204", "Лаб. 310", "Ауд. 108", "Лаб. 312", "Ауд. 205",
            "Ауд. 104", "Лаб. 310", "Ауд. 204", "Лаб. 208", "Лаб. 312",
            "Ауд. 108", "Ауд. 205", "Ауд. 108", "Лаб. 401", "Лаб. 401",
            "Лаб. 402", "Лаб. 315", "Лаб. 315", "Ауд. 205", "Ауд. 204"
        };
        var capacities = new[] { 15, 12, 10, 14, 16, 18, 12, 14, 15, 12, 10, 16, 12, 14, 10, 10, 12, 14, 15, 16 };

        var sessions = new List<WorkshopSession>();
        for (var i = 0; i < 20; i++)
        {
            var start = baseUtc.AddDays(i / 2).AddHours((i % 2) * 3);
            sessions.Add(new WorkshopSession
            {
                WorkshopId = workshops[i].Id,
                TrainerId = trainers[i].Id,
                StartsAtUtc = start,
                EndsAtUtc = start.AddMinutes(workshops[i].DurationMinutes),
                Capacity = capacities[i],
                RoomName = rooms[i],
                Status = SessionStatus.Scheduled
            });
        }

        dbContext.WorkshopSessions.AddRange(sessions);
        await dbContext.SaveChangesAsync();
    }
}
