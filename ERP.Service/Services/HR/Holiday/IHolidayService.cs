using ERP.Common;
using ERP.Common.ViewModel.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Service.Services.HR
{
    public interface IHolidayService
    {
        public Task<HolidayVM> Insert(HolidayVM entity);
        public Task<HolidayVM> Update(HolidayVM entity);
        public Task<(IEnumerable<HolidayCountVM> List, int TotalCount)> GetAllHolidays(QueryParameters queryParameters);
    }
}
