using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Views;
using SPASv1.Domain.Models;

namespace SPASv1.Domain.Parameter
{
    public class PaymentRequestParams
    {

        public qryChargeInfo qryChargeInfo { get; set; }

        public qryRequestForm qryRequestForm { get; set; }

        public string CheckDepartment { get; set; }

        public string RequestStatus { get; set; } 

        public decimal SelectedChargeAmount { get; set; }

        public qryRequestUpload qryRequestUpload { get; set; }

        public string CheckDeptDivTer { get; set; }

        public IList<TblPaymentRequestDtl> TblPaymentRequestDtl { get; set; }

        public DateTime DueDate { get; set; }

        public bool IsDuplicateRef { get; set; }

        public bool IsDuplicatedDeptCode { get; set; }

        public string CheckVendorID { get; set; }

        public string PRStatus { get; set; }

        public qryPRBatchUpload qryPRBatchUpload { get; set; }
          
        public string CheckClassID { get; set; }

        public decimal CheckPRBatchUpload_AmountDue { get; set; }

        public string PRBatchUpload_Reason { get; set; }

        public int Current_Row { get; set; }

        public string CheckDtlDeptCode { get; set; }

        public bool IsBatchHasError { get; set; }

        public bool IsFileNameDuplicated { get; set; }

        public bool IsRefNoRepeated { get; set; }

        public bool IsClassIDChanged { get; set; }

        public bool IsRefNoUsed { get; set; }

        public bool IsDisplayNameNull { get; set; }

        public bool IsATCNotFound { get; set; }

        public bool HasSpecialChar { get; set; }

        public bool HasNoATCSelected { get; set; }

        public bool WrongATCSelected { get; set; }

        public bool IsPurposeEmpty { get; set; }

        public bool IsVendorNoATC { get; set; }

        public bool IsFileNotFound { get; set; }

        public string FileName_NotFound { get; set; }

        public bool HasNoAddress { get; set; }

        public bool IsChargeEmpty { get; set; }

        public bool CanAuthorize { get; set; }

        public string UserDeptCode { get; set; }

        public int FileSize { get; set; }
    }
}
