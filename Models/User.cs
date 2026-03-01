using System;
using System.Collections.Generic;

namespace EAppraisalAPI.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Username { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string Role { get; set; } = null!;

    public bool IsLocked { get; set; }

    public int FailedLoginAttempts { get; set; }

    public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
}
