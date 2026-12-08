using ERP.Repository.Model;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class UserLocation : BaseEntity
    {
        [Key]
        public string? Code { get; set; }

        public string? UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }

        // HR work location (BasicMaintenance row of Type "LOC"). Linked by Id, same as MasterEmployee.LocationId:
        // BasicMaintenance's key is Id, and its Code is only unique together with Type.
        public int? LocationId { get; set; }
        [ForeignKey("LocationId")]
        public BasicMaintenance? Location { get; set; }

        // Department Access inside this location (STM-1390): "ALL" = every department, otherwise
        // comma-separated Department codes. Blank = none, so nobody at this location is visible
        // until an admin picks departments (Super Admin always sees everything).
        public string? DepartmentCodes { get; set; }
    }
}