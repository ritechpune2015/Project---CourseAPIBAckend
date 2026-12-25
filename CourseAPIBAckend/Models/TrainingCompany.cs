using System.ComponentModel.DataAnnotations;

namespace CourseAPIBAckend.Models
{
    public class TrainingCompany
    {
        [Key]
        public Int64 TrainingCompanyID { get; set; }
        public string TrainingCompanyName { get; set; }
        public string EmailID { get; set; }
        public string MobileNo { get; set; }
        public string Address { get; set; }
        public virtual List<Course> Courses { get; set; }
    }
}
