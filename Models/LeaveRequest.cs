
namespace LeaveFlow.Models
{
    public class LeaveRequest
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public Employee Employee { get; set; } = null!;
        public int LeaveTypeId { get; set; }
       public LeaveType LeaveType { get; set; } = null!;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
        public required string Reason { get; set; }
        public LeaveRequestStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
