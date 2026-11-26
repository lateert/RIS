using System.Data.Entity.ModelConfiguration;
using AttendanceMvc.Models;

namespace AttendanceMvc.ModelConfigurations
{
    public class StudentSubjectAttendanceConfiguration : EntityTypeConfiguration<StudentSubjectAttendance>
    {
        public StudentSubjectAttendanceConfiguration()
        {
            ToTable("StudentSubjectAttendances");
            HasKey(x => x.Id);
            Property(x => x.Date).IsRequired();
            HasRequired(x => x.Student)
                .WithMany(s => s.Attendances)
                .HasForeignKey(x => x.StudentId)
                .WillCascadeOnDelete(true);
            HasRequired(x => x.Subject)
                .WithMany(s => s.Attendances)
                .HasForeignKey(x => x.SubjectId)
                .WillCascadeOnDelete(true);
        }
    }
}
