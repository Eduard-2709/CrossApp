# CrossApp

Наскрізний проєкт з крос-платформного програмування.
Предметна область: Я вибрав - склад (товари, партії, залишки, переміщення)
Призначення: Керування складом, привозка нових партій товарів, їх поповнення. Також переміщення і скільки залишилося товарів.

## Запуск

dotnet build
dotnet build src/Core/Core.csproj
dotnet run --project src/Cli
dotnet run --project src/Cli -- --json

## Середовище

.NET SDK 10.0, Windows 11 x64 / Ubuntu 24.04 x64

# Додаткове завдання

Перед тим потрібно зробити публікації командами - dotnet publish src/Cli -c Release -r win-x64 --self-contained true | dotnet publish src/Cli -c Release -r linux-x64 --self-contained true



**Записую числа** - Eduard@DESKTOP-SVCE6R0 MINGW64 /d/ЛНУ/3\_курс/1\_семестр/Cross/laba/CrossApp (main

$ du -sh src/Cli/bin/Release/net8.0/win-x64/publish/

71M     src/Cli/bin/Release/net8.0/win-x64/publish/



Eduard@DESKTOP-SVCE6R0 MINGW64 /d/ЛНУ/3\_курс/1\_семестр/Cross/laba/CrossApp (main

$ du -sh src/Cli/bin/Release/net8.0/linux-x64/publish/

71M     src/Cli/bin/Release/net8.0/linux-x64/publish/

# Лабораторна робота № 2

## Запуск
dotnet build
dotnet build src/Core/Core.csproj
dotnet run --project src/Cli
dotnet run --project src/Cli -- --json

# Публікація (режим)
1. Self-contained
dotnet publish src/Cli -c Release -r win-x64 --self-contained true - Не потрібен встановлений runtime

# Framework-dependent
2. dotnet publish src/Cli -c Release -r win-x64 --self-contained false - Потрібен встановлений runtime

# Порівнянн рижім публікації:
$ du -sh src/Cli/bin/Release/net10.0/win-x64/publish/
78M     src/Cli/bin/Release/net10.0/win-x64/publish/
$ du -sh src/Cli/bin/Release/net10.0/win-x64/publish/
241K    src/Cli/bin/Release/net10.0/win-x64/publish/

# Запуск з каталогу publish
1. Self-contained
./publish/self-contained/Cli.exe
2.  Framework-dependent
./publish/framework-dependent/Cli.exe

# Лабораторна робота № 3

# Запуск з файлом за замовчуванням
dotnet run --project src/Cli

# Запуск з власним файлом
dotnet run --project src/Cli -- data/sample.csv

# Формат CSV

- Роздільник: `;` (крапка з комою)
- Заголовок: так є (`id;sku;name;unit;quantity`)
- Кодування: UTF-8
- Поля: `Id`, `Sku`, `Name`, `Unit`, `Quantity`

# Лабораторна робота № 4

# Структура
- "Core/Domain/Product.cs" — сутність із бізнес-правилами
- "Core/Dto/ProductDto.cs" — формат даних (для збереження)
- "Cli/Program.cs" — демонстрація сценаріїв

# Інваріанти (правила домену)
1. Ідентифікатор та SKU не можуть бути порожніми (перевіряється в "Create")
2. Початковий залишок не може бути від'ємним (перевіряється в "Create")
3. Неможливо видати більше товару, ніж є на складі (перевіряється в "Issue")
4. Кількість приходу або видачі має бути > 0 (перевіряється в "RegisterArrival" та "Issue")

## Запуск
dotnet run --project src/Cli

# Лабораторна робота № 5

## Запуск
# У пам'яті (дані зникають після виходу)
dotnet run --project src/Cli

# У файлі (дані зберігаються)
dotnet run --project src/Cli -- --file

# Лабораторна робота № 6

## Запуск
dotnet run --project src/Cli

# Лабораторна робота № 7

## Запуск
dotnet run --project src/Cli -- report-top
dotnet run --project src/Cli -- report-low
dotnet run --project src/Cli -- report-groups
dotnet run --project src/Cli -- report-sum
dotnet run --project src/Cli -- demo-deferred
dotnet run --project src/Cli -- report-join

# Where лише описує правило, а Count() змушує його виконатися, тому при зміні колекції результат змінюється. Крок 6 в ході роботи !

# Лабораторна робота № 8

## Запуск
dotnet test
dotnet run --project src/Cli -- --file
dotnet run --project src/Cli -- import-json

# Лабораторна робота № 9

## Запуск
dotnet user-secrets list --project src/Cli
dotnet run --project src/Cli -- --file report-top

# Лабораторна робота № 10

## Запуск
dotnet run --project src/Api --urls http://localhost:5080
http://localhost:5080/scalar/v1
http://localhost:5080/openapi/v1.json - json-документ

# Лабораторна робота № 11

## Запуск
dotnet list src/Core package - У Core немає пакетів EntityFrameworkCore, лише стандартні бібліотеки
dotnet run --project src/Api --urls http://localhost:5080 - Запуск API
dotnet ef database update --project src/Infrastructure --startup-project src/Api - Робота міграцій у терміналі

# Лабораторна робота № 12

## Запуск
dotnet run --project src/Api --urls http://localhost:5080 - Запуск API
dotnet run --project src/Web --urls http://localhost:5090 - Запуск Web-клієнта