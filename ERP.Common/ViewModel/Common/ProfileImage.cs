using Microsoft.AspNetCore.Http;

namespace ERP.Common
{
    public class ProfileImage
    {
        public string Name { get; set; }
        public IFormFile File { get; set; }
    }
}
