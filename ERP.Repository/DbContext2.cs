namespace ERP.Repository
{
    //public class DbContext2 : IdentityDbContext<User>
    //{
    //    public DbContext2(DbContextOptions<DbContext2> options) : base(options)
    //    {

    //    }

    //    protected override void OnModelCreating(ModelBuilder builder)
    //    {
    //        base.OnModelCreating(builder);
    //        builder.ApplyConfiguration(new RoleConfiguration());
    //        builder.ApplyConfiguration(new IdentityUserConfiguration());
    //        builder.ApplyConfiguration(new BranchConfiguration());
    //        builder.ApplyConfiguration(new MenuConfiguration());

    //        var options = new JsonSerializerOptions
    //        {
    //            PropertyNameCaseInsensitive = true,
    //            WriteIndented = true
    //        };

    //        builder.Entity<User>()
    //        .Property(u => u.FranchiseList)
    //        .HasConversion(
    //          v => JsonSerializer.Serialize(v, options),
    //          v => JsonSerializer.Deserialize<List<FranchiseVM>>(v, options));


    //        builder.Entity<SoftwareComplaint>()
    //         .Property(u => u.Documents)
    //         .HasConversion(
    //          v => JsonSerializer.Serialize(v, options),
    //          v => JsonSerializer.Deserialize<List<DocumentVM>>(v, options));

    //        builder.Entity<SoftwareComplaint>()
    //        .Property(u => u.Chats)
    //        .HasConversion(
    //         v => JsonSerializer.Serialize(v, options),
    //         v => JsonSerializer.Deserialize<List<MessageVM>>(v, options));

    //        /// <summary>
    //        /// It is used to set the Unique Attribute.
    //        /// </summary>
    //        builder.Entity<User>()
    //            .HasIndex(u => u.UserCode)
    //            .IsUnique();

    //        builder.Entity<Employee>()
    //           .HasIndex(u => u.Code);

    //        builder.Entity<PriceChangeDetail>()
    //          .HasIndex(d => new { d.TransactionYear, d.CreationDate, d.ItemCode });

    //        builder.Entity<Master>()
    //        .HasIndex(d => new { d.AccountCode });

    //        builder.Entity<CustomerMobileDirectory>()
    //        .HasIndex(d => new { d.MobileNumber, d.BranchCode })
    //        .IsUnique();

    //        builder.Entity<Header>()
    //       .HasIndex(d => new { d.TransactionYear, d.BranchCode, d.Type, d.TransactionNumber })
    //       .IsUnique();

    //        #region CHANGE LOG
    //        builder.Entity<UserActivityLog>()
    //        .Property(u => u.ChangeLogs)
    //        .HasConversion(
    //         v => JsonSerializer.Serialize(v, options),
    //         v => JsonSerializer.Deserialize<List<ChangeLogDetail>>(v, options));

    //        builder.Entity<Header>()
    //        .Property(u => u.ChangeLogs)
    //        .HasConversion(
    //            v => JsonSerializer.Serialize(v, options),
    //            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

    //        builder.Entity<Transaction>()
    //        .Property(u => u.ChangeLogs)
    //        .HasConversion(
    //            v => JsonSerializer.Serialize(v, options),
    //            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

    //        builder.Entity<Ledger>()
    //        .Property(u => u.ChangeLogs)
    //        .HasConversion(
    //            v => JsonSerializer.Serialize(v, options),
    //            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

    //        builder.Entity<Detail>()
    //       .Property(u => u.ChangeLogs)
    //       .HasConversion(
    //           v => JsonSerializer.Serialize(v, options),
    //           v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));


    //        builder.Entity<SoftwareComplaint>()
    //       .Property(u => u.ChangeLogs)
    //       .HasConversion(
    //          v => JsonSerializer.Serialize(v, options),
    //          v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

    //        #region QUOTATION
    //        builder.Entity<Quotation_Header>()
    //        .Property(u => u.ChangeLogs)
    //        .HasConversion(
    //            v => JsonSerializer.Serialize(v, options),
    //            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

    //        builder.Entity<Quotation_Detail>()
    //       .Property(u => u.ChangeLogs)
    //       .HasConversion(
    //           v => JsonSerializer.Serialize(v, options),
    //           v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));
    //        #endregion

    //        #region COMMISSION
    //        builder.Entity<CommissionHeader>()
    //        .Property(u => u.ChangeLogs)
    //        .HasConversion(
    //            v => JsonSerializer.Serialize(v, options),
    //            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

    //        builder.Entity<CommissionDetail>()
    //       .Property(u => u.ChangeLogs)
    //       .HasConversion(
    //           v => JsonSerializer.Serialize(v, options),
    //           v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));
    //        #endregion

    //        #region PRICE CHANGE
    //        builder.Entity<PriceChangeHeader>()
    //        .Property(u => u.ChangeLogs)
    //        .HasConversion(
    //            v => JsonSerializer.Serialize(v, options),
    //            v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));

    //        builder.Entity<PriceChangeDetail>()
    //       .Property(u => u.ChangeLogs)
    //       .HasConversion(
    //           v => JsonSerializer.Serialize(v, options),
    //           v => JsonSerializer.Deserialize<List<ChangeLog>>(v, options));
    //        #endregion

    //        #endregion

    //        #region INDEXING

    //        #region TransactionIndex
    //        builder.Entity<Transaction>()
    //         .HasIndex(d => d.TransactionYear);

    //        builder.Entity<Transaction>()
    //         .HasIndex(d => d.TransactionDate);

    //        builder.Entity<Transaction>()
    //         .HasIndex(d => d.Type);

    //        builder.Entity<Transaction>()
    //         .HasIndex(d => d.ReferenceCode);

    //        builder.Entity<Transaction>()
    //         .HasIndex(d => d.EmployeeCode);
    //        #endregion

    //        #region Ledger
    //        builder.Entity<Ledger>()
    //        .HasIndex(d => new { d.TransactionYear });

    //        builder.Entity<Ledger>()
    //        .HasIndex(d => new { d.TransactionDate });

    //        builder.Entity<Ledger>()
    //        .HasIndex(d => new { d.Type });

    //        builder.Entity<Ledger>()
    //        .HasIndex(d => new { d.AccountCode });

    //        builder.Entity<Ledger>()
    //       .HasIndex(d => new { d.ReferenceCode });

    //        builder.Entity<Ledger>()
    //        .HasIndex(d => d.InstallmentCode);
    //        #endregion

    //        #region Detail
    //        builder.Entity<Detail>()
    //        .HasIndex(d => new { d.TransactionYear });

    //        builder.Entity<Detail>()
    //        .HasIndex(d => new { d.TransactionDate });

    //        builder.Entity<Detail>()
    //        .HasIndex(d => new { d.Type });

    //        builder.Entity<Detail>()
    //        .HasIndex(d => new { d.AccountCode });

    //        builder.Entity<Detail>()
    //       .HasIndex(d => new { d.ReferenceCode });

    //        builder.Entity<Detail>()
    //        .HasIndex(d => d.EmployeeCode);
    //        #endregion

    //        #region Header
    //        builder.Entity<Header>()
    //        .HasIndex(d => new { d.TransactionYear });

    //        builder.Entity<Header>()
    //       .HasIndex(d => d.TransactionDate);

    //        builder.Entity<Header>()
    //       .HasIndex(d => new { d.Type });

    //        builder.Entity<Header>()
    //        .HasIndex(d => new { d.ReferenceCode });

    //        builder.Entity<Header>()
    //       .HasIndex(d => new { d.SalaryType });
    //        #endregion

    //        #region Installment_Detail
    //        builder.Entity<Installment_Detail>()
    //         .HasIndex(d => d.TransactionYear);

    //        builder.Entity<Installment_Detail>()
    //         .HasIndex(d => d.TransactionDate);

    //        builder.Entity<Installment_Detail>()
    //         .HasIndex(d => d.Type);

    //        builder.Entity<Installment_Detail>()
    //         .HasIndex(d => d.ReferenceCode);

    //        builder.Entity<Installment_Detail>()
    //         .HasIndex(d => d.EmployeeCode);

    //        builder.Entity<Installment_Detail>()
    //         .HasIndex(d => d.InstallmentCode);
    //        #endregion

    //        #region Installment_Header
    //        builder.Entity<Installment_Header>()
    //        .HasIndex(d => new { d.TransactionYear });

    //        builder.Entity<Installment_Header>()
    //       .HasIndex(d => d.TransactionDate);

    //        builder.Entity<Installment_Header>()
    //       .HasIndex(d => new { d.Type });

    //        builder.Entity<Installment_Header>()
    //        .HasIndex(d => new { d.ReferenceCode });
    //        #endregion

    //        #region Customer
    //        builder.Entity<Customer>()
    //        .HasIndex(d => new { d.Code });
    //        #endregion

    //        #region OldUser
    //        builder.Entity<OldUser>()
    //        .HasIndex(d => new { d.Code });
    //        #endregion

    //        #region OldLog
    //        builder.Entity<OldLog>()
    //        .HasIndex(d => d.TransactionDate);

    //        builder.Entity<OldLog>()
    //         .HasIndex(d => d.Type);

    //        builder.Entity<OldLog>()
    //         .HasIndex(d => d.UserCode);

    //        #endregion

    //        #region UserActivityLog
    //        builder.Entity<UserActivityLog>()
    //        .HasIndex(d => d.Type);

    //        builder.Entity<UserActivityLog>()
    //         .HasIndex(d => d.TransactionNumber);

    //        builder.Entity<UserActivityLog>()
    //         .HasIndex(d => d.Username);

    //        builder.Entity<UserActivityLog>()
    //         .HasIndex(d => d.Priority);
    //        #endregion

    //        #endregion

    //        #region Global Filters
    //        //Type
    //        builder.Entity<Type>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Control Code
    //        builder.Entity<Control>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Company
    //        builder.Entity<Company>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Category
    //        builder.Entity<Category>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Capacity
    //        builder.Entity<Capacity>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Series
    //        builder.Entity<Series>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Department
    //        builder.Entity<Department>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Designation
    //        builder.Entity<Designation>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Employee
    //        builder.Entity<Employee>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Store
    //        builder.Entity<Store>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Regional Manager
    //        builder.Entity<RegionalManager>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Area Manager
    //        builder.Entity<Area>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Collector
    //        builder.Entity<Collector>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Verification
    //        builder.Entity<Verification>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Item
    //        builder.Entity<Item>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Customer
    //        builder.Entity<Customer>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //BlackListNumber
    //        builder.Entity<BlackListNumber>().HasQueryFilter(x =>
    //        x.Status != (int)Status.Deleted);

    //        //Customer Mobile Directory
    //        builder.Entity<CustomerMobileDirectory>().HasQueryFilter(x =>
    //        x.Status != (int)Common.Status.Deleted);

    //        //Header
    //        builder.Entity<Header>().HasQueryFilter(x =>
    //        x.Status != (int)Common.Status.Deleted);

    //        //For Ledger Table
    //        builder.Entity<Ledger>().HasQueryFilter(x =>
    //         x.Status != (int)Common.Status.Deleted);

    //        //For Transactions Table
    //        builder.Entity<Transaction>().HasQueryFilter(x =>
    //         x.Status != (int)Common.Status.Deleted);

    //        //For Detail Table
    //        builder.Entity<Detail>().HasQueryFilter(x =>
    //         x.Status != (int)Common.Status.Deleted);

    //        //For Price Change Table
    //        builder.Entity<PriceChangeDetail>().HasQueryFilter(x =>
    //         x.Status != (int)Common.Status.Deleted);

    //        //For Franchise Price Change Table
    //        builder.Entity<FranchisePriceChangeDetail>().HasQueryFilter(x =>
    //         x.Status != (int)Common.Status.Deleted);

    //        //For Commission Header Table
    //        builder.Entity<CommissionHeader>().HasQueryFilter(x =>
    //         x.Status != (int)Common.Status.Deleted);

    //        //For Commission Detail Table
    //        builder.Entity<CommissionDetail>().HasQueryFilter(x =>
    //         x.Status != (int)Common.Status.Deleted);

    //        //Installment Header
    //        builder.Entity<Installment_Header>().HasQueryFilter(x =>
    //        x.Status != (int)Common.Status.Deleted);

    //        //For Installment Detail Table
    //        builder.Entity<Installment_Detail>().HasQueryFilter(x =>
    //         x.Status != (int)Common.Status.Deleted);

    //        // Quotation Header
    //        builder.Entity<Quotation_Header>().HasQueryFilter(x =>
    //        x.Status != (int)Common.Status.Deleted);

    //        //For Quotation Detail Table
    //        builder.Entity<Quotation_Detail>().HasQueryFilter(x =>
    //         x.Status != (int)Common.Status.Deleted);


    //        //For Customer Booking Table
    //        builder.Entity<CustomerBooking>().HasQueryFilter(x =>
    //         x.Status != (int)Common.Status.Deleted);
    //        #endregion
    //    }

    //    public DbSet<Branch> Branches { get; set; }
    //    public DbSet<Menu> Menu { get; set; }
    //    public DbSet<ExternalSystem> ExternalSystems { get; set; }
    //    public DbSet<EmailTemplate> EmailTemplates { get; set; }
    //    public DbSet<SMSTemplate> SMSTemplates { get; set; }
    //    public DbSet<Alert> Alerts { get; set; }
    //    public DbSet<UserPrivilige> UserPriviliges { get; set; }
    //    public DbSet<UserBranch> UserBranches { get; set; }
    //    public DbSet<Company> Companies { get; set; }
    //    public DbSet<Category> Categories { get; set; }
    //    public DbSet<Capacity> Capacities { get; set; }
    //    public DbSet<Series> Series { get; set; }
    //    public DbSet<Type> Types { get; set; }
    //    public DbSet<Item> Items { get; set; }
    //    public DbSet<CustomerMobileDirectory> CustomerMobileDirectories { get; set; }
    //    public DbSet<Header> Headers { get; set; }
    //    public DbSet<Employee> Employees { get; set; }
    //    public DbSet<Transaction> Transactions { get; set; }
    //    public DbSet<Zone> Zones { get; set; }
    //    public DbSet<Ledger> Ledgers { get; set; }
    //    public DbSet<Detail> Details { get; set; }
    //    public DbSet<Master> Masters { get; set; }
    //    public DbSet<GlobalVariable> GlobalVariables { get; set; }
    //    public DbSet<PriceChangeHeader> PriceChangeHeaders { get; set; }
    //    public DbSet<PriceChangeDetail> PriceChangeDetails { get; set; }
    //    public DbSet<Store> Stores { get; set; }
    //    public DbSet<Designation> Designations { get; set; }
    //    public DbSet<Department> Departments { get; set; }
    //    public DbSet<Franchise> Franchises { get; set; }
    //    public DbSet<FranchiseItem> FranchiseItems { get; set; }

    //    public DbSet<CustomerBooking> CustomerBookings { get; set; }
    //    public DbSet<Area> Areas { get; set; }
    //    public DbSet<RegionalManager> RegionalManagers { get; set; }
    //    public DbSet<Collector> Collectors { get; set; }
    //    public DbSet<Verification> Verifications { get; set; }
    //    public DbSet<Group> Groups { get; set; }
    //    public DbSet<Control> Controls { get; set; }
    //    public DbSet<Customer> Customers { get; set; }
    //    public DbSet<BlackListNumber> BlackListNumbers { get; set; }

    //    public DbSet<FranchisePriceChangeHeader> FranchisePriceChangeHeaders { get; set; }
    //    public DbSet<FranchisePriceChangeDetail> FranchisePriceChangeDetails { get; set; }

    //    public DbSet<CommissionHeader> CommissionHeaders { get; set; }
    //    public DbSet<CommissionDetail> CommissionDetails { get; set; }

    //    public DbSet<APIFaultLog> APIFaultLogs { get; set; }


    //    public DbSet<OldLog> OldLogs { get; set; }
    //    public DbSet<OldUser> OldUsers { get; set; }


    //    public DbSet<Installment_Header> Installment_Headers { get; set; }
    //    public DbSet<Installment_Detail> Installment_Details { get; set; }


    //    public DbSet<Quotation_Header> Quotation_Header { get; set; }
    //    public DbSet<Quotation_Detail> Quotation_Detail { get; set; }

    //    public DbSet<UserActivityLog> UserActivityLogs { get; set; }

    //    public DbSet<SoftwareComplaint> SoftwareComplaints { get; set; }
    //}
}