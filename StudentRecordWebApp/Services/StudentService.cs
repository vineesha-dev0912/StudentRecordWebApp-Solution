using StudentRecordWebApp.Models;
using StudentRecordWebApp.Repositories;

namespace StudentRecordWebApp.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public void AddStudent(Student student)
        {
            _studentRepository.AddStudent(student);
        }

        public void UpdateStudentMarks(Student student)
        {
            _studentRepository.UpdateStudentMarks(student);
        }

        public void DeleteStudent(int rollNumber)
        {
            _studentRepository.DeleteStudent(rollNumber);
        }

        public List<Student> GetAllStudents()
        {
            return _studentRepository.GetAllStudents();
        }

        public Student GetStudentByRollNumber(int rollNumber)
        {
            return _studentRepository.GetStudentByRollNumber(rollNumber);
        }
        public void UpdateStudent(Student student) // 🔄 support toggle
        {
            _studentRepository.UpdateStudent(student);
        }

    }
}
