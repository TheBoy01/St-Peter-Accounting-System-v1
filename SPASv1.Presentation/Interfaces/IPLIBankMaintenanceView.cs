using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using System.Data;

namespace SPASv1.Presentation.Interfaces
{
    public interface IPLIBankMaintenanceView
    {
        void GetMessage(object sender, ChangeEventArgs e);

        IList<qryPLIBankMaintenanceList> qryPLIBankMaintenanceList { set; }
        string BankAccountNo { get; }
        string BankCode { get; }
        string LookUp_LoadingMessage { set; }
        int LookUp_LoadingValue { get; set; }
        List<RefBank> BankList { set;}
        List<string> CurrencyList { set; }
        List<string> BankAccountType { set; }
        List<RefBankBranch> BranchCode { set; }
        List<string> PaymentType { set; }
        List<string> FundTransferType { set; }
        bool CanCreate { set; }
        bool CanUpdate { set; }
        RefBankAccount NewBankInfo { get; }
        RefBankAccount OldBankInfo { get; }
        TblEmployee TblEmployee { get; }
        RefCompany RefCompany { get; }
    }
}
