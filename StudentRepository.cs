using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;

namespace Week3_Prototype
{
    public class Student
    {
        public int StudentId { get; set; }
        public string FullName { get; set; }
        public string Course { get; set; }
        public int YearLevel { get; set; }

        public override string ToString()
        {
            return StudentId + " - " + FullName + " - " + Course + " - Year " + YearLevel;
        }
    }

    public static class StudentValidator
    {
        public static bool TryValidate(string name, string course, string yearText,
                                       out int year, out string error)
        {
            year = 0;
            error = "";

            if (string.IsNullOrWhiteSpace(name))
            {
                error = "Please enter the full name.";
                return false;
            }
            if (name.Trim().Length > 100)
            {
                error = "Name must be 100 letters or less.";
                return false;
            }
            if (string.IsNullOrWhiteSpace(course))
            {
                error = "Please choose a course.";
                return false;
            }
            if (course.Trim().Length > 20)
            {
                error = "Course must be 20 letters or less.";
                return false;
            }
            if (!int.TryParse(yearText, out year))
            {
                error = "Year level must be a number.";
                return false;
            }
            if (year < 1 || year > 4)
            {
                error = "Year level must be from 1 to 4.";
                return false;
            }
            return true;
        }
    }

    public class StudentRepository
    {
        private const string ConnectionString =
            @"Server=(localdb)\MSSQLLocalDB;Database=Week4Db;Integrated Security=true;TrustServerCertificate=true;";

        public bool Add(string name, string course, int year)
        {
            const string sql =
                "INSERT INTO Students (FullName, Course, YearLevel) VALUES (@name, @course, @year)";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name.Trim();
                cmd.Parameters.Add("@course", SqlDbType.NVarChar, 20).Value = course.Trim();
                cmd.Parameters.Add("@year", SqlDbType.Int).Value = year;

                conn.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public List<Student> GetAll()
        {
            var list = new List<Student>();
            const string sql =
                "SELECT StudentId, FullName, Course, YearLevel FROM Students ORDER BY StudentId";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Student
                        {
                            StudentId = reader.GetInt32(0),
                            FullName = reader.GetString(1),
                            Course = reader.GetString(2),
                            YearLevel = reader.GetInt32(3)
                        });
                    }
                }
            }
            return list;
        }

        public bool Update(int id, string name, string course, int year)
        {
            const string sql =
                "UPDATE Students SET FullName = @name, Course = @course, YearLevel = @year " +
                "WHERE StudentId = @id";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name.Trim();
                cmd.Parameters.Add("@course", SqlDbType.NVarChar, 20).Value = course.Trim();
                cmd.Parameters.Add("@year", SqlDbType.Int).Value = year;

                conn.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }

        public bool Delete(int id)
        {
            const string sql = "DELETE FROM Students WHERE StudentId = @id";

            using (var conn = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@id", SqlDbType.Int).Value = id;

                conn.Open();
                return cmd.ExecuteNonQuery() == 1;
            }
        }
    }
}