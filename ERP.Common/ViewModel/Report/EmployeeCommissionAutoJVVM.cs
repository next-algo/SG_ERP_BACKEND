namespace ERP.Common
{
    public class EmployeeCommissionAutoJVVM
    {
        public string EmpCode { get; set; } = string.Empty;
        public string EmpName { get; set; } = string.Empty;

        public string BranchCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;

        private double? _cashCommissionAmt;
        public double? CashCommissionAmt
        {
            get => _cashCommissionAmt;
            set => _cashCommissionAmt = value.HasValue ? Math.Round(value.Value, MidpointRounding.AwayFromZero) : 0;
        }
        private double? _creditCommissionAmt;
        public double? CreditCommissionAmt
        {
            get => _creditCommissionAmt;
            set => _creditCommissionAmt = value.HasValue ? Math.Round(value.Value, MidpointRounding.AwayFromZero) : 0;
        }
        private double? _installmentCommissionAmt;
        public double? InstallmentCommissionAmt
        {
            get => _installmentCommissionAmt;
            set => _installmentCommissionAmt = value.HasValue ? Math.Round(value.Value, MidpointRounding.AwayFromZero) : 0;
        }

        private double? _fixCommissionAmt;
        public double? FixCommissionAmt
        {
            get => _fixCommissionAmt;
            set => _fixCommissionAmt = value.HasValue ? Math.Round(value.Value, MidpointRounding.AwayFromZero) : 0;
        }
        private double? _turnOverCommissionAmt;
        public double? TurnOverCommissionAmt
        {
            get => _turnOverCommissionAmt;
            set => _turnOverCommissionAmt = value.HasValue ? Math.Round(value.Value, MidpointRounding.AwayFromZero) : 0;
        }
        private double? _greaterThanFixCommissionAmt;
        public double? GreaterThanFixCommissionAmt
        {
            get => _greaterThanFixCommissionAmt;
            set => _greaterThanFixCommissionAmt = value.HasValue ? Math.Round(value.Value, MidpointRounding.AwayFromZero) : 0;
        }

        public double? Total
        {
            get
            {
                return CashCommissionAmt + CreditCommissionAmt + InstallmentCommissionAmt + FixCommissionAmt + TurnOverCommissionAmt + GreaterThanFixCommissionAmt;
            }
        }
    }
}
