
namespace ERP.Common
{
    public class EmployeeHierarchyVM
    {
        // MasterEmployees.Id — tree key (matches ParentId's keyspace).
        public int Id { get; set; }
        // Human employee number, display only.
        public int EmpNo { get; set; }
        public int? ParentId { get; set; }
        public string? Name { get; set; }
        public string? Desgnation { get; set; }
        public string? Department { get; set; }
        public string? ImageUrl { get; set; }
    }
}
