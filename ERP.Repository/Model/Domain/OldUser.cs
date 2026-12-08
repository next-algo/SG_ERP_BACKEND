using System.ComponentModel.DataAnnotations.Schema;

namespace ERP.Repository
{
    public class OldUser
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? UserName { get; set; }
        public string? BranchCode { get; set; }
        [ForeignKey("BranchCode")]
        public Branch? Branch { get; set; }
    }
}
