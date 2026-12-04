using asp_api.Data;
using asp_api.Model.Entity;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.Reflection.Metadata.Ecma335;

namespace asp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly  applicationDbContext _context ;
        public StudentController(applicationDbContext context)
        {
            _context = context;
        }


        [HttpGet (Name = "getstudentlistapi")]
        public async Task<List<Student>> GetStudent()
            {
            var result = await _context.Students.ToListAsync();

            return result;
        }
        [HttpPost(Name = "getstudentlistapi")]
        public async Task<Student> CreateStudent(Student student)
        {
            var result = await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            return student;
        }
    }

}
