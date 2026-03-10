using EmployeeTaskManagement.Data;
using EmployeeTaskManagement.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using MySqlConnector;
using System.Linq;


namespace EmployeeTaskManagement.Controllersc
{
    [ApiController]
    [Route("api/[controller]")]
    public class EmployeeController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        public EmployeeController(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // GET: api/employee
        [HttpGet]
        public IActionResult GetAllEmployees()
        {
            List<Employee> employees = new List<Employee>();
            string connectstring = _configuration.GetConnectionString("DefaultConnection");
            using(MySqlConnection conn = new MySqlConnection(connectstring))
            {
                string query = "Select Id, Name, Email, IsActive FROM Employees ";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                conn.Open();
                MySqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read()) 
                {
                    Employee emp = new Employee
                    {
                        Id = Convert.ToInt32(reader["id"]),
                        Name = reader["name"].ToString(),
                        Email = reader["email"].ToString(),
                        IsActive = Convert.ToBoolean(reader["IsActive"])

                    };
                    employees.Add(emp);
                }

                
            }
            return Ok(employees);

        }
        // POST: api/employee
        [HttpPost]
        public IActionResult AddEmployee([FromBody] Employee employee)
        {
            string connectstring = _configuration.GetConnectionString("DefaultConnection");
            using (MySqlConnection conn = new MySqlConnection(connectstring))
            {
                string query = "INSERT INTO Employees (Name, Email, IsActive) VALUES (@Name, @Email, @IsActive)";
                MySqlCommand cmd = new MySqlCommand(query,conn);
                cmd.Parameters.AddWithValue("@Name", employee.Name);
                cmd.Parameters.AddWithValue("@Email", employee.Email);
                cmd.Parameters.AddWithValue("@IsActive", employee.IsActive);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
                return Ok(employee);
        }
        //// PUT: api/employee/1
        [HttpPut("{id}")]
        public IActionResult UpdateEmployee(int id, [FromBody] Employee employee)
        {
            string connectstring = _configuration.GetConnectionString("DefaultConnection");
            using (MySqlConnection conn = new MySqlConnection(connectstring)) 
            { 
                string query= "UPDATE Employees SET Name=@Name, Email=@Email, IsActive=@IsActive WHERE Id=@Id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id",employee.Id);
                cmd.Parameters.AddWithValue("@Name", employee.Name);
                cmd.Parameters.AddWithValue("@Email", employee.Email);
                cmd.Parameters.AddWithValue("@IsActive", employee.IsActive);
                conn.Open();
                cmd.ExecuteNonQuery();

            }
            return Ok(employee);
        }
        //// DELETE: api/employee/1
        //[HttpDelete("{id}")]
        //public IActionResult DeleteEmployee(int id)
        //{
        //    var employee = _context.Employees.FirstOrDefault(e => e.Id == id);

        //    if (employee == null)
        //    {
        //        return NotFound("Employee not found");
        //    }

        //    employee.IsActive = false;
        //    _context.SaveChanges();

        //    return Ok("Employee soft deleted successfully");
        //}
        [HttpGet("{id}")]
        public IActionResult GetEmployeeById(int id)
        {
            string connectionString = _configuration.GetConnectionString("DefaultConnection");

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                string query = "SELECT Id, Name, Email, IsActive FROM Employees WHERE Id = @Id";

                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", id);

                conn.Open();

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    Employee employee = new Employee
                    {
                        Id = Convert.ToInt32(reader["Id"]),
                        Name = reader["Name"].ToString(),
                        Email = reader["Email"].ToString(),
                        IsActive = Convert.ToBoolean(reader["IsActive"])
                    };

                    return Ok(employee);
                }
            }

            return NotFound();
        }
    }
}
