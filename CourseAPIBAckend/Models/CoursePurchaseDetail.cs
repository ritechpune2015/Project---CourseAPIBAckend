using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseAPIBAckend.Models
{
    public class CoursePurchaseDetail
    {
        [Key]
        public Int64 CoursePurchaseDetID { get; set; }
        public DateTime EndDate { get; set; }
        public decimal Price { get; set; }

        [ForeignKey("CoursePurchase")]
        public Int64 CoursePurchaseID { get; set; }
        public virtual CoursePurchase CoursePurchases   { get; set; }

        [ForeignKey("Course")]
        public Int64 CourseID { get; set; }
        public virtual Course Courses { get; set; }

    }
}
