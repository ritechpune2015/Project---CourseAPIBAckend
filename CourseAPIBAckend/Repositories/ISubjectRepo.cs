using CourseAPIBAckend.Dtos;
using CourseAPIBAckend.Models;

namespace CourseAPIBAckend.Repositories
{
    public interface ISubjectRepo
    {

        Task<List<SubjectDisplayDto>> GetAll();
        Task<SubjectDisplayDto> GetById(Int64 id); 
        Task<Subject>  Insert(SubjectCreateDto category);    
        Task<bool> Update(SubjectUpdateDto category);
        Task<bool> Delete(Int64 id);

    }
}
