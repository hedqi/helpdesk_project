# Матрица трассируемости (C6)

Статусы `Pending` до фактического прогона. Названия unit-тестов приведены по именам методов в `HelpDesk.Tests.Unit`.

| Требование / функция | Ручные тест-кейсы | Unit-тесты | Статус |
|---|---|---|---|
| SLA для всех приоритетов | TC-26, TC-27 | `SlaCalculatorTests.CalculateSlaDeadline_KnownPriority_AddsExpectedHours` | Pending — выполнить `dotnet test` |
| Некорректный приоритет калькулятора / сервиса | TC-41 | `SlaCalculatorTests.CalculateSlaDeadline_UnknownPriority_ThrowsArgumentOutOfRangeException` | Pending |
| Допустимые переходы статусов | TC-19…TC-23 | `StatusTransitionValidatorTests.IsTransitionAllowed_AllowedPair_ReturnsTrue` | Pending |
| Запрещённые переходы статусов | TC-24, TC-25 | `StatusTransitionValidatorTests.IsTransitionAllowed_DisallowedPair_ReturnsFalse`; `TicketServiceTests.ChangeStatusAsync_ClosedToNew_ThrowsDomainException` | Pending |
| Создание заявки и валидация | TC-07…TC-14, TC-41 | `TicketServiceTests.CreateTicketAsync_*` | Pending |
| Назначение исполнителя | TC-17, TC-18 | `TicketServiceTests.AssignExecutorAsync_*` | Pending |
| Редактирование заявки | TC-15, TC-16 | `TicketServiceTests.UpdateTicketAsync_*` | Pending |
| Просроченные заявки | TC-28, TC-29 | `TicketServiceTests.GetOverdueTicketsAsync_*` | Pending |
| Отчёт и среднее время выполнения | TC-30, TC-35 | `TicketServiceTests.GetStatisticsAsync_*` | Pending |
| Мягкое удаление сотрудника | TC-33, TC-34 | `TicketServiceTests.SoftDeleteEmployeeAsync_*` | Pending |
| Мягкое удаление оборудования | TC-42, TC-43 | `TicketServiceTests.SoftDeleteEquipmentAsync_*` | Pending |
| Загрузка заявок и справочников | TC-01, TC-38…TC-40 | `TicketServiceTests.GetAllTicketsAsync_*`, `GetActiveEmployeesAsync_*`, `GetActiveEquipmentAsync_*` | Pending |
| Комментарии | TC-31, TC-32 | `TicketServiceTests.GetCommentsAsync_*`, `TicketServiceTests.AddCommentAsync_*` | Pending |

Перед сдачей заменить `Pending` на `Pass` / `Fail` по фактическим результатам, добавить фактические ID скриншотов и итоговую строку `dotnet test`.
