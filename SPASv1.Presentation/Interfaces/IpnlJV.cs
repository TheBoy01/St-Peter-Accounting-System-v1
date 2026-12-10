using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.Models;
using System.Data;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;

namespace SPASv1.Presentation.Interfaces
{
    public interface IpnlJV
    {
        void GetMessage(object sender, ChangeEventArgs e);

        IList<qryUserFilter> ListJVUser { set; }
        IList<RefJVSubClass> RefJVSubClass { set; }
        IList<TblChartOfAccounts> TblChartOfAccounts { set; }
        IList<TblJournalVoucher> ListTblJournalVoucher { set; }
        IList<qryAccountCodes> ListqryAccountCodes { set; }
        IList<vw_JournalVoucher> ListJVForPosting { get; set; }
        IList<TblJournalVoucher> ListJVToBeApprovePost { get; }
        IList<vw_JournalVoucher> ListJVHistory { set; }
        IList<vw_JVHistory> SelectedJVHistory { set; }

        TblJournalVoucher TblJournalVoucher { get; set; }
        TblUser TblUser { get; }
        RefCompany RefCompany { get; }

        String Task { get; set; }
        String LoadingMessage { set; }
        int LoadingValue { get; set; }
        String ExcelFile { get; }
        String EntryTemplate { get; }
        DataTable DtJVSource { get; set; }
        
        Boolean CanDoTask { set; }
        String ReversalJV { set; }
        String SelectedJV { get; }
        String FilterSubClass { get; }
        String FilterStatus { get; }
        String FilterName { get; }
        DateTime DateRangeFrom { get; }
        DateTime DateRangeTo { get; }


        DataTable DtForExport { get; }
    }
}
