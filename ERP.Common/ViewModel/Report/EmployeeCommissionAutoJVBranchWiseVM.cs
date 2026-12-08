namespace ERP.Common.ViewModel.Report
{
    public class EmployeeCommissionAutoJVBranchWiseVM
    {
        public string EmpCode { get; set; } = string.Empty;
        public string EmpName { get; set; } = string.Empty;

        public string BranchCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;

        public string BranchAccountCode { get; set; } = string.Empty;

        private double _cashCommissionHoAmt = 0;
        public double CashCommissionHoAmt
        {
            get => _cashCommissionHoAmt;
            set => _cashCommissionHoAmt = Math.Round(value, MidpointRounding.AwayFromZero);
        }

        private double _fixCommissionAmt = 0;
        public double FixCommissionAmt
        {
            get => _fixCommissionAmt;
            set => _fixCommissionAmt = Math.Round(value, MidpointRounding.AwayFromZero);
        }
        private double _turnOverCommissionAmt = 0;
        public double TurnOverCommissionAmt
        {
            get => _turnOverCommissionAmt;
            set => _turnOverCommissionAmt = Math.Round(value, MidpointRounding.AwayFromZero);
        }

        private double _bMTurnOverCommissionAmt = 0;
        public double BMTurnOverCommissionAmt
        {
            get => _bMTurnOverCommissionAmt;
            set => _bMTurnOverCommissionAmt = Math.Round(value, MidpointRounding.AwayFromZero);
        }

        public double? Total
        {
            get
            {
                return CashCommissionHoAmt + FixCommissionAmt + TurnOverCommissionAmt + BMTurnOverCommissionAmt;
            }
        }
    }
}
