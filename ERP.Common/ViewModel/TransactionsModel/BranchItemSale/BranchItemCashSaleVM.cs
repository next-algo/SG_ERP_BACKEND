namespace ERP.Common.ViewModel.Header
{
    public class BranchItemCashSaleVM
    {
        public BranchItemCashSaleHeaderVM Sale { get; set; } = new BranchItemCashSaleHeaderVM();
        public List<HeaderVM> OnlinePaymentVouchers { get; set; } = new List<HeaderVM>();
    }
}
