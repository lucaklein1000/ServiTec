# ServiTec — Contexto y Reglas para Agentes de IA

## Stack tecnológico
- **Backend:** C# ASP.NET Core (.NET 10), Entity Framework Core, SQL Server (Azure SQL), JWT Auth (`src/ServiTec.Api`).
- **Frontend:** Kotlin Android nativo (`src/ServiTec.Android`).
- **Testing:** xUnit, NSubstitute (`tests/ServiTec.UnitTests`) y Testcontainers.MsSql (`tests/ServiTec.IntegrationTests`).
- **CI/CD:** GitHub Actions (`.github/workflows/ci.yml`).

## Comandos principales
- Compilar solución: `dotnet build ServiTec.slnx --configuration Release`
- Ejecutar tests: `dotnet test ServiTec.slnx --configuration Release`

## Reglas obligatorias
1. **No romper el contrato de la API:** Si cambias un DTO o endpoint en `ServiTec.Api`, avisa del impacto en `ServiTec.Android`.
2. **Testing obligatorio:** Toda lógica nueva en `Application/Services` debe incluir tests unitarios; los endpoints y consultas SQL deben probarse en `IntegrationTests` con Testcontainers.
3. **Seguridad:** No hardcodear cadenas de conexión, secretos ni claves JWT. Usar siempre configuración o variables de entorno.
4. **Arquitectura:** Mantener la separación entre `Controllers`, `Application` (DTOs, Interfaces, Services), `Domain` e `Infrastructure`.
