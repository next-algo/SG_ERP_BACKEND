namespace ERP.Common
{
    public class UserEmployeeLinkObject
    {
        public string? UserName { get; set; }

        //MasterEmployees.Id (NOT EmpNo) - null unlinks the user from their employee record.
        public int? MasterEmployeeId { get; set; }
    }
}
