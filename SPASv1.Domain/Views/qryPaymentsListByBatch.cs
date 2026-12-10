using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryPaymentsListByBatch
    {
        [DisplayName("Batch No")]
        public string BatchNo { get; set; }

        [DisplayName("Total Debit")]
        public decimal TotalDebit { get; set; }

        [DisplayName("Total Credit")]
        public decimal TotalCredit { get; set; }

        [DisplayName("Total No. of Transactions")]
        public int TotalNoOfTransactions { get; set; }

        [DisplayName("Audit User")]
        public string AuditUser { get; set; }

        [DisplayName("Audit Date")]
        public DateTime AuditDate { get; set; }

    }
}
