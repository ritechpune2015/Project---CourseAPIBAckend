using System.ComponentModel.DataAnnotations;

namespace CourseAPIBAckend.Models
{
    public class Category
    {
        [Key]
        public Int64 CategoryID { get; set; }
        public string CategoryName { get; set; }
        public virtual List<Course> Courses { get; set; }
    }
}
