using StudentRecordWebApp.Models;

namespace StudentRecordWebApp.Services
{
    public interface IStudentService
    {
        void AddStudent(Student student);
        void UpdateStudentMarks(Student student);
        void DeleteStudent(int rollNumber);
        List<Student> GetAllStudents();
        Student GetStudentByRollNumber(int rollNumber);
        void UpdateStudent(Student student);
    }
}
