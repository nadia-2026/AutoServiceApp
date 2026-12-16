# Журнал обслуживания авто

Настольное приложение Windows Forms для учёта истории обслуживания автомобиля: замен расходников и ремонта по пробегу. Позволяет хранить записи о работах, просматривать их списком карточек, добавлять, редактировать и удалять с подтверждением.

## Вариант

- Предметная область: журнал обслуживания авто (вид работ, пробег, стоимость, дата).
- Выбранный вариант реализации: **C# WinForms + EF Core 9 (Code First) + SQLite**.
- Список записей строится на `FlowLayoutPanel` и пользовательских карточках `ServiceCard`; `DataGridView` не используется.
- Доступ к данным — только через `AppDbContext` и LINQ, без прямых SQL-запросов через `Microsoft.Data.Sqlite`.
- Карточка взаимодействует с главной формой через события `EditRequested`, `DeleteRequested`, `StatusChanged`.
- Статус «Ожидает / Выполнено» является визуальной отметкой в памяти приложения и в базе данных не хранится.

## Стек технологий

- C#, Windows Forms, .NET 9 (`net9.0-windows`)
- Entity Framework Core 9.0.23: `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Design`
- SQLite, подход Code First, миграции EF Core, LINQ
- Инструмент командной строки `dotnet-ef` 9.x

## Структура проекта

```text
AutoServiceApp/
├── AutoServiceApp.sln
├── README.md
├── PLAN.md
├── .gitignore
└── src/
    └── AutoServiceApp/
        ├── AutoServiceApp.csproj
        ├── Program.cs
        ├── Models/
        │   └── ServiceEntry.cs
        ├── Data/
        │   └── AppDbContext.cs
        ├── Migrations/
        │   ├── 20261216200004_InitialCreate.cs
        │   ├── 20261216200004_InitialCreate.Designer.cs
        │   └── AppDbContextModelSnapshot.cs
        └── UI/
            ├── MainForm.cs
            ├── ServiceEditForm.cs
            ├── ServiceCard.cs
            └── ServiceCardEventArgs.cs
```

- `Models/ServiceEntry.cs` — сущность записи: `Id`, `WorkTitle`, `Mileage`, `Cost`, `ServiceDate`.
- `Data/AppDbContext.cs` — контекст EF Core, файл SQLite хранится в `%LOCALAPPDATA%\AutoServiceApp\autoservice.db` (не в репозитории).
- `UI/MainForm.cs` — главная форма: загрузка списка, создание, обновление, удаление записей.
- `UI/ServiceEditForm.cs` — диалог добавления и редактирования с валидацией.
- `UI/ServiceCard.cs`, `UI/ServiceCardEventArgs.cs` — карточка записи и аргументы её событий.

## Восстановление пакетов

Из корня репозитория:

```powershell
dotnet restore AutoServiceApp.sln
```

## Применение миграций

Из корня репозитория:

```powershell
dotnet ef database update --project src\AutoServiceApp\AutoServiceApp.csproj --startup-project src\AutoServiceApp\AutoServiceApp.csproj
```

Либо из каталога проекта:

```powershell
cd src\AutoServiceApp
dotnet ef database update
```

Приложение также применяет миграции при запуске автоматически. Файл базы создаётся локально и игнорируется Git (`.gitignore`).

## Запуск

Из корня репозитория:

```powershell
dotnet run --project src\AutoServiceApp\AutoServiceApp.csproj
```

Либо из каталога проекта:

```powershell
cd src\AutoServiceApp
dotnet run
```

Для сборки используется `dotnet build AutoServiceApp.sln`.
