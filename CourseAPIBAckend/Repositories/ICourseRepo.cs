using CourseAPIBAckend.Dtos;
using CourseAPIBAckend.Models;

namespace CourseAPIBAckend.Repositories
{
    public interface ICourseRepo
    {

        Task<List<CourseDisplayDto>> GetAll();
        Task<CourseDisplayDto> GetById(Int64 id); 
        Task<Course>  Insert(CourseCreateDto rec);    
        Task<bool> Update(CourseUpdateDto rec);
        Task<bool> Delete(Int64 id);

    }
}
