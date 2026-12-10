using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using System.Data;
using SPASv1.Domain.LookUps;

namespace SPASv1.Presentation.Interfaces
{
    public interface IMISPView
    {
        void GetMessage(object sender, ChangeEventArgs e);

        IList<qryPaymentTypeBankAccounts> qryPaymentTypeBankAccounts { set; }
        IList<qryMISP_InvoiceList> qryMISP_InvoiceList { get; set; }
        IList<qryVendorIDAndName> qryVendorIDAndName { set; }
        IList<RefPaymentType> RefPaymentType { set; }

        bool CanCreate { get; set; }
        bool CanProcess { get; set; }
        bool IsAuthorizedCN { get; set; }

        string PaymentNumber { get; set; }
        string CheckName { get; }
        string EmpID { get; }
        string EmpCode { get; }
        string PRStat { get; }

        int FOP { get; }
        DateTime CheckDate { get; }

        int TotalCheckedRows { get; }

        tblPaymentHdr tblPaymentHdr { get; set; }

        qryCNAuthorizationAccount qryCNAuthorizationAccount { get; }
    }
}
