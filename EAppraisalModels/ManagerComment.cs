namespace EAppraisalAPI.EAppraisalModels
{
    public class ManagerComment
    {
        public int ManagerCommentId { get; set; }
        public int AppraisalId { get; set; }
        public string? Achievements { get; set; }
        public string? NotAchieved { get; set; }
        public string? Suggestions { get; set; }
        public DateTime CreatedAt { get; set; }

        public Appraisal? Appraisal { get; set; }
    }
}
