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
    public interface IChequeAssignView
    {
        void GetMessage(object sender, ChangeEventArgs e);

        string BankAcctNo { get; }
        string TypeOfPayment { get; }
        string EmpCode { get; }
        string TaskLoadingMsg { set; }
        string ExcelPath { get; }

        IList<qryAssignCheck> qryBankinfoList { set; }
        IList<TblAssignCheck> TblAssignCheck_List { set; }
        IList<TblCheckTracking> TblCheckTracking_List { get; set; }

        TblEmployee TblEmployee { get; }
        TblUser TblUser { get; }
        RefCompany RefCompany { get; }

        qryNewAssignCheck qryNewAssignCheck { get; }

        bool CanCreate { get; set; }
        bool CanUpload { get; set; }

        int TaskLoadingValue { get; set; }
        int PaymentNoUploaded { set; }
        int TrackingNoUploaded { set; }


    }
}
