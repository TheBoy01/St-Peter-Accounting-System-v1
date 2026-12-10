using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.LookUps;

namespace SPASv1.Presentation.Interfaces
{
    public interface ICompanyView
    {
        TblPerson TblPerson { set; }
        void GetMessage(object sender, ChangeEventArgs e);
        IList<RefCompany> RefCompanyList { get; set; }
        TblUser TblUser { get; }
        RefCompany RefSelectedCompany { get; }
        IList<qryDashboard> ListForProcess { set; }
        IList<qryDashboard> ListDashboardToday { set; }
        IList<qryDashboard> ListDashboardForPosting { set; }
        IList<vwDashboard> ListTransactions { set; }
        String TransactionRefType { get; }
        List<string> UserListModules { set; }
        String DesiredPass { get; }
        String LoadingMessage { set; }
        int LoadingValue { get; set; }
        IList<TblCompanyAccess> TblCompanyAccess { set; }
        IList<TblDashboardAccess> TblDashboardAccess { set; }
    }
}
