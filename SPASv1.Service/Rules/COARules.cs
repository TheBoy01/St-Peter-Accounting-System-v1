using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Parameter;
using System.Data;

namespace SPASv1.Service.Rules
{
    public class COARules
    {
        private RepositoryUnit _repo;
        private string _ExceptionMessage;

        public COARules()
        {
            _repo = new RepositoryUnit();
        }

        private void LoopMessage(List<String> Compilation, String Message)
        {
            if (Compilation.Count() > 0)
            {
                _ExceptionMessage = Message + "\n" + String.Join("\n", Compilation);

                throw new Exception(_ExceptionMessage);
            }
        }

        public Boolean isAllowedToCreateCOA(COAParams entity)
        {
            if (!entity.CanCreate)
            {
                throw new Exception("You are not allowed to create new Chart of Account.");
            }

            return true;
        }

        public Boolean CanUploadExcelFileCOA(COAParams entity)
        {
            if (_repo.TblCOARepository.DataFromExcel(entity.ExcelFile).Rows.Count <= 0)
            {
                throw new Exception("No details detected");
            }

            return true;
        }

        public Boolean CanCreateCOA(COAParams entity)
        {
            this.isAllowedToCreateCOA(entity);
            
            if (String.IsNullOrWhiteSpace(entity.TblChartOfAccounts.AccountCode))
            {
                throw new Exception("Please provide Account Code.");
            }
            else if (_repo.TblCOARepository.GetChartOfAccounts().Any(a => a.AccountCode == entity.TblChartOfAccounts.AccountCode))
            {
                throw new Exception("Account Code is already in use.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccounts.AccountDesc))
            {
                throw new Exception("Please provide Account Description.");
            }
            else if (_repo.TblCOARepository.GetChartOfAccounts().Any(a => a.AccountDesc == entity.TblChartOfAccounts.AccountDesc))
            {
                throw new Exception("Account Description is already in use.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccounts.Type))
            {
                throw new Exception("Please provide Class Code.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccounts.Category))
            {
                throw new Exception("Please provide Category.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccounts.NormalBalance))
            {
                throw new Exception("Please provide Typical Balance.");
            }

            return true;
        }

        public Boolean CanCreateCOAList(COAParams entity)
        {
            this.isAllowedToCreateCOA(entity); 
            
            if (entity.DtChartOfAccounts.Rows.Count <= 0)
            {
                throw new Exception("Nothing to save.");
            }

            this.LoopMessage(entity.DtChartOfAccounts.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Account Code"].ToString())).Select(a => (entity.DtChartOfAccounts.Rows.IndexOf(a) + 1).ToString("N0")).ToList(), 
                "Invalid Account Code on rows :");

            this.LoopMessage(entity.DtChartOfAccounts.AsEnumerable().GroupBy(a => a["Account Code"].ToString()).Where(b => b.Count() > 1).Select(a => a.Key).ToList(),
                "Duplicate Account Code :");

            this.LoopMessage(entity.DtChartOfAccounts.AsEnumerable().Where(a => a["Account Code"].ToString().Length != 7).Select(a => (entity.DtChartOfAccounts.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Account Code length not equals to 7 on rows :");

            this.LoopMessage(entity.DtChartOfAccounts.AsEnumerable().Where(a => _repo.TblCOARepository.GetChartOfAccounts().Any(b => b.AccountCode == a["Account Code"].ToString())).Select(a => (entity.DtChartOfAccounts.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Account Code already in use on rows :");

            this.LoopMessage(entity.DtChartOfAccounts.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Account Description"].ToString())).Select(a => (entity.DtChartOfAccounts.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Invalid Account Description on rows :");

            this.LoopMessage(entity.DtChartOfAccounts.AsEnumerable().Where(a => _repo.TblCOARepository.GetChartOfAccounts().Any(b => b.AccountDesc == a["Account Description"].ToString())).Select(a => (entity.DtChartOfAccounts.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Account Description already in use on rows :");

            this.LoopMessage(entity.DtChartOfAccounts.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Account Type"].ToString()) || !_repo.RefTypeRepository.TypeList().Any(b => b.Type == a["Account Type"].ToString())).Select(a => (entity.DtChartOfAccounts.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Invalid Account Type on rows :");

            this.LoopMessage(entity.DtChartOfAccounts.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Category"].ToString()) || !_repo.RefCategoryRepository.CategoryList().Any(b => b.Category == a["Category"].ToString())).Select(a => (entity.DtChartOfAccounts.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Invalid Category on rows :");

            this.LoopMessage(entity.DtChartOfAccounts.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Typical Balance"].ToString()) || !_repo.RefNormalBalanceRepository.NormalBalanceList().Any(b => b.NormalBalance == a["Typical Balance"].ToString())).Select(a => (entity.DtChartOfAccounts.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Invalid Typical Balance on rows :");

            return true;
        }

        public Boolean isAllowedToUpdateCOA(COAParams entity)
        {
            if (!entity.CanUpdate)
            {
                throw new Exception("You are not allowed to update Chart of Account.");
            }

            return true;
        }

        public Boolean CanUpdateCOA(COAParams entity)
        {
            this.isAllowedToUpdateCOA(entity);
            
            if (entity.TblChartOfAccounts == null)
            {
                throw new Exception("Nothing to update.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccounts.AccountCode))
            {
                throw new Exception("Please provide Account Code.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccounts.AccountDesc))
            {
                throw new Exception("Please provide Account Description.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccounts.Type))
            {
                throw new Exception("Please provide Class Code.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccounts.Category))
            {
                throw new Exception("Please provide Category.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccounts.NormalBalance))
            {
                throw new Exception("Please provide Typical Balance.");
            }

            return true;
        }

        public Boolean CanDeleteCOA(COAParams entity)
        {
            if (!entity.CanDelete)
            {
                throw new Exception("You are not allowed to delete Chart of Account.");
            }
            else if (entity.TblChartOfAccounts == null)
            {
                throw new Exception("Nothing to delete.");
            }
            else if (!_repo.TblCOARepository.CanDeleteCOA(entity.TblChartOfAccounts.AccountCode))
            {
                throw new Exception(entity.TblChartOfAccounts.AccountDesc + " was already in use and cannot be deleted.");
            }

            return true;
        }

        public Boolean CanCreateTerritory(COAParams entity)
        {
            this.isAllowedToCreateCOA(entity);

            if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsTerritory.AccountCode))
            {
                throw new Exception("Please provide Territory Account Code.");
            }
            else if (entity.TblChartOfAccountsTerritory.AccountCode.Length != 6)
            {
                throw new Exception("Account Code should be 6 numeric characters.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsTerritory.TerritoryCode))
            {
                throw new Exception("Please provide Territory Code.");
            }
            else if (entity.TblChartOfAccountsTerritory.TerritoryCode.Length != 6)
            {
                throw new Exception("Territory Code should be 6 alphanumeric characters.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsTerritory.TerritoryDesc))
            {
                throw new Exception("Please provide Territory Description.");
            }
            else if (_repo.TblChartOfAccountsTerritoryRepository.ChartOfAccountsTerritoryList().Any(a => a.AccountCode == entity.TblChartOfAccountsTerritory.AccountCode))
            {
                throw new Exception("Territory Account Code is already in use.");
            }
            else if (_repo.TblChartOfAccountsTerritoryRepository.ChartOfAccountsTerritoryList().Any(a => a.TerritoryCode == entity.TblChartOfAccountsTerritory.TerritoryCode))
            {
                throw new Exception("Territory Code is already in use.");
            }

            return true;
        }

        public Boolean CanCreateDivision(COAParams entity)
        {
            this.isAllowedToCreateCOA(entity);

            if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDivision.AccountCode))
            {
                throw new Exception("Please provide Division Account Code.");
            }
            else if (entity.TblChartOfAccountsDivision.AccountCode.Length != 6)
            {
                throw new Exception("Account Code should be 6 numeric characters.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDivision.TerritoryCode))
            {
                throw new Exception("Please indicate which territory involves this division.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDivision.DivisionCode))
            {
                throw new Exception("Please provide Division Code.");
            }
            else if (entity.TblChartOfAccountsDivision.DivisionCode.Length != 6)
            {
                throw new Exception("Division Code should be 6 alphanumeric characters.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDivision.DivisionDesc))
            {
                throw new Exception("Please provide Division Description.");
            }
            else if (!_repo.TblChartOfAccountsTerritoryRepository.ChartOfAccountsTerritoryList().Any(a => a.TerritoryCode == entity.TblChartOfAccountsDivision.TerritoryCode))
            {
                throw new Exception("Cannot find selected Territory Code in reference.");
            }
            else if (_repo.TblChartOfAccountsDivisionRepository.ChartOfAccountsDivisionList().Any(a => a.AccountCode == entity.TblChartOfAccountsDivision.AccountCode))
            {
                throw new Exception("Division Account Code is already in use.");
            }
            else if (_repo.TblChartOfAccountsDivisionRepository.ChartOfAccountsDivisionList().Any(a => a.DivisionCode == entity.TblChartOfAccountsDivision.DivisionCode))
            {
                throw new Exception("Division Code is already in use.");
            }

            return true;
        }

        public Boolean CanCreateDepartment(COAParams entity)
        {
            this.isAllowedToCreateCOA(entity);

            if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDepartment.AccountCode))
            {
                throw new Exception("Please provide Department Account Code.");
            }
            else if(entity.TblChartOfAccountsDepartment.AccountCode.Length != 6)
            {
                throw new Exception("Account Code should be 6 numeric characters.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDepartment.DivisionCode))
            {
                throw new Exception("Please indicate which division involves this department.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDepartment.DeptCode))
            {
                throw new Exception("Please provide Department Code.");
            }
            else if (entity.TblChartOfAccountsDepartment.DeptCode.Length != 6)
            {
                throw new Exception("Department Code should be 6 alphanumeric characters.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDepartment.DeptDesc))
            {
                throw new Exception("Please provide Department Description.");
            }
            else if (!_repo.TblChartOfAccountsDivisionRepository.ChartOfAccountsDivisionList().Any(a => a.DivisionCode == entity.TblChartOfAccountsDepartment.DivisionCode))
            {
                throw new Exception("Cannot find selected Division Code in reference.");
            }
            else if (_repo.TblChartOfAccountsDepartmentRepository.ChartOfAccountsDepartmentList().Any(a => a.AccountCode == entity.TblChartOfAccountsDepartment.AccountCode))
            {
                throw new Exception("Department Account Code is already in use.");
            }
            else if (_repo.TblChartOfAccountsDepartmentRepository.ChartOfAccountsDepartmentList().Any(a => a.DeptCode == entity.TblChartOfAccountsDepartment.DeptCode))
            {
                throw new Exception("Department Code is already in use.");
            }

            return true;
        }

        public Boolean CanDeleteTerritory(COAParams entity)
        {
            if (!entity.CanDelete)
            {
                throw new Exception("You are not allowed to delete Chart of Account.");
            }
            else if (entity.TblChartOfAccountsTerritory == null)
            {
                throw new Exception("Nothing to delete.");
            }
            else if (_repo.TblChartOfAccountsDivisionRepository.ChartOfAccountsDivisionList().Any(a => a.TerritoryCode == entity.TblChartOfAccountsTerritory.TerritoryCode))
            {
                throw new Exception("Some division has reference to this account.\nPlease contact IT Administrator.");
            }
            else if (!_repo.TblChartOfAccountsTerritoryRepository.CanDeleteTerritory(entity.TblChartOfAccountsTerritory.AccountCode))
            {
                throw new Exception(entity.TblChartOfAccountsTerritory.TerritoryDesc + " was already in use and cannot be deleted.");
            }

            return true;
        }

        public Boolean CanDeleteDivision(COAParams entity)
        {
            if (!entity.CanDelete)
            {
                throw new Exception("You are not allowed to delete Chart of Account.");
            }
            else if (entity.TblChartOfAccountsDivision == null)
            {
                throw new Exception("Nothing to delete.");
            }
            else if(_repo.TblChartOfAccountsDepartmentRepository.ChartOfAccountsDepartmentList().Any(a => a.DivisionCode == entity.TblChartOfAccountsDivision.DivisionCode))
            {
                throw new Exception("Some department has reference to this account.\nPlease contact IT Administrator.");
            }
            else if (!_repo.TblChartOfAccountsDivisionRepository.CanDeleteDivision(entity.TblChartOfAccountsDivision.AccountCode))
            {
                throw new Exception(entity.TblChartOfAccountsDivision.DivisionDesc + " was already in use and cannot be deleted.");
            }

            return true;
        }

        public Boolean CanDeleteDepartment(COAParams entity)
        {
            if (!entity.CanDelete)
            {
                throw new Exception("You are not allowed to delete Chart of Account.");
            }
            else if (entity.TblChartOfAccountsDepartment == null)
            {
                throw new Exception("Nothing to delete.");
            }
            else if (!_repo.TblChartOfAccountsDepartmentRepository.CanDeleteDepartment(entity.TblChartOfAccountsDepartment.AccountCode))
            {
                throw new Exception(entity.TblChartOfAccountsDepartment.DeptDesc + " was already in use and cannot be deleted.");
            }

            return true;
        }

        public Boolean CanUpdateTerritory(COAParams entity)
        {
            this.isAllowedToUpdateCOA(entity);

            if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsTerritory.AccountCode))
            {
                throw new Exception("Please provide Territory Account Code.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsTerritory.TerritoryCode))
            {
                throw new Exception("Please provide Territory Code.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsTerritory.TerritoryDesc))
            {
                throw new Exception("Please provide Territory Description.");
            }

            return true;
        }

        public Boolean CanUpdateDivision(COAParams entity)
        {
            this.isAllowedToUpdateCOA(entity);

            if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDivision.AccountCode))
            {
                throw new Exception("Please provide Division Account Code.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDivision.TerritoryCode))
            {
                throw new Exception("Please indicate which territory involves this division.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDivision.DivisionCode))
            {
                throw new Exception("Please provide Division Code.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDivision.DivisionDesc))
            {
                throw new Exception("Please provide Division Description.");
            }
            else if (!_repo.TblChartOfAccountsTerritoryRepository.ChartOfAccountsTerritoryList().Any(a => a.TerritoryCode == entity.TblChartOfAccountsDivision.TerritoryCode))
            {
                throw new Exception("Cannot find selected Territory Code in reference.");
            }

            return true;
        }

        public Boolean CanUpdateDepartment(COAParams entity)
        {
            this.isAllowedToUpdateCOA(entity);

            if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDepartment.AccountCode))
            {
                throw new Exception("Please provide Department Account Code.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDepartment.DivisionCode))
            {
                throw new Exception("Please indicate which division involves this department.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDepartment.DeptCode))
            {
                throw new Exception("Please provide Department Code.");
            }
            else if (String.IsNullOrWhiteSpace(entity.TblChartOfAccountsDepartment.DeptDesc))
            {
                throw new Exception("Please provide Department Description.");
            }
            else if (!_repo.TblChartOfAccountsDivisionRepository.ChartOfAccountsDivisionList().Any(a => a.DivisionCode == entity.TblChartOfAccountsDepartment.DivisionCode))
            {
                throw new Exception("Cannot find selected Division Code in reference.");
            }

            return true;
        }

        public Boolean CanUploadExcelTerritory(COAParams entity)
        {
            if (_repo.TblChartOfAccountsTerritoryRepository.TerritoryFromExcel(entity.ExcelFile).Rows.Count <= 0)
            {
                throw new Exception("No details detected");
            }

            return true;
        }

        public Boolean CanUploadExcelDivision(COAParams entity)
        {
            if (_repo.TblChartOfAccountsDivisionRepository.DivisionFromExcel(entity.ExcelFile).Rows.Count <= 0)
            {
                throw new Exception("No details detected");
            }

            return true;
        }

        public Boolean CanUploadExcelDepartment(COAParams entity)
        {
            if (_repo.TblChartOfAccountsDepartmentRepository.DepartmentFromExcel(entity.ExcelFile).Rows.Count <= 0)
            {
                throw new Exception("No details detected");
            }

            return true;
        }

        public Boolean CanSaveListTerritory(COAParams entity)
        {
            this.isAllowedToCreateCOA(entity);

            if (entity.DtCodes == null || entity.DtCodes.Rows.Count <= 0)
            {
                throw new Exception("Nothing to save.");
            }

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Account Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Blank Account Code on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().GroupBy(a => a["Account Code"].ToString()).Where(b => b.Count() > 1).Select(a => a.Key).ToList(),
                "Duplicate Account Code :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => a["Account Code"].ToString().Length != 6).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Account Code length not equals to 6 on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Territory Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Blank Territory Code on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().GroupBy(a => a["Territory Code"].ToString()).Where(b => b.Count() > 1).Select(a => a.Key).ToList(),
                "Duplicate Territory Code :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => a["Territory Code"].ToString().Length != 6).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Territory Code length not equals to 6 on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Description"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Blank Territory description on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Officer"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Missing assigned officer on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => _repo.TblChartOfAccountsTerritoryRepository.ChartOfAccountsTerritoryList().Any(b => b.AccountCode == a["Account Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Already used Account Code on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => _repo.TblChartOfAccountsTerritoryRepository.ChartOfAccountsTerritoryList().Any(b => b.TerritoryCode == a["Territory Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Already used Territory Code on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => _repo.TblChartOfAccountsTerritoryRepository.ChartOfAccountsTerritoryList().Any(b => b.TerritoryDesc == a["Description"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Already used Territory description on rows :");

            return true;
        }

        public Boolean CanSaveListDivision(COAParams entity)
        {
            this.isAllowedToCreateCOA(entity);

            if (entity.DtCodes == null || entity.DtCodes.Rows.Count <= 0)
            {
                throw new Exception("Nothing to save.");
            }

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Account Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Blank Account Code on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().GroupBy(a => a["Account Code"].ToString()).Where(b => b.Count() > 1).Select(a => a.Key).ToList(),
                "Duplicate Account Code :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => a["Account Code"].ToString().Length != 6).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Account Code length not equals to 6 on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Territory Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Blank Territory Code on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Division Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Blank Division Code on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().GroupBy(a => a["Division Code"].ToString()).Where(b => b.Count() > 1).Select(a => a.Key).ToList(),
                "Duplicate Division Code :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => a["Division Code"].ToString().Length != 6).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Division Code length not equals to 6 on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Description"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Blank Division description on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Officer"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Missing assigned officer on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => _repo.TblChartOfAccountsDivisionRepository.ChartOfAccountsDivisionList().Any(b => b.AccountCode == a["Account Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Already used Account Code on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => !_repo.TblChartOfAccountsTerritoryRepository.ChartOfAccountsTerritoryList().Any(b => b.TerritoryCode == a["Territory Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Territory Code not found in reference on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => _repo.TblChartOfAccountsDivisionRepository.ChartOfAccountsDivisionList().Any(b => b.DivisionCode == a["Division Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Already used Division Code on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => _repo.TblChartOfAccountsDivisionRepository.ChartOfAccountsDivisionList().Any(b => b.DivisionDesc == a["Description"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Already used Division description on rows :");

            return true;
        }

        public Boolean CanSaveListDepartment(COAParams entity)
        {
            this.isAllowedToCreateCOA(entity);

            if (entity.DtCodes == null || entity.DtCodes.Rows.Count <= 0)
            {
                throw new Exception("Nothing to save.");
            }

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Account Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Blank Account Code on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().GroupBy(a => a["Account Code"].ToString()).Where(b => b.Count() > 1).Select(a => a.Key).ToList(),
                "Duplicate Account Code :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => a["Account Code"].ToString().Length != 6).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Account Code length not equals to 6 on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Division Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Blank Division Code on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Department Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Blank Department Code on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().GroupBy(a => a["Department Code"].ToString()).Where(b => b.Count() > 1).Select(a => a.Key).ToList(),
                "Duplicate Department Code :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => a["Department Code"].ToString().Length != 6).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Department Code length not equals to 6 on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Description"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Blank Department description on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => String.IsNullOrWhiteSpace(a["Officer"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Missing assigned officer on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => _repo.TblChartOfAccountsDepartmentRepository.ChartOfAccountsDepartmentList().Any(b => b.AccountCode == a["Account Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Already used Account Code on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => !_repo.TblChartOfAccountsDivisionRepository.ChartOfAccountsDivisionList().Any(b => b.DivisionCode == a["Division Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Division Code not found in reference on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => _repo.TblChartOfAccountsDepartmentRepository.ChartOfAccountsDepartmentList().Any(b => b.DeptCode == a["Department Code"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Already used Department Code on rows :");

            this.LoopMessage(entity.DtCodes.AsEnumerable().Where(a => _repo.TblChartOfAccountsDepartmentRepository.ChartOfAccountsDepartmentList().Any(b => b.DeptDesc == a["Description"].ToString())).Select(a => (entity.DtCodes.Rows.IndexOf(a) + 1).ToString("N0")).ToList(),
                "Already used Department description on rows :");

            return true;
        }

        public Boolean CanSaveGroupAccount(COAParams entity)
        {
            if (String.IsNullOrWhiteSpace(entity.RefGroupAccount.GrpCode))
            {
                throw new Exception("Please provide group code.");
            }
            else if (String.IsNullOrWhiteSpace(entity.RefGroupAccount.GrpDesc))
            {
                throw new Exception("Please provide group description.");
            }
            else if (String.IsNullOrWhiteSpace(entity.RefGroupAccount.GrpType))
            {
                throw new Exception("Please select group type.");
            }
            else if (_repo.RefGroupAccountRepository.ListRefGroupAccount().Where(a => a.GrpCode == entity.RefGroupAccount.GrpCode && 
                                                                                      a.GrpDesc == entity.RefGroupAccount.GrpDesc && 
                                                                                      a.GrpType == entity.RefGroupAccount.GrpType).Count() > 0)
            {
                throw new Exception("Group account was already in reference.");
            }

            return true;
        }

        public Boolean CanDeleteGroupAccount(COAParams entity)
        {
            if (!entity.CanDelete)
            {
                throw new Exception("You are not allowed to delete Group Account.");
            }
            else if (entity.RefGroupAccount == null)
            {
                throw new Exception("Nothing to delete.");
            }

            return true;
        }

        public Boolean CanEditGroupAccount(COAParams entity)
        {
            if (!entity.CanUpdate)
            {
                throw new Exception("You are not allowed to edit Group Account.");
            }
            else if (entity.RefGroupAccount == null)
            {
                throw new Exception("Nothing to update.");
            }

            return true;
        }
    }
}
