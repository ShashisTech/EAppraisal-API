namespace EAppraisalAPI.Dto
{
    public class ManagerCommentDto
    {
        public string? Achievements { get; set; }
        public string? NotAchieved { get; set; }
        public string? Suggestions { get; set; }
    }

    public class EmployeeCommentDto
    {
        public string? Feedback { get; set; }
    }

    public class UpdateAppraisalStatusDto
    {
        public string? Status { get; set; }
        public CtcDetailDto? Ctc { get; set; }
    }

    public class CtcDetailDto
    {
        public bool Promoted { get; set; }
        public decimal? BasicSalary { get; set; }
        public decimal? DearnessAllowance { get; set; }
        public decimal? HouseRentAllowance { get; set; }
        public decimal? FoodAllowance { get; set; }
        public decimal? ProvidentFund { get; set; }
    }
}
