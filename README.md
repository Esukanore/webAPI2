🚀 Настройка и запуск
📋 1. Настройка базы данных
В проекте присутствует файл бекапа базы данных CalculatorDB.bak. Для запуска приложения необходимо:

Восстановить базу данных из бекапа:

Откройте SQL Server Management Studio

Подключитесь к вашему SQL Server

Кликните правой кнопкой на "Databases" → "Restore Database"

Выберите "Device" и укажите путь к файлу CalculatorDB.bak

Нажмите "OK" для восстановления

Изменить строку подключения в проекте:
Откройте файл appsettings.json в проекте WebAPI и обновите строку подключения:

json
"ConnectionStrings": {
  "DefaultConnection": "Server=ВАШ_СЕРВЕР;Database=CalculatorDB;Trusted_Connection=True;"
}
Замените ВАШ_СЕРВЕР на имя вашего SQL Server (например: localhost, localhost\\SQLEXPRESS и т.д.)

📋 2. Настройка URL адреса
В консольном приложении (ConsoleClient) необходимо указать правильный URL вашего Web API:

Откройте файл Program.cs в проекте ConsoleClient

Найдите строку:

csharp
client.BaseAddress = new Uri("https://localhost:5001/");
Измените URL на актуальный адрес вашего запущенного Web API:

csharp
client.BaseAddress = new Uri("https://ВАШ_АДРЕС:ВАШ_ПОРТ/");
Например: https://localhost:7023/ или https://localhost:5001/

📋 3. Порядок запуска
Сначала запустите Web API проект

Убедитесь, что сервер запущен и отображает URL (обычно в консоли)

Обновите URL в ConsoleClient проекте (если отличается от стандартного)

Запустите ConsoleClient проект

