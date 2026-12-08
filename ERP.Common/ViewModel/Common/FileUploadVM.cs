using Microsoft.AspNetCore.Http;

namespace ERP.Common
{
    public class FileUploadVM
    {
        public IFormFile[]? Files { get; set; }
        public string? Description { get; set; }
        public string? FolderName { get; set; }
    }
}
