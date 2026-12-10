using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryBatchPaymentRequestList
    { 
        [DisplayName("Uploaded File Name")]
        public string RequestNo { get; set; }

        [DisplayName("Request Total Amount")]
        public decimal RequestAmount { get; set; }

        [DisplayName("Request Status")]
        public string RequestStat { get; set; } 

        [DisplayName("Request Date")]
        public DateTime RequestDate { get; set; }

        //[DisplayName("Type of Expense")]
        //public string ClassID { get; set; }


    }
}
