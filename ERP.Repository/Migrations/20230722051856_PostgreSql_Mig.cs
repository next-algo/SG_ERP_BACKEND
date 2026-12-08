using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ERP.Repository.Migrations
{
    /// <inheritdoc />
    public partial class PostgreSql_Mig : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Alerts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ToEmailAddress = table.Column<string>(type: "text", nullable: true),
                    ToPhoneNumber = table.Column<string>(type: "text", nullable: true),
                    CCEmailAddress = table.Column<string>(type: "text", nullable: true),
                    Subject = table.Column<string>(type: "text", nullable: true),
                    Message = table.Column<string>(type: "text", nullable: true),
                    TemplateName = table.Column<string>(type: "text", nullable: true),
                    TemplatePath = table.Column<string>(type: "text", nullable: true),
                    TemplateBodyParams = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alerts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoles",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Capacities",
                columns: table => new
                {
                    Code = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    Description = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Capacities", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Code = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    Description = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Abbreviation = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Companies",
                columns: table => new
                {
                    Code = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    Description = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    Abbreviation = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Companies", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "EmailTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true),
                    Subject = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    Path = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmailTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExternalSystems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "text", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    UserName = table.Column<string>(type: "text", nullable: true),
                    Password = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExternalSystems", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GlobalVariables",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Key = table.Column<string>(type: "text", nullable: true),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GlobalVariables", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Menu",
                columns: table => new
                {
                    MCode = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false),
                    WebIndex = table.Column<int>(type: "integer", nullable: false),
                    Name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Type = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    State = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Icon = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    Description = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Menu", x => x.MCode);
                });

            migrationBuilder.CreateTable(
                name: "SMSTemplates",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Name = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SMSTemplates", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Stores",
                columns: table => new
                {
                    Code = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    Description = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Remarks = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Abbrivation = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    Stock = table.Column<bool>(type: "boolean", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stores", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Types",
                columns: table => new
                {
                    Code = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    Description = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Types", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "Zones",
                columns: table => new
                {
                    Code = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: false),
                    Description = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zones", x => x.Code);
                });

            migrationBuilder.CreateTable(
                name: "AspNetRoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetRoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetRoleClaims_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUsers",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    UserCode = table.Column<string>(type: "text", nullable: true),
                    FirstName = table.Column<string>(type: "text", nullable: true),
                    LastName = table.Column<string>(type: "text", nullable: true),
                    UserImage = table.Column<string>(type: "text", nullable: true),
                    IRoleId = table.Column<string>(type: "text", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    LastLogin = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    IsOnline = table.Column<bool>(type: "boolean", nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    ExpiryDays = table.Column<int>(type: "integer", nullable: false),
                    TimeFrom = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    TimeTo = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    IP = table.Column<string>(type: "text", nullable: true),
                    MenuType = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    SMSAlert = table.Column<bool>(type: "boolean", nullable: true),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUsers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUsers_AspNetRoles_IRoleId",
                        column: x => x.IRoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Items",
                columns: table => new
                {
                    ItemCode = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: false),
                    ItemDescription = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    CompanyCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    CategoryCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    CapacityCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    TypeCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    TaxStatus = table.Column<string>(type: "character varying(1)", maxLength: 1, nullable: true),
                    ActualRate = table.Column<double>(type: "double precision", nullable: true),
                    PurchaseRate = table.Column<double>(type: "double precision", nullable: true),
                    SalemanRate = table.Column<double>(type: "double precision", nullable: true),
                    IsSGSM = table.Column<bool>(type: "boolean", nullable: true),
                    RetailRate = table.Column<double>(type: "double precision", nullable: true),
                    SaleRate = table.Column<double>(type: "double precision", nullable: true),
                    FixRate = table.Column<double>(type: "double precision", nullable: true),
                    HalafRate = table.Column<double>(type: "double precision", nullable: true),
                    LockRate = table.Column<double>(type: "double precision", nullable: true),
                    GroupRate = table.Column<double>(type: "double precision", nullable: true),
                    InstallmentRate = table.Column<double>(type: "double precision", nullable: true),
                    InstallmentPercentage = table.Column<double>(type: "double precision", nullable: true),
                    WebIndex = table.Column<int>(type: "integer", nullable: true),
                    CashCommision = table.Column<double>(type: "double precision", nullable: true),
                    CashDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FixCommision = table.Column<double>(type: "double precision", nullable: true),
                    FixDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Items", x => x.ItemCode);
                    table.ForeignKey(
                        name: "FK_Items_Capacities_CapacityCode",
                        column: x => x.CapacityCode,
                        principalTable: "Capacities",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Items_Categories_CategoryCode",
                        column: x => x.CategoryCode,
                        principalTable: "Categories",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Items_Companies_CompanyCode",
                        column: x => x.CompanyCode,
                        principalTable: "Companies",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Items_Types_TypeCode",
                        column: x => x.TypeCode,
                        principalTable: "Types",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "Branches",
                columns: table => new
                {
                    Code = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                    Name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Description = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Abbreviation = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    ZoneCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Branches", x => x.Code);
                    table.ForeignKey(
                        name: "FK_Branches_Zones_ZoneCode",
                        column: x => x.ZoneCode,
                        principalTable: "Zones",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AspNetUserClaims_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_AspNetUserLogins_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetRoles_RoleId",
                        column: x => x.RoleId,
                        principalTable: "AspNetRoles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AspNetUserRoles_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AspNetUserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AspNetUserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_AspNetUserTokens_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "UserPriviliges",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    WebCode = table.Column<string>(type: "text", nullable: true),
                    Permission = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserPriviliges", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserPriviliges_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Employees",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    BranchCode = table.Column<string>(type: "character varying(3)", nullable: true),
                    Code = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: false),
                    Name = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: false),
                    DepartmentCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    DesignationCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    EmployeeAbbrivation = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    FatherName = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Address1 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Address2 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    PhoneNumber = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    NICNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    BankAccount = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    AccountTitle = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    DOJ = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LeaveRemarks = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    LeaveDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Salary = table.Column<double>(type: "double precision", nullable: true),
                    IncentiveAmount = table.Column<double>(type: "double precision", nullable: true),
                    LoanDeduction = table.Column<double>(type: "double precision", nullable: true),
                    TaxAmount = table.Column<double>(type: "double precision", nullable: true),
                    EOBNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    EOBAmont = table.Column<double>(type: "double precision", nullable: true),
                    CreditCommission = table.Column<double>(type: "double precision", nullable: true),
                    CashCommission = table.Column<double>(type: "double precision", nullable: true),
                    InstallmentCommission = table.Column<double>(type: "double precision", nullable: true),
                    CreditCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    CreditLimit = table.Column<double>(type: "double precision", nullable: true),
                    AdvanceCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    LoanCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    IncentiveCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    ExpenseCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    ProfitCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    DeliveryCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    CreditCardCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    OtherCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    DiscountCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Employees", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Employees_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "Headers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CompanyCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    Date = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Type = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    TransactionYear = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    RefrenceCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Remarks = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Total = table.Column<double>(type: "double precision", nullable: false),
                    EmployeeCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    CustomerName = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Address1 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    Address2 = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    MobileNumber = table.Column<string>(type: "character varying(11)", maxLength: 11, nullable: true),
                    CashReceived = table.Column<double>(type: "double precision", nullable: true),
                    TotalInstallments = table.Column<double>(type: "double precision", nullable: true),
                    InstallmentAmount = table.Column<double>(type: "double precision", nullable: true),
                    PromiseDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Headers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Headers_Branches_CompanyCode",
                        column: x => x.CompanyCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "Ledgers",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    CompanyCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    TransactionYear = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Type = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    AccountCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    RefrenceCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Description = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    DebitAmount = table.Column<double>(type: "double precision", nullable: false),
                    CreditAmount = table.Column<double>(type: "double precision", nullable: false),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ledgers", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Ledgers_Branches_CompanyCode",
                        column: x => x.CompanyCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "Masters",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    AccountCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: false),
                    AccountDescription = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    DebitAmount = table.Column<double>(type: "double precision", nullable: false),
                    CreditAmount = table.Column<double>(type: "double precision", nullable: false),
                    CreditPercentage = table.Column<double>(type: "double precision", nullable: false),
                    CreditLimit = table.Column<double>(type: "double precision", nullable: false),
                    CreditDays = table.Column<double>(type: "double precision", nullable: false),
                    TaxPercentage = table.Column<double>(type: "double precision", nullable: false),
                    ControlCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    NTNNumber = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    STRNNumber = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    TransactionYear = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Masters", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Masters_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "PriceChangeDetails",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    BranchCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    TransactionYear = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Description = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    ItemCode = table.Column<string>(type: "character varying(15)", maxLength: 15, nullable: true),
                    PurchaseRate = table.Column<double>(type: "double precision", nullable: true),
                    SaleRate = table.Column<double>(type: "double precision", nullable: true),
                    SalemanRate = table.Column<double>(type: "double precision", nullable: true),
                    FixRate = table.Column<double>(type: "double precision", nullable: true),
                    ActualRate = table.Column<double>(type: "double precision", nullable: true),
                    AverageRate = table.Column<double>(type: "double precision", nullable: true),
                    HalafRate = table.Column<double>(type: "double precision", nullable: true),
                    LockRate = table.Column<double>(type: "double precision", nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PriceChangeDetails", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PriceChangeDetails_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "Transactions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TransactionNumber = table.Column<string>(type: "character varying(6)", maxLength: 6, nullable: true),
                    CompanyCode = table.Column<string>(type: "character varying(4)", maxLength: 4, nullable: true),
                    TransactionYear = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Type = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    AccountCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    RefrenceCode = table.Column<string>(type: "character varying(9)", maxLength: 9, nullable: true),
                    Description = table.Column<string>(type: "character varying(40)", maxLength: 40, nullable: true),
                    DebitAmount = table.Column<double>(type: "double precision", nullable: false),
                    CreditAmount = table.Column<double>(type: "double precision", nullable: false),
                    ItemCode = table.Column<string>(type: "character varying(15)", nullable: true),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    EmployeeCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: true),
                    PurchaseRate = table.Column<double>(type: "double precision", nullable: true),
                    SaleRate = table.Column<double>(type: "double precision", nullable: true),
                    SalemanRate = table.Column<double>(type: "double precision", nullable: true),
                    FixRate = table.Column<double>(type: "double precision", nullable: true),
                    ActualRate = table.Column<double>(type: "double precision", nullable: true),
                    AverageRate = table.Column<double>(type: "double precision", nullable: true),
                    HalafRate = table.Column<double>(type: "double precision", nullable: true),
                    LockRate = table.Column<double>(type: "double precision", nullable: true),
                    StoreCode = table.Column<string>(type: "character varying(2)", maxLength: 2, nullable: true),
                    CreationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreatedBy = table.Column<string>(type: "text", nullable: true),
                    ModificationDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ModifiedBy = table.Column<string>(type: "text", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Transactions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Transactions_Branches_CompanyCode",
                        column: x => x.CompanyCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                    table.ForeignKey(
                        name: "FK_Transactions_Items_ItemCode",
                        column: x => x.ItemCode,
                        principalTable: "Items",
                        principalColumn: "ItemCode");
                    table.ForeignKey(
                        name: "FK_Transactions_Stores_StoreCode",
                        column: x => x.StoreCode,
                        principalTable: "Stores",
                        principalColumn: "Code");
                });

            migrationBuilder.CreateTable(
                name: "UserBranches",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: true),
                    BranchCode = table.Column<string>(type: "character varying(3)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_UserBranches", x => x.Id);
                    table.ForeignKey(
                        name: "FK_UserBranches_AspNetUsers_UserId",
                        column: x => x.UserId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_UserBranches_Branches_BranchCode",
                        column: x => x.BranchCode,
                        principalTable: "Branches",
                        principalColumn: "Code");
                });

            migrationBuilder.InsertData(
                table: "AspNetRoles",
                columns: new[] { "Id", "ConcurrencyStamp", "Name", "NormalizedName" },
                values: new object[] { "aab364b0-f7ce-4e55-a2e3-b907ea257a17", null, "Admin", "ADMIN" });

            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Code", "Abbreviation", "CreatedBy", "CreationDate", "Description", "ModificationDate", "ModifiedBy", "Name", "Status", "ZoneCode" },
                values: new object[] { "001", null, null, new DateTime(2023, 7, 22, 5, 18, 56, 641, DateTimeKind.Utc).AddTicks(6377), "HEAD OFFICE", null, null, "HEAD OFFICE", 0, null });

            migrationBuilder.InsertData(
                table: "Menu",
                columns: new[] { "MCode", "Description", "Icon", "Name", "State", "Status", "Type", "WebIndex" },
                values: new object[,]
                {
                    { "01-001-000", null, null, "Location Maintenance", "LocationMaintenance", 1, "link", 1 },
                    { "01-002-000", null, null, "Area Maintenance", "AreaMaintenance", 1, "link", 2 },
                    { "01-003-000", null, null, "Regional Manager", "RegionalManager", 1, "link", 3 },
                    { "01-004-000", null, null, "A/C MCode Maintenance", "MCodeMaintenance", 1, "link", 4 },
                    { "01-005-000", null, null, "Item Maintenance", "ItemMaintenance", 1, "link", 5 },
                    { "01-006-000", null, null, "Employee Maintenance", "EmployeeMaintenance", 1, "link", 6 },
                    { "01-007-000", null, null, "Customer Maintenance", "CustomerMaintenance", 1, "link", 7 },
                    { "01-008-000", null, null, "Installer Maintenance", "InstallerMaintenance", 1, "link", 8 },
                    { "01-009-000", null, null, "Telephone Directory", "TelephoneDirectory", 1, "link", 9 },
                    { "01-010-000", null, null, "Customer Booking", "CustomerBooking", 1, "link", 10 },
                    { "02-001-000", null, null, "Cash Receipt Voucher", "CashReceiptVoucher", 1, "link", 1 },
                    { "02-002-000", null, null, "Cash Payment Voucher", "CashPaymentVoucher", 1, "link", 2 },
                    { "02-003-000", null, null, "Item Sale", "ItemSale", 1, "link", 3 },
                    { "02-004-000", null, null, "Item Purchase", "ItemPurchase", 1, "link", 4 },
                    { "02-005-000", null, null, "Journal Voucher", "JournalVoucher", 1, "link", 5 },
                    { "03-001-000", null, null, "List", "List", 1, "dropDown", 1 },
                    { "03-001-001", null, null, "Company List", "CompanyList", 1, null, 1 },
                    { "03-001-002", null, null, "Category List", "CategoryList", 1, null, 2 },
                    { "03-001-003", null, null, "Colour List", "ColourList", 1, null, 3 },
                    { "03-001-004", null, null, "Location List", "LocationList", 1, null, 4 },
                    { "03-002-000", null, null, "Ledgers", "Ledgers", 1, "dropDown", 2 },
                    { "03-002-001", null, null, "Ledgers1", "Ledgers1", 1, null, 1 },
                    { "03-002-002", null, null, "Ledgers2", "Ledgers2", 1, null, 2 },
                    { "04-001-000", null, null, "Branch Maintenance", "user/user-maintenance", 1, "link", 1 },
                    { "04-002-000", null, null, "Chart A/C Maintenance", "user/password-maintenance", 1, "link", 2 },
                    { "05-001-000", null, null, "Sale D/B", "user/password-maintenance", 1, "link", 1 },
                    { "05-002-000", null, null, "Branch D/B", "user/password-maintenance", 1, "link", 2 },
                    { "06-001-000", null, null, "User Maintenance", "user/user-maintenance", 1, "link", 1 },
                    { "06-002-000", null, null, "User Profile", "user/password-maintenance", 1, "link", 2 },
                    { "06-003-000", null, null, "Change Password", "user/password-maintenance", 1, "link", 3 },
                    { "06-004-000", null, null, "Previlieges", "user/password-maintenance", 1, "link", 4 }
                });

            migrationBuilder.InsertData(
                table: "AspNetUsers",
                columns: new[] { "Id", "AccessFailedCount", "ConcurrencyStamp", "CreatedBy", "CreationDate", "Email", "EmailConfirmed", "ExpiryDays", "FirstName", "IP", "IRoleId", "IsOnline", "LastLogin", "LastName", "LockoutEnabled", "LockoutEnd", "MenuType", "ModificationDate", "ModifiedBy", "NormalizedEmail", "NormalizedUserName", "PasswordHash", "PhoneNumber", "PhoneNumberConfirmed", "SMSAlert", "SecurityStamp", "Status", "TimeFrom", "TimeTo", "TwoFactorEnabled", "UserCode", "UserImage", "UserName" },
                values: new object[] { "357440bf-4ffe-424c-8a43-50407b8a2a57", 0, "3b5ace5c-ccc0-47d6-9b19-a09844914843", null, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "afshalkhan7@gmail.com", true, 0, "New", null, "aab364b0-f7ce-4e55-a2e3-b907ea257a17", false, new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Admin", true, null, null, null, null, "AFSHALKHAN7@GMAIL.COM", "ADMIN", "AQAAAAEAACcQAAAAEKubuLjhfyEpDKvA1g5Je64jeGI5SS1O0jKfLsoSlKAnpcDpD3SscpQ8mK0FodhGYg==", null, false, null, "7de85ad0-b3d3-4d29-82ff-7fe50de50445", 0, new TimeOnly(0, 0, 0), new TimeOnly(0, 0, 0), false, "0001", null, "ADMIN" });

            migrationBuilder.CreateIndex(
                name: "IX_AspNetRoleClaims_RoleId",
                table: "AspNetRoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "AspNetRoles",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserClaims_UserId",
                table: "AspNetUserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserLogins_UserId",
                table: "AspNetUserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUserRoles_RoleId",
                table: "AspNetUserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "AspNetUsers",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_IRoleId",
                table: "AspNetUsers",
                column: "IRoleId");

            migrationBuilder.CreateIndex(
                name: "IX_AspNetUsers_UserCode",
                table: "AspNetUsers",
                column: "UserCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "AspNetUsers",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Branches_ZoneCode",
                table: "Branches",
                column: "ZoneCode");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_BranchCode",
                table: "Employees",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_Employees_Code",
                table: "Employees",
                column: "Code");

            migrationBuilder.CreateIndex(
                name: "IX_Headers_CompanyCode",
                table: "Headers",
                column: "CompanyCode");

            migrationBuilder.CreateIndex(
                name: "IX_Items_CapacityCode",
                table: "Items",
                column: "CapacityCode");

            migrationBuilder.CreateIndex(
                name: "IX_Items_CategoryCode",
                table: "Items",
                column: "CategoryCode");

            migrationBuilder.CreateIndex(
                name: "IX_Items_CompanyCode",
                table: "Items",
                column: "CompanyCode");

            migrationBuilder.CreateIndex(
                name: "IX_Items_TypeCode",
                table: "Items",
                column: "TypeCode");

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_AccountCode",
                table: "Ledgers",
                column: "AccountCode");

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_CompanyCode",
                table: "Ledgers",
                column: "CompanyCode");

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_CreationDate",
                table: "Ledgers",
                column: "CreationDate");

            migrationBuilder.CreateIndex(
                name: "IX_Ledgers_Type",
                table: "Ledgers",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_Masters_AccountCode",
                table: "Masters",
                column: "AccountCode");

            migrationBuilder.CreateIndex(
                name: "IX_Masters_BranchCode",
                table: "Masters",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_PriceChangeDetails_BranchCode",
                table: "PriceChangeDetails",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_PriceChangeDetails_TransactionYear_CreationDate_ItemCode",
                table: "PriceChangeDetails",
                columns: new[] { "TransactionYear", "CreationDate", "ItemCode" });

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_AccountCode",
                table: "Transactions",
                column: "AccountCode");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_CompanyCode",
                table: "Transactions",
                column: "CompanyCode");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_CreationDate",
                table: "Transactions",
                column: "CreationDate");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_EmployeeCode",
                table: "Transactions",
                column: "EmployeeCode");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_ItemCode",
                table: "Transactions",
                column: "ItemCode");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_StoreCode",
                table: "Transactions",
                column: "StoreCode");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_TransactionYear",
                table: "Transactions",
                column: "TransactionYear");

            migrationBuilder.CreateIndex(
                name: "IX_Transactions_Type",
                table: "Transactions",
                column: "Type");

            migrationBuilder.CreateIndex(
                name: "IX_UserBranches_BranchCode",
                table: "UserBranches",
                column: "BranchCode");

            migrationBuilder.CreateIndex(
                name: "IX_UserBranches_UserId",
                table: "UserBranches",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_UserPriviliges_UserId",
                table: "UserPriviliges",
                column: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alerts");

            migrationBuilder.DropTable(
                name: "AspNetRoleClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserClaims");

            migrationBuilder.DropTable(
                name: "AspNetUserLogins");

            migrationBuilder.DropTable(
                name: "AspNetUserRoles");

            migrationBuilder.DropTable(
                name: "AspNetUserTokens");

            migrationBuilder.DropTable(
                name: "EmailTemplates");

            migrationBuilder.DropTable(
                name: "Employees");

            migrationBuilder.DropTable(
                name: "ExternalSystems");

            migrationBuilder.DropTable(
                name: "GlobalVariables");

            migrationBuilder.DropTable(
                name: "Headers");

            migrationBuilder.DropTable(
                name: "Ledgers");

            migrationBuilder.DropTable(
                name: "Masters");

            migrationBuilder.DropTable(
                name: "Menu");

            migrationBuilder.DropTable(
                name: "PriceChangeDetails");

            migrationBuilder.DropTable(
                name: "SMSTemplates");

            migrationBuilder.DropTable(
                name: "Transactions");

            migrationBuilder.DropTable(
                name: "UserBranches");

            migrationBuilder.DropTable(
                name: "UserPriviliges");

            migrationBuilder.DropTable(
                name: "Items");

            migrationBuilder.DropTable(
                name: "Stores");

            migrationBuilder.DropTable(
                name: "Branches");

            migrationBuilder.DropTable(
                name: "AspNetUsers");

            migrationBuilder.DropTable(
                name: "Capacities");

            migrationBuilder.DropTable(
                name: "Categories");

            migrationBuilder.DropTable(
                name: "Companies");

            migrationBuilder.DropTable(
                name: "Types");

            migrationBuilder.DropTable(
                name: "Zones");

            migrationBuilder.DropTable(
                name: "AspNetRoles");
        }
    }
}
