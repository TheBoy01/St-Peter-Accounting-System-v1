using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryBankReconReport
    {

        public DateTime PostingDate { get; set; }

        public string BranchDesc { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

        public string CheckNo { get; set; }

        public DateTime ClearedDate { get; set; }

        public string PaymentStatus { get; set; }


    }
}
