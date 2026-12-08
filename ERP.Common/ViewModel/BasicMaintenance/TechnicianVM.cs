namespace ERP.Common.ViewModel.BasicMaintenance
{
    public class TechnicianVM
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Type { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? MobileNumber { get; set; }
        public string? WhatsappNumber { get; set; }
        public string? Address { get; set; }
        public char? TechnicianType { get; set; }
        public int Status { get; set; }
    }
}
