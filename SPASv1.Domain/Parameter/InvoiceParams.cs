using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Views;
using SPASv1.Domain.Models;

namespace SPASv1.Domain.Parameter
{
    public class InvoiceParams
    {
        public qryGridInvoiceDtl qryGridInvoiceDetails { get; set; }

        public qryTotalInvoiceDebitCredit qryTotalInvoiceDebitCredit { get; set; }

        public TblInvoiceHdr TblInvoiceHdr { get; set; }

        public IList<TblInvoiceDtl> TblInvoiceDtlList { get; set; }

        public string CheckRefNo { get; set; }

        public qrySingleLoaderContents qryExcelFileContent { get; set; }

        public bool Check_AccountCode { get; set; }

        public qryInvoiceBUHdr qryInvoiceBUExcelDtls { get; set; }

        public string Check_BU_VendorATC { get; set; }

        public qryAccountCodesByAccountDept Check_BU_AccountsDeptCode { get; set; }

        public int ExcelRow { get; set; }

        public List<string> Duplicate { get; set; }

        public decimal AmountDue_BU { get; set; }

        public bool DuplicatedRefno { get; set; }

        public int DuplicatedRefNo_Row { get; set; }

        public int Payables { get; set; }

        public string InvoiceType { get; set; }

        public bool IsCheckNameValid { get; set; }

        public int CheckNameErrorRow { get; set; }

        public decimal DisbursementAmount { get; set; }

        public qryBatchLoaderContents qryBatchLoaderContents { get; set; }

        public qryInvoiceBU_ExcelDetails_RF qryInvoiceBU_ExcelDetails_RF { get; set; }

        public string Check_ClassIDDesc { get; set; }

        public bool IsVendorName_Provided { get; set; }

        public bool IsVendorID_Provided { get; set; } 

        public bool IsDebitCredit_Equal { get; set; }

        public string Check_VendorID { get; set; }

        public decimal AP_Total { get; set; }

        public decimal AP_Debit_Total { get; set; }

        public bool HasError { get; set; }

        public bool Is_Different_AP { get; set; }

        public bool IsLessThan_Date { get; set; }

        public bool IsValid_InvoiceDate { get; set; }

        public bool Check_DeptCode {get; set;}

        public bool IsInvalidMonth { get; set; }

        public bool IsPostedInv { get; set; }

        public bool IsPostedPmt { get; set; }

        public bool IsComputedDebitCredit_Equal { get; set; }

        public string SelectedInvoiceNo { get; set; }

        public List<string> ClassIDList { get; set; }

        public bool IsPaymentVoided { get; set; }

        public bool IsRefNoRepeated { get; set; }

        public bool IsDeptCodeNotFound { get; set; }

        public bool IsPayrollNoNotFound { get; set; }

        public bool IsPayrollNoHasUsed { get; set; }

        public List<string> PayrollAcctDeptCode { get; set; }

        public bool IsCompanyMainDeptCodeExists { get; set; }

        public bool HasSpecialChar { get; set; }

        public bool IsPurposeEmpty { get; set; }

        public bool IsAccountCodeNotExists { get; set; }

        public bool IsNoACTSetupOnVendor { get; set; }

        public bool IsVendorIDNotExists { get; set; }

        public bool IsDebitCreditNotEqualToAmount { get; set; }

        public bool HasNoDebitCredit { get; set; }

        public bool IsBankCodeNotExist { get; set; }

        public bool IsBankAcctNoEmpty { get; set; }

        public bool IsPrepaymentExpenseEmpty { get; set; }

        public bool IsNoDisbursementAmount { get; set; }

        public string acctcodenotexists { get; set; }

        public bool IsNoAPVDtl { get; set; }

        public bool IsPostingOnGoing { get; set; }

        public bool HasEditingAPV { get; set; }

        public bool HasPostingAccess { get; set; }

        public bool HasVoidingAccess { get; set; }

        public bool ReportNotAvailable { get; set; }

        public bool IsGrossNotEqual { get; set; }

        public bool HasAccountNo { get; set; }

        public string APVStatus { get; set; }

        public bool IsInvalidAcctCode { get; set; }

        public bool IsInvalidContactDetails { get; set; }

        public bool IsInvalidAmount { get; set; }

        public bool HasNegativeAmount { get; set; }

        public bool IsROPNoEmpty { get; set; }

        public bool IsInvalidROPSchedule { get; set; }

        public bool IsInvalidReleaseDate { get; set; }

        public bool HasZeroAmount { get; set; }

        public bool IsInvalidWreathAmount { get; set; }

        public bool IsInvalidDtlAmount { get; set; }

        public bool IsInvalidBranchAcctCode { get; set; }

        public bool IsBankAssignEmpty { get; set; }

        public bool IsEntryDoubleAmount { get; set; }

        public bool IsEntryZeroValue { get; set; }

        public bool IsAccountCodeEmpty { get; set; }

        public string IsVoidingInvalid { get; set; }
        public bool IsAttachmentEmpty { get; set; }
         
    }
}
