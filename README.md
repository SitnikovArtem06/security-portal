# SecurityPortal

Портал для оценки защищённости организаций. Заказчик заполняет опросники, видит результат и может заказать аудит или план улучшения. Оператор работает с заявками. В проекте используются ASP.NET Core, Next.js и PostgreSQL.

## Запуск

```bash
docker compose up --build
```

- Портал: http://localhost:3000/login/
- Swagger: http://localhost:8080/swagger/
- OpenAPI: http://localhost:8080/openapi/v1.json

Для проверки доступны роли заказчика, оператора и администратора. Они выбираются на странице входа.

## Тесты

Модульные тесты:

```bash
dotnet test SecurityPortal.slnx
```

Проверка работающего API после запуска Docker Compose:

```powershell
powershell -ExecutionPolicy Bypass -File scripts/smoke.ps1
powershell -ExecutionPolicy Bypass -File scripts/smoke-assessment.ps1
powershell -ExecutionPolicy Bypass -File scripts/smoke-services.ps1
```

Smoke-тесты проходят основные HTTP-сценарии и создают тестовые данные.
