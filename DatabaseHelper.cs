using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem2
{
    internal class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper(string conn)
        {
            connectionString = conn;
        }

        public void AddStudent(Student student)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query =
                    "INSERT INTO Students (FirstName, LastName, GroupId) VALUES (@fn, @ln, @gid)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@fn", student.FirstName);
                cmd.Parameters.AddWithValue("@ln", student.LastName);
                cmd.Parameters.AddWithValue("@gid", student.GroupId);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetStudents()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT StudentId, FirstName, LastName, GroupId FROM Students", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void DeleteStudent(int id)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Students WHERE StudentId=@id", conn);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateStudent(int id, Student student)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query =
                    "UPDATE Students SET FirstName=@fn, LastName=@ln, GroupId=@gid WHERE StudentId=@id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@fn", student.FirstName);
                cmd.Parameters.AddWithValue("@ln", student.LastName);
                cmd.Parameters.AddWithValue("@gid", student.GroupId);
                cmd.Parameters.AddWithValue("@id", id);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
