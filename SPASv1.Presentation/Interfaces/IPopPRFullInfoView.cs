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
    public interface IPopPRFullInfoView
    {
        void GetMessage(object sender, ChangeEventArgs e);
        string Selected_RequestNo { get; }

        qryPopPRAuthInfo qryPopPRAuthInfo { set; }
        IList<qryPopPRAPVInfo> qryPopPRAPVInfo_List { set; }
        IList<qryPopPRPaymentInfo> qryPopPRPaymentInfo { set; }

        string BGWorker_Report_Message { set; }
        int BGWorker_Percentage { get; set; }


    }
}
