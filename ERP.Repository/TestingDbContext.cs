namespace ERP.Repository
{
    //public class TestingDbContext : IdentityDbContext<User>
    //{
    //    public TestingDbContext(DbContextOptions<TestingDbContext> options) : base(options)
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
    //      .Property(u => u.FranchiseList)
    //        .HasConversion(
    //          v => JsonSerializer.Serialize(v, options),
    //          v => JsonSerializer.Deserialize<List<FranchiseVM>>(v, options));

    //        /// <summary>
    //        /// It is used to set the Unique Attribute.
    //        /// </summary>
    //        builder.Entity<User>()
    //            .HasIndex(u => u.UserCode)
    //            .IsUnique();

    //        builder.Entity<Employee>()
    //           .HasIndex(u => u.Code);

    //        #region TransactionIndex
    //        builder.Entity<Transaction>()
    //         .HasIndex(d => d.TransactionYear);

    //        builder.Entity<Transaction>()
    //         .HasIndex(d => d.TransactionDate);

    //        builder.Entity<Transaction>()
    //         .HasIndex(d => d.AccountCode);

    //        builder.Entity<Transaction>()
    //         .HasIndex(d => d.Type);

    //        builder.Entity<Transaction>()
    //         .HasIndex(d => d.EmployeeCode);
    //        #endregion

    //        builder.Entity<PriceChangeDetail>()
    //          .HasIndex(d => new { d.TransactionYear, d.CreationDate, d.ItemCode });

    //        builder.Entity<Master>()
    //        .HasIndex(d => new { d.AccountCode });

    //        builder.Entity<Ledger>()
    //      .HasIndex(d => new { d.AccountCode });

    //        builder.Entity<Ledger>()
    //      .HasIndex(d => new { d.TransactionDate });

    //        builder.Entity<Ledger>()
    //      .HasIndex(d => new { d.Type });

    //        #region Global Filters

    //        //For Price Change Table
    //        builder.Entity<PriceChangeDetail>().HasQueryFilter(x =>
    //         x.Status == (int)Common.Status.Active);

    //        //For Franchise Price Change Table
    //        builder.Entity<FranchisePriceChangeDetail>().HasQueryFilter(x =>
    //         x.Status == (int)Common.Status.Active);

    //        //For Commission Header Table
    //        builder.Entity<CommissionHeader>().HasQueryFilter(x =>
    //         x.Status != (int)Common.Status.Deleted);

    //        //For Commission Detail Table
    //        builder.Entity<CommissionDetail>().HasQueryFilter(x =>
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
    //    public DbSet<Header> Headers { get; set; }
    //    public DbSet<Employee> Employees { get; set; }
    //    public DbSet<Transaction> Transactions { get; set; }
    //    public DbSet<Zone> Zones { get; set; }
    //    public DbSet<Ledger> Ledgers { get; set; }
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

    //    public DbSet<FranchisePriceChangeHeader> FranchisePriceChangeHeaders { get; set; }
    //    public DbSet<FranchisePriceChangeDetail> FranchisePriceChangeDetails { get; set; }

    //    public DbSet<CommissionHeader> CommissionHeaders { get; set; }
    //    public DbSet<CommissionDetail> CommissionDetails { get; set; }

    //}
}