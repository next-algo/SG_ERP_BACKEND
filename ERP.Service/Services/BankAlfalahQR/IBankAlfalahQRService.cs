using ERP.Common;

namespace ERP.Service
{
    public interface IBankAlfalahQRService
    {
        /// <param name="receivedAtUtc">When the bank's call arrived; null = now. The receiver passes the original time when it replays a notification it had to park on disk.</param>
        /// <param name="source">Stored in CreatedBy, so a row shows which host took the call (main ERP or ERP.BankReceiver).</param>
        public Task<BAFLNotificationResponseVM> ProcessNotification(string rawJson, string? remoteIp, DateTime? receivedAtUtc = null, string source = BAFL_QR.SOURCE_ERP);
        public Task<BankQrSettingsVM> GetSettings();
        public Task SaveSettings(BankQrSettingsSaveVM settings);
        public Task<BankQrPaymentListVM> GetPayments(BankQrPaymentQueryVM query);
    }
}
