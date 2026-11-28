# SQL — контрольные работы (колледж)

Решения контрольных работ по курсу «Базы данных» в IT TOP COLLEGE: пять файлов
с SQL-скриптами — от создания таблиц до аналитических запросов с `JOIN`,
`GROUP BY` и `HAVING`.

Диалект — **MySQL 8.0**: обратные кавычки в идентификаторах, `AUTO_INCREMENT`,
`TIMEDIFF`, `TIMESTAMPADD`, `IF()`. Скрипты проверены в MySQL 8.0.

## Файлы

| Файл | Что внутри |
|:---|:---|
| `control_1.sql` | DDL интернет-магазина: `orders`, `tovar`, `category`, `dostavka`, `zakazcik` |
| `control_2.sql` | 12 запросов по библиотеке (`books`, `authors`, `readers`, `book_loans`) |
| `control_3.sql` | Схема «Ветеринарная клиника» — 10 таблиц с внешними ключами + данные для заполнения |
| `control_4.sql` | 9 запросов: рейсы, семья, расписание школы, бронирования комнат |
| `control_5.sql` | 10 аналитических запросов: авиалинии, рейсы, платежи, расписание |

### `control_1.sql` — схема магазина

```sql
CREATE TABLE `tovar` (
    `id` INT AUTO_INCREMENT PRIMARY KEY,
    `name` VARCHAR(100) NOT NULL,
    `category` VARCHAR(100) NOT NULL,
    `price` INT NOT NULL
);
```

### `control_3.sql` — ветеринарная клиника

Самая большая работа: 10 таблиц, нормализованных до 3НФ, с `FOREIGN KEY` и
`UNIQUE`-ограничениями, плюс данные для проверки запросов.

```sql
CREATE TABLE `Pets` (
    `id` INT AUTO_INCREMENT PRIMARY KEY,
    `name` VARCHAR(50) NOT NULL,
    `type` VARCHAR(50) NOT NULL,
    `birth` DATE,
    `owner_id` INT NOT NULL,
    FOREIGN KEY (`owner_id`) REFERENCES `Owners`(`id`)
);
```

Порядок создания важен: `Appointments` создаётся раньше `Doctors`,
`MedicalRecords` и `Procedures`, потому что на него ссылаются их внешние ключи.

### `control_4.sql` и `control_5.sql` — запросы

```sql
-- разница между прибытием и отправлением
SELECT town_to, TIMEDIFF(time_in, time_out) AS time_diff
FROM Trip
WHERE town_from = 'Rostov';

-- сколько занятий у преподавателя за конкретную дату
SELECT COUNT(s.id)
FROM Schedule s
JOIN Subject sub ON s.subject_id = sub.id
JOIN Teacher t ON s.teacher_id = t.id
WHERE t.last_name = 'Krylov'
  AND DAY(s.date) = 3 AND MONTH(s.date) = 9 AND YEAR(s.date) = 2019;

-- предметы, которые ведёт ровно один преподаватель
SELECT Subject.name
FROM Subject
JOIN Schedule ON Schedule.subject = Subject.id
JOIN Teacher ON Teacher.id = Schedule.teacher
GROUP BY Subject.id, Subject.name
HAVING COUNT(DISTINCT Teacher.id) = 1;
```

## Как запустить

```bash
# 1. поднять сервер и создать базу
mysql -u root -p -e "CREATE DATABASE college_db CHARACTER SET utf8mb4;"

# 2. выполнить схему с данными
mysql -u root -p college_db < control_3.sql

# 3. выполнять запросы
mysql -u root -p college_db < control_5.sql
```

Или открыть файл в DBeaver / MySQL Workbench и нажать «выполнить весь скрипт».

> Файлы `control_2.sql`, `control_4.sql` и `control_5.sql` — это наборы запросов
> к схемам, которые заданы в задании преподавателя (библиотека, рейсы и семья,
> школа и авиалинии). Их `CREATE TABLE` в репозитории нет: схемы этих работ
> выдавались готовыми. `control_1.sql` и `control_3.sql` содержат полные
> скрипты создания таблиц.

## Что закрепил

- Проектирование реляционных схем: первичные и внешние ключи, `UNIQUE`, `NOT NULL`.
- Соединения таблиц: `JOIN` по нескольким ключам, самосоединения, `LEFT JOIN`.
- Агрегация: `COUNT`, `SUM`, `AVG`, `MIN`, `MAX`, `GROUP BY`, `HAVING`.
- Работа с датой и временем: `TIMEDIFF`, `TIMESTAMPADD`, `YEAR`, `MONTH`, `DAY`.
- Условная логика в запросах: `IF()`, `CASE`-подобные конструкции, `LIKE`.
- Подзапросы: в `WHERE`, в списке выбора, вложенные скалярные.
- Изменение данных: `UPDATE` с арифметикой по колонкам.

## Домашние работы T-SQL (папка `tsql-homework/`)

Отдельные домашние работы по тому же курсу, но на **T-SQL (Microsoft SQL Server)** —
в виде проектов SSDT (`.sqlproj`) и отдельных `.sql`-скриптов.

### `tsql-homework/Home2/` — схема «курсы»

`SQLHome.sql` — учебная схема `users` / `roles` / `courses` / `teachers` /
`user_courses` / `user_roles`. Рядом лежат задания и диаграмма (`INFO.txt`,
`ДомашняяРаботаДиограммаSQL.drawio`).

### `tsql-homework/Database1Home/` — база «стоматология»

Проект `Database1Home.sqlproj` (SSDT, `Sql170DatabaseSchemaProvider`). Скрипты:

| Файл | Что внутри |
|:---|:---|
| `SQLQuery1.sql` | создание БД `Database1Home` и таблиц |
| `Dentistry.sql` | схема стоматологической клиники |
| `InsertData.sql` | процедура `InsertData` с тестовыми данными |
| `a.sql` | очистка таблиц (`DELETE`), сброс `IDENTITY`, запуск `InsertData` |
| `Triger.sql` | триггер `trg_UpdateDentistExperience`: пересчёт стажа врача по `Appointments` |
| `ColPatients.sql` / `DoctorPatients.sql` | выборки по пациентам врача |

> Проект собирается в Visual Studio с установленным SQL Server Data Tools (SSDT).
> Локального SQL Server для проверки в репозитории не требуется — скрипты
> проверены статическим разбором T-SQL.

## Лицензия

MIT — см. [LICENSE](LICENSE). Работы выполнены самостоятельно в рамках учебной
программы.
