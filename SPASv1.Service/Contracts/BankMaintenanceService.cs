using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Rules;
using SPASv1.Repository.Utility;
using System.Data;

namespace SPASv1.Service.Contracts
{
    public class BankMaintenanceService
    {
        RepositoryUnit _RepositoryUnit;
        ServiceUnit _ServiceUnit;

        public BankMaintenanceService()
        {
            _RepositoryUnit = new RepositoryUnit();
            _ServiceUnit = new ServiceUnit();
        }

        public IList<qryPLIBankMaintenanceList> GetBank_ByBankAccount(string BankAccountNo)
        {
            return _RepositoryUnit.RefBankAccountRepository.GetBank_ByBankAccount(BankAccountNo);
        }

        public List<RefBank> GetBankList()
        {
            return _RepositoryUnit.RefBankRepository.GetBankList();
        }

        public List<string> GetBankCurrencyList()
        {
            return _RepositoryUnit.RefBankCurrencyRepository.GetBankCurrencyList();
        }

        public List<string> GetBankAccountType()
        {
            return _RepositoryUnit.RefBankAccountRepository.GetBankAccountType();
        }

        public List<RefBankBranch> GetBankBranchCode(string BankCode)
        {
            return _RepositoryUnit.RefBankBranchRepository.GetBankBranchCode(BankCode);
        }

        public List<string> GetBankPaymentType()
        {
            return _RepositoryUnit.RefPaymentTypeRepository.GetBankPaymentType();
        }

        public List<string> GetBankFundTransferType()
        {
            return _RepositoryUnit.RefFundTypeRepository.GetBankFundTransferType();
        }


        public void Create_Bank(RefBankAccount refBank,RefBankAccount refBank_OldEntity, TblEmployee tblEmployee, RefCompany refCompany)
        {
            refBank.DeptCode = _RepositoryUnit.RefCompanyMainRepository.GetDeptCodeByCompanyCode(refCompany.CompanyCode);
            refBank.Active = true;
            refBank.StartDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            refBank.EndDate = Convert.ToDateTime("2030-12-31");
            refBank.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            refBank.AuditUser = tblEmployee.EmpCode;
            refBank.UploadStat = true;
            refBank.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            refBank.EditUser = tblEmployee.EmpCode;

            string _AccountNo = string.Empty;
            _AccountNo = _RepositoryUnit.RefBankAccountRepository.Search_ActiveAccountNo(refBank);

            if (string.IsNullOrWhiteSpace(_AccountNo) && string.IsNullOrEmpty(_AccountNo))
            {
                _RepositoryUnit.RefBankAccountRepository.Create_Bank(refBank);
            }
            else
            {
                _RepositoryUnit.RefBankAccountRepository.Activate_BankAccount(refBank,refBank_OldEntity,tblEmployee);
            }
        }

        public bool CanCreate(RefBankAccount refBankAccount)
        {
            PLIBankMaintenanceRules _PLIBankMaintenanceRules = new PLIBankMaintenanceRules();
            PLIBankMaintenanceParams _PLIBankMaintenanceParams = new PLIBankMaintenanceParams();

            _PLIBankMaintenanceParams.IsAlreadyEncoded = false;
            _PLIBankMaintenanceParams.IsCOANotExist = false;

            if (!string.IsNullOrEmpty(_RepositoryUnit.RefBankAccountRepository.GetAccountCodeByCode_AcctNo(refBankAccount.PaymentType,refBankAccount.AccountNo)))
            {
                _PLIBankMaintenanceParams.IsAlreadyEncoded = true;
            }

            if (string.IsNullOrEmpty(_RepositoryUnit.TblCOARepository.CheckAccountCode(refBankAccount.AccountCode)))
            {
                _PLIBankMaintenanceParams.IsCOANotExist = true;
            }

            return _PLIBankMaintenanceRules.CanCreate(_PLIBankMaintenanceParams); 
        }

        public void Update_Bank(RefBankAccount refBank_NewEntity,RefBankAccount refBank_OldEntity, TblEmployee tblEmployee, RefCompany refCompany)
        {
            refBank_NewEntity.DeptCode = _RepositoryUnit.RefCompanyMainRepository.GetDeptCodeByCompanyCode(refCompany.CompanyCode);
            refBank_NewEntity.Active = true;
            //refBank.StartDate = DateTime.Now;
            //refBank.EndDate = Convert.ToDateTime("2030-12-31");
            //refBank.UploadStat = true;
            refBank_NewEntity.EditDate = DateTime.Now;
            refBank_NewEntity.EditUser = tblEmployee.EmpCode;

            _RepositoryUnit.RefBankAccountRepository.Update_BankAccount(refBank_NewEntity, refBank_OldEntity);
        }

        public void Deactivate_BankAccount(RefBankAccount refBankAccount_newEntity, RefBankAccount refBankAccount_OldEntity, TblEmployee tblEmployee, RefCompany refCompany)
        {
            _RepositoryUnit.RefBankAccountRepository.Deactivate_BankAccount(refBankAccount_newEntity, refBankAccount_OldEntity, tblEmployee);
        }

        public void Activate_BankAccount(RefBankAccount refBankAccount_newEntity, RefBankAccount refBankAccount_OldEntity, TblEmployee tblEmployee, RefCompany refCompany)
        {
            _RepositoryUnit.RefBankAccountRepository.Activate_BankAccount(refBankAccount_newEntity, refBankAccount_OldEntity, tblEmployee);
        }

        public string GetClassIDByPaymentNo(string PaymentNo)
        {
            return _RepositoryUnit.RefPaymentRequestTypeRepository.GetRequestDesc(_RepositoryUnit.TblInvoiceHdrRepository.GetClassIDByInvoiceNo(_RepositoryUnit.TblPaymentHdrRepository.GetInvoiceNoByPaymentNo(PaymentNo)));
        }

        public bool CanUpdate(RefBankAccount NewrefBankAccount, RefBankAccount OldrefBankAccount)
        {
            PLIBankMaintenanceRules _PLIBankMaintenanceRules = new PLIBankMaintenanceRules();
            PLIBankMaintenanceParams _PLIBankMaintenanceParams = new PLIBankMaintenanceParams();

            int _PayType = _RepositoryUnit.RefPaymentTypeRepository.GetPayTypeByDesc(OldrefBankAccount.PaymentType);

            _PLIBankMaintenanceParams.IsAccountNoUsedInPostedPayment = false;
            _PLIBankMaintenanceParams.IsCOANotExist = false;

            if (!string.IsNullOrEmpty(_RepositoryUnit.TblPaymentHdrRepository.CheckPostedpayment(NewrefBankAccount.AccountNo, _PayType)))
            {
                if (OldrefBankAccount.AccountNo != NewrefBankAccount.AccountNo || OldrefBankAccount.PaymentType != NewrefBankAccount.PaymentType
                    || OldrefBankAccount.BankCode != NewrefBankAccount.BankCode)
                {
                    _PLIBankMaintenanceParams.IsAccountNoUsedInPostedPayment = true;
                }
            }

            if (string.IsNullOrEmpty(_RepositoryUnit.TblCOARepository.CheckAccountCode(NewrefBankAccount.AccountCode)))
            {
                _PLIBankMaintenanceParams.IsCOANotExist = true;
            }

            return _PLIBankMaintenanceRules.CanUpdate(_PLIBankMaintenanceParams); 
        }
    }
}
