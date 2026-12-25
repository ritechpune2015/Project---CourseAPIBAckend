using CourseAPIBAckend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;

namespace CourseAPIBAckend.Context
{
    public class CompanyContext:DbContext
    {
        public CompanyContext(DbContextOptions<CompanyContext> opt) : base(opt) { }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Subject> Subjects { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<CoursePurchase>CoursePurchases { get; set; }
        public DbSet<CoursePurchaseDetail> CoursePurchaseDetails { get; set; }
        public DbSet<TrainingCompany> TrainingCompanies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        
            modelBuilder.Entity<Category>().HasData(
                new Category()
                {
                    CategoryID = 1,
                    CategoryName = "Programming"
                },
                new Category()
                {
                    CategoryID = 2,
                    CategoryName = "General "
                },
                new Category()
                {
                    CategoryID = 3,
                    CategoryName = "Testing"
                }
                );

            modelBuilder.Entity<Course>().HasData(
                new Course()
                {
                    CourseID = 1,
                    CourseTitle = "Dotnet",
                    Description = "Web development",
                    Duration = "2",
                    Price = 3000,
                    FilePath = " ",
                    IsActive = true,
                    CategoryID = 1,
                    SubjectID = 1,
                    TrainingCompanyID = 1

                },
                new Course()
                {
                    CourseID = 2,
                    CourseTitle = "Selenium",
                    Description = "software testing",
                    Duration = "2",
                    Price = 3000,
                    FilePath = " ",
                    IsActive = true,
                    CategoryID = 3,
                    SubjectID = 2,
                    TrainingCompanyID = 1

                }
                );

            modelBuilder.Entity<Subject>().HasData(
                new Subject()
                {
                    SubjectID = 1, SubjectName = "C#",
                },
               new Subject()
               {
                   SubjectID = 2, SubjectName = "Testing"
               }
               );


            modelBuilder.Entity<TrainingCompany>().HasData(
            new TrainingCompany()
            {
                TrainingCompanyID = 1,
                TrainingCompanyName = "RI-Tech",
                EmailID = "ritech@gmail.com",
                MobileNo = "5745845745",
                Address = "Akurdi,Pune"

            }
            );


            modelBuilder.Entity<User>().HasData(
            new User()
            {
             UserID = 1,
             FirstName= "Pankaj",
             LastName = "Patil",
             EmailID = "pankaj@gmail.com",
             MobileNo = "7654323468",
             Password = "abcd"
            }
            );





        }

    }
}
