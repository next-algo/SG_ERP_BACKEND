namespace ERP.Common.ViewModel
{
    /// <summary>
    /// First level row of the HO Expense Yearly Comparison report.
    /// Carries the account code range of the group so the UI can print it
    /// next to the description, e.g. CASH &amp; CREDIT ( 71-21 TO 71-38 ).
    /// </summary>
    public class HeadOfficeExpenseComparisonVM : HOExpenseComparisonVM
    {
        public string AccountRange { get; set; } = string.Empty;
    }
}
