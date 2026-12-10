using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryEncodedRequestList
    {
        public string Reference { get; set; }

        [DisplayName("Department")]
        public string DeptCode { get; set; }

        [DisplayName("Vendor Name")]
        public string VendorName { get; set; }

        [DisplayName("Request Amount")]
        public decimal RequestAmount { get; set; }

        [DisplayName("Request Date")]
        public DateTime RequestDate { get; set; }
         
        [DisplayName("Request Status")]
        public string RequestStat { get; set; }
         
        [DisplayName("Request Number")]
        public string RequestNo { get; set; }

        [DisplayName("Employee Name")]
        public string InsertedBy { get; set; }
         
        public string Purpose { get; set; }
          
        public string VendorID { get; set; }
        //[DisplayName("Type of Expense")]
        //public string ClassID { get; set; }

 
    }
}
