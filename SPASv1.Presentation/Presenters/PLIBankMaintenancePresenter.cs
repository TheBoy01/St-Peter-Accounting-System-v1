using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;

namespace SPASv1.Presentation.Presenters
{
    public class PLIBankMaintenancePresenter
    {
        IPLIBankMaintenanceView _IPLIBankMaintenanceView;
        private ServiceUnit _ServiceUnit;

        public PLIBankMaintenancePresenter(IPLIBankMaintenanceView IPLIBankMaintenanceView)
        {
            this._IPLIBankMaintenanceView = IPLIBankMaintenanceView;
            _ServiceUnit = new ServiceUnit();
            Change += IPLIBankMaintenanceView.GetMessage;
        }

        private event EventHandler<ChangeEventArgs> Change;

        private void OnChange(ChangeEventArgs e)
        {
            if (Change != null)
            {
                Change(this, e);
            }
        }

        private void NotifyInterface(string message, bool success)
        {
            OnChange(new ChangeEventArgs { Message = message, Success = success });
        }

        public void GetBank_ByBankAccount()
        {
            _IPLIBankMaintenanceView.LookUp_LoadingMessage = "Fetching Data";
            _IPLIBankMaintenanceView.qryPLIBankMaintenanceList = _ServiceUnit.BankMaintenanceService.GetBank_ByBankAccount(_IPLIBankMaintenanceView.BankAccountNo);
            _IPLIBankMaintenanceView.LookUp_LoadingValue = 100;
            _IPLIBankMaintenanceView.LookUp_LoadingMessage = "Fetching Finish";
        }

        public void GetBankList()
        {
            _IPLIBankMaintenanceView.BankList = _ServiceUnit.BankMaintenanceService.GetBankList();
        }

        public void GetBankCurrencyList()
        {
            _IPLIBankMaintenanceView.CurrencyList = _ServiceUnit.BankMaintenanceService.GetBankCurrencyList();
        }

        public void GetBankAccountType()
        {
            _IPLIBankMaintenanceView.BankAccountType = _ServiceUnit.BankMaintenanceService.GetBankAccountType();
        }

        public void GetBankBranchCode()
        {
            _IPLIBankMaintenanceView.BranchCode = _ServiceUnit.BankMaintenanceService.GetBankBranchCode(_IPLIBankMaintenanceView.BankCode);
        }

        public void GetBankPaymentType()
        {
            _IPLIBankMaintenanceView.PaymentType = _ServiceUnit.BankMaintenanceService.GetBankPaymentType();
        }

        public void GetBankFundTransferType()
        {
            _IPLIBankMaintenanceView.FundTransferType = _ServiceUnit.BankMaintenanceService.GetBankFundTransferType();
        }

        public void CanCreate()
        {
            try
            {
                _IPLIBankMaintenanceView.LookUp_LoadingMessage = "Checking New Bank Info";
                _IPLIBankMaintenanceView.CanCreate = _ServiceUnit.BankMaintenanceService.CanCreate(_IPLIBankMaintenanceView.NewBankInfo);
            }
            catch (Exception ex)
            {
                _IPLIBankMaintenanceView.CanCreate = false; 
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void Create()
        {
            _IPLIBankMaintenanceView.LookUp_LoadingMessage = "Creating Bank";
            _ServiceUnit.BankMaintenanceService.Create_Bank(_IPLIBankMaintenanceView.NewBankInfo, _IPLIBankMaintenanceView.OldBankInfo,
                                                            _IPLIBankMaintenanceView.TblEmployee, _IPLIBankMaintenanceView.RefCompany);
            _IPLIBankMaintenanceView.LookUp_LoadingValue = 100;
            _IPLIBankMaintenanceView.LookUp_LoadingMessage = "Bank Created";
        }

        public void Update()
        {
            _IPLIBankMaintenanceView.LookUp_LoadingMessage = "Updating Bank";
            _ServiceUnit.BankMaintenanceService.Update_Bank(_IPLIBankMaintenanceView.NewBankInfo, _IPLIBankMaintenanceView.OldBankInfo,
                                                            _IPLIBankMaintenanceView.TblEmployee, _IPLIBankMaintenanceView.RefCompany);
            _IPLIBankMaintenanceView.LookUp_LoadingValue = 100;
            _IPLIBankMaintenanceView.LookUp_LoadingMessage = "Bank Updated";
        }

        public void Delete()
        {
            _IPLIBankMaintenanceView.LookUp_LoadingMessage = "Deactivating Bank Account";
            _ServiceUnit.BankMaintenanceService.Deactivate_BankAccount(_IPLIBankMaintenanceView.NewBankInfo, _IPLIBankMaintenanceView.OldBankInfo,
                                                            _IPLIBankMaintenanceView.TblEmployee, _IPLIBankMaintenanceView.RefCompany);
            _IPLIBankMaintenanceView.LookUp_LoadingValue = 100;
            _IPLIBankMaintenanceView.LookUp_LoadingMessage = "Bank Account Deactivated";
        }

        public void CanUpdate()
        {
            try
            {
                _IPLIBankMaintenanceView.LookUp_LoadingMessage = "Checking New Bank Info";
                _IPLIBankMaintenanceView.CanUpdate = _ServiceUnit.BankMaintenanceService.CanUpdate(_IPLIBankMaintenanceView.NewBankInfo, _IPLIBankMaintenanceView.OldBankInfo);
            }
            catch (Exception ex)
            {
                _IPLIBankMaintenanceView.CanUpdate = false;
                this.NotifyInterface(ex.Message, false);
            }
        }
    }
}
