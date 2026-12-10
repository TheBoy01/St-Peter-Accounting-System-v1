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
    public interface IPaymentRequestView : IReport
    {
        void GetMessage(object sender, ChangeEventArgs e);

        IList<RefPaymentRequestType> RefPaymentRequestType { set; }
        IList<RefPaymentRequestStatus> RefPaymentRequestStatus { set; }
        IList<TblChartOfAccountsDepartment> RefDepartment { set; }
        IList<qryVendorLookUp> LookUpVendor { get; set; }
        IList<qryDeptSegment> LookUpLocations { set; }
        IList<qryPaymentRequestList> qryRequestList { set; }
        IList<qryUploadedRequestList> qryUploadedRequestList { set; }
        IList<TblPaymentRequestDtl> TblPaymentRequestDtl { get; set; }
        IList<TblPaymentRequestHdr> TblPaymentRequestHdr { get; set; }
        IList<qryPRBatchUpload> qryExcelFileContent_PRBatchUpload { get; set; }
        qryReprintCriteria qryReprintCriteria { get; }

        TblAuthorizationHdr TblAuthorizationHdr { get; }


        qryChargeInfo qryChargeInfo { get; }
        qryRequestForm qryRequestForm { get; }
        qryRequestUpload qryRequestUpload { get; }
        qryPRBatchUpload qryPRBatchUpload { get; }
        qryRequestListCriteria qryRequestListCriteria { get; }
        IList<qryEncodedRequestList> qryEncodedRequestList { set; }
        IList<qryEncodedRequestList> qryEncodedRequestList_Reprint { set; }
        IList<qryBatchPaymentRequestList> qryBatchPaymentRequestList { set; }
        IList<qryUploadedRequestList> qryBatchPaymentRequestList_Reprint { set; }
        IList<qryPopupRequestList> qryPopupRequestList { set; }

        IList<RefPaymentRequestPurpose> RefPaymentRequestPurpose { set; }

        bool CanInsertToGrid { get; set; }
        bool CanCreate { get; set; }
        bool CanUpdate { get; set; }
        bool CanUpdateChargeInGrid { get; set; }
        bool IsDuplicated_Reference { get; set; }
        bool CanDelete { get; set; }
        bool CanUpload { set; }
        bool CanAuthorize { set; }

        string GeneratedRequestNo { get; set; }
        string EmpCode { get; }
        string RequestNo { get; }
        string DeptCode { get; set; }
        string InvoiceNo { set; }
        string PaymentNo { set; }
        string SelectedRequestNo { get; }
        string Reference { get; }
        string VendorID { get; }
        string SourceFile { get; }
        string PRStatus { get; }
        string SelectedPRBatchFileName { get; }
        string RequestNoList_ForPrinting { get; set; }
        string UploadedFileName { get; }
        string PR_Docs_ServerPath { get; }
        
        string SearchString { get; }
        string Search_Dtl_DeptDesc { set; }
        string LookUp_LoadingMessage { set; }
        string BGUpload_Report_Message { set; }
        //string Upload_LoadingMessage { set; }
        string PR_ScannedDocsPath { get; }
        string UserDeptCode { get; }
        string[] LoaderArray { get; }
        string LoaderTemplate_Path { get; }

        int BGUpload_Percentage { get; set; }
        int LookUp_LoadingValue { get; set; }
        int FileSize { get; }
        //int PBar_BatchUpload { set; }
        //int Upload_LoadingValue { get; set; }


        DateTime DueDate { get; }

        decimal SelectedChargeAmount { get; }

        DataTable Dt { set; get; }

        List<string> SelectedRequestToApproveList { get; }
        List<string> VendorATC { set; }
        List<string> EmailAttachmentsList { get; set; }

        RefCompany RefCompany { get; }
        TblEmployee TblEmployee { get; }

        List<char> CharList { get; }

    }
}
