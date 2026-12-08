using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Repository.SeedData
{
    public class BranchConfiguration : IEntityTypeConfiguration<Branch>
    {
        public void Configure(EntityTypeBuilder<Branch> builder)
        {
            builder.HasData(
             new Branch
             {
                 Code = "001",
                 Description = "HEAD OFFICE",
                 Name = "HEAD OFFICE",
                 CreationDate = DateTime.UtcNow
             }
             );
        }
    }
}
