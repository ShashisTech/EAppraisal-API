using System;
using System.Collections.Generic;

namespace EAppraisalAPI.Models;

public partial class Ctcdetail
{
    public int CtcdetailId { get; set; }

    public int AppraisalId { get; set; }

    public bool Promoted { get; set; }

    public decimal? BasicSalary { get; set; }

    public decimal? DearnessAllowance { get; set; }

    public decimal? HouseRentAllowance { get; set; }

    public decimal? FoodAllowance { get; set; }

    public decimal? ProvidentFund { get; set; }

    public virtual Appraisal Appraisal { get; set; } = null!;
}
