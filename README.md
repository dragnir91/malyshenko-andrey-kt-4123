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
