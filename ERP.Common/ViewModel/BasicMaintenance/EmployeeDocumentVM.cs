using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Common.ViewModel.BasicMaintenance
{
    public class EmployeeDocumentVM
    {
        public int Id { get; set; }
        public string? Code { get; set; }
        public string? Type { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool IsRequired { get; set; }
        public int Status { get; set; }
    }
}
