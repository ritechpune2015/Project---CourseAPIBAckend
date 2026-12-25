using System.ComponentModel.DataAnnotations;

namespace CourseAPIBAckend.Models
{
    public class Subject
    {
        [Key]
        public Int64 SubjectID { get; set; }
        public string SubjectName { get; set; }
        public virtual List<Course> Courses{ get; set; }
    }
}
