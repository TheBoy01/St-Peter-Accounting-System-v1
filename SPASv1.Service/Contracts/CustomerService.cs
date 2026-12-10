using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Models;
using SPASv1.Service.Rules;
using SPASv1.Domain.Parameter;
using SPASv1.Domain.Views;

namespace SPASv1.Service.Contracts
{
    public class CustomerService
    {
        private RepositoryUnit _repo;
        private CustomerRules _rules;
        private CustomerParams _params;

        public CustomerService()
        {
            _repo = new RepositoryUnit();
            _rules = new CustomerRules();
            _params = new CustomerParams();
        }

        public IList<qryAccountCodes> getDepartment()
        {
            return _repo.RefBranchRepository.GetAccountCodes();
        }

        public IList<RefBranch> getBranch()
        {
            return _repo.RefBranchRepository.GetBranch();
        }

        public IList<TblCustomer> getCustomer()
        {
            return _repo.TblCustomer.GetActiveCustomer();
        }

        public IList<TblCustomer> getVendorEmployee()
        {
            return _repo.TblCustomer.GetVendorEmployee();
        }

        public TblCustomer ReadCustomer(Object PrimaryKey)
        {
            return _repo.TblCustomer.Read(PrimaryKey);
        }

        public TblCustomer InsertNewCustomer(TblCustomer entity)
        {
            return _repo.TblCustomer.InsertCustomer(entity);
        }

        public void UpdateCustomer(TblCustomer entity)
        {
            _repo.TblCustomer.Update(entity);
        }

        public void DeleteCustomer(TblCustomer entity)
        {
            _repo.TblCustomer.DeactivateCustomer(entity);
        }

        #region Rules

        public bool CanSave(TblCustomer entity)
        {
            _params = new CustomerParams();
            _params.tblCustomer = entity;
            _params.ListTblCustomer = this.getCustomer();
            _params.ListRefDepartment = this.getDepartment();

            return _rules.CanCreate(_params);
        }

        public bool CanEdit(TblCustomer entity)
        {
            _params = new CustomerParams();
            _params.tblCustomer = entity;

            return _rules.CanUpdate(_params);
        }

        public bool CanDelete(TblCustomer entity)
        {
            _params = new CustomerParams();
            _params.tblCustomer = entity;

            return _rules.CanDelete(_params);
        }

        #endregion
    }
}
