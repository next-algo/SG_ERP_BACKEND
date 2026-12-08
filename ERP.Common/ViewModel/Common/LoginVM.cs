using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class LoginVM
    {
        [DisplayName("User Name")]
        [Required]
        public string? UserName { get; set; }

        [DisplayName("Password")]
        [Required]
        public string? Password { get; set; }

    }
}
