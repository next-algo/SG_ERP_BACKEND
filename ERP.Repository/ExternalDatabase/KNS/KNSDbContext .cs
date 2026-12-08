using ERP.Common;
using ERP.Repository.Model.Domain;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository
{
    public class KNSDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public KNSDbContext(DbContextOptions<KNSDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            //Store
            builder.Entity<KNS_Store>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //For Transactions Table
            builder.Entity<KNS_Transaction>().HasQueryFilter(x =>
             x.Status != (int)Common.Status.Deleted);

        }

        public DbSet<KNS_Store> Stores { get; set; }
        public DbSet<KNS_Transaction> Transactions { get; set; }

    }
}