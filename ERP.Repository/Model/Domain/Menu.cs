using System.ComponentModel.DataAnnotations;

namespace ERP.Repository
{
    public class Menu
    {
        [Key]
        [StringLength(10)]
        public string? MCode { get; set; }
        public int WebIndex { get; set; }

        [StringLength(30)]
        public string? Name { get; set; }

        public string? Description { get; set; }

        [StringLength(20)]
        public string? Type { get; set; }

        [StringLength(30)]
        public string? State { get; set; }

        [StringLength(20)]
        public string? Icon { get; set; }
        public int Status { get; set; }
    }
}
