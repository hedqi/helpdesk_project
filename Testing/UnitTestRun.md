# Запуск модульных тестов (C5)

## 1. Запуск через Rider

1. Откройте `Project/Project.sln` (в решении должны отображаться `HelpDesk.Core`, `HelpDesk.Data`, `Project` и `HelpDesk.Tests.Unit`).
2. Выполните `Build → Rebuild Solution`.
3. Откройте окно Unit Tests / Test Explorer.
4. Убедитесь, что обнаружен проект `HelpDesk.Tests.Unit`.
5. Запустите все тесты (Run All).
6. Сохраните скриншот с общим количеством Passed / Failed.

## 2. Запуск через CLI

Откройте PowerShell в папке `Project` (рядом с `Project.sln`) и выполните:

```powershell
dotnet test Project.sln
```

В отчёт перенесите фактическую итоговую строку `Passed!` с числом Passed и Failed. Не заполняйте результат заранее.

## 3. Демонстрация красного теста

Эту проверку выполняйте только в рабочей копии и обязательно возвращайте исходный код:

1. Откройте `HelpDesk.Core/Services/SlaCalculator.cs`.
2. Временно измените строку возврата в `SlaCalculator.cs` на:
   ```csharp
   return createdAt.AddHours(
       priority == Priority.High ? 9 : (int)priority);
   ```
   Это намеренно задаёт для High неверные 9 часов вместо 8.
3. Запустите только `SlaCalculatorTests.CalculateSlaDeadline_KnownPriority_AddsExpectedHours`.
4. Убедитесь, что тест падает, и сохраните скриншот результата и текст сообщения.
5. Немедленно верните правильное значение 8.
6. Повторно запустите все тесты командой `dotnet test Project.sln`.
7. Убедитесь, что все тесты проходят.

Не коммитьте и не оставляйте временную ошибку в рабочем коде. В журнале укажите фактические результаты обеих проверок.

## 4. Что приложить к отчёту

- скриншот Test Explorer после Run All;
- фактический вывод `dotnet test Project.sln`;
- скриншот или текст одного намеренно упавшего теста;
- результат повторного запуска после восстановления правильного расчёта.
