namespace ERP.Common
{
    public class SaleComparisonVM
    {
        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public string SaleType { get; set; } = string.Empty;
        public string ViewType { get; set; } = string.Empty; // Amount -or- Quantity
        private string _BranchCode { get; set; } = string.Empty;
        public string BranchCode
        {
            get
            {
                return _BranchCode;
            }
            set
            {
                _BranchCode = value;
            }
        }

        public string TypeCode { get; set; } = string.Empty;
        //FS stands for First Side (->FS STM vs -> SS IZONE/I-Max)
        public string CompanyCodeFS { get; set; } = string.Empty;
        //SS stands for Second Side (->FS STM vs -> SS IZONE/I-Max)
        public string CompanyCodeSS { get; set; } = string.Empty;
        public string CategoryCode { get; set; } = string.Empty;
        public string SubCategoryCode { get; set; } = string.Empty;
    }
}
