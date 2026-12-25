using AutoMapper;
using CourseAPIBAckend.Context;
using CourseAPIBAckend.Dtos;
using CourseAPIBAckend.Models;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;

namespace CourseAPIBAckend.Repositories
{
    public class CategoryRepo : ICategoryRepo
    {
        CompanyContext cc;
        IMapper mapper;
        public CategoryRepo(CompanyContext cc,IMapper map)
        {
            this.cc = cc;
            this.mapper = map;
        }
        public async Task<bool> Delete(Int64 id)
        {
            var oldrec = await this.cc.Categories.FindAsync(id);
            this.cc.Categories.Remove(oldrec);
            await this.cc.SaveChangesAsync();
            return true;
        }

        public async Task<List<CategoryDisplayDto>> GetAll()
        {
            //var res =this.mapper.Map<List<CategoryDisplayDto>>(await this.cc.Categories.ToListAsync());
            //  return res;

            var res = from t in this.cc.Categories
                      select new CategoryDisplayDto
                      {

                          CategoryID = t.CategoryID,
                          CategoryName= t.CategoryName,
                      };

            return await res.ToListAsync();
        }

        public async Task<CategoryDisplayDto> GetById(Int64 id)
        {

            var res = await (from t in this.cc.Categories
                       where t.CategoryID == id
                       select new CategoryDisplayDto { 
                        CategoryID= t.CategoryID,
                        CategoryName= t.CategoryName,
                       }).FirstOrDefaultAsync();
            return res;

        }

        public async Task<Category> Insert(CategoryCreateDto category)
        {
            var mrec = this.mapper.Map<Category>(category);
           await this.cc.Categories.AddAsync(mrec);
            await this.cc.SaveChangesAsync();
            return mrec;
        }

        public async Task<bool> Update(CategoryUpdateDto category)
        {
            
            var mrec= this.mapper.Map<Category>(category);  
            this.cc.Categories.Update(mrec);
            await this.cc.SaveChangesAsync();
            return true;
        }
    }
}
