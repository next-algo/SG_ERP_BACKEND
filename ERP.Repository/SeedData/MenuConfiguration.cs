using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ERP.Repository.SeedData
{
    public class MenuConfiguration : IEntityTypeConfiguration<Menu>
    {
        public void Configure(EntityTypeBuilder<Menu> builder)
        {
            builder.HasData(
            new Menu
            {
                MCode = "01-001-000",
                Name = "Location Maintenance",
                State = "LocationMaintenance",
                Type = "link",
                WebIndex = 1,
                Status = 1,
            },
            new Menu
            {
                MCode = "01-002-000",
                Name = "Area Maintenance",
                State = "AreaMaintenance",
                Type = "link",
                WebIndex = 2,
                Status = 1,
            },
            new Menu
            {
                MCode = "01-003-000",
                Name = "Regional Manager",
                State = "RegionalManager",
                Type = "link",
                WebIndex = 3,
                Status = 1,
            },
            new Menu
            {
                MCode = "01-004-000",
                Name = "A/C MCode Maintenance",
                State = "MCodeMaintenance",
                Type = "link",
                WebIndex = 4,
                Status = 1
            },
            new Menu
            {
                MCode = "01-005-000",
                Name = "Item Maintenance",
                State = "ItemMaintenance",
                Type = "link",
                WebIndex = 5,
                Status = 1
            },
            new Menu
            {
                MCode = "01-006-000",
                Name = "Employee Maintenance",
                State = "EmployeeMaintenance",
                Type = "link",
                WebIndex = 6,
                Status = 1
            },
            new Menu
            {
                MCode = "01-007-000",
                Name = "Customer Maintenance",
                State = "CustomerMaintenance",
                Type = "link",
                WebIndex = 7,
                Status = 1
            },
            new Menu
            {
                MCode = "01-008-000",
                Name = "Installer Maintenance",
                State = "InstallerMaintenance",
                Type = "link",
                WebIndex = 8,
                Status = 1
            },
            new Menu
            {
                MCode = "01-009-000",
                Name = "Telephone Directory",
                State = "TelephoneDirectory",
                Type = "link",
                WebIndex = 9,
                Status = 1
            },
            new Menu
            {
                MCode = "01-010-000",
                Name = "Customer Booking",
                State = "CustomerBooking",
                Type = "link",
                WebIndex = 10,
                Status = 1
            },
            new Menu
            {
                MCode = "02-001-000",
                Name = "Cash Receipt Voucher",
                State = "CashReceiptVoucher",
                Type = "link",
                WebIndex = 1,
                Status = 1
            },
            new Menu
            {
                MCode = "02-002-000",
                Name = "Cash Payment Voucher",
                State = "CashPaymentVoucher",
                Type = "link",
                WebIndex = 2,
                Status = 1
            },
            new Menu
            {
                MCode = "02-003-000",
                Name = "Item Sale",
                State = "ItemSale",
                Type = "link",
                WebIndex = 3,
                Status = 1
            },
            new Menu
            {
                MCode = "02-004-000",
                Name = "Item Purchase",
                State = "ItemPurchase",
                Type = "link",
                WebIndex = 4,
                Status = 1
            },
            new Menu
            {
                MCode = "02-005-000",
                Name = "Journal Voucher",
                State = "JournalVoucher",
                Type = "link",
                WebIndex = 5,
                Status = 1
            },
            new Menu
            {
                MCode = "03-001-000",
                Name = "List",
                State = "List",
                Type = "dropDown",
                WebIndex = 1,
                Status = 1,
            },
            new Menu
            {
                MCode = "03-001-001",
                Name = "Company List",
                State = "CompanyList",
                WebIndex = 1,
                Status = 1,
            },
            new Menu
            {
                MCode = "03-001-002",
                Name = "Category List",
                State = "CategoryList",
                WebIndex = 2,
                Status = 1,
            },
            new Menu
            {
                MCode = "03-001-003",
                Name = "Colour List",
                State = "ColourList",
                WebIndex = 3,
                Status = 1,
            },
            new Menu
            {
                MCode = "03-001-004",
                Name = "Location List",
                State = "LocationList",
                WebIndex = 4,
                Status = 1,
            },
            new Menu
            {
                MCode = "03-002-000",
                Name = "Ledgers",
                State = "Ledgers",
                Type = "dropDown",
                WebIndex = 2,
                Status = 1
            },
            new Menu
            {
                MCode = "03-002-001",
                Name = "Ledgers1",
                State = "Ledgers1",
                WebIndex = 1,
                Status = 1,
            },
            new Menu
            {
                MCode = "03-002-002",
                Name = "Ledgers2",
                State = "Ledgers2",
                WebIndex = 2,
                Status = 1,
            },
            new Menu
            {
                MCode = "04-001-000",
                Name = "Branch Maintenance",
                State = "user/user-maintenance",
                Type = "link",
                WebIndex = 1,
                Status = 1
            },
             new Menu
             {
                 MCode = "04-002-000",
                 Name = "Chart A/C Maintenance",
                 State = "user/password-maintenance",
                 Type = "link",
                 WebIndex = 2,
                 Status = 1
             },
             new Menu
             {
                 MCode = "05-001-000",
                 Name = "Sale D/B",
                 State = "user/password-maintenance",
                 Type = "link",
                 WebIndex = 1,
                 Status = 1
             },
             new Menu
             {
                 MCode = "05-002-000",
                 Name = "Branch D/B",
                 State = "user/password-maintenance",
                 Type = "link",
                 WebIndex = 2,
                 Status = 1
             },
              new Menu
              {
                  MCode = "06-001-000",
                  Name = "User Maintenance",
                  State = "user/user-maintenance",
                  Type = "link",
                  WebIndex = 1,
                  Status = 1
              },
             new Menu
             {
                 MCode = "06-002-000",
                 Name = "User Profile",
                 State = "user/password-maintenance",
                 Type = "link",
                 WebIndex = 2,
                 Status = 1
             },
             new Menu
             {
                 MCode = "06-003-000",
                 Name = "Change Password",
                 State = "user/password-maintenance",
                 Type = "link",
                 WebIndex = 3,
                 Status = 1
             },
             new Menu
             {
                 MCode = "06-004-000",
                 Name = "Previlieges",
                 State = "user/password-maintenance",
                 Type = "link",
                 WebIndex = 4,
                 Status = 1
             }
            );
        }
    }
}
