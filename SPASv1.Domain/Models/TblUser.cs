using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblUser
    {
        public string EmpID { get; set; }

        public string EmpCode { get; set; }

        public string UserName { get; set; }

        public string UserPassword { get; set; }

        public bool RememberMe { get; set; }

        public bool Administrator { get; set; }

        public string ClientName { get; set; }

        public bool Active { get; set; }

        public DateTime PasswordExpiration { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }
    }
}
