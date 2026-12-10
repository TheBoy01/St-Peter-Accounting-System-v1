using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;

namespace SPASv1.Service.Rules
{
    public class PaymentRules : IRules<InvoiceParams>
    {
        PaymentService _PaymentService;

        public PaymentRules()
        {
            _PaymentService = new PaymentService();
        }

        public bool CanCreate(InvoiceParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanRead(InvoiceParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate(InvoiceParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanDelete(InvoiceParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdatePaymentListing(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            if (string.IsNullOrEmpty(_PaymentParams.ListingInvoiceNo))
            {
                throw new Exception("Invoice No is Empty.");
            }

            if (string.IsNullOrEmpty(_PaymentParams.AccountNumber))
            {
                throw new Exception("Account Number is Empty.");
            }

            if (_PaymentParams.PaymentID<=0 || _PaymentParams.PaymentID > 3)
            {
                 throw new Exception("Invalid Payment ID.");
            }

            return isvld;
        }



        public bool CanPostCV(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            //if (_PaymentParams.CVStat == "NEW")
            //{
            //     throw new Exception("Invoice has already Posted as PAID.");
            //}

            //if (string.IsNullOrEmpty(_PaymentParams.TransmittalTOP))
            //{
            //    throw new Exception("Form of Payment is Empty.");
            //}

            //if (string.IsNullOrEmpty(_PaymentParams.CVStat))
            //{
            //    throw new Exception("CV Invoice Status is Empty.");
            //}

            if (string.IsNullOrEmpty(_PaymentParams.SelectedInvoiceNo))
            {
                throw new Exception("Selected Invoice is Empty.");
            }

            return isvld;
        }

        public bool CanPostTransmittal(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            //if (_PaymentParams.InvoiceStat == "NEW")
            //{
            //    throw new Exception("Invoice is not Posted. Please call your administrator.");
            //}

            if (string.IsNullOrEmpty(_PaymentParams.TransmittalTOP))
            {
                throw new Exception("Form of Payment is Empty.");
            }

            if (string.IsNullOrEmpty(_PaymentParams.SelectedInvoiceNo))
            {
                throw new Exception("Selected Invoice is Empty.");
            }

            return isvld;
        }

        public bool CanPostCWS(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            //if (_PaymentParams.InvoiceStat == "NEW")
            //{
            //    throw new Exception("Invoice is not Posted. Please call your administrator.");
            //}

            if (string.IsNullOrEmpty(_PaymentParams.CWSTOP))
            {
                throw new Exception("Form of Payment is Empty.");
            }

            if (string.IsNullOrEmpty(_PaymentParams.SelectedInvoiceNo))
            {
                throw new Exception("Selected Invoice is Empty.");
            }

            return isvld;
        }

        public bool CanUpdateICR(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            if (string.IsNullOrEmpty(_PaymentParams.ICR_SelectedPaymentNo) && string.IsNullOrWhiteSpace(_PaymentParams.ICR_SelectedPaymentNo))
            {
                //isvld = false;
                throw new Exception("Payment Number not found");
            }

            if (_PaymentParams.ICR_PaymentStat == "POSTED PAYMENT")
            {
                throw new Exception("Payment Number is Posted");
            }

            //if (_PaymentParams.ICR_PaymentStat == "VOID")
            //{
            //    throw new Exception("Payment is VOIDED");
            //}

            return isvld;
        }



        public bool CanCreate_MISP(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            if (_PaymentParams.Different_VendorID)
            {
                throw new Exception("Invalid. You have selected a different Payee.");
            }

            if (_PaymentParams.Different_FOP)
            {
                throw new Exception("Invalid. You have selected a different Type Of Payment.");
            }

            if (!_PaymentParams.HasCheckName)
            {
                throw new Exception("Unable to Save. Selected Invoice with Vendor " + _PaymentParams.Payee_Name + " with Invoice No.: "+ _PaymentParams.SelectedInvoiceNo+" has no Cheque Name.");
            }

            if (_PaymentParams.IsAccountCodeNotExists)
            {
                throw new Exception("Unable to Save. Selected APV No.: " + _PaymentParams.SelectedInvoiceNo + " has an Invalid account code. Please contact your administrator.");
            }

            if (_PaymentParams.IsNoRemainingQty)
            {
                throw new Exception("Unable to Save. Selected APV No.: " + _PaymentParams.SelectedInvoiceNo + ". No series of check to use.");
            }

            if (_PaymentParams.IsCheckSeriesInsufficient)
            {
                throw new Exception("Unable to Save. Insufficient Quantity of available check series.");
            }
            //if (_PaymentParams.HasUnsentAdvise)
            //{
            //    throw new Exception("Unable to Save. Pending of Send Advise has detected.");
            //}

            return isvld;
        }

        public bool CanPrint_BDO(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            

            return isvld;
        }


        public bool CanPrint_UBP(PaymentParams _PaymentParams)
        {
            bool isvld = true;



            return isvld;
        }

        public bool CanPrint_PNB(PaymentParams _PaymentParams)
        {
            bool isvld = true;



            return isvld;
        }

        public bool CanPrint_CIB_BDO(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            //if (!_PaymentParams.VendorHas_AccountNo)
            //{
            //    throw new Exception("Selected Payment with Vendor " + _PaymentParams.Payee_Name + " DEFAULT Bank Account Number is  Required.");
            //}

            return isvld;
        }

        public bool CanPrint_CIB_UBP(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            //if (!_PaymentParams.VendorHas_AccountNo)
            //{
            //    throw new Exception("Selected Payment with Vendor " + _PaymentParams.Payee_Name + " DEFAULT  Bank Account Number is  Required.");
            //}

            return isvld;
        }
         
        public bool CanPost_Payment(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            if (_PaymentParams.IsCheckNull)
            {
                throw new Exception("Payment Number " + _PaymentParams.PaymentNumber + " Check Number is Required.");
            }

            if (_PaymentParams.IsInvalidDtlCount)
            {
                throw new Exception("Payment Number " + _PaymentParams.PaymentNumber + " has more than 2 Payments DTL.");
            }

            if (_PaymentParams.IsCheckNoUnprinted)
            {
                throw new Exception("Payment Number " + _PaymentParams.PaymentNumber + " is not yet Printed.");
            }

            if (_PaymentParams.IsChequeNotUpdated)
            {
                throw new Exception("Payment Number " + _PaymentParams.PaymentNumber + " CHEQUE is not yet Uploaded/Updated.");
            }

            //if (_PaymentParams.IsCheckNoNotEqualToPVNo)
            //{
                
            //}
             
            if (_PaymentParams.IsNoExpenseAcctCodePDC)
            {
                 throw new Exception("Payment Number " + _PaymentParams.PaymentNumber + " PDC has empty Expense Acct Code.");
            }

            if (!_PaymentParams.HasPostingAccess)
            {
                throw new Exception("Unable to post. You don't have access to POST.");
            }

            if (_PaymentParams.IsAPVNotYetPosted)
            {
                throw new Exception("Unable to post. APV is not yet Posted. Please call your administrator.");
            }

            if (_PaymentParams.IsSPGPaymentNotFound)
            {
                throw new Exception("Unable to post. All payment numbers in Batch : " + _PaymentParams.BatchNo + " should be selected to endorse in SPG.");
            }

            if (_PaymentParams.IsCollRptEmpty)
            {
                throw new Exception("Unable to post. Collection is not yet uploaded in batch/payment number of " + _PaymentParams.PaymentNumber + ".");
            }

            if (_PaymentParams.IsNotYetAdvised)
            {
                throw new Exception("Unable to post. Payment Number: " + _PaymentParams.PaymentNumber + " has not yet been sent an advice.");
            }

            //if (_PaymentParams.IsCompanyNameNotFound)
            //{
            //    throw new Exception("Unable to post. Company name is not found in payment number " + _PaymentParams.PaymentNumber + ".");
            //}

            //add checking for amount of csp collection upload vs payment hdr

            //if (_PaymentParams.IsInvalidMonth)
            //{
            //    throw new Exception("Invalid Posting Date");
            //}

            return isvld;
        }

        public bool CanSendEmail(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            if (!_PaymentParams.IsPaymentPosted)
            {
                throw new Exception("Payment is must be posted.");
            }

            if (_PaymentParams.IsInvalidVendorEmail)
            {
                 throw new Exception("Selected vendor has no Email setup.");
            }

            return isvld;
        }

        //add if no email error

        public bool CanPrint_Summary(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            if (!_PaymentParams.ICRSummaryHasRows)
            {
                throw new Exception("No Data/Details Found");
            } 

            return isvld;
        }

        public bool CanCreate_Transmittal(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            if (!_PaymentParams.VendorHas_AccountNo)
            {
                throw new Exception("Selected Invoice with Vendor " + _PaymentParams.Payee_Name + " \n DEFAULT  Bank Account Number is  Required.");
            }

            if (!_PaymentParams.HasCheckName)
            {
                throw new Exception("Unable to Save. Selected Invoice with Vendor " + _PaymentParams.Payee_Name + " with Invoice No.: " + _PaymentParams.SelectedInvoiceNo + " has no Cheque Name.");
            }

            if (_PaymentParams.IsAccountCodeNotExists)
            {
                throw new Exception("Unable to Save. Selected APV No.: " + _PaymentParams.SelectedInvoiceNo + " has an Invalid account code. Please contact your administrator.");
            }

            //if (_PaymentParams.HasUnsentAdvise)
            //{
            //    throw new Exception("Unable to Save. Pending of Send Advise has detected.");
            //}

            if (_PaymentParams.IsAmountAccumulated)
            {
                throw new Exception("Cannot insert more payments for APV: " + _PaymentParams.SelectedInvoiceNo + ". The amount has accumulated.");
            }

            return isvld;
        }

        public bool CanCreate_Payment_CWS(PaymentParams _PaymentParams)
        {
            bool isvld = true; 

            if (!_PaymentParams.HasCheckName)
            {
                throw new Exception("Unable to Save. Selected APV with Vendor " + _PaymentParams.Payee_Name + " with APV No.: " + _PaymentParams.SelectedInvoiceNo + " has no Cheque Name.");
            }

            if (_PaymentParams.IsAccountCodeNotExists)
            {
                throw new Exception("Unable to Save. Selected APV No.: " + _PaymentParams.SelectedInvoiceNo + " has an Invalid account code. Please contact your administrator.");
            }

            //if (_PaymentParams.IsNoRemainingQty)
            //{
            //    throw new Exception("Unable to Save. Selected APV No.: " + _PaymentParams.SelectedInvoiceNo + ". No series of check to use.");
            //}

            //if (_PaymentParams.IsCheckSeriesInsufficient)
            //{
            //    throw new Exception("Unable to Save. Insufficient Quantity of available check series.");
            //}

            //if (_PaymentParams.HasUnsentAdvise)
            //{
            //    throw new Exception("Unable to Save. Pending of Send Advise has detected.");
            //}

            if (_PaymentParams.IsAmountAccumulated)
            {
                throw new Exception("Cannot insert more payments for APV: " + _PaymentParams.SelectedInvoiceNo + ". The amount has accumulated.");
            }

            return isvld;
        }

        public bool CanCreate_Payment_CV(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            if (!_PaymentParams.HasCheckName)
            {
                throw new Exception("Unable to Save. Selected APV with Vendor " + _PaymentParams.Payee_Name + " with APV No.: " + _PaymentParams.SelectedInvoiceNo + " has no Cheque Name.");
            }

            if (_PaymentParams.IsAccountCodeNotExists)
            {
                throw new Exception("Unable to Save. Selected APV No.: " + _PaymentParams.SelectedInvoiceNo + " has an Invalid account code. Please contact your administrator.");
            }

            if (_PaymentParams.IsNoRemainingQty)
            {
                 throw new Exception("Unable to Save. Selected APV No.: " + _PaymentParams.SelectedInvoiceNo + ". No series of check to use.");
            }

            if (_PaymentParams.IsCheckSeriesInsufficient)
            {
                throw new Exception("Unable to Save. Insufficient Quantity of available check series.");
            }

            if (_PaymentParams.IsLastUsedChequeEmpty)
            {
                throw new Exception("Unable to Save. Last used check no. is empty.");
            }

            if (_PaymentParams.IsAmountAccumulated)
            {
                 throw new Exception("Cannot insert more payments for APV: " + _PaymentParams.SelectedInvoiceNo + ". The amount has accumulated.");
            }

            //if (_PaymentParams.HasUnsentAdvise)
            //{
            //    throw new Exception("Unable to Save. Pending of Send Advise    has detected.");
            //}

            return isvld;
        }

        public bool CanVoidPayment(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            //if (_PaymentParams.IsPaymentPosted)
            //{
            //    throw new Exception("Unable to Void. Selected Payment Number " + _PaymentParams.PaymentNumber + " has been Posted/Voided.");
            //}

            if (_PaymentParams.IsChequeNoImported)
            {
                throw new Exception("Cannot be Void. Selected Payment Number " + _PaymentParams.PaymentNumber + " has been imported/updated a Cheque No.");
            }

            if (!_PaymentParams.HasVoidingAccess)
            {
                throw new Exception("Unable to Void. You're not authorize to VOID this Payment.");
            }

            if (string.IsNullOrEmpty(_PaymentParams.Remarks) && _PaymentParams.CompanyCode.Equals("TSPLP"))
            {
                throw new Exception("Unable to Void. Remarks is empty.");
            }

            return isvld;
        }

        public bool CanReadFile(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            if (_PaymentParams.IsInvalidFileName)
            {
                throw new Exception("Filename is Invalid. You must put the BankCode first on filename. Ex: BDO_ICR.xls");
            } 

            return isvld;
        }


        public bool CanCreate_SIMP(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            if (_PaymentParams.IsAccountCodeNotExists)
            {
                throw new Exception("Unable to Save. Selected APV No. has an Invalid account code. Please contact your administrator.");
            }

            if (_PaymentParams.IsNoRemainingQty)
            {
                throw new Exception("Unable to Save. Selected APV No.: " + _PaymentParams.SelectedInvoiceNo + ". No series of check to use.");
            }

            if (_PaymentParams.IsCheckSeriesInsufficient)
            {
                throw new Exception("Unable to Save. Insufficient Quantity of available check series.");
            }

            //if (_PaymentParams.HasUnsentAdvise)
            //{
            //    throw new Exception("Unable to Save. Pending of Send Advise has detected.");
            //}

            return isvld;
        }


        public bool CanCreateChkHistory(PaymentParams _PaymentParams)
        {
            bool isvld = true;

            if (_PaymentParams.IsChkCriteriaEmpty)
            {
                throw new Exception("Unable to override. No Selected payment.");
            }

            //if (_PaymentParams.IsBankStatementNotUploaded)
            //{
            //    throw new Exception("Unable to override. Bank statement is not yet Uploaded.");
            //}

            if (_PaymentParams.IsNewCheckNoInvalid)
            {
                throw new Exception("Unable to override. New check no is invalid.");
            }
             
            return isvld;
        }

        public bool CanCreateSplitPayment(PaymentParams Entity)
        {
            bool _IsVld = true;

            if (!Utilities.Utility.IsValidEntity(Entity.qrySplitPayment_List))
            {
                _IsVld = false;
            }

            if (Entity.IsEmptyPayment)
            {
                throw new Exception("Unable to save. Please input payment.");
            }

            if (Entity.qrySplitPayment_List.Sum(a => a.Amount) > Entity.APVDisbAmt)
            {
                throw new Exception("Unable to save. Payment cannot be greater than the APV total amount.");
            }

            if (Entity.APVDisbAmt == Entity.qrySplitPayment_List.Sum(a => a.Amount))
            {
                if (Entity.IsNoBalance)
                {
                    throw new Exception("Unable to save. Payment must have a balance to save as Split Payment.");
                }
            }

            if (!Entity.IsNoBalance)
            {
                if (Entity.qrySplitPayment_List.Sum(a => a.Amount) > Entity.APVBalance)
                {
                    throw new Exception("Unable to save. Input amount should be less or equal with the current balance.");
                }
            }

            return _IsVld;
        }

        public bool CanUploadICR(PaymentParams _PaymentParams)
        {
            bool _IsVld = true;

            if (_PaymentParams.HasDoublePayment)
            {
                throw new Exception("Cannot insert more payments for APV: " + _PaymentParams.SelectedInvoiceNo + ". The amount has accumulated.");
            }

            return _IsVld;
        }


        public bool CanCreateRemarks(PaymentParams Entity)
        {
            bool IsVld = true;

            if (string.IsNullOrEmpty(Entity.Remarks))
            {
                throw new Exception("Unable to cancel. Remarks is empty.");
            }

            return IsVld;
        }
    }
}
