using StudentRecordWebApp.Models;

namespace StudentRecordWebApp.Repositories
{
    public interface IStudentRepository
    {
        void AddStudent(Student student);
        void DeleteStudent(int rollNumber);
        void UpdateStudentMarks(Student student);
        List<Student> GetAllStudents();
        Student GetStudentByRollNumber(int rollNumber);
        void UpdateStudent(Student student);
    }
}
