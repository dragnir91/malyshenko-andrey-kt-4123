# Проектный практикум КТ-41-23

Вариант: учёт студентов и их успеваемость. ASP.NET Core Web API, .NET 10, PostgreSQL, EF Core.

## Лабораторная №3

Установите PostgreSQL и укажите строку подключения к собственной учебной БД в пользовательских секретах (не добавляйте реальный пароль в Git):

```sh
dotnet user-secrets set "ConnectionStrings:StudentDb" "Host=localhost;Port=5432;Database=kt4123_students;Username=postgres;Password=<ваш пароль>" --project MalyshenkoAndreyKt4123
```

В Visual Studio выберите проект MalyshenkoAndreyKt4123 в консоли диспетчера пакетов и выполните `Update-Database`. В CLI при установленном `dotnet-ef` версии 10.0.16:

```sh
dotnet ef database update --project MalyshenkoAndreyKt4123 -- --environment Development
```

Миграция CreateDatabase создаёт Groups, Students, Disciplines, Grades, Credits. Год успеваемости — календарный год начала учебного года, оценка — целое число от 2 до 5. У групп, студентов и дисциплин есть признак логического удаления; связи и ограничения настроены отдельными классами Fluent API.

Для проверки в DBeaver используйте те же адрес, порт и учётную запись PostgreSQL. В Swagger приложение доступно по профилю http: http://localhost:5053/swagger/index.html.

## Лабораторная №4

Контроллеры используют интерфейсы сервисов, зарегистрированные через `AddStudentServices`. Для получения списков используются POST-запросы с JSON-фильтром.

| Запрос | Назначение |
| --- | --- |
| POST /Groups/filter | Фильтр: specialty, admissionYear, isDeleted |
| POST /Students/filter | Фильтр: groupId, groupName, fullName, isDeleted |
| POST /Disciplines/filter | Фильтр: direction (1 — гуманитарное, 2 — техническое), isDeleted |
| POST /Groups, /Students, /Disciplines | Создание |
| PUT /Groups/{id}, /Students/{id}, /Disciplines/{id} | Редактирование |
| DELETE /Groups/{id}, /Students/{id}, /Disciplines/{id} | Логическое удаление |
| POST /Performance/grades/filter, /Performance/credits/filter | Фильтры groupId, studentId, disciplineId, academicYear |
| POST /Performance/average | Средний балл по любому сочетанию этих фильтров |
| POST /Performance/grades, /Performance/credits | Добавление или изменение результата студента по дисциплине и учебному году |

Пример фильтра студентов: `{"groupName":"KT-41-23","isDeleted":false}`.
Отсутствующий isDeleted означает активные записи, null — все записи, true — удалённые.
Удаление группы помечает её студентов удалёнными, сохраняя историю. Оценки и зачёты удалённых сущностей не входят в расчёты текущей успеваемости.

Для демонстрации сначала создайте группы и дисциплины, затем студентов и оценки через Swagger, используя идентификаторы из ответов. Имя группы проверяется по формату KT-41-23 (допускаются буквы кириллицы и латиницы).

## Лабораторная №5

`ExceptionHandlerMiddleware` перехватывает необработанные исключения, записывает исключение в NLog и возвращает JSON с полями succeeded, message, errors и data, HTTP 500. В Development добавлен тестовый GET /diagnostics/error: вызовите его через Swagger и проверьте JSON и файл logs/logfile-<дата>.log рядом с исполняемым файлом. В Production технические детали ошибки скрыты и тестовый endpoint не регистрируется.

## Лабораторная №6

Проект MalyshenkoAndreyKt4123.Tests использует xUnit. Модульные тесты проверяют формат названия группы и обработчик исключений; интеграционные — фильтрацию, логическое удаление, оценки и зачёты на отдельных базах EF Core InMemory. PostgreSQL для выполнения тестов не требуется.

В Visual Studio откройте Test → Test Explorer и выберите Run All Tests. В CLI: `dotnet test MalyshenkoAndreyKt4123.sln`.
