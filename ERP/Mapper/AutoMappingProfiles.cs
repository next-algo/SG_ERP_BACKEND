using AutoMapper;
using ERP.Common;
using ERP.Common.Helper;
using ERP.Common.ViewModel.BasicMaintenance;
using ERP.Common.ViewModel.Complaint;
using ERP.Common.ViewModel.DataMigrationModels;
using ERP.Common.ViewModel.Header;
using ERP.Common.ViewModel.Installer;
using ERP.Common.ViewModel.PriceChange;
using ERP.Repository;
using ERP.Repository.Model;
using ERP.Repository.Model.Domain;
using ERP.Repository.Model.Domain.HR;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ERP.Mapper
{
    /// <summary>
    /// Used to Map Entity Models to View Model
    /// </summary>
    public class AutoMappingProfiles : Profile
    {
        /// <summary>
        /// Constructor
        /// </summary>
        public AutoMappingProfiles()
        {
            #region Notification VM
            CreateMap<Notification, NotificationVM>();
            #endregion

            #region Data Migration DVMs
            CreateMap<Repository.Type, TypeDVM>()
            .ReverseMap();

            CreateMap<Company, CompanyDVM>()
            .ReverseMap();

            CreateMap<Category, CategoryDVM>()
            .ReverseMap();

            CreateMap<Capacity, CapacityDVM>()
            .ReverseMap();

            CreateMap<Series, SeriesDVM>()
           .ReverseMap();

            CreateMap<Store, StoreDVM>()
            .ReverseMap();

            CreateMap<Master, MasterDVM>()
            .ReverseMap();

            CreateMap<Control, ControlDVM>()
            .ReverseMap();

            CreateMap<Employee, EmployeeDVM>()
            .ReverseMap();

            CreateMap<Department, DepartmentDVM>()
            .ReverseMap();

            CreateMap<Designation, DesignationDVM>()
            .ReverseMap();

            CreateMap<Item, ItemDVM>()
            .ReverseMap();

            CreateMap<Area, AreaDVM>()
            .ReverseMap();

            CreateMap<RegionalManager, RegionalManagerDVM>()
            .ReverseMap();

            CreateMap<Collector, CollectorDVM>()
          .ReverseMap();

            CreateMap<Verification, VerificationDVM>()
          .ReverseMap();

            CreateMap<Group, GroupDVM>()
          .ReverseMap();

            CreateMap<Customer, CustomerDVM>()
          .ReverseMap();

            CreateMap<PriceChangeDetail, PriceListDetailsDVM>()
            .ReverseMap();

            CreateMap<PriceChangeHeader, PriceListDVM>()
            .ReverseMap();

            CreateMap<CommissionHeader, CommissionHeaderDVM>()
            .ReverseMap();

            CreateMap<CommissionDetail, CommissionDetailDVM>()
          .ReverseMap();

            CreateMap<Ledger, LedgerDVM>()
           .ReverseMap();

            CreateMap<Transaction, TransactionDVM>()
            .ReverseMap();

            CreateMap<Header, HeaderDVM>()
           .ReverseMap();

            #endregion

            #region Basic Maintenance VMs
            CreateMap<Repository.Branch, BranchVM>()
            .ForPath(
                dest => dest.Zone,
                opt => opt.MapFrom(src => src.Zone.Description)
            )
            .ForPath(
                dest => dest.ZoneCode,
                opt => opt.MapFrom(src => src.Zone.Code)
            )
            .ReverseMap();

            CreateMap<Repository.Type, TypeVM>()
            .ReverseMap();

            CreateMap<Control, ControlVM>()
            .ForPath(
                dest => dest.CompanyName,
                opt => opt.MapFrom(src => src.Company.Description)
            )
            .ForPath(
                dest => dest.ControlGroupName,
                opt => opt.MapFrom(src => src.ControlGroup.Name)
            )
            .ReverseMap();

            CreateMap<Company, CompanyVM>()
            .ForPath(
                dest => dest.ControlName,
                opt => opt.MapFrom(src => src.Control.Name)
            )
            .ReverseMap();

            CreateMap<Category, CategoryVM>()
           .ForPath(
               dest => dest.TypeName,
               opt => opt.MapFrom(src => src.Type.Description)
           )
           .ReverseMap();

            CreateMap<Capacity, CapacityVM>()
            .ReverseMap();

            CreateMap<Bank, BankVM>()
            .ReverseMap();

            CreateMap<Series, SeriesVM>()
            .ReverseMap();


            CreateMap<Store, StoreVM>()
            .ReverseMap();

            CreateMap<RegionalManager, RegionalManagerVM>()
            .ReverseMap();

            CreateMap<Area, AreaVM>()
            .ForPath(
               dest => dest.RegionalManagerName,
               opt => opt.MapFrom(src => src.RegionalManager.Name)
            )
            .ReverseMap();

            CreateMap<Collector, CollectorVM>()
            .ReverseMap();

            CreateMap<Verification, VerificationOfficerVM>()
            .ReverseMap();

            CreateMap<Item, ItemFullVM>()
             .ForPath(
                 dest => dest.TypeName,
                 opt => opt.MapFrom(src => src.Type.Description)
             )
             .ForPath(
                 dest => dest.CompanyName,
                 opt => opt.MapFrom(src => src.Company.Description)
             )
             .ForPath(
                 dest => dest.CategoryName,
                 opt => opt.MapFrom(src => src.Category.Description)
             )
             .ForPath(
                 dest => dest.CapacityName,
                 opt => opt.MapFrom(src => src.Capacity.Description)
             )
             .ForPath(
                 dest => dest.SeriesName,
                 opt => opt.MapFrom(src => src.Series.Description)
             )
            .ReverseMap()
            .AfterMap((src, dest) =>
             {
                 if (dest.BranchVisibility != null && !dest.BranchVisibility.Any())
                 {
                     dest.BranchVisibility = null;
                 }
             });

            CreateMap<Master, MasterVM>()
                .ForPath(
                dest => dest.ControlName,
                opt => opt.MapFrom(src => src.Control.Name)
            )
            .ForPath(
                dest => dest.CompanyName,
                opt => opt.MapFrom(src => src.Company.Description)
            )
            .ReverseMap();

            CreateMap<Customer, CustomerVM>()
            .ForPath(
                dest => dest.AreaName,
                opt => opt.MapFrom(src => src.Area.Name)
            )
            .ForPath(
                dest => dest.CollectorName,
                opt => opt.MapFrom(src => src.Collector.Name)
            )
            .ForPath(
                dest => dest.VerificationName,
                opt => opt.MapFrom(src => src.Verification.Name)
            )
            .ForPath(
                dest => dest.GroupName,
                opt => opt.MapFrom(src => src.Group.Name)
            )
            .ForPath(
                dest => dest.BranchName,
                opt => opt.MapFrom(src => src.Branch.Name.Trim())
            )
           .ReverseMap();

            CreateMap<BlackListNumber, BlackListVM>()
          .ReverseMap();

            #endregion


            #region Commission VMs
            CreateMap<CommissionDetailVM, CommissionDetail>()
                 .ForPath(
                     dest => dest.Item.ItemDescription,
                     opt => opt.MapFrom(src => src.ItemDescription)
                 )
            .ReverseMap();

            CreateMap<CommissionHeaderVM, CommissionHeader>()
            .ReverseMap();
            #endregion

            #region Salary VMs
            CreateMap<Detail, SalaryDetailVM>()
            .ReverseMap();

            CreateMap<Ledger, SalaryLedgerVM>()
            .ReverseMap();

            CreateMap<Header, SalaryVM>()
            .ReverseMap();
            #endregion

            #region Salary Welfare VMs
            CreateMap<Ledger, SalaryWelfareLedgerVM>()
            .ReverseMap();

            CreateMap<Header, SalaryWelfareVM>()
            .ReverseMap();
            #endregion

            #region Salary Extra Welfare VMs
            CreateMap<Ledger, SalaryExtraWelfareLedgerVM>()
            .ReverseMap();

            CreateMap<Header, SalaryExtraWelfareVM>()
            .ReverseMap();
            #endregion

            #region Voucher VMs
            CreateMap<VoucherHeaderVM, Header>()
                .ForPath(
                     dest => dest.ReferenceTransaction.TransactionNumber,
                     opt => opt.MapFrom(src => src.InvoiceNumber)
                 )
            .ReverseMap();

            CreateMap<VoucherDetailVM, Ledger>()
            .ReverseMap();
            #endregion

            #region Purchase Order VMs
            CreateMap<PurchaseOrderHeaderVM, Header>()
            .ReverseMap();

            CreateMap<PurchaseOrderDetailVM, Detail>()
            .ReverseMap();
            #endregion

            #region Branch Item Demand VMs
            CreateMap<BranchItemDemandHeaderVM, Header>()
            .ReverseMap();

            CreateMap<BranchItemDemandDetailVM, Detail>()
            .ReverseMap();
            #endregion

            #region Branch Item Sale VMs
            CreateMap<BranchItemSaleHeaderVM, Header>()
               .ForPath(
               dest => dest.ReferenceDescription,
               opt => opt.MapFrom(src => src.CashCode)
             )
            .ReverseMap();

            CreateMap<BranchItemSaleDetailVM, Transaction>()
            .ForPath(
               dest => dest.Item.TaxRate,
               opt => opt.MapFrom(src => src.TaxRate)
             )
            .ForPath(
               dest => dest.Item.IsSerialNumberRequired,
               opt => opt.MapFrom(src => src.IsSerialNumberRequired)
            )
            .ForPath(
               dest => dest.Item.IsRequiredMRPInSaleInvoicePrint,
               opt => opt.MapFrom(src => src.IsRequiredMRPInSaleInvoicePrint)
            )
            .ReverseMap();
            #endregion


            #region Branch Item Sale VMs
            CreateMap<BranchItemCashSaleHeaderVM, Header>()
            .ReverseMap();
            #endregion

            #region Branch Item Sale Return VMs
            CreateMap<BranchItemSaleReturnHeaderVM, Header>()
            .ReverseMap();

            CreateMap<BranchItemSaleReturnDetailVM, Transaction>()
            .ForPath(
               dest => dest.Item.TaxRate,
               opt => opt.MapFrom(src => src.TaxRate)
             )
            .ForPath(
               dest => dest.Item.CompanyCode,
               opt => opt.MapFrom(src => src.ItemCompanyCode)
             )
            .ForPath(
               dest => dest.Item.IsSerialNumberRequired,
               opt => opt.MapFrom(src => src.IsSerialNumberRequired)
            )
            .ReverseMap()
            .ForMember(
               dest => dest.CategoryCode,
               opt => opt.MapFrom(src => src.Item.Category.Code)
            )
            .ForMember(
               dest => dest.CategoryName,
               opt => opt.MapFrom(src => src.Item.Category.Description)
            );
            #endregion


            #region Branch Purchase VMs
            CreateMap<BranchPurchaseHeaderVM, Header>()
            .ReverseMap();

            CreateMap<BranchPurchaseDetailVM, Transaction>()
            .ForPath(
               dest => dest.Item.IsSerialNumberRequired,
               opt => opt.MapFrom(src => src.IsSerialNumberRequired)
            )
            .ReverseMap();
            #endregion

            #region Branch Item Issue VMs
            CreateMap<BranchItemIssueHeaderVM, Header>()
            .ReverseMap();

            CreateMap<BranchItemIssueDetailVM, Transaction>()
            .ForPath(
               dest => dest.Item.IsSerialNumberRequired,
               opt => opt.MapFrom(src => src.IsSerialNumberRequired)
            )
            .ReverseMap();
            #endregion

            #region Branch Item Receive VMs
            CreateMap<BranchItemReceiveHeaderVM, Header>()
            .ReverseMap();

            CreateMap<BranchItemReceiveDetailVM, Transaction>()
            .ForPath(
               dest => dest.Item.IsSerialNumberRequired,
               opt => opt.MapFrom(src => src.IsSerialNumberRequired)
            )
            .ReverseMap();
            #endregion

            #region HeadOffice Item Issue VMs
            CreateMap<HeadOfficeItemIssueHeaderVM, Header>()
            .ReverseMap();

            CreateMap<HeadOfficeItemIssueDetailVM, Transaction>()
             .ForPath(
                dest => dest.Item.IsSerialNumberRequired,
                opt => opt.MapFrom(src => src.IsSerialNumberRequired)
             )
            .ReverseMap();
            #endregion

            #region HeadOffice Item Receive VMs
            CreateMap<HeadOfficeItemReceiveHeaderVM, Header>()
            .ReverseMap();

            CreateMap<HeadOfficeItemReceiveDetailVM, Transaction>()
            .ForPath(
                dest => dest.Item.IsSerialNumberRequired,
                opt => opt.MapFrom(src => src.IsSerialNumberRequired)
             )
            .ReverseMap();
            #endregion

            #region HeadOffice Item Sale VMs
            CreateMap<HeadOfficeItemSaleHeaderVM, Header>()
            .ReverseMap();

            CreateMap<HeadOfficeItemSaleDetailVM, Transaction>()
             .ForPath(
                dest => dest.Item.IsSerialNumberRequired,
                opt => opt.MapFrom(src => src.IsSerialNumberRequired)
             )
            .ReverseMap();
            #endregion

            #region HeadOffice Item Sale Return VMs
            CreateMap<HeadOfficeItemSaleReturnHeaderVM, Header>()
            .ReverseMap();

            CreateMap<HeadOfficeItemSaleReturnDetailVM, Transaction>()
             .ForPath(
                dest => dest.Item.IsSerialNumberRequired,
                opt => opt.MapFrom(src => src.IsSerialNumberRequired)
             )
            .ReverseMap();
            #endregion

            #region HeadOffice Goods Receive Note VMs
            CreateMap<HeadOfficeGoodsReceiveNoteHeaderVM, Header>()
            .ReverseMap();

            CreateMap<HeadOfficeGoodsReceiveNoteDetailVM, Detail>()
            .ForPath(
                dest => dest.Item.ItemDescription,
                opt => opt.MapFrom(src => src.ItemDescription)
            )
            .ForPath(
                dest => dest.Item.IsSerialNumberRequired,
                opt => opt.MapFrom(src => src.IsSerialNumberRequired)
            )
            .ReverseMap();

            CreateMap<HeadOfficeGoodsReceiveNoteDetailVM, Transaction>()
            .ForPath(
                dest => dest.Item.ItemDescription,
                opt => opt.MapFrom(src => src.ItemDescription)
            )
            .ForPath(
                dest => dest.Item.IsSerialNumberRequired,
                opt => opt.MapFrom(src => src.IsSerialNumberRequired)
            )
            .ReverseMap();
            #endregion

            #region HeadOffice Purchase VMs
            CreateMap<HeadOfficePurchaseHeaderVM, Header>()
           .ForPath(
                dest => dest.SalaryCode,
                opt => opt.MapFrom(src => src.IsIncentiveApplicable)
            )
           .ForPath(
                dest => dest.SalaryType,
                opt => opt.MapFrom(src => src.IncentiveNotApplicableReason)
            )
            .ForPath(
                dest => dest.ChequeNumber,
                opt => opt.MapFrom(src => src.IncentiveNotApplicableReasonRemarks)
            )
            .ReverseMap();

            CreateMap<HeadOfficePurchaseDetailVM, Transaction>()
            .ForPath(
                dest => dest.Item.ItemDescription,
                opt => opt.MapFrom(src => src.ItemDescription)
            )
            .ForPath(
                dest => dest.Item.IsSerialNumberRequired,
                opt => opt.MapFrom(src => src.IsSerialNumberRequired)
            )
            .ReverseMap();
            #endregion

            #region HeadOffice Purchase Return VMs
            CreateMap<HeadOfficePurchaseReturnHeaderVM, Header>()
                .ForPath(
                     dest => dest.ReferenceTransactionId,
                     opt => opt.MapFrom(src => src.PurchaseId)
                )
               .ForPath(
                    dest => dest.SalaryCode,
                    opt => opt.MapFrom(src => src.IsIncentiveApplicable)
                )
               .ForPath(
                    dest => dest.SalaryType,
                    opt => opt.MapFrom(src => src.IncentiveNotApplicableReason)
                )
               .ForPath(
                    dest => dest.ChequeNumber,
                    opt => opt.MapFrom(src => src.IncentiveNotApplicableReasonRemarks)
               )
            .ReverseMap();

            CreateMap<HeadOfficePurchaseReturnDetailVM, Transaction>()
             .ForPath(
               dest => dest.Item.ItemDescription,
               opt => opt.MapFrom(src => src.ItemDescription)
             )
             .ForPath(
                dest => dest.Item.IsSerialNumberRequired,
                opt => opt.MapFrom(src => src.IsSerialNumberRequired)
             )
            .ReverseMap();
            #endregion

            #region Quotation VMs
            CreateMap<QuotationHeaderVM, Quotation_Header>()
            .ReverseMap();

            CreateMap<QuotationDetailVM, Quotation_Detail>()
            .ReverseMap();
            #endregion

            #region Sales Order VMs
            CreateMap<SaleOrderHeaderVM, Header>()
            .ReverseMap();

            CreateMap<SaleOrderDetailVM, Detail>()
                 .ForPath(
                     dest => dest.Item.IsSerialNumberRequired,
                     opt => opt.MapFrom(src => src.IsSerialNumberRequired)
                 )
            .ReverseMap();

            CreateMap<SaleOrderHeaderMPMVM, Header>()
           .ReverseMap();
            #endregion


            #region Item Movement VMs
            CreateMap<ItemMovementHeaderVM, Header>()
            .ReverseMap();

            CreateMap<Transaction, ItemMovementDetailVM>()
             .ForMember(dest => dest.IssueQuantity, opt => opt.MapFrom(src => src.Quantity < 0 ? -src.Quantity : 0))
             .ForMember(dest => dest.ReceiveQuantity, opt => opt.MapFrom(src => src.Quantity > 0 ? src.Quantity : 0))
             .ForPath(
                dest => dest.IsSerialNumberRequired,
                opt => opt.MapFrom(src => src.Item.IsSerialNumberRequired)
              )
             .ReverseMap()
             .ForMember(dest => dest.Quantity, opt => opt.MapFrom((src, dest, destMember, context) => src.ReceiveQuantity - src.IssueQuantity));

            CreateMap<ItemMovementItemWiseVM, Transaction>()
                 .ForPath(
                     dest => dest.Header.TransactionNumber,
                     opt => opt.MapFrom(src => src.TransactionNumber)
                 )
                  .ForPath(
                     dest => dest.Header.TransactionDate,
                     opt => opt.MapFrom(src => src.TransactionDate)
                 )
                   .ForPath(
                     dest => dest.Header.StoreCode,
                     opt => opt.MapFrom(src => src.FromStoreCode)
                 )
              .ReverseMap();

            #endregion

            #region Change Log VM
            CreateMap<ChangeLogDetailVM, ChangeLogDetail>()
            .ReverseMap();

            CreateMap<ChangeLogVM, ChangeLog>()
            .ReverseMap();

            CreateMap<UserActivityLogVM, UserActivityLog>()
            .ForPath(
              dest => dest.Branch.Name,
              opt => opt.MapFrom(src => src.BranchName)
            )
           .ReverseMap();

            CreateMap<UserVM, User>().ReverseMap();
            CreateMap<UserPriviligiesVM, UserPrivilige>().ReverseMap();
            CreateMap<BranchVM, UserBranch>()
            //.ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.BranchCode))
            //.ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Branch != null ? src.Branch.Name : null))
            .ReverseMap();

            #endregion

            #region BasicMaintenance

            CreateMap<ComplaintTypeVM, BasicMaintenance>()
            .ReverseMap();

            CreateMap<TechnicianVM, BasicMaintenance>()
            .ReverseMap();

            CreateMap<InstallerVM, BasicMaintenance>()
            .ReverseMap();

            CreateMap<EmployeeDocumentVM, BasicMaintenance>()
            .ReverseMap();

            CreateMap<LocationVM, BasicMaintenance>()
            .ReverseMap();
            #endregion

            #region Complaint VM
            CreateMap<CustomerComplaint, ComplaintVM>()
                .ReverseMap();
            CreateMap<CustomerComplaint, ComplaintVM>()
                 .ForMember(dest => dest.InvoiceNo, opt => opt.MapFrom(src => src.Invoice != null ? src.Invoice.TransactionNumber : src.InvoiceNo))
                .ForMember(dest => dest.TransactionYear, opt => opt.MapFrom(src => src.Invoice.TransactionYear))
                .ForMember(dest => dest.TechnicianNumber, opt => opt.MapFrom(src => src.Technician.WhatsappNumber))
                .ForMember(dest => dest.ItemDescription, opt => opt.MapFrom(src => src.Item.ItemDescription))
                .ForMember(dest => dest.TechnicianName, opt => opt.MapFrom(src => src.Technician.Name))
                .ForMember(dest => dest.ComplaintTypeName, opt => opt.MapFrom(src => src.ComplaintTypes != null && src.ComplaintTypes.Any() ? string.Join(", ", src.ComplaintTypes.Select(ct => ct.Name)) : null))
                //.ForMember(dest => dest.ComplaintTypeId, opt => opt.MapFrom(src => src.ComplaintTypes != null && src.ComplaintTypes.Any() ? src.ComplaintTypes.First().Id : (int?)null))
                .ForMember(dest => dest.ComplaintTypeIds, opt => opt.MapFrom(src => src.ComplaintTypes != null ? src.ComplaintTypes.Select(ct => ct.Id).ToList() : new List<int>()))
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.Name))
                .ForMember(dest => dest.LastUpdatedDate, opt => opt.MapFrom(src => src.ModificationDate))
                .ReverseMap();
            #endregion

            #region JobPosting VM
            CreateMap<JobPosting, JobPostingVM>()
                .ReverseMap();
            CreateMap<JobPosting, JobPostingVM>()
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.Name))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Description))
                .ForMember(dest => dest.GoDownName, opt => opt.MapFrom(src => src.GoDown.Description))
                .ForMember(dest => dest.ApplicantCount, opt => opt.MapFrom(src => src.JobApplications.Count))
                .ReverseMap();
            #endregion

            #region Holiday VM
            CreateMap<Holiday, HolidayVM>()
                .ReverseMap();
            #endregion

            #region Leave VM
            // VM keeps empNo / approverEmpNo field names (frontend contract); entity FKs are
            // MasterEmployeeId / ApproverId (both reference MasterEmployees.Id).
            CreateMap<Leave, LeaveVM>()
                .ForMember(dest => dest.EmpNo, opt => opt.MapFrom(src => src.MasterEmployeeId))
                .ForMember(dest => dest.ApproverEmpNo, opt => opt.MapFrom(src => src.ApproverId))
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.MasterEmployees.FullName))
                .ForMember(dest => dest.EmployeeCode, opt => opt.MapFrom(src => src.MasterEmployees != null ? (int?)src.MasterEmployees.EmpNo : null))
                .ForMember(dest => dest.DesignationName, opt => opt.MapFrom(src => src.MasterEmployees != null && src.MasterEmployees.Designation != null ? src.MasterEmployees.Designation.Description : null))
                .ForMember(dest => dest.LocationName, opt => opt.MapFrom(src => src.MasterEmployees != null && src.MasterEmployees.Location != null ? src.MasterEmployees.Location.Name : null))
                .ForMember(dest => dest.LeaveTypeName, opt => opt.MapFrom(src => src.LeaveType.Name))
                .ForMember(dest => dest.ApproverName, opt => opt.MapFrom(src => src.Approver.FullName))
                .ReverseMap()
                // Inverse: never hydrate navigations from display-only VM strings.
                .ForMember(dest => dest.MasterEmployees, opt => opt.Ignore())
                .ForMember(dest => dest.LeaveType, opt => opt.Ignore())
                .ForMember(dest => dest.Approver, opt => opt.Ignore());

            CreateMap<LeaveDay, LeaveDayVM>()
                .ReverseMap();
            #endregion

            #region LeaveType VM
            CreateMap<LeaveType, LeaveTypeVM>()
                .ReverseMap();
            #endregion

            #region HRPolicy VM
            CreateMap<HRPolicy, HRPolicyVM>()
                .ReverseMap();

            CreateMap<HRPolicyWeeklyOff, HRPolicyWeeklyOffVM>()
                .ReverseMap()
                .ForMember(dest => dest.Policy, opt => opt.Ignore());

            CreateMap<HRPolicyLateBand, HRPolicyLateBandVM>()
                .ReverseMap()
                .ForMember(dest => dest.Policy, opt => opt.Ignore());

            CreateMap<HRPolicyDeductionRule, HRPolicyDeductionRuleVM>()
                .ForMember(dest => dest.DeductLeaveTypeName, opt => opt.MapFrom(src => src.DeductLeaveType != null ? src.DeductLeaveType.Name : null))
                .ReverseMap()
                .ForMember(dest => dest.Policy, opt => opt.Ignore())
                .ForMember(dest => dest.DeductLeaveType, opt => opt.Ignore());

            CreateMap<HRPolicySeasonalWindow, HRPolicySeasonalWindowVM>()
                .ForMember(dest => dest.PolicyName, opt => opt.MapFrom(src => src.Policy != null ? src.Policy.Name : null))
                .ReverseMap()
                .ForMember(dest => dest.Policy, opt => opt.Ignore());

            CreateMap<HRPolicySeasonalWindowOff, HRPolicySeasonalWindowOffVM>()
                .ReverseMap()
                .ForMember(dest => dest.Window, opt => opt.Ignore());
            #endregion

            #region LeaveLedger VM
            CreateMap<LeaveLedger, LeaveLedgerVM>()
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.MasterEmployees.FullName))
                .ForMember(dest => dest.LeaveTypeName, opt => opt.MapFrom(src => src.LeaveType.Name));
            #endregion

            #region AttendanceSalaryDeduction VM
            CreateMap<AttendanceSalaryDeduction, AttendanceSalaryDeductionVM>();
            #endregion

            #region JobApplication VM
            CreateMap<JobApplication, JobApplicationVM>()
                .ReverseMap();
            CreateMap<JobApplication, JobApplicationVM>()
                .ForMember(dest => dest.JobApplied, opt => opt.MapFrom(src => src.JobPosting.PositionTitle))
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.Name))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Description))
                .ForMember(dest => dest.GoDownName, opt => opt.MapFrom(src => src.GoDown.Description))
                .ReverseMap();
            #endregion

            #region MasterEmployee VM
            CreateMap<MasterEmployee, MasterEmployeeVM>()
                .ReverseMap();
            CreateMap<MasterEmployee, MasterEmployeeVM>()
                .ForMember(dest => dest.DesignationName, opt => opt.MapFrom(src => src.Designation.Description))
                .ForMember(dest => dest.DepartmentName, opt => opt.MapFrom(src => src.Department.Description))
                .ForMember(dest => dest.LocationName, opt => opt.MapFrom(src => src.Location != null ? src.Location.Name : null))
                .ReverseMap()
                // Navigation is read-only: never rebuild the Location row from the VM.
                .ForMember(dest => dest.Location, opt => opt.Ignore());
            CreateMap<MasterEmployee, MasterEmployeeBasicVM>().ReverseMap();
            #endregion

            #region AttendanceLog VM
            // VM field names (employeeId / userId) are external contracts (frontend +
            // machine poller); the entity's FK is MasterEmployeeId — bridge explicitly.
            CreateMap<AttendanceLog, AttendanceLogVM>()
                .ForMember(dest => dest.EmployeeId, opt => opt.MapFrom(src => src.MasterEmployees.EmpNo))
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.MasterEmployees != null ? src.MasterEmployees.FullName : null))
                .ForMember(dest => dest.LocationName, opt => opt.MapFrom(src => src.MasterEmployees != null && src.MasterEmployees.Location != null ? src.MasterEmployees.Location.Name : null))
                .ForMember(dest => dest.MachineName, opt => opt.MapFrom(src => src.Machine.MachineName))
                .ForMember(dest => dest.MachineLocation, opt => opt.MapFrom(src => src.Machine.Location));

            CreateMap<AttendanceLogVM, AttendanceLog>()
                .ForMember(dest => dest.MasterEmployeeId, opt => opt.MapFrom(src => src.EmployeeId));

            // Device punch → log row: the machine's UserId is the employee reference,
            // and its "state" field carries clock in/out when AttendanceState is absent.
            CreateMap<AttendanceLogPunchVM, AttendanceLog>()
                .ForMember(dest => dest.MasterEmployeeId, opt => opt.MapFrom(src => src.UserId))
                .ForMember(dest => dest.AttendanceState, opt => opt.MapFrom(src => src.AttendanceState ?? src.State));

            CreateMap<EmployeeAttendanceRecord, EmployeeAttendanceRecordVM>()
                .ForMember(dest => dest.EmployeeId, opt => opt.MapFrom(src => src.MasterEmployees.EmpNo))
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.MasterEmployees != null ? src.MasterEmployees.FullName : null))
                .ForMember(dest => dest.ClockInMachineName, opt => opt.MapFrom(src => src.Machine0 != null ? src.Machine0.MachineName : null))
                .ForMember(dest => dest.ClockOutMachineName, opt => opt.MapFrom(src => src.Machine1 != null ? src.Machine1.MachineName : null))
                .ReverseMap()
                // Navigations are read-only: never rebuild them from the VM on the Update path.
                .ForMember(dest => dest.MasterEmployees, opt => opt.Ignore())
                .ForMember(dest => dest.Machine0, opt => opt.Ignore())
                .ForMember(dest => dest.Machine1, opt => opt.Ignore())
                .ForMember(dest => dest.ChangeLogs, opt => opt.Ignore());
            #endregion

            #region Machine VM
            CreateMap<Machine, MachineVM>()
                .ForMember(dest => dest.LocationCode, opt => opt.MapFrom(src => src.WorkLocation != null ? src.WorkLocation.Code : null))
                .ForMember(dest => dest.LocationName, opt => opt.MapFrom(src => src.WorkLocation != null ? src.WorkLocation.Name : null))
                .ReverseMap();
            #endregion

            #region Installer Sheet VM

            CreateMap<InstallerHeader, InstallerHeaderVM>()
                .ForMember(dest => dest.InvoiceNo, opt => opt.MapFrom(src => src.Invoice.TransactionNumber))
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.Name))
                .ForMember(dest => dest.InstallerName, opt => opt.MapFrom(src => src.Installer.Name))
                .ReverseMap();


            CreateMap<InstallerDetails, InstallerDetailVM>()
                .ForMember(dest => dest.InstallerName, opt => opt.MapFrom(src => src.InstallerHeader.Installer.Name))
                .ForMember(dest => dest.TransactionYear, opt => opt.MapFrom(src => src.InstallerHeader.Invoice.TransactionYear))
                .ForMember(dest => dest.InstallerStatus, opt => opt.MapFrom(src => src.InstallerHeader.InstallerStatus))
                .ForMember(dest => dest.BranchName, opt => opt.MapFrom(src => src.Branch.Name))
                .ForMember(dest => dest.ItemDescription, opt => opt.MapFrom(src => src.Item.ItemDescription))
                .ForMember(dest => dest.ItemCompanyCode, opt => opt.MapFrom(src => src.Item.CompanyCode))
                .ForMember(dest => dest.CustomerName, opt => opt.MapFrom(src => src.InstallerHeader.CustomerName))
                .ForMember(dest => dest.InstallerName, opt => opt.MapFrom(src => src.InstallerHeader.Installer.Name))
                .ForMember(dest => dest.InstallerId, opt => opt.MapFrom(src => src.InstallerHeader.Installer.Id))
                .ForMember(dest => dest.CompletedOn, opt => opt.MapFrom(src => src.InstallerHeader.CompletedOn))
                .ForMember(dest => dest.InvoiceNo, opt => opt.MapFrom(src => src.InstallerHeader.Invoice.TransactionNumber))
                .ReverseMap();

            #endregion

            #region Installer Price List VM
            CreateMap<InstallerPriceList, InstallerPriceListVM>()
                .ForMember(dest => dest.CompanyName, opt => opt.MapFrom(src => src.Company.Description))
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Description))
                .ForMember(dest => dest.InstallerName, opt => opt.MapFrom(src => src.Installer.Name))
                .ReverseMap();


            #endregion


            CreateMap<EmployeeVM, Employee>()
                 .ForPath(
                     dest => dest.Department.Description,
                     opt => opt.MapFrom(src => src.Department)
                 )
                  .ForPath(
                     dest => dest.Designation.Description,
                     opt => opt.MapFrom(src => src.Designation)
                 )
                   .ForPath(
                     dest => dest.Branch.Name,
                     opt => opt.MapFrom(src => src.BranchName)
                 )
              .ReverseMap();

            CreateMap<UpdateEmployeeVM, Employee>()
             .ReverseMap();

            CreateMap<TransactionVM, Transaction>()
            .ReverseMap();

            CreateMap<Common.ViewModel.Header.LedgerVM, Ledger>()
            .ReverseMap();

            CreateMap<HeaderVM, Header>()
             .ReverseMap();

            CreateMap<PriceChangeDetailVM, PriceChangeDetail>()
            .ReverseMap();

            CreateMap<PriceChangeHeaderVM, PriceChangeHeader>()
           .ReverseMap();

            CreateMap<CostSheetDetailVM, PriceChangeDetail>()
           .ReverseMap();

            CreateMap<CostSheetHeaderVM, PriceChangeHeader>()
           .ReverseMap();

            CreateMap<LocalCostSheetDetailVM, PriceChangeDetail>()
            .ReverseMap();

            CreateMap<LocalCostSheetHeaderVM, PriceChangeHeader>()
           .ReverseMap();

            CreateMap<WebSheetDetailVM, PriceChangeDetail>()
           .ReverseMap();

            CreateMap<WebSheetHeaderVM, PriceChangeHeader>()
           .ReverseMap();

            CreateMap<TurnoverSheetDetailVM, PriceChangeDetail>()
           .ReverseMap();

            CreateMap<TurnoverSheetHeaderVM, PriceChangeHeader>()
           .ReverseMap();

            CreateMap<MenuVM, Repository.Menu>()
            .ReverseMap();

            CreateMap<PriceChangeHistoryVM, PriceChangeDetail>()
                .ForPath(
                     dest => dest.PriceChangeHeader.ApplicableFrom,
                     opt => opt.MapFrom(src => src.ApplicableFrom)
                 )
                .ForPath(
                     dest => dest.PriceChangeHeader.ApplicableTo,
                     opt => opt.MapFrom(src => src.ApplicableTo)
                 )
                .ForPath(
                     dest => dest.PriceChangeHeader.ApplicableDateField,
                     opt => opt.MapFrom(src => src.ApplicableDateField)
                 )
                .ForPath(
                     dest => dest.PriceChangeHeader.SheetType,
                     opt => opt.MapFrom(src => src.SheetType)
                 )
           .ReverseMap();

            #region User VM
            CreateMap<BranchVM, UserBranch>()
                 .ForPath(
                     dest => dest.BranchCode,
                     opt => opt.MapFrom(src => src.Code)
                 )
                 .ForPath(
                     dest => dest.Branch.Name,
                     opt => opt.MapFrom(src => src.Name)
                 )
                 .ForPath(
                     dest => dest.Branch.Abbreviation,
                     opt => opt.MapFrom(src => src.Abbreviation)
                 )
                 .ForPath(
                     dest => dest.Branch.Status,
                     opt => opt.MapFrom(src => src.Status)
                 )
                 .ForPath(
                     dest => dest.Branch.POSId,
                     opt => opt.MapFrom(src => src.POSId)
                 )
                 .ForPath(
                     dest => dest.Branch.ZoneCode,
                     opt => opt.MapFrom(src => src.ZoneCode)
                 )
           .ReverseMap();

            // User Locations - the VM is the LOC row itself (Id, Code, Name), the entity links to it by LocationId
            CreateMap<LocationVM, UserLocation>()
                .ForMember(dest => dest.LocationId, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.Code, opt => opt.Ignore())       // own key of the row (a Guid), not the location's code
                .ForMember(dest => dest.Location, opt => opt.Ignore());

            CreateMap<UserLocation, LocationVM>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.LocationId ?? 0))
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => src.Location != null ? src.Location.Code : null))
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Location != null ? src.Location.Type : null))
                .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Location != null ? src.Location.Name : null))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Location != null ? src.Location.Description : null))
                .ForMember(dest => dest.EmployeeCount, opt => opt.Ignore());

            // VM → Entity
            CreateMap<UserPriviligiesVM, UserPrivilige>()
                .ForMember(
                    dest => dest.Permission,
                    opt => opt.MapFrom(src =>
                        src.Permission != null
                            ? string.Join(",", src.Permission.Select(b => b.ToString()).ToArray())
                            : null)
                );

            // Entity → VM
            CreateMap<UserPrivilige, UserPriviligiesVM>()
                .ForMember(
                    dest => dest.Permission,
                    opt => opt.ConvertUsing(new PermissionStringToBoolArrayConverter(), src => src.Permission)
                );

            CreateMap<UserVM, User>()
                .AddTransform<string?>(s => string.IsNullOrWhiteSpace(s) ? null : s)
                .ForPath(
                     dest => dest.IRoleId,
                     opt => opt.MapFrom(src => src.RoleId)
                )
                .ForPath(
                    dest => dest.IRole.Name,
                    opt => opt.MapFrom(src => src.RoleName)
                )
                .ForPath(
                    dest => dest.UserPriviliges,
                    opt => opt.MapFrom(src => src.Priviligies)
                )
                .ForPath(
                    dest => dest.UserBranches,
                    opt => opt.MapFrom(src => src.Branches)
                )
                .ForPath(
                    dest => dest.UserLocations,
                    opt => opt.MapFrom(src => src.Locations)
                )
                .ForPath(
                     dest => dest.IRoleId,
                     opt => opt.MapFrom(src => src.RoleId)
                )
                .ForMember(
                    dest => dest.TimeFrom,
                    opt => opt.MapFrom(src =>
                        src.TimeFrom != null ? TimeOnly.Parse(src.TimeFrom) : (TimeOnly?)null)
                )
                .ForMember(
                    dest => dest.TimeTo,
                    opt => opt.MapFrom(src =>
                        src.TimeTo != null ? TimeOnly.Parse(src.TimeTo) : (TimeOnly?)null)
                )
                .ReverseMap()
                .ForMember(
                    dest => dest.TimeFrom,
                    opt => opt.MapFrom(src => src.TimeFrom.ToString("hh:mm tt"))
                )
                .ForMember(
                    dest => dest.TimeTo,
                    opt => opt.MapFrom(src => src.TimeTo.ToString("hh:mm tt"))
                );


            CreateMap<UserBasicInfoVM, User>()
                .AddTransform<string?>(s => string.IsNullOrWhiteSpace(s) ? null : s)
                .ForPath(dest => dest.IRole.Name, opt => opt.MapFrom(src => src.Role))
                //EmployeeNo / EmployeeName are read-only labels of the linked HR employee
                //(User.MasterEmployees), so they only exist on the User -> VM direction.
                .ReverseMap()
                .ForMember(dest => dest.EmployeeNo, opt => opt.MapFrom(src => src.MasterEmployees != null ? (int?)src.MasterEmployees.EmpNo : null))
                .ForMember(dest => dest.EmployeeName, opt => opt.MapFrom(src => src.MasterEmployees != null ? src.MasterEmployees.FullName : null));
            #endregion
        }
    }
}
