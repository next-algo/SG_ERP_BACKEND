namespace ERP.Common
{
    public class ItemBranchVisibilityQueryVM
    {
        public string CompanyCode { get; set; } = string.Empty;
        public List<string>? CategoryList { get; set; }
        public List<string>? BranchVisibility { get; set; }
        public string UserName { get; set; } = string.Empty;
    }
}
