namespace EAppraisalAPI.Dto
{
    public class AssignAppraisalRequestDto
    {
        public int EmployeeId { get; set; }           // The employee being appraised
        public int ManagerId { get; set; }            // The manager to assign
        public int HRId { get; set; }                 // The HR user assigning the appraisal
        public string Status { get; set; } = string.Empty; // Appraisal status (e.g., "Pending", "InProcess")
        public DateTime? NextAppraisalDate { get; set; }   // Next appraisal date
        public DateTime CreatedAt { get; set; }            // When the appraisal is created
    }


}
