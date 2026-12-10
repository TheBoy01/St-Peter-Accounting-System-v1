using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;

namespace SPASv1.Service.Rules
{
    public class PaymentRequestRules : IRules<PaymentRequestParams>
    {
        ServiceUnit _ServiceUnit;

        public PaymentRequestRules()
        {
            _ServiceUnit = new ServiceUnit();
        }

        public bool CanCreate(PaymentRequestParams entity)
        {
            bool isvld = true;
             
            if (!Utilities.Utility.IsValidEntity(entity.qryRequestForm))
            {
                isvld = false;
            }

            if (entity.qryRequestForm.RequestType == 0)
            {
                throw new Exception("Unable to insert. Invalid Request Type.");
            }

            if (entity.qryRequestForm.AmountDue != entity.qryChargeInfo.TotalChargeAmountInGrid)
            {
                throw new Exception("Total Charge amount does not match to Total Amount due.");
            }

            if (entity.qryChargeInfo.TotalPercentCharge > 100)
            {
                throw new Exception("Unable to save. Total percentage charge is invalid.");
            }

            if (entity.TblPaymentRequestDtl.Count > 1)
            {
                string DepartmentCode = string.Empty;

                foreach (TblPaymentRequestDtl item in entity.TblPaymentRequestDtl)
                {
                    DepartmentCode = item.DeptCode;

                    break;
                }

                //foreach (TblPaymentRequestDtl item in entity.TblPaymentRequestDtl)
                //{
                //    if (DepartmentCode != item.DeptCode && item.RequestNo != "Deleted")
                //    {
                //        throw new Exception("Unable to save. All Chargeable department is needed to be equal");
                //    } 
                //}
            }

            if (entity.DueDate.Date.Date < DateTime.Now.Date)
            {
                throw new Exception("Due Date should be greater than date today.");
            }

            if (string.IsNullOrEmpty(entity.CheckDepartment))
            {
                throw new Exception("Department in Charge Detail not found.");
            }

            if (entity.IsDuplicateRef)
            {
                throw new Exception("Duplicated Reference found.");
            }

            if (string.IsNullOrEmpty(entity.CheckVendorID) && string.IsNullOrWhiteSpace(entity.CheckVendorID))
            {
                 throw new Exception("Vendor ID not found.");
            }

            if (entity.IsPurposeEmpty)
            {
                throw new Exception("Purpose is empty.");
            }

            if (entity.IsVendorNoATC)
            {
                throw new Exception("ATC setup in vendor is REQUIRED in Prepayments request type.");
            }

            if (entity.IsChargeEmpty)
            {
                throw new Exception("Charge details is Empty.");
            }

            if (entity.FileSize >= 8)
            {
                throw new Exception("Documents Upload should be Less than 8 Mb.");
            }

            return isvld;
        }

        public bool CanRead(PaymentRequestParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate(PaymentRequestParams entity)
        {
            bool isvld = true;

            if (!Utilities.Utility.IsValidEntity(entity.qryRequestForm))
            {
                isvld = false;
            }

            if (entity.PRStatus != "FA")
            {
                throw new Exception("Unable to process. Please check the status of this request.");
            }

            if (entity.qryRequestForm.RequestType == 0)
            {
                throw new Exception("Unable to insert. Invalid Request Type.");
            }

            if (entity.qryRequestForm.AmountDue != entity.qryChargeInfo.TotalChargeAmountInGrid)
            {
                throw new Exception("Total Charge amount does not match to Total Amount due.");
            }

            if (entity.qryChargeInfo.TotalPercentCharge > 100)
            {
                throw new Exception("Unable to save. Total percentage charge is invalid.");
            }

            if (entity.TblPaymentRequestDtl.Count > 1)
            {
                string DepartmentCode = string.Empty;

                foreach (TblPaymentRequestDtl item in entity.TblPaymentRequestDtl)
                {
                    DepartmentCode = item.DeptCode;

                    break;
                }

                foreach (TblPaymentRequestDtl item in entity.TblPaymentRequestDtl)
                {
                    if (DepartmentCode != item.DeptCode && item.RequestNo != "Deleted")
                    {
                        throw new Exception("Unable to save. All Chargeable department is needed to be equal");
                    }
                }
            }

            if (entity.DueDate.Date.Date < DateTime.Now.Date)
            {
                throw new Exception("Due Date should be greater than date today.");
            }

            if (string.IsNullOrEmpty(entity.CheckDepartment))
            {
                throw new Exception("Department in Charge Detail not found.");
            }

            if (entity.IsDuplicateRef)
            {
                throw new Exception("Duplicated Reference found.");
            }

            if (string.IsNullOrEmpty(entity.CheckVendorID) && string.IsNullOrWhiteSpace(entity.CheckVendorID))
            {
                throw new Exception("Vendor ID not found.");
            }

            if (entity.IsPurposeEmpty)
            {
                throw new Exception("Purpose is empty.");
            }

            if (entity.FileSize >= 8)
            {
                throw new Exception("Documents Upload should be Less than 8 Mb.");
            }

            return isvld;
        }

        public bool CanDelete(PaymentRequestParams entity)
        {
            bool isvld = true;

            if (entity.PRStatus != "FOR APPROVAL" )
            {
                throw new Exception("Unable to Delete. Please check the status of this request.");
            }

            return isvld;
        }


        public bool CanInsertToGrid(PaymentRequestParams entity)
        {
            bool isvld = true;

            if (!Utilities.Utility.IsValidEntity(entity.qryChargeInfo))
            {
                isvld = false;
            }

            if (entity.qryChargeInfo.AmountDue == 0 || entity.qryChargeInfo.ChargeAmount == 0 || entity.qryChargeInfo.PercentCharge == 0)
            {
                throw new Exception("Unable to insert. Charges or Amount Due is empty.");
            }

            if (entity.qryChargeInfo.ChargeAmount > entity.qryChargeInfo.AmountDue)
            {
                throw new Exception("Unable to insert. Make sure Charge amount has less value than Amount Due.");
            }

            if (string.IsNullOrEmpty(entity.CheckDepartment))
            {
                throw new Exception("Unable to insert. Please Check the chargeable department if correct.");
            }

            if (entity.qryChargeInfo.ToBeInsertChargeAmount > entity.qryChargeInfo.AmountDue)
            {
                throw new Exception("Detail Amount should not be Greater than Amount Due.");
            }

            if (!Utilities.Utility.IsValidEntity(entity.qryRequestForm))
            {
                isvld = false;
            }

            if (entity.IsDuplicatedDeptCode)
            {
                 throw new Exception("Duplicated Department Code is Invalid.");
            }


            return isvld;
        }

        public bool CanUpdateChargeInGrid(PaymentRequestParams entity)
        {
            bool isvld = true;

            decimal _TotalChargeInGridRows = 0.00M;

            _TotalChargeInGridRows = entity.qryChargeInfo.TotalChargeAmountInGrid - entity.SelectedChargeAmount;
            _TotalChargeInGridRows = _TotalChargeInGridRows + entity.qryChargeInfo.ChargeAmount;

            if (!Utilities.Utility.IsValidEntity(entity.qryChargeInfo))
            {
                isvld = false;
            }

             if (entity.qryChargeInfo.AmountDue == 0 || entity.qryChargeInfo.ChargeAmount == 0 || entity.qryChargeInfo.PercentCharge == 0)
            {
                throw new Exception("Unable to update. Charges or Amount Due is empty.");
            }

            if (entity.qryChargeInfo.ChargeAmount > entity.qryChargeInfo.AmountDue)
            {
                throw new Exception("Unable to update. Make sure Charge amount has less value than Amount Due.");
            }

            if (_TotalChargeInGridRows > entity.qryChargeInfo.AmountDue)
            {
                throw new Exception("Unable to update. Make sure Charge amount has less value than Amount Due.");
            }

            return isvld;
        }

        public bool CanUploadRequest(PaymentRequestParams entity)
        {
            bool isvld = true; 
            double DOut;

            //if (entity.qryRequestUpload.PercentCharge.StartsWith("$") && double.TryParse(entity.qryRequestUpload.PercentCharge.Substring(1), out DOut))
            //{
            //    throw new Exception("Invalid Percent Charge Data.");
            //}

            //if (!(entity.qryRequestUpload.ChargeAmount is decimal))
            //{
            //    throw new Exception("Invalid Charge Amount Data.");
            //}
             
            if (!Utilities.Utility.IsValidEntity(entity.qryRequestUpload))
            {
                isvld = false;
            }

            //if (entity.qryRequestUpload.PercentCharge is decimal)

            if (string.IsNullOrEmpty(entity.CheckDeptDivTer))
            {
                throw new Exception("Unable to upload. Department segment not found");
            }
             
            return isvld;
        }

        public bool Check_Upload_PR_BatchUpload(PaymentRequestParams entity)
        {
            bool isvld = true;

            if (entity.qryPRBatchUpload.ClassID.ToUpper() != "CSP" && entity.qryPRBatchUpload.ClassID.ToUpper() != "CSV" &&
                entity.qryPRBatchUpload.ClassID.ToUpper() != "CAB/ECAB/ADB" && entity.qryPRBatchUpload.ClassID.ToUpper() != "ROP" && entity.qryPRBatchUpload.ClassID.ToUpper() != "USB")
            {
                if (string.IsNullOrEmpty(entity.CheckVendorID))
                {
                    throw new Exception("Vendor ID not found at row " + entity.Current_Row);
                }
            }

            if (string.IsNullOrEmpty(entity.CheckClassID))
            {
                throw new Exception("Class ID not found at row " + entity.Current_Row);
            }

            if (entity.CheckPRBatchUpload_AmountDue <= 0)
            {
                throw new Exception("Amount Due must be greater than zero at row " + entity.Current_Row);
            }

            if (entity.DueDate.Date.Date < DateTime.Now.Date)
            {
                throw new Exception("Due Date must be greater than today at row " + entity.Current_Row);
            }

            if (entity.IsDuplicateRef)
            {
                throw new Exception("Duplicated Reference found in excel at row " + entity.Current_Row);
            }

            if (entity.PRBatchUpload_Reason.Length >100)
            {
                throw new Exception("Reason has exceed character limit at row " + entity.Current_Row);
            }

            if (string.IsNullOrEmpty(entity.CheckDtlDeptCode))
            {
                throw new Exception("Department Code not Found in excel at row " + entity.Current_Row);
            }

            if (entity.IsRefNoRepeated)
            {
                throw new Exception("Reference No is repeated in excel at row " + entity.Current_Row);
            }

            if (entity.IsRefNoUsed)
            {
                throw new Exception("Reference No has already used in excel at row " + entity.Current_Row);
            }

            if (entity.IsDisplayNameNull)
            {
                throw new Exception("No Display Name/Company Name is supplied at row " + entity.Current_Row);
            }

            if (entity.IsATCNotFound)
            {
                throw new Exception("ATC not found at row " + entity.Current_Row);
            }

            if (entity.HasSpecialChar)
            {
                throw new Exception("Checkname/Purpose has special character at row " + entity.Current_Row + " in excel.");
            }

            if (entity.HasNoATCSelected)
            {
                throw new Exception("Vendor has ATC but no ATC is Selected at row " + entity.Current_Row + " in excel.");
            }

            if (entity.WrongATCSelected)
            {
                throw new Exception("Vendor has ATC but Wrong ATC is Selected at row " + entity.Current_Row + " in excel.");
            }
            //if (entity.IsClassIDChanged)
            //{
            //    throw new Exception("Use ONLY 1 class ID only per Batch Upload");
            //}
            if (entity.IsPurposeEmpty)
            {
                 throw new Exception("Purpose is empty at row " + entity.Current_Row + " in excel.");
            }

            if (entity.IsFileNotFound)
            {
                throw new Exception("File not found at row " + entity.Current_Row + " in excel with filename: " + entity.FileName_NotFound);
            }

            //if (entity.HasNoAddress)
            //{
            //    throw new Exception("No Default address setup on vendor in excel at row " + entity.Current_Row);   
            //}

            return isvld;
        }

        public bool Can_BatchUpload(PaymentRequestParams entity)
        {
            bool isvld = true;

            if (entity.IsBatchHasError)
            {
                 throw new Exception("Unable to upload. Batch has an error at row " + entity.Current_Row);
            }

            if (entity.FileSize >= 8)
            {
                throw new Exception("Documents Upload should be Less than 8 Mb.");
            }


            return isvld;
        }

        public bool CanUploadFile(PaymentRequestParams entity)
        {
            bool isvld = true;

            if (entity.IsFileNameDuplicated)
            {
                throw new Exception("File can't be uploaded. Filename must be unique.");
            }

            return isvld;
        }

        public bool CanAuthorize(PaymentRequestParams entity)
        {
            bool isvld = true;

            if (entity.UserDeptCode != "FINACC")
            {
                if (!entity.CanAuthorize)
                {
                    throw new Exception("Invalid authorized user.");
                }
            }

            return isvld;
        }
    }
}
