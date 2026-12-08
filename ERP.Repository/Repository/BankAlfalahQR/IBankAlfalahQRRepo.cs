using ERP.Common;

namespace ERP.Repository.Repository
{
    public interface IBankAlfalahQRRepo
    {
        public Task<bool> IsAlreadyAccepted(string stan);
        public Task<bool> InstallmentAccountExists(string branchCode, string accountCode);
        public Task Insert(BankQRNotification notification);
        public Task<BankQrPaymentListVM> GetPayments(BankQrPaymentQueryVM query);
    }
}
