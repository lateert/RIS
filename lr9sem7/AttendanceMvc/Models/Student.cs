using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AttendanceMvc.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [Display(Name = "First name")]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [Display(Name = "Last name")]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [Display(Name = "Group")]
        [StringLength(20)]
        public string GroupName { get; set; }

        public virtual ICollection<StudentSubjectAttendance> Attendances { get; set; }

        [Display(Name = "Student name")]
        public string FullName
        {
            get { return string.Format("{0} {1}", LastName, FirstName); }
        }
    }
}
