using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryPopupRequestList
    {

        [DisplayName("Request No")]
        public string RequestNo { get; set; }

        public string Reference { get; set; }

        [DisplayName("Date of Request")]
        public DateTime RequestDate { get; set; }

        public string Reason { get; set; }

        [DisplayName("Total Amount")]
        public decimal AmountDue { get; set; }

        [DisplayName("Check Name")]
        public string CheckName { get; set; }

        [DisplayName("Vendor Name")]
        public string VendorName { get; set; }

        [DisplayName("Requested By")]
        public string RequesterName { get; set; }
        
        [DisplayName("Type of Expense")]
        public string RequestDesc { get; set; } 

    }
}
