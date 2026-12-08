namespace ERP.Common
{
    public class SaleMonthWiseVM
    {
        public SaleMonthWiseVM()
        {
            this.Months = new List<string>(12) { "", "", "", "", "", "", "", "", "", "", "", "" };
            this.Sale = new List<double>(12) { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
            this.Margin = new List<double?>(12) { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 };
        }
        public List<string> Months { get; set; }
        public List<double> Sale { get; set; }
        public List<double?> Margin { get; set; }
    }

    public class SaleMonthWiseDM
    {
        public string? Month { get; set; }
        public int? Sale { get; set; }
    }
}
