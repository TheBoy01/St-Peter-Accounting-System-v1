using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefBankAssignment
    {

        public int PaymentType { get; set; }

        public string BankCode { get; set; }

        public string AccountNo { get; set; }

        public string DeptCode { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }
}
