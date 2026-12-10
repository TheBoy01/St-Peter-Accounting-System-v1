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
    public interface IPDCView : IReport
    {
        void GetMessage(object sender, ChangeEventArgs e);
         
        IList<qryPostedInvoiceList> qryPostedInvoiceList { set; }
        qryPDCInfos qrySIMPInfos { get; }
        IList<qryISIMP_Grid_Info> qryISIMP_MPSI_PaymentList { get; set; }
        IList<qryVendorIDAndName> VendorList { set; }
        bool CanCreate { get; set; }
        bool IsCheckNameChanged { set; }
        bool IsAuthorized { get; set; }
        decimal GridTotalAmount { get; }
        qryCNAuthorizationAccount qryCNAuthorizationAccount { get; }
        string EmpCode { get; }
        string EmpID { get; }
        int BGWorker_Percentage { get; set; }
        string BGWorker_Report_Message { set; }
        string GeneratedBatchNo { get; set; }
        string GeneratedPaymentNo { get; set; }
        string PRStat { get; }
        string PrintPaymentNoList { get; }
        TblEmployee TblEmployee { get; }
        RefCompany RefCompany { get; }
        string LookUp_LoadingMessage { set; }
        int LookUp_LoadingValue { get; set; }
        qryPDCCriteria qryPDCCriteria { get; }
    }
}
