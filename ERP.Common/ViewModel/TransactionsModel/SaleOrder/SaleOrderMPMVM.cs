namespace ERP.Common.ViewModel.Header
{
    public class SaleOrderMPMVM
    {
        public SaleOrderHeaderMPMVM SaleOrder { get; set; } = new SaleOrderHeaderMPMVM();
        public List<HeaderVM> OnlinePaymentVouchers { get; set; } = new List<HeaderVM>();
    }
}
