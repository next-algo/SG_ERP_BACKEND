namespace ERP.Common
{
    /// <summary>
    /// LDC compatible Chart of Account shape built from SEL Masters.
    /// AccountCode is the short code for the level (11, 11-02, 11-02-010),
    /// FullAccountCode is the actual SEL Masters code (11-00-000, 11-02-000, 11-02-010)
    /// </summary>
    public class ChartOfAccountVM
    {
        public int Id { get; set; }

        public string? Level { get; set; }

        public string AccountCode { get; set; } = string.Empty;
        public string FullAccountCode { get; set; } = string.Empty;
        public string? AccountName { get; set; }
        public string? AccountDescription { get; set; }

        public string? Description
        {
            get
            {
                return $"{AccountCode} - {AccountName}";
            }
        }

        public string? BranchCode { get; set; }

        public int? Level1Id { get; set; }
        public string? Level1Name { get; set; }

        public int? Level2Id { get; set; }
        public string? Level2Name { get; set; }

        public int? Level3Id { get; set; }
        public string? Level3Name { get; set; }

        public double? DebitAmount { get; set; }
        public double? CreditAmount { get; set; }
        public int Status { get; set; }

        // Account Type is mapped to SEL Control
        public string? AccountTypeCode { get; set; }
        public string? AccountTypeName { get; set; }
        public string? AccountLevel { get; set; }
        public string? AccountSubTypeCode { get; set; }
        public string? AccountSubTypeName { get; set; }
    }
}
