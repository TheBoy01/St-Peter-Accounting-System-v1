using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.Models;
using SPASv1.Domain.LookUps;

namespace SPASv1.Presentation.Interfaces
{
    public interface IfrmSetEntry
    {
        void GetMessage(object sender, ChangeEventArgs e);

        IList<RefCMDMType> ListRefCMDMType { set; }
        IList<TblChartOfAccounts> ListRefCOA { set; }
        IList<qryDefaultEntry> ListqryDefaultEntry { set; }

        TblDefaultEntry DebitEntry { get; set; }
        TblDefaultEntry CreditEntry { get; set; }
        TblDefaultEntry HFEntry { get; set; }
        String SelectedEntryCode { get; set; }
        String LoadingMessage { set; }
        int LoadingValue { get; set; }
        bool hasHF { get; set; }
    }
}
