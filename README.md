# Online Cinema — Система платних підписок (ASP.NET Core Web API)

## Реалізований функціонал
- **Багатошарова архітектура:** розділення проєкту на шари `Domain`, `Application`, `Infrastructure` та `API`.
- **Система тарифних планів:** `Free`, `Standard`, `Premium` із визначенням вартості та тривалості дії на сервері.
- **Управління підписками:**
  - перегляд доступних тарифних планів;
  - оформлення та продовження підписки зі збереженням невикористаних днів;
  - перегляд власної активної підписки (автоматичне повернення до `Free` після завершення терміну дії);
  - захист від доступу до чужих підписок (ідентифікація користувача через JWT-клейми).
- **Контроль доступу до контенту:** фільтрація каталогу фільмів за рівнем підписки та перевірка прав перед видачею посилання на перегляд.
- **Технологічний стек:** .NET 10, ASP.NET Core Web API, Entity Framework Core (SQLite), ASP.NET Core Identity, JWT Bearer Authentication, MediatR (CQRS: Commands & Queries), AutoMapper, FluentValidation, структуроване логування та глобальна обробка помилок (Middleware).

## Порядок запуску
1. Налаштувати секретний ключ JWT у User Secrets для проєкту `OnlineCinema.API`:
   ```bash
   dotnet user-secrets set "Jwt:Key" "YourSuperSecretKeyAtLeast32CharsLong!" --project OnlineCinema.API
Застосувати міграції до бази даних:

Bash
dotnet ef database update --project OnlineCinema.Infrastructure --startup-project OnlineCinema.API

Запустити проєкт:

Bash
dotnet run --project OnlineCinema.API

Для перевірки ендпоінтів можна використати готовий набір запитів у файлі OnlineCinema.API/OnlineCinema.API.http.