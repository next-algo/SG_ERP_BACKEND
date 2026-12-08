using ERP.Common.ViewModel.Report;

namespace ERP.Common.ViewModel.Header
{
    public class CommissionAutoJVVM
    {
        public string? UserName { get; set; }
        public int? Month { get; set; }
        public DateTime? ToDate { get; set; }
        public List<EmployeeCommissionAutoJVVM> EmployeeCommissionAutoJVVMs { get; set; } = new();
        public List<EmployeeCommissionAutoJVBranchWiseVM> EmployeeCommissionAutoJVBranchWiseVMs { get; set; } = new();

    }
}
