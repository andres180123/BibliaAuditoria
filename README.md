# Biblia de Auditoría de Sistemas

Aplicación web de consulta para Auditoría de Sistemas.

## Tema
ISO/IEC 27001:2022 e ISO/IEC 27002:2022.

## Tecnologías
- ASP.NET Core MVC
- C#
- .NET 10
- MariaDB
- Entity Framework Core
- HTML, CSS y JavaScript

## Ejecución
1. Instalar .NET 10 y MariaDB.
2. Crear la base de datos biblia_auditoria.
3. Configurar la conexión en appsettings.json.
4. Ejecutar dotnet restore.
5. Ejecutar dotnet ef database update.
6. Ejecutar dotnet run.

## Funcionalidades
- Consulta de controles de auditoría.
- Buscador de controles y palabras clave.
- Filtros por norma y categoría.
- Fichas con objetivos, evidencias, pruebas y riesgos.
