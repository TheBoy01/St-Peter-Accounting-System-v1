using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenter;
using System.Data;

namespace SPASv1.Presentation.Interfaces
{
    public interface IpnlTFWithdrawalRpt
    {
        void GetMessage(object sender, ChangeEventArgs e);
        String LoadingMessage { set; }
        int LoadingValue { get; set; }
        TblUser tblUser { get; }
        DateTime StartDate { get; }
        DateTime EndDate { get; }
        String ReportPath { get; }
        Decimal TotalSaved { set; }
        IList<RefPaymentRequestType> ListRefPaymentRequestType { set; }
        DataTable DtTFDetails { get; set; }
    }
}
