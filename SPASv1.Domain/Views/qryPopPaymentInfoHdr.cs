using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
   public  class qryPopPaymentInfoHdr
    { 
       public string PaymentNumber { get; set; }

       public DateTime PaymentDate { get; set; }

       public string TypeOfPayment { get; set; }

       public string VendorName { get; set; }

       public string Remarks { get; set; }

       public string Status { get; set; }

       public string CheckNo { get; set; }

       public string CheckName { get; set; }

       public decimal Amount { get; set; }
    }
}
