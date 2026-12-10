using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryPaymentRequestList
    {
        [DisplayName("Request No")]
        public string RequestNo { get; set; }

        [DisplayName("Date of Request")]
        public DateTime RequestDate { get; set; }

        [DisplayName("Check Name")]
        public string CheckName { get; set; }

        [DisplayName("Vendor ID")]
        public string VendorID { get; set; }

        [DisplayName("Vendor Name")]
        public string VendorName { get; set; }

        [DisplayName("Requester Name")]
        public string RequesterName { get; set; }

        [DisplayName("Audited By")]
        public string AuditUser { get; set; }

        [DisplayName("Request Type")]
        public string RequestDesc { get; set; }

        [DisplayName("Due Date")]
        public DateTime DueDate { get; set; }


        public string Reference { get; set; }

        public string Purpose { get; set; }

        [DisplayName("Total Amount")]
        public decimal AmountDue { get; set; }

    }
}
