using System.ComponentModel.DataAnnotations;

namespace ERP.Repository
{
    public class GlobalVariable
    {
        [Key]
        public string? Key { get; set; }
        public string? Value { get; set; }
    }
}
