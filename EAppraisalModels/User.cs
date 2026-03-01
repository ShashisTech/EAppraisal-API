namespace EAppraisalAPI.EAppraisalModels
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty; // HR, Manager, Employee
        public bool IsLocked { get; set; }
        public int FailedLoginAttempts { get; set; }

        public ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }
}
