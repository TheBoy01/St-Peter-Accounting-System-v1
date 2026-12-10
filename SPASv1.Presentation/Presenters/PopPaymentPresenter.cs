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
    public class PopPaymentPresenter
    {
        IPopPaymentInfoView _IPopPaymentInfoView;
        private ServiceUnit _ServiceUnit;

        public PopPaymentPresenter(IPopPaymentInfoView IPopPaymentInfoView)
        {
            this._IPopPaymentInfoView = IPopPaymentInfoView;
            _ServiceUnit = new ServiceUnit();
            Change += IPopPaymentInfoView.GetMessage;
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



        public void GetPaymentHdrInfo()
        {
            try
            {
                _IPopPaymentInfoView.BGWorker_Report_Message = "Fetching Payment Header";
                _IPopPaymentInfoView.BGWorker_Percentage = 0;
                _IPopPaymentInfoView.qryPopPaymentInfoHdr = _ServiceUnit.PaymentService.PopPayment_GetPaymentHdrInfoByPaymentNo(_IPopPaymentInfoView.PaymentNumber);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);  
            }
        }

        public void GetPaymentDtlInfo()
        {
            try
            {
                _IPopPaymentInfoView.BGWorker_Report_Message = "Fetching Payment Detail";
                _IPopPaymentInfoView.BGWorker_Percentage = 0;
                _IPopPaymentInfoView.qryPopPaymentInfoDtl = _ServiceUnit.PaymentService.PopPayment_GetPaymentDtlInfoByPaymentNo(_IPopPaymentInfoView.PaymentNumber);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
            }
        }
    }
}
