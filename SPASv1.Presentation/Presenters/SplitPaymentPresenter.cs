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
    public class SplitPaymentPresenter
    {
        ISplitPaymentView _ISplitPaymentView;
        private ServiceUnit _ServiceUnit;

        public SplitPaymentPresenter(ISplitPaymentView ISplitPaymentView)
        {
            this._ISplitPaymentView = ISplitPaymentView;
            _ServiceUnit = new ServiceUnit();
            Change += ISplitPaymentView.GetMessage;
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

        public void LoadReference()
        {
            _ISplitPaymentView.BGWorker_Report_Message = "Fetching Data";
            _ISplitPaymentView.BGWorker_Percentage = 0;
            _ISplitPaymentView.BatchNoList = _ServiceUnit.PaymentService.GetBatchNoList();
            _ISplitPaymentView.APVTotalAmountDue = _ServiceUnit.PaymentService.GetInvDisbursementAmountByInvoiceNo(_ISplitPaymentView.APVNo);
            _ISplitPaymentView.APVBalance = _ServiceUnit.PaymentService.GetAPVBalanceByAPVNo(_ISplitPaymentView.APVNo);
        }

        public void CanCreate()
        {
            try
            {
                _ISplitPaymentView.CanCreate = _ServiceUnit.PaymentService.CanCreateSplitPayment(_ISplitPaymentView.APVNo,_ISplitPaymentView.qrySplitPayment_List);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _ISplitPaymentView.CanCreate = false;
            }
        }

        public void Create()
        {
            try
            {
                switch (_ISplitPaymentView.BatchNo)
                {
                    case "NEW":
                        _ISplitPaymentView.BatchNo = _ServiceUnit.PaymentService.CreateBatch();
                        break;
                } 
                _ServiceUnit.PaymentService.CreateSplitPayment(_ISplitPaymentView.BatchNo,_ISplitPaymentView.APVNo, _ISplitPaymentView.qrySplitPayment_List, _ISplitPaymentView.EmpCode);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _ISplitPaymentView.CanCreate = false;
            }
        }
    }
}
