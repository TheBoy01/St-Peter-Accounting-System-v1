using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;

namespace SPASv1.Presentation.Interfaces
{
    public interface IpnlCustomer
    {
        void GetMessage(object sender, ChangeEventArgs e);

        TblCustomer TblCustomer { get; set; }
        IList<TblCustomer> ListTblCustomer { set; }
        IList<RefBranch> ListRefBranch { set; }
        IList<qryAccountCodes> ListDepartment { set; }
        String LoadingMessage { set; }
        int LoadingValue { get; set; }
        Boolean CanDoTask { set; }
    }
}
