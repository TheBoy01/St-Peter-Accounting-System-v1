using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class TblChartOfAccountsDepartment
    {
        public string AccountCode { get; set; }

        public string DivisionCode { get; set; }

        public string DeptCode { get; set; }

        public string DeptDesc { get; set; }

        public string DeptHead { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string AuditUser { get; set; }

        public DateTime AuditDate { get; set; }

        public bool UploadStat { get; set; }

        public string EditUser { get; set; }

        public DateTime EditDate { get; set; }

    }

}
