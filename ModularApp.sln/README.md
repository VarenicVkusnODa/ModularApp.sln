# ModularApp

Демонстрационное WPF приложение с динамически загружаемыми модулями.

## Запуск
1. Windows 10/11 и .NET 8 SDK.
2. Распакуйте архив.
3. Откройте `ModularApp.sln` в Visual Studio 2022.
4. Убедитесь, что установлен workload **.NET desktop development**.
5. В Solution Explorer назначьте `Shell` стартовым проектом.
6. Build → Build Solution (Ctrl+Shift+B).
7. Запустите Shell (F5).

Модули собираются отдельными DLL и копируются в `Shell/bin/Debug/net8.0-windows/Modules`. Shell обнаруживает сборки `*.Module.dll` при старте и регистрирует их пункты навигации. Для сборки через CLI из папки решения: `dotnet build ModularApp.sln`. Для запуска: `dotnet run --project src/Shell/Shell.csproj`.

Демо экран входа: admin / admin. Это демонстрационная пара, не использовать в реальной системе.
