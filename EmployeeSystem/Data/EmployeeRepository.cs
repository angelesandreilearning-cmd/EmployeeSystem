using EmployeeSystem.Model;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeSystem.Data
{
    
    public class EmployeeRepository
    {
        private readonly string _connectionString;

        public EmployeeRepository()
        {
            _connectionString = ConfigurationManager.ConnectionStrings["EmployeeDB"].ConnectionString;
        }

        public IEnumerable<Employee> GetEmployees() { 
        
            var employees = new List<Employee>();
            using (var conn = new SqlConnection(_connectionString))
            using (var comm = new SqlCommand("Select * From tbl_employee", conn))
            {
                conn.Open();

                using (var reader = comm.ExecuteReader())
                {
                    while (reader.Read()) { 
                      employees.Add(new Employee(){ 
                      EmployeeID = Convert.ToInt32(reader["EmployeeID"].ToString()),
                      EmployeeCode = reader["EmployeeCode"].ToString(),
                      LastName = reader["LastName"].ToString(),
                      FirstName = reader["FirstName"].ToString(),
                      MiddleName = reader["MiddleName"].ToString(),
                      Birthdate = Convert.ToDateTime(reader["Birthdate"].ToString()),
                      Email = reader["Email"].ToString(),
                      Phone = reader["Phone"].ToString(),
                        Department = reader["Department"].ToString(),
                        DateHired = Convert.ToDateTime(reader["DateHired"].ToString()),
                        isActive = Convert.ToBoolean(reader["isActive"].ToString())

                      });
                    }
                }
            }

            return employees;
        
        }
      
    }
}
