using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class RefInvoiceType
    {
        public RefInvoiceType()
        {
            InvoiceID = string.Empty;
            InvoiceDesc = string.Empty;
        }
        [StringLength(2)]
        public string InvoiceID { get; set; }

        [StringLength(15)]
        public string InvoiceDesc { get; set; }

    }
}
