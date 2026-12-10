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
    public interface IPaymentView : IReport
    {
        void GetMessage(object sender, ChangeEventArgs e);
        IList<qryPaymentTypeBankAccounts> qryPaymentTypeBankAccounts { set; }
        IList<RefPaymentRequestType> RefPaymentRequestType { set; }
        IList<qryPaymentListingList> qryPaymentListingList { set; }
        IList<RefPaymentType> RefPaymentType { set; }
        string Listing_AccountNumber { get; }
        int Listing_PaymentTypeID { get;}
        bool CanUpdate { get; set; }
        string ListingInvoiceNo { get; }
        IList<qryPaymentTypeBankAccounts> qryCVFOP { set; }
        IList<qryPostedInvoiceList> qryCVInvoiceList { set; }
        string CVFOP { get; }
        string SelectedInvoiceNo { get; }
        bool CanPost { get; set; }
        //string InvoiceStat { get; }
        string BatchNo { get; set; }
        string EmpCode { get; }
        string PaymentNo { get; set; }
        IList<qryPaymentPrintingList> qryPaymentPrintingList { set; }
        string SelectedPaymentNo { get; }
        TblEmployee _TblEmployee { get; }
        RefCompany _RefCompany { get; }
        List<string> SelectedPaymentList { get; }
        List<qryPaymentsListByBatch> PaymentsListByBatch { set; }
        List<qryPaymentsList> qryPaymentsList { set; }
        string TransmittalFOP { get; }
        string CWSTOP { get; }
        string PrintingBankCode { get;set; }
        string Printing_AccountNo { get; }
        int Printing_TOP { get; }
        List<qryPaymentDtl_UBP> qryPaymentDtl_UBP { set; }
        int SelectedPaymentType { get; }
        string SelectedBatchNo { get; }  
        string RequestStat { get; }
        bool IsMISPSelected { get; }
        bool Posting_IsMISPSelected { get; }
        qryListing qryListing { get; }
        string LookUp_LoadingMessage { set; }
        int LookUp_LoadingValue { get; set; }
        string Upload_LoadingMessage { set; }
        int Upload_LoadingValue { get; set; }
        qryPaymentsTransactionCriteria qryPaymentsTransactionCriteria { get; }
        qryPaymentPrinting qryPaymentPrinting { get; }
        IList<qryPaymentTypeBankAccounts> qryPaymentPrint_ByDate { set; }
        DateTime Printing_PaymentDate { get; }
        string SelectedBatchNo_ForTransmittalRpt { get; }
        qryPaymentInquiryCriteria qryPaymentInquiryCriteria {get; }
        IList<qryPaymentInquiry> qryPaymentInquiry_List { set;}
        IList<qryVendorIDAndName> qryVendorInfo { set; }
        IList<qrySIMP> qrySIMP_VendorList { get; }
        List<string> SelectedInvoiceInGrid { get; }
        bool CanCreate { set; }
        string SIMPVendorID { get; }
        bool CanPrint { set; }
        IList<qryPaymentPrintingList> SelectedPaymentList_ForPrinting { get; }
        StringBuilder TextFile_Content { set; }
        string _Transmittal_ReportPath { get; }
        string _Transmittal_ReportPath_Template { get; }
        string Printing_selected_TOP_CompanyBankAccount { get; }
        DateTime PaymentDate { get; }
        string Selected_BatchNo_SAMP { get; }
        bool CanSend_Email { set; }
        List<string> BatchNo_List { set; }
        IList<qryICR_DailySummary> qryICR_DailySummary { get; set; }
        qryICR_DailySummaryCriteria qryICR_DailySummaryCriteria { get; }
        string DailyICRSummary_Template_Report_Path { get; }
        string DailyICRSummary_SavePath { get; }
        qryPaymentCancelationCriteria qryPaymentCancelationCriteria { get; }
        IList<qryPaymentCancellation> qryPaymentCancellation { set; }
        bool CanVoid { set; }
        string _PNBInstaPay_Template_ReportPath { get; }
        string CIBCheckNo { get; }
        string ExcelFile { get; }
        string RemarksCancellation { get; }
    }
}
