namespace ERP.Service.Services
{
    public interface ISMSService
    {
        public void SendSMSNow(string toPhoneNumber, string templatename, string templateBodyParams);

    }
}
