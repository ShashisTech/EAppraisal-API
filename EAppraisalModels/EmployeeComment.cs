namespace EAppraisalAPI.EAppraisalModels
{
    public class EmployeeComment
    {
        public int EmployeeCommentId { get; set; }
        public int AppraisalId { get; set; }
        public string? Feedback { get; set; }
        public DateTime CreatedAt { get; set; }

        public Appraisal? Appraisal { get; set; }
    }
}
