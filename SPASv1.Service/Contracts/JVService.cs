using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Service.Rules;
using SPASv1.Domain.Parameter;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using System.Data;
using System.IO;
using SPASv1.Domain.LookUps;

namespace SPASv1.Service.Contracts
{
    public class JVService
    {
        private RepositoryUnit _repo;
        private JVRules _rules;
        private JVParams _params;
        private TblJournalVoucher _TblJournalVoucher;
        private TblHistory _TblHistory;

        public JVService()
        {
            _repo = new RepositoryUnit();
            _rules = new JVRules();
            _params = new JVParams();
        }

        public IList<qryUserFilter> getJVUsers()
        {
            return _repo.TblJournalVoucherRepository.GetJVUsers();
        }

        public IList<qryAccountCodes> getAccountCodes()
        {
            return _repo.RefBranchRepository.GetAccountCodes();
        }

        public IList<RefJVSubClass> getJVSubClass()
        {
            return _repo.RefJVSubClassRepository.getJVSubClass();
        }

        public IList<TblChartOfAccounts> getChartOfAccounts()
        {
            return _repo.TblCOARepository.ReadChartOfAccounts().OrderBy(a => a.AccountDesc).ToList();
        }

        public IList<String> getRefTrxMonth()
        {
            return _repo.TblEntryRepository.GetPostedEntry().Select(a => a.TransactionDate.ToString("MMMyy").ToUpper()).Distinct().ToList();
        }

        public IList<vw_JournalVoucher> getJVForPosting(DateTime DateFrom, DateTime DateTo, String SubClass, String Status)
        {
            return _repo.VwJournalVoucherRepository.GetJVList(DateFrom, DateTo, SubClass, Status).ToList();
        }

        //public IList<vw_JournalVoucher> getJVRange(DateTime From, DateTime To)
        //{
        //    return _repo.VwJournalVoucherRepository.GetJVList(From, To);
        //}

        public IList<TblJournalVoucher> getJV()
        {
            return _repo.TblJournalVoucherRepository.GetJV();
        }

        public TblJournalVoucher LoadJV(Object PrimaryKey)
        {
            return _repo.TblJournalVoucherRepository.Read(PrimaryKey);
        }

        public TblJournalVoucher CreateNewJV(TblJournalVoucher entity)
        {
            entity.AuditDate = _repo.RefServerDateRepository.GetServerDate_Today();
            entity.EditDate = _repo.RefServerDateRepository.GetServerDate_Today();

            _TblJournalVoucher = new TblJournalVoucher();
            _TblJournalVoucher = _repo.TblJournalVoucherRepository.CreateNewJV(entity);

            _TblHistory = new TblHistory()
            {
                ReferenceNo = _TblJournalVoucher.JVNo,
                ReferenceType = "JV",
                Status = "CREATED",
                Sort = 1,
                AuditUser = _TblJournalVoucher.AuditUser,
                AuditDate = _repo.RefServerDateRepository.GetServerDate_Today()
            };

            _repo.TblHistoryRepository.Create(_TblHistory);

            return _TblJournalVoucher;
        }

        public TblJVReversal LoadJVReversal(Object PrimaryKey)
        {
            return _repo.TblJVReversalRepository.Read(PrimaryKey);
        }

        public void SetScheduleReversal(TblJVReversal entity)
        {
            _repo.TblJVReversalRepository.Create(entity);
        }

        public void UpdateScheduleReversal(TblJVReversal entity)
        {
            _repo.TblJVReversalRepository.Update(entity);
        }

        public void CheckReversalSchedule(String JVNo)
        {
            _repo.TblJVReversalRepository.CreateReversalEntry(JVNo);
        }

        public IList<TblEntry> getTblEntry(String Reference)
        {
            return _repo.TblEntryRepository.GetEntry(Reference);
        }

        public void InsertEntry(TblEntry entity)
        {
            _repo.TblEntryRepository.Create(entity);
        }

        public void UpdateJV(TblJournalVoucher entity)
        {
            entity.EditDate = _repo.RefServerDateRepository.GetServerDate_Today();

            _repo.TblJournalVoucherRepository.Update(entity);
            _repo.TblEntryRepository.Delete(entity.JVNo);

            _TblHistory = new TblHistory()
            {
                ReferenceNo = entity.JVNo,
                ReferenceType = "JV",
                Status = "EDITED",
                Sort = 2,
                AuditUser = entity.EditUser,
                AuditDate = _repo.RefServerDateRepository.GetServerDate_Today()
            };

            _repo.TblHistoryRepository.Create(_TblHistory);
        }

        public void PostJV(TblJournalVoucher entity)
        {
            entity.Status = "POSTED";
            entity.EditDate = _repo.RefServerDateRepository.GetServerDate_Today();

            _repo.TblJournalVoucherRepository.UpdateJVStatus(entity);

            _TblHistory = new TblHistory()
            {
                ReferenceNo = entity.JVNo,
                ReferenceType = "JV",
                Status = "POSTED",
                Sort = 3,
                AuditUser = entity.EditUser,
                AuditDate = _repo.RefServerDateRepository.GetServerDate_Today()
            };

            _repo.TblHistoryRepository.Create(_TblHistory);
            _repo.TblGeneralLedgerRepository.PostEntry(entity.JVNo, "JV", entity.EditUser);
        }

        public void VoidJV(TblJournalVoucher entity)
        {
            if (entity.Status.ToUpper() == "POSTED")
            {
                _repo.TblGeneralLedgerRepository.VoidPosted(entity.JVNo, "JV", entity.EditUser);
            }

            entity.Status = "VOID";
            entity.EditDate = _repo.RefServerDateRepository.GetServerDate_Today();

            _repo.TblJournalVoucherRepository.UpdateJVStatus(entity);

            _TblHistory = new TblHistory()
            {
                ReferenceNo = entity.JVNo,
                ReferenceType = "JV",
                Status = "VOID",
                Sort = 4,
                AuditUser = entity.EditUser,
                AuditDate = _repo.RefServerDateRepository.GetServerDate_Today()
            };

            _repo.TblHistoryRepository.Create(_TblHistory);
        }

        public IList<TblEntry> UploadExcelFile(String SourceFile)
        {
            return (from a in _repo.TblEntryRepository.ImportEntry(SourceFile)
                    join b in this.getChartOfAccounts()
                       on a.AccountCode equals b.AccountCode
                    join c in this.getAccountCodes()
                       on a.BranchCode equals c.DeptCode
                    select new TblEntry()
                    {
                        AccountCode = a.AccountCode,
                        AccountDesc = b.AccountDesc,
                        TerritoryCode = c.TerritoryAcc,
                        RegionCode = c.DivisionAcc,
                        BranchCode = c.DeptCode,
                        Debit = a.Debit,
                        Credit = a.Credit,
                        Note = a.Note
                    }).ToList();

           // var _ListFromExcel = (from a in _repo.TblEntryRepository.ImportEntry(SourceFile)
           //                       join b in this.getChartOfAccounts()
           //                          on a.AccountCode equals b.AccountCode
           //                       join c in this.getAccountCodes()
           //                           on a.BranchCode equals c.DeptCode
           //                   select new
           //                   {
           //                       AccountCode = a.AccountCode,
           //                       AccountDesc = b.AccountDesc,
           //                       TerritoryCode = c.TerritoryAcc,
           //                       RegionCode = c.DivisionAcc,
           //                       BranchCode = c.DeptCode,
           //                       Debit = a.Debit,
           //                       Credit = a.Credit,
           //                       Note = a.Note
           //                   }).ToList();

           //return _ListFromExcel.Select(x => new TblEntry()
           // {
           //     AccountCode = x.AccountCode,
           //     AccountDesc = x.AccountDesc,
           //     TerritoryCode = x.TerritoryCode,
           //     RegionCode = x.RegionCode,
           //     BranchCode = x.BranchCode,
           //     Debit = x.Debit,
           //     Credit = x.Credit,
           //     Note = x.Note
           // }).ToList();
        }

        public IList<vw_JournalVoucher> getJVHistoryRange(DateTime From, DateTime To, String SubClass, String Author)
        {
            return _repo.VwJournalVoucherRepository.GetJVForHistory(From, To, SubClass, Author);
        }

        public IList<vw_JVHistory> getSelectedJVHistory(String JVNo)
        {
            return _repo.TblHistoryRepository.GetJVHistory(JVNo);
        }

        public String getEmployeeDtl(String EmpCode)
        {
            return _repo.TblEmployeeRepository.GetNameByEmpCode(EmpCode);
        }

        #region Rules

        public Boolean CanViewJV(String PrimaryKey)
        {
            _params = new JVParams();
            _params.PrimaryJVNo = PrimaryKey;

            return _rules.CanRead(_params);
        }

        public Boolean CanCreateJV(TblJournalVoucher entity, DataTable entityDtl)
        {
            _params = new JVParams();
            _params.TblJournalVoucher = entity;
            _params.DtTblJournalVoucherDetails = entityDtl;
            _params.ListBranchAcc = this.getAccountCodes();
            _params.ListCOA = this.getChartOfAccounts();

            return _rules.CanCreate(_params);
        }

        public Boolean CanUpdateJV(TblJournalVoucher entity, DataTable entityDtl)
        {
            _params = new JVParams();
            _params.TblJournalVoucher = entity;
            _params.DtTblJournalVoucherDetails = entityDtl;
            _params.ListBranchAcc = this.getAccountCodes();
            _params.ListCOA = this.getChartOfAccounts();

            return _rules.CanCreate(_params);
        }

        public Boolean CanEditJV(TblJournalVoucher entity, TblUser TblUser)
        {
            _params = new JVParams();
            _params.TblUser = TblUser;
            _params.TblJournalVoucher = entity;
            _params.ListAsignatory = _repo.TblAsignatoryRepository.GetAsignatory(TblUser.EmpID);

            return _rules.CanUpdate(_params);
        }

        public Boolean CanDeleteJV(TblJournalVoucher entity, TblUser TblUser, String CompanyCode)
        {
            _params = new JVParams();
            _params.TblUser = TblUser;
            _params.TblJournalVoucher = this.LoadJV(entity.JVNo);
            _params.ListAsignatory = _repo.TblAsignatoryRepository.GetAsignatory(TblUser.EmpID);
            _params.CanVoid = _repo.TblUserAccessRepository.CheckVoidingAccessBy_Module_EmpCode("JV", TblUser.EmpCode, CompanyCode);
            _params.AuditUserCanVoid = _repo.TblUserAccessRepository.CheckVoidingAccessBy_Module_EmpCode("JV", entity.AuditUser, CompanyCode);
                

            return _rules.CanDelete(_params);
        }

        public Boolean CanPostJV(TblJournalVoucher entity, TblUser TblUser, String CompanyCode)
        {
            _params = new JVParams();
            _params.TblUser = TblUser;
            _params.TblJournalVoucher = this.LoadJV(entity.JVNo);
            _params.ListEntry = this.getTblEntry(entity.JVNo);
            _params.ListAsignatory = _repo.TblAsignatoryRepository.GetAsignatory(TblUser.EmpID);
            _params.CanPost = _repo.TblUserAccessRepository.CheckPostingAccessBy_Module_EmpCode("JV", TblUser.EmpCode, CompanyCode);
            _params.AuditUserCanPost = _repo.TblUserAccessRepository.CheckPostingAccessBy_Module_EmpCode("JV", entity.AuditUser, CompanyCode);

            return _rules.CanPost(_params);
        }

        public Boolean CanUploadExcel(String SourceFile)
        {
            _params = new JVParams();
            _params.ListEntry = _repo.TblEntryRepository.ImportEntry(SourceFile);
            _params.ListBranchAcc = this.getAccountCodes();
            _params.ListCOA = this.getChartOfAccounts();

            return _rules.CanUploadExcel(_params);
        }

        public Boolean CanAddReversal(String JVNo)
        {
            _params = new JVParams();
            _params.TblJournalVoucher = this.LoadJV(JVNo);
            _params.TblJVReversal = this.LoadJVReversal(JVNo);
            _params.isReverseEntry = _repo.TblJVReversalRepository.isReverseEntry(JVNo);

            return _rules.CanAddReversal(_params); ;
        }

        #endregion
    }
}
