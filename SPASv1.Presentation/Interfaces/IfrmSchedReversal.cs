using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.Models;

namespace SPASv1.Presentation.Interfaces
{
    public interface IfrmSchedReversal
    {
        void GetMessage(object sender, ChangeEventArgs e);

        TblJVReversal TblJVReversal { get; set; }
        String LoadingMessage { set; }
        int LoadingValue { get; set; }
    }
}
