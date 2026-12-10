using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblPayrollHdr
    {
        public string PayrollNo { get; set; }

        public string VendorID { get; set; }

        public string PayType { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

    }

}
