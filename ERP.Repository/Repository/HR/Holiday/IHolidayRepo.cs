using ERP.Common;
using ERP.Common.ViewModel.HR;
using ERP.Repository.Model.Domain.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Repository
{
    public interface IHolidayRepo
    {
        public Task<Holiday?> Insert(Holiday entity);
        public Task<Holiday?> Update(Holiday entity);
        public Task<(IEnumerable<Holiday> List, int TotalCount, int All, int Active, int Cancelled)> GetAllHolidays(QueryParameters queryParameters);
    }
}
