# HelpDesk — Автоматизация учёта обращений пользователей

Клиентское приложение системы учёта обращений в IT-отдел компании ООО «ТехноПрофи».

**Студент:** Сухарев Максим Александрович, ДКИП-403
**Модуль:** ПМ.05 «Соадминистрирование и автоматизация баз данных и серверов»

---

## Технологии

- **Платформа:** .NET Framework 4.8, Windows Forms
- **СУБД:** MySQL 8 / MariaDB 10.4+ (XAMPP)
- **Драйвер БД:** MySql.Data 8.0.33 (MySQL Connector/NET)
- **IDE:** Visual Studio 2019 / 2022

---

## Структура проекта

```
HelpDesk/
├── Database/
│   └── Db.cs              — хелпер подключения к БД
├── Models/                — модели данных (DTO)
│   ├── UserInfo.cs
│   ├── RequestFull.cs
│   ├── ClientModel.cs
│   ├── SpecialistModel.cs
│   └── CategoryModel.cs
├── Security/
│   ├── PasswordHasher.cs  — SHA-256 + соль
│   └── Session.cs         — текущий пользователь
├── Services/              — слой бизнес-логики и доступа к БД
│   ├── UserService.cs
│   ├── RequestService.cs
│   ├── ClientService.cs
│   ├── SpecialistService.cs
│   └── CategoryService.cs
├── Forms/                 — UI
│   ├── LoginForm.cs       — авторизация
│   ├── MainForm.cs        — главное окно с обращениями
│   ├── RequestEditForm.cs — создание/редактирование обращения
│   └── ClientForm.cs      — управление заявителями (CRUD)
├── App.config             — строка подключения к БД
├── Program.cs             — точка входа
└── HelpDesk.csproj
```

---

## Установка и запуск

### 1. Импорт базы данных

1. Запусти XAMPP, подними **Apache** и **MySQL**
2. Открой `http://localhost/phpmyadmin`
3. Вкладка **Импорт** → выбрать файл `helpdesk.sql` → **Вперёд**
4. В дереве слева должна появиться БД `helpdesk` с 8 таблицами
5. Безобидные предупреждения про `SET DEFAULT ROLE` и `CREATE ROLE` игнорируй

### 2. Открытие проекта

1. Открой `HelpDesk.sln` двойным кликом — запустится Visual Studio
2. Правой кнопкой на проекте → **Управление NuGet-пакетами**
3. Перейди во вкладку **Обзор**, найди и установи `MySql.Data` версии **8.0.33**
4. Откорректируй порт в `App.config` если в XAMPP MySQL не на 3306:

```xml
<add name="HelpDeskDb"
     connectionString="server=127.0.0.1;port=3306;database=helpdesk;user=root;password=;charset=utf8mb4;"
     providerName="MySql.Data.MySqlClient" />
```

5. **Сборка → Пересобрать решение** (Ctrl+Shift+B)
6. **F5** для запуска

### 3. Тестовые учётные записи

| Логин     | Пароль       | Роль        | ФИО                          |
|-----------|--------------|-------------|------------------------------|
| admin     | admin123     | admin       | Иванов Иван Иванович         |
| manager1  | manager123   | manager     | Петрова Анна Сергеевна       |
| spec.hw   | spec123      | specialist  | Сидоров Алексей Викторович   |
| spec.sw   | spec123      | specialist  | Кузнецов Дмитрий Олегович    |
| spec.net  | spec123      | specialist  | Морозова Ольга Павловна      |
| spec.acc  | spec123      | specialist  | Волков Сергей Андреевич      |

---

## Возможности по ролям

### Администратор (admin)
- Просмотр всех обращений
- Создание/редактирование/отмена обращений
- Управление заявителями (CRUD)
- Принятие в работу, добавление решений, закрытие

### Менеджер (manager)
- Просмотр всех обращений
- Создание новых обращений и назначение специалистов
- Редактирование, отмена обращений
- Управление заявителями (CRUD)

### Специалист (specialist)
- Просмотр **только своих** обращений
- Принятие в работу (`new → in_progress`)
- Добавление решения (через `sp_add_solution`, переводит в `resolved`)
- Закрытие после подтверждения (`resolved → closed`)

---

## Бизнес-логика

**Цикл обработки обращения:**

```
new → in_progress → resolved → closed
   ↘            ↗
   cancelled (мягкое удаление)
```

- **Триггер `tr_request_status_update`** автоматически пишет в `request_history` каждую смену статуса
- **Триггер `tr_solution_after_insert`** фиксирует добавление решения
- **Процедура `sp_change_status`** валидирует переходы (нельзя менять статус закрытого/отменённого)
- **Процедура `sp_add_solution`** связывает таблицу решений со сменой статуса

---

## Безопасность

- Пароли хранятся как **SHA-256(соль + пароль)**, соль уникальна для каждого пользователя
- Все SQL-запросы **параметризованы** (защита от SQL-инъекций)
- В БД настроены **3 роли СУБД** с принципом минимальных привилегий:
  - `hd_admin` — полный доступ
  - `hd_manager` — SELECT всё + INSERT/UPDATE requests, clients, solutions
  - `hd_specialist` — SELECT + EXECUTE на `sp_change_status`, `sp_add_solution`

---

## Возможные проблемы

**Не подключается к БД** — проверь:
- Запущен ли MySQL в XAMPP (зелёный)
- Совпадает ли порт в `App.config` с XAMPP (3306 или 3307)
- Импортнута ли БД `helpdesk`

**Не находит `MySql.Data`** — переустанови NuGet-пакет или вручную добавь Reference на `MySql.Data.dll`

**`Microsoft.VisualBasic` not found** — проверь что есть Reference на `Microsoft.VisualBasic.dll` в проекте (используется для `InputBox`)
