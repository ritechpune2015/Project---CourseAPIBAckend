using AutoMapper;
using CourseAPIBAckend.Context;
using CourseAPIBAckend.Dtos;
using CourseAPIBAckend.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseAPIBAckend.Repositories
{
    public class CourseRepo : ICourseRepo
    {
        CompanyContext cc;
        IMapper mapper;
        public CourseRepo(CompanyContext cc, IMapper map)
        {
            this.cc = cc;
            this.mapper = map;
        }
        public async Task<bool> Delete(Int64 id)
        {
            var oldrec = this.cc.Courses.Find(id);
            this.cc.Courses.Remove(oldrec);
            await this.cc.SaveChangesAsync();
            return true;
        }

        public async Task<List<CourseDisplayDto>> GetAll()
        {
            var res = from t in this.cc.Courses
                      select new CourseDisplayDto
                      {

                         CourseID = t.CourseID,
                          CourseTitle = t.CourseTitle,
                          Duration = t.Duration,
                          Description = t.Description,
                          FilePath = t.FilePath,
                          Price = t.Price,
                          IsActive = t.IsActive,
                          CategoryName=t.Category.CategoryName,
                          SubjectName =t.Subjects.SubjectName,
                      };

            return await res.ToListAsync();
        }

        public async Task<CourseDisplayDto> GetById(Int64 id)
        {
            var res = await (from t in this.cc.Courses
                             where t.CourseID == id
                             select new CourseDisplayDto
                             {
                                 CourseID = t.CourseID,
                                 CourseTitle = t.CourseTitle,
                                 Duration = t.Duration,
                                 Description = t.Description,
                                 FilePath = t.FilePath,
                                 Price = t.Price,
                                 IsActive = t.IsActive,
                                 CategoryName=t.Category.CategoryName,
                                 SubjectName=t.Subjects.SubjectName
                             }).FirstOrDefaultAsync();
            return res;
        }

        public async Task<Course> Insert(CourseCreateDto rec)
        {
            var mrec = this.mapper.Map<Course>(rec);
            await this.cc.Courses.AddAsync(mrec);
            await this.cc.SaveChangesAsync();
            return mrec;
        }

        public async Task<bool> Update(CourseUpdateDto rec)
        {
            var mrec =  this.mapper.Map<Course>(rec);
            this.cc.Courses.Update(mrec);
            await this.cc.SaveChangesAsync();
            return true;
        }
    }
}
