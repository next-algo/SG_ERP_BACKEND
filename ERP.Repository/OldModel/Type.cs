using System.ComponentModel.DataAnnotations;

namespace ERP.Repository.OldModel
{
    public class Type
    {
        [Key]
        public string? ttypcod { get; set; }
        public string? ttypdsc { get; set; }
        public string? ttypsts { get; set; }
        public DateTime? tappdat { get; set; }
        public string? tappusr { get; set; }
        public string? tedtusr { get; set; }
        public DateTime? tedtdat { get; set; }
        public string? ttypabb { get; set; }
    }
}
