using EAppraisalAPI.Dto;
using EAppraisalAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

using Microsoft.AspNetCore.Authorization;
using EAppraisalAPI.Dto;
using EAppraisalAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EAppraisalAPI.Controllers
{
    //[Route("api/[controller]")]
    [Route("api/appraisals")]
    [ApiController]
    public class AppraisalManagementController : ControllerBase
    {
        private readonly EAppraisalDbContext _db;

        public AppraisalManagementController(EAppraisalDbContext db)
        {
            _db = db;
        }

        [HttpGet("upcoming")]
        [Authorize(Roles = "HR,Manager")]
        public async Task<IActionResult> GetUpcomingAppraisals()
        {
            var username =  User.FindFirstValue(ClaimTypes.Name); //"Umesh";
            var role = User.FindFirstValue(ClaimTypes.Role); //"Manager";

            if (string.IsNullOrEmpty(role) || (role != "HR" && role != "Manager"))
                return Forbid();

            IQueryable<EAppraisalAPI.Models.Appraisal> query = _db.Appraisals
                .Include(a => a.Employee)
                    //.ThenInclude(e => e.User)
                .Include(a => a.Employee.Department)
                .Where(a => a.NextAppraisalDate != null
                            && a.NextAppraisalDate > DateTime.Now
                            && a.Status != "Completed");

            // If Manager, filter to only their subordinates
            if (role == "Manager")
            {
                var manager = await _db.Employees
                    //.Include(e => e.User)
                    .FirstOrDefaultAsync(e => e.User.Username == username);

                if (manager == null)
                    return Unauthorized();

                query = query.Where(a => a.ManagerId == manager.EmployeeId);
            }

            if (role == "HR")
            {
                var hr = await _db.Employees
                    //.Include(e => e.User)
                    .FirstOrDefaultAsync(e => e.User.Username == username);

                if (hr == null)
                    return Unauthorized();

                query = query.Where(a => a.Hrid == hr.EmployeeId);
            }

            var result = await query.Select(a => new
            {
                a.AppraisalId,
                EmployeeId = a.Employee != null ? a.Employee.EmployeeId : 0,
                EmployeeName = a.Employee != null && a.Employee.User != null ? a.Employee.User.Username : null,
                Department = a.Employee != null && a.Employee.Department != null ? a.Employee.Department.Name : null,
                NextAppraisalDate = a.NextAppraisalDate,
                Status = a.Status,
                ManagerId = a.ManagerId
            }).ToListAsync();

            return Ok(result);
        }

        [HttpPost("assign")]
        [Authorize(Roles = "HR")]
        public async Task<IActionResult> AssignAppraisalToManager([FromBody] AssignAppraisalRequestDto req)
        {
            // Validate Employee
            var employee = await _db.Employees.FindAsync(req.EmployeeId);
            if (employee == null)
                return NotFound(new { error = "Employee not found." });

            // Validate Manager and ensure role is "Manager"
            var manager = await _db.Employees
                .Include(e => e.User)
                .FirstOrDefaultAsync(e => e.EmployeeId == req.ManagerId && e.User.Role == "Manager");
            if (manager == null)
                return NotFound(new { error = "Manager not found or not a manager." });

            // Validate HR
            var hr = await _db.Employees.FirstOrDefaultAsync(u => u.EmployeeId == req.HRId && u.User.Role == "HR");
            if (hr == null)
                return NotFound(new { error = "HR not found." });

            // Create new Appraisal
            var appraisal = new Appraisal
            {
                EmployeeId = req.EmployeeId,
                ManagerId = req.ManagerId,
                Hrid = req.HRId,
                Status = req.Status,
                NextAppraisalDate = req.NextAppraisalDate,
                CreatedAt = req.CreatedAt
            };

            _db.Appraisals.Add(appraisal);
            await _db.SaveChangesAsync();

            return Ok(new
            {
                message = "Appraisal assigned to manager successfully.",
                appraisal.AppraisalId,
                appraisal.EmployeeId,
                appraisal.ManagerId,
                appraisal.Hrid,
                appraisal.Status,
                appraisal.NextAppraisalDate,
                appraisal.CreatedAt
            });
        }

        [HttpGet("in-process")]
        [Authorize(Roles = "HR,Manager")]
        public async Task<IActionResult> GetInProcessAppraisals()
        {
            var username = User.FindFirstValue(ClaimTypes.Name);
            var role = User.FindFirstValue(ClaimTypes.Role);

            if (string.IsNullOrEmpty(role) || (role != "HR" && role != "Manager"))
                return Forbid();

            IQueryable<Appraisal> query = _db.Appraisals
                .Include(a => a.Employee)
                    .ThenInclude(e => e.User)
                .Include(a => a.Employee.Department)
                .Where(a => a.Status == "InProcess");

            // If Manager, filter to only their subordinates
            if (role == "Manager")
            {
                var manager = await _db.Employees
                    .Include(e => e.User)
                    .FirstOrDefaultAsync(e => e.User.Username == username);

                if (manager == null)
                    return Unauthorized();

                query = query.Where(a => a.ManagerId == manager.EmployeeId);
            }

            if (role == "HR")
            {
                var hr = await _db.Employees
                    .Include(e => e.User)
                    .FirstOrDefaultAsync(e => e.User.Username == username);

                if (hr == null)
                    return Unauthorized();

                query = query.Where(a => a.Hrid == hr.EmployeeId);
            }

            var result = await query.Select(a => new
            {
                a.AppraisalId,
                EmployeeId = a.Employee != null ? a.Employee.EmployeeId : 0,
                EmployeeName = a.Employee != null && a.Employee.User != null ? a.Employee.User.Username : null,
                Department = a.Employee != null && a.Employee.Department != null ? a.Employee.Department.Name : null,
                Status = a.Status,
                ManagerId = a.ManagerId,
                NextAppraisalDate = a.NextAppraisalDate
            }).ToListAsync();

            return Ok(result);
        }

    }
}
