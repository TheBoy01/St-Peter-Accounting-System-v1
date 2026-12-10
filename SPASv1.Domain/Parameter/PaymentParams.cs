using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views; 

namespace SPASv1.Domain.Parameter
{
    public class PaymentParams
    {
        public string ListingInvoiceNo { get; set; }

        public string AccountNumber { get; set; }

        public int PaymentID { get; set; }

        public string CVTOP { get; set; }

        public string CVStat { get; set; }

        public string SelectedInvoiceNo { get; set; }

        public string InvoiceStat { get; set; }

        //public string CheckCVPayment { get; set; }

        public string TransmittalTOP { get; set; }

        public string CWSTOP { get; set; }

        public string ICR_PaymentStat { get; set; }

        public string ICR_SelectedPaymentNo { get; set; }

        public bool Different_FOP { get; set; }

        public bool Different_VendorID { get; set; }

        public qryPaymentPrintingList SelectedPayment_ForPrinting { get; set; }

        public bool VendorHas_AccountNo { get; set; }

        public string Payee_Name { get; set; }

        public string PaymentNumber { get; set; }

        public bool IsCheckNull { get; set; }

        public bool IsPaymentPosted { get; set; }

        public bool IsInvalidVendorEmail { get; set; }

        public bool ICRSummaryHasRows { get; set; }

        public bool HasCheckName { get; set; }

        public bool IsInvalidMonth { get; set; }

        public bool IsInvalidFileName { get; set; }

        public bool IsInvalidDtlCount { get; set; }

        public bool IsCheckNoUnprinted { get; set; }

        public bool IsAccountCodeNotExists { get; set; }

        public bool IsChequeNoImported { get; set; }

        public bool IsChequeNotUpdated { get; set; }

        public bool IsNotAuthorizedToVoid { get; set; }

        public bool IsCheckNoNotUnique { get; set; }

        public bool IsCheckNoNotEqualToPVNo { get; set; }

        public bool IsNoExpenseAcctCodePDC { get; set; }

        public bool IsNoRemainingQty { get; set; }

        public bool IsCheckSeriesInsufficient { get; set; }

        public bool IsChkCriteriaEmpty { get; set; }

        public bool IsBankStatementNotUploaded { get; set; }

        public bool IsNewCheckNoInvalid { get; set; }

        public bool HasPostingAccess { get; set; }

        public bool HasVoidingAccess { get; set; }

        public bool HasUnsentAdvise { get; set; }

        public bool IsEmptyPayment { get; set; }

        public IList<qrySplitPayment> qrySplitPayment_List { get; set; }

        public decimal APVDisbAmt { get; set; }

        public decimal APVBalance { get; set; }

        public bool IsNoBalance { get; set; }

        public bool IsAPVNotYetPosted { get; set; }

        public bool IsCollRptEmpty { get; set; }

        public bool IsCompanyNameNotFound { get; set; }

        public bool IsLastUsedChequeEmpty { get; set; }

        public bool IsSPGPaymentNotFound { get; set; }
        public string BatchNo { get; set; }
        public bool IsAmountAccumulated { get; set; }
        public bool IsNotYetAdvised { get; set; }

        public bool HasDoublePayment { get; set; }
        public string SelectedPaymentNo { get; set; }
        public string Remarks { get; set; }
        public string CompanyCode { get; set; }
    }
}
