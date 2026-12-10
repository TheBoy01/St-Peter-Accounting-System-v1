using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefCompany
    {
        public string CompanyCode { get; set; }

        public string CompanyName { get; set; }

        public bool Active { get; set; }

        public string CompanyClass { get; set; }

        public string Address { get; set; }

        public string SSSNo { get; set; }

        public string PhilhealthNo { get; set; }

        public string PMID { get; set; }

        public string TIN { get; set; }

        public string CertificateNo { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }

    }

}
