using System.Data.Entity.ModelConfiguration;
using AttendanceMvc.Models;

namespace AttendanceMvc.ModelConfigurations
{
    public class StudentConfiguration : EntityTypeConfiguration<Student>
    {
        public StudentConfiguration()
        {
            ToTable("Students");
            HasKey(x => x.Id);
            Property(x => x.FirstName).IsRequired().HasMaxLength(50);
            Property(x => x.LastName).IsRequired().HasMaxLength(50);
            Property(x => x.GroupName).IsRequired().HasMaxLength(20);
            Ignore(x => x.FullName);
        }
    }
}
