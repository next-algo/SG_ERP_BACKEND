using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class UserPrivilige : BaseEntity
    {
        [Key]
        public string? Code { get; set; }

        public string? WebCode { get; set; }
        [ForeignKey("WebCode")]
        public Menu? Menu { get; set; }

        public string? Permission { get; set; }

        public string? UserId { get; set; }
        [ForeignKey("UserId")]
        public User? User { get; set; }
    }
}
