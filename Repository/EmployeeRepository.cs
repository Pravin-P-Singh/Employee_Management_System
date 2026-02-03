using Employee_Management.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Employee_Management.Repository
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DbConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DbConnection' not found.");
        }

        public List<Employee> GetAll()
        {
            List<Employee> employees = new();

            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_GetEmployees", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                employees.Add(new Employee
                {
                    EmployeeId = dr.GetInt32("EmployeeId"),
                    Name = dr.GetString("Name"),
                    Email = dr.GetString("Email"),
                    Salary = dr.GetDecimal("Salary"),
                    IsActive = dr.GetBoolean("IsActive")
                });
            }

            return employees;
        }

        public List<Employee> GetDeleted()
        {
            List<Employee> employees = new();

            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_GetDeletedEmployees", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            con.Open();
            using SqlDataReader dr = cmd.ExecuteReader();

            while (dr.Read())
            {
                employees.Add(new Employee
                {
                    EmployeeId = dr.GetInt32("EmployeeId"),
                    Name = dr.GetString("Name"),
                    Email = dr.GetString("Email"),
                    Salary = dr.GetDecimal("Salary"),
                    IsActive = dr.GetBoolean("IsActive")
                });
            }

            return employees;
        }

        public void Add(Employee employee)
        {
            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_AddEmployee", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@Name", employee.Name);
            cmd.Parameters.AddWithValue("@Email", employee.Email);
            cmd.Parameters.AddWithValue("@Salary", employee.Salary);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Update(Employee employee)
        {
            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_UpdateEmployee", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@EmployeeId", employee.EmployeeId);
            cmd.Parameters.AddWithValue("@Name", employee.Name);
            cmd.Parameters.AddWithValue("@Email", employee.Email);
            cmd.Parameters.AddWithValue("@Salary", employee.Salary);

            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void SoftDelete(int id)
        {
            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_SoftDeleteEmployee", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@EmployeeId", id);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void Restore(int id)
        {
            using SqlConnection con = new(_connectionString);
            using SqlCommand cmd = new("sp_RestoreEmployee", con)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.AddWithValue("@EmployeeId", id);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
