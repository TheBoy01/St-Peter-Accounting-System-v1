using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryShowInvoiceDtl
    {

        public string AccountCode { get; set; }

        //[Required]
        public string AccountDesc { get; set; }

        //[Required]
        public string DepartmentCode { get; set; }

        //[Required]
        public string DivisionCode { get; set; }

        //[Required]
        public string TerritoryCode { get; set; }

        //[Required] 
        public string Debit { get; set; }

        //[Required] 
        public string Credit { get; set; }

        public string Note { get; set; }

    }
}
