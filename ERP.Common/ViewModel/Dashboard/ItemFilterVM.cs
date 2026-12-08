namespace ERP.Common
{
    public class ItemFilterVM
    {
        public DateTime? PreviousFrom { get; set; }
        public DateTime? PreviousTo { get; set; }

        public DateTime From { get; set; }
        public DateTime To { get; set; }
        public string? DateType { get; set; }

        public string? EmpCodeFrom { get; set; }
        public string? EmpCodeTo { get; set; }
        public double? Value { get; set; }
        public double? TurnOverPercentageValue { get; set; }

        public string FinancialYear { get; set; } = string.Empty;
        public string SaleType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;

        // Numeric value of the Status enum ("1" = Active, "2" = NotActive).
        // Empty -or- anything else means All.
        // Nullable on purpose: callers that don't filter by status send "employeeStatus="
        // (an empty query value), which model binding turns into null. A non-nullable
        // string here is treated as implicitly Required and the whole request 400s.
        public string? EmployeeStatus { get; set; } = string.Empty;

        public string RateType { get; set; } = string.Empty;
        public string ViewType { get; set; } = string.Empty; // Amount -or- Quantity
        public string ZoneCode { get; set; } = string.Empty;
        private string _BranchCode { get; set; } = string.Empty;
        public string BranchCode
        {
            get
            {
                return _BranchCode;  //Common.Helper._Security.CheckBranchAuthorization(_BranchCode); 
            }
            set
            {
                _BranchCode = value;
            }
        }
        public string EmployeeCode { get; set; } = string.Empty;
        public string ItemCode { get; set; } = string.Empty;
        public string TypeCode { get; set; } = string.Empty;
        public string CompanyCode { get; set; } = string.Empty;
        public string CategoryCode { get; set; } = string.Empty;
        public string SubCategoryCode { get; set; } = string.Empty;
        public string? SeriesCode { get; set; } = string.Empty;
        public string StoreCode { get; set; } = string.Empty;
        public string? AccountCode { get; set; } = string.Empty;
        public List<string>? ItemCodeList
        {
            get
            {
                var itemCodeList = ItemCode.Split(",").ToList();

                if (itemCodeList.Count > 1 && itemCodeList.FirstOrDefault().ToUpper() == Constants.ALLDATA)
                {
                    itemCodeList.Remove(itemCodeList.FirstOrDefault());
                }

                return itemCodeList;
            }
        }

        public string? AverageType { get; set; }

        public int Below { get; set; } = 0;
        public int Above { get; set; } = 0;
    }
}
