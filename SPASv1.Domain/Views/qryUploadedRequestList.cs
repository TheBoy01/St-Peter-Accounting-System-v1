using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryUploadedRequestList
    {
        [DisplayName("Request Batch Filename")]
        public string PR_FileName { get; set; }

        [DisplayName("Total Requests")]
        public int TotalRequest { get; set; }

        [DisplayName("Total Amount Requests")]
        public decimal TotalAmountRequest { get; set; }

        [DisplayName("Uploaded By")]
        public string UploadedBy { get; set; }

        [DisplayName("Uploaded Date")]
        public DateTime UploadedDate { get; set; }

    }
}
