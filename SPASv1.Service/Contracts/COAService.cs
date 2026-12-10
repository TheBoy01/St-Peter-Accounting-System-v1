using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using SPASv1.Domain.Models;
using SPASv1.Repository.Repositories;
using System.Data;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Rules;

namespace SPASv1.Service.Contracts
{
   public class COAService
    {
       RepositoryUnit _RepositoryUnit;
       private COAParams _COAParams;
       private COARules _rules;

       public COAService()
       {
           _RepositoryUnit = new RepositoryUnit();
           _rules = new COARules();
       }

       public IList<RefGLOption> getGroupAccount()
       {
           return _RepositoryUnit.RefGLOptionRepository.GetRefGLOption();
       }

       public IList<RefGroupAccountType> getGroupAccountType()
       {
           return _RepositoryUnit.RefGroupAccountRepository.GetRefGroupAccountType();
       }

       public IList<RefGroupAccount> getListGroupAccount()
       {
           return _RepositoryUnit.RefGroupAccountRepository.ListRefGroupAccount();
       }

       public IList<vw_GroupAccount> getListViewGroupAccount()
       {
           return _RepositoryUnit.RefGroupAccountRepository.GetListViewGroupAccount();
       }

       public IList<TblChartOfAccounts> getChartOfAccounts()
       {
           return _RepositoryUnit.TblCOARepository.GetChartOfAccounts();
       }

       public DataTable getExcelCOADetails(String SourceFile)
       {
           return _RepositoryUnit.TblCOARepository.DataFromExcel(SourceFile);
       }

       public TblChartOfAccounts getTblChartOfAccount(String AccountCode)
       {
           return _RepositoryUnit.TblCOARepository.Read(AccountCode);
       }

       public void NewChartOfAccount(TblChartOfAccounts entity)
       {
           entity.StartDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
           entity.EndDate = new DateTime(2050, 12, 31);
           entity.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
           entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

           _RepositoryUnit.TblCOARepository.Create(entity);
       }

       public void UpdateTblChartOfAccount(TblChartOfAccounts entity)
       {
           entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

           _RepositoryUnit.TblCOARepository.Update(entity);
       }

       public void DeleteTblChartOfAccount(TblChartOfAccounts entity)
       {
           _RepositoryUnit.TblCOARepository.Delete(entity.AccountCode);
       }

       public RefGroupAccount LoadGroupAccount(RefGroupAccount entity)
       {
           return _RepositoryUnit.RefGroupAccountRepository.GetRefGroupAccount(entity);
       }

       public void InsertGroupAccount(RefGroupAccount entity)
       {
           entity.Active = true;
           entity.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
           entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

           _RepositoryUnit.RefGroupAccountRepository.InsertGroupAccount(entity);
       }

       public void UpdateGroupAccount(RefGroupAccount entity)
       {
           entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

           _RepositoryUnit.RefGroupAccountRepository.UpdateGroupAccount(entity);
       }

       public void DeleteGroupAccount(RefGroupAccount entity)
       {
           _RepositoryUnit.RefGroupAccountRepository.DeleteGroupAccount(entity);
       }

       public DataTable GetTerritoryFromExcel(String ExcelFile)
       {
           return _RepositoryUnit.TblChartOfAccountsTerritoryRepository.TerritoryFromExcel(ExcelFile);
       }

       public DataTable GetDivisionFromExcel(String ExcelFile)
       {
           return _RepositoryUnit.TblChartOfAccountsDivisionRepository.DivisionFromExcel(ExcelFile);
       }

       public DataTable GetDepartmentFromExcel(String ExcelFile)
       {
           return _RepositoryUnit.TblChartOfAccountsDepartmentRepository.DepartmentFromExcel(ExcelFile);
       }

       public IList<TblChartOfAccountsTerritory> getCOATerritory()
       {
           return _RepositoryUnit.TblChartOfAccountsTerritoryRepository.ChartOfAccountsTerritoryList();
       }

       public TblChartOfAccountsTerritory getTerritory(TblChartOfAccountsTerritory entity)
       {
           return _RepositoryUnit.TblChartOfAccountsTerritoryRepository.GetTerritoryPerCode(entity);
       }

       public void NewTerritoryAccount(TblChartOfAccountsTerritory entity)
       {
           entity.StartDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
           entity.EndDate = new DateTime(2050, 12, 31);
           entity.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
           entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

           _RepositoryUnit.TblChartOfAccountsTerritoryRepository.Create(entity);
       }

       public IList<qryCOADivisionLookUp> getCOADivision()
       {
           return (from a in _RepositoryUnit.TblChartOfAccountsTerritoryRepository.ChartOfAccountsTerritoryList()
                    join b in _RepositoryUnit.TblChartOfAccountsDivisionRepository.ChartOfAccountsDivisionList()
                       on a.TerritoryCode equals b.TerritoryCode
                   select new qryCOADivisionLookUp()
                    {
                        TerritoryCode = a.TerritoryCode,
                        TerritoryDesc = a.TerritoryDesc,
                        AccountCode = b.AccountCode,
                        DivisionCode = b.DivisionCode,
                        DivisionDesc = b.DivisionDesc,
                        DivisiontHead = b.DivisionHead
                    }).ToList();
       }

       public TblChartOfAccountsDivision getDivision(TblChartOfAccountsDivision entity)
       {
           return _RepositoryUnit.TblChartOfAccountsDivisionRepository.GetDivisionByCode(entity);
       }

       public IList<qryCOADepartmentLookUp> getCOADepartment()
       {
           return (from a in _RepositoryUnit.TblChartOfAccountsTerritoryRepository.ChartOfAccountsTerritoryList()
                   join b in _RepositoryUnit.TblChartOfAccountsDivisionRepository.ChartOfAccountsDivisionList()
                      on a.TerritoryCode equals b.TerritoryCode
                   join c in _RepositoryUnit.TblChartOfAccountsDepartmentRepository.ChartOfAccountsDepartmentList()
                      on b.DivisionCode equals c.DivisionCode
                   select new qryCOADepartmentLookUp()
                   {
                       TerritoryCode = a.TerritoryCode,
                       TerritoryDesc = a.TerritoryDesc,
                       DivisionCode = b.DivisionCode,
                       DivisionDesc = b.DivisionDesc,
                       AccountCode = c.AccountCode,
                       DeptCode = c.DeptCode,
                       DeptDesc = c.DeptDesc,
                       DeptHead = c.DeptHead
                   }).ToList();
       }

       public TblChartOfAccountsDepartment getDepartment(TblChartOfAccountsDepartment entity)
       {
           return _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetDepartmentByCode(entity);
       }

       public void NewDivisionAccount(TblChartOfAccountsDivision entity)
       {
           entity.StartDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
           entity.EndDate = new DateTime(2050, 12, 31);
           entity.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
           entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

           _RepositoryUnit.TblChartOfAccountsDivisionRepository.Create(entity);
       }

       public void NewDepartmentAccount(TblChartOfAccountsDepartment entity)
       {
           entity.StartDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
           entity.EndDate = new DateTime(2050, 12, 31);
           entity.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
           entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

           _RepositoryUnit.TblChartOfAccountsDepartmentRepository.Create(entity);
       }

       public void DeleteTerritory(TblChartOfAccountsTerritory entity)
       {
           _RepositoryUnit.TblChartOfAccountsTerritoryRepository.Delete(entity);
       }

       public void DeleteDivision(TblChartOfAccountsDivision entity)
       {
           _RepositoryUnit.TblChartOfAccountsDivisionRepository.Delete(entity);
       }

       public void DeleteDepartment(TblChartOfAccountsDepartment entity)
       {
           _RepositoryUnit.TblChartOfAccountsDepartmentRepository.Delete(entity);
       }

       public void UpdateTerritory(TblChartOfAccountsTerritory entity)
       {
           entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
           _RepositoryUnit.TblChartOfAccountsTerritoryRepository.Update(entity);
       }

       public void UpdateDivision(TblChartOfAccountsDivision entity)
       {
           entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
           _RepositoryUnit.TblChartOfAccountsDivisionRepository.Update(entity);
       }

       public void UpdateDepartment(TblChartOfAccountsDepartment entity)
       {
           entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
           _RepositoryUnit.TblChartOfAccountsDepartmentRepository.Update(entity);
       }

       public IList<qryTerritoryCOALookUp> SearchCOATerritory(qryCOATerritory qryCOATerritory)
       {
           return _RepositoryUnit.TblChartOfAccountsTerritoryRepository.SearchCOATerritory(qryCOATerritory);
       }
       public IList<qryCOADepartmentLookUp> SearchCOADepartment(qryCOADepartment qryCOADepartment)
       {
           return _RepositoryUnit.TblChartOfAccountsDepartmentRepository.SearchCOADepartment(qryCOADepartment);
       }

       public IList<RefType> GetRefClassCode()
       {
           return _RepositoryUnit.RefTypeRepository.TypeList();
       }

       public IList<RefCategory> GetRefCategory()
       {
           return _RepositoryUnit.RefCategoryRepository.CategoryList();
       }

       public IList<RefNormalBalance> GetRefNormalBalance()
       {
           return _RepositoryUnit.RefNormalBalanceRepository.NormalBalanceList(); 
       }

       public string GetAccountCodeDescByAccCode(string AccountCode)
       {
           return _RepositoryUnit.TblCOARepository.GetAccountDescByAccCode(AccountCode);
       }

       public qryAccountCodesByAccountDept GetAccountCodes_ManualEncoding_ByDeptCode(string InvoiceType,string _RefNo, string InvoiceNo)
       {
           qryAccountCodesByAccountDept _qryAccountCodesByAccountDept = new qryAccountCodesByAccountDept();

           switch (InvoiceType)
           {
               case "PAYMENT REQUEST":
               //    string VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(InvoiceNo);
               //    string _RequestNo = _RepositoryUnit.TblPaymentRequestHdrRepository.GetRequestNoByRefAndVendorID(_RefNo,VendorID);
                   _qryAccountCodesByAccountDept = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyRefNo(_RefNo);
                   break;
               case "BATCH UPLOAD":
                   _qryAccountCodesByAccountDept = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyInvoiceNo(InvoiceNo);
                   break;
           }
           //if (!string.IsNullOrEmpty(InvoiceType))
           //{
           //    _qryAccountCodesByAccountDept = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(InvoiceType);
           //}

           return _qryAccountCodesByAccountDept;
       }

       public qryAccountCodesByAccountDept GetAccountCodes_SingleLoader_ByDeptCode(string _ExcelDeptCode)
       {
           qryAccountCodesByAccountDept _qryAccountCodesByAccountDept = new qryAccountCodesByAccountDept();

           if (!string.IsNullOrEmpty(_ExcelDeptCode))
           {
               _qryAccountCodesByAccountDept = _RepositoryUnit.TblChartOfAccountsDepartmentRepository.GetCOAInvoiceDtlbyDeptCode(_ExcelDeptCode);
           }

           return _qryAccountCodesByAccountDept;
       }

       #region Rules

       public Boolean CanUploadExcelCOA(String ExcelSource)
       {
           _COAParams = new COAParams();
           _COAParams.ExcelFile = ExcelSource;

           return _rules.CanUploadExcelFileCOA(_COAParams);
       }

       public Boolean isAllowedToCreateCOA(TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.CanCreate = _RepositoryUnit.TblUserAccessRepository.CanCreateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.isAllowedToCreateCOA(_COAParams);
       }

       public Boolean CanCreateCOA(TblChartOfAccounts entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.TblChartOfAccounts = entity;
           _COAParams.CanCreate = _RepositoryUnit.TblUserAccessRepository.CanCreateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanCreateCOA(_COAParams);
       }

       public Boolean CanCreateCOAList(DataTable dtCOA, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.DtChartOfAccounts = dtCOA;
           _COAParams.CanCreate = _RepositoryUnit.TblUserAccessRepository.CanCreateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanCreateCOAList(_COAParams);
       }

       public Boolean isAllowedToUpdateCOA(TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.CanUpdate = _RepositoryUnit.TblUserAccessRepository.CanUpdateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.isAllowedToUpdateCOA(_COAParams);
       }

       public Boolean CanUpdateCOA(TblChartOfAccounts entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.TblChartOfAccounts = entity;
           _COAParams.CanUpdate = _RepositoryUnit.TblUserAccessRepository.CanUpdateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanUpdateCOA(_COAParams);
       }

       public Boolean CanDeleteCOA(TblChartOfAccounts entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.TblChartOfAccounts = entity;
           _COAParams.CanDelete = _RepositoryUnit.TblUserAccessRepository.CanDeleteAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanDeleteCOA(_COAParams);
       }

       public Boolean CanCreateGroup(RefGroupAccount entity)
       {
           _COAParams = new COAParams();
           _COAParams.RefGroupAccount = entity;

           return _rules.CanSaveGroupAccount(_COAParams);
       }

       public Boolean CanEditGroup(RefGroupAccount entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.RefGroupAccount = entity;
           _COAParams.CanUpdate = _RepositoryUnit.TblUserAccessRepository.CanUpdateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanEditGroupAccount(_COAParams);
       }

       public Boolean CanDeleteGroup(RefGroupAccount entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.RefGroupAccount = entity;
           _COAParams.CanDelete = _RepositoryUnit.TblUserAccessRepository.CanDeleteAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanDeleteGroupAccount(_COAParams);
       }

       public Boolean CanCreateTerritory(TblChartOfAccountsTerritory entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.TblChartOfAccountsTerritory = entity;
           _COAParams.CanCreate = _RepositoryUnit.TblUserAccessRepository.CanCreateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanCreateTerritory(_COAParams);
       }

       public Boolean CanCreateDivision(TblChartOfAccountsDivision entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.TblChartOfAccountsDivision = entity;
           _COAParams.CanCreate = _RepositoryUnit.TblUserAccessRepository.CanCreateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanCreateDivision(_COAParams);
       }

       public Boolean CanCreateDepartment(TblChartOfAccountsDepartment entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.TblChartOfAccountsDepartment = entity;
           _COAParams.CanCreate = _RepositoryUnit.TblUserAccessRepository.CanCreateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanCreateDepartment(_COAParams);
       }

       public Boolean CanCreateListTerritory(DataTable entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.DtCodes = entity;
           _COAParams.CanCreate = _RepositoryUnit.TblUserAccessRepository.CanCreateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanSaveListTerritory(_COAParams);
       }

       public Boolean CanCreateListDivision(DataTable entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.DtCodes = entity;
           _COAParams.CanCreate = _RepositoryUnit.TblUserAccessRepository.CanCreateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanSaveListDivision(_COAParams);
       }

       public Boolean CanCreateListDepartment(DataTable entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.DtCodes = entity;
           _COAParams.CanCreate = _RepositoryUnit.TblUserAccessRepository.CanCreateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanSaveListDepartment(_COAParams);
       }

       public Boolean CanDeleteTerritory(TblChartOfAccountsTerritory entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.TblChartOfAccountsTerritory = entity;
           _COAParams.CanDelete = _RepositoryUnit.TblUserAccessRepository.CanDeleteAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanDeleteTerritory(_COAParams);
       }

       public Boolean CanDeleteDivision(TblChartOfAccountsDivision entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.TblChartOfAccountsDivision = entity;
           _COAParams.CanDelete = _RepositoryUnit.TblUserAccessRepository.CanDeleteAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanDeleteDivision(_COAParams);
       }

       public Boolean CanDeleteDepartment(TblChartOfAccountsDepartment entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.TblChartOfAccountsDepartment = entity;
           _COAParams.CanDelete = _RepositoryUnit.TblUserAccessRepository.CanDeleteAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanDeleteDepartment(_COAParams);
       }

       public Boolean CanUploadTerritory(String ExcelFile)
       {
           _COAParams = new COAParams();
           _COAParams.ExcelFile = ExcelFile;

           return _rules.CanUploadExcelTerritory(_COAParams);
       }

       public Boolean CanUploadDivision(String ExcelFile)
       {
           _COAParams = new COAParams();
           _COAParams.ExcelFile = ExcelFile;

           return _rules.CanUploadExcelDivision(_COAParams);
       }

       public Boolean CanUploadDepartment(String ExcelFile)
       {
           _COAParams = new COAParams();
           _COAParams.ExcelFile = ExcelFile;

           return _rules.CanUploadExcelDepartment(_COAParams);
       }

       public Boolean CanUpdateTerritory(TblChartOfAccountsTerritory entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.TblChartOfAccountsTerritory = entity;
           _COAParams.CanUpdate = _RepositoryUnit.TblUserAccessRepository.CanUpdateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanUpdateTerritory(_COAParams);
       }

       public Boolean CanUpdateDivision(TblChartOfAccountsDivision entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.TblChartOfAccountsDivision = entity;
           _COAParams.CanUpdate = _RepositoryUnit.TblUserAccessRepository.CanUpdateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanUpdateDivision(_COAParams);
       }

       public Boolean CanUpdateDepartment(TblChartOfAccountsDepartment entity, TblUser tblUser, String CompanyCode)
       {
           _COAParams = new COAParams();
           _COAParams.TblChartOfAccountsDepartment = entity;
           _COAParams.CanUpdate = _RepositoryUnit.TblUserAccessRepository.CanUpdateAccessBy_Module_EmpCode("COA", tblUser.EmpCode, CompanyCode);

           return _rules.CanUpdateDepartment(_COAParams);
       }

       #endregion
    }
}
