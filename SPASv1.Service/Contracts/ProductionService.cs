using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Models;
using System.Data;
using SPASv1.Service.Utilities;
using SPASv1.Service.Rules;
using SPASv1.Domain.Parameter;
using SPASv1.Domain.Views;

namespace SPASv1.Service.Contracts
{
    public class ProductionService
    {
        private ARRules _rules;
        private ARParams _params;
        private RepositoryUnit _repo;
        private TblProductionBatch _TblProductionBatch;

        public ProductionService()
        {
            _repo = new RepositoryUnit();
            _rules = new ARRules();
        }

        #region Rules

        public bool CanEditProduction(TblProductionHdr entity)
        {
            _params = new ARParams();
            _params.TblProductionHdr = entity;

            return _rules.CanUpdate(_params);
        }

        public bool CanSaveProduction(TblProductionHdr entity, DataTable entityDtl)
        {
            _params = new ARParams();
            _params.TblProductionHdr = entity;
            _params.DtProductionDtl = entityDtl;
            _params.ListTblChartOfAccounts = this.GetChartOfAccounts();
            _params.ListqryAccountCodes = this.getAccountCodes();

            return _rules.CanCreate(_params);
        }

        public bool CanEditCollection(vw_ProdCollection entity)
        {
            _params = new ARParams();
            _params.vw_ProdCollection = entity;

            return _rules.CanEditCollection(_params);
        }

        public bool CanSaveCollection(TblProdCollectionHdr entity, DataTable entityDtl)
        {
            _params = new ARParams();
            _params.TblProdCollectionHdr = entity;
            _params.DtCollectionDtl = entityDtl;
            _params.ListTblChartOfAccounts = this.GetChartOfAccounts();
            _params.ListqryAccountCodes = this.getAccountCodes();

            return _rules.CanSaveCollection(_params);
        }

        public bool CanPostBatch(DataTable dtBatch, TblUser TblUser, String CompanyCode)
        {
            _params = new ARParams();
            _params.CompanyCode = CompanyCode;
            _params.DtBatch = dtBatch;
            _params.CanProceed = _repo.TblUserAccessRepository.CheckPostingAccessBy_Module_EmpCode("AR", TblUser.EmpCode, CompanyCode);
            _params.ListAsignatory = _repo.TblAsignatoryRepository.GetAsignatory(TblUser.EmpID);

            return _rules.CanPost(_params);
        }

        public bool CanVoidBatch(DataTable dtBatch, String EmpCode, String CompanyCode)
        {
            _params = new ARParams();
            _params.DtBatch = dtBatch;
            _params.CanProceed = _repo.TblUserAccessRepository.CheckVoidingAccessBy_Module_EmpCode("AR", EmpCode, CompanyCode);

            return _rules.CanVoid(_params);
        }


        #endregion

        #region Reference

        public IList<RefProdDocType> GetRefProdDocType()
        {
            return _repo.RefProdDocTypeRepository.getRefProdDocType();
        }

        public IList<RefProductionType> GetRefProductionType()
        {
            return _repo.RefProductionTypeRepository.getRefProductionType();
        }

        public IList<TblCustomer> GetAllCustomer()
        {
            return _repo.TblCustomer.GetActiveCustomer();
        }

        public IList<TblChartOfAccounts> GetChartOfAccounts()
        {
            return _repo.TblCOARepository.ReadChartOfAccounts().OrderBy(a => a.AccountDesc).ToList();
        }

        public IList<qryAccountCodes> getAccountCodes()
        {
            return _repo.RefBranchRepository.GetAccountCodes();
        }

        #endregion

        #region Production

        public vw_Production GetProductionHdr(int ReferenceNo)
        {
            return _repo.TblProductionHdrRepository.getVwProduction(ReferenceNo);
        }

        public IList<TblProductionDtl> GetProductionDtl(String IntegrationID)
        {
            return _repo.TblProductionDtlRepository.getProductionDtl(IntegrationID);
        }

        public IList<vw_Production> GetProductionHdrList()
        {
            return _repo.TblProductionHdrRepository.getVwProductionAll();
        }

        public IList<vw_Production> GetProductionBatchDetails(String BatchID)
        {
            return _repo.TblProductionHdrRepository.getProductionByBatchID(BatchID);
        }

        public void DeleteProdEntry(String IntegrationID, String Condition)
        {
            _repo.TblProductionDtlRepository.DeleteNotInUpdate(IntegrationID, Condition);
        }

        public void UpdateTblProductionHdr(TblProductionHdr NewEntityVal)
        {
            NewEntityVal.EditDate = _repo.RefServerDateRepository.GetServerDate_Today();

            _repo.TblProductionHdrRepository.Update(NewEntityVal);
        }

        public void UpdateTblProductionDtl(TblProductionDtl NewEntityVal)
        {
            if (NewEntityVal.EntryID != 0)
            {
                NewEntityVal.EditDate = _repo.RefServerDateRepository.GetServerDate_Today();

                _repo.TblProductionDtlRepository.Update(NewEntityVal);
            }
            else
            {
                NewEntityVal.AuditDate = _repo.RefServerDateRepository.GetServerDate_Today();
                NewEntityVal.EditDate = _repo.RefServerDateRepository.GetServerDate_Today();

                _repo.TblProductionDtlRepository.Create(NewEntityVal);
            }
        }

        #endregion

        #region Collection

        public IList<vw_ProdCollection> GetVwProdCollectionList()
        {
            return _repo.TblProdCollectionHdrRepository.getVwProdCollectionAll();
        }

        public IList<vw_ProdCollection> GetCollectionBatchDetails(String BatchID)
        {
            return _repo.TblProdCollectionHdrRepository.getCollectionByBatchID(BatchID);
        }

        public vw_ProdCollection GetCollectionHdr(int ReferenceNo)
        {
            return _repo.TblProdCollectionHdrRepository.GetVwCollection(ReferenceNo);
        }

        public IList<TblProdCollectionDtl> GetCollectionDtl(String IntegrationID)
        {
            return _repo.TblProdCollectionDtlRepository.getCollectionDtl(IntegrationID);
        }

        public TblProdCollectionHdr CreateCollection(TblProdCollectionHdr entity, String Initials)
        {
            _TblProductionBatch = new TblProductionBatch
            {
                BatchID = _repo.TblProductionBatchRepository.GenerateBatchID(Initials),
                GroupType = "COLLECTION",
                TotalRows = 1,
                TotalSales = entity.Amount,
                TotalTrade = 0,
                GrandTotal = entity.Amount,
                Status = "PENDING",
                AuditUser = entity.AuditUser,
                AuditDate = _repo.RefServerDateRepository.GetServerDate_Today(),
                EditUser = entity.EditUser,
                EditDate = _repo.RefServerDateRepository.GetServerDate_Today()
            };

            _repo.TblProductionBatchRepository.Create(_TblProductionBatch);

            entity.BatchID = _TblProductionBatch.BatchID;
            entity.IntegrationID = _repo.TblProductionBatchRepository.GenerateIntegrationID(entity.CustomerID);
            entity.AuditDate = _TblProductionBatch.AuditDate;
            entity.EditDate = _TblProductionBatch.EditDate;

            _repo.TblProdCollectionHdrRepository.Create(entity);

            return _repo.TblProdCollectionHdrRepository.ReadByBatchIntegration(entity.BatchID, entity.IntegrationID);
        }

        public void UpdateTblProdCollectionHdr(TblProdCollectionHdr NewEntityVal)
        {
            NewEntityVal.EditDate = _repo.RefServerDateRepository.GetServerDate_Today();

            _repo.TblProdCollectionHdrRepository.Update(NewEntityVal);
        }

        public void DeleteEntry(String IntegrationID, String Condition)
        {
            _repo.TblProdCollectionDtlRepository.DeleteNotInUpdate(IntegrationID, Condition);
        }

        public void UpdateTblProdCollectionDtl(TblProdCollectionDtl NewEntityVal)
        {
            if (NewEntityVal.EntryID != 0)
            {
                NewEntityVal.EditDate = _repo.RefServerDateRepository.GetServerDate_Today();

                _repo.TblProdCollectionDtlRepository.Update(NewEntityVal);
            }
            else
            {
                NewEntityVal.AuditDate = _repo.RefServerDateRepository.GetServerDate_Today();
                NewEntityVal.EditDate = _repo.RefServerDateRepository.GetServerDate_Today();

                _repo.TblProdCollectionDtlRepository.Create(NewEntityVal);
            }
        }

        #endregion

        #region Batch Posting

        public DataTable LoadBatchForPosting()
        {
            return Utility.ToDataTable<TblProductionBatch>(_repo.TblProductionBatchRepository.getProductionBatchForPosting());
        }

        public void PostBatch(String BatchID, String GroupType, String EditUser)
        {
            _repo.TblProductionBatchRepository.PostBatch(BatchID, GroupType, EditUser);
        }

        public void VoidBatch(String BatchID, String GroupType, String EditUser)
        {
            _repo.TblProductionBatchRepository.VoidBatch(BatchID, GroupType, EditUser);
        }

        #endregion
    } 
}
