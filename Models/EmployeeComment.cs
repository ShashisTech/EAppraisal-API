using System;
using System.Collections.Generic;

namespace EAppraisalAPI.Models;

public partial class EmployeeComment
{
    public int EmployeeCommentId { get; set; }

    public int AppraisalId { get; set; }

    public string? Feedback { get; set; }

    public DateTime CreatedAt { get; set; }

    public virtual Appraisal Appraisal { get; set; } = null!;
}
