using ERP.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Service.Services.HR
{
    public interface IMachineService
    {
        public Task<MachineVM> Insert(MachineVM entity);
        public Task<MachineVM> Update(MachineVM entity);
        public Task<(IEnumerable<MachineVM> List, int TotalCount)> GetAllMachines(QueryParameters queryParameters);
        public Task<string?> GetNextCode();
        public Task<bool> RecordHeartbeat(string machineId, string? laptopName, bool connected);
        public Task<MachineVM?> GetBySerialNumber(string serialNumber);
        public Task RecordAdmsHeartbeat(string machineId);
        public Task<List<MachineVM>> GetMyMachines(string userId, string? userRole);
        public Task<List<MachineUserOptionVM>> GetUserOptions();
    }
}
