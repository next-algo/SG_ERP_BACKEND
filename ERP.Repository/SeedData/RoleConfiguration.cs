using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Repository.SeedData
{
    public class RoleConfiguration : IEntityTypeConfiguration<IdentityRole>
    {
        public void Configure(EntityTypeBuilder<IdentityRole> builder)
        {
            builder.HasData(
            new IdentityRole
            {
                Id = "aab364b0-f7ce-4e55-a2e3-b907ea257a17",
                Name = "Admin",
                NormalizedName = "ADMIN"
            }
            );

        }
    }
}
