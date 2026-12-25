using System.Reflection.Metadata.Ecma335;

namespace CourseAPIBAckend.Dtos
{
    public class CourseDisplayDto
    {
        public Int64 CourseID { get; set; }
        public string CourseTitle { get; set; }
        public string Duration { get; set; }
        public string Description { get; set; }
        public string FilePath { get; set; }
        public string CategoryName { get; set; }
        public string SubjectName { get; set; }
        public decimal Price { get; set; }
        public bool IsActive { get; set; }
    }
}
