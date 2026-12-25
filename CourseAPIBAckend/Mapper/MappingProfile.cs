using AutoMapper;
using CourseAPIBAckend.Dtos;
using CourseAPIBAckend.Models;

namespace CourseAPIBAckend.Mapper
{
    public class MappingProfile:Profile
    {
        public MappingProfile() {
            
            CreateMap<Category, CategoryCreateDto>().ReverseMap();
            CreateMap<Category, CategoryUpdateDto>().ReverseMap();
            
            CreateMap<Course,CourseCreateDto>().ReverseMap();
            CreateMap<Course, CourseUpdateDto>().ReverseMap();

            CreateMap<Subject, SubjectCreateDto>().ReverseMap();
            CreateMap<Subject, SubjectUpdateDto>().ReverseMap();
            

        }
    }
}
