using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseAPIBAckend.Models
{
    public class CoursePurchase
    {
        [Key]
        public Int64 CoursePurchaseID { get; set; }
        public DateTime CoursePurchaseDate { get; set; }
       
        [ForeignKey("User")]
        public Int64 UserID { get; set; }
        public virtual User Users { get; set; }
     
        public virtual List<CoursePurchaseDetail> CoursePurchaseDetails { get; set; }
    }
}
