using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryCMDM
    {
        [DisplayName("CMDM No")]
        public String CMDMNo { get; set; }

        [DisplayName("CMDM Type")]
        public String CMDMType { get; set; }

        [DisplayName("Transaction Date")]
        public DateTime TransactionDate { get; set; }

        [DisplayName("Reference No")]
        public String ReferenceNo { get; set; }

        [DisplayName("Remarks")]
        public String Remarks { get; set; }

        [DisplayName("Branch")]
        public String Branch { get; set; }

        [DisplayName("Territory")]
        public String Territory { get; set; }

        [DisplayName("Amount")]
        public Decimal Amount { get; set; }

        [DisplayName("Handling Fee")]
        public Decimal HandlingFee { get; set; }

        [DisplayName("JV No")]
        public String JVNo { get; set; }

        public Boolean isApproved { get; set; }

        public Boolean isPosted { get; set; }
    }
}
