using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Models;
using SPASv1.Domain.LookUps;

namespace SPASv1.Service.Contracts
{
    public class LogInService
    {
        private RepositoryUnit _repo;

        public LogInService()
        {
            _repo = new RepositoryUnit();
        }

        public TblUser LogInAccount(TblUser entity)
        {
            return _repo.TblUserRepository.read(entity);
        }

        public IList<RefCompany> readRefCompanyList()
        {
            return _repo.RefCompanyRepository.readRefCompanyList();
        }

        public TblPerson readTblPersonList()
        {
            return _repo.RefCompanyRepository.readTblPersonList();
        }

        public IList<TblUser> getTblUserPerClient()
        {
            return _repo.TblUserRepository.getTblUserPerClient();
        }

        public void setTblUserRemember(TblUser TblUser)
        {
            _repo.TblUserRepository.setTblUserRemember(TblUser);
        }

        public TblEmployee readTblEmployee(TblEmployee TblEmployee)
        {
            return _repo.TblEmployeeRepository.read(TblEmployee);
        }

        public IList<qryDashboard> getForProcess(String UserID)
        {
            return _repo.VwDashboardRepository.getDashboardOutput("FOR PROCESS", UserID);
        }

        public IList<qryDashboard> getTransactionsToday(String UserID)
        {
            return _repo.VwDashboardRepository.getDashboardOutput("TRX TODAY", UserID);
        }

        public IList<qryDashboard> getForPosting(String UserID)
        {
            return _repo.VwDashboardRepository.getDashboardOutput("POST", UserID);
        }

        public IList<vwDashboard> getTransactions(String RefType)
        {
            return _repo.VwDashboardRepository.getDetailsPerType(RefType);
        }

        public List<string> GetUserAccessByEmpCode(string EmpCode,string CompanyCode)
        {
            return _repo.TblUserAccessRepository.GetUserModuleListByEmpCode(EmpCode, CompanyCode);
        }

        public void UpdateUserPass(TblUser entity, String DesiredPass)
        {
            _repo.TblUserRepository.UpdateUserPassword(entity, DesiredPass);
        }

        public IList<TblCompanyAccess> readCompanyAccessByEmpCode(string EmpCode)
        {
            return _repo.TblCompanyAccessRepository.readCompanyAccessByEmpCode(EmpCode);
        }

        public IList<TblDashboardAccess> readDashboardAccess()
        {
            return _repo.TblDashboardAccessRepository.readDashboardAccessList();
        }
    }
}
