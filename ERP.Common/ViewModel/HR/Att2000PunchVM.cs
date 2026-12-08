namespace ERP.Common
{
    /// <summary>One punch for the att2000.mdb export (the old ZKTeco Attendance Management database).</summary>
    public class Att2000PunchVM
    {
        // The enroll number the machine sent = the employee's EmpNo (Badgenumber in the old software).
        public int? EmpNo { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime? Timestamp { get; set; }
        public int? AttendanceState { get; set; }
        public int VerifyMode { get; set; }
        public string? MachineId { get; set; }
        public string? MachineName { get; set; }
        public string? SerialNumber { get; set; }
    }
}
