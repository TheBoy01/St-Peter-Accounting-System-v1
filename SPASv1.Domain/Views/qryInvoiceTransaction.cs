using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryInvoiceTransaction
    {

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string UserName { get; set; }

        public string Reference { get; set; }

        public string Payee { get; set; }

        public string ClassID { get; set; }

        public string Status { get; set; }

        public string Reason { get; set; }

    }
}
