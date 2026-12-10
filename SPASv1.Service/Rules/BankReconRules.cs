using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;

namespace SPASv1.Service.Rules
{
    public class BankReconRules : IRules<BankReconParams>
    {
         ServiceUnit _ServiceUnit;

         public BankReconRules()
        {
            _ServiceUnit = new ServiceUnit();
        }


         public bool CheckFileName(BankReconParams entity)
         {
            bool isvld = true;

            if (entity.IsInvalidFilename)
            {
                throw new Exception("Invalid Filename. Filename must be like Ex: BDO(BankCode)-00123456789(Bank Account No)");
            }

            if (entity.IsBankAcctNotFound)
            {
                throw new Exception("Bank Account No or Bank code does not exist.");
            }

            return isvld;
         }

         public bool CanRead(BankReconParams entity)
         {
             throw new NotImplementedException();
         }

         public bool CanUpdate(BankReconParams entity)
         {
             throw new NotImplementedException();
         }

         public bool CanDelete(BankReconParams entity)
         {
             throw new NotImplementedException();
         }

         public bool CanCreate(BankReconParams _BankReconParams)
         {
             bool isvld = true;

             //if (_BankReconParams.IsChecknoNotPosted)
             //{
             //    throw new Exception("Uploaded Check No is " + _BankReconParams.CurrentCheckNo + " is not yet Posted.");
             //}
             if (_BankReconParams.CheckNoHasDuplicate)
             {
                 throw new Exception("Uploaded file has duplicate check no: " + string.Join(",",_BankReconParams.CheckNoDuplicates));
             }

             if (_BankReconParams.IsUploadedEmpty)
             {
                 throw new Exception("Uploaded file is empty.");
             }

             if (_BankReconParams.IsPaymentNoNotExist)
             {
                 throw new Exception("Payment number: " +  _BankReconParams.CurrentCheckNo + " is not exist");
             }

             return isvld;
         }

         public bool CanCreateReconReport(BankReconParams _BankReconParams)
         {
             bool isvld = true;

             if (_BankReconParams.BankReconReportList.Count <= 0)
             {
                 throw new Exception("Unable to Generate. Empty Recon Record.");
             }

             return isvld;
         }

         public bool CanEndorseChk(BankReconParams _BankReconParams)
         {
             bool isvld = true;

             if (_BankReconParams.IsIS2Inactive)
             {
                 throw new Exception("SPLPIS2 is Inactive. Please contact your administrator.");
             }

             //if (_BankReconParams.IsCheckNoNotFound)
             //{
             //    throw new Exception("Check no. not found on Payment No: " + _BankReconParams.CurrentPaymentNo);
             //}

             return isvld;
         }
    }
}
