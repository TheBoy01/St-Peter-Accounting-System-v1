using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.LookUps;
using System.Data;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;

namespace SPASv1.Presentation.Interfaces
{
    public interface IfrmCMDMUpload
    {
        void GetMessage(object sender, ChangeEventArgs e);
        
        String AuditUser { get; }
        String Filename { get; }
        String LoadingMessage { set; }
        int LoadingValue { get; set; }
        Boolean CanDoTask { set; }

        IList<qryCustomerLookUp> ListRefCustomer { set; }
        IList<qryAccountCodes> ListRefBranchAcc { set; }
        IList<RefCMDMAdvancesType> ListRefAdvances { set; }
        IList<RefCMDMSettlement> ListRefSettlement { set; }
        IList<qryMatch> ListRefMatch { set; }
        IList<TblChartOfAccounts> ListRefCOA { set; }

        IList<qryUploadCMDM> ListHeader { get; set; }
        IList<qryUploadCMDMEntry> ListEntry { set; }
        DataTable DtHeader { get; set; }
        DataTable DtEntry { get; set; }
    }
}
