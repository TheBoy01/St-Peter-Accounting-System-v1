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
    public interface ISAMPView
    {
        List<string> BatchNoList { set; }
        int BGWorker_Percentage { get; set; }
        string BGWorker_Report_Message { set; }
        string APVNo { get; }
        decimal APV_Total_Amount { set; }
    }
}
