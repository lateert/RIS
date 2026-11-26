using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;

namespace AttendanceMvc.Models
{
    public class DbInitializer : CreateDatabaseIfNotExists<ApplicationDbContext>
    {
        protected override void Seed(ApplicationDbContext context)
        {
            if (context.Students.Any())
                return;

            var students = new List<Student>
            {
                new Student { FirstName = "Ivan", LastName = "But", GroupName = "372303" },
                new Student { FirstName = "Anna", LastName = "Petrova", GroupName = "372303" },
                new Student { FirstName = "Oleg", LastName = "Sidorov", GroupName = "372301" },
                new Student { FirstName = "Maria", LastName = "Kozlova", GroupName = "372302" }
            };
            context.Students.AddRange(students);

            var subjects = new List<Subject>
            {
                new Subject { Name = "Distributed Information Systems", Teacher = "Matskevich N. N." },
                new Subject { Name = "Databases", Teacher = "Ivanov A. A." },
                new Subject { Name = "Web Technologies", Teacher = "Sokolova E. V." }
            };
            context.Subjects.AddRange(subjects);
            context.SaveChanges();

            context.StudentSubjectAttendances.AddRange(new[]
            {
                new StudentSubjectAttendance
                {
                    StudentId = students[0].Id,
                    SubjectId = subjects[0].Id,
                    Date = new DateTime(2026, 11, 10),
                    IsPresent = true
                },
                new StudentSubjectAttendance
                {
                    StudentId = students[0].Id,
                    SubjectId = subjects[1].Id,
                    Date = new DateTime(2026, 11, 11),
                    IsPresent = false
                },
                new StudentSubjectAttendance
                {
                    StudentId = students[1].Id,
                    SubjectId = subjects[0].Id,
                    Date = new DateTime(2026, 11, 10),
                    IsPresent = true
                },
                new StudentSubjectAttendance
                {
                    StudentId = students[2].Id,
                    SubjectId = subjects[2].Id,
                    Date = new DateTime(2026, 11, 12),
                    IsPresent = true
                },
                new StudentSubjectAttendance
                {
                    StudentId = students[3].Id,
                    SubjectId = subjects[1].Id,
                    Date = new DateTime(2026, 11, 13),
                    IsPresent = false
                }
            });

            context.SaveChanges();
            base.Seed(context);
        }
    }
}
