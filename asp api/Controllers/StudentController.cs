using asp_api.IServices;
using asp_api.Model.Entity;
using Microsoft.AspNetCore.Mvc;

namespace asp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: api/Student
        [HttpGet]
        public async Task<ActionResult<List<Student>>> GetStudent()
        {
            var result = await _studentService.GetStudent();

            return Ok(result);
        }

        // GET: api/Student/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudentById(int id)
        {
            var result = await _studentService.GetStudentById(id);

            if (result == null)
            {
                return NotFound();
            }

            return Ok(result);
        }

        // POST: api/Student
        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent(Student student)
        {
            var result = await _studentService.CreateStudent(student);

            return Ok(result);
        }

        // POST: api/Student/bulk
        [HttpPost("bulk")]
        public async Task<ActionResult<List<Student>>> CreateStudents(List<Student> students)
        {
            if (students == null || students.Count == 0)
            {
                return BadRequest("At least one student is required.");
            }

            var result = await _studentService.CreateStudents(students);

            return Ok(result);
        }

        // PUT: api/Student/5
        [HttpPut("{id}")]
        public async Task<ActionResult<Student>> UpdateStudentById(int id, Student student)
        {
            var result = await _studentService.UpdateStudent(id, student);

            if (result == null)
            {
                return NotFound("Student not found");
            }

            return Ok(result);
        }

        // DELETE: api/Student/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudentById(int id)
        {
            var deleted = await _studentService.DeleteStudent(id);

            if (!deleted)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
