using System.Data.Entity.ModelConfiguration;
using AttendanceMvc.Models;

namespace AttendanceMvc.ModelConfigurations
{
    public class SubjectConfiguration : EntityTypeConfiguration<Subject>
    {
        public SubjectConfiguration()
        {
            ToTable("Subjects");
            HasKey(x => x.Id);
            Property(x => x.Name).IsRequired().HasMaxLength(100);
            Property(x => x.Teacher).HasMaxLength(100);
        }
    }
}
