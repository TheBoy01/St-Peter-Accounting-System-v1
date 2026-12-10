using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;
using System.Data;
using SPASv1.Domain.Views;

namespace SPASv1.Presentation.Presenters
{
    public class MISPPresenter
    {

        IMISPView _IMISPView;
        private ServiceUnit _ServiceUnit;

        public MISPPresenter(IMISPView IMISPView)
        {
            this._IMISPView = IMISPView;
            _ServiceUnit = new ServiceUnit();
            Change += IMISPView.GetMessage;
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

        public void readCompanyPaymentsBankAccounts()
        {
            _IMISPView.qryPaymentTypeBankAccounts = _ServiceUnit.MISPService.readCompanyPaymentsBankAccounts();
        }

        public void GetMISP_InvoiceList()
        {
            _IMISPView.qryMISP_InvoiceList = _ServiceUnit.MISPService.GetMISP_InvoiceList();
        }

        public void GetInvoiceVendorList()
        {
            _IMISPView.qryVendorIDAndName = _ServiceUnit.MISPService.GetInvoiceVendorList();
        }


        public void CanCreate()
        {
            try
            {
                _IMISPView.CanCreate = _ServiceUnit.MISPService.CanCreate(_IMISPView.CheckName,_IMISPView.CheckDate,_IMISPView.TotalCheckedRows);
            }
            catch (Exception e)
            {
               this.NotifyInterface(e.Message, false);
               _IMISPView.CanCreate = false;
            }
        }

        public void CreatePayment()
        {
            _IMISPView.PaymentNumber = _ServiceUnit.MISPService.CreatePayment(_IMISPView.tblPaymentHdr,_IMISPView.FOP,_IMISPView.qryMISP_InvoiceList);
        }

        public void readRefPaymentTypeList()
        {
            _IMISPView.RefPaymentType = _ServiceUnit.MISPService.readRefPaymentTypeList();
        }

        public void CanProcess()
        {
            try
            {
                _IMISPView.CanProcess = _ServiceUnit.MISPService.CanProcess(_IMISPView.TotalCheckedRows, _IMISPView.qryMISP_InvoiceList);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IMISPView.CanProcess = false;
            }
            
        }

        //public void CreateMISP()
        //{
        //    _ServiceUnit.MISPService.CreateMISP(_IMISPView.SelectedInvoiceInGrid,_IMISPView.PaymentNumber);
        //}

        public void AuthorizeCheckName()
        {
            try
            {
                _IMISPView.IsAuthorizedCN = _ServiceUnit.MISPService.AuthorizeCheckName(_IMISPView.qryCNAuthorizationAccount, _IMISPView.EmpID);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IMISPView.IsAuthorizedCN = false;
            }
        }

        public void InsertAuthorization()
        {
            _ServiceUnit.MISPService.CreateAuthorization(_IMISPView.qryMISP_InvoiceList, _IMISPView.EmpID, _IMISPView.CheckName);
        }

        public void UpdatePRStat()
        {
            _ServiceUnit.MISPService.UpdatePRStat(_IMISPView.PRStat,_IMISPView.qryMISP_InvoiceList, _IMISPView.EmpCode);
        }
    }
}
