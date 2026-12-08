using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Common
{
    public class MasterEmployeeBasicVM
    {
        public int? Id { get; set; }
        public int? EmpNo { get; set; }
        public string? FullName { get; set; }
        public string? FatherName { get; set; }
        public string? Cnic { get; set; }
        public string? Mobile { get; set; }
        public string? Email { get; set; }
        public string? PostApplied { get; set; }
        public string? ApplicationStatus { get; set; }
        public string? DepartmentName { get; set; }
        public string? DesignationName { get; set; }
        public string? LocationName { get; set; }   // HR work location (Location Maintenance)
        public string? BloodGroup { get; set; }
        // Attendance policy in force: the assigned one while active, else the default (IsDefaultPolicy).
        public string? PolicyName { get; set; }
        public bool IsDefaultPolicy { get; set; }
        public int Status { get; set; }
    }
}
