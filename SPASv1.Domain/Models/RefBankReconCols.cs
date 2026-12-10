using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefBankReconCols
    {

        public string BankCode { get; set; }

        public string TrxType { get; set; }

        public int Start_RowNo { get; set; }

        public int CheckNo_ColNo { get; set; }

        public int PostingDate_ColNo { get; set; }

        public int Amount_ColNo { get; set; }

        public int StatusDesc_ColNo { get; set; }

        public int BranchDesc_ColNo { get; set; }

        public int SubscriberName_ColNo { get; set; }

    }
}
