using ERP.Common;
using ERP.Common.ViewModel;
using ERP.Repository.Model;
using ERP.Repository.Model.Domain;
using ERP.Repository.Model.Domain.HR;
using ERP.Repository.SeedData;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using System.Text.Json;

namespace ERP.Repository
{
    public class DbContext : IdentityDbContext<User>
    {
        public DbContext(DbContextOptions<DbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.ApplyConfiguration(new RoleConfiguration());
            builder.ApplyConfiguration(new IdentityUserConfiguration());
            builder.ApplyConfiguration(new BranchConfiguration());
            builder.ApplyConfiguration(new MenuConfiguration());

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                WriteIndented = true
            };

            builder.Entity<User>()
            .Property(u => u.FranchiseList)
            .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<FranchiseVM>>(v, options));


            builder.Entity<SoftwareComplaint>()
             .Property(u => u.Documents)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<DocumentVM>>(v, options));

            builder.Entity<SoftwareComplaint>()
            .Property(u => u.Chats)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<List<MessageVM>>(v, options));

            builder.Entity<CustomerComplaint>()
            .Property(u => u.Chat)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<List<MessageVM>>(v, options));

            builder.Entity<SoftwareInvoice>()
             .Property(u => u.Documents)
             .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<DocumentVM>(v, options));

            builder.Entity<Header>()
            .Property(u => u.CashPaymentDetail)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<SaleTypeHeaderVM>(v, options));

            builder.Entity<Header>()
            .Property(u => u.ChequePaymentDetail)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<SaleTypeHeaderVM>(v, options));

            builder.Entity<Header>()
            .Property(u => u.OnlinePaymentDetail)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<SaleTypeHeaderVM>(v, options));

            builder.Entity<Header>()
            .Property(u => u.CreditCardPaymentDetail)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<SaleTypeHeaderVM>(v, options));

            builder.Entity<Header>()
            .Property(u => u.TemporaryPaymentDetail)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<SaleTypeHeaderVM>(v, options));

            builder.Entity<WhatsappMessageLog>()
            .Property(u => u.Response)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<WhatsappAPIResponseVM>(v, options));

            builder.Entity<Item>()
            .Property(u => u.ShopifyIds)
            .HasConversion(
                v => JsonSerializer.Serialize(v, options),
                v => JsonSerializer.Deserialize<List<ShopifyProductIds>>(v, options));

            /// <summary>
            /// It is used to set the Unique Attribute.
            /// </summary>
            builder.Entity<User>()
                .HasIndex(u => u.UserCode)
                .IsUnique();

            builder.Entity<Employee>()
               .HasIndex(u => u.Code);

            // User Security Center: a device is per user; every request looks a session up by Id
            // (its key); alerts and approvals are listed per user and status.
            builder.Entity<UserDevice>().HasIndex(d => new { d.UserId, d.DeviceKeyHash }).IsUnique();
            builder.Entity<UserDevice>().HasIndex(d => d.DeviceKeyHash);
            builder.Entity<UserLoginSession>().HasIndex(d => new { d.UserId, d.EndedAt });
            builder.Entity<DeviceApprovalRequest>().HasIndex(d => new { d.UserId, d.RequestStatus });
            builder.Entity<UserSecurityAlert>().HasIndex(d => new { d.ReviewStatus, d.CreationDate });
            builder.Entity<UserSecurityAlert>().HasIndex(d => d.UserId);

            builder.Entity<PriceChangeDetail>()
              .HasIndex(d => new { d.TransactionYear, d.CreationDate, d.ItemCode });

            builder.Entity<Master>()
            .HasIndex(d => new { d.AccountCode });

            builder.Entity<CustomerMobileDirectory>()
            .HasIndex(d => new { d.MobileNumber, d.BranchCode })
            .IsUnique();

            // WhatsApp inbox: webhook status lookups (WamId), chat list (last message per number),
            // template filter. Campaigns put tens of thousands of rows here.
            builder.Entity<WhatsappMessage>().HasIndex(d => d.WamId);
            builder.Entity<WhatsappMessage>().HasIndex(d => new { d.MobileNumber, d.CreationDate });
            builder.Entity<WhatsappMessage>().HasIndex(d => d.TemplateName);

            builder.Entity<Header>()
           .HasIndex(d => new { d.TransactionYear, d.BranchCode, d.Type, d.TransactionNumber })
           .IsUnique();

            builder.Entity<InstallmentDocumentHeader>()
            .HasIndex(d => new { d.TransactionType, d.TransactionNumber })
            .IsUnique();

            builder.Entity<BasicMaintenance>()
            .HasIndex(x => new { x.Type, x.Code })
            .IsUnique();

            builder.Entity<CustomerComplaint>()
           .HasIndex(x => new { x.TransactionNumber })
           .IsUnique();

            builder.Entity<InstallerHeader>()
           .HasIndex(x => new { x.TransactionNumber });

            builder.Entity<InstallerDetails>()
           .HasIndex(x => new { x.TransactionNumber });

            #region CHANGE LOG
            builder.Entity<Branch>()
           .Property(u => u.ChangeLogs)
           .HasConversion(
            v => JsonSerializer.Serialize(v, options),
            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<UserActivityLog>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<List<ChangeLogDetail>>(v, options));

            builder.Entity<Header>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
                v => JsonSerializer.Serialize(v, options),
                v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<Header>()
            .Property(u => u.FBRLogs)
            .HasConversion(
                v => JsonSerializer.Serialize(v, options),
                v => JsonSerializer.Deserialize<List<FBRLog>>(v, options));

            builder.Entity<Transaction>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
                v => JsonSerializer.Serialize(v, options),
                v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<ItemSerialNumberHistory>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
                v => JsonSerializer.Serialize(v, options),
                v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<Ledger>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
                v => JsonSerializer.Serialize(v, options),
                v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<Detail>()
           .Property(u => u.ChangeLogs)
           .HasConversion(
               v => JsonSerializer.Serialize(v, options),
               v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));


            builder.Entity<SoftwareComplaint>()
           .Property(u => u.ChangeLogs)
           .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<SoftwareComplaint>()
           .Property(u => u.StatusChangeLogs)
           .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<BlackListNumber>()
           .Property(u => u.ChangeLogs)
           .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<Item>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<Customer>()
           .Property(u => u.ChangeLogs)
           .HasConversion(
            v => JsonSerializer.Serialize(v, options),
            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<Master>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<Employee>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<CustomerComplaint>()
           .Property(u => u.ChangeLogs)
           .HasConversion(
            v => JsonSerializer.Serialize(v, options),
            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<CustomerComplaint>()
            .Property(u => u.StatusChangeLogs)
            .HasConversion(
            v => JsonSerializer.Serialize(v, options),
            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<InstallerHeader>()
           .Property(u => u.ChangeLogs)
           .HasConversion(
            v => JsonSerializer.Serialize(v, options),
            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<InstallerHeader>()
            .Property(u => u.StatusChangeLogs)
            .HasConversion(
            v => JsonSerializer.Serialize(v, options),
            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<InstallerDetails>()
           .Property(u => u.ChangeLogs)
           .HasConversion(
            v => JsonSerializer.Serialize(v, options),
            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<InstallerPriceList>()
           .Property(u => u.ChangeLogs)
           .HasConversion(
            v => JsonSerializer.Serialize(v, options),
            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<InstallmentCustomerRequiredDoc>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<InstallmentDocumentHeader>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<InstallmentDocumentTransaction>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<IncentiveHistory>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<SoftwareInvoice>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
            v => JsonSerializer.Serialize(v, options),
            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<User>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
            v => JsonSerializer.Serialize(v, options),
            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            #region HR

            builder.Entity<JobPosting>()
            .Property(u => u.EligibilityInfo)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<JobEligibilityVM>(v, options));

            builder.Entity<JobPosting>()
             .Property(u => u.RoleInfo)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<JobRoleVM>(v, options));

            builder.Entity<JobPosting>()
             .Property(u => u.DetailInfo)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<JobDetailVM>(v, options));

            builder.Entity<JobPosting>()
             .Property(u => u.ChangeLogs)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<JobPosting>()
             .Property(u => u.StatusChangeLogs)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<Holiday>()
             .Property(u => u.ChangeLogs)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<Machine>()
             .Property(u => u.ChangeLogs)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<Leave>()
             .Property(u => u.ChangeLogs)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<LeaveType>()
             .Property(u => u.ChangeLogs)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<HRPolicy>()
             .Property(u => u.ChangeLogs)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<HRPolicySeasonalWindow>()
             .Property(u => u.ChangeLogs)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            // PersonalInfo is mapped as an owned JSON column (not a value-converted blob) so that
            // EF can translate nested property access (ApplicantName / Cnic / Contact ...) into
            // SQL JSON_VALUE for server-side filtering. Column name stays "PersonalInfo".
            builder.Entity<JobApplication>()
             .OwnsOne(u => u.PersonalInfo, b => b.ToJson());

            builder.Entity<JobApplication>()
             .Property(u => u.ExperienceInfo)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<ApplicantExperienceVM>(v, options));

            builder.Entity<JobApplication>()
             .Property(u => u.ReferenceInfo)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<ApplicantReferenceVM>(v, options));

            builder.Entity<JobApplication>()
              .Property(u => u.ChangeLogs)
              .HasConversion(
               v => JsonSerializer.Serialize(v, options),
               v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<JobApplication>()
             .Property(u => u.StatusChangeLogs)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            // ---------- EmployeeForm (sections + lists stored as JSON) ----------
            builder.Entity<MasterEmployee>()
             .Property(u => u.Conveyance)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<EmployeeConveyanceVM>(v, options));

            builder.Entity<MasterEmployee>()
             .Property(u => u.LastEmployment)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<EmployeeLastEmpVM>(v, options));

            builder.Entity<MasterEmployee>()
             .Property(u => u.Skills)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<EmployeeSkillsVM>(v, options));

            builder.Entity<MasterEmployee>()
             .Property(u => u.Family)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<EmployeeFamilyVM>(v, options));

            builder.Entity<MasterEmployee>()
             .Property(u => u.FinalInfo)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<EmployeeFinalInfoVM>(v, options));

            builder.Entity<MasterEmployee>()
             .Property(u => u.Declaration)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<EmployeeDeclarationVM>(v, options));

            builder.Entity<MasterEmployee>()
             .Property(u => u.OfficeUse)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<EmployeeOfficeUseVM>(v, options));

            builder.Entity<MasterEmployee>()
             .Property(u => u.Education)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<EmployeeEducationVM>>(v, options));

            builder.Entity<MasterEmployee>()
             .Property(u => u.PrevEmployment)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<EmployeePrevEmploymentVM>>(v, options));

            builder.Entity<MasterEmployee>()
             .Property(u => u.Children)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<EmployeeChildVM>>(v, options));

            builder.Entity<MasterEmployee>()
             .Property(u => u.Siblings)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<EmployeeSiblingVM>>(v, options));

            builder.Entity<MasterEmployee>()
             .Property(u => u.References)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<EmployeeReferenceVM>>(v, options));

            builder.Entity<MasterEmployee>()
              .Property(u => u.ChangeLogs)
              .HasConversion(
               v => JsonSerializer.Serialize(v, options),
               v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<MasterEmployee>()
             .Property(u => u.StatusChangeLogs)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            // ---------- AttendanceLog (biometric punches Timestamp) ----------
            // AttendanceLog 
            builder.Entity<AttendanceLog>()
                .HasIndex(x => x.Timestamp);
            
            builder.Entity<EmployeeAttendanceRecord>()
             .Property(u => u.ChangeLogs)
             .HasConversion(
              v => JsonSerializer.Serialize(v, options),
              v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<MasterEmployee>()
            .Property(u => u.Documents)
            .HasConversion(
             v => JsonSerializer.Serialize(v, options),
             v => JsonSerializer.Deserialize<List<DocumentVM>>(v, options));

            #endregion



            #region QUOTATION
            builder.Entity<Quotation_Header>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
                v => JsonSerializer.Serialize(v, options),
                v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<Quotation_Detail>()
           .Property(u => u.ChangeLogs)
           .HasConversion(
               v => JsonSerializer.Serialize(v, options),
               v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));
            #endregion

            #region COMMISSION
            builder.Entity<CommissionHeader>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
                v => JsonSerializer.Serialize(v, options),
                v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<CommissionDetail>()
           .Property(u => u.ChangeLogs)
           .HasConversion(
               v => JsonSerializer.Serialize(v, options),
               v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));
            #endregion

            #region PRICE CHANGE
            builder.Entity<PriceChangeHeader>()
            .Property(u => u.ChangeLogs)
            .HasConversion(
                v => JsonSerializer.Serialize(v, options),
                v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            builder.Entity<PriceChangeDetail>()
           .Property(u => u.ChangeLogs)
           .HasConversion(
               v => JsonSerializer.Serialize(v, options),
               v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

            #endregion

            #endregion

            #region COMPLAINT TYPES JUNCTION TABLE FLUANT API
            // Technician relationship
            builder.Entity<CustomerComplaint>()
                .HasOne(x => x.Technician)
                .WithMany(x => x.TechnicianComplaints)
                .HasForeignKey(x => x.TechnicianId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<CustomerComplaint>()
                .HasOne(x => x.ComplaintType)
                .WithMany()
                .HasForeignKey(x => x.ComplaintTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            // Complaint Types relationship
            builder.Entity<CustomerComplaint>()
                .HasMany(x => x.ComplaintTypes)
                .WithMany(x => x.ComplaintTypeComplaints)
                .UsingEntity<ComplaintComplaintTypes>(
                    // A complaint type that is still linked must not be hard-deletable.
                    j => j.HasOne(x => x.ComplaintType)
                          .WithMany()
                          .HasForeignKey(x => x.ComplaintTypeId)
                          .OnDelete(DeleteBehavior.Restrict),
                    // Link rows die with their complaint; they carry no history of their own.
                    j => j.HasOne(x => x.Complaint)
                          .WithMany()
                          .HasForeignKey(x => x.ComplaintId)
                          .OnDelete(DeleteBehavior.Restrict),
                    // One row per complaint + type pair.
                    j => j.HasKey(x => new { x.ComplaintId, x.ComplaintTypeId }));
            #endregion

            #region INDEXING

            #region TransactionIndex

            builder.Entity<Transaction>()
            .Property(u => u.CalculatedActualRate)
               .HasComputedColumnSql(
                    "\"PurchaseRate\" + \"HeadOfficeOverhead\" - (\"EarlyPaymentDiscount\" + \"RebateDiscount\" + \"SpecialDiscount\" + \"SlabDiscount\" + \"SellInIncentive\" + \"SellOutIncentive\" + \"QuarterDiscount\" + \"TourDiscount\" + \"Other1\" + \"Other2\" + \"Other3\" + \"Other4\" + \"Other5\" + \"AnnualIncentive\")",
                    stored: true);

            builder.Entity<Transaction>()
             .HasIndex(d => d.TransactionYear);

            builder.Entity<Transaction>()
             .HasIndex(d => d.TransactionDate);

            builder.Entity<Transaction>()
             .HasIndex(d => d.Type);

            builder.Entity<Transaction>()
             .HasIndex(d => d.ReferenceCode);

            builder.Entity<Transaction>()
             .HasIndex(d => d.EmployeeCode);

            builder.Entity<Transaction>()
            .HasIndex(d => d.SerialNumbers)
            .HasMethod("gin");

            builder.Entity<InstallmentDocumentHeader>()
             .HasIndex(d => d.AccountCode);
            #endregion

            #region Item Serial Number History
            builder.Entity<ItemSerialNumberHistory>()
             .HasIndex(d => d.TransactionDate);

            builder.Entity<ItemSerialNumberHistory>()
             .HasIndex(d => d.TransactionYear);

            builder.Entity<ItemSerialNumberHistory>()
             .HasIndex(d => d.Type);

            builder.Entity<ItemSerialNumberHistory>()
             .HasIndex(d => d.SerialNumber);
            #endregion

            #region Ledger
            builder.Entity<Ledger>()
            .HasIndex(d => new { d.TransactionYear });

            builder.Entity<Ledger>()
            .HasIndex(d => new { d.TransactionDate });

            builder.Entity<Ledger>()
            .HasIndex(d => new { d.Type });

            builder.Entity<Ledger>()
            .HasIndex(d => new { d.AccountCode });

            builder.Entity<Ledger>()
           .HasIndex(d => new { d.ReferenceCode });

            builder.Entity<Ledger>()
            .HasIndex(d => d.InstallmentCode);

            builder.Entity<Ledger>()
            .HasIndex(d => d.InvoiceNumber);

            builder.Entity<Ledger>()
            .HasIndex(d => d.IncentiveCategory);

            builder.Entity<Ledger>()
            .HasIndex(d => d.IncentiveType);
            #endregion

            #region Detail
            builder.Entity<Detail>()
            .HasIndex(d => new { d.TransactionYear });

            builder.Entity<Detail>()
            .HasIndex(d => new { d.TransactionDate });

            builder.Entity<Detail>()
            .HasIndex(d => new { d.Type });

            builder.Entity<Detail>()
            .HasIndex(d => new { d.AccountCode });

            builder.Entity<Detail>()
           .HasIndex(d => new { d.ReferenceCode });

            builder.Entity<Detail>()
            .HasIndex(d => d.EmployeeCode);

            builder.Entity<Detail>()
            .HasIndex(d => d.SerialNumbers)
            .HasMethod("gin");
            #endregion

            #region Header
            builder.Entity<Header>()
            .HasIndex(d => new { d.TransactionYear });

            builder.Entity<Header>()
           .HasIndex(d => d.TransactionDate);

            builder.Entity<Header>()
           .HasIndex(d => new { d.Type });

            builder.Entity<Header>()
            .HasIndex(d => new { d.ReferenceCode });

            builder.Entity<Header>()
           .HasIndex(d => new { d.SalaryType });
            #endregion

            #region Installment_Detail
            builder.Entity<Installment_Detail>()
             .HasIndex(d => d.TransactionYear);

            builder.Entity<Installment_Detail>()
             .HasIndex(d => d.TransactionDate);

            builder.Entity<Installment_Detail>()
             .HasIndex(d => d.Type);

            builder.Entity<Installment_Detail>()
             .HasIndex(d => d.ReferenceCode);

            builder.Entity<Installment_Detail>()
             .HasIndex(d => d.EmployeeCode);

            builder.Entity<Installment_Detail>()
             .HasIndex(d => d.InstallmentCode);
            #endregion

            #region Installment_Header
            builder.Entity<Installment_Header>()
            .HasIndex(d => new { d.TransactionYear });

            builder.Entity<Installment_Header>()
           .HasIndex(d => d.TransactionDate);

            builder.Entity<Installment_Header>()
           .HasIndex(d => new { d.Type });

            builder.Entity<Installment_Header>()
            .HasIndex(d => new { d.ReferenceCode });
            #endregion

            #region Customer
            builder.Entity<Customer>()
            .HasIndex(d => new { d.Code });
            #endregion

            #region Item
            builder.Entity<Item>()
            .HasIndex(d => d.BranchVisibility)
            .HasMethod("gin");
            #endregion

            #region OldUser
            builder.Entity<OldUser>()
            .HasIndex(d => new { d.Code });
            #endregion

            #region OldLog
            builder.Entity<OldLog>()
            .HasIndex(d => d.TransactionDate);

            builder.Entity<OldLog>()
             .HasIndex(d => d.Type);

            builder.Entity<OldLog>()
             .HasIndex(d => d.UserCode);

            #endregion

            #region UserActivityLog
            builder.Entity<UserActivityLog>()
            .HasIndex(d => d.Type);

            builder.Entity<UserActivityLog>()
             .HasIndex(d => d.TransactionNumber);

            builder.Entity<UserActivityLog>()
             .HasIndex(d => d.Username);

            builder.Entity<UserActivityLog>()
             .HasIndex(d => d.Priority);
            #endregion

            #region BankTransactions
            builder.Entity<BankTransaction>()
            .HasIndex(d => d.Amount);

            builder.Entity<BankTransaction>()
             .HasIndex(d => d.ReferenceNumber);

            builder.Entity<BankTransaction>()
             .HasIndex(d => d.FromBank);

            builder.Entity<BankTransaction>()
             .HasIndex(d => d.ToBank);

            builder.Entity<BankTransaction>()
             .HasIndex(d => d.AccountTitle);
            #endregion

            #region Incentive History
            builder.Entity<IncentiveHistory>()
            .HasIndex(d => d.PurchaseField);

            builder.Entity<IncentiveHistory>()
            .HasIndex(d => d.Date);
            #endregion

            #region HR Indexing
            builder.Entity<EmployeeAttendanceRecord>()
                .HasIndex(x => new { x.MasterEmployeeId, x.Date })
                .IsUnique();
            builder.Entity<AttendanceLog>()
                .HasIndex(x => new { x.Timestamp, x.MasterEmployeeId, x.AttendanceState })
                .IsUnique();
            #endregion

            #endregion

            #region Global Filters

            //User
            builder.Entity<UserBranch>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<UserLocation>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //User Privilige
            builder.Entity<UserPrivilige>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //CustomerComplaint
            builder.Entity<CustomerComplaint>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //ComplaintComplaintTypes Junction Table
            builder.Entity<ComplaintComplaintTypes>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Type
            builder.Entity<Type>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Control Code
            builder.Entity<Control>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Control Group
            builder.Entity<ControlGroup>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Company
            builder.Entity<Company>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Category
            builder.Entity<Category>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Capacity
            builder.Entity<Capacity>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Series
            builder.Entity<Series>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Department
            builder.Entity<Department>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Designation
            builder.Entity<Designation>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Employee
            builder.Entity<Employee>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Store
            builder.Entity<Store>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Regional Manager
            builder.Entity<RegionalManager>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Area Manager
            builder.Entity<Area>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Collector
            builder.Entity<Collector>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Verification
            builder.Entity<Verification>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Item
            builder.Entity<Item>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Customer
            builder.Entity<Customer>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //BlackListNumber
            builder.Entity<BlackListNumber>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //Customer Mobile Directory
            builder.Entity<CustomerMobileDirectory>().HasQueryFilter(x =>
            x.Status != (int)Common.Status.Deleted);

            //Header
            builder.Entity<Header>().HasQueryFilter(x =>
            x.Status != (int)Common.Status.Deleted);

            //For Ledger Table
            builder.Entity<Ledger>().HasQueryFilter(x =>
             x.Status != (int)Common.Status.Deleted);

            //For Transactions Table
            builder.Entity<Transaction>().HasQueryFilter(x =>
             x.Status != (int)Common.Status.Deleted);

            //For Item Serial Number History Table
            builder.Entity<ItemSerialNumberHistory>().HasQueryFilter(x =>
             x.Status != (int)Common.Status.Deleted);

            //For Detail Table
            builder.Entity<Detail>().HasQueryFilter(x =>
             x.Status != (int)Common.Status.Deleted);

            //For Franchise Price Change Table
            builder.Entity<FranchisePriceChangeDetail>().HasQueryFilter(x =>
             x.Status != (int)Common.Status.Deleted);

            //For Commission Header Table
            builder.Entity<CommissionHeader>().HasQueryFilter(x =>
             x.Status != (int)Common.Status.Deleted);

            //For Commission Detail Table
            builder.Entity<CommissionDetail>().HasQueryFilter(x =>
             x.Status != (int)Common.Status.Deleted);

            //Installment Header
            builder.Entity<Installment_Header>().HasQueryFilter(x =>
            x.Status != (int)Common.Status.Deleted);

            //For Installment Detail Table
            builder.Entity<Installment_Detail>().HasQueryFilter(x =>
             x.Status != (int)Common.Status.Deleted);

            // Quotation Header
            builder.Entity<Quotation_Header>().HasQueryFilter(x =>
            x.Status != (int)Common.Status.Deleted);

            //For Quotation Detail Table
            builder.Entity<Quotation_Detail>().HasQueryFilter(x =>
             x.Status != (int)Common.Status.Deleted);

            //For Customer Booking Table
            builder.Entity<CustomerBooking>().HasQueryFilter(x =>
             x.Status != (int)Common.Status.Deleted);


            //Here we need only Active Status Because We
            //Have Queue feature in price list updation

            //For Price Change Table
            builder.Entity<PriceChangeHeader>().HasQueryFilter(x =>
             x.Status == (int)Common.Status.Active);

            //For Price Change Table
            builder.Entity<PriceChangeDetail>().HasQueryFilter(x =>
             x.Status == (int)Common.Status.Active);


            //Installment Store

            //For Installment Store
            builder.Entity<InstallmentStore>().HasQueryFilter(x =>
             x.Status != (int)Status.Deleted);

            //For Installment Document
            builder.Entity<InstallmentDocument>().HasQueryFilter(x =>
             x.Status != (int)Status.Deleted);

            //For Installment Customer Required Document
            builder.Entity<InstallmentCustomerRequiredDoc>().HasQueryFilter(x =>
             x.Status != (int)Status.Deleted);

            //For Installment Document Header
            builder.Entity<InstallmentDocumentHeader>().HasQueryFilter(x =>
             x.Status != (int)Status.Deleted);

            //For Installment Document Transaction
            builder.Entity<InstallmentDocumentTransaction>().HasQueryFilter(x =>
             x.Status != (int)Status.Deleted);

            //For Incentive History
            builder.Entity<IncentiveHistory>().HasQueryFilter(x =>
             x.Status != (int)Status.Deleted);

            //Invoice Software
            builder.Entity<SoftwareInvoice>().HasQueryFilter(x =>
            x.Status != (int)Common.Status.Deleted);

            builder.Entity<BasicMaintenance>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<InstallerHeader>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<InstallerDetails>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<InstallerPriceList>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<JobPosting>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<Holiday>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<Leave>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<LeaveType>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<HRPolicy>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<HRPolicyWeeklyOff>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<HRPolicyLateBand>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<HRPolicyDeductionRule>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            // Rule rows die with their policy; a referenced LeaveType must not be
            // hard-deletable while rules point at it.
            builder.Entity<HRPolicyDeductionRule>()
                .HasOne(x => x.DeductLeaveType)
                .WithMany()
                .HasForeignKey(x => x.DeductLeaveTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<HRPolicySeasonalWindow>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<HRPolicySeasonalWindowOff>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            // A window may outlive interest in its policy, but never dangle.
            builder.Entity<HRPolicySeasonalWindow>()
                .HasOne(x => x.Policy)
                .WithMany()
                .HasForeignKey(x => x.PolicyId)
                .OnDelete(DeleteBehavior.Restrict);

            // At most ONE live default policy — the fallback for unassigned employees.
            builder.Entity<HRPolicy>()
                .HasIndex(x => x.IsDefault)
                .IsUnique()
                .HasFilter("\"IsDefault\" = TRUE AND \"Status\" <> 5");

            // Employees keep their policy assignment even if the policy row is soft-deleted;
            // restrict hard deletes so assignments can never dangle.
            builder.Entity<MasterEmployee>()
                .HasOne(x => x.Policy)
                .WithMany()
                .HasForeignKey(x => x.PolicyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<LeaveDay>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            // One row per day inside a request — duplicates would double-charge the ledger.
            builder.Entity<LeaveDay>()
                .HasIndex(x => new { x.LeaveId, x.Date })
                .IsUnique();

            builder.Entity<LeaveLedger>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            // One Allocation / one CarryForward per employee+type+year — the DB-level
            // idempotency guard behind the yearly allocation job.
            builder.Entity<LeaveLedger>()
                .HasIndex(x => new { x.MasterEmployeeId, x.LeaveTypeId, x.Year, x.EntryType })
                .IsUnique()
                .HasFilter("\"EntryType\" IN (1, 2)");

            builder.Entity<JobApplication>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<MasterEmployee>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<AttendanceLog>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            builder.Entity<Machine>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            // One ADMS device SN maps to exactly one live machine (NULLs allowed for relay machines;
            // a soft-deleted machine releases its SN so the device can be re-registered).
            builder.Entity<Machine>()
                .HasIndex(x => x.SerialNumber)
                .IsUnique()
                .HasFilter("\"Status\" <> 5");
            // Users who see the machine on their dashboard; existing rows start with nobody picked.
            builder.Entity<Machine>()
                .Property(x => x.DashboardUserIds)
                .HasDefaultValueSql("'{}'");
           
            builder.Entity<EmployeeAttendanceRecord>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            #endregion
        }

        public DbSet<Branch> Branches { get; set; }
        public DbSet<Menu> Menu { get; set; }
        public DbSet<ExternalSystem> ExternalSystems { get; set; }
        public DbSet<EmailTemplate> EmailTemplates { get; set; }
        public DbSet<SMSTemplate> SMSTemplates { get; set; }
        public DbSet<Alert> Alerts { get; set; }
        public DbSet<UserPrivilige> UserPriviliges { get; set; }
        public DbSet<UserBranch> UserBranches { get; set; }
        public DbSet<UserLocation> UserLocations { get; set; }
        public DbSet<Company> Companies { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Capacity> Capacities { get; set; }
        public DbSet<Series> Series { get; set; }
        public DbSet<Type> Types { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<CustomerMobileDirectory> CustomerMobileDirectories { get; set; }
        public DbSet<Header> Headers { get; set; }
        public DbSet<Employee> Employees { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<ItemSerialNumberHistory> ItemSerialNumberHistories { get; set; }
        public DbSet<Zone> Zones { get; set; }
        public DbSet<Ledger> Ledgers { get; set; }
        public DbSet<Detail> Details { get; set; }
        public DbSet<Master> Masters { get; set; }
        public DbSet<Bank> Banks { get; set; }
        public DbSet<GlobalVariable> GlobalVariables { get; set; }
        public DbSet<PriceChangeHeader> PriceChangeHeaders { get; set; }
        public DbSet<PriceChangeDetail> PriceChangeDetails { get; set; }
        public DbSet<Store> Stores { get; set; }
        public DbSet<Designation> Designations { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Franchise> Franchises { get; set; }
        public DbSet<FranchiseItem> FranchiseItems { get; set; }

        public DbSet<CustomerBooking> CustomerBookings { get; set; }
        public DbSet<Area> Areas { get; set; }
        public DbSet<RegionalManager> RegionalManagers { get; set; }
        public DbSet<Collector> Collectors { get; set; }
        public DbSet<Verification> Verifications { get; set; }
        public DbSet<Group> Groups { get; set; }
        public DbSet<Control> Controls { get; set; }
        public DbSet<ControlGroup> ControlGroups { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<BlackListNumber> BlackListNumbers { get; set; }
        public DbSet<CustomerComplaint> CustomerComplaints { get; set; }
        public DbSet<ComplaintComplaintTypes> ComplaintComplaintTypes { get; set; }

        public DbSet<FranchisePriceChangeHeader> FranchisePriceChangeHeaders { get; set; }
        public DbSet<FranchisePriceChangeDetail> FranchisePriceChangeDetails { get; set; }

        public DbSet<CommissionHeader> CommissionHeaders { get; set; }
        public DbSet<CommissionDetail> CommissionDetails { get; set; }

        public DbSet<APIFaultLog> APIFaultLogs { get; set; }

        public DbSet<Notification> Notifications { get; set; }


        public DbSet<OldLog> OldLogs { get; set; }
        public DbSet<OldUser> OldUsers { get; set; }


        public DbSet<Installment_Header> Installment_Headers { get; set; }
        public DbSet<Installment_Detail> Installment_Details { get; set; }


        public DbSet<Quotation_Header> Quotation_Header { get; set; }
        public DbSet<Quotation_Detail> Quotation_Detail { get; set; }

        public DbSet<UserActivityLog> UserActivityLogs { get; set; }

        public DbSet<SoftwareComplaint> SoftwareComplaints { get; set; }
        public DbSet<SoftwareInvoice> SoftwareInvoices { get; set; }
        #region HR
        public DbSet<JobPosting> JobPostings { get; set; }
        public DbSet<Holiday> Holidays { get; set; }
        public DbSet<Leave> Leaves { get; set; }
        public DbSet<LeaveDay> LeaveDays { get; set; }
        public DbSet<LeaveType> LeaveTypes { get; set; }
        public DbSet<LeaveLedger> LeaveLedgers { get; set; }
        public DbSet<AttendanceSalaryDeduction> AttendanceSalaryDeductions { get; set; }
        public DbSet<HRPolicy> HRPolicies { get; set; }
        public DbSet<HRPolicyWeeklyOff> HRPolicyWeeklyOffs { get; set; }
        public DbSet<HRPolicyLateBand> HRPolicyLateBands { get; set; }
        public DbSet<HRPolicyDeductionRule> HRPolicyDeductionRules { get; set; }
        public DbSet<HRPolicySeasonalWindow> HRPolicySeasonalWindows { get; set; }
        public DbSet<HRPolicySeasonalWindowOff> HRPolicySeasonalWindowOffs { get; set; }
        public DbSet<JobApplication> JobApplications { get; set; }
        public DbSet<MasterEmployee> MasterEmployees { get; set; }
        public DbSet<EmployeeAttendanceRecord> EmployeeAttendanceRecords { get; set; }
        public DbSet<AttendanceLog> AttendanceLogs { get; set; }
        public DbSet<Machine> Machines { get; set; }
        #endregion
        public DbSet<WACompaign> WACompaigns { get; set; }
        public DbSet<WhatsappMessageLog> WhatsappMessageLogs { get; set; }
        public DbSet<WhatsappMessage> WhatsappMessages { get; set; }

        public DbSet<BankTransaction> BankTransactions { get; set; }
        public DbSet<IncentiveHistory> IncentiveHistories { get; set; }

        //Audit trail of the A/C Code Updation utility - carries the ledger ids each run touched,
        //which is what an undo replays.
        public DbSet<AccountCodeUpdationLog> AccountCodeUpdationLogs { get; set; }

        //Bank Alfalah QR payment notifications - every one, accepted or not (the bank never re-sends).
        public DbSet<BankQRNotification> BankQRNotifications { get; set; }

        //User Security Center - devices, sessions, device approvals, alerts.
        public DbSet<UserDevice> UserDevices { get; set; }
        public DbSet<UserLoginSession> UserLoginSessions { get; set; }
        public DbSet<DeviceApprovalRequest> DeviceApprovalRequests { get; set; }
        public DbSet<UserSecurityAlert> UserSecurityAlerts { get; set; }

        //Installment Stores
        public DbSet<InstallmentStore> InstallmentStores { get; set; }
        public DbSet<InstallmentDocument> InstallmentDocuments { get; set; }
        public DbSet<InstallmentCustomerRequiredDoc> InstallmentCustomerRequiredDocs { get; set; }

        public DbSet<InstallmentDocumentHeader> InstallmentDocumentHeaders { get; set; }
        public DbSet<InstallmentDocumentTransaction> InstallmentDocumentTransactions { get; set; }
        public DbSet<BasicMaintenance> BasicMaintenances { get; set; }
        public DbSet<InstallerHeader> InstallerHeader { get; set; }
        public DbSet<InstallerDetails> InstallerDetails { get; set; }
        public DbSet<InstallerPriceList> InstallerPriceList { get; set; }
    }
}