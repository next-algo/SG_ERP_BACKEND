using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ERP.Common
{
    public class OTPVM
    {
        [DisplayName("User Name")]
        [Required]
        public string? UserName { get; set; }


        [DisplayName("OTP")]
        [Required]
        public string? OTP { get; set; }
    }
}
