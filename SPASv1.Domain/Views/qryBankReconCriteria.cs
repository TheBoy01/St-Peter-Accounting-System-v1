using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryBankReconCriteria
    {

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

        public string BankAccountNo { get; set; }

        public string ChequeNo { get; set; }

    }
}
