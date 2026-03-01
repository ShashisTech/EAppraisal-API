using EAppraisalAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace EAppraisalAPI.Controllers
{
    [Route("api/profile")]
    [ApiController]
    [Authorize] // Requires authentication
    public class UserProfileController : ControllerBase
    {
        private readonly EAppraisalDbContext _db;

        public UserProfileController(EAppraisalDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetProfile()
        {
            // Get username from JWT token
            var username = User.FindFirstValue(ClaimTypes.Name);
            if (string.IsNullOrEmpty(username))
                return Unauthorized();

            // Get user and employee info
            var user = await _db.Users
                .Include(u => u.Employees)
                .FirstOrDefaultAsync(u => u.Username == username);

            if (user == null)
                return NotFound();

            // Get employee record (if exists)
            var employee = await _db.Employees
                .Include(e => e.Department)
                .Include(e => e.ReportsToNavigation)
                .FirstOrDefaultAsync(e => e.UserId == user.UserId);

            var result = new
            {
                user.UserId,
                user.Username,
                user.Email,
                user.Role,
                user.IsLocked,
                Employee = employee == null ? null : new
                {
                    employee.EmployeeId,
                    employee.Address,
                    employee.City,
                    employee.PersonalPhone,
                    employee.Mobile,
                    employee.DateOfBirth,
                    employee.Gender,
                    employee.MaritalStatus,
                    employee.DateOfJoining,
                    employee.PassportNo,
                    employee.Pan,
                    employee.WorkExperience,
                    employee.ReportsTo,
                    ReportsToName = employee.ReportsToNavigation?.User?.Username,
                    employee.DepartmentId,
                    DepartmentName = employee.Department?.Name
                }
            };

            return Ok(result);
        }

    }
}
