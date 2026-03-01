namespace EAppraisalAPI.EAppraisalModels
{
    public class CTCDetail
    {
        public int CTCDetailId { get; set; }
        public int AppraisalId { get; set; }
        public bool Promoted { get; set; }
        public decimal? BasicSalary { get; set; }
        public decimal? DearnessAllowance { get; set; }
        public decimal? HouseRentAllowance { get; set; }
        public decimal? FoodAllowance { get; set; }
        public decimal? ProvidentFund { get; set; }

        public Appraisal? Appraisal { get; set; }
    }
}
