using ERP.Repository.Model.Domain;

namespace ERP.Repository.Model
{
    public class BasicMaintenance : BaseEntity
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Type { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? MobileNumber { get; set; }
        public string? PhoneNumber { get; set; }
        public string? CNIC { get; set; }
        public string? Vehicle { get; set; }
        public string? Address { get; set; }
        public string? WhatsappNumber { get; set; }
        public char? TechnicianType { get; set; }
        public bool? IsRequired { get; set; }
        // Many-to-Many: Complaint Types
        public ICollection<CustomerComplaint> ComplaintTypeComplaints { get; set; } = new List<CustomerComplaint>();
        // One-to-Many: Technician
        public ICollection<CustomerComplaint> TechnicianComplaints { get; set; } = new List<CustomerComplaint>();
    }
}
