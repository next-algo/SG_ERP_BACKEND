using System.ComponentModel.DataAnnotations;

namespace ERP.Common.ViewModel.PriceChange
{
    public class TurnoverSheetDetailVM
    {
        public int Id { get; set; }

        [StringLength(6)]
        public string? TransactionNumber { get; set; }

        [StringLength(9)]
        public string? TransactionYear { get; set; }

        [StringLength(60)]
        public string? Description { get; set; }

        [StringLength(15)]
        public string? ItemCode { get; set; }

        public int BranchStock { get; set; } = 0;
        public int HeadOfficeStock { get; set; } = 0;

        private double? _SMTurnoverPercentage;
        public double? SMTurnoverPercentage
        {
            get => _SMTurnoverPercentage;
            set => _SMTurnoverPercentage = value;
        }

        private double? _BMTurnoverPercentage_Part1;
        public double? BMTurnoverPercentage_Part1
        {
            get => _BMTurnoverPercentage_Part1;
            set => _BMTurnoverPercentage_Part1 = value;
        }

        public int Status { get; set; }
        public List<ChangeLogVM>? ChangeLogs { get; set; }
    }
}
