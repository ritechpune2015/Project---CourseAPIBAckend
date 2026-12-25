using AutoMapper;
using CourseAPIBAckend.Context;
using CourseAPIBAckend.Dtos;
using CourseAPIBAckend.Models;
using Microsoft.EntityFrameworkCore;

namespace CourseAPIBAckend.Repositories
{
    public class SubjectRepo : ISubjectRepo
    {
        CompanyContext cc;
        IMapper mapper;
        public SubjectRepo(CompanyContext cc,IMapper map)
        {
            this.cc = cc;
            this.mapper = map;
        }
        public async Task<bool> Delete(Int64 id)
        {
            var oldrec = this.cc.Subjects.Find(id);
            this.cc.Subjects.Remove(oldrec);
            await this.cc.SaveChangesAsync();
            return true;
        }

        public async Task<List<SubjectDisplayDto>> GetAll()
        {
            //var res =this.mapper.Map<List<CategoryDisplayDto>>(await this.cc.Categories.ToListAsync());
            //  return res;

            var res = from t in this.cc.Subjects
                      select new SubjectDisplayDto
                      {

                          SubjectID = t.SubjectID,
                          SubjectName= t.SubjectName,
                      };

            return await res.ToListAsync();
        }

        public async Task<SubjectDisplayDto> GetById(Int64 id)
        {

            var res = await (from t in this.cc.Subjects
                             where t.SubjectID == id
                             select new SubjectDisplayDto{ 
                               SubjectID = t.SubjectID,
                               SubjectName= t.SubjectName,
                             }).FirstOrDefaultAsync();
            return res;
        }

        public async Task<Subject> Insert(SubjectCreateDto rec)
        {
            var mrec = this.mapper.Map<Subject>(rec);
           await this.cc.Subjects.AddAsync(mrec);
            await this.cc.SaveChangesAsync();
            return mrec;
        }

        public async Task<bool> Update(SubjectUpdateDto rec)
        {
            var mrec= this.mapper.Map<Subject>(rec);  
            this.cc.Subjects.Update(mrec);
            await this.cc.SaveChangesAsync();
            return true;
        }
    }
}
