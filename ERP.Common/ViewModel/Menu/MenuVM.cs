namespace ERP.Common
{
    public class MenuVM
    {
        public string? MCode { get; set; }
        public int WebIndex { get; set; }
        public int Status { get; set; }
        public string? Name { get; set; }
        public string? Type { get; set; }
        public string? State { get; set; }
        public string? Icon { get; set; }
        public bool? Disable { get; set; }
        public string? Description { get; set; }
        public List<MenuVM>? Sub { get; set; }
        public bool[]? Permission { get; set; } = { false, false, false, false, false, false };

        public int UserCount { get; set; }
        public List<string?>? Users { get; set; }
    }
}
