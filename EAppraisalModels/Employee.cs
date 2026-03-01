namespace EAppraisalAPI.EAppraisalModels
{
    public class Employee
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
        public string? PAN { get; set; }
        public int? WorkExperience { get; set; }
        public int? ReportsTo { get; set; }
        public int? DepartmentId { get; set; }

        public User? User { get; set; }
        public Employee? Manager { get; set; }
        public Department? Department { get; set; }
        public ICollection<Employee> Subordinates { get; set; } = new List<Employee>();
        public ICollection<Appraisal> Appraisals { get; set; } = new List<Appraisal>();
    }
}
