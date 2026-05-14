-- ============================================================
-- База данных: helpdesk
-- Тема: Автоматизация учёта обращений пользователей
-- Студент: Сухарев Максим Александрович, ДКИП-403
-- СУБД: MySQL 8.x / MariaDB 10.4+ (XAMPP, phpMyAdmin)
-- Кодировка: utf8mb4
-- ============================================================

-- Удаляем БД если есть и создаём заново (чистый импорт)
DROP DATABASE IF EXISTS helpdesk;

CREATE DATABASE helpdesk
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE helpdesk;

-- ============================================================
-- 1. ТАБЛИЦЫ
-- ============================================================

-- 1. Роли
CREATE TABLE roles (
    role_id     INT          NOT NULL AUTO_INCREMENT,
    role_name   VARCHAR(50)  NOT NULL,
    description VARCHAR(255),
    PRIMARY KEY (role_id),
    UNIQUE KEY uq_role_name (role_name)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 2. Пользователи системы
CREATE TABLE users (
    user_id        INT          NOT NULL AUTO_INCREMENT,
    login          VARCHAR(80)  NOT NULL,
    password_salt  VARCHAR(32)  NOT NULL,
    password_hash  VARCHAR(64)  NOT NULL,
    full_name      VARCHAR(150) NOT NULL,
    email          VARCHAR(150) NOT NULL,
    role_id        INT          NOT NULL,
    is_active      TINYINT(1)   NOT NULL DEFAULT 1,
    created_at     DATETIME     NOT NULL DEFAULT NOW(),
    PRIMARY KEY (user_id),
    UNIQUE KEY uq_users_login (login),
    UNIQUE KEY uq_users_email (email),
    CONSTRAINT fk_users_role
        FOREIGN KEY (role_id) REFERENCES roles (role_id)
        ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 3. Справочник категорий обращений
CREATE TABLE categories (
    category_id INT          NOT NULL AUTO_INCREMENT,
    name        VARCHAR(100) NOT NULL,
    description VARCHAR(255),
    PRIMARY KEY (category_id),
    UNIQUE KEY uq_cat_name (name)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 4. Специалисты IT-отдела (1:1 с users)
CREATE TABLE specialists (
    specialist_id    INT NOT NULL AUTO_INCREMENT,
    user_id          INT NOT NULL,
    category_id      INT NOT NULL,
    office_number    VARCHAR(10),
    experience_years INT NOT NULL DEFAULT 0,
    PRIMARY KEY (specialist_id),
    UNIQUE KEY uq_specialists_user (user_id),
    CONSTRAINT fk_spec_user
        FOREIGN KEY (user_id) REFERENCES users (user_id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_spec_cat
        FOREIGN KEY (category_id) REFERENCES categories (category_id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT chk_spec_exp CHECK (experience_years >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 5. Заявители (сотрудники компании)
CREATE TABLE clients (
    client_id       INT          NOT NULL AUTO_INCREMENT,
    full_name       VARCHAR(150) NOT NULL,
    birth_date      DATE         NOT NULL,
    phone           VARCHAR(20),
    employee_number VARCHAR(20)  NOT NULL,
    department      VARCHAR(100),
    created_at      DATETIME     NOT NULL DEFAULT NOW(),
    PRIMARY KEY (client_id),
    UNIQUE KEY uq_clients_emp (employee_number)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 6. Обращения
CREATE TABLE requests (
    request_id    INT          NOT NULL AUTO_INCREMENT,
    client_id     INT          NOT NULL,
    specialist_id INT          NOT NULL,
    title         VARCHAR(150) NOT NULL,
    description   TEXT,
    status        VARCHAR(20)  NOT NULL DEFAULT 'new',
    priority      VARCHAR(10)  NOT NULL DEFAULT 'medium',
    planned_date  DATETIME     NOT NULL,
    created_by    INT          NOT NULL,
    created_at    DATETIME     NOT NULL DEFAULT NOW(),
    updated_at    DATETIME,
    PRIMARY KEY (request_id),
    CONSTRAINT fk_req_client
        FOREIGN KEY (client_id) REFERENCES clients (client_id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_req_spec
        FOREIGN KEY (specialist_id) REFERENCES specialists (specialist_id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT fk_req_creator
        FOREIGN KEY (created_by) REFERENCES users (user_id)
        ON DELETE RESTRICT ON UPDATE CASCADE,
    CONSTRAINT chk_req_status
        CHECK (status IN ('new','in_progress','resolved','closed','cancelled')),
    CONSTRAINT chk_req_priority
        CHECK (priority IN ('low','medium','high','critical'))
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 7. Решения по обращениям
CREATE TABLE solutions (
    solution_id     INT NOT NULL AUTO_INCREMENT,
    request_id      INT NOT NULL,
    solution_code   VARCHAR(10) NOT NULL,
    description     TEXT,
    recommendations TEXT,
    created_at      DATETIME NOT NULL DEFAULT NOW(),
    PRIMARY KEY (solution_id),
    CONSTRAINT fk_sol_req
        FOREIGN KEY (request_id) REFERENCES requests (request_id)
        ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- 8. История изменений статусов обращений
CREATE TABLE request_history (
    history_id INT NOT NULL AUTO_INCREMENT,
    request_id INT NOT NULL,
    changed_by INT,
    old_status VARCHAR(20),
    new_status VARCHAR(20) NOT NULL,
    changed_at DATETIME NOT NULL DEFAULT NOW(),
    note       TEXT,
    PRIMARY KEY (history_id),
    CONSTRAINT fk_hist_req
        FOREIGN KEY (request_id) REFERENCES requests (request_id)
        ON DELETE CASCADE ON UPDATE CASCADE,
    CONSTRAINT fk_hist_user
        FOREIGN KEY (changed_by) REFERENCES users (user_id)
        ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ============================================================
-- 2. ИНДЕКСЫ для ускорения частых выборок
-- ============================================================

CREATE INDEX idx_req_status   ON requests (status);
CREATE INDEX idx_req_planned  ON requests (planned_date);
CREATE INDEX idx_req_spec     ON requests (specialist_id);
CREATE INDEX idx_req_client   ON requests (client_id);
CREATE INDEX idx_hist_req     ON request_history (request_id);

-- ============================================================
-- 3. ТЕСТОВЫЕ ДАННЫЕ
-- ============================================================

-- Роли
INSERT INTO roles (role_name, description) VALUES
  ('admin',      'Администратор системы'),
  ('manager',    'Менеджер IT-отдела (распределяет обращения)'),
  ('specialist', 'Специалист IT-отдела (исполнитель)');

-- Пользователи системы (пароли — placeholder, заменяются при первой регистрации
-- через приложение, см. этап 3 отчёта; для тестов используйте логин/пароль
-- из таблицы users в комментариях ниже)
-- admin / admin123
-- manager1 / manager123
-- spec.hw, spec.sw, spec.net, spec.acc / spec123
INSERT INTO users (login, password_salt, password_hash, full_name, email, role_id, is_active) VALUES
  ('admin',     'a1b2c3d4e5f6789012345678abcdef00', 'b5e7fc380cb65eb5524ae76b25c87458824d365152703011a308ab15c708550f', 'Иванов Иван Иванович',       'admin@technoprofi.ru',     1, 1),
  ('manager1',  'b2c3d4e5f6789012345678abcdef0011', 'f162ad8a02c27a7fca1bcfc51da548f691751ba2ab0c17bf1f473c9a7144b9ff', 'Петрова Анна Сергеевна',     'petrova@technoprofi.ru',   2, 1),
  ('spec.hw',   'c3d4e5f6789012345678abcdef001122', '1635f4e79675e8cbba2afe9fc866d464cf0edb4e24f6253527926490cd2ca667', 'Сидоров Алексей Викторович', 'sidorov@technoprofi.ru',   3, 1),
  ('spec.sw',   'd4e5f6789012345678abcdef00112233', '8e599c05760f72674e0fa7970a96b2483f1b40ff8927411192ea6574ae4e5e8e', 'Кузнецов Дмитрий Олегович',  'kuznetsov@technoprofi.ru', 3, 1),
  ('spec.net',  'e5f6789012345678abcdef0011223344', '09e4eaf3bbc039e7d9fd79bd7a6a9f7bb3ffb96d01995ab2ec719aac39c16256', 'Морозова Ольга Павловна',    'morozova@technoprofi.ru',  3, 1),
  ('spec.acc',  'f6789012345678abcdef001122334455', '86a156144d8a27b8672ff374f76ab314fb112a56e9322326386c13bc1a70e39e', 'Волков Сергей Андреевич',    'volkov@technoprofi.ru',    3, 1);

-- Категории обращений
INSERT INTO categories (name, description) VALUES
  ('Сбой оборудования',       'Неисправности рабочих станций, периферии, мониторов'),
  ('Программное обеспечение', 'Установка, обновление, ошибки прикладного ПО'),
  ('Сеть и интернет',         'Проблемы с подключением к сети, VPN, корпоративным ресурсам'),
  ('Учётные записи и доступ', 'Сброс паролей, выдача прав, разблокировка учётных записей'),
  ('Прочее',                  'Обращения, не вошедшие в другие категории');

-- Специалисты (1:1 с users)
INSERT INTO specialists (user_id, category_id, office_number, experience_years) VALUES
  (3, 1, '301', 5),  -- Сидоров — оборудование
  (4, 2, '302', 3),  -- Кузнецов — ПО
  (5, 3, '303', 7),  -- Морозова — сеть
  (6, 4, '304', 2);  -- Волков — доступ

-- Заявители (сотрудники компании)
INSERT INTO clients (full_name, birth_date, phone, employee_number, department) VALUES
  ('Смирнов Павел Игоревич',    '1985-03-12', '101', 'EMP-00121', 'Бухгалтерия'),
  ('Фёдорова Татьяна Ивановна', '1990-07-22', '102', 'EMP-00122', 'Отдел кадров'),
  ('Николаев Олег Сергеевич',   '1988-11-05', '103', 'EMP-00123', 'Отдел продаж'),
  ('Лебедева Мария Викторовна', '1992-01-30', '104', 'EMP-00124', 'Маркетинг'),
  ('Соколов Андрей Дмитриевич', '1980-09-17', '105', 'EMP-00125', 'Производство'),
  ('Григорьева Елена Олеговна', '1995-04-08', '106', 'EMP-00126', 'Бухгалтерия'),
  ('Захаров Виктор Михайлович', '1983-12-25', '107', 'EMP-00127', 'Логистика'),
  ('Орлова Светлана Юрьевна',   '1991-06-14', '108', 'EMP-00128', 'Маркетинг');

-- Обращения
INSERT INTO requests (client_id, specialist_id, title, description, status, priority, planned_date, created_by) VALUES
  (1, 1, 'Не включается монитор',                'Чёрный экран при подаче питания на монитор Dell P2419H',           'closed',      'high',     '2026-04-01 10:00:00', 2),
  (2, 2, 'Ошибка в 1С при формировании отчёта',  'Окно 1С закрывается при формировании отчёта Закрытие месяца',      'resolved',    'medium',   '2026-04-02 11:00:00', 2),
  (3, 3, 'Пропал интернет на рабочем месте',     'Отсутствует доступ к корпоративной сети и интернету',              'closed',     'critical', '2026-04-03 09:00:00', 2),
  (4, 4, 'Сброс пароля учётной записи',          'Пользователь забыл пароль, требуется сброс',                       'closed',      'low',      '2026-04-04 14:00:00', 2),
  (5, 1, 'Не работает клавиатура',               'Не реагирует на нажатия после пролития воды',                      'in_progress', 'medium',   '2026-04-05 10:00:00', 2),
  (6, 2, 'Установить Microsoft Office',          'На новое рабочее место требуется установить пакет MS Office',      'new',         'medium',   '2026-04-08 11:00:00', 2),
  (7, 3, 'Не подключается VPN',                  'При попытке подключения VPN выдаёт ошибку Тайм-аут',               'in_progress', 'high',     '2026-04-08 12:00:00', 2),
  (8, 4, 'Выдать права на сетевую папку',        'Требуется доступ к папке маркетинга для нового сотрудника',        'new',         'low',      '2026-04-09 15:00:00', 2),
  (1, 2, 'Word зависает при открытии файлов',    'Microsoft Word перестаёт отвечать при открытии больших файлов',    'cancelled',   'low',      '2026-04-10 16:00:00', 2),
  (3, 1, 'Принтер не печатает',                  'HP LaserJet выдаёт замятие бумаги, бумага извлечена',              'new',         'medium',   '2026-04-10 17:00:00', 2);

-- Решения по завершённым обращениям
INSERT INTO solutions (request_id, solution_code, description, recommendations) VALUES
  (1, 'REPL', 'Заменён кабель питания монитора',                                                  'Использовать только оригинальные кабели'),
  (2, 'CFG',  'Обновлена конфигурация 1С, очищен кеш',                                            'Регулярно делать резервную копию базы 1С'),
  (3, 'FIX',  'Перенастроен сетевой коммутатор, восстановлено питание',                           'При повторном сбое — обращаться повторно'),
  (4, 'CFG',  'Пароль сброшен через Active Directory',                                            'Сменить временный пароль при следующем входе'),
  (5, 'REPL', 'Заказана новая клавиатура, временно выдана подменная',                             'Не размещать жидкости рядом с техникой'),
  (9, 'CFG',  'Обращение отменено пользователем — проблема решилась после перезагрузки',          'Регулярно перезагружать ПК');

-- История изменений (для завершённых/отменённых обращений)
INSERT INTO request_history (request_id, changed_by, old_status, new_status, note) VALUES
  (1, 2, NULL,           'new',         'Обращение создано менеджером'),
  (1, 3, 'new',          'in_progress', 'Принято специалистом в работу'),
  (1, 3, 'in_progress',  'resolved',    'Решено — заменён кабель'),
  (1, 2, 'resolved',     'closed',      'Подтверждено заявителем'),
  (2, 2, NULL,           'new',         'Обращение создано менеджером'),
  (2, 4, 'new',          'in_progress', 'Принято специалистом'),
  (2, 4, 'in_progress',  'resolved',    'Решено — обновлена конфигурация'),
  (3, 2, NULL,           'new',         'Обращение создано — критический приоритет'),
  (3, 5, 'new',          'in_progress', 'Принято специалистом сети'),
  (3, 5, 'in_progress',  'resolved',    'Сеть восстановлена'),
  (3, 2, 'resolved',     'closed',      'Подтверждено заявителем'),
  (4, 2, NULL,           'new',         'Обращение создано'),
  (4, 6, 'new',          'in_progress', 'Принято в работу'),
  (4, 6, 'in_progress',  'resolved',    'Пароль сброшен'),
  (4, 2, 'resolved',     'closed',      'Подтверждено'),
  (9, 2, NULL,           'new',         'Обращение создано'),
  (9, 2, 'new',          'cancelled',   'Отменено по запросу заявителя');

-- ============================================================
-- 4. ПРЕДСТАВЛЕНИЯ (VIEW)
-- ============================================================

-- 4.1 Полная информация по обращению (для списков в приложении)
CREATE OR REPLACE VIEW v_request_full AS
SELECT
    r.request_id,
    r.title,
    r.status,
    r.priority,
    r.planned_date,
    r.created_at,
    c.full_name      AS client_name,
    c.employee_number,
    c.department,
    u.full_name      AS specialist_name,
    cat.name         AS category_name,
    s.office_number
FROM requests r
JOIN clients     c   ON c.client_id     = r.client_id
JOIN specialists s   ON s.specialist_id = r.specialist_id
JOIN users       u   ON u.user_id       = s.user_id
JOIN categories  cat ON cat.category_id = s.category_id;

-- 4.2 Загрузка специалистов
CREATE OR REPLACE VIEW v_specialist_workload AS
SELECT
    s.specialist_id,
    u.full_name      AS specialist_name,
    cat.name         AS category_name,
    s.office_number,
    s.experience_years,
    COUNT(CASE WHEN r.status IN ('new','in_progress') THEN 1 END) AS active_count,
    COUNT(CASE WHEN r.status = 'resolved'              THEN 1 END) AS resolved_count,
    COUNT(CASE WHEN r.status = 'closed'                THEN 1 END) AS closed_count
FROM specialists s
JOIN users      u   ON u.user_id       = s.user_id
JOIN categories cat ON cat.category_id = s.category_id
LEFT JOIN requests r ON r.specialist_id = s.specialist_id
GROUP BY s.specialist_id, u.full_name, cat.name, s.office_number, s.experience_years;

-- 4.3 Активные обращения (new + in_progress) с сортировкой по приоритету
CREATE OR REPLACE VIEW v_active_requests AS
SELECT
    r.request_id,
    r.title,
    r.status,
    r.priority,
    r.planned_date,
    c.full_name   AS client_name,
    c.department,
    s.user_id     AS specialist_user_id
FROM requests r
JOIN clients     c ON c.client_id     = r.client_id
JOIN specialists s ON s.specialist_id = r.specialist_id
WHERE r.status IN ('new','in_progress')
ORDER BY
    FIELD(r.priority, 'critical','high','medium','low'),
    r.planned_date;

-- 4.4 История обращений по каждому заявителю
CREATE OR REPLACE VIEW v_client_history AS
SELECT
    c.client_id,
    c.full_name      AS client_name,
    c.employee_number,
    r.request_id,
    r.title,
    r.status,
    r.created_at,
    sol.solution_code,
    sol.description  AS solution_text
FROM clients c
JOIN requests r        ON r.client_id   = c.client_id
LEFT JOIN solutions sol ON sol.request_id = r.request_id
ORDER BY c.client_id, r.created_at DESC;

-- ============================================================
-- 5. ХРАНИМЫЕ ПРОЦЕДУРЫ
-- ============================================================

DELIMITER //

-- 5.1 Создание нового обращения
CREATE PROCEDURE sp_create_request (
    IN  p_client_id     INT,
    IN  p_specialist_id INT,
    IN  p_title         VARCHAR(150),
    IN  p_description   TEXT,
    IN  p_priority      VARCHAR(10),
    IN  p_planned_date  DATETIME,
    IN  p_created_by    INT,
    OUT p_request_id    INT
)
BEGIN
    INSERT INTO requests (
        client_id, specialist_id, title, description,
        status, priority, planned_date, created_by, created_at
    )
    VALUES (
        p_client_id, p_specialist_id, p_title, p_description,
        'new', p_priority, p_planned_date, p_created_by, NOW()
    );

    SET p_request_id = LAST_INSERT_ID();

    INSERT INTO request_history (request_id, changed_by, old_status, new_status, note)
    VALUES (p_request_id, p_created_by, NULL, 'new', 'Обращение создано');
END //

-- 5.2 Смена статуса обращения (с валидацией)
CREATE PROCEDURE sp_change_status (
    IN p_request_id INT,
    IN p_new_status VARCHAR(20),
    IN p_user_id    INT,
    IN p_note       TEXT
)
BEGIN
    DECLARE v_old_status VARCHAR(20);

    SELECT status INTO v_old_status
    FROM requests
    WHERE request_id = p_request_id;

    IF v_old_status IS NULL THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Обращение не найдено';
    END IF;

    IF v_old_status = p_new_status THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Новый статус совпадает с текущим';
    END IF;

    IF v_old_status IN ('closed','cancelled') THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Нельзя изменить статус завершённого обращения';
    END IF;

    UPDATE requests
       SET status     = p_new_status,
           updated_at = NOW()
     WHERE request_id = p_request_id;
    -- Запись в request_history делается триггером tr_request_status_update
END //

-- 5.3 Добавление решения по обращению (переводит в статус resolved)
CREATE PROCEDURE sp_add_solution (
    IN p_request_id      INT,
    IN p_solution_code   VARCHAR(10),
    IN p_description     TEXT,
    IN p_recommendations TEXT,
    IN p_user_id         INT
)
BEGIN
    DECLARE v_status VARCHAR(20);

    SELECT status INTO v_status
    FROM requests
    WHERE request_id = p_request_id;

    IF v_status IS NULL THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Обращение не найдено';
    END IF;

    IF v_status NOT IN ('new','in_progress') THEN
        SIGNAL SQLSTATE '45000'
            SET MESSAGE_TEXT = 'Решение можно добавить только к активному обращению';
    END IF;

    INSERT INTO solutions (request_id, solution_code, description, recommendations, created_at)
    VALUES (p_request_id, p_solution_code, p_description, p_recommendations, NOW());

    CALL sp_change_status(p_request_id, 'resolved', p_user_id, 'Добавлено решение');
END //

-- 5.4 Загрузка специалистов по выбранной категории
CREATE PROCEDURE sp_get_specialist_load (
    IN p_category_id INT
)
BEGIN
    SELECT
        s.specialist_id,
        u.full_name AS specialist_name,
        s.office_number,
        s.experience_years,
        COUNT(CASE WHEN r.status IN ('new','in_progress') THEN 1 END) AS active_count
    FROM specialists s
    JOIN users u ON u.user_id = s.user_id
    LEFT JOIN requests r ON r.specialist_id = s.specialist_id
    WHERE s.category_id = p_category_id
    GROUP BY s.specialist_id, u.full_name, s.office_number, s.experience_years
    ORDER BY active_count;
END //

DELIMITER ;

-- ============================================================
-- 6. ТРИГГЕРЫ
-- ============================================================

DELIMITER //

-- 6.1 Аудит смены статуса (после UPDATE)
CREATE TRIGGER tr_request_status_update
AFTER UPDATE ON requests
FOR EACH ROW
BEGIN
    IF NEW.status <> OLD.status THEN
        INSERT INTO request_history (
            request_id, changed_by, old_status, new_status, changed_at, note
        )
        VALUES (
            NEW.request_id, NULL, OLD.status, NEW.status, NOW(),
            CONCAT('Авто-аудит: ', OLD.status, ' -> ', NEW.status)
        );
    END IF;
END //

-- 6.2 Проставление created_at при INSERT, если не передано
CREATE TRIGGER tr_request_before_insert
BEFORE INSERT ON requests
FOR EACH ROW
BEGIN
    IF NEW.created_at IS NULL THEN
        SET NEW.created_at = NOW();
    END IF;
END //

-- 6.3 Фиксация добавленного решения в истории
CREATE TRIGGER tr_solution_after_insert
AFTER INSERT ON solutions
FOR EACH ROW
BEGIN
    INSERT INTO request_history (
        request_id, changed_by, old_status, new_status, changed_at, note
    )
    VALUES (
        NEW.request_id, NULL, NULL, NULL, NOW(),
        CONCAT('Добавлено решение, код: ', NEW.solution_code)
    );
END //

DELIMITER ;

-- ============================================================
-- 7. РОЛИ СУБД И ПОЛЬЗОВАТЕЛИ
-- ============================================================
-- ВНИМАНИЕ: в старых версиях MariaDB (в XAMPP) команды CREATE ROLE
-- и SET DEFAULT ROLE могут выдать предупреждения — это безобидно,
-- таблицы и данные импортируются корректно.

DROP ROLE IF EXISTS 'hd_admin';
DROP ROLE IF EXISTS 'hd_manager';
DROP ROLE IF EXISTS 'hd_specialist';

CREATE ROLE 'hd_admin';
CREATE ROLE 'hd_manager';
CREATE ROLE 'hd_specialist';

-- hd_admin — полный доступ
GRANT ALL PRIVILEGES ON helpdesk.* TO 'hd_admin';

-- hd_manager — чтение всего + изменение обращений, заявителей, решений
GRANT SELECT                  ON helpdesk.*                                   TO 'hd_manager';
GRANT INSERT, UPDATE          ON helpdesk.requests                            TO 'hd_manager';
GRANT INSERT, UPDATE          ON helpdesk.clients                             TO 'hd_manager';
GRANT INSERT                  ON helpdesk.solutions                           TO 'hd_manager';
GRANT EXECUTE                 ON PROCEDURE helpdesk.sp_create_request         TO 'hd_manager';
GRANT EXECUTE                 ON PROCEDURE helpdesk.sp_change_status          TO 'hd_manager';
GRANT EXECUTE                 ON PROCEDURE helpdesk.sp_add_solution           TO 'hd_manager';
GRANT EXECUTE                 ON PROCEDURE helpdesk.sp_get_specialist_load    TO 'hd_manager';

-- hd_specialist — только чтение + смена статуса + добавление решения
GRANT SELECT                  ON helpdesk.requests                            TO 'hd_specialist';
GRANT SELECT                  ON helpdesk.clients                             TO 'hd_specialist';
GRANT SELECT                  ON helpdesk.categories                          TO 'hd_specialist';
GRANT SELECT                  ON helpdesk.solutions                           TO 'hd_specialist';
GRANT SELECT                  ON helpdesk.request_history                     TO 'hd_specialist';
GRANT SELECT                  ON helpdesk.v_request_full                      TO 'hd_specialist';
GRANT SELECT                  ON helpdesk.v_active_requests                   TO 'hd_specialist';
GRANT EXECUTE                 ON PROCEDURE helpdesk.sp_change_status          TO 'hd_specialist';
GRANT EXECUTE                 ON PROCEDURE helpdesk.sp_add_solution           TO 'hd_specialist';

-- Пользователи СУБД (для тестирования из приложения)
CREATE USER IF NOT EXISTS 'hd_admin_user'@'localhost'   IDENTIFIED BY 'AdminP@ss2026';
CREATE USER IF NOT EXISTS 'hd_manager_user'@'localhost' IDENTIFIED BY 'ManagerP@ss2026';
CREATE USER IF NOT EXISTS 'hd_spec_user'@'localhost'    IDENTIFIED BY 'SpecP@ss2026';

GRANT 'hd_admin'      TO 'hd_admin_user'@'localhost';
GRANT 'hd_manager'    TO 'hd_manager_user'@'localhost';
GRANT 'hd_specialist' TO 'hd_spec_user'@'localhost';

SET DEFAULT ROLE 'hd_admin'      TO 'hd_admin_user'@'localhost';
SET DEFAULT ROLE 'hd_manager'    TO 'hd_manager_user'@'localhost';
SET DEFAULT ROLE 'hd_specialist' TO 'hd_spec_user'@'localhost';

FLUSH PRIVILEGES;

-- ============================================================
-- КОНЕЦ СКРИПТА
-- ============================================================
