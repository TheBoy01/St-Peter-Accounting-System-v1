using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenter;
using System.Data;

namespace SPASv1.Presentation.Interfaces
{
   public interface ICOAView 
    {
       void GetMessage(object sender, ChangeEventArgs e);

       String LoadingMessage { set; }
       int LoadingValue { get; set; }

       TblUser TblUser { get; }
       RefCompany RefCompany { get; }
       Boolean CanDoTask { set; }
       String ExcelFile { get; }

       IList<RefType> RefType { set; }
       IList<RefCategory> RefCategory { set; }
       IList<RefNormalBalance> RefNormalBalance { set; }
       IList<TblChartOfAccounts> ListTblChartOfAccounts { set; }
       IList<RefGroupAccountType> ListRefGroupAccountType { set; }
       IList<RefGroupAccount> ListGroupAccount { set; }
       IList<vw_GroupAccount> ListCOAGrouping { set; }

       TblChartOfAccounts TblChartOfAccounts { get; set; }
       DataTable DtChartOfAccounts { get; set; }
       RefGroupAccount RefGroupAccount { get; set; }

       TblChartOfAccountsTerritory TblChartOfAccountsTerritory { get; set; }
       IList<TblChartOfAccountsTerritory> ListTblChartOfAccountsTerritory { set; }
       TblChartOfAccountsDivision TblChartOfAccountsDivision { get; set; }
       IList<qryCOADivisionLookUp> ListqryDivisionCOALookUp { set; }
       TblChartOfAccountsDepartment TblChartOfAccountsDepartment { get; set; }
       IList<qryCOADepartmentLookUp> ListqryDepartmentCOALookUp { set; }
       DataTable DtCodes { get; set; }

    }
}
