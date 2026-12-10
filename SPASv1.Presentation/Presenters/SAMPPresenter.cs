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
    public class SAMPPresenter
    {
        ISAMPView _ISAMPView;
        private ServiceUnit _ServiceUnit;

        public SAMPPresenter(ISAMPView ISAMPView)
        {
            this._ISAMPView = ISAMPView;
            _ServiceUnit = new ServiceUnit();
        }

        public void GetBatchNoList()
        {
            _ISAMPView.BGWorker_Report_Message = "Fetching Data";
            _ISAMPView.BatchNoList = _ServiceUnit.PaymentService.GetBatchNoList();
            _ISAMPView.BGWorker_Percentage = 100;
            _ISAMPView.BGWorker_Report_Message = "Fetching Done";
        }

        public void GetAPVDisbursementAmount()
        {
            _ISAMPView.APV_Total_Amount = _ServiceUnit.PaymentService.GetAPVDisbursementAmountByAPVNo(_ISAMPView.APVNo);
        }
    }
}
