using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Common.ViewModel.HR
{
    public class JobPostingCountVM
    {
        public int All { get; set; }
        public int Open { get; set; }
        public int Close { get; set; }
        public List<JobPostingVM>? JobPosting { get; set; }
    }
}
