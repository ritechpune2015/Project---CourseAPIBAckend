using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CourseAPIBAckend.Models
{
    public class Course
    {
        [Key]
        public Int64 CourseID { get; set; }
        public string CourseTitle { get; set; }
        public string Duration { get; set; }
        public string Description { get;set; }
        public string FilePath { get; set; }
        public decimal Price { get; set; }
        public bool  IsActive {  get; set; }
        [ForeignKey("Subject")]
        public Int64 SubjectID { get; set; }
        public  virtual Subject Subjects { get; set; }
        [ForeignKey("Category")]
        public Int64 CategoryID { get; set; }
        [ForeignKey("TrainingCompany")]
        public Int64 TrainingCompanyID { get; set; }
        public virtual TrainingCompany TrainingCompanies { get; set; }
        public virtual Category Category { get; set; }
        public virtual List<CoursePurchase> CoursePurchases { get; set; }
        public virtual List<CoursePurchaseDetail> CoursePurchaseDetails { get; set; }

    }
}
