using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class tblAuthorizeUser
    {

        public string EmpID { get; set; }

        public string EmpCode { get; set; }

        public bool Active { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
