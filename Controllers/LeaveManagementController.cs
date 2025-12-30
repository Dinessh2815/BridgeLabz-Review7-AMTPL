using LeaveManagementSystem.Data;
using LeaveManagementSystem.Models;
using Microsoft.AspNetCore.Mvc;

namespace LeaveManagementSystem.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LeaveManagementController : Controller
    {
        private readonly AppDbContext _context;

        public LeaveManagementController(AppDbContext context)
        {
            _context = context;
        }

        [HttpPost("request")]
        public IActionResult RequestLeave(LeaveRequest leaveRequest)
        {
            int empId = leaveRequest.EmployeeId;

            Employee tempEmployee = _context.Employees.FirstOrDefault(e => e.EmployeeId == empId);

            if (tempEmployee == null || !tempEmployee.isActive)
            {
                return BadRequest("Inactive or non-existing employees cannot request leave.");
            }

            if (leaveRequest.FromDate > leaveRequest.ToDate)
            {
                return BadRequest("Invalid date range for leave request.");
            }

            if (tempEmployee.isActive)
            {
                return Ok("Active employees cannot request leave. as employee is already on leave");
            }


            leaveRequest.Status = "Pending";
            tempEmployee.isActive = false;
            tempEmployee.LeavesTaken += (leaveRequest.ToDate - leaveRequest.FromDate).Days + 1;
            _context.LeaveRequests.Add(leaveRequest);

            _context.SaveChanges();
            return Ok("Leave request submitted successfully!");
        }

        [HttpGet("view")]
        public IActionResult ViewLeaveRequests(int id)
        {
            Employee employee = _context.Employees.FirstOrDefault(e => e.EmployeeId == id);
            if(employee == null)
            {
                return Ok("Employee not found.");
            }

            if (employee.Role == "Manager")
            {
                var pendingRequests = _context.LeaveRequests.Where(e => e.Status == "Pending").ToList();
                return Ok(pendingRequests);
            }
            else if (employee.Role == "HR")
            {
                var allRequests = _context.LeaveRequests.ToList();
                return Ok($"{allRequests} Leave taken : {employee.LeavesTaken}" );
            }
            else
            {
                var employeeRequests = _context.LeaveRequests.Where(lr => lr.EmployeeId == id).ToList();
                return Ok(employeeRequests);
            }
        }

        [HttpPut("approve")]
        public IActionResult ApproveLeave(int leaveRequestId, string decision)
        {
            var leaveRequest = _context.LeaveRequests.FirstOrDefault(lr => lr.LeaveRequestId == leaveRequestId);

            if (leaveRequest == null)
            {
                return NotFound("Leave request not found.");
            }

            int emptId = leaveRequest.EmployeeId;
            Employee tempEmployee = _context.Employees.FirstOrDefault(e => e.EmployeeId == emptId);

            if (tempEmployee == null)
            {
                return NotFound("Employee not found.");
            }

            if (tempEmployee.Role == "Manager")
            {
                leaveRequest.Status = decision;
                _context.SaveChanges();
                if (decision == "Approved")
                {
                    return Ok($"Leave request {decision.ToLower()} successfully.");
                }
                else
                {
                    tempEmployee.LeavesTaken -= (leaveRequest.ToDate - leaveRequest.FromDate).Days + 1;
                    return Ok($"Leave request {decision.ToLower()}.");
                }
            }
            else
            {
                return Ok("Only managers can approve or reject leave requests.");
            }
        }

        [HttpPut("cancel")]
        public IActionResult CancelLeave(int leaveRequestId)
        {
          
            var leaveRequest = _context.LeaveRequests.FirstOrDefault(lr => lr.LeaveRequestId == leaveRequestId);

            int emptId = leaveRequest.EmployeeId;

            Employee tempEmployee = _context.Employees.FirstOrDefault(e => e.EmployeeId == emptId);

            if(tempEmployee.EmployeeId == leaveRequest.EmployeeId)
            {
                if (leaveRequest == null)
                {
                    return NotFound("Leave request not found.");
                }
                leaveRequest.Status = "Cancelled";
                tempEmployee.isActive = false;
                tempEmployee.LeavesTaken -= (leaveRequest.ToDate - leaveRequest.FromDate).Days + 1;
                _context.SaveChanges();
                return Ok("Leave request cancelled successfully.");
            }

            else
            {
                return Ok("Only the employee who requested the leave can cancel it.");
            }
            
        }
    }
}
