# План: «Журнал обслуживания авто» — итерация 1 (базовый CRUD)

## Исходные ограничения

- C#, Windows Forms, `net9.0-windows`; EF Core 9 + SQLite, Code First, миграции, LINQ.
- `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Design` и `dotnet-ef` — одна мажорная версия 9 (в среде уже есть SDK 9.0.306, WindowsDesktop.Ref 9.0.10 и `dotnet-ef` 9.0.23; версию пакетов зафиксировать на совместимой `9.0.x`).
- Запрещены `DataGridView` и прямые SQL-запросы через `Microsoft.Data.Sqlite`: данные только через `AppDbContext` и LINQ.
- Модель строго по полям: `Id`, `WorkTitle`, `Mileage`, `Cost`, `ServiceDate`. Поля статуса в БД нет, поэтому в итерации 1 `StatusChanged` меняет только состояние карточки в UI и не сохраняется; сохранение статуса потребует изменения модели (отдельное решение).
- История «по пробегу»: список сортируется `OrderByDescending(x => x.Mileage)`.

## Шаг 1. Каркас и слой данных → коммит `feat: init project and EF Core data layer`

1. `dotnet new sln -n AutoServiceApp`, WinForms-проект `src\AutoServiceApp` под `net9.0-windows`, добавить проект в решение.
2. Установить пакеты `Microsoft.EntityFrameworkCore.Sqlite` и `Microsoft.EntityFrameworkCore.Design` версии `9.0.x`; зафиксировать `dotnet-ef` 9.x через локальный `tool-manifest` (или подтвердить уже установленный глобальный 9.0.23).
3. Сущность `ServiceRecord`: `Id int` (PK), `WorkTitle string`, `Mileage int`, `Cost decimal`, `ServiceDate DateTime`.
4. `AppDbContext : DbContext` с `DbSet<ServiceRecord> Services` и подключением к SQLite (`UseSqlite`, файл БД в каталоге данных приложения).
5. `dotnet ef migrations add InitialCreate` → `dotnet ef database update`; проверить `dotnet build`.
6. `git add` всех файлов шага → `git commit -m "feat: init project and EF Core data layer"`.

## Шаг 2. Чтение списка через ServiceCard → коммит `feat: add ServiceCard and records list`

1. `ServiceCard : UserControl`: отображение четырёх полей записи, метод привязки данных; публичные события `EditRequested`, `DeleteRequested`, `StatusChanged` (аргумент — `Id` записи; для статуса — новое состояние UI).
2. Главная форма: `FlowLayoutPanel` с `Dock = Fill` и `AutoScroll = true`, кнопка «Добавить».
3. Загрузка/обновление списка: LINQ `Services.OrderByDescending(s => s.Mileage).ThenByDescending(s => s.ServiceDate).ToList()`; для каждой записи создать `ServiceCard`, подписаться на её события; перед перерисовкой удалить старые карточки и отписаться.
4. Проверить сборку → `git commit -m "feat: add ServiceCard and records list"`.

## Шаг 3. Добавление и редактирование → коммит `feat: add create and edit form`

1. Отдельная форма `ServiceEditForm`: поля `WorkTitle`, `Mileage`, `Cost`, `ServiceDate`, режимы «создание»/«редактирование», кнопки `OK`/`Отмена`, валидация (непустой заголовок, неотрицательные пробег и стоимость, корректная дата).
2. Сохранение через контекст: `Add` для новой записи; для редактирования — поиск по `Id` через LINQ `SingleOrDefault`, изменение свойств и `SaveChanges()`.
3. Главная форма: кнопка «Добавить» открывает форму в режиме создания; событие `EditRequested` карточки открывает её с `Id`; после `DialogResult.OK` список перечитывается и перерисовывается.
4. Проверить сборку → `git commit -m "feat: add create and edit form"`.

## Шаг 4. Удаление, статус и приёмка → коммит `feat: add delete confirmation and status event`

1. `DeleteRequested`: подтверждение через `MessageBox` (Да/Нет); при «Да» — `Remove(entity)`, `SaveChanges()`, обновление списка; при «Нет» — отмена без изменений.
2. `StatusChanged`: обработчик в главной форме переключает визуальное состояние карточки (например, «Выполнено/Ожидает») без записи в БД; карточка обновляет свой внешний вид.
3. Проверки: `dotnet build` без ошибок; БД создана миграцией; ручной прогон сценариев «просмотр → добавление → редактирование → удаление с отменой и подтверждением → смена статуса»; поиск по исходникам: нет `DataGridView`, нет `Microsoft.Data.Sqlite` и SQL-строк; все три события карточки подключены.
4. `git commit -m "feat: add delete confirmation and status event"`.

## Итог

Ровно 4 атомарных шага и 4 коммита; каждый шаг оставляет проект в собираемом состоянии. Код в этой итерации не пишется — только план.
