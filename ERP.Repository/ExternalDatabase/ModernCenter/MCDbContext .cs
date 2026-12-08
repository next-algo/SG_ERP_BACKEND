using ERP.Common;
using ERP.Repository.Model.Domain;
using Microsoft.EntityFrameworkCore;

namespace ERP.Repository
{
    public class MCDbContext : Microsoft.EntityFrameworkCore.DbContext
    {
        public MCDbContext(DbContextOptions<MCDbContext> options) : base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            //Store
            builder.Entity<MC_Store>().HasQueryFilter(x =>
            x.Status != (int)Status.Deleted);

            //For Transactions Table
            builder.Entity<MC_Transaction>().HasQueryFilter(x =>
             x.Status != (int)Common.Status.Deleted);

        }

        public DbSet<MC_Store> Stores { get; set; }
        public DbSet<MC_Transaction> Transactions { get; set; }

    }
}