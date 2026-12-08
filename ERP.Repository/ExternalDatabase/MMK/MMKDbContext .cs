using ERP.Common;
using ERP.Repository.Model.Domain;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository
{
    public class MMKDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public MMKDbContext(DbContextOptions<MMKDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            //Store
            builder.Entity<MMK_Store>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //For Transactions Table
            builder.Entity<MMK_Transaction>().HasQueryFilter(x =>
             x.Status != (int)Common.Status.Deleted);

        }

        public DbSet<MMK_Store> Stores { get; set; }
        public DbSet<MMK_Transaction> Transactions { get; set; }

    }
}