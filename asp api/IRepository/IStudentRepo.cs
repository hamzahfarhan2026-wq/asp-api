using asp_api.Model.Entity;

namespace asp_api.IRepository
{
    public interface IStudentRepo
    {
        public Task<List<Student>> GetStudent();

        public Task<Student?> GetStudentById(int id);

        public Task<Student> CreateStudent(Student student);

        public Task<List<Student>> CreateStudents(List<Student> students);

        public Task<Student?> UpdateStudent(int id, Student student);

        public Task<bool> DeleteStudent(int id);
    }
}
