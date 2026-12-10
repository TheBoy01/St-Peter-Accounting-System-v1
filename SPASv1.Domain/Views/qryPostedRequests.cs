using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Views
{
    public class qryPostedRequests
    {
        public qryPostedRequests()
        {
            RequestNo = string.Empty;
            RequestStatus = string.Empty;
            AuditUser = string.Empty;
            DeptCode = string.Empty;
            Reference = string.Empty;
            Purpose = string.Empty;
        }


        [StringLength(12)]
        public string RequestNo { get; set; } 

        [StringLength(5)]
        public string RequestStatus { get; set; } 

        [StringLength(25)]
        public string AuditUser { get; set; }

        [StringLength(25)]
        public string DeptCode { get; set; }

        [StringLength(50)]
        public string Reference { get; set; }

        [StringLength(150)]
        public string Purpose { get; set; }



    }
}
