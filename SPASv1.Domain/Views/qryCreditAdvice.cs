using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryCreditAdvice
    {
        public string AccountNo { get; set; }

        public decimal Amount { get; set; }

        public string PaymentName { get; set; }

        public string PaymentNumber { get; set; }

        public DateTime APVDate { get; set; }

        public string Remarks { get; set; }

        public DateTime PaymentDate { get; set; }

        public string Email { get; set; }
    }
}
