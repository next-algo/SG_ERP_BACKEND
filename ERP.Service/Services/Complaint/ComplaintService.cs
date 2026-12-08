using AutoMapper;
using ERP.Common;
using ERP.Repository.Model;
using ERP.Repository.Model.Domain;
using ERP.Repository.Repository.Complaint;

namespace ERP.Service.Services.Complaint
{
    public class ComplaintService : IComplaintService
    {
        private readonly IMapper _mapper;
        private readonly IComplaintRepository _customerComplaintRepo;
        private readonly IWhatsappMessageLogsService _whatsappMessageLogsService;

        public ComplaintService(IMapper _mapper, IComplaintRepository _customerComplaintRepo, IWhatsappMessageLogsService _whatsappMessageLogsService)
        {
            this._mapper = _mapper;
            this._customerComplaintRepo = _customerComplaintRepo;
            this._whatsappMessageLogsService = _whatsappMessageLogsService;
        }

        private static List<BasicMaintenance> ToComplaintTypes(List<int>? complaintTypeIds)
        {
            return (complaintTypeIds ?? new List<int>())
                   .Distinct()
                   .Select(id => new BasicMaintenance { Id = id })
                   .ToList();
        }

        /// <summary>
        /// Hangfire entry point for the legacy ComplaintTypeId backfill. Idempotent.
        /// </summary>
        public async Task<int> BackfillComplaintTypeLinks()
        {
            return await _customerComplaintRepo.BackfillComplaintTypeLinks();
        }

        public async Task<ComplaintVM> Insert(ComplaintVM entity)
        {
            var _Entity = _mapper.Map<CustomerComplaint>(entity);

            _Entity.CreatedBy = entity.UserName;
            _Entity.ComplaintTypes = ToComplaintTypes(entity.ComplaintTypeIds);

            var _result = _mapper.Map<ComplaintVM>(await _customerComplaintRepo.Insert(_Entity));

            if (_result != null)
                await _whatsappMessageLogsService.SendComplaintMessageToCustomer(_result, entity.UserName);

            return _result;
        }

        public async Task<ERP.Repository.WhatsappMessageLog> SendWhatsappMessage(int id, string? userName)
        {
            var _complaint = await _customerComplaintRepo.GetById(id)
                ?? throw new Exception("Complaint Not Found!");

            return await _whatsappMessageLogsService.SendComplaintMessageToCustomer(_mapper.Map<ComplaintVM>(_complaint), userName);
        }

        public async Task<ComplaintVM> Update(ComplaintVM entity)
        {
            var _Entity = _mapper.Map<CustomerComplaint>(entity);

            _Entity.ModifiedBy = entity.UserName;
            _Entity.ComplaintTypes = ToComplaintTypes(entity.ComplaintTypeIds);

            #region STATUS UPDATION
            if (entity.ComplaintStatus == COMPLAINT_STATUS.Pending)
            {
                _Entity.ForwardOn = null;
                _Entity.CompletedOn = null;
                _Entity.AttendedOn = null;
            }
            if (entity.ComplaintStatus == COMPLAINT_STATUS.Assigned)
            {
                if (entity.ForwardOn == null)
                    _Entity.ForwardOn = DateTime.UtcNow;

                _Entity.CompletedOn = null;
                _Entity.AttendedOn = null;
            }
            else if (entity.ComplaintStatus == COMPLAINT_STATUS.OnTheWay)
            {
                if (entity.AttendedOn == null)
                {
                    _Entity.AttendedOn = DateTime.UtcNow;
                }
                _Entity.CompletedOn = null;
            }
            else if (entity.ComplaintStatus == COMPLAINT_STATUS.Completed && entity.CompletedOn == null || entity.ComplaintStatus == COMPLAINT_STATUS.Cancelled)
            {
                _Entity.CompletedOn = DateTime.UtcNow;
            }
            #endregion

            var _previousStatus = (await _customerComplaintRepo.GetById(entity.Id))?.ComplaintStatus;

            var _result = _mapper.Map<ComplaintVM>(await _customerComplaintRepo.Update(_Entity));

            if (_result != null
                && entity.ComplaintStatus == COMPLAINT_STATUS.Assigned
                && _previousStatus != COMPLAINT_STATUS.Assigned)
                await _whatsappMessageLogsService.SendComplaintMessageToTechnician(_result, entity.UserName);

            return _result;
        }

        public async Task<(IEnumerable<ComplaintVM> List, int TotalCount)> GetAllComplaints(QueryParameters queryParameters)
        {
            var (items, totalCount) = await _customerComplaintRepo.GetAllComplaints(queryParameters);
            return (_mapper.Map<IEnumerable<ComplaintVM>>(items), totalCount);
        }

        public async Task<ComplaintVM?> GetDetails(GetDetailsParameters queryParameters)
        {
            return _mapper.Map<ComplaintVM>(await _customerComplaintRepo.GetDetails(queryParameters));
        }

        public async Task<int[]> GetComplaintStatusCounts(QueryParameters queryParameters)
        {
            return _mapper.Map<int[]>(await _customerComplaintRepo.GetComplaintStatusCounts(queryParameters));
        }

        public async Task<(IEnumerable<RepeatComplaintVM> List, int TotalCount)> GetRepeatedComplaints(int? InvoiceNo, string? ItemCode, string? PhoneNumber)
        {
            var (item, totalCount) = await _customerComplaintRepo.GetRepeatedComplaints(InvoiceNo, ItemCode, PhoneNumber);
            return (_mapper.Map<IEnumerable<RepeatComplaintVM>>(item), totalCount);
        }
        public async Task<List<dynamic>> TechnicianAgeingReport(DateTime FromDate, DateTime ToDate, string BranchCode, int DaysGap, string CategoryCode, string CapacityCode, string CompanyCode, string TypeCode)
        {
            return _mapper.Map<List<dynamic>>(await _customerComplaintRepo.TechnicianAgeingReport(FromDate, ToDate, BranchCode, DaysGap, CategoryCode, CapacityCode, CompanyCode, TypeCode));
        }
    }
}
