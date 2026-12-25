# Clinic (Avalonia + PostgreSQL)

Тестовый проект клиники, сгенерированный пакетом **`Newtoncare.AspNetCore.Json 2.6.3`** поверх моделей EF Core (`Scaffold-DbContext`).

## Как перегенерировать под другую БД

1. Обновите модели через `Scaffold-DbContext`:
   ```powershell
   Scaffold-DbContext "Host=localhost;Port=5432;Database=clinic_db;Username=postgres;Password=postgres" Npgsql.EntityFrameworkCore.PostgreSQL -OutputDir Models -Context AppDbContext -Force
   ```
2. Перегенерируйте окна:
   - В Visual Studio (Package Manager Console):
     ```powershell
     Scaffold-Project
     ```
   - Или в терминале:
     ```bash
     dotnet build -t:Scaffold
     ```
3. Запустите проект (`F5` или `dotnet run`).
