namespace LeaveManagementSystem.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string Name { get; set; }
        public bool isActive { get; set; }
        public string Role { get; set; }

        public int LeavesTaken { get; set; } 
    }
}
