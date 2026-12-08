using AutoMapper;
using ERP.Repository;
using Nustache.Core;

namespace ERP.Service.Services
{
    public class WACompaignService : IWACompaignService
    {
        private readonly CustomerMobileRepo _customerMobileRepo;
        private readonly IMapper _mapper;

        public WACompaignService(CustomerMobileRepo customerMobileRepo, IMapper mapper)
        {
            _customerMobileRepo = customerMobileRepo;
            _mapper = mapper;
        }

        public string ProcessTemplate(string template, Dictionary<string, string> data)
        {
            return Render.StringToString(template, data);
        }

        ///// <summary>
        ///// This Method will save all new Emails
        ///// </summary>
        ///// <param name="emails"></param>
        ///// <returns></returns>
        ///// <exception cref="Exception"></exception>
        //public async Task<int> SaveWACompaigns(WACompaignVM compaign)
        //{
        //    try
        //    {
        //        if (compaign.Branches != null && compaign.Branches.Count > 0)
        //        {
        //            List<WACompaign> _waCompaigns = new List<WACompaign>();

        //            foreach (var branchCode in compaign.Branches)
        //            {
        //                if (branchCode != null)
        //                {
        //                    WACompaign _waCompaign = new();
        //                    _waCompaign.BranchCode = branchCode;
        //                    _waCompaign.Name = compaign.Name;
        //                    _waCompaign.Message = compaign.Body;
        //                    _waCompaign.Status = (int)Common.Status.Pending;
        //                    _waCompaign.CreationDate = _DateTime.Now();
        //                    _waCompaign.Attachments = compaign.Attachments;
        //                    _waCompaign.TotalMobileNumbers = await _customerMobileRepo.GetCustomerMobileCountByBranchCode(branchCode);
        //                    _waCompaigns.Add(_waCompaign);
        //                }
        //            }
        //            return await _emailAlertRepo.InsertEmailAlertsRange(emailAlerts);
        //        }
        //        return 0;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error Occured! " + ex?.Message + " - " + ex?.InnerException?.Message);
        //    }
        //}
    }
}
