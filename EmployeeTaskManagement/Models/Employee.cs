namespace EmployeeTaskManagement.Models
{
    public class Employee
    {
        public int Id { get; set; }  // Primary Key
        public string? Name { get; set; } // Employee NAme
        public string? Email { get; set; } // Employee Email
        public bool IsActive { get; set; } //Active or Not
    }
}
