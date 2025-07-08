using Microsoft.Data.SqlClient;
using StudentRecordWebApp.Models;
using System.Data;


namespace StudentRecordWebApp.Repositories
{
    public class StudentRepository : IStudentRepository
    {
        private readonly string _connectionString;

        public StudentRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnStrMVC");
        }

        public void AddStudent(Student student)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("AddStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@Name", student.Name);
                cmd.Parameters.AddWithValue("@Maths", student.Maths);
                cmd.Parameters.AddWithValue("@Physics", student.Physics);
                cmd.Parameters.AddWithValue("@Chemistry", student.Chemistry);
                cmd.Parameters.AddWithValue("@English", student.English);
                cmd.Parameters.AddWithValue("@Programming", student.Programming);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateStudentMarks(Student student)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("UpdateStudentMarks", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@RollNumber", student.RollNumber);
                cmd.Parameters.AddWithValue("@Maths", student.Maths);
                cmd.Parameters.AddWithValue("@Physics", student.Physics);
                cmd.Parameters.AddWithValue("@Chemistry", student.Chemistry);
                cmd.Parameters.AddWithValue("@English", student.English);
                cmd.Parameters.AddWithValue("@Programming", student.Programming);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteStudent(int rollNumber)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("DeleteStudent", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@RollNumber", rollNumber);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public List<Student> GetAllStudents()
        {
            List<Student> students = new List<Student>();

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("GetAllStudents", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    students.Add(new Student
                    {
                        
                        RollNumber = Convert.ToInt32(reader["RollNumber"]),
                        Name = reader["Name"].ToString(),
                        Password = reader["Password"].ToString(),
                        Maths = Convert.ToInt32(reader["Maths"]),
                        Physics = Convert.ToInt32(reader["Physics"]),
                        Chemistry = Convert.ToInt32(reader["Chemistry"]),
                        English = Convert.ToInt32(reader["English"]),
                        Programming = Convert.ToInt32(reader["Programming"]),
                        IsActive = Convert.ToBoolean(reader["IsActive"])
                    });
                }
            }

            return students;
        }

        public Student GetStudentByRollNumber(int rollNumber)
        {
            Student student = null;

            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand("GetStudentByRollNumber", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@RollNumber", rollNumber);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    student = new Student
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        RollNumber = Convert.ToInt32(reader["RollNumber"]),
                        Name = reader["Name"].ToString(),
                        Maths = Convert.ToInt32(reader["Maths"]),
                        Physics = Convert.ToInt32(reader["Physics"]),
                        Chemistry = Convert.ToInt32(reader["Chemistry"]),
                        English = Convert.ToInt32(reader["English"]),
                        Programming = Convert.ToInt32(reader["Programming"]),
                        IsActive = Convert.ToBoolean(reader["IsActive"])
                    };
                }
            }

            return student;
        }
        public void UpdateStudent(Student student)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            {
                SqlCommand cmd = new SqlCommand(@"UPDATE Students SET IsActive = @IsActive WHERE RollNumber = @RollNumber", con);
                cmd.Parameters.AddWithValue("@RollNumber", student.RollNumber);
                cmd.Parameters.AddWithValue("@IsActive", student.IsActive);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}



