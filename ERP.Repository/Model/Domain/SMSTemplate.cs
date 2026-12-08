using System.ComponentModel.DataAnnotations;

namespace ERP.Repository
{
    public class SMSTemplate
    {
        public int Id { get; set; }

        [StringLength(30)]
        public string? Name { get; set; }

        public string? Description { get; set; }
    }
}
