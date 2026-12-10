using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using System.Data;

namespace SPASv1.Presentation.Interfaces
{
    public interface IPopPaymentInfoView
    {
        void GetMessage(object sender, ChangeEventArgs e);
        string PaymentNumber { get; }
        qryPopPaymentInfoHdr qryPopPaymentInfoHdr { set; }
        IList<qryPopPaymentInfoDtl> qryPopPaymentInfoDtl { set; }

        string BGWorker_Report_Message { set; }
        int BGWorker_Percentage { get; set; }

    }
}
