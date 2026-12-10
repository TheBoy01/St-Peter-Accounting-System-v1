using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryPNBPesonet
    {
        public int RemittanceType { get; set; }
        public decimal Amount { get; set; }
        public string SourceAccount { get; set; }
        public string BeneficiaryName { get; set; }
        public string BeneficiaryBankCode { get; set; }
        public string BeneficiaryAddress { get; set; }
        public string BeneficiaryAccount { get; set; }
        public string BeneficiaryBankAddress { get; set; }
        public string BeneficiaryInformation { get; set; }
        public string BankInformation { get; set; }
    }
}
