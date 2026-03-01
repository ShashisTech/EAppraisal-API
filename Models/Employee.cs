using System;
using System.Collections.Generic;

namespace EAppraisalAPI.Models;

public partial class Employee
{
    public int EmployeeId { get; set; }

    public int UserId { get; set; }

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

    public virtual ICollection<Appraisal> AppraisalEmployees { get; set; } = new List<Appraisal>();

    public virtual ICollection<Appraisal> AppraisalHrs { get; set; } = new List<Appraisal>();

    public virtual ICollection<Appraisal> AppraisalManagers { get; set; } = new List<Appraisal>();

    public virtual Department? Department { get; set; }

    public virtual ICollection<Employee> InverseReportsToNavigation { get; set; } = new List<Employee>();

    public virtual Employee? ReportsToNavigation { get; set; }

    public virtual User User { get; set; } = null!;
}
