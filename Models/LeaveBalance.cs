
using System.ComponentModel.DataAnnotations;

namespace Employee_Leave_and_Overtime_Management_System.Models
{
    public class LeaveBalance
    {
        public int Id { get; set; }

        // Foreign keys
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public int LeaveTypeId { get; set; }

        [Range(0, 365)]
        public decimal TotalDays { get; set; }

        [Range(0, 365)]
        public decimal UsedDays { get; set; }

        // Remaining leave credits
        [System.ComponentModel.DataAnnotations.Schema.NotMapped]
        public decimal AvailableDays => TotalDays - UsedDays;

        // Navigation properties
        public Employee? Employee { get; set; }

        public LeaveType? LeaveType { get; set; }
    }
}
