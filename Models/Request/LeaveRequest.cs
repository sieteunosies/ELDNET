
using System.ComponentModel.DataAnnotations;
using Employee_Leave_and_Overtime_Management_System.Models;


namespace Employee_Leave_and_Overtime_Management_System.Models.Request
{
    public class LeaveRequest
    {
        public int Id { get; set; }

        // Foreign keys
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        public int LeaveTypeId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        public DateTime DateFiled { get; set; } = DateTime.Now;

        // Navigation properties
        public Employee? Employee { get; set; }

        public LeaveType? LeaveType { get; set; }
    }
}
