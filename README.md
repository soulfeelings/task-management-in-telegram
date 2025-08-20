# TaskTreckerRestApi

REST API для управления задачами в Telegram.

## Запуск проекта

### Предварительные требования

- .NET 9.0 SDK
- Docker и Docker Compose
- Entity Framework CLI: `dotnet tool install --global dotnet-ef`

### Шаги запуска

1. **Запустить PostgreSQL в Docker:**

   ```bash
   cd repo
   docker-compose -f docker-compose.local.yml up -d
   ```

2. **Запустить API:**

   ```bash
   cd TaskTreckerRestApi
   dotnet run --environment Development
   ```

3. **API будет доступен по адресу:**
   - Swagger UI: http://localhost:5172/swagger
   - API: http://localhost:5172

### Миграции базы данных

- Миграции применяются автоматически при запуске
- Для создания новой миграции: `dotnet ef migrations add MigrationName`
- Для применения миграций вручную: `dotnet ef database update`

### Структура базы данных

- **Users** - пользователи Telegram
- **Projects** - проекты
- **Status** - статусы задач
- **Tasks** - задачи
