using System.ComponentModel.DataAnnotations;

namespace CourseAPIBAckend.Models
{
    public class User
    {
        [Key]
        public Int64 UserID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailID { get; set; }
        public string MobileNo { get; set; }
        public string Password { get; set; }

        public virtual List<CoursePurchase> CoursePurchase { get; set; }
    }
}
