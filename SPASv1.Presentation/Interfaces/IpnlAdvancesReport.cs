using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;

namespace SPASv1.Presentation.Interfaces
{
    public interface IpnlAdvancesReport
    {
        void GetMessage(object sender, ChangeEventArgs e);

        String LoadingMessage { set; }
        int LoadingValue { get; set; }
        String AdvancesTemplate { get; }
        String AdvancesOutput { get; }
        DateTime DateFrom { get; }
        DateTime DateTo { get; }
    }
}
