using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Repository.SeedData
{
    public class IdentityUserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.HasData(
            new User
            {
                Id = "357440bf-4ffe-424c-8a43-50407b8a2a57",
                Email = "afshalkhan7@gmail.com",
                IRoleId = "aab364b0-f7ce-4e55-a2e3-b907ea257a17",
                UserCode = "0001",
                FirstName = "New",
                LastName = "Admin",
                UserName = "ADMIN",
                NormalizedEmail = "AFSHALKHAN7@GMAIL.COM",
                NormalizedUserName = "ADMIN",
                PasswordHash = "AQAAAAEAACcQAAAAEKubuLjhfyEpDKvA1g5Je64jeGI5SS1O0jKfLsoSlKAnpcDpD3SscpQ8mK0FodhGYg==",//P@ssword1
                EmailConfirmed = true,
                LockoutEnabled = true,
            }
            );
        }
    }
}
