using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Views;

namespace SPASv1.Domain.Parameter
{
    public class BankReconParams
    {

        public bool IsInvalidFilename { get; set; }

        public bool IsBankAcctNotFound { get; set; }

        public bool IsChecknoNotPosted { get; set; }

        public string CurrentCheckNo { get; set; }

        public string CurrentPaymentNo { get; set; }

        public bool IsCheckNoNotFound { get; set; }

        public bool IsCheckNoUploaded { get; set; }

        public IList<qryBankReconReport> BankReconReportList { get; set; }

        public bool IsIS2Inactive { get; set; }

        public bool CheckNoHasDuplicate { get; set; }

        public List<string> CheckNoDuplicates { get; set; }

        public bool IsUploadedEmpty { get; set; }

        public bool IsPaymentNoNotExist { get; set; }
         
    }
}
