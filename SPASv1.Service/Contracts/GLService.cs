using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using SPASv1.Presentation.Interfaces;
using System.Data;
using SPASv1.Service.Utilities;
using SPASv1.Service.Rules;
using SPASv1.Domain.Parameter;

namespace SPASv1.Service.Contracts
{
    public class GLService
    {
        private RepositoryUnit _repo;

        public GLService()
        {
            _repo = new RepositoryUnit();
        }

        #region PopUp

        public DataTable getJournalType()
        {
            return Utility.ToDataTable<RefGLSourceType>(_repo.RefGLSourceTypeRepository.GetRefGLSourceType());
        }

        public DataTable getDtTerritoryAccountCode()
        {
            DataTable _dtTerritory = Utility.ToDataTable<TblChartOfAccountsTerritory>(_repo.TblChartOfAccountsTerritoryRepository.ChartOfAccountsTerritoryList());

            foreach (string colname in _dtTerritory.Columns.Cast<DataColumn>().Where(a => a.ColumnName != "AccountCode" &&
                                                                                          a.ColumnName != "TerritoryCode" &&
                                                                                          a.ColumnName != "TerritoryDesc").Select(a => a.ColumnName).ToList())
            {
                _dtTerritory.Columns.Remove(colname);
            }

            return _dtTerritory;
        }

        public DataTable getDtDivisionAccountCode(IList<String> TerritoryFilter)
        {
            DataTable _dtDivision;

            if (TerritoryFilter == null || TerritoryFilter.Count == 0)
            {
                _dtDivision = Utility.ToDataTable<TblChartOfAccountsDivision>(_repo.TblChartOfAccountsDivisionRepository.ChartOfAccountsDivisionList());
            }
            else
            {
                _dtDivision = Utility.ToDataTable<TblChartOfAccountsDivision>(_repo.TblChartOfAccountsDivisionRepository.ChartOfAccountsDivisionList().Where(a => TerritoryFilter.Any(b => b == a.TerritoryCode)).ToList());
            }

            foreach (string colname in _dtDivision.Columns.Cast<DataColumn>().Where(a => a.ColumnName != "AccountCode" &&
                                                                                         a.ColumnName != "TerritoryCode" &&
                                                                                         a.ColumnName != "DivisionCode" &&
                                                                                         a.ColumnName != "DivisionDesc").Select(a => a.ColumnName).ToList())
            {
                _dtDivision.Columns.Remove(colname);
            }

            return _dtDivision;
        }

        public DataTable getDtDepartmentAccountCode(IList<String> TerritoryFilter, IList<String> DivisionFilter)
        {
            DataTable _dtDepartment;

            if ((TerritoryFilter == null || TerritoryFilter.Count == 0) && (DivisionFilter == null || DivisionFilter.Count == 0))
            {
                _dtDepartment = Utility.ToDataTable<qryAccountCodes>(_repo.RefBranchRepository.GetAccountCodes());
            }
            else if (TerritoryFilter != null && TerritoryFilter.Count > 0 && (DivisionFilter == null || DivisionFilter.Count == 0))
            {
                _dtDepartment = Utility.ToDataTable<qryAccountCodes>(_repo.RefBranchRepository.GetAccountCodes().Where(a => TerritoryFilter.Any(b => b == a.TerritoryCode)).ToList());
            }
            else if ((TerritoryFilter == null || TerritoryFilter.Count == 0) && DivisionFilter != null && DivisionFilter.Count > 0)
            {
                _dtDepartment = Utility.ToDataTable<qryAccountCodes>(_repo.RefBranchRepository.GetAccountCodes().Where(a => DivisionFilter.Any(b => b == a.DivisionCode)).ToList());
            }
            else
            {
                _dtDepartment = Utility.ToDataTable<qryAccountCodes>(_repo.RefBranchRepository.GetAccountCodes().Where(a => TerritoryFilter.Any(b => b == a.TerritoryCode) && DivisionFilter.Any(c => c == a.DivisionCode)).ToList());
            }

            foreach (string colname in _dtDepartment.Columns.Cast<DataColumn>().Where(a => a.ColumnName != "DeptAcc" &&
                                                                                           a.ColumnName != "DeptCode" &&
                                                                                           a.ColumnName != "DeptDesc" &&
                                                                                           a.ColumnName != "TerritoryCode" &&
                                                                                           a.ColumnName != "DivisionCode").Select(a => a.ColumnName).ToList())
            {
                _dtDepartment.Columns.Remove(colname);
            }

            return _dtDepartment;
        }

        public DataTable getDtChartOfAccount()
        {
            return Utility.ToDataTable<vwChartOfAccount>(_repo.TblCOARepository.getActiveChartOfAccount());
        }

        #endregion

        public IList<RefGLOption> getRefGLOption()
        {
            return _repo.RefGLOptionRepository.GetRefGLOption();
        }

        public DataTable getRefGLOptionJournalType(String TemplateCode)
        {
            return Utility.ToDataTable<RefGLOption_SourceType>(_repo.RefGLOptionRepository.GetRefGLOptionSourceTypePerTemplate(TemplateCode));
        }

        public DataTable getRefGLOptionCOA(String TemplateCode)
        {
            return Utility.ToDataTable<RefGLOption_COA>(_repo.RefGLOptionRepository.GetRefGLOptionCOAPerTemplate(TemplateCode));
        }

        public DataTable getRefGLOutput(String TemplateCode)
        {
            return Utility.ToDataTable<RefGLOption_Output>(_repo.RefGLOptionRepository.GetRefGLOptionOutputPerTemplate(TemplateCode));
        }

        public IList<RefGLSourceType> getGLSourceType()
        {
            return _repo.RefGLSourceTypeRepository.GetRefGLSourceType();
        }

        public IList<TblChartOfAccounts> getCOA()
        {
            return _repo.TblCOARepository.ReadChartOfAccounts();
        }

        public IList<TblChartOfAccountsTerritory> getRefTerritory()
        {
            return _repo.TblChartOfAccountsTerritoryRepository.ChartOfAccountsTerritoryList();
        }

        public IList<TblChartOfAccountsDivision> getRefDivision()
        {
            return _repo.TblChartOfAccountsDivisionRepository.ChartOfAccountsDivisionList();
        }

        public IList<qryAccountCodes> getRefDepartment()
        {
            return _repo.RefBranchRepository.GetAccountCodes();
        }

        public List<int> getDistinctGLTrxYear()
        {
            return _repo.TblGeneralLedgerRepository.getDistinctGLTrxYear();
        }

        public void updateGLAccountDesc()
        {
            _repo.TblGeneralLedgerRepository.UpdateGLAccountDesc();
        }

        public IList<qryTrialBalance> getTrialBalance(DateTime Start, DateTime End)
        {
            return _repo.TblGeneralLedgerRepository.GetTrialBalance(Start, End);
        }

        public DataTable getDTTrialBalance(DateTime Start, DateTime End)
        {
            return Utility.ToDataTable<qryTrialBalance>(_repo.TblGeneralLedgerRepository.GetTrialBalance(Start, End));
        }

        public DataTable getGeneralLedger(DateTime Start, DateTime End)
        {
            return Utility.ToDataTable<qryGeneralLedger>(_repo.TblGeneralLedgerRepository.GetGeneralLedger(Start, End));
        }

        public DataTable getGeneralJournal(DateTime Start, DateTime End)
        {
            return Utility.ToDataTable<qryGeneralLedger>(_repo.TblGeneralLedgerRepository.GetGeneralJournal(Start, End));
        }

        public DataTable getCashReceiptsJournal(DateTime Start, DateTime End)
        {
            return Utility.ToDataTable<qryGeneralLedger>(_repo.TblGeneralLedgerRepository.GetCashReceiptsJournal(Start, End));
        }

        public IList<qryGLReport> getGLReport(DateTime Start, DateTime End, IList<String> SourceType, IList<String> COA, int viewType, IList<String> Territory, IList<String> Division, IList<String> Department)
        {
            return _repo.TblGeneralLedgerRepository.GetGLReport(Start, End, SourceType, COA, viewType, Territory, Division, Department).Where(a => a.Amount != 0).ToList();
        }

        public Report GenerateCRJ(DateTime Start, DateTime End, String CompanyName, String Address, String TIN, String Software, String CertNo)
        {
            Report _Report = new Report();
            _Report.WindowName = "Cash Receipts Journal";
            _Report.ReportName = "rptCRJ.rpt";

            DataTable _ParameterFields = new DataTable();
            _ParameterFields.Columns.Add("Start", typeof(string));
            _ParameterFields.Columns.Add("End", typeof(string));
            _ParameterFields.Columns.Add("CompanyName", typeof(string));
            _ParameterFields.Columns.Add("CompanyAddress", typeof(string));
            _ParameterFields.Columns.Add("CompanyTIN", typeof(string));
            _ParameterFields.Columns.Add("AppSoftware", typeof(string));
            _ParameterFields.Columns.Add("CompanyCertNo", typeof(string));

            _ParameterFields.Rows.Add("@StartDate", Start.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("@EndDate", End.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("CompanyName", CompanyName);
            _ParameterFields.Rows.Add("CompanyAddress", Address);
            _ParameterFields.Rows.Add("CompanyTIN", TIN);
            _ParameterFields.Rows.Add("AppSoftware", Software);
            _ParameterFields.Rows.Add("CompanyCertNo", CertNo);

            _Report.ParameterFields = _ParameterFields;
            return _Report;
        }

        public Report GenerateCRJXLSX(DateTime Start, DateTime End, String CompanyName, String Address, String TIN, String Software, String CertNo)
        {
            Report _Report = new Report();
            _Report.WindowName = "Cash Receipts Journal";
            _Report.ReportName = "rptCRJXLSX.rpt";

            DataTable _ParameterFields = new DataTable();
            _ParameterFields.Columns.Add("Start", typeof(string));
            _ParameterFields.Columns.Add("End", typeof(string));
            _ParameterFields.Columns.Add("CompanyName", typeof(string));
            _ParameterFields.Columns.Add("CompanyAddress", typeof(string));
            _ParameterFields.Columns.Add("CompanyTIN", typeof(string));
            _ParameterFields.Columns.Add("AppSoftware", typeof(string));
            _ParameterFields.Columns.Add("CompanyCertNo", typeof(string));

            _ParameterFields.Rows.Add("@StartDate", Start.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("@EndDate", End.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("CompanyName", CompanyName);
            _ParameterFields.Rows.Add("CompanyAddress", Address);
            _ParameterFields.Rows.Add("CompanyTIN", TIN);
            _ParameterFields.Rows.Add("AppSoftware", Software);
            _ParameterFields.Rows.Add("CompanyCertNo", CertNo);

            _Report.ParameterFields = _ParameterFields;
            return _Report;
        }

        public Report GenerateGeneralJournal(DateTime Start, DateTime End, String CompanyName, String Address, String TIN, String Software, String CertNo)
        {
            Report _Report = new Report();
            _Report.WindowName = "General Journal";
            _Report.ReportName = "rptGeneralJournal.rpt";

            DataTable _ParameterFields = new DataTable();
            _ParameterFields.Columns.Add("Start", typeof(string));
            _ParameterFields.Columns.Add("End", typeof(string));
            _ParameterFields.Columns.Add("CompanyName", typeof(string));
            _ParameterFields.Columns.Add("CompanyAddress", typeof(string));
            _ParameterFields.Columns.Add("CompanyTIN", typeof(string));
            _ParameterFields.Columns.Add("AppSoftware", typeof(string));
            _ParameterFields.Columns.Add("CompanyCertNo", typeof(string));

            _ParameterFields.Rows.Add("@StartDate", Start.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("@EndDate", End.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("CompanyName", CompanyName);
            _ParameterFields.Rows.Add("CompanyAddress", Address);
            _ParameterFields.Rows.Add("CompanyTIN", TIN);
            _ParameterFields.Rows.Add("AppSoftware", Software);
            _ParameterFields.Rows.Add("CompanyCertNo", CertNo);

            _Report.ParameterFields = _ParameterFields;
            return _Report;
        }

        public Report GenerateGeneralJournalXLSX(DateTime Start, DateTime End, String CompanyName, String Address, String TIN, String Software, String CertNo)
        {
            Report _Report = new Report();
            _Report.WindowName = "General Journal";
            _Report.ReportName = "rptGeneralJournalXLSX.rpt";

            DataTable _ParameterFields = new DataTable();
            _ParameterFields.Columns.Add("Start", typeof(string));
            _ParameterFields.Columns.Add("End", typeof(string));
            _ParameterFields.Columns.Add("CompanyName", typeof(string));
            _ParameterFields.Columns.Add("CompanyAddress", typeof(string));
            _ParameterFields.Columns.Add("CompanyTIN", typeof(string));
            _ParameterFields.Columns.Add("AppSoftware", typeof(string));
            _ParameterFields.Columns.Add("CompanyCertNo", typeof(string));

            _ParameterFields.Rows.Add("@StartDate", Start.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("@EndDate", End.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("CompanyName", CompanyName);
            _ParameterFields.Rows.Add("CompanyAddress", Address);
            _ParameterFields.Rows.Add("CompanyTIN", TIN);
            _ParameterFields.Rows.Add("AppSoftware", Software);
            _ParameterFields.Rows.Add("CompanyCertNo", CertNo);

            _Report.ParameterFields = _ParameterFields;
            return _Report;
        }

        public Report GenerateGeneralLedger(DateTime Start, DateTime End, String CompanyName, String Address, String TIN, String Software, String CertNo)
        {
            Report _Report = new Report();
            _Report.WindowName = "General Ledger";
            _Report.ReportName = "rptGeneralLedger.rpt";

            DataTable _ParameterFields = new DataTable();
            _ParameterFields.Columns.Add("Start", typeof(string));
            _ParameterFields.Columns.Add("End", typeof(string));
            _ParameterFields.Columns.Add("CompanyName", typeof(string));
            _ParameterFields.Columns.Add("CompanyAddress", typeof(string));
            _ParameterFields.Columns.Add("CompanyTIN", typeof(string));
            _ParameterFields.Columns.Add("AppSoftware", typeof(string));
            _ParameterFields.Columns.Add("CompanyCertNo", typeof(string));

            _ParameterFields.Rows.Add("@StartDate", Start.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("@EndDate", End.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("CompanyName", CompanyName);
            _ParameterFields.Rows.Add("CompanyAddress", Address);
            _ParameterFields.Rows.Add("CompanyTIN", TIN);
            _ParameterFields.Rows.Add("AppSoftware", Software);
            _ParameterFields.Rows.Add("CompanyCertNo", CertNo);

            _Report.ParameterFields = _ParameterFields;
            return _Report;
        }

        public Report GenerateGeneralLedgerXLSX(DateTime Start, DateTime End, String CompanyName, String Address, String TIN, String Software, String CertNo)
        {
            Report _Report = new Report();
            _Report.WindowName = "General Ledger";
            _Report.ReportName = "rptGeneralLedgerXLSX.rpt";

            DataTable _ParameterFields = new DataTable();
            _ParameterFields.Columns.Add("Start", typeof(string));
            _ParameterFields.Columns.Add("End", typeof(string));
            _ParameterFields.Columns.Add("CompanyName", typeof(string));
            _ParameterFields.Columns.Add("CompanyAddress", typeof(string));
            _ParameterFields.Columns.Add("CompanyTIN", typeof(string));
            _ParameterFields.Columns.Add("AppSoftware", typeof(string));
            _ParameterFields.Columns.Add("CompanyCertNo", typeof(string));

            _ParameterFields.Rows.Add("@StartDate", Start.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("@EndDate", End.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("CompanyName", CompanyName);
            _ParameterFields.Rows.Add("CompanyAddress", Address);
            _ParameterFields.Rows.Add("CompanyTIN", TIN);
            _ParameterFields.Rows.Add("AppSoftware", Software);
            _ParameterFields.Rows.Add("CompanyCertNo", CertNo);

            _Report.ParameterFields = _ParameterFields;
            return _Report;
        }

        public Report GenerateTrialBalance(DateTime start, DateTime end, String CompanyName)
        {
            Report _Report = new Report();
            _Report.WindowName = "Trial Balance Report";
            _Report.ReportName = "TrialBalance.rpt";

            String _periodCover = start.ToString("MM/dd/yyyy") + " to " + end.ToString("MM/dd/yyyy");
            DataTable _ParameterFields = new DataTable();

            _ParameterFields.Columns.Add("Start", typeof(string));
            _ParameterFields.Columns.Add("End", typeof(string));
            _ParameterFields.Columns.Add("Cover", typeof(string));

            _ParameterFields.Rows.Add("@StartDate", start.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("@EndDate", end.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("PeriodCover", _periodCover);
            _ParameterFields.Rows.Add("CompanyName", CompanyName);

            _Report.ParameterFields = _ParameterFields;
            return _Report;
        }

        public Report GenerateTrialBalanceXLSX(DateTime start, DateTime end, String CompanyName)
        {
            Report _Report = new Report();
            _Report.WindowName = "Trial Balance Report";
            _Report.ReportName = "TrialBalanceXLSX.rpt";

            String _periodCover = start.ToString("MM/dd/yyyy") + " to " + end.ToString("MM/dd/yyyy");
            DataTable _ParameterFields = new DataTable();

            _ParameterFields.Columns.Add("Start", typeof(string));
            _ParameterFields.Columns.Add("End", typeof(string));
            _ParameterFields.Columns.Add("Cover", typeof(string));

            _ParameterFields.Rows.Add("@StartDate", start.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("@EndDate", end.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("PeriodCover", _periodCover);
            _ParameterFields.Rows.Add("CompanyName", CompanyName);

            _Report.ParameterFields = _ParameterFields;
            return _Report;
        }


        public DateTime GetServerDate()
        {
            return _repo.RefServerDateRepository.GetServerDate_Today();
        }

        public void InsertTrialBalance(DateTime _StartDate, DateTime _EndDate)
        {
            _repo.TblGeneralLedgerRepository.GetTrialBalance_QueryOnly(_StartDate,_EndDate);
        }


        public IList<TblTrialBalance> GetTB()
        {
            return _repo.TblTrialBalanceRepository.GetTB();
        }

        public IList<RefBalanceSheetHdr> GetBSHdr()
        {
            return _repo.RefBalanceSheetHdrRepository.GetBSHdr();
        }

        public IList<RefBalanceSheetDtl> GetBSDtlByBSHdr(int BSHdr_Idx)
        {
            return _repo.RefBalanceSheetDtlRepository.GetBSDtlByBSHdr(BSHdr_Idx);
        }

        public string GetAccountDescByAccountCode(string AccountCode)
        {
           return  _repo.TblCOARepository.GetAccountDescByAccCode(AccountCode);
        }

        public List<int> BS_GetDistinctGroupCodeByIdx(int Idx)
        {
            return _repo.RefBalanceSheetDtlRepository.GetDistinctGroupCodeByIdx(Idx);
        }

        public string GetGroupDescByGroupCode(int DistinctGroupCode)
        {
            return _repo.RefGroupCodeRepository.GetGroupDescByGroupCode(DistinctGroupCode);
        }

        public IList<RefIncomeStatementHdr> GetISHdr()
        {
            return _repo.RefIncomeStatementHdrRepository.GeIBSHdr_List();
        }

        public IList<RefIncomeStatementDtl> GetISDtlByBSHdr(int idx)
        {
            return _repo.RefIncomeStatementDtlRepository.GetISDtlByISHdrIdx(idx);
        }

        public List<int> IS_GetDistinctGroupCodeByIdx(int Idx)
        {
            return _repo.RefIncomeStatementDtlRepository.GetDistinctGroupCodeByIdx(Idx);
        }

        public List<string> GetFPHiddentDeductionByIdx(int Idx)
        {
            return _repo.RefBalanceSheetDtlRepository.GetFPHiddentDeductionByIdx(Idx);
        }

        public IList<RefAccountingBooks> GetAcctBooksList()
        {
            return _repo.RefAccountingBooksRepository.GetAcctBooksList();
        }

        public IList<RefaccountingDate> GetAcctDateList()
        {
            return _repo.RefaccountingDateRepository.GetAcctDateList();
        }

        public IList<RefAccountingRptOutput> GetReportOutput()
        {
            return _repo.RefAccountingRptOutputRepository.getRefReportOutput();
        }

        public IList<RefAccountingRptType> GetAcctRptList()
        {
            return _repo.RefAccountingRptTypeRepository.GetAcctRptList();
        }

        public DateTime GetRptDateByTrxName(string Query)
        {
            return _repo.RefaccountingDateRepository.GetDateByQuery(Query);
        }

        public List<qryPurchaseJournalPerTrx> GetPJPerTrx(qryRptManagerCriteria qryRptManagerCriteria)
        {
            return _repo.TblInvoiceHdrRepository.GetPJPerTrx(qryRptManagerCriteria);
        }

        public IList<qryISBranch> GetISBranchesList()
        {
            return _repo.TblChartOfAccountsDepartmentRepository.GetISBranchesList();
        }

        public IList<qryISBranch_Division> GetISDivList()
        {
            return _repo.TblChartOfAccountsDepartmentRepository.GetISDIVList();
        }

        public IList<qryISBranch_Territory> GetISTerritoryList()
        {
            return _repo.TblChartOfAccountsDepartmentRepository.GetISTerList();
        }

        public bool CanSelectBranch(List<qryISBranch> SelectedBranchList)
        {
            GLRules _GLRules = new GLRules();
            GLParams _GLParams = new GLParams();

            _GLParams.CanSelect = true;

            if (SelectedBranchList.Count <= 0)
            {
                _GLParams.CanSelect = false;
            }

            return _GLRules.CanSelect(_GLParams);
        }

        public IList<RefRptISBranchHdr> GetISBranchHDRList()
        {
            return _repo.RefRptISBranchHdrRepository.GetISBranchHDRList();
        }

        public IList<RefRptISBranchDtl> GetISBranchDTLList()
        {
            return _repo.RefrptISBranchDtlRepository.GetISBranchDTLList();
        }

        public void CreateISBranchTB(DateTime StartDate, DateTime EndDate, string BranchAcctCode)
        {
            _repo.TblGeneralLedgerRepository.RunTBSP(StartDate,EndDate,BranchAcctCode);
        }

        public decimal GetAmountByAccountCode(string AccountCode, string Year)
        {
            decimal _ReturnAmt = 0.00m;
            decimal _CombiAcctTotal = 0.00m;

            List<string> _CombiAcct = new List<string>();
            _CombiAcct = _repo.RefISCombiAcctRepository.GetISCombiAcctListByMainAcct(AccountCode);

            if (_CombiAcct.Count > 0)
            {
                for (int i = 0; i < _CombiAcct.Count; i++)
                {
                    _CombiAcctTotal += _repo.TblTrialBalance_ISBranchRepository.GetAmountByAccountCode(_CombiAcct[i], Year);
                }
                _ReturnAmt += _CombiAcctTotal;
            }

             _ReturnAmt += _repo.TblTrialBalance_ISBranchRepository.GetAmountByAccountCode(AccountCode, Year);

            if (_ReturnAmt < 0)
            {
                _ReturnAmt = _ReturnAmt * -1;
            }
            return _ReturnAmt; 
        }

        public int GetISBranchHdrRowLoc(string _CurrentAccount)
        {
            return _repo.RefRptISBranchHdrRepository.GetISBranchHdrRowLoc(_CurrentAccount);
        }

        public decimal GetEVAT()
        {
            return _repo.TblTrialBalance_ISBranchRepository.GetEVAT();
        }

        public IList<qryCommercialLoans> getCommercialLoans(DateTime StartDate, DateTime EndDate)
        {
            return _repo.TblGeneralLedgerRepository.getCommercialLoans(StartDate, EndDate);
        }

        public Report GeneratePJRpt(DateTime Start, DateTime End, String CompanyName, String Address, String TIN, String Software, String CertNo)
        {
            Report _Report = new Report();
            _Report.WindowName = "General Journal";
            _Report.ReportName = "rptPurchaseJournal.rpt";

            DataTable _ParameterFields = new DataTable();
            _ParameterFields.Columns.Add("Start", typeof(string));
            _ParameterFields.Columns.Add("End", typeof(string));
            _ParameterFields.Columns.Add("CompanyName", typeof(string));
            _ParameterFields.Columns.Add("CompanyAddress", typeof(string));
            _ParameterFields.Columns.Add("CompanyTIN", typeof(string));
            _ParameterFields.Columns.Add("AppSoftware", typeof(string));
            _ParameterFields.Columns.Add("CompanyCertNo", typeof(string));

            _ParameterFields.Rows.Add("@StartDate", Start.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("@EndDate", End.ToString("MM/dd/yyyy"));
            _ParameterFields.Rows.Add("CompanyName", CompanyName);
            _ParameterFields.Rows.Add("CompanyAddress", Address);
            _ParameterFields.Rows.Add("CompanyTIN", TIN);
            _ParameterFields.Rows.Add("AppSoftware", Software);
            _ParameterFields.Rows.Add("CompanyCertNo", CertNo);

            _Report.ParameterFields = _ParameterFields;
            return _Report;
        }
    }
}
