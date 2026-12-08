namespace ERP.Common.ViewModel
{
    public class EmployeeCommissionVM
    {
        public string EmpCode { get; set; } = string.Empty;
        public string EmpName { get; set; } = string.Empty;


        public string BranchAccountCode { get; set; } = string.Empty;
        public string BranchCode { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;

        public int? Quantity { get; set; } = 0;
        public double? Cost { get; set; } = 0;
        public double? Amount { get; set; } = 0;
        public double? CostAmountPercentage { get; set; } = 0;

        public double? Margin { get; set; } = 0;

        public double? Delivery { get; set; } = 0;
        public double? OtherExpense { get; set; } = 0;
        public double? EntertainmentExpense { get; set; } = 0;
        public double? ExpensePercentage { get; set; } = 0;
        public double? OtherProfit { get; set; } = 0;

        public string DeliveryCode { get; set; } = string.Empty;
        public string CreditCardCode { get; set; } = string.Empty;
        public string DiscountCode { get; set; } = string.Empty;
        public string OtherExpenseCode { get; set; } = string.Empty;
        public string OtherProfitCode { get; set; } = string.Empty;

        public string ExpenseCode { get; set; } = string.Empty;

        public double? CashCommission { get; set; } = 0;
        public double? CreditCommission { get; set; } = 0;
        public double? InstallmentCommission { get; set; } = 0;

        public double? TotalCommission { get; set; } = 0;
        public double? NetProfit { get; set; } = 0;
        public double? NetProfitPercentage { get; set; } = 0;


        //
        public double? CashCommissionAmt { get; set; } = 0;
        public double? CreditCommissionAmt { get; set; } = 0;
        public double? InstallmentCommissionAmt { get; set; } = 0;

        public double? CashCommissionHOAmt { get; set; } = 0;
        public double? FixCommissionAmt { get; set; } = 0;
        public double? TurnOverCommissionAmt { get; set; } = 0;
        public double? BMTurnOverCommissionAmt { get; set; } = 0;
        public double? GreaterThanFixCommissionAmt { get; set; } = 0;
        public double? SM_StandardTurnover { get; set; } = 0;

    }
}
