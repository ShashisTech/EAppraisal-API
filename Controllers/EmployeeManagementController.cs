using EAppraisalAPI.Dto;
using EAppraisalAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace EAppraisalAPI.Controllers
{
    [Route("api/employees")]
    [ApiController]
    public class EmployeeManagementController : ControllerBase
    {
        private readonly EAppraisalDbContext _db;

        public EmployeeManagementController(EAppraisalDbContext db)
        {
            _db = db;
        }

        private string HashPassword(string password)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        [HttpPost]
        public async Task<IActionResult> AddEmployee([FromBody] CreateEmployeeRequestDto req)
        {
            // Check for duplicate username
            if (await _db.Users.AnyAsync(u => u.Username == req.Username))
                return Conflict(new { error = "Username already exists." });

            // 1. Create User
            var user = new User
            {
                Username = req.Username,
                PasswordHash = HashPassword(req.Password),
                Email = req.Email,
                Role = req.Role,
                IsLocked = false,
                FailedLoginAttempts = 0
            };
            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            // 2. Create Employee with generated UserId
            var employee = new Employee
            {
                UserId = user.UserId,
                Address = req.Address,
                City = req.City,
                PersonalPhone = req.PersonalPhone,
                Mobile = req.Mobile,
                DateOfBirth = req.DateOfBirth,
                Gender = req.Gender,
                MaritalStatus = req.MaritalStatus,
                DateOfJoining = req.DateOfJoining,
                PassportNo = req.PassportNo,
                Pan = req.Pan,
                WorkExperience = req.WorkExperience,
                ReportsTo = req.ReportsTo,
                DepartmentId = req.DepartmentId
            };
            _db.Employees.Add(employee);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetEmployeeById), new { id = employee.EmployeeId }, employee);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetEmployeeById(int id)
        {
            var employee = await _db.Employees
                .Include(e => e.User)
                .Include(e => e.Department)
                .Include(e => e.ReportsToNavigation)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
                return NotFound();

            // Optionally, you can shape the response to exclude navigation properties or sensitive info
            var result = new
            {
                employee.EmployeeId,
                employee.UserId,
                Username = employee.User?.Username,
                Email = employee.User?.Email,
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
            };

            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateEmployee(int id, [FromBody] UpdateEmployeeRequestDto req)
        {
            var employee = await _db.Employees.FindAsync(id);
            if (employee == null)
                return NotFound();

            // Update allowed fields
            employee.Address = req.Address;
            employee.City = req.City;
            employee.PersonalPhone = req.PersonalPhone;
            employee.Mobile = req.Mobile;
            employee.DateOfBirth = req.DateOfBirth;
            employee.Gender = req.Gender;
            employee.MaritalStatus = req.MaritalStatus;
            employee.DateOfJoining = req.DateOfJoining;
            employee.PassportNo = req.PassportNo;
            employee.Pan = req.Pan;
            employee.WorkExperience = req.WorkExperience;
            employee.ReportsTo = req.ReportsTo;
            employee.DepartmentId = req.DepartmentId;

            await _db.SaveChangesAsync();

            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllEmployees()
        {
            var employees = await _db.Employees
                .Include(e => e.User)
                .Include(e => e.Department)
                .Include(e => e.ReportsToNavigation)
                .ToListAsync();

            var result = employees.Select(employee => new
            {
                employee.EmployeeId,
                employee.UserId,
                Username = employee.User?.Username,
                Email = employee.User?.Email,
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
            });

            return Ok(result);
        }

    }
}
