using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenter;

namespace SPASv1.Presentation.Interfaces
{
    public interface IBIRReportView
    {
        void GetMessage(object sender, ChangeEventArgs e);

        qryBIRReportCriteria qryBIRReportCriteria {get;}
        IList<qryBIR_InputTaxReport> qryBIR_InputTaxReport_List { get;  set; }
        int LoadingValue { get; set; }
        string LoadingMessage { set; }

    }
}
