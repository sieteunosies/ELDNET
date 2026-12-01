
using System.ComponentModel.DataAnnotations;
using Employee_Leave_and_Overtime_Management_System.Models;


namespace Employee_Leave_and_Overtime_Management_System.Models.Request
{
    public class OvertimeRequest
    {
        public int Id { get; set; }

        // Foreign key
        [Required]
        public int EmployeeId { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime OvertimeDate { get; set; }

        [Required]
        public TimeSpan StartTime { get; set; }

        [Required]
        public TimeSpan EndTime { get; set; }

        [Range(0.5, 24)]
        public decimal Hours { get; set; }

        [Required]
        [StringLength(500)]
        public string Reason { get; set; } = string.Empty;

        [StringLength(20)]
        public string Status { get; set; } = "Pending";

        public DateTime DateFiled { get; set; } = DateTime.Now;

        // Navigation property
        public Employee? Employee { get; set; }
    }
}
