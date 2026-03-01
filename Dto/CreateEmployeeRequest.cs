namespace EAppraisalAPI.Dto
{

    public class CreateEmployeeRequestDto
    {
        // User info
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "Employee";

        // Employee info
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? PersonalPhone { get; set; }
        public string? Mobile { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? MaritalStatus { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public string? PassportNo { get; set; }
        public string? Pan { get; set; }
        public int? WorkExperience { get; set; }
        public int? ReportsTo { get; set; }
        public int? DepartmentId { get; set; }
    }

    public class UpdateEmployeeRequestDto
    {
        public string? Address { get; set; }
        public string? City { get; set; }
        public string? PersonalPhone { get; set; }
        public string? Mobile { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Gender { get; set; }
        public string? MaritalStatus { get; set; }
        public DateTime? DateOfJoining { get; set; }
        public string? PassportNo { get; set; }
        public string? Pan { get; set; }
        public int? WorkExperience { get; set; }
        public int? ReportsTo { get; set; }
        public int? DepartmentId { get; set; }
    }




}
