using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Common.ViewModel.HR
{
    public class HolidayCountVM
    {
        public int All { get; set; }
        public int Active { get; set; }
        public int Cancelled { get; set; }
        public List<HolidayVM>? Holiday { get; set; }
    }
}
