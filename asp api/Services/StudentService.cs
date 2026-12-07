using asp_api.IRepository;
using asp_api.IServices;
using asp_api.Model.Entity;

namespace asp_api.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepo _studentRepo;

        public StudentService(IStudentRepo studentRepo)
        {
            _studentRepo = studentRepo;
        }

        public async Task<List<Student>> GetStudent()
        {
            return await _studentRepo.GetStudent();
        }

        public async Task<Student?> GetStudentById(int id)
        {
            return await _studentRepo.GetStudentById(id);
        }

        public async Task<Student> CreateStudent(Student student)
        {
            return await _studentRepo.CreateStudent(student);
        }

        public async Task<List<Student>> CreateStudents(List<Student> students)
        {
            return await _studentRepo.CreateStudents(students);
        }

        public async Task<Student?> UpdateStudent(int id, Student student)
        {
            return await _studentRepo.UpdateStudent(id, student);
        }

        public async Task<bool> DeleteStudent(int id)
        {
            return await _studentRepo.DeleteStudent(id);
        }
    }
}
