using System;
using System.Collections.Generic;

namespace EAppraisalAPI.Models;

public partial class Appraisal
{
    public int AppraisalId { get; set; }

    public int EmployeeId { get; set; }

    public int ManagerId { get; set; }

    public int Hrid { get; set; }

    public string Status { get; set; } = null!;

    public DateTime? NextAppraisalDate { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual ICollection<Ctcdetail> Ctcdetails { get; set; } = new List<Ctcdetail>();

    public virtual Employee Employee { get; set; } = null!;

    public virtual ICollection<EmployeeComment> EmployeeComments { get; set; } = new List<EmployeeComment>();

    public virtual Employee Hr { get; set; } = null!;

    public virtual Employee Manager { get; set; } = null!;

    public virtual ICollection<ManagerComment> ManagerComments { get; set; } = new List<ManagerComment>();
}
