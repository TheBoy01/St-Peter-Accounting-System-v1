using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblUserAccess
    {
        public string EmpCode { get; set; }

        public string CompanyCode { get; set; }

        public string ModuleCode { get; set; }

        public bool Create { get; set; }

        public bool Read { get; set; }

        public bool Update { get; set; }

        public bool Delete { get; set; }

        public bool Post { get; set; }

        public bool Void { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }

    }
}
