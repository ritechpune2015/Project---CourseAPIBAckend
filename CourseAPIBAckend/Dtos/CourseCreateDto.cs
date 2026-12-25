namespace CourseAPIBAckend.Dtos
{
    public class CourseCreateDto
    {
        public string CourseTitle { get; set; }
        public string Duration { get; set; }
        public string Description { get; set; }
        public Int64 SubjectID { get; set; }
        public Int64 CategoryID { get; set; }
        public string FilePath { get; set; }
        public decimal Price { get; set; }
        public Int64 TrainingCompanyID { get; set; }
        public bool IsActive { get; set; }
    }
}
