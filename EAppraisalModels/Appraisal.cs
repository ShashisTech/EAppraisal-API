namespace EAppraisalAPI.EAppraisalModels
{
    public class Appraisal
    {
        public int AppraisalId { get; set; }
        public int EmployeeId { get; set; }
        public int ManagerId { get; set; }
        public int HRId { get; set; }
        public string Status { get; set; } = string.Empty; // Pending, InProcess, Completed
        public DateTime? NextAppraisalDate { get; set; }
        public DateTime CreatedAt { get; set; }

        //public User? Employee { get; set; }
        //public User? Manager { get; set; }
        //public User? HR { get; set; }
        public Employee? Employee { get; set; }
        public Employee? Manager { get; set; }
        public Employee? HR { get; set; }
        public ManagerComment? ManagerComment { get; set; }
        public EmployeeComment? EmployeeComment { get; set; }
        public CTCDetail? CTCDetail { get; set; }
    }
}
