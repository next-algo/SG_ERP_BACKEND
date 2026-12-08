using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Common.ViewModel.HR
{
    public class LeaveCountVM
    {
        public int All { get; set; }
        public int Pending { get; set; }
        public int Approved { get; set; }
        public int PartiallyApproved { get; set; }
        public int Rejected { get; set; }
        public int Cancelled { get; set; }
        public List<LeaveVM>? Leave { get; set; }
    }
}
