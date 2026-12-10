using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryICR_DailySummary
    {
        public int Idx { get; set; }
        
        public string Remarks { get; set; }

        public DateTime PaymentDate { get; set; }

        public string PayeeName { get; set; }

        public string PaymentNumber { get; set; }

        public string CheckNo { get; set; }

        public decimal PaymentAmount { get; set; }

        public string APVNo { get; set; }

        public string AccountDeptCode { get; set; }

        public string FormOfPayment { get; set;}

        public string Status { get; set; }

        public string CheckName { get; set; }

        public string BankAccount { get; set; }

        public decimal TotalAmountPerBatch { get; set; }
    }
}
