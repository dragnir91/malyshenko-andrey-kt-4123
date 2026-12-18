# Проектный практикум КТ-41-23

Вариант №15: учёт студентов и их успеваемость по заданной схеме. ASP.NET Core Web API, .NET 10, PostgreSQL, EF Core.

## Лабораторная №3

Установите PostgreSQL и укажите строку подключения к собственной учебной БД в пользовательских секретах (не добавляйте реальный пароль в Git):

```sh
dotnet user-secrets set "ConnectionStrings:StudentDbV15" "Host=localhost;Port=5432;Database=kt4123_students_v15;Username=postgres;Password=<ваш пароль>" --project MalyshenkoAndreyKt4123
```

В Visual Studio выберите проект MalyshenkoAndreyKt4123 в консоли диспетчера пакетов и выполните `Update-Database`. В CLI при установленном `dotnet-ef` версии 10.0.16:

```sh
dotnet ef database update --project MalyshenkoAndreyKt4123 -- --environment Development
```

Миграция CreateDatabase создаёт ровно пять предметных таблиц:

| Таблица | Поля |
| --- | --- |
| Specialitys | SpecialityId, Title, Code |
| Groups | GroupId, Name, Course, SpecialityId, IsDeleted |
| Students | StudentId, FirstName, LastName, GroupId, IsDeleted |
| Grades | GradeId, Value, StudentId, DisciplineId |
| Disciplines | DisciplineId, Name, IsDeleted |

Внешние ключи: Groups.SpecialityId → Specialitys.SpecialityId; Students.GroupId → Groups.GroupId; Grades.StudentId → Students.StudentId; Grades.DisciplineId → Disciplines.DisciplineId. Course — положительный номер курса; Value — оценка от 2 до 5. Новая БД kt4123_students_v15 отделена от старой учебной БД. EF Core дополнительно создаёт служебную таблицу __EFMigrationsHistory.

Миграция `SeedVariant15Data` заполняет БД заданными 36 записями: 2 специальности, 3 группы, 3 дисциплины, 16 студентов и 12 оценок. ID сохранены, все признаки удаления равны false; следующие автоматически создаваемые ID не пересекаются с начальными данными. Миграция принимает пустую БД, точный прежний демонстрационный набор или уже заполненный точный набор варианта 15, а при других данных прерывается без изменений.

Для проверки в DBeaver используйте те же адрес, порт и учётную запись PostgreSQL. В Swagger приложение доступно по профилю http: http://localhost:5053/swagger/index.html.

## Лабораторная №4

Контроллеры используют интерфейсы сервисов, зарегистрированные через `AddStudentServices`. Для получения списков используются POST-запросы с JSON-фильтром.

| Запрос | Назначение |
| --- | --- |
| POST /Specialitys/filter | Фильтр: title, code |
| POST /Specialitys, PUT /Specialitys/{id} | Создание и редактирование специальностей |
| POST /Groups/filter | Фильтр: specialityId, course, name, isDeleted |
| POST /Students/filter | Фильтр: groupId, groupName, fullName, isDeleted |
| POST /Students/getGrades | Поиск по fullName: имя, фамилия или полное имя; оценки всех найденных студентов |
| POST /Disciplines/filter | Фильтр: name, isDeleted |
| POST /Groups, /Students, /Disciplines | Создание |
| PUT /Groups/{id}, /Students/{id}, /Disciplines/{id} | Редактирование |
| DELETE /Groups/{id}, /Students/{id}, /Disciplines/{id} | Логическое удаление |
| POST /Performance/grades/filter | Фильтры groupId, studentId, disciplineId, specialityId, course |
| POST /Performance/average | Средний балл по любому сочетанию этих фильтров |
| POST /Performance/grades, PUT /Performance/grades/{id} | Добавление оценки или изменение по GradeId |

Пример фильтра студентов: `{"groupName":"KT-41-23","isDeleted":false}`.
Пример поиска оценок: `POST /Students/getGrades`, тело `{"fullName":"Петров"}`. Поиск по части имени или фамилии без учёта регистра, полное имя принимается в обоих порядках. Возвращается массив числовых оценок всех найденных студентов в порядке GradeId (без удаления повторяющихся значений), например `[5,2,2,2]`. Удалённые студенты, группы и дисциплины исключены. Пустая строка поиска возвращает HTTP 400; если оценок нет, возвращается пустой массив.
Отсутствующий isDeleted означает активные записи, null — все записи, true — удалённые.
Удаление группы помечает её студентов удалёнными, сохраняя историю. Оценки удалённых сущностей не входят в расчёты текущей успеваемости.

Для демонстрации сначала создайте специальности, группы и дисциплины, затем студентов и оценки через Swagger, используя идентификаторы из ответов. Имя группы проверяется по формату KT-41-23 (допускаются буквы кириллицы и латиницы).

Вариант 15 не содержит зачётов, года оценки, отчества или направления дисциплины: соответствующих полей и запросов нет. Вместо фильтра по году используется курс группы. Для одной пары студент–дисциплина допустимы несколько оценок; редактирование выполняется по GradeId.

## Лабораторная №5

`ExceptionHandlerMiddleware` перехватывает необработанные исключения, записывает исключение в NLog и возвращает JSON с полями succeeded, message, errors и data, HTTP 500. В Development добавлен тестовый GET /diagnostics/error: вызовите его через Swagger и проверьте JSON и файл logs/logfile-<дата>.log рядом с исполняемым файлом. В Production технические детали ошибки скрыты и тестовый endpoint не регистрируется.

## Лабораторная №6

Проект MalyshenkoAndreyKt4123.Tests использует xUnit. Модульные тесты проверяют формат названия группы и обработчик исключений; интеграционные — фильтрацию, логическое удаление, оценки, специальности и курсы на отдельных базах EF Core InMemory. PostgreSQL для выполнения тестов не требуется.

В Visual Studio откройте Test → Test Explorer и выберите Run All Tests. В CLI: `dotnet test MalyshenkoAndreyKt4123.sln`.
