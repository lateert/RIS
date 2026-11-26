using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AttendanceMvc.Models
{
    public class Subject
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "Subject name")]
        [StringLength(100)]
        public string Name { get; set; }

        [Display(Name = "Teacher")]
        [StringLength(100)]
        public string Teacher { get; set; }

        public virtual ICollection<StudentSubjectAttendance> Attendances { get; set; }
    }
}
