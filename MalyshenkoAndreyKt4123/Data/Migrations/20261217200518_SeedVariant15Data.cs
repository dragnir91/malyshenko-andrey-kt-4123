using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace MalyshenkoAndreyKt4123.Data.Migrations
{
    public partial class SeedVariant15Data : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Install the exact assignment dataset only in a fresh database or the
            // unchanged previous demonstration database. Never overwrite other data.
            migrationBuilder.Sql("""
                LOCK TABLE "Specialitys", "Groups", "Disciplines", "Students", "Grades" IN ACCESS EXCLUSIVE MODE;
                DO $seed$
                BEGIN
                    IF ((SELECT COALESCE(jsonb_agg(jsonb_build_array("SpecialityId", "Title", "Code") ORDER BY "SpecialityId"), '[]'::jsonb) FROM "Specialitys") = '[[1,"Программная инженерия","09.03.04"],[2,"Информатика и вычислительная техника","09.03.01"]]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("GroupId", "Name", "Course", "SpecialityId", "IsDeleted") ORDER BY "GroupId"), '[]'::jsonb) FROM "Groups") = '[[1,"КТ-41-23",4,1,false],[2,"КТ-42-23",4,1,false],[3,"КТ-31-23",3,2,false]]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("DisciplineId", "Name", "IsDeleted") ORDER BY "DisciplineId"), '[]'::jsonb) FROM "Disciplines") = '[[1,"Операционные системы",false],[2,"Веб-программирование",false],[3,"ООП",false]]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("StudentId", "FirstName", "LastName", "GroupId", "IsDeleted") ORDER BY "StudentId"), '[]'::jsonb) FROM "Students") = '[[1,"Иван","Иванов",1,false],[2,"Пётр","Петров",1,false],[3,"Сидор","Сидоров",1,false],[4,"Алексей","Алексеев",1,false],[5,"Дмитрий","Дмитриев",1,false],[6,"Сергей","Сергеев",2,false],[7,"Андрей","Андреев",2,false],[8,"Николай","Николаев",2,false],[9,"Михаил","Михайлов",2,false],[10,"Владимир","Владимиров",2,false],[11,"Александр","Александров",3,false],[12,"Максим","Максимов",3,false],[13,"Егор","Егоров",3,false],[14,"Артём","Артёмов",3,false],[15,"Денис","Денисов",3,false],[16,"Василий","Петров",1,false]]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("GradeId", "Value", "StudentId", "DisciplineId") ORDER BY "GradeId"), '[]'::jsonb) FROM "Grades") = '[[1,5,1,1],[2,5,2,1],[3,3,3,2],[4,5,4,3],[5,5,7,2],[6,2,11,3],[7,5,12,1],[8,2,2,1],[9,2,16,1],[10,2,1,1],[11,2,6,1],[12,2,2,3]]'::jsonb) THEN
                        RETURN;
                    ELSIF ((SELECT COALESCE(jsonb_agg(jsonb_build_array("SpecialityId", "Title", "Code") ORDER BY "SpecialityId"), '[]'::jsonb) FROM "Specialitys") = '[[1,"Информатика и вычислительная техника","09.03.01"]]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("GroupId", "Name", "Course", "SpecialityId", "IsDeleted") ORDER BY "GroupId"), '[]'::jsonb) FROM "Groups") = '[[1,"КТ-41-23",4,1,false],[2,"КТ-31-24",3,1,true]]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("DisciplineId", "Name", "IsDeleted") ORDER BY "DisciplineId"), '[]'::jsonb) FROM "Disciplines") = '[[1,"Математика",false]]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("StudentId", "FirstName", "LastName", "GroupId", "IsDeleted") ORDER BY "StudentId"), '[]'::jsonb) FROM "Students") = '[[1,"Иван","Иванов",1,false],[2,"Анна","Петрова",1,false],[3,"Олег","Сидоров",2,true]]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("GradeId", "Value", "StudentId", "DisciplineId") ORDER BY "GradeId"), '[]'::jsonb) FROM "Grades") = '[[1,4,1,1],[2,3,1,1],[3,4,2,1],[4,2,3,1]]'::jsonb) THEN
                        DELETE FROM "Grades";
                        DELETE FROM "Students";
                        DELETE FROM "Disciplines";
                        DELETE FROM "Groups";
                        DELETE FROM "Specialitys";
                    ELSIF NOT ((SELECT COALESCE(jsonb_agg(jsonb_build_array("SpecialityId", "Title", "Code") ORDER BY "SpecialityId"), '[]'::jsonb) FROM "Specialitys") = '[]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("GroupId", "Name", "Course", "SpecialityId", "IsDeleted") ORDER BY "GroupId"), '[]'::jsonb) FROM "Groups") = '[]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("DisciplineId", "Name", "IsDeleted") ORDER BY "DisciplineId"), '[]'::jsonb) FROM "Disciplines") = '[]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("StudentId", "FirstName", "LastName", "GroupId", "IsDeleted") ORDER BY "StudentId"), '[]'::jsonb) FROM "Students") = '[]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("GradeId", "Value", "StudentId", "DisciplineId") ORDER BY "GradeId"), '[]'::jsonb) FROM "Grades") = '[]'::jsonb) THEN
                        RAISE EXCEPTION 'Variant 15 seed: existing data differs; no records changed';
                    END IF;

                    INSERT INTO "Specialitys" ("SpecialityId", "Title", "Code") VALUES
                        (1, 'Программная инженерия', '09.03.04'),
                        (2, 'Информатика и вычислительная техника', '09.03.01');

                    INSERT INTO "Groups" ("GroupId", "Name", "Course", "SpecialityId", "IsDeleted") VALUES
                        (1, 'КТ-41-23', 4, 1, FALSE),
                        (2, 'КТ-42-23', 4, 1, FALSE),
                        (3, 'КТ-31-23', 3, 2, FALSE);

                    INSERT INTO "Disciplines" ("DisciplineId", "Name", "IsDeleted") VALUES
                        (1, 'Операционные системы', FALSE),
                        (2, 'Веб-программирование', FALSE),
                        (3, 'ООП', FALSE);

                    INSERT INTO "Students" ("StudentId", "FirstName", "LastName", "GroupId", "IsDeleted") VALUES
                        (1, 'Иван', 'Иванов', 1, FALSE),
                        (2, 'Пётр', 'Петров', 1, FALSE),
                        (3, 'Сидор', 'Сидоров', 1, FALSE),
                        (4, 'Алексей', 'Алексеев', 1, FALSE),
                        (5, 'Дмитрий', 'Дмитриев', 1, FALSE),
                        (6, 'Сергей', 'Сергеев', 2, FALSE),
                        (7, 'Андрей', 'Андреев', 2, FALSE),
                        (8, 'Николай', 'Николаев', 2, FALSE),
                        (9, 'Михаил', 'Михайлов', 2, FALSE),
                        (10, 'Владимир', 'Владимиров', 2, FALSE),
                        (11, 'Александр', 'Александров', 3, FALSE),
                        (12, 'Максим', 'Максимов', 3, FALSE),
                        (13, 'Егор', 'Егоров', 3, FALSE),
                        (14, 'Артём', 'Артёмов', 3, FALSE),
                        (15, 'Денис', 'Денисов', 3, FALSE),
                        (16, 'Василий', 'Петров', 1, FALSE);

                    INSERT INTO "Grades" ("GradeId", "Value", "StudentId", "DisciplineId") VALUES
                        (1, 5, 1, 1),
                        (2, 5, 2, 1),
                        (3, 3, 3, 2),
                        (4, 5, 4, 3),
                        (5, 5, 7, 2),
                        (6, 2, 11, 3),
                        (7, 5, 12, 1),
                        (8, 2, 2, 1),
                        (9, 2, 16, 1),
                        (10, 2, 1, 1),
                        (11, 2, 6, 1),
                        (12, 2, 2, 3);
                END
                $seed$;

                ALTER TABLE "Specialitys" ALTER COLUMN "SpecialityId" RESTART WITH 3;
                ALTER TABLE "Groups" ALTER COLUMN "GroupId" RESTART WITH 4;
                ALTER TABLE "Disciplines" ALTER COLUMN "DisciplineId" RESTART WITH 4;
                ALTER TABLE "Students" ALTER COLUMN "StudentId" RESTART WITH 17;
                ALTER TABLE "Grades" ALTER COLUMN "GradeId" RESTART WITH 13;
                """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Rollback is allowed only while the assignment dataset is unchanged.
            migrationBuilder.Sql("""
                LOCK TABLE "Specialitys", "Groups", "Disciplines", "Students", "Grades" IN ACCESS EXCLUSIVE MODE;
                DO $seed$
                BEGIN
                    IF NOT ((SELECT COALESCE(jsonb_agg(jsonb_build_array("SpecialityId", "Title", "Code") ORDER BY "SpecialityId"), '[]'::jsonb) FROM "Specialitys") = '[[1,"Программная инженерия","09.03.04"],[2,"Информатика и вычислительная техника","09.03.01"]]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("GroupId", "Name", "Course", "SpecialityId", "IsDeleted") ORDER BY "GroupId"), '[]'::jsonb) FROM "Groups") = '[[1,"КТ-41-23",4,1,false],[2,"КТ-42-23",4,1,false],[3,"КТ-31-23",3,2,false]]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("DisciplineId", "Name", "IsDeleted") ORDER BY "DisciplineId"), '[]'::jsonb) FROM "Disciplines") = '[[1,"Операционные системы",false],[2,"Веб-программирование",false],[3,"ООП",false]]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("StudentId", "FirstName", "LastName", "GroupId", "IsDeleted") ORDER BY "StudentId"), '[]'::jsonb) FROM "Students") = '[[1,"Иван","Иванов",1,false],[2,"Пётр","Петров",1,false],[3,"Сидор","Сидоров",1,false],[4,"Алексей","Алексеев",1,false],[5,"Дмитрий","Дмитриев",1,false],[6,"Сергей","Сергеев",2,false],[7,"Андрей","Андреев",2,false],[8,"Николай","Николаев",2,false],[9,"Михаил","Михайлов",2,false],[10,"Владимир","Владимиров",2,false],[11,"Александр","Александров",3,false],[12,"Максим","Максимов",3,false],[13,"Егор","Егоров",3,false],[14,"Артём","Артёмов",3,false],[15,"Денис","Денисов",3,false],[16,"Василий","Петров",1,false]]'::jsonb
                    AND (SELECT COALESCE(jsonb_agg(jsonb_build_array("GradeId", "Value", "StudentId", "DisciplineId") ORDER BY "GradeId"), '[]'::jsonb) FROM "Grades") = '[[1,5,1,1],[2,5,2,1],[3,3,3,2],[4,5,4,3],[5,5,7,2],[6,2,11,3],[7,5,12,1],[8,2,2,1],[9,2,16,1],[10,2,1,1],[11,2,6,1],[12,2,2,3]]'::jsonb) THEN
                        RAISE EXCEPTION 'Variant 15 seed rollback: data changed; refusing to delete records';
                    END IF;
                    DELETE FROM "Grades";
                    DELETE FROM "Students";
                    DELETE FROM "Disciplines";
                    DELETE FROM "Groups";
                    DELETE FROM "Specialitys";
                END
                $seed$;
                """);
        }
    }
}
