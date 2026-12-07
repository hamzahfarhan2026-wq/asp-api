using asp_api.Data;
using asp_api.IRepository;
using asp_api.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace asp_api.Repository
{
    public class StudentRepo : IStudentRepo
    {
        private readonly applicationDbContext _context;

        public StudentRepo(applicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Student>> GetStudent()
        {
            return await _context.Students.ToListAsync();
        }

        public async Task<Student?> GetStudentById(int id)
        {
            return await _context.Students.FindAsync(id);
        }

        public async Task<Student> CreateStudent(Student student)
        {
            // Id is database-generated (identity column); ignore any value sent by the client.
            student.Id = 0;

            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            return student;
        }

        public async Task<List<Student>> CreateStudents(List<Student> students)
        {
            // Id is database-generated (identity column); ignore any value sent by the client.
            foreach (var student in students)
            {
                student.Id = 0;
            }

            await _context.Students.AddRangeAsync(students);
            await _context.SaveChangesAsync();

            return students;
        }

        public async Task<Student?> UpdateStudent(int id, Student student)
        {
            var existing = await _context.Students.FindAsync(id);

            if (existing == null)
            {
                return null;
            }

            existing.Name = student.Name;
            existing.email = student.email;
            existing.studentstatus = student.studentstatus;

            await _context.SaveChangesAsync();

            return existing;
        }

        public async Task<bool> DeleteStudent(int id)
        {
            var student = await _context.Students.FindAsync(id);

            if (student == null)
            {
                return false;
            }

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
