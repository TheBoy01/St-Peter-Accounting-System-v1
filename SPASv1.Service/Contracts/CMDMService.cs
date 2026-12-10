using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using SPASv1.Service.Rules;
using SPASv1.Domain.Parameter;
using System.Data;
using System.IO;
using SPASv1.Domain.LookUps;
using SPASv1.Presentation.Interfaces;

namespace SPASv1.Service.Contracts
{
    public class CMDMService
    {
        private RepositoryUnit _repo;
        private CMDMRules _rules;
        private CMDMParams _params;
        private TblCMDM _TblCMDM;
        private TblHistory _TblHistory;

        public CMDMService()
        {
            _repo = new RepositoryUnit();
            _rules = new CMDMRules();
            _params = new CMDMParams();
        }

        public IList<qryUserFilter> getCMDMUsers()
        {
            return _repo.TblCMDMRepository.GetCMDMUsers();
        }

        public IList<TblEmployee> getEmployee()
        {
            return _repo.TblEmployeeRepository.GetEmployee();
        }

        public IList<TblCustomer> getCustomer()
        {
            return _repo.TblCustomer.GetActiveCustomer();
        }

        public IList<qryCustomerLookUp> getCustomerLookUp()
        {
            return (from a in _repo.TblCustomer.GetActiveCustomer()
                    select new qryCustomerLookUp
                    {
                        CustomerID = a.CustomerID,
                        FullName = a.Lastname + ", " + a.Firstname + " " + a.Middlename,
                        BranchCode = a.BranchCode
                    }).ToList();
        }

        public IList<String> getTagType()
        {
            return _repo.RefCMDMTypeRepository.getTagType();
        }

        public IList<String> getBatch(String TagType)
        {
            return _repo.RefCMDMTypeRepository.getBatchID(TagType);
        }

        public IList<RefCMDMType> getCMDMType()
        {
            return _repo.RefCMDMTypeRepository.getCMDMType();
        }

        public IList<RefCMDMAdvancesType> getAdvancesType()
        {
            return _repo.RefCMDMAdvancesTypeRepository.getAdvancesType();
        }

        public IList<RefCMDMSettlement> getSettlementOptions()
        {
            return _repo.RefCMDMSettlementRepository.getSettlementOptions();
        }

        public IList<qryDepositoryBank> getDepositoryBank()
        {
            return _repo.RefBankAccountRepository.getDepositoryBank();
        }

        public IList<TblChartOfAccounts> getChartOfAccounts()
        {
            return _repo.TblCOARepository.ReadChartOfAccounts().OrderBy(a => a.AccountDesc).ToList();
        }

        public IList<qryMatch> getMatchSource()
        {
            return _repo.TblEntryRepository.GetRefMatch();
        }

        public IList<TblCMDM> getAllCMDM()
        {
            return _repo.TblCMDMRepository.GetAllCMDM();
        }

        public IList<RefBranch> getBranch()
        {
            return _repo.RefBranchRepository.GetBranch();
        }

        public IList<qryAccountCodes> getAccountCodes()
        {
            return _repo.RefBranchRepository.GetAccountCodes();
        }

        public IList<TblEntry> getTblEntry(String Reference)
        {
            return _repo.TblEntryRepository.GetEntry(Reference);
        }

        public TblCMDM getTblCMDM(Object PrimaryKey)
        {
            return _repo.TblCMDMRepository.Read(PrimaryKey);
        }

        public IList<TblAttachment> getAttachment(String Reference)
        {
            return _repo.TblAttachmentRepository.GetAttachments().Where(a => a.Reference == Reference).ToList();
        }

        public IList<qryDefaultCMDM> CreateDefaultEntry_CMDM(String CMDMType, Decimal Amount, Decimal HF, String BankAccount, String BranchCode)
        {
            return _repo.TblDefaultEntryRepository.CreateDefaultEntry_CMDM(CMDMType, Amount, HF, BankAccount, BranchCode);
        }

        public TblCMDM CreateNewCMDM(TblCMDM entity)
        {
            entity.AuditDate = _repo.RefServerDateRepository.GetServerDate_Today();
            entity.EditDate = _repo.RefServerDateRepository.GetServerDate_Today();

            _TblCMDM = new TblCMDM();
            _TblCMDM = _repo.TblCMDMRepository.CreateNewCMDM(entity);

            _TblHistory = new TblHistory()
            {
                ReferenceNo = _TblCMDM.CMDMNo,
                ReferenceType = _TblCMDM.CMDMType,
                Status = "CREATED",
                Sort = 1,
                AuditUser = _TblCMDM.AuditUser,
                AuditDate = _repo.RefServerDateRepository.GetServerDate_Today()
            };

            _repo.TblHistoryRepository.Create(_TblHistory);

            return _TblCMDM;
        }

        public void SaveDefaultEntry(TblCMDM entity)
        {
            _repo.TblEntryRepository.InsertDefaultEntry(entity);
        }

        public void SaveCMDMEntry(TblEntry entity)
        {
            _repo.TblEntryRepository.Create(entity);
        }

        public void UpdateCMDM(TblCMDM entity)
        {
            entity.EditDate = _repo.RefServerDateRepository.GetServerDate_Today();

            _repo.TblCMDMRepository.Update(entity);

            _TblHistory = new TblHistory()
            {
                ReferenceNo = entity.CMDMNo,
                ReferenceType = entity.CMDMType,
                Status = "EDITED",
                Sort = 2,
                AuditUser = entity.EditUser,
                AuditDate = _repo.RefServerDateRepository.GetServerDate_Today()
            };

            _repo.TblHistoryRepository.Create(_TblHistory);
            _repo.TblEntryRepository.Delete(entity.CMDMNo);
        }

        public IList<vw_CMDM> getCMDMForPosting(DateTime From, DateTime To, String CMDMType, String Status)
        {
            return _repo.TblCMDMRepository.GetCMDMForPosting(From, To, CMDMType, Status);
        }

        public void PostToGL(TblCMDM entity)
        {
            entity.Status = "POSTED";
            entity.EditDate = _repo.RefServerDateRepository.GetServerDate_Today();

            _repo.TblCMDMRepository.UpdateCMDMStatus(entity);

            _TblHistory = new TblHistory()
            {
                ReferenceNo = entity.CMDMNo,
                ReferenceType = entity.CMDMType,
                Status = "POSTED",
                Sort = 3,
                AuditUser = entity.EditUser,
                AuditDate = _repo.RefServerDateRepository.GetServerDate_Today()
            };

            _repo.TblHistoryRepository.Create(_TblHistory);
            _repo.TblGeneralLedgerRepository.PostEntry(entity.CMDMNo, entity.CMDMType, entity.EditUser);
        }

        public void VoidCMDM(TblCMDM entity)
        {
            if (entity.Status.ToUpper() == "POSTED")
            {
                _repo.TblGeneralLedgerRepository.VoidPosted(entity.CMDMNo, entity.CMDMType, entity.EditUser);
            }

            entity.Status = "VOID";
            entity.EditDate = _repo.RefServerDateRepository.GetServerDate_Today();

            _repo.TblCMDMRepository.UpdateCMDMStatus(entity);

            _TblHistory = new TblHistory()
            {
                ReferenceNo = entity.CMDMNo,
                ReferenceType = entity.CMDMType,
                Status = "VOID",
                Sort = 4,
                AuditUser = entity.EditUser,
                AuditDate = _repo.RefServerDateRepository.GetServerDate_Today()
            };

            _repo.TblHistoryRepository.Create(_TblHistory);
        }

        public IList<TblCMDM> getSOAperRef(String Reference)
        {
            return _repo.TblCMDMRepository.GetSOAperRef(Reference);
        }

        public Report PrintSOACrystal(String Reference, String PreparedBy, String EmpID)
        {
            String _empName = this.getCustomer().Where(a => a.CustomerID == EmpID).Select(a => a.Lastname + ", " + a.Firstname + " " + a.Middlename.Substring(0, 1) + ".").FirstOrDefault();
            String _Branch = this.getCustomer().Where(a => a.CustomerID == EmpID).Select(a => a.BranchCode).FirstOrDefault();
            String _BranchDesc = this.getBranch().Where(a => a.BranchCode == _Branch).Select(a => a.Description).FirstOrDefault();

            Report _Report = new Report();
            _Report.WindowName = "SOA Report";
            _Report.ReportName = "rptSOA.rpt";

            DataTable _ParameterFields = new DataTable();

            _ParameterFields.Columns.Add("ParameterName", typeof(string));
            _ParameterFields.Columns.Add("ParameterValue", typeof(string));
            _ParameterFields.Columns.Add("ParameterType", typeof(string));

            _ParameterFields.Rows.Add("@ReferenceNo", Reference, "string");
            _ParameterFields.Rows.Add("BranchDesc", _BranchDesc, "string");
            _ParameterFields.Rows.Add("P_EmpName", _empName, "string");
            _ParameterFields.Rows.Add("P_Username", PreparedBy, "string");

            _Report.ParameterFields = _ParameterFields;

            return _Report;
        }

        //public IList<TblCMDM> PrintSOA(String Reference, String PreparedBy, String EmpName)
        //{
        //    return _repo.TblCMDMRepository.ProduceSOA(Reference);
        //}

        public IList<TblCMDM> GetInquiry(TblCMDM entity, DateTime Start, DateTime End)
        {
            return _repo.TblCMDMRepository.GetInquiry(entity, Start, End);
        }

        public IList<qryUploadCMDM> UploadCMDM(String Filename)
        {
            IList<qryUploadCMDM> _ListUpload = (from a in _repo.TblEntryRepository.UploadCMDMTemplate(Filename)
                                                join b in this.getCustomer()
                                                    on a.CustomerId equals b.CustomerID
                                                join c in this.getBranch()
                                                    on b.BranchCode equals c.BranchCode
                                                select new qryUploadCMDM
                                                {
                                                    CMDMType = a.CMDMType,
                                                    TransactionDate = a.TransactionDate,
                                                    ReferenceNo = a.ReferenceNo,
                                                    CustomerId = b.CustomerID,
                                                    EmpName = b.Lastname + ", " + b.Firstname + " " + b.Middlename,
                                                    Remarks = a.Remarks,
                                                    BranchCode = c.BranchCode,
                                                    TerritoryCode = c.TerritoryCode,
                                                    RegionCode = c.RegionCode,
                                                    Amount = a.Amount,
                                                    HandlingFee = a.HandlingFee,
                                                    AdvancesType = a.AdvancesType,
                                                    Settlement = a.Settlement,
                                                    EntryCode = a.EntryCode
                                                }).ToList();

            return _ListUpload;
        }

        public IList<qryUploadCMDMEntry> getUploadEntry(String Filename, IList<qryUploadCMDM> ListHeader)
        {
            IList<qryUploadCMDMEntry> _ListEntry = (from a in ListHeader
                                                    join b in _repo.TblDefaultEntryRepository.getDefaultEntry()
                                                        on a.EntryCode equals b.DfltCode
                                                    join c in this.getAccountCodes()
                                                        on a.BranchCode equals c.DeptCode
                                                    select new qryUploadCMDMEntry
                                                    {
                                                        ReferenceNo = a.ReferenceNo,
                                                        AccountCode = b.AccCode,
                                                        BranchCode = c.DeptAcc,
                                                        Debit = b.DCMarker.ToUpper() == "D" ? a.Amount : 0,
                                                        Credit = b.DCMarker.ToUpper() == "C" ? a.HandlingFee <= 0 ? a.Amount : a.Amount - a.HandlingFee : b.DCMarker.ToUpper() == "HF" ? a.HandlingFee : 0
                                                    }).Where(x => x.Debit > 0 || x.Credit > 0).ToList();


            IList<qryUploadCMDMEntry> _ListEntryExcel = (from a in ListHeader
                                                         join b in _repo.TblEntryRepository.UploadCMDMEntry(Filename)
                                                             on a.ReferenceNo equals b.ReferenceNo
                                                         join c in this.getAccountCodes()
                                                             on a.BranchCode equals c.DeptCode
                                                         select new qryUploadCMDMEntry
                                                         {
                                                             ReferenceNo = a.ReferenceNo,
                                                             AccountCode = b.AccountCode,
                                                             BranchCode = c.DeptAcc,
                                                             Debit = b.Debit,
                                                             Credit = b.Credit
                                                         }).ToList();

            
            return _ListEntry = _ListEntry.Concat(_ListEntryExcel).ToList();
        }

        public IList<qryDefaultEntry> getLookUpEntry()
        {
            return _repo.TblDefaultEntryRepository.getLookUpEntry();
        }

        public IList<TblDefaultEntry> getSelectedDefaultEntry(String DfltCode)
        {
            return _repo.TblDefaultEntryRepository.getSelectedDefaultEntry(DfltCode);
        }

        public String GenerateDefaultEntryCode(String CMDMType)
        {
            return _repo.TblDefaultEntryRepository.GenerateEntryCode(CMDMType);
        }

        public void InsertDefaultEntry(TblDefaultEntry entity)
        {
            _repo.TblDefaultEntryRepository.Create(entity);
        }

        public void UpdateDefaultEntry(TblDefaultEntry entity)
        {
            _repo.TblDefaultEntryRepository.Update(entity);
        }

        public void RemoveHFDefaultEntry(String DfltCode)
        {
            _repo.TblDefaultEntryRepository.RemoveHandlingFee(DfltCode);
        }

        public void DeleteDefaultEntry(String DfltCode)
        {
            _repo.TblDefaultEntryRepository.Delete(DfltCode);
        }

        public IList<vw_CMDM> getViewCMDMHistory(DateTime From, DateTime To, String CMDMType, String AuditUser)
        {
            return _repo.TblCMDMRepository.GetListCMDM(From, To, CMDMType, AuditUser);
        }

        public IList<vw_CMDMHistory> getCMDMHistory(String CMDMNo)
        {
            return _repo.TblHistoryRepository.GetCMDMHistory(CMDMNo);
        }

        public IList<qryAdvancesReport> getAdvancesReport(DateTime From, DateTime To)
        {
            return _repo.TblCMDMRepository.GetAdvancesReport(From, To);
        }

        #region Rules

        public bool CanSaveUpload(DataTable dtUploadHeader, DataTable dtUploadEntry)
        {
            _params = new CMDMParams();
            _params.DtUploadHeader = dtUploadHeader;
            _params.DtUploadEntry = dtUploadEntry;
            _params.ListCustomer = this.getCustomer();
            _params.ListCOA = this.getChartOfAccounts();
            _params.ListBranchAcc = this.getAccountCodes();
            _params.ListAdvances = this.getAdvancesType();
            _params.ListSettlement = this.getSettlementOptions();

            return _rules.CanSaveUpload(_params);
        }

        public bool CanUploadExcel(String Filename)
        {
            _params = new CMDMParams();
            _params.ListUploadHeader = _repo.TblEntryRepository.UploadCMDMTemplate(Filename);
            _params.ListCustomer = this.getCustomer();
            _params.ListCOA = this.getChartOfAccounts();
            _params.ListBranchAcc = this.getAccountCodes();
            _params.ListAdvances = this.getAdvancesType();
            _params.ListSettlement = this.getSettlementOptions();

            return _rules.CanUpload(_params);
        }

        public bool CanCreateTblCMDM(TblCMDM entity, DataTable dtEntry)
        {
            _params = new CMDMParams();
            _params.TblCMDM = entity;
            _params.DtCMDMEntry = dtEntry;
            _params.ListCOA = this.getChartOfAccounts();
            _params.ListBranchAcc = this.getAccountCodes();

            return _rules.CanCreate(_params);
        }

        public bool CanUpdateTblCMDM(TblCMDM entity, TblUser TblUser)
        {
            _params = new CMDMParams();
            _params.TblUser = TblUser;
            _params.TblCMDM = entity;
            _params.ListAsignatory = _repo.TblAsignatoryRepository.GetAsignatory(TblUser.EmpID);

            return _rules.CanUpdate(_params);
        }

        public bool CanDeleteTblCMDM(object PrimaryKey, TblUser TblUser, String CompanyCode)
        {
            _params = new CMDMParams();
            _params.TblUser = TblUser;
            _params.TblCMDM = this.getTblCMDM(PrimaryKey);
            _params.ListAsignatory = _repo.TblAsignatoryRepository.GetAsignatory(TblUser.EmpID);
            _params.CanVoid = _repo.TblUserAccessRepository.CheckVoidingAccessBy_Module_EmpCode("CMDM", TblUser.EmpCode, CompanyCode);
            _params.AuditUserCanVoid = _repo.TblUserAccessRepository.CheckVoidingAccessBy_Module_EmpCode("CMDM", _params.TblUser.AuditUser, CompanyCode);

            return _rules.CanDelete(_params);
        }

        public bool CanPostTblCMDM(TblCMDM entity, TblUser TblUser, String CompanyCode)
        {
            _params = new CMDMParams();
            _params.TblUser = TblUser;
            _params.TblCMDM = this.getTblCMDM(entity.CMDMNo);
            _params.ListEntry = this.getTblEntry(entity.CMDMNo);
            _params.ListAsignatory = _repo.TblAsignatoryRepository.GetAsignatory(TblUser.EmpID);
            _params.CanPost = _repo.TblUserAccessRepository.CheckPostingAccessBy_Module_EmpCode("CMDM", TblUser.EmpCode, CompanyCode);
            _params.AuditUserCanPost = _repo.TblUserAccessRepository.CheckPostingAccessBy_Module_EmpCode("CMDM", _params.TblUser.AuditUser, CompanyCode);

            return _rules.CanPost(_params);
        }

        #endregion
    }
}
