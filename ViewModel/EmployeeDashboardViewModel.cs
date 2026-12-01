
using System;
using System.Collections.Generic;

namespace Employee_Leave_and_Overtime_Management_System.ViewModel
{
    public class EmployeeDashboardViewModel
    {
        // Employee Information
        public string EmployeeName { get; set; } = string.Empty;
        public string EmployeeNumber { get; set; } = string.Empty;

        // Overview Cards
        public int PendingRequestsCount { get; set; }
        public int ApprovedRequestsCount { get; set; }
        public int OvertimeRequestsCount { get; set; }
        public int UnderTimeRequestsCount { get; set; }

        // Leave Balance by Type
        public List<LeaveBalanceItemViewModel> LeaveBalances { get; set; }
            = new List<LeaveBalanceItemViewModel>();

        // Approved Leave Calendar
        public List<DateTime> ApprovedLeaveDates { get; set; }
            = new List<DateTime>();

        // Recent Request History
        public List<RequestHistoryViewModel> RecentRequests { get; set; }
            = new List<RequestHistoryViewModel>();
    }

    public class LeaveBalanceItemViewModel
    {
        public string LeaveType { get; set; } = string.Empty;
        public decimal TotalDays { get; set; }
        public decimal UsedDays { get; set; }
        public decimal AvailableDays { get; set; }
    }

    public class RequestHistoryViewModel
    {
        public string RequestType { get; set; } = string.Empty;
        public DateTime DateFiled { get; set; }
        public string RequestedSchedule { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
    }
}
