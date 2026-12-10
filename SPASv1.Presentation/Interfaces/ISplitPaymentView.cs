using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.Views;

namespace SPASv1.Presentation.Interfaces
{
    public interface ISplitPaymentView
    {
        void GetMessage(object sender, ChangeEventArgs e);
        decimal APVTotalAmountDue { get; set; }
        decimal APVBalance { set; }
        List<string> BatchNoList { set; }
        int BGWorker_Percentage { get; set; }
        string BGWorker_Report_Message { set; }
        string APVNo { get; }
        IList<qrySplitPayment> qrySplitPayment_List { get; }
        bool CanCreate { get; set; }
        string EmpCode { get; }
        string BatchNo { get; set; }
    }
}
