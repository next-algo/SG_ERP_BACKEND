using ERP.Common;
using ERP.Repository.Model.Domain.HR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Repository
{
    public interface IMachineRepo
    {
        public Task<Machine?> Insert(Machine entity);
        public Task<Machine?> Update(Machine entity);
        public Task<(IEnumerable<Machine> List, int TotalCount)> GetAllMachines(QueryParameters queryParameters);
        public Task<string?> GetNextCode();
        public Task<bool> RecordHeartbeat(string machineId, string? laptopName, bool connected);
        public Task<Machine?> GetBySerialNumber(string serialNumber);
        public Task RecordAdmsHeartbeat(string machineId);
        public Task<List<Machine>> GetMachinesForUser(string userId, string? userRole);
        public Task<List<MachineUserOptionVM>> GetUserOptions();
    }
}
