-- ============================================================================
-- HelpDesk: демонстрационные данные для тестирования приложения.
-- Выполнять ПОСЛЕ ticketsdb.sql на пустой или подготовленной тестовой БД.
-- Скрипт не очищает таблицы и повторный запуск не создаёт дубликаты примеров.
-- Все даты задаются относительно времени запуска скрипта (UTC).
-- ============================================================================

BEGIN;
SET TIME ZONE 'UTC';

DO $$
DECLARE
    v_now timestamptz := CURRENT_TIMESTAMP;

    -- Подразделения
    v_department_1 integer;
    v_department_2 integer;
    v_department_3 integer;
    v_department_4 integer;

    -- Роли
    v_role_admin integer;
    v_role_engineer integer;
    v_role_energy integer;
    v_role_operator integer;
    v_role_dispatcher integer;

    -- Статусы
    v_status_new integer;
    v_status_in_progress integer;
    v_status_resolved integer;
    v_status_closed integer;
    v_status_cancelled integer;

    -- Сотрудники
    v_employee_1 integer;
    v_employee_2 integer;
    v_employee_3 integer;
    v_employee_4 integer;
    v_employee_5 integer;

    -- Оборудование
    v_equipment_1 integer;
    v_equipment_2 integer;
    v_equipment_3 integer;
    v_equipment_4 integer;

    -- Заявки
    v_request_new integer;
    v_request_progress integer;
    v_request_resolved integer;
    v_request_closed integer;
    v_request_cancelled integer;
BEGIN
    -- ------------------------------------------------------------------------
    -- 1. Подразделения, роли и статусы
    -- ------------------------------------------------------------------------

    INSERT INTO public.department(name)
    VALUES
        ('Цех производства №1'),
        ('Цех производства №2'),
        ('Отдел информационных технологий'),
        ('Служба главного энергетика')
    ON CONFLICT (name) DO NOTHING;

    SELECT id INTO STRICT v_department_1
    FROM public.department WHERE name = 'Цех производства №1';

    SELECT id INTO STRICT v_department_2
    FROM public.department WHERE name = 'Цех производства №2';

    SELECT id INTO STRICT v_department_3
    FROM public.department WHERE name = 'Отдел информационных технологий';

    SELECT id INTO STRICT v_department_4
    FROM public.department WHERE name = 'Служба главного энергетика';

    INSERT INTO public.role(name)
    VALUES
        ('Системный администратор'),
        ('Инженер по ремонту'),
        ('Главный энергетик'),
        ('Оператор станка'),
        ('Диспетчер')
    ON CONFLICT (name) DO NOTHING;

    SELECT id INTO STRICT v_role_admin
    FROM public.role WHERE name = 'Системный администратор';

    SELECT id INTO STRICT v_role_engineer
    FROM public.role WHERE name = 'Инженер по ремонту';

    SELECT id INTO STRICT v_role_energy
    FROM public.role WHERE name = 'Главный энергетик';

    SELECT id INTO STRICT v_role_operator
    FROM public.role WHERE name = 'Оператор станка';

    SELECT id INTO STRICT v_role_dispatcher
    FROM public.role WHERE name = 'Диспетчер';

    INSERT INTO public.status(name)
    VALUES
        ('Новая'),
        ('В работе'),
        ('На согласовании'),
        ('Выполнено'),
        ('Отклонена')
    ON CONFLICT (name) DO NOTHING;

    SELECT id INTO STRICT v_status_new
    FROM public.status WHERE name = 'Новая';

    SELECT id INTO STRICT v_status_in_progress
    FROM public.status WHERE name = 'В работе';

    SELECT id INTO STRICT v_status_resolved
    FROM public.status WHERE name = 'На согласовании';

    SELECT id INTO STRICT v_status_closed
    FROM public.status WHERE name = 'Выполнено';

    SELECT id INTO STRICT v_status_cancelled
    FROM public.status WHERE name = 'Отклонена';

    -- ------------------------------------------------------------------------
    -- 2. Сотрудники
    -- ------------------------------------------------------------------------

    SELECT id INTO v_employee_1
    FROM public.employees
    WHERE full_name = 'Иванов Иван Иванович'
      AND role_id = v_role_operator
      AND department_id = v_department_1
      AND is_deleted = false
    ORDER BY id LIMIT 1;

    IF v_employee_1 IS NULL THEN
        INSERT INTO public.employees(full_name, role_id, department_id)
        VALUES ('Иванов Иван Иванович', v_role_operator, v_department_1)
        RETURNING id INTO v_employee_1;
    END IF;

    SELECT id INTO v_employee_2
    FROM public.employees
    WHERE full_name = 'Петров Петр Петрович'
      AND role_id = v_role_engineer
      AND department_id = v_department_3
      AND is_deleted = false
    ORDER BY id LIMIT 1;

    IF v_employee_2 IS NULL THEN
        INSERT INTO public.employees(full_name, role_id, department_id)
        VALUES ('Петров Петр Петрович', v_role_engineer, v_department_3)
        RETURNING id INTO v_employee_2;
    END IF;

    SELECT id INTO v_employee_3
    FROM public.employees
    WHERE full_name = 'Сидоров Сидор Сидорович'
      AND role_id = v_role_admin
      AND department_id = v_department_3
      AND is_deleted = false
    ORDER BY id LIMIT 1;

    IF v_employee_3 IS NULL THEN
        INSERT INTO public.employees(full_name, role_id, department_id)
        VALUES ('Сидоров Сидор Сидорович', v_role_admin, v_department_3)
        RETURNING id INTO v_employee_3;
    END IF;

    SELECT id INTO v_employee_4
    FROM public.employees
    WHERE full_name = 'Алексеев Алексей Алексеевич'
      AND role_id = v_role_energy
      AND department_id = v_department_4
      AND is_deleted = false
    ORDER BY id LIMIT 1;

    IF v_employee_4 IS NULL THEN
        INSERT INTO public.employees(full_name, role_id, department_id)
        VALUES ('Алексеев Алексей Алексеевич', v_role_energy, v_department_4)
        RETURNING id INTO v_employee_4;
    END IF;

    SELECT id INTO v_employee_5
    FROM public.employees
    WHERE full_name = 'Васильева Анна Сергеевна'
      AND role_id = v_role_dispatcher
      AND department_id = v_department_1
      AND is_deleted = false
    ORDER BY id LIMIT 1;

    IF v_employee_5 IS NULL THEN
        INSERT INTO public.employees(full_name, role_id, department_id)
        VALUES ('Васильева Анна Сергеевна', v_role_dispatcher, v_department_1)
        RETURNING id INTO v_employee_5;
    END IF;

    -- ------------------------------------------------------------------------
    -- 3. Оборудование
    -- ------------------------------------------------------------------------

    INSERT INTO public.equipment(inventory_number, name, department_id)
    VALUES
        ('INV-2026-001', 'Токарный станок с ЧПУ', v_department_1),
        ('INV-2026-002', 'Сервер баз данных Dell', v_department_3),
        ('INV-2026-003', 'Трансформатор силовой', v_department_4),
        ('INV-2026-004', 'Фрезерный станок', v_department_2)
    ON CONFLICT (inventory_number) DO NOTHING;

    SELECT id INTO STRICT v_equipment_1
    FROM public.equipment WHERE inventory_number = 'INV-2026-001';

    SELECT id INTO STRICT v_equipment_2
    FROM public.equipment WHERE inventory_number = 'INV-2026-002';

    SELECT id INTO STRICT v_equipment_3
    FROM public.equipment WHERE inventory_number = 'INV-2026-003';

    SELECT id INTO STRICT v_equipment_4
    FROM public.equipment WHERE inventory_number = 'INV-2026-004';

    -- ------------------------------------------------------------------------
    -- 4. Пять заявок: по одной для каждого статуса.
    -- SLA рассчитывается триггером fn_calculate_sla_deadline().
    -- ------------------------------------------------------------------------

    SELECT id INTO v_request_new
    FROM public.requests
    WHERE title = '[DEMO] Внезапная остановка главного привода'
    ORDER BY id LIMIT 1;

    IF v_request_new IS NULL THEN
        INSERT INTO public.requests
            (author_id, equipment_id, title, description, priority,
             status_id, created_at, executor_id)
        VALUES
            (v_employee_1, v_equipment_1,
             '[DEMO] Внезапная остановка главного привода',
             'Станок выдал ошибку E-102 и перестал реагировать на панель управления.',
             'Critical', v_status_new, v_now - INTERVAL '1 hour', v_employee_2)
        RETURNING id INTO v_request_new;
    END IF;

    SELECT id INTO v_request_progress
    FROM public.requests
    WHERE title = '[DEMO] Перегрев трансформатора в секции Б'
    ORDER BY id LIMIT 1;

    IF v_request_progress IS NULL THEN
        INSERT INTO public.requests
            (author_id, equipment_id, title, description, priority,
             status_id, created_at, executor_id)
        VALUES
            (v_employee_4, v_equipment_3,
             '[DEMO] Перегрев трансформатора в секции Б',
             'Температура масла поднялась выше нормы. Требуется диагностика охлаждения.',
             'High', v_status_in_progress, v_now - INTERVAL '10 hours', v_employee_2)
        RETURNING id INTO v_request_progress;
    END IF;

    SELECT id INTO v_request_resolved
    FROM public.requests
    WHERE title = '[DEMO] Плановое обновление ПО на сервере БД'
    ORDER BY id LIMIT 1;

    IF v_request_resolved IS NULL THEN
        INSERT INTO public.requests
            (author_id, equipment_id, title, description, priority,
             status_id, created_at, executor_id)
        VALUES
            (v_employee_3, v_equipment_2,
             '[DEMO] Плановое обновление ПО на сервере БД',
             'Необходимо обновить СУБД до актуальной минорной версии.',
             'Normal', v_status_resolved, v_now - INTERVAL '30 hours', v_employee_2)
        RETURNING id INTO v_request_resolved;
    END IF;

    SELECT id INTO v_request_closed
    FROM public.requests
    WHERE title = '[DEMO] Замена защитного кожуха'
    ORDER BY id LIMIT 1;

    IF v_request_closed IS NULL THEN
        INSERT INTO public.requests
            (author_id, equipment_id, title, description, priority,
             status_id, created_at, executor_id)
        VALUES
            (v_employee_1, v_equipment_4,
             '[DEMO] Замена защитного кожуха',
             'На фрезерном станке износилось пластиковое смотровое окно на кожухе.',
             'Low', v_status_closed, v_now - INTERVAL '80 hours', v_employee_2)
        RETURNING id INTO v_request_closed;
    END IF;

    SELECT id INTO v_request_cancelled
    FROM public.requests
    WHERE title = '[DEMO] Проверка электропитания'
    ORDER BY id LIMIT 1;

    IF v_request_cancelled IS NULL THEN
        INSERT INTO public.requests
            (author_id, equipment_id, title, description, priority,
             status_id, created_at, executor_id)
        VALUES
            (v_employee_5, v_equipment_2,
             '[DEMO] Проверка электропитания',
             'Проверить стабильность электропитания серверного оборудования.',
             'Normal', v_status_cancelled, v_now - INTERVAL '20 hours', NULL)
        RETURNING id INTO v_request_cancelled;
    END IF;

    -- ------------------------------------------------------------------------
    -- 5. История переходов статусов
    -- Каждая запись отражает реальный переход, а changed_by_id — сотрудника.
    -- ------------------------------------------------------------------------

    -- Заявка InProgress: New -> InProgress.
    IF NOT EXISTS
    (
        SELECT 1 FROM public.status_history
        WHERE request_id = v_request_progress
          AND to_status_id = v_status_in_progress
    ) THEN
        INSERT INTO public.status_history
            (request_id, from_status_id, to_status_id, changed_at, changed_by_id)
        VALUES
            (v_request_progress, v_status_new, v_status_in_progress,
             v_now - INTERVAL '9 hours 30 minutes', v_employee_2);
    END IF;

    -- Заявка Resolved: New -> InProgress -> Resolved.
    IF NOT EXISTS
    (
        SELECT 1 FROM public.status_history
        WHERE request_id = v_request_resolved
          AND to_status_id = v_status_in_progress
    ) THEN
        INSERT INTO public.status_history
            (request_id, from_status_id, to_status_id, changed_at, changed_by_id)
        VALUES
            (v_request_resolved, v_status_new, v_status_in_progress,
             v_now - INTERVAL '29 hours', v_employee_2);
    END IF;

    IF NOT EXISTS
    (
        SELECT 1 FROM public.status_history
        WHERE request_id = v_request_resolved
          AND to_status_id = v_status_resolved
    ) THEN
        INSERT INTO public.status_history
            (request_id, from_status_id, to_status_id, changed_at, changed_by_id)
        VALUES
            (v_request_resolved, v_status_in_progress, v_status_resolved,
             v_now - INTERVAL '27 hours', v_employee_2);
    END IF;

    -- Заявка Closed: New -> InProgress -> Resolved -> Closed.
    IF NOT EXISTS
    (
        SELECT 1 FROM public.status_history
        WHERE request_id = v_request_closed
          AND to_status_id = v_status_in_progress
    ) THEN
        INSERT INTO public.status_history
            (request_id, from_status_id, to_status_id, changed_at, changed_by_id)
        VALUES
            (v_request_closed, v_status_new, v_status_in_progress,
             v_now - INTERVAL '79 hours', v_employee_2);
    END IF;

    IF NOT EXISTS
    (
        SELECT 1 FROM public.status_history
        WHERE request_id = v_request_closed
          AND to_status_id = v_status_resolved
    ) THEN
        INSERT INTO public.status_history
            (request_id, from_status_id, to_status_id, changed_at, changed_by_id)
        VALUES
            (v_request_closed, v_status_in_progress, v_status_resolved,
             v_now - INTERVAL '76 hours', v_employee_2);
    END IF;

    IF NOT EXISTS
    (
        SELECT 1 FROM public.status_history
        WHERE request_id = v_request_closed
          AND to_status_id = v_status_closed
    ) THEN
        INSERT INTO public.status_history
            (request_id, from_status_id, to_status_id, changed_at, changed_by_id)
        VALUES
            (v_request_closed, v_status_resolved, v_status_closed,
             v_now - INTERVAL '32 hours', v_employee_2);
    END IF;

    -- Заявка Cancelled: New -> Cancelled.
    IF NOT EXISTS
    (
        SELECT 1 FROM public.status_history
        WHERE request_id = v_request_cancelled
          AND to_status_id = v_status_cancelled
    ) THEN
        INSERT INTO public.status_history
            (request_id, from_status_id, to_status_id, changed_at, changed_by_id)
        VALUES
            (v_request_cancelled, v_status_new, v_status_cancelled,
             v_now - INTERVAL '19 hours 30 minutes', v_employee_5);
    END IF;

    -- ------------------------------------------------------------------------
    -- 6. Комментарии
    -- ------------------------------------------------------------------------

    IF NOT EXISTS
    (
        SELECT 1 FROM public.comments
        WHERE request_id = v_request_new
          AND author_id = v_employee_2
          AND comment_text = 'Заявка принята в работу, выполняется первичная диагностика.'
    ) THEN
        INSERT INTO public.comments(request_id, author_id, comment_text, created_at)
        VALUES
            (v_request_new, v_employee_2,
             'Заявка принята в работу, выполняется первичная диагностика.',
             v_now - INTERVAL '30 minutes');
    END IF;

    IF NOT EXISTS
    (
        SELECT 1 FROM public.comments
        WHERE request_id = v_request_resolved
          AND author_id = v_employee_2
          AND comment_text = 'Работы завершены. Заявка направлена на согласование.'
    ) THEN
        INSERT INTO public.comments(request_id, author_id, comment_text, created_at)
        VALUES
            (v_request_resolved, v_employee_2,
             'Работы завершены. Заявка направлена на согласование.',
             v_now - INTERVAL '27 hours');
    END IF;
END;
$$;

COMMIT;

-- Контрольная выборка: ожидается минимум по одной заявке в каждом статусе.
SELECT
    s.name AS status,
    COUNT(r.id) AS tickets_count
FROM public.status AS s
LEFT JOIN public.requests AS r ON r.status_id = s.id
GROUP BY s.id, s.name
ORDER BY s.id;

-- Контроль сроков SLA: в выборке видны сроки, рассчитанные триггером.
SELECT
    r.id,
    r.title,
    r.priority,
    s.name AS status,
    r.created_at,
    r.sla_deadline,
    (r.sla_deadline < CURRENT_TIMESTAMP) AS is_sla_expired
FROM public.requests AS r
JOIN public.status AS s ON s.id = r.status_id
WHERE r.title LIKE '[DEMO] %'
ORDER BY r.id;
