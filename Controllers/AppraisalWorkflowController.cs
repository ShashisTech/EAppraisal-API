using EAppraisalAPI.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using EAppraisalAPI.Dto;

namespace EAppraisalAPI.Controllers
{
    [Route("api/appraisals")]
    [ApiController]
    public class AppraisalWorkflowController : ControllerBase
    {
        private readonly EAppraisalDbContext _db;

        public AppraisalWorkflowController(EAppraisalDbContext db)
        {
            _db = db;
        }

        [HttpGet("/api/appraisals/{id}")]
        [Authorize(Roles = "HR,Manager,SA")]
        public async Task<IActionResult> GetAppraisalDetails(int id)
        {
            var username = User.FindFirstValue(ClaimTypes.Name);
            var role = User.FindFirstValue(ClaimTypes.Role);

            // Load appraisal with related entities
            var appraisal = await _db.Appraisals
                .Include(a => a.Employee)
                    .ThenInclude(e => e.User)
                .Include(a => a.Manager)
                    .ThenInclude(m => m.User)
                .Include(a => a.Hr)
                .Include(a => a.ManagerComments)
                .Include(a => a.EmployeeComments)
                .FirstOrDefaultAsync(a => a.AppraisalId == id);

            if (appraisal == null)
                return NotFound();

            // HR: Can view any appraisal
            if (role == "HR")
            {
                var hr = await _db.Employees
                    .Include(e => e.User)
                    .FirstOrDefaultAsync(e => e.User.Username == username);

                if (hr == null || appraisal.Hrid != hr.EmployeeId)
                    return Forbid();

                //return Ok(appraisal);
                return Ok(new
                {
                    appraisal.AppraisalId,
                    appraisal.Status,
                    Employee = appraisal.Employee == null ? null : new
                    {
                        appraisal.Employee.User.Username,
                        appraisal.Employee.User.Email,
                        appraisal.Employee.EmployeeId,
                        appraisal.Employee.Address,
                        appraisal.Employee.City
                        // ...other needed fields, but avoid including navigation properties that cause cycles
                    },
                    Manager = appraisal.Manager == null ? null : new
                    {
                        appraisal.Manager.User.Username,
                        appraisal.Manager.User.Email,
                        appraisal.Manager.EmployeeId,
                        // ...other needed fields
                    },
                    // ...other needed fields
                });

            }
            //return Ok(appraisal);

            // Manager: Can view only appraisals assigned to them
            if (role == "Manager")
            {
                var manager = await _db.Employees
                    .Include(e => e.User)
                    .FirstOrDefaultAsync(e => e.User.Username == username);

                if (manager == null || appraisal.ManagerId != manager.EmployeeId)
                    return Forbid();

                //return Ok(appraisal);

                return Ok(new
                {
                    appraisal.AppraisalId,
                    appraisal.Status,
                    Employee = appraisal.Employee == null ? null : new
                    {
                        appraisal.Employee.User.Username,
                        appraisal.Employee.User.Email,
                        appraisal.Employee.EmployeeId,
                        appraisal.Employee.Address,
                        appraisal.Employee.City
                        // ...other needed fields, but avoid including navigation properties that cause cycles
                    },
                    Manager = appraisal.Manager == null ? null : new
                    {
                        appraisal.Manager.User.Username,
                        appraisal.Manager.User.Email,
                        appraisal.Manager.EmployeeId,
                        // ...other needed fields
                    },
                    // ...other needed fields
                });

            }

            // Employee: Can view only their own appraisal
            if (role == "SA")
            {
                var employee = await _db.Employees
                    .Include(e => e.User)
                    .FirstOrDefaultAsync(e => e.User.Username == username);

                if (employee == null || appraisal.EmployeeId != employee.EmployeeId)
                    return Forbid();

                return Ok(appraisal);
            }

            return Forbid();
        }

        [HttpPut("{id}/manager-comments")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> AddManagerComment(int id, [FromBody] ManagerCommentDto dto)
        {
            var username = User.FindFirstValue(ClaimTypes.Name);

            // Find the appraisal and ensure the manager is assigned to it
            var appraisal = await _db.Appraisals
                .Include(a => a.Manager)
                    .ThenInclude(m => m.User)
                .FirstOrDefaultAsync(a => a.AppraisalId == id);

            if (appraisal == null)
                return NotFound(new { error = "Appraisal not found." });

            if (appraisal.Manager == null || appraisal.Manager.User.Username != username)
                return Forbid();

            // Create and add the manager comment
            var managerComment = new ManagerComment
            {
                AppraisalId = id,
                Achievements = dto.Achievements,
                NotAchieved = dto.NotAchieved,
                Suggestions = dto.Suggestions,
                CreatedAt = DateTime.UtcNow
            };

            _db.ManagerComments.Add(managerComment);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Manager comment added successfully." });
        }

        [HttpPut("{id}/employee-comments")]
        [Authorize(Roles = "SA")]
        public async Task<IActionResult> AddEmployeeComment(int id, [FromBody] EmployeeCommentDto dto)
        {
            var username = User.FindFirstValue(ClaimTypes.Name);

            // Find the appraisal and ensure the employee is assigned to it
            var appraisal = await _db.Appraisals
                .Include(a => a.Employee)
                    .ThenInclude(e => e.User)
                .FirstOrDefaultAsync(a => a.AppraisalId == id);

            if (appraisal == null)
                return NotFound(new { error = "Appraisal not found." });

            if (appraisal.Employee == null || appraisal.Employee.User.Username != username)
                return Forbid();

            // Create and add the employee comment
            var employeeComment = new EmployeeComment
            {
                AppraisalId = id,
                Feedback = dto.Feedback,
                CreatedAt = DateTime.UtcNow
            };

            _db.EmployeeComments.Add(employeeComment);
            await _db.SaveChangesAsync();

            return Ok(new { message = "Employee comment added successfully." });
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "HR,Manager")]
        public async Task<IActionResult> UpdateAppraisalStatus(int id, [FromBody] UpdateAppraisalStatusDto dto)
        {
            var username = User.FindFirstValue(ClaimTypes.Name);
            var role = User.FindFirstValue(ClaimTypes.Role);

            // Load appraisal and related entities
            var appraisal = await _db.Appraisals
                .Include(a => a.Employee)
                .Include(a => a.Manager)
                .Include(a => a.Hr)
                .Include(a => a.Ctcdetails)
                .FirstOrDefaultAsync(a => a.AppraisalId == id);

            if (appraisal == null)
                return NotFound(new { error = "Appraisal not found." });

            // HR: Can update any appraisal
            if (role == "HR")
            {
                var hr = await _db.Employees
                    .Include(e => e.User)
                    .FirstOrDefaultAsync(e => e.User.Username == username);

                if (hr == null || appraisal.Hrid != hr.EmployeeId)
                    return Forbid();
            }

            // Manager: Can update only appraisals assigned to them
            if (role == "Manager")
            {
                var manager = await _db.Employees
                    .Include(e => e.User)
                    .FirstOrDefaultAsync(e => e.User.Username == username);

                if (manager == null || appraisal.ManagerId != manager.EmployeeId)
                    return Forbid();
            }

            // Update status
            if (!string.IsNullOrEmpty(dto.Status))
                appraisal.Status = dto.Status;

            // Update CTC and promotion
            if (dto.Ctc != null)
            {
                var ctcDetail = appraisal.Ctcdetails.FirstOrDefault();
                if (ctcDetail == null)
                {
                    ctcDetail = new Ctcdetail { AppraisalId = id };
                    _db.Ctcdetails.Add(ctcDetail);
                }
                ctcDetail.Promoted = dto.Ctc.Promoted;
                ctcDetail.BasicSalary = dto.Ctc.BasicSalary;
                ctcDetail.DearnessAllowance = dto.Ctc.DearnessAllowance;
                ctcDetail.HouseRentAllowance = dto.Ctc.HouseRentAllowance;
                ctcDetail.FoodAllowance = dto.Ctc.FoodAllowance;
                ctcDetail.ProvidentFund = dto.Ctc.ProvidentFund;
            }

            await _db.SaveChangesAsync();

            return Ok(new { message = "Appraisal status and CTC updated successfully." });
        }
       
    }
}






