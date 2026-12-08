namespace ERP.Common
{
    public class AttendanceLogVM
    {
        public int Id { get; set; }

        // ---------- Header (from the device payload) ----------
        public string? MachineId { get; set; }
        public string? MachineName { get; set; }
        public string? MachineLocation { get; set; }

        public DateTime? Timestamp { get; set; } // on Which Time ClockIn and ClockOut

        public int? EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public string? LocationName { get; set; } // employee's HR work location

        // Device-sent id that matched no MasterEmployee (punch stored but not processed).
        // Null when the punch matched; lets HR see unlinked machine data.
        public int? DeviceEmployeeId { get; set; }

        public int? AttendanceState { get; set; } // ClockIn = 0 , ClockOut = 1
        public int VerifyMode { get; set; } // 1 = IsFingerPrint, 0 = FaceClockIn or FaceClockOut
        public string? Source { get; set; } // Poll (is From Quque), Direct  
        public string? Type { get; set; }
        //public string? UserName { get; set; }
    }

    /// <summary>
    /// Bulk payload posted by the attendance machine:
    /// a header (MachineId / Source) plus the batch of punches polled from the device.
    /// Each punch is flattened into one AttendanceLog row carrying this MachineId.
    /// </summary>
    public class AttendanceLogBulkVM
    {
        // ---------- Header (from the device payload) ----------
        public string? MachineId { get; set; }

        // ---------- Punches ----------
        public List<AttendanceLogPunchVM> Punches { get; set; } = new();
        public string? UserName { get; set; }

    }

    /// <summary>
    /// A single biometric device punch within a bulk payload.
    /// </summary>
    public class AttendanceLogPunchVM
    {
        public DateTime? Timestamp { get; set; } // on Which Time ClockIn and ClockOut
        public int? UserId { get; set; } // Machine's UserId = Employee's EmpNo
        public int? AttendanceState { get; set; } // ClockIn = 0 , ClockOut = 1
        public int? State { get; set; } // Raw "state" field from the machine payload (same meaning as AttendanceState)
        public int VerifyMode { get; set; } // IsFingerPrint, FaceClockIn or FaceClockOut
        public string? Type { get; set; } // is From Machine or Software
        public string? Source { get; set; } // Poll (is From Queue), Direct
    }
}
