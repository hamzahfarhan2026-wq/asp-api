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
        [HttpPost(Name = "createstudentapi")]
        public async Task<Student> CreateStudent(Student student)
        {
            // Id is database-generated (identity column); ignore any value sent by the client.
            student.Id = 0;

            var result = await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            return student;
        }

        [HttpPost("bulk", Name = "createstudentsbulkapi")]
        public async Task<ActionResult<List<Student>>> CreateStudents(List<Student> students)
        {
            if (students == null || students.Count == 0)
            {
                return BadRequest("At least one student is required.");
            }

            // Id is database-generated (identity column); ignore any value sent by the client.
            foreach (var student in students)
            {
                student.Id = 0;
            }

            await _context.Students.AddRangeAsync(students);
            await _context.SaveChangesAsync();

            return Ok(students);
        }

        [HttpGet("{id}", Name = "GetStudentByid")]
        public async Task<IActionResult> GetStudentById(int id)
        {
            var result = await _context.Students.FindAsync(id);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        [HttpPut("{id}", Name = "UpdateStudentById")]
        public async Task<ActionResult<Student>> UpdateStudentById(int id, Student student)
        {
            var result = await _context.Students.FindAsync(id);

            if (result == null)
            {
                return NotFound("Student not found");
            }

            result.Name = student.Name;
            result.email = student.email;
            result.studentstatus = student.studentstatus;

            await _context.SaveChangesAsync();

            return Ok(result);
        }

        [HttpDelete("{id}", Name = "DeleteStudentById")]
        public async Task<IActionResult> DeleteStudentById(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return NoContent();
        }

    }

}
