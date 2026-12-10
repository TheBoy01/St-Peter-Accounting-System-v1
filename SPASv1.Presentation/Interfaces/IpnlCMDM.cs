using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using System.Data;
using SPASv1.Domain.LookUps;

namespace SPASv1.Presentation.Interfaces
{
    public interface IpnlCMDM : IReport
    {
        void GetMessage(object sender, ChangeEventArgs e);

        IList<RefCMDMType> RefCMDMType { set; }
        IList<RefCMDMAdvancesType> RefCMDMAdvancesType { set; }
        IList<RefCMDMSettlement> RefCMDMSettlement { set; }
        IList<qryDepositoryBank> qryDepositoryBank { set; }
        IList<TblChartOfAccounts> TblChartOfAccounts { set; }
        IList<qryMatch> MatchSource { set; }
        IList<qryAccountCodes> ListqryAccountCodes { set; }
        IList<TblEmployee> ListEmployee { set; }
        IList<TblCustomer> ListCustomer { set; }
        IList<TblCMDM> ListTblCMDM { set; }
        IList<String> TagType { set; }
        IList<String> ListBatch { set; }
        IList<TblCMDM> ListInquiry { set; }
        IList<vw_CMDM> ListViewForPosting { set; }
        IList<TblCMDM> ListForPostVoid { get; }
        IList<TblCMDM> ListSOA { set; }

        TblCMDM TblCMDM { get; set; }
        TblUser TblUser { get; }
        TblEmployee UserDetails { get; }
        RefCompany RefCompany { get; }

        DataTable DtEntrySource { get; set; }

        String Task { get; set; }
        String SelectedCMDMNo { get; }
        String SelectedTagType { get; }
        String FileName { get; }
        String LoadingMessage { set; }
        int LoadingValue { get; set; }
        Boolean CanDoTask { get; set; }

        String PreparedBy { get; }
        String SOATemplate { get; }
        String SOAOutput { get; }
        String EntryTemplate { get; }

        String CMDMType { get; }
        Decimal Amount { get; }
        Decimal HandlingFee { get; }
        String BankAccount { get; }
        String BranchCode { get; }

        DateTime DateRangeFrom { get; }
        DateTime DateRangeTo { get; }
        String FilterCMDMType { get; }
        String FilterStatus { get; }
        String FilterAuthor { get; }

        IList<vw_CMDM> ListViewCMDMHistory { set; }
        IList<vw_CMDMHistory> ListCMDMHistory { set; }
        IList<qryUserFilter> ListCMDMUser { set; }
    }
}
