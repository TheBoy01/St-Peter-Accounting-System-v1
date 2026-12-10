using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryPLIBankMaintenanceList
    {
        public string AccountNo { get; set; }

        public string BankName { get; set; }

        public string Currency { get; set; }

        public string BankAccountType { get; set; }

        public string BranchCode { get; set; }

        public string PaymentType { get; set; }

        public string AccountCode { get; set; }

        public string LastUsedCheckNo { get; set; }

        public string FundType { get; set; }

        public string BranchCode_int { get; set; }

        public string BankCode { get; set; }

        public int BookletSize { get; set; }
    }
}
