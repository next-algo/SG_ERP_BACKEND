namespace ERP.Common.ViewModel.Report
{
    public class PurchaseOrderStatusDetailVM
    {
        public string? ItemCode { get; set; }
        public string? Description { get; set; }
        public int OrderQuantity { get; set; }
        public int PurchaseQuantity { get; set; }
        public int Balance
        {

            get
            {
                return OrderQuantity - PurchaseQuantity;
            }
        }
    }
}
