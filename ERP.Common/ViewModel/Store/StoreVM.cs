using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.Store
{
    public class StoreVM
    {
        [StringLength(2)]
        public required string Code { get; set; }

        [StringLength(20)]
        public string? Description { get; set; }

        [StringLength(40)]
        public string? Remarks { get; set; }

        [StringLength(6)]
        public string? Abbrivation { get; set; }
        public bool? Stock { get; set; }
    }
}
