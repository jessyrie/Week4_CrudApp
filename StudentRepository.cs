using Microsoft.Data.SqlClient;
using System.Data;


namespace Week4_CrudApp
{
    public class StudentRepository
    {
        private readonly string _connectionString =
    @"Data Source=(LocalDB)\MSSQLLocalDB;Database=SchoolDB;Trusted_Connection=True;";




        public int AddStudent(string fullName, string course, int yearLevel)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = @"INSERT INTO Students (FullName, Course, YearLevel)
                               VALUES (@FullName, @Course, @YearLevel);
                               SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Course", course);
                cmd.Parameters.AddWithValue("@YearLevel", yearLevel);

                conn.Open();
                object? result = cmd.ExecuteScalar();
                return Convert.ToInt32(result);
            }
        }

        public DataTable GetAllStudents()
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "SELECT * FROM Students ORDER BY FullName";
                SqlDataAdapter adapter = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                return dt;
            }
        }

        public bool UpdateStudent(int studentId, string fullName, string course, int yearLevel)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = @"UPDATE Students 
                               SET FullName = @FullName, Course = @Course, YearLevel = @YearLevel
                               WHERE StudentId = @StudentId";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@FullName", fullName);
                cmd.Parameters.AddWithValue("@Course", course);
                cmd.Parameters.AddWithValue("@YearLevel", yearLevel);
                cmd.Parameters.AddWithValue("@StudentId", studentId);

                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows == 1;
            }
        }

        public bool DeleteStudent(int studentId)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                string sql = "DELETE FROM Students WHERE StudentId = @StudentId";

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@StudentId", studentId);

                conn.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
        }
    }
}
