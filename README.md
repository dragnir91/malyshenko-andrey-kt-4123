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
