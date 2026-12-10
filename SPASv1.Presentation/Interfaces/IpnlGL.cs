using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenter;
using System.Data;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;

namespace SPASv1.Presentation.Interfaces
{
    public interface IpnlGL : IReport
    {
        void GetMessage(object sender, ChangeEventArgs e);
        int GLViewType { get; }
        DataTable DtGLReport { get; }

        IList<qryGLReport> ListGLReport { set; }
        IList<RefGLOption> ListRefGLOption { set; }
        IList<RefGLSourceType> ListRefGLSourceType { set; }
        IList<TblChartOfAccounts> ListRefChartOfAccount { set; }
        IList<TblChartOfAccountsTerritory> ListRefTerritory { set; }
        IList<TblChartOfAccountsDivision> ListRefDivision { set; }
        IList<qryAccountCodes> ListRefDepartment { set; }

        String SelectedOption { get; }
        DataTable DtSelectedCOA { get; set; }
        DataTable DtSelectedJournalType { get; set; }
        DataTable DtSelectedColumn { get; set; }
        DataTable DtSelectedTerritory { get; set; }
        DataTable DtSelectedDivision { get; set; }
        DataTable DtSelectedDepartment { get; set; }
        RefCompany SelectedCompany { get; }

        IList<String> COAFilter { get; }
        IList<String> VisibleCol { get; }
        IList<String> SourceType { get; }
        IList<String> TerritoryFilter { get; }
        IList<String> DivisionFilter { get; }
        IList<String> DepartmentFilter { get; }

        DateTime StartDate { get; set; }
        DateTime EndDate { get; set; }
        String LoadingMessage { set; }
        int LoadingValue { get; set; }
        String GLReportPath { get; }
        String PrinterBy { get; }
        String RefCompany { get; }
        String TrialBalanceTemplate { get; }
        String TrialBalancePath { get; }
        List<int> BS_TrxYear { set; }
        int BS_Selected_TrxYear { get; }
        string BSIS_Path { get; }
        IList<RefaccountingDate> RefaccountingDate { set; }
        IList<RefAccountingBooks> RefAccountingBooks { set; }
        IList<RefAccountingRptType> RefAccountingRptType { set; }
        IList<RefAccountingRptOutput> RefAccountingRptOutput { set; }
        RefaccountingDate SelectedAcctDateTrx { get; }
        qryRptManagerCriteria qryRptManagerCriteria { get; }
        IList<qryPurchaseJournalPerTrx> PurchaseJournalPerTrxList { set; }
        DataTable DtRptManagerReport { get; set; }
        string RptManager_LocalPath { get; }
        String RptFileExtension { get; }
        IList<qryISBranch> qryISBranch_List { get; }

        String ExcelFileName { get; }
        IList<qryCommercialLoans> ListCommercialLoans { set; }
    }
}
