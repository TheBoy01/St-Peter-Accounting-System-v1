using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class refZipcode
    {
        public string ZIPUID { get; set; }

        public string District { get; set; }

        public string ZipCode { get; set; }

        public string City { get; set; }

        public string Province { get; set; }

        public bool Active { get; set; }

        public string AuditUser { get; set; }

        public DateTime? AuditDate { get; set; }

        public string EditUser { get; set; }

        public DateTime? EditDate { get; set; }

    }

}
