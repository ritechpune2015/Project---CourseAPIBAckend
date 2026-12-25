using CourseAPIBAckend.Context;
using CourseAPIBAckend.Dtos;
using CourseAPIBAckend.Models;
using CourseAPIBAckend.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace CourseAPIBAckend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseAPIController : ControllerBase
    {
        ICourseRepo repo;
        public CourseAPIController(ICourseRepo repo)
        {
            this.repo=repo;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var res = await this.repo.GetAll();
            if (res == null)
                return NotFound("No Record Found!");
            return Ok(res);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAll(Int64 id)
        {
            var res = await this.repo.GetById(id);
            if (res == null)
                return NotFound("No Record Found!");
            return Ok(res);

        }

        [HttpPost]
        public async Task<IActionResult> Create(CourseCreateDto rec)
        {

            var res = await this.repo.Insert(rec);
            if (res != null)
                return Ok(res);
            return BadRequest("Can Not Be Created!");
        }


        [HttpPut]
        public async Task<IActionResult> Update(CourseUpdateDto rec)
        {
            
            var res = await this.repo.Update(rec);
            if (res)
                return Ok("Record Updated!");
            return BadRequest("Can Not Be Created!");
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Int64 id)
        {

            if (id<=0)
                return BadRequest("Invalid ID");

            var res = await this.repo.Delete(id);
             if(res)
               return Ok("Record Deleted!");

            return BadRequest("Can Not Delete!");
        }
    }
}
