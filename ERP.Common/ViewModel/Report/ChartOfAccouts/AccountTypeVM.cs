namespace ERP.Common.ViewModel.Report.ChartOfAccouts
{
    /// <summary>
    /// LDC compatible Account Type shape built from SEL Control
    /// </summary>
    public class AccountTypeVM
    {
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public int? Status { get; set; }
    }
}
