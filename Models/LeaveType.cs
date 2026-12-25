

namespace LeaveFlow.Models
{
    public class LeaveType
    {
        public int Id { get; set; }

        public required string Name { get; set; }

        public string? Description { get; set; }

        public bool IsPaid { get; set; }

        public bool DeductsFromBalance { get; set; }

        public bool RequiresApproval { get; set; }

        public bool IsActive { get; set; }
    }
}

