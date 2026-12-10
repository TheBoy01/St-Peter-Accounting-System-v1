using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class RefPaymentType
    {
        public RefPaymentType()
        {
            PaymentID = 0;
            PaymentDesc = string.Empty;
        }
        public int PaymentID { get; set; }

        [StringLength(15)]
        public string PaymentDesc { get; set; }

    }
}
