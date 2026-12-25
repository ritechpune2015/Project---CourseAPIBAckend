using CourseAPIBAckend.Dtos;
using CourseAPIBAckend.Models;

namespace CourseAPIBAckend.Repositories
{
    public interface ICategoryRepo
    {

        Task<List<CategoryDisplayDto>> GetAll();
        Task<CategoryDisplayDto> GetById(Int64 id); 
        Task<Category>  Insert(CategoryCreateDto category);    
        Task<bool> Update(CategoryUpdateDto category);
        Task<bool> Delete(Int64 id);

    }
}
