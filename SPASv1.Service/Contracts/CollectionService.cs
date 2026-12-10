using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Views;
using SPASv1.Domain.Models;
using SPASv1.Service.Rules;
using SPASv1.Domain.Parameter;
using System.Data;
using System.IO;

namespace SPASv1.Service.Contracts
{
    public class CollectionService
    {
        private RepositoryUnit _repo;
        private CollectionRules _rules;
        private CollectionParams _params;
        private TblCollectionHdr _TblCollectionHdr;
        private TblHistory _TblHistory;

        public CollectionService()
        {
            _repo = new RepositoryUnit();
            _rules = new CollectionRules();
        }

        public IList<qryAccountCodes> getAccountCodes()
        {
            //qryAccountCodes _empty = new qryAccountCodes()
            //{
            //    DeptAcc = "",
            //    DeptCode = "",
            //    DeptDesc = "",
            //    DivisionAcc = "",
            //    DivisionCode = "",
            //    DivisionDesc = "",
            //    TerritoryAcc = "",
            //    TerritoryCode = "",
            //    TerritoryDesc = ""
            //};

            var _AccountCodes = _repo.RefBranchRepository.GetAccountCodes();
            //_AccountCodes.Add(_empty);

            return _AccountCodes;
        }

        public IList<TblChartOfAccounts> getChartOfAccounts()
        {
            return _repo.TblCOARepository.ReadChartOfAccounts().OrderBy(a => a.AccountDesc).ToList();
        }

        public IList<TblCollectionDtl> UploadExcelFile(String SourceFile)
        {
            IList<TblCollectionDtl> _ListFromExcel = (from a in _repo.TblCollectionDtlRepository.ImportEntry(SourceFile)
                                                      join b in this.getChartOfAccounts()
                                                         on a.AccountCode equals b.AccountCode
                                                      join c in this.getAccountCodes()
                                                          on a.BranchCode equals c.DeptCode
                                                      select new TblCollectionDtl
                                                      {
                                                          TrxDate = a.TrxDate,
                                                          Remarks = a.Remarks,
                                                          AccountCode = a.AccountCode,
                                                          AccountDesc = b.AccountDesc,
                                                          BranchCode = c.DeptAcc,//a.BranchCode,
                                                          TerritoryCode = c.TerritoryAcc, //a.TerritoryCode,
                                                          DivisionCode = c.DivisionAcc, //a.DivisionCode,
                                                          Debit = a.Debit,
                                                          Credit = a.Credit,
                                                          Note = a.Note
                                                      }).ToList();

            //IList<TblCollectionDtl> _ListFromExcel = (from a in _repo.TblCollectionDtlRepository.ImportEntry(SourceFile)
            //                                          join c in this.getAccountCodes()
            //                                              on a.BranchCode equals c.DeptCode
            //                                          select new TblCollectionDtl
            //                                          {
            //                                              TrxDate = a.TrxDate,
            //                                              Remarks = a.Remarks,
            //                                              AccountCode = a.AccountCode,
            //                                              AccountDesc = a.AccountCode,
            //                                              BranchCode = c.DeptAcc,//a.BranchCode,
            //                                              TerritoryCode = c.TerritoryAcc, //a.TerritoryCode,
            //                                              DivisionCode = c.DivisionAcc, //a.DivisionCode,
            //                                              Debit = a.Debit,
            //                                              Credit = a.Credit
            //                                          }).ToList();

            //decimal _sumd = _ListFromExcel.Sum(a => a.Debit);
            //decimal _sumc = _ListFromExcel.Sum(a => a.Credit);

            return _ListFromExcel;
        }

        public TblCollectionHdr CreateNewCollection(TblCollectionHdr entity)
        {
            _TblCollectionHdr = new TblCollectionHdr();
            _TblCollectionHdr = _repo.TblCollectionHdrRepository.NewCollectionHdr(entity);

            _TblHistory = new TblHistory()
            {
                ReferenceNo = _TblCollectionHdr.RefNo,
                ReferenceType = "COL",
                Status = "CREATED",
                Sort = 1,
                AuditUser = _TblCollectionHdr.AuditUser
            };

            _repo.TblHistoryRepository.Create(_TblHistory);

            return _TblCollectionHdr;
        }

        public void UpdateCollection(TblCollectionHdr entity)
        {
            _repo.TblCollectionHdrRepository.Update(entity);
            _repo.TblCollectionDtlRepository.Delete(entity.RefNo);

            _TblHistory = new TblHistory()
            {
                ReferenceNo = entity.RefNo,
                ReferenceType = "COL",
                Status = "EDITED",
                Sort = 2,
                AuditUser = entity.EditUser
            };

            _repo.TblHistoryRepository.Create(_TblHistory);
        }

        public void SaveCollectionDtl(TblCollectionDtl entity)
        {
            _repo.TblCollectionDtlRepository.Create(entity);
        }

        public TblCollectionHdr ViewCollectionHdr(String RefNo)
        {
            return _repo.TblCollectionHdrRepository.Read(RefNo);
        }

        public IList<TblCollectionDtl> ViewCollectionDtl(String RefNo)
        {
            return _repo.TblCollectionDtlRepository.GetCollectionDtl(RefNo);
        }

        public IList<qryCollectionView> getCollection()
        {
            return _repo.TblCollectionHdrRepository.GetCollection();
        }

        public void UpdateCollectionStatus(TblCollectionHdr entity)
        {
            _repo.TblCollectionHdrRepository.UpdateStatus(entity);
        }

        public void PostBatchToGL(TblCollectionHdr entity)
        {
            //_repo.TblGeneralLedgerRepository.PostCollection(entity.RefNo, entity.EditUser);
            _repo.TblGeneralLedgerRepository.PostEntry(entity.RefNo, "COL", entity.EditUser);

            _TblHistory = new TblHistory()
            {
                ReferenceNo = entity.RefNo,
                ReferenceType = "COL",
                Status = "POSTED",
                Sort = 3,
                AuditUser = entity.EditUser
            };

            _repo.TblHistoryRepository.Create(_TblHistory);
        }

        public void VoidPostedCollection(TblCollectionHdr entity)
        {
            if(entity.Status == "POSTED")
            {
                _repo.TblGeneralLedgerRepository.VoidPosted(entity.RefNo, "COL", entity.EditUser);
            }

            entity.Status = "VOID";
            _repo.TblCollectionHdrRepository.UpdateStatus(entity);

            _TblHistory = new TblHistory()
            {
                ReferenceNo = entity.RefNo,
                ReferenceType = "COL",
                Status = "VOID",
                Sort = 4,
                AuditUser = entity.EditUser
            };

            _repo.TblHistoryRepository.Create(_TblHistory);
            //_repo.TblCollectionDtlRepository.VoidPostedCollection(Reference, AuditUser);
        }

        #region Rules

        public Boolean CanRead(String RefNo)
        {
            _params = new CollectionParams();
            _params.TblCollectionHdr = _repo.TblCollectionHdrRepository.Read(RefNo);
            _params.ListTblCollectionDtl = this.ViewCollectionDtl(RefNo);

            return _rules.CanRead(_params);
        }

        public Boolean CanSave(TblCollectionHdr entity, DataTable DtSource, DateTime TrxDate)
        {
            _params = new CollectionParams();
            _params.TblCollectionHdr = entity;
            _params.DtCollectionDtl = DtSource;
            _params.ListBrancAcc = this.getAccountCodes();
            _params.TrxDate = TrxDate;

            return _rules.CanCreate(_params);
        }

        public Boolean CanEdit(String RefNo, TblUser User)
        {
            _params = new CollectionParams();
            _params.TblUser = User;
            _params.TblCollectionHdr = _repo.TblCollectionHdrRepository.Read(RefNo);

            return _rules.CanUpdate(_params);
        }

        public Boolean CanVoid(String RefNo, TblUser User, String CompanyCode)
        {
            _params = new CollectionParams();
            _params.TblUser = User;
            _params.TblCollectionHdr = _repo.TblCollectionHdrRepository.Read(RefNo);
            _params.ListAsignatory = _repo.TblAsignatoryRepository.GetAsignatory(User.EmpID);
            _params.CanVoid = _repo.TblUserAccessRepository.CheckVoidingAccessBy_Module_EmpCode("COLLECTION", User.EmpCode, CompanyCode);
            _params.AuditUserCanVoid = _repo.TblUserAccessRepository.CheckVoidingAccessBy_Module_EmpCode("COLLECTION", _params.TblCollectionHdr.AuditUser, CompanyCode);

            return _rules.CanDelete(_params);
        }

        public Boolean CanPost(String RefNo, TblUser User, String CompanyCode)
        {
            _params = new CollectionParams();
            _params.TblUser = User;
            _params.TblCollectionHdr = _repo.TblCollectionHdrRepository.Read(RefNo);
            _params.ListAsignatory = _repo.TblAsignatoryRepository.GetAsignatory(User.EmpID);
            _params.CanPost = _repo.TblUserAccessRepository.CheckPostingAccessBy_Module_EmpCode("COLLECTION", User.EmpCode, CompanyCode);
            _params.AuditUserCanPost = _repo.TblUserAccessRepository.CheckPostingAccessBy_Module_EmpCode("COLLECTION", _params.TblCollectionHdr.AuditUser, CompanyCode);

            return _rules.CanPost(_params);
        }

        public Boolean CanUploadExcel(String SourceFile, int TrxWeek)
        {
            _params = new CollectionParams();
            _params.ListCOA = this.getChartOfAccounts();
            _params.ListBrancAcc = this.getAccountCodes();
            _params.ListTblCollectionDtl = _repo.TblCollectionDtlRepository.ImportEntry(SourceFile);
            _params.TrxWeek = TrxWeek;
            _params.ListFilename = _repo.TblCollectionHdrRepository.GetFilename(Path.GetFileNameWithoutExtension(SourceFile));

            return _rules.CanUploadExcel(_params);
        }

        #endregion
    }
}
