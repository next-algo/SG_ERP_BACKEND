using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Common.ViewModel.HR
{
    public class LeaveTypeCountVM
    {
        public int All { get; set; }
        public int Active { get; set; }
        public int Inactive { get; set; }
        public List<LeaveTypeVM>? LeaveType { get; set; }
    }
}
