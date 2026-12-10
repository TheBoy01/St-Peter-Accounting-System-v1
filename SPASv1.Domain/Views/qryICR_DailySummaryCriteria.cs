using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryICR_DailySummaryCriteria
    {

        public string AccountNo { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string PaymentStatus { get; set; }

        public bool WithBranchExpense { get; set; }

        public string DateType { get; set; }

    }
}
