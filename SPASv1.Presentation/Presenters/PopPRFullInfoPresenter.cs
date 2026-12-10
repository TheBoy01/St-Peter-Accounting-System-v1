using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;
using System.Data;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using Microsoft.VisualBasic;
using System.IO;
 
namespace SPASv1.Presentation.Presenters
{
    public class PopPRFullInfoPresenter 
    {
        IPopPRFullInfoView _IPopPRFullInfoView;
        private ServiceUnit _ServiceUnit;

        public PopPRFullInfoPresenter(IPopPRFullInfoView IPopPRFullInfoView)
        {
            this._IPopPRFullInfoView = IPopPRFullInfoView;
            _ServiceUnit = new ServiceUnit();
            Change += IPopPRFullInfoView.GetMessage;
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

        public void GetFullPaymentInfo()
        {
            _IPopPRFullInfoView.BGWorker_Percentage = 0;
            _IPopPRFullInfoView.BGWorker_Report_Message = "Fetching Authorization";
            _IPopPRFullInfoView.qryPopPRAuthInfo = _ServiceUnit.PaymentRequestService.GetPopPRAuthInfoByRefandVendorID(_IPopPRFullInfoView.Selected_RequestNo);

            string _InvoiceNo = string.Empty;
            _IPopPRFullInfoView.BGWorker_Percentage = 0;
            _IPopPRFullInfoView.BGWorker_Report_Message = "Fetching APV";
            _InvoiceNo = _ServiceUnit.PaymentRequestService.GetInvoiceNoByRequestNo(_IPopPRFullInfoView.Selected_RequestNo);
            _IPopPRFullInfoView.qryPopPRAPVInfo_List = _ServiceUnit.PaymentRequestService.GetPopPRAPVInfoByInvoiceNo(_InvoiceNo);

            string _PaymentNo = string.Empty;
            _IPopPRFullInfoView.BGWorker_Percentage = 0;
            _IPopPRFullInfoView.BGWorker_Report_Message = "Fetching Payment";
            //_PaymentNo = _ServiceUnit.PaymentRequestService.GetPaymentNoByInvoiceNo(_InvoiceNo);
            _IPopPRFullInfoView.qryPopPRPaymentInfo = _ServiceUnit.PaymentRequestService.GetPopPRPaymentInfoByInvoiceNo(_InvoiceNo);
        }
    }
}
