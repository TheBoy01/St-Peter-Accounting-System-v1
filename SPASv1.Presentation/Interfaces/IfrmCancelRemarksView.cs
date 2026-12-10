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
    public interface IfrmCancelRemarksView
    {
        void GetMessage(object sender, ChangeEventArgs e);

        bool CanCreate { get; set; }
        string Remarks { get; }
        TblCancellationRemarks TblCancellationRemarks { get; }
    }
}
