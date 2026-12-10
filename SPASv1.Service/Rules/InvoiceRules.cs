using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;

namespace SPASv1.Service.Rules
{
    public class InvoiceRules : IRules<InvoiceParams>
    {
        ServiceUnit _ServiceUnit;

        public InvoiceRules()
        {
            _ServiceUnit = new ServiceUnit();
        } 

        public bool CanInsertToGrid(InvoiceParams Entity)
        {
            bool isvld = true;

            if (!Utilities.Utility.IsValidEntity(Entity.qryGridInvoiceDetails))
            {
                isvld = false;
            }

            //if (string.IsNullOrEmpty(Entity.qryGridInvoiceDetails.AccountCode))
            //{
            //    throw new Exception("Incorrect Account Code.");
            //}

            if (Entity.qryGridInvoiceDetails.Debit <= 0 && Entity.qryGridInvoiceDetails.Credit <= 0)
            {
                throw new Exception("Debit or Credit must have their value.");
            }

            return isvld;
        }

        public bool CanCreate(InvoiceParams entity)
        {
            bool isvld = true;

            if (!Utilities.Utility.IsValidEntity(entity.TblInvoiceHdr))
            {
                isvld = false;
            }

            if (!string.IsNullOrEmpty(entity.TblInvoiceHdr.InvoiceNo))
            {
                throw new Exception("Unable to process. Reference is already saved.");
            }
             
            if (entity.qryTotalInvoiceDebitCredit.TotalCredit != entity.TblInvoiceHdr.AmountDue || entity.qryTotalInvoiceDebitCredit.TotalDebit != entity.TblInvoiceHdr.AmountDue)
            {
                throw new Exception("Unable to process. Debit and Credit must be equal to Amount Due.");
            }

            if (entity.TblInvoiceHdr.PaymentType == 0 || entity.TblInvoiceHdr.AccountNumber == "Empty")
            {
                throw new Exception("Unable to process. Type of Payment is required.");
            } 

            //if (Math.Round(entity.TblInvoiceHdr.Disbursement,2) != Math.Round(entity.AP_Total,2))
            if (string.Format("{0:0#,0.##}", entity.TblInvoiceHdr.Disbursement) != string.Format("{0:0#,0.##}", entity.AP_Total))
            {
                 throw new Exception("Unable to process. Total Payables are not equal to Disbursement");
            }

            if (entity.InvoiceType == "PR")
            {
                if (string.IsNullOrEmpty(entity.CheckRefNo) && string.IsNullOrWhiteSpace(entity.CheckRefNo))
                {
                    throw new Exception("Unable to process. Reference No. not found in Payment Request Table. Please use the correct Reference No.");
                }
            }

            if (entity.Is_Different_AP)
            {
                throw new Exception("Unable to process. Different Accounts Payable with Credit value is not valid.");
            }

            if (entity.IsPurposeEmpty)
            {
                throw new Exception("Purpose is empty.");
            }

            //if (entity.IsAccountCodeNotExists)
            //{
            //    throw new Exception("Unable to save. Entered account code does not exist.");
            //}

            if (entity.IsNoACTSetupOnVendor)
            {
                throw new Exception("Unable to save. ATC is required on Prepayments class ID.");
            }

            if (entity.Check_AccountCode)
            {
                throw new Exception("Unable to save. Invalid account entry. " + entity.acctcodenotexists);
            }

            if (entity.IsPrepaymentExpenseEmpty)
            {
                throw new Exception("Unable to save. No selected prepayment expense.");
            }

            if (entity.IsInvalidAcctCode)
            {
                 throw new Exception("Unable to save. Light And Water is invalid COA.");
            }
             
            return isvld;
        }

        public bool CanRead(InvoiceParams entity)
        {
            bool isvld = true;

            if (!string.IsNullOrEmpty(entity.CheckRefNo))
            {
                throw new Exception("This payment request number has already assigned invoice number.");
            }

            return isvld;
        }

        public bool CanUpdate(InvoiceParams entity)
        {
            bool isvld = true;

            if (!Utilities.Utility.IsValidEntity(entity.TblInvoiceHdr))
            {
                isvld = false;
            }

            if (entity.APVStatus != "NEW")
            {
                throw new Exception("Unable to process. Please check the Status of this APV.");
            }

            if (entity.qryTotalInvoiceDebitCredit.TotalCredit != entity.TblInvoiceHdr.AmountDue || entity.qryTotalInvoiceDebitCredit.TotalDebit != entity.TblInvoiceHdr.AmountDue)
            {
                throw new Exception("Unable to process. Debit and Credit must be equal.");
            }

            //if (Math.Round(entity.TblInvoiceHdr.Disbursement,2) != Math.Round(entity.AP_Total,2))
            if (string.Format("{0:0#,0.##}", entity.TblInvoiceHdr.Disbursement) != string.Format("{0:0#,0.##}", entity.AP_Total))
            {
                throw new Exception("Unable to process. Total Payables are not equal to Disbursement");
            }

            if (entity.Is_Different_AP)
            {
                throw new Exception("Unable to process. Different Accounts Payable with Credit value is not valid.");
            }

            if (entity.IsPurposeEmpty)
            {
                throw new Exception("Purpose is empty.");
            }

            if (entity.Check_AccountCode)
            {
                throw new Exception("Unable to save. Entered account code does not exist.");
            }

            if (entity.IsPostingOnGoing)
            {
                throw new Exception("Unable to save. Posting is On-Going.");
            }

            if (entity.IsPrepaymentExpenseEmpty)
            {
                throw new Exception("Unable to save. No selected prepayment expense.");
            }

            if (entity.IsInvalidAcctCode)
            {
                throw new Exception("Unable to save. Light And Water is invalid COA.");
            }

            if (entity.DisbursementAmount <= 0)
            {
                throw new Exception("Unable to save. Invalid disbursement amount.");
            }

            return isvld;
        }

        public bool CanDelete(InvoiceParams entity)
        {
            bool isvld = true;

            //if (entity.TblInvoiceHdr.Status == "POSTED")
            //{
            //    throw new Exception("Unable to Void. Invoice is already posted.");
            //}

            //if (!entity.IsPaymentVoided)
            //{
            //     throw new Exception("Unable to Void. Invoice No. " + entity.SelectedInvoiceNo + " has a Payment but not yet VOIDED.");
            //}

            if (entity.TblInvoiceHdr.Status != "NEW")
            {
                throw new Exception("Unable to Void. Please check the status of this APV.");
            }

            return isvld;
        }

        public bool CanUploadToGrid(InvoiceParams Entity)
        {
            bool isvld = true;

            //if (!Utilities.Utility.IsValidEntity(Entity.qryExcelFileContent))
            //{
            //    isvld = false;
            //}0.


            if (!Entity.Check_AccountCode) 
            {
                throw new Exception("Unable to upload. Account Code is invalid.");
            }

            if (string.IsNullOrEmpty(Entity.qryExcelFileContent.TerAccountCode))
            {
                 throw new Exception("Unable to upload. Department Code is invalid.");
            }

            //if (!Entity.Check_DeptCode)
            //{
            //    throw new Exception("Unable to upload. Department Code is invalid.");
            //}
            
            return isvld;
        }


        public bool CanBatchUpload(InvoiceParams Entity)
        {
            bool isvld = true;

            foreach (string item in Entity.ClassIDList)
            {
                if (Entity.qryBatchLoaderContents.Class_ID.ToUpper() != item.ToUpper())
                {
                    isvld = false;
                }
                else
                {
                    isvld = true;
                    break;
                }
            }

            if (!isvld)
            {
                 throw new Exception("Unable to upload. Please use the working Class ID only.");
            }

            if (Entity.IsRefNoRepeated)
            {
                throw new Exception("Unable to upload. Reference No. in Excel is repeated at row " + Entity.ExcelRow + ".");
            }

            if (!string.IsNullOrEmpty(Entity.CheckRefNo))
            {
                throw new Exception("Unable to upload. Reference is already uploaded at row " + Entity.ExcelRow +" in excel.");
            }

            if (string.IsNullOrEmpty(Entity.Check_ClassIDDesc))
            {
                throw new Exception("Unable to upload. Class ID is not recognized at row " + Entity.ExcelRow +" in excel.");
            }

            if (!Entity.IsVendorName_Provided && string.IsNullOrEmpty(Entity.Check_VendorID)) // required company name kasi walang ipang reregister na name pag inupload
            {
                throw new Exception("Unable to upload. Vendor is not registered, so the company Name is required at row " + Entity.ExcelRow + " in excel.");
            }
            //if (!Entity.IsVendorID_Provided)
            //{
            //    throw new Exception("Unable to upload. Vendor ID is not provided at row " + Entity.Index + " in excel.");
            //}
            

            //if (!string.IsNullOrEmpty(Entity.Check_VendorID) && !string.IsNullOrEmpty(Entity.qryInvoiceBU_ExcelDetails.Vendor_ATC))
            //{
            //    if (string.IsNullOrEmpty(Entity.Check_BU_VendorATC)) 
            //    {
            //        throw new Exception("Unable to upload. Vendor ATC is not found at row " + Entity.Index + " in excel.");
            //    }  
            //}
            //if (!string.IsNullOrEmpty(Entity.Check_VendorID) && !string.IsNullOrEmpty(Entity.qryInvoiceBU_ExcelDetails.Vendor_BankAccountNo))
            //{
            //    if (!Entity.Check_VendorIDAndBankAccnt)
            //    {
            //        throw new Exception("Unable to upload. Vendor Bank Account is not found at row " + Entity.Index + " in excel.");
            //    }
            //}

            if (Entity.Check_BU_AccountsDeptCode == null)
            {
                 throw new Exception("Unable to upload. Department Code is not found at row " + Entity.ExcelRow + " in excel.");
            }

            if (Entity.qryBatchLoaderContents.DEBIT_AMOUNT <= 0)
            {
                if (Entity.qryBatchLoaderContents.Class_ID.ToUpper() != "OTHER PAYABLES")
                {
                    throw new Exception("Unable to upload. Amount Due is less than zero at row " + Entity.ExcelRow + " in excel."); 
                }
            }

            if (!Entity.IsDebitCredit_Equal)
            {
                if (Entity.qryBatchLoaderContents.Class_ID.ToUpper() != "OTHER PAYABLES")
                {
                    throw new Exception("Unable to upload. Debit & Credit is not equal at row " + Entity.ExcelRow + " in excel.");
                }
            } 
            //if (Entity.IsLessThan_Date)
            //{
            //    throw new Exception("Unable to upload. Date must be Greater than today.");
            //}

            if (!Entity.IsValid_InvoiceDate)
            {
                throw new Exception("Unable to upload. Input Date is Invalid.");
            }

            //if (!Entity.Check_VendorIDAndBankAccnt)
            //{
            //    c
            //}

            //if (!string.IsNullOrEmpty(Entity.Check_BU_VendorATC))
            //{
            //    if (Entity.qryInvoiceBUExcelDtls.VendorATC != Entity.Check_BU_VendorATC)
            //    {
            //        throw new Exception("Unable to upload. Vendor ATC at row " + Entity.Index + " could not found in Database.");
            //    }
            //}

            //if (string.IsNullOrEmpty(Entity.Check_BU_AccountsDeptCode))
            //{
            //    throw new Exception("Unable to upload. Account Department Code in row " + Entity.Index + " could not found in Database.");
            //}

            //if (Entity.Duplicate.Count >= 1 )
            //{
                 
            //    throw new Exception("Unable to upload. Duplicate Reference of " + String.Join(", ", Entity.Duplicate.ToArray()) + " has been detected.");
            //}

            if (!Entity.IsComputedDebitCredit_Equal)
            {
                StringBuilder _ErrorMessage = new StringBuilder();
                _ErrorMessage.Append("Debit/Credit are not Equal." + "\n");
                foreach (TblInvoiceDtl item in Entity.TblInvoiceDtlList)
                {
                    if (item.Debit > 0)
                    {
                        _ErrorMessage.Append(item.AccountDesc + ": " + item.Debit + "\n");
                    }
                    else
                    {
                        _ErrorMessage.Append(item.AccountDesc + ": " + item.Credit + "\n");
                    }
                }
                throw new Exception(_ErrorMessage.ToString());
            }

            if (string.IsNullOrEmpty(Entity.qryBatchLoaderContents.Index))
            {
                throw new Exception("Unable to upload. Index Numbering is not Found at row " + Entity.ExcelRow + " in excel.");
            }

            if (!Entity.IsCompanyMainDeptCodeExists)
            {
                throw new Exception("Company Main DepartmentCode is not Exists.");
            }

            if (Entity.HasSpecialChar)
            {
                throw new Exception("Checkname/Reason has special character at row " + Entity.ExcelRow + " in excel.");
            }

            if (Entity.qryBatchLoaderContents.PaymentType == 0)
            {
                throw new Exception("Payment type error at " + Entity.ExcelRow + " in excel.");
            }

            if (string.IsNullOrEmpty(Entity.qryBatchLoaderContents.AccountNo))
            {
                throw new Exception("Payment type error at " + Entity.ExcelRow + " in excel.");
            }

            if (Entity.IsPurposeEmpty)
            {
                throw new Exception("Purpose is empty at row " + Entity.ExcelRow + " in excel.");
            }

            if (Entity.IsNoDisbursementAmount)
            {
                throw new Exception("Invalid Disbursement amount at row " + Entity.ExcelRow + " in excel.");
            }

            return isvld;
        }

        public bool CanDelete_BU(InvoiceParams _InvoiceParams)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate_BU(InvoiceParams _InvoiceParams)
        {
            bool isvld = true;

            if (_InvoiceParams.qryTotalInvoiceDebitCredit.TotalCredit != _InvoiceParams.qryTotalInvoiceDebitCredit.TotalDebit)
            {
                 throw new Exception("Unable to update. Debit Credit is not equal.");
            }

            if (_InvoiceParams.qryTotalInvoiceDebitCredit.TotalDebit != _InvoiceParams.AmountDue_BU && _InvoiceParams.qryTotalInvoiceDebitCredit.TotalCredit != _InvoiceParams.AmountDue_BU)
            {
                 throw new Exception("Unable to update. Debit and Credit does not match its Amount Due.");
            }

            return isvld;
        }

        public bool CanCreateBU(InvoiceParams _InvoiceParams)
        {
            bool isvld = true;

            if (_InvoiceParams.HasError)
            {
                throw new Exception("Unable to upload. There is an error in uploaded batch.");
            } 

            if (_InvoiceParams.DuplicatedRefno)
            {
                throw new Exception("Unable to upload. You have duplicated reference no or double saving.");
            }

            if (_InvoiceParams.HasSpecialChar)
            {
                throw new Exception("Unable to upload. Special character is not accepting in Check Writing.");
            }
            //if (_InvoiceParams.DuplicatedRefno)
            //{
            //    throw new Exception("Reference in row " +  _InvoiceParams.DuplicatedRefNo_Row + " has already inserted.");
            //}

            //if (!_InvoiceParams.IsCheckNameValid)
            //{
            //    throw new Exception("Check Name is invalid at row " +  _InvoiceParams.DuplicatedRefNo_Row );
            //}

            return isvld;
        }

        public bool CanUpdateDtlToGrid(InvoiceParams _InvoiceParams)
        {
            bool isvld = true;

            //if (!Utilities.Utility.IsValidEntity(_InvoiceParams.qryExcelFileContent))
            //{
            //    isvld = false;
            //}

            if (_InvoiceParams.qryGridInvoiceDetails.AccountDesc.ToUpper().Contains("ACCOUNTS PAYABLE"))
            {
                if (_InvoiceParams.qryGridInvoiceDetails.Credit > 0)
                {
                    if (_InvoiceParams.qryGridInvoiceDetails.Credit != _InvoiceParams.DisbursementAmount)
                    {
                         throw new Exception("Amount must be equal to Disbursement");
                    }
                }

                if (_InvoiceParams.qryGridInvoiceDetails.Debit > 0)
                {
                    if (_InvoiceParams.qryGridInvoiceDetails.Debit != _InvoiceParams.DisbursementAmount)
                    {
                        throw new Exception("Amount must be equal to Disbursement");
                    }
                }
            }

            return isvld;
        }

        public bool CanBatchUpload_RF(InvoiceParams Entity)
        {
            bool isvld = true;

            if (Entity.qryInvoiceBU_ExcelDetails_RF.Class_ID.ToUpper() != "REVOLVING FUND")
            {
                throw new Exception("Unable to upload. Please use the working Class ID only.");
            }

            if (Entity.Duplicate.Count >= 1)
            {
                throw new Exception("Unable to upload. Reference in Excel is duplicated.");
            }

            if (!string.IsNullOrEmpty(Entity.CheckRefNo))
            {
                throw new Exception("Unable to upload. Reference is already inserted at row " + Entity.ExcelRow + " in excel.");
            }

            if (string.IsNullOrEmpty(Entity.Check_ClassIDDesc))
            {
                throw new Exception("Unable to upload. Class ID is not recognized at row " + Entity.ExcelRow + " in excel.");
            }

            if (!Entity.IsVendorName_Provided)
            {
                throw new Exception("Unable to upload. Vendor Name/Company Name is not provided at row " + Entity.ExcelRow + " in excel.");
            }
              
            if (Entity.Check_BU_AccountsDeptCode == null)
            {
                throw new Exception("Unable to upload. Department Code is not found at row " + Entity.ExcelRow + " in excel.");
            }

            if (Entity.qryInvoiceBU_ExcelDetails_RF.DebitAmount <= 0)
            {
                throw new Exception("Unable to upload. Amount Due is less than zero at row " + Entity.ExcelRow + " in excel.");
            }

            if (!Entity.IsDebitCredit_Equal)
            {
                throw new Exception("Unable to upload. Debit & Credit is not equal at row " + Entity.ExcelRow + " in excel.");
            }

            if (!Entity.IsValid_InvoiceDate)
            {
                throw new Exception("Unable to upload. Input Date is Invalid. Date should be MM/dd/yyyy.");
            }

            return isvld;
        }

        public bool CanPostInvoice(InvoiceParams _InvoiceParams)
        {
            bool isvld = true;

            //if (_InvoiceParams.IsInvalidMonth)
            //{
            //    throw new Exception("Invalid Posting Date");
            //}

            if (_InvoiceParams.IsNoAPVDtl)
            {
                throw new Exception("APV No.: " + _InvoiceParams.SelectedInvoiceNo + " has no APV Dtl. Please Re-save this APV.");
            }

            if (!_InvoiceParams.IsDebitCredit_Equal)
            {
                throw new Exception("Invalid Debit/Credit of APV No.: " + _InvoiceParams.SelectedInvoiceNo);
            }

            if (_InvoiceParams.HasEditingAPV)
            {
                throw new Exception("Unable to post. Editing on APV has detected.");
            }

            if (!_InvoiceParams.HasPostingAccess)
            {
                 throw new Exception("Unable to post. You don't have access to POST.");
            }

            if (_InvoiceParams.IsEntryDoubleAmount)
            {
                throw new Exception("Unable to post. APV No:" + _InvoiceParams.SelectedInvoiceNo + " has double amount in debit and credit.");
            }

            if (_InvoiceParams.IsEntryZeroValue)
            {
                throw new Exception("Unable to post. APV No:" + _InvoiceParams.SelectedInvoiceNo + "  Entry has zero amount.");
            }

            if (_InvoiceParams.IsAccountCodeEmpty)
            {
                throw new Exception("Unable to post. APV No:" + _InvoiceParams.SelectedInvoiceNo + " has empty account code.");
            }

            if (_InvoiceParams.IsAccountCodeEmpty)
            {
                throw new Exception("Unable to post. APV No:" + _InvoiceParams.SelectedInvoiceNo + " has empty account code.");
            }

            if (_InvoiceParams.IsDeptCodeNotFound)
            {
                throw new Exception("Unable to post. APV No:" + _InvoiceParams.SelectedInvoiceNo + " has empty department code.");
            }

            if (_InvoiceParams.IsPrepaymentExpenseEmpty)
            {
                throw new Exception("Unable to post. APV No: " + _InvoiceParams.SelectedInvoiceNo + " has empty prepayment expense.");
            }

            return isvld;
        }

        public bool CanVoid(InvoiceParams _InvoiceParams)
        {
            bool isvld = true;

            //if (!_InvoiceParams.IsPostedInv)
            //{
            //    throw new Exception("Selected APV is not yet Posted.");
            //}

            //if (!_InvoiceParams.IsPostedPmt)
            //{
            //    throw new Exception("Selected APV is not yet Posted on Payment.");
            //}

            if (!_InvoiceParams.HasVoidingAccess)
            {
                throw new Exception("Unable to post. You don't have access to VOID.");
            }

            if (!string.IsNullOrEmpty(_InvoiceParams.IsVoidingInvalid))
            {
                throw new Exception(_InvoiceParams.IsVoidingInvalid);
            }

            return isvld;
        }

        public bool CanReadPayroll(InvoiceParams _InvoiceParams)
        {
            bool isvld = true;

            if (_InvoiceParams.IsPayrollNoHasUsed)
            {
                throw new Exception("Payroll No. has processed already.");
            }

            if (_InvoiceParams.IsDeptCodeNotFound)
            {
                throw new Exception("Payroll DeptCode " + string.Join(", ", _InvoiceParams.PayrollAcctDeptCode.ToArray()) + " is invalid.");
            }

            if (_InvoiceParams.IsPayrollNoNotFound)
            {
                throw new Exception("Payroll No. not exists.");
            }

            return isvld;
        }

        public bool CanPrintAPV(InvoiceParams _InvoiceParams)
        {
            bool _Isvld = true;

            if (string.IsNullOrEmpty(_InvoiceParams.SelectedInvoiceNo))
            {
                throw new Exception("Unable to Print. No APV no. selected");
            }

            return _Isvld;
        }

        public bool CanCreateCSP(InvoiceParams _InvoiceParams)
        {
            bool _Isvld = true;

            if (_InvoiceParams.IsVendorIDNotExists)
            {
                throw new Exception("Vendor ID is not registered");
            }

            if (!_InvoiceParams.IsDebitCredit_Equal)
            {
                throw new Exception("Debit and Credit is Unequal");
            }

            if (_InvoiceParams.IsDebitCreditNotEqualToAmount)
            {
                throw new Exception("Debit and Credit is not Equal to Amount");
            }

            if (_InvoiceParams.IsAccountCodeNotExists)
            {
                throw new Exception("Account not found");
            }

            if (_InvoiceParams.IsDeptCodeNotFound)
            {
                throw new Exception(" Department Code not found");
            }

            if (_InvoiceParams.HasNoDebitCredit)
            {
                throw new Exception("Debit and Credit Not found");
            }

            if (_InvoiceParams.HasNegativeAmount)
            {
                throw new Exception("Negative amount is invalid");
            }

            //if (_InvoiceParams.IsInvalidWreathAmount)
            //{
            //    throw new Exception("Invalid Wreath Amount");
            //}

            return _Isvld;
        }

        public bool CanCreateROP(InvoiceParams _InvoiceParams)
        {
            bool _Isvld = true; 

            if (_InvoiceParams.IsDebitCreditNotEqualToAmount)
            {
                throw new Exception("Input Debit and Credit is not Equal to Amount.");
            }
            if (_InvoiceParams.IsBankCodeNotExist)
            {
                throw new Exception("Bank Code is not exists.");
            }
            if (_InvoiceParams.IsBankAcctNoEmpty)
            {
                throw new Exception("Bank account no is Empty.");
            }
            if (_InvoiceParams.IsDeptCodeNotFound)
            {
                throw new Exception("Department code not found.");
            }
            if (!string.IsNullOrEmpty(_InvoiceParams.CheckRefNo))
            {
                throw new Exception("Reference no. has been used.");
            }
            if (_InvoiceParams.HasAccountNo)
            {
                throw new Exception("Payment Method is Cheque, but has account no.");
            }
            if (_InvoiceParams.IsInvalidContactDetails)
            {
                throw new Exception("Invalid Contact Details.");
            }
            if (_InvoiceParams.IsInvalidAmount)
            {
                throw new Exception("Invalid Amount.");
            }
            if (_InvoiceParams.IsROPNoEmpty)
            {
                throw new Exception("ROP No. is Empty");
            }
            //if (_InvoiceParams.IsBankAssignEmpty)
            //{
            //    throw new Exception("Bank assign is empty.");
            //}
            //if (_InvoiceParams.IsInvalidROPSchedule)
            //{
            //    throw new Exception("Has Invalid ROP Schedule");
            //}
            //if (_InvoiceParams.IsInvalidReleaseDate)
            //{
            //    throw new Exception("Has Invalid Released Date");
            //}

            return _Isvld;
        }

        public bool CanEdit(InvoiceParams _InvoiceParams)
        {
            bool _Isvld = true;

            if (_InvoiceParams.IsPostingOnGoing)
            {
                throw new Exception("Unable to Edit. Posting is On-Going.");
            }

            return _Isvld;
        }

        public bool CanCreateCSV(InvoiceParams _InvoiceParams)
        {
            bool _Isvld = true;

            if (_InvoiceParams.IsDebitCreditNotEqualToAmount)
            {
                throw new Exception("Input Debit and Credit is not Equal to Amount.");
            } 
            if (_InvoiceParams.IsDeptCodeNotFound)
            {
                throw new Exception("Department code not found.");
            }
            if (_InvoiceParams.IsBankAcctNoEmpty)
            {
                throw new Exception("Bank account no is Empty.");
            }

            if (!string.IsNullOrEmpty(_InvoiceParams.CheckRefNo))
            {
                throw new Exception("Reference no. has been used.");
            }

            return _Isvld;
        }

        public bool CanCreateCSVFinance(InvoiceParams _InvoiceParams)
        {
            bool _Isvld = true;

            if (_InvoiceParams.IsDebitCreditNotEqualToAmount)
            {
                throw new Exception("Input Debit and Credit is not Equal to Amount.");
            }
            if (_InvoiceParams.IsDeptCodeNotFound)
            {
                throw new Exception("Department code not found.");
            }
            if (_InvoiceParams.IsBankAcctNoEmpty)
            {
                throw new Exception("Bank account no is Empty.");
            }
            if (!string.IsNullOrEmpty(_InvoiceParams.CheckRefNo))
            {
                throw new Exception("Reference no. has been used.");
            }

            return _Isvld;
        }

        public bool CanCreateCABECAB(InvoiceParams _InvoiceParams)
        {
            bool _Isvld = true;

            if (_InvoiceParams.IsDebitCreditNotEqualToAmount)
            {
                throw new Exception("Input Debit and Credit is not Equal to Amount.");
            }
            if (_InvoiceParams.IsDeptCodeNotFound)
            {
                throw new Exception("Department code not found.");
            }
            if (_InvoiceParams.IsBankCodeNotExist)
            {
                throw new Exception("Bank Code is not exists.");
            }
            if (_InvoiceParams.IsBankAcctNoEmpty)
            {
                throw new Exception("Bank account no is Empty.");
            }
            if (!string.IsNullOrEmpty(_InvoiceParams.CheckRefNo))
            {
                throw new Exception("Reference no. has been used.");
            } 
            //if (_InvoiceParams.IsBankAssignEmpty)
            //{
            //    throw new Exception("Bank assign is empty.");
            //}

            //if (_InvoiceParams.IsGrossNotEqual)
            //{
            //    throw new Exception("Gross is not equal.");
            //}

            return _Isvld;
        }

        public bool CanCreateUSB(InvoiceParams _InvoiceParams)
        {
            bool _Isvld = true;

            if (_InvoiceParams.IsDebitCreditNotEqualToAmount)
            {
                throw new Exception("Input Debit and Credit is not Equal to Amount.");
            }
            if (_InvoiceParams.IsDeptCodeNotFound)
            {
                throw new Exception("Department code not found.");
            }
            if (_InvoiceParams.IsBankCodeNotExist)
            {
                throw new Exception("Bank Code is not exists.");
            }
            if (_InvoiceParams.IsBankAcctNoEmpty)
            {
                throw new Exception("Bank account no is Empty.");
            }
            if (!string.IsNullOrEmpty(_InvoiceParams.CheckRefNo))
            {
                throw new Exception("Reference no. has been used.");
            }
            //if (_InvoiceParams.IsBankAssignEmpty)
            //{
            //    throw new Exception("Bank assign is empty.");
            //}

            return _Isvld;
        }


        public bool CanPrintTransmittal(InvoiceParams _InvoiceParams)
        {
            bool _Isvld = true;

            if (string.IsNullOrEmpty(_InvoiceParams.SelectedInvoiceNo))
            {
                throw new Exception("APV is empty.");
            }

            if (_InvoiceParams.ReportNotAvailable)
            {
                throw new Exception("Transmittal Report is currently unavailable on this APV.");
            }

            return _Isvld;
        }

        public bool CanCreateSPASv2(InvoiceParams _InvoiceParams)
        {
            bool _IsVld = true;

            if (_InvoiceParams.IsInvalidAmount)
            {
                throw new Exception("Unable to save. Invalid debit input/credit AP amount.");
            }

            if (_InvoiceParams.IsInvalidDtlAmount)
            {
                throw new Exception("Unable to save. Invalid debit/credit of dtl amount.");
            }

            if (_InvoiceParams.IsInvalidAcctCode)
            {
                throw new Exception("Unable to save. Account code not found.");
            }

            if (_InvoiceParams.IsInvalidBranchAcctCode)
            {
                throw new Exception("Unable to save. Branch account code not found.");
            }

            if (_InvoiceParams.IsVendorIDNotExists)
            {
                throw new Exception("Unable to save. Vendor not found.");
            }

            if (_InvoiceParams.IsAttachmentEmpty)
            {
                throw new Exception("Unable to save. Attachment not found");
            }

            return _IsVld;
        }

        public bool CanCreateEstorePayOut(InvoiceParams _InvoiceParams)
        {
            bool _IsVld = true;

            if (_InvoiceParams.IsInvalidAmount)
            {
                throw new Exception("Unable to save. Invalid debit input/credit AP amount.");
            }

            if (_InvoiceParams.IsInvalidDtlAmount)
            {
                throw new Exception("Unable to save. Invalid debit/credit of dtl amount.");
            }

            if (_InvoiceParams.IsInvalidAcctCode)
            {
                throw new Exception("Unable to save. Account code not found.");
            }

            if (_InvoiceParams.IsInvalidBranchAcctCode)
            {
                throw new Exception("Unable to save. Branch account code not found.");
            }

            if (_InvoiceParams.IsVendorIDNotExists)
            {
                throw new Exception("Unable to save. Vendor not found.");
            }

            return _IsVld;
        }

    }
}
