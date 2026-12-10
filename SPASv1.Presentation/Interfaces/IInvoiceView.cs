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
    public interface IInvoiceView : IReport
    { 
        void GetMessage(object sender, ChangeEventArgs e);

        IList<RefInvoiceType> RefInvoiceType { set; }
        IList<RefPaymentRequestType> RefPaymentRequestType { set; }
        IList<RefModulePayType> RefModulePayType { set; }
        IList<RefPaymentType> RefPaymentType { set; }
        IList<qryPaymentTypeBankAccounts> qryPaymentTypeBankAccounts { set; }

        qryGetInvoiceInfoByRef qryGetInvoiceInfoByRef { set; }
        qryAccountCodesByAccountDept qryInvoiceCOADtl { get; set; }
        qryGridInvoiceDtl qryGridInvoiceDetails { get; }
        qryTotalInvoiceDebitCredit qryTotalInvoiceDebitCredit { get; }
        qryCNAuthorizationAccount qryCNAuthorizationAccount { get; }
        qryInvoiceTransaction qryInvoiceTransaction { get; }
         
        TblInvoiceHdr TblInvoiceHdr { get; set; }
        TblPaymentRequestHdr TblPaymentRequestHdr { get; set; }
        RefCompany RefCompany { get; }
        TblUser User { get; }
        TblEmployee TblEmployee { get; }

        IList<qryRequestListByRefNo> qryRequestListByRefNo { set; }
        IList<TblInvoiceDtl> TblInvoiceDtl { get; set; }  
        IList<TblChartOfAccounts> TblChartOfAccounts { set; }
        IList<qryCSPList> qryCSPList { get; set; }

        IList<qryVendorLookUp> LookUpVendor { get; set; }
        IList<qryInvoiceVendorBankList> qryInvoiceVendorBankList { set; }
        IList<qryWithHoldingTax> qryWithHoldingTax { get; set; }
        IList<qryGetInvoiceRefCOA> qryGetInvoiceRefCOA { set; }
        IList<qryInvoiceLookUp> qryInvoiceLookUp { set; }
        IList<qryInvoiceVendorATC> qryInvoiceVendorATC { set; }
        IList<qryPayablesAccounts> qryPayablesAccounts { get; set; }
        IList<qryPostingInvoiceList> qryInvoiceList { set; }
        //IList<qryInvoiceBUHdr> qryInvoiceBUHdrs{ get; set; }
        IList<qryBatchLoaderContents> qryBatchLoaderList { get; set; }
        //IList<qryInvoiceBU_ExcelDetails_RF> qryInvoiceBU_ExcelDetails_RF { get; set; }
        IList<qryInvoiceBUHdr> qryInvoiceBUHdr { get; set; }
        IList<qryInvoiceBUDtl> qryInvoiceBUDtls { get; set; }
        IList<qryPaymentsListByBatch> qryPaymentsListByBatch { set; }
        IList<qryInvoice_TransStat> qryInvoice_TransStat { get; set; }
        IList<qryUserList> qryTransStat_UserList { set; }
        IList<qryTaxListingReport> qryTaxListingReport { get; set; }
        qryPayrollInfo qryPayrollInfo { get; set; }

        qryAccountCodesByAccountDept qryInvoice_CompanyMainCodes { set; }
        qryInvoiceWitholdingTax qryInvoiceWitholdingTax { get; }
        qryInvoicePosting qryInvoicePosting { get; }

        //List<string> FormOfPaymentList { set; }

        IList<qrySingleLoaderContents> qrySingleLoaderContents { get; set; }

        IList<rptAPVStatExcel> rptAPVStatExcel { get; set; }

        string PaymentRequestNo { get; set; }
        string ExcelDeptCode { get; set; }
        string EmpCode { get; }
        string VendorID { get;  set;}
        string _InvoiceNo { get; } 
        string VendorATC { get; }
        string VendorName { set; }
        string SourceFile { get; }
        string SelectedInvoiceParameter { get; }
        string ClickedBURefNo { get; }
        string FormOfPymntSelectedVal { get; }
        string BGUpload_Report_Message { set; }
        string InvoiceType { get; }
        string GeneratedBatchNo { get; set; }
        string PaymentStat { get;  }
        List<string> BatchNoList { get; set; }
        string BatchNo { get; }
        string SelectedPostingBatchNo { get; }
        string EmpID { get; }
        string OldCheckName { get; }
        List<qryUserList> AccountingUsernameList { set; }
        //List<qryVendorName> InvoiceTrans_VendorList { set; }
        string Upload_LoadingMessage { set; }
        string Posting_LoadingMessage { set; }
        string LookUp_LoadingMessage { set; }
        string SearchBy { get; }
        string SearchString { get; }
        List<string> PrintedInvoiceList { get; set; }
        string SelectedInvoiceTax { get; set; }
        string Created_InvoiceNo { get; set; }
        string SelectedClassID { get; }
        string SelectedPayrollNo { get; }
        List<string> InvoiceList_ForPosting { get; }
        string PRRefNo { get; set; }
        string UploadedRequestFileName { get; }
        string BatchLoader_AccountNo { get; }
        string NewTabSelected_InvoiceNo { get; }
        string SelectedPrepaymentExpAcctCode { get; }
        List<string> SelectedTrxInAPVBatch { get; }
        string SelectedBatchName { get; }
        string ROPTransmittalRpt_Path { get; }
        string CSVTransmittalRpt_Path { get; }
        string CSPTransmittalRpt_Path { get; }

        string ROPTransmittalRPT_Localpath { get; }
        string CSVTransmittalRPT_Localpath { get; }
        string CSPTransmittalRPT_Localpath { get; }

        string PR_FilesServerPath { get; }
        string APV_FilesServerPath { get; }
        string OnEditingAPVNo { get; }
        string APV_TransmittalServerPath { get; }
        string CABProcessSheetRpt_Path { get; }
        string CABProcessSheetRpt_Localpath { get; }
        string USBProcessSheet_Path { get; }
        string USBProcessSheet_Localpath { get; }
        string InvLOC_ProcessSheetRpt_Path { get; }
        string InvLOC_ProcSheet_LocalPath { get; }
        string InvLOC_AttachmentsPath { get; }
        string EndorsedDate { set; }
        string ExcelFile { get; }
        string APVAttachmentSheet_LocalPath { get; }
        string[] LoaderArray { get; }
        string LoaderTemplate_Path { get; }

        int FormOfPymntID { get; }
        int ClassID { get; }
        int BGUpload_Percentage { get; set; }
        int PBar_BatchUpload { set; }
        int Upload_LoadingValue { get; set; }
        int LookUp_LoadingValue { get; set; }
        int BatchLoader_PaymentType { get; }

        bool CanReadPayroll { get; set; }
        bool CanInsertToGrid { get; set; }
        bool CanUpdateDtlToGrid { get; set; }
        bool CanCreate { get; set; }
        bool CanRead { get; set; }
        bool CanDelete { get; set; }
        bool CanUpdate { get; set; }
        bool CanUpload { get; set; }
        bool IsAuthorized { get; set; }
        bool IsRF { get; set; }
        bool CanPrint { set; }
        bool CanPost { set; }
        bool CanEdit { set; }
        bool IsNoTransmittalReport { get; set; }
        bool HasMoreDecimal { set; }

        decimal Disbursement { set; }
        decimal AmountDue { get; }

        DateTime PostingDate { get; }
        DateTime NewTab_SelectedInvoiceDate { set; }
        DateTime BU_APVDate { get; }

        DataTable Dt { set; get; }
        DataTable DtExcelRpt { get; }

        List<TblBatchUploadInvoiceHdr> BatchInvoiceList { get; set; }
        List<string> PayeeList { set; }
        string TransStat_Payee { get; }

        qryGetRequestInfoCriteria qryGetRequestInfoCriteria { get; }

        IList<qryVoidAPV> qryVoidAPV { set; }
        qryVoidAPVCriteria qryVoidAPVCriteria { get; }

        List<string> InvoiceList_ForVoid { get; }
        bool CanVoid { set; }

        IList<qryPRUploadedBatch> TblUploadedPRBatch_List { set; }
        IList<qryPaymentDetails> qryPaymentDetails { set; }

        qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria { get; }

        IList<qryROPList> qryROPList { get; set; }
        IList<qryCSVList> qryCSVList { get; set; }
        IList<qryCABList> qryCABList { get; set; }
        IList<qryUSBList> qryUSBList { get; set; }
        IList<qryROPList> qryEROPList { get; set; }

        qryDataSource qryDataSource { set; }

        TblPrepaymentExpense TblPrepaymentExpense { get; }
    }
}
