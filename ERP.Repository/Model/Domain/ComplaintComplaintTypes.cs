using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Repository.Model.Domain
{
    public class ComplaintComplaintTypes: BaseEntity
    {
        public int ComplaintId { get; set; }
        [ForeignKey("ComplaintId")]
        public CustomerComplaint Complaint { get; set; }
        public int ComplaintTypeId { get; set; }
        [ForeignKey("ComplaintTypeId")]
        public BasicMaintenance ComplaintType { get; set; }
    }
}
