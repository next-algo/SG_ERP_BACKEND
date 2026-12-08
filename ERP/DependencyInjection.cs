using DinkToPdf;
using DinkToPdf.Contracts;
using ERP.BackendJobs.Email;
using ERP.LoggingService;
using ERP.Repository;
using ERP.Repository.Repository;
using ERP.Repository.Repository.CashVoucher;
using ERP.Repository.Repository.Complaint;
using ERP.Service;
using ERP.Service.Services;
using ERP.Service.Services.Account;
using ERP.Service.Services.Complaint;
using ERP.Service.Services.HR;
using ERP.Service.Services.Installer;
using ERP.Service.Services.Report;
using ERP.Service.Services.UniqueCode;
using Hangfire;

namespace ERP.WebAPI.Extensions;

public static class DependencyInjection
{
    public static IServiceCollection AddProjectServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        #region Dependency_Injection
        // PDF
        services.AddSingleton<IConverter>(
            new SynchronizedConverter(new PdfTools()));

        // View Render
        services.AddScoped<IViewRenderService, ViewRenderService>();

        // Ledger
        services.AddScoped<ILedgerRepo, LedgerRepo>();

        // Header
        services.AddScoped<IHeaderRepo, HeaderRepo>();
        services.AddScoped<IHeaderService, HeaderService>();

        // A/C Code Updation
        services.AddScoped<IAccountCodeUpdationRepo, AccountCodeUpdationRepo>();
        services.AddScoped<IAccountCodeUpdationService, AccountCodeUpdationService>();

        // Godown status screens live feed (SignalR over the /users hub)
        services.AddSingleton<ERP.Common.IGodownFeedNotifier, GodownFeedNotifier>();

        // Bank Alfalah QR payments
        services.AddScoped<IBankAlfalahQRRepo, BankAlfalahQRRepo>();
        services.AddScoped<IBankAlfalahQRService, BankAlfalahQRService>();

        // User Security Center (devices, sessions, device approvals, alerts) — the per-request
        // session check caches in memory.
        services.AddMemoryCache();
        services.AddScoped<IUserSecurityRepo, UserSecurityRepo>();
        services.AddScoped<IUserSecurityService, UserSecurityService>();

        // Dashboard
        services.AddScoped<IDashboardService, DashboardService>();

        // Reports
        services.AddScoped<IReportService, ReportService>();
        services.AddScoped<IEmployeeCommissionService, EmployeeCommissionService>();
        services.AddScoped<IIncentiveService, IncentiveService>();

        // User / Account
        services.AddScoped<IUserRepo, UserRepo>();
        services.AddScoped<IAccountService, AccountService>();

        // Type
        services.AddScoped<ITypeRepo, TypeRepo>();
        services.AddScoped<ITypeService, TypeService>();

        // Master
        services.AddScoped<IMasterRepo, MasterRepo>();
        services.AddScoped<IMasterService, MasterService>();

        // Control
        services.AddScoped<IControlRepo, ControlRepo>();
        services.AddScoped<IControlService, ControlService>();

        // Control Group (STM-1431)
        services.AddScoped<IControlGroupRepo, ControlGroupRepo>();
        services.AddScoped<IControlGroupService, ControlGroupService>();

        // Branch
        services.AddScoped<IBranchRepo, BranchRepo>();
        services.AddScoped<IBranchService, BranchService>();

        // Company
        services.AddScoped<ICompanyRepo, CompanyRepo>();
        services.AddScoped<ICompanyService, CompanyService>();

        // Category
        services.AddScoped<ICategoryRepo, CategoryRepo>();
        services.AddScoped<ICategoryService, CategoryService>();

        // Series
        services.AddScoped<ISeriesRepo, SeriesRepo>();
        services.AddScoped<ISeriesService, SeriesService>();

        // Bank
        services.AddScoped<IBankRepo, BankRepo>();
        services.AddScoped<IBankService, BankService>();

        // Item
        services.AddScoped<IItemRepo, ItemRepo>();
        services.AddScoped<IItemService, ItemService>();
        services.AddScoped<IItemReportService, ItemReportService>();

        // Capacity
        services.AddScoped<ICapacityRepo, CapacityRepo>();
        services.AddScoped<ICapacityService, CapacityService>();

        // Common Services
        services.AddScoped<IUniqueCodeService, UniqueCodeService>();

        services.AddSingleton<ILoggerManager, LoggerManager>();

        services.AddSingleton<IBackgroundJobClient, BackgroundJobClient>();
        services.AddSingleton<IRecurringJobManager, RecurringJobManager>();

        // Menu
        services.AddScoped<IMenuRepo, MenuRepo>();
        services.AddScoped<IMenuService, MenuService>();

        // Employee
        services.AddScoped<IEmployeeRepo, EmployeeRepo>();
        services.AddScoped<IEmployeeService, EmployeeService>();

        // Zone
        services.AddScoped<IZoneRepo, ZoneRepo>();
        services.AddScoped<IZoneService, ZoneService>();

        // Communication
        services.AddScoped<IEmailService, EmailService>();
        services.AddScoped<ISMSService, SMSService>();
        services.AddScoped<ISecurityLayerService, SecurityLayerService>();

        // Alerts
        services.AddScoped<IAlertRepo, AlertRepo>();
        services.AddScoped<IEmailTemplateRepo, EmailTemplateRepo>();
        services.AddScoped<ISMSTemplateRepo, SMSTemplateRepo>();

        // Transaction
        services.AddScoped<ITransactionRepo, TransactionRepo>();

        // External System
        services.AddScoped<IExternalSystemRepo, ExternalSystemRepo>();
        services.AddScoped<IExternalSystemService, ExternalSystemService>();

        // Store
        services.AddScoped<IStoreRepo, StoreRepo>();
        services.AddScoped<IStoreService, StoreService>();

        // Department
        services.AddScoped<IDepartmentRepo, DepartmentRepo>();
        services.AddScoped<IDepartmentService, DepartmentService>();

        // Designation
        services.AddScoped<IDesignationRepo, DesignationRepo>();
        services.AddScoped<IDesignationService, DesignationService>();

        // Price Change
        services.AddScoped<IPriceChangeRepo, PriceChangeRepo>();
        services.AddScoped<IPriceChangeService, PriceChangeService>();




        // Area
        services.AddScoped<IAreaRepo, AreaRepo>();
        services.AddScoped<IAreaService, AreaService>();

        // Regional Manager
        services.AddScoped<IRegionalManagerRepo, RegionalManagerRepo>();
        services.AddScoped<IRegionalManagerService, RegionalManagerService>();

        // Collector
        services.AddScoped<ICollectorRepo, CollectorRepo>();
        services.AddScoped<ICollectorService, CollectorService>();

        // Verification
        services.AddScoped<IVerificationRepo, VerificationRepo>();
        services.AddScoped<IVerificationService, VerificationService>();

        // Group
        services.AddScoped<IGroupRepo, GroupRepo>();
        services.AddScoped<IGroupService, GroupService>();

        // Customer
        services.AddScoped<ICustomerRepo, CustomerRepo>();
        services.AddScoped<ICustomerService, CustomerService>();

        // Black List
        services.AddScoped<IBlackListRepo, BlackListRepo>();
        services.AddScoped<IBlackListService, BlackListService>();


        // Commission
        services.AddScoped<ICommissionRepo, CommissionRepo>();
        services.AddScoped<ICommissionService, CommissionService>();

        // Quotation
        services.AddScoped<IQuotationRepo, QuotationRepo>();
        services.AddScoped<IQuotationService, QuotationService>();

        // Logs
        services.AddScoped<ICustomerMobileRepo, CustomerMobileRepo>();
        services.AddScoped<ILogRepo, LogRepo>();
        services.AddScoped<ILogService, LogService>();

        // Complaint
        services.AddScoped<ISoftwareComplaintRepo, SoftwareComplaintRepo>();
        services.AddScoped<ISoftwareComplaintService, SoftwareComplaintService>();

        services.AddScoped<IComplaintRepository, ComplaintRepository>();
        services.AddScoped<IComplaintService, ComplaintService>();

        // HR - JobPosting
        services.AddScoped<IJobPostingRepo, JobPostingRepo>();
        services.AddScoped<IJobPostingService, JobPostingService>();

        // HR - Holiday
        services.AddScoped<IHolidayRepo, HolidayRepo>();
        services.AddScoped<IHolidayService, HolidayService>();

        // HR - Leave
        services.AddScoped<ILeaveRepo, LeaveRepo>();
        services.AddScoped<ILeaveService, LeaveService>();

        // HR - LeaveType
        services.AddScoped<ILeaveTypeRepo, LeaveTypeRepo>();
        services.AddScoped<ILeaveTypeService, LeaveTypeService>();

        // HR - LeaveLedger (balance engine)
        services.AddScoped<ILeaveLedgerRepo, LeaveLedgerRepo>();
        services.AddScoped<ILeaveLedgerService, LeaveLedgerService>();

        // HR - HRPolicy (configurable rule-sets + employee assignment)
        services.AddScoped<IHRPolicyRepo, HRPolicyRepo>();
        services.AddScoped<IHRPolicyService, HRPolicyService>();

        // HR - JobApplication
        services.AddScoped<IJobApplicationRepo, JobApplicationRepo>();
        services.AddScoped<IJobApplicationService, JobApplicationService>();

        // HR - EmployeeForm
        services.AddScoped<IMasterEmployeeRepo, MasterEmployeeRepo>();
        services.AddScoped<IMasterEmployeeService, MasterEmployeeService>();

        // HR - EmployeeDashboard (Workforce Demographics + Employee Dashboard)
        services.AddScoped<IEmployeeDashboardRepo, EmployeeDashboardRepo>();
        services.AddScoped<IEmployeeDashboardService, EmployeeDashboardService>();

        // HR - Machine
        services.AddScoped<IMachineRepo, MachineRepo>();
        services.AddScoped<IMachineService, MachineService>();

        // HR - AttendanceLog
        services.AddScoped<IAttendanceRecordRepo, AttendanceRecordRepo>();
        services.AddScoped<IAttendanceRecordService, AttendanceRecordService>();

        // HR - AttendanceEOD (Step 10 day-close engine)
        services.AddScoped<IAttendanceEODRepo, AttendanceEODRepo>();
        services.AddScoped<IAttendanceEODService, AttendanceEODService>();

        // Notification (generic, reused by any module — Step 6)
        services.AddScoped<INotificationRepo, NotificationRepo>();
        services.AddScoped<INotificationService, NotificationService>();

        // Whatsapp
        services.AddScoped<IWhatsappMessageLogsRepo, WhatsappMessageLogsRepo>();
        services.AddScoped<IWhatsappMessageLogsService, WhatsappMessageLogsService>();
        services.AddScoped<IWhatsappInboxRepo, WhatsappInboxRepo>();
        services.AddScoped<IWhatsappInboxService, WhatsappInboxService>();





        services.AddScoped<IBookedIncentiveHistoryRepo, BookedIncentiveHistoryRepo>();

        // Software Invoice
        services.AddScoped<ISoftwareInvoiceRepo, SoftwareInvoiceRepo>();
        services.AddScoped<ISoftwareInvoiceService, SoftwareInvoiceService>();

        // Maintenance
        services.AddScoped<IBasicMaintenanceRepository, BasicMaintenanceRepository>();
        services.AddScoped<IBasicMaintenanceService, BasicMaintenanceService>();

        // Installer
        services.AddScoped<IInstallerRepo, InstallerRepo>();
        services.AddScoped<IInstallerService, InstallerService>();

        services.AddScoped<IInstallerPriceListRepo, InstallerPriceListRepo>();
        services.AddScoped<IInstallerPriceListService, InstallerPriceListService>();
        #endregion

        #region Hangfire Job Interfaces

        services.AddScoped<IEmailJob, EmailJob>();

        #endregion
        return services;
    }
}