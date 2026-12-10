using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Parameter;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;

namespace SPASv1.Service.Rules
{
    public class VendorRules : IRules<VendorParams>
    {
        ServiceUnit _ServiceUnit;

        public VendorRules()
        {
            _ServiceUnit = new ServiceUnit();
        }

        public bool IsNumeric(string value)
        {
            return value.All(char.IsNumber);
        }

        public bool CanCreate(VendorParams entity)
        {
            bool isvld = true;
            bool _hasDefaultBank = false;
            bool _hasDefaultAddress = false;
            bool _hasDefaultTax = false;

            if (!Utilities.Utility.IsValidEntity(entity.TblVendor))
            {
                isvld = false;
            }

            if (!string.IsNullOrEmpty(entity.HasInvalidChar))
            {
                throw new Exception(entity.HasInvalidChar + " has an invalid character.");
            }
            

            //if (entity.iListVendorAddress.Count <= 0)
            //{
            //    throw new Exception("Address Information is Empty.");
            //}

            //if (entity.iListVendorATC.Count <= 0)
            //{
            //    throw new Exception("ATC Information is Empty.");
            //}

            //if (entity.iListGridVendorBankAccount.Count <= 0)
            //{
            //    throw new Exception("Bank Information is Empty.");
            //}
            
            //foreach (TblVendorBankAccount BankList in entity.iListGridVendorBankAccount)
            //{
            //    if (BankList.IsDefaultBank == true)
            //    {
            //        _hasDefaultBank = true;
            //        break;
            //    }
            //}


            //if (entity.iListVendorATC.Count > 0)
            //{
            //    foreach (TblVendorATC ATCList in entity.iListVendorATC)
            //    {
            //        if (ATCList.IsDefaultATC == true)
            //        {
            //            _hasDefaultTax = true;
            //            break;
            //        }
            //    }
            //}
            //else
            //{ _hasDefaultTax = true; }

            //foreach (TblVendorAddress AddressList in entity.iListVendorAddress)
            //{
            //    if (AddressList.IsDefaultAddress == true)
            //    {
            //        _hasDefaultAddress = true;
            //        break;
            //    }
            //}

            //if (_hasDefaultAddress != true)
            //{
            //    throw new Exception("Unable to save. Make sure you have only one default address.");
            //}
            //if (_hasDefaultBank != true)
            //{
            //    throw new Exception("Unable to save. Make sure you have only one default bank.");
            //}
            //if (_hasDefaultTax != true)
            //{
            //    throw new Exception("Unable to save. Make sure you have only one default tax.");
            //}

            //check for duplicates
            bool VendorID = false;
            VendorID = _ServiceUnit.VendorService.IsExist(entity.TblVendor.VendorID);

            if (VendorID)
            {
                throw new Exception("Vendor ID is already used.");
            }


            //if (entity.iListVendorAddress.Count <= 0 || entity.iListVendorATC.Count <= 0 || entity.iListVendorBankAccount.Count <= 0)
            //{
            //    isvld = false;
            //    throw new Exception("Address/ATC/Bank Information is empty.");
            //}
          

            //foreach (TblVendorAddress AddressEntity in entity.iListVendorAddress)
            //{
            //    if (!Utilities.Utility.IsValidEntity(AddressEntity))
            //    {
            //        isvld = false;
            //    }
            //}

            //foreach (TblVendorATC ATCEntity in entity.iListVendorATC)
            //{

            //    if (!Utilities.Utility.IsValidEntity(ATCEntity))
            //    {
            //        isvld = false;
            //    }

            //    bool chk_DuplicateATC = false;
            //    chk_DuplicateATC = _ServiceUnit.VendorService.IsATCExist(ATCEntity.VendorID,ATCEntity.ATC);
            //    if (chk_DuplicateATC)
            //    {
            //        isvld = false;
            //        throw new Exception("Duplicate Tax Info has detected");
            //    }
            //}

            //foreach (TblVendorBankAccount BankInfoEntity in entity.iListVendorBankAccount)
            //{
            //    if (!Utilities.Utility.IsValidEntity(BankInfoEntity))
            //    {
            //        isvld = false;
            //    }
            //}

            if (string.IsNullOrEmpty(entity.TblVendor.CompanyName))
            {
                if (string.IsNullOrEmpty(entity.TblVendor.FirstName) && string.IsNullOrEmpty(entity.TblVendor.MiddleName) && string.IsNullOrEmpty(entity.TblVendor.LastName))
                {
                    throw new Exception("Vendor should have Company Name/Full Name");
                }

                if (string.IsNullOrEmpty(entity.TblVendor.FirstName) && !string.IsNullOrEmpty(entity.TblVendor.MiddleName) && string.IsNullOrEmpty(entity.TblVendor.LastName))
                {
                    throw new Exception("Invalid Name for Vendor, It should have First Name/Last Name");
                }
            }

            if (entity.HasMoreThanDefault)
            {
                throw new Exception("Unable to save. Address/ATC/Bank Account has more than 2 defaults.");
            } 

            return isvld;
        }

        public bool CanRead(VendorParams entity)
        {
            bool isvld = true;

            if (string.IsNullOrEmpty(entity.VendorID))
            {
                throw new Exception("Vendor ID is empty.");
            }

            //if (entity.iListVendorAddress.Count > 0)
            //{
            //    isvld = false;
            //    throw new Exception("Address Information Grid is not empty.");
            //}
            //else if (entity.iListVendorATC.Count > 0)
            //{
            //    isvld = false;
            //    throw new Exception("ATC/Tax Information Grid is not empty.");
            //}
            //else if (entity.iListVendorBankAccount.Count > 0)
            //{
            //    isvld = false;
            //    throw new Exception("Bank Information Grid is not empty.");
            //}

            return isvld;
        }

        public bool CanUpdate(VendorParams entity)
        {
            bool isvld = true;

            if (!string.IsNullOrEmpty(entity.HasInvalidChar))
            {
                throw new Exception(entity.HasInvalidChar + " has an invalid character.");
            }

            if (!entity.VendorIsUnique)
            {
                isvld = false;
                throw new Exception("Unable to Update. VendorID has been Used.");
            }

            //if (entity.IsUploaded)
            //{
            //    isvld = false;
            //    throw new Exception("Tax,Accounts and Address Information are updated but Vendor Information was unable to update because it was already uploaded. \nPlease contact your administrator.");
            //}
            if (entity.SelectedVendorID.ToUpper() != entity.TblVendor.VendorID.ToUpper())
            {
                if (entity.TblVendor.UploadStat)
                {
                    throw new Exception("Unable to Update Vendor ID. Vendor has been locked. \nPlease contact your Administrator.");
                }
            }

            if (string.IsNullOrEmpty(entity.TblVendor.CompanyName.ToUpper()))
            {
                if (string.IsNullOrEmpty(entity.TblVendor.FirstName) && string.IsNullOrEmpty(entity.TblVendor.MiddleName) && string.IsNullOrEmpty(entity.TblVendor.LastName))
                {
                    throw new Exception("Vendor should have Company Name/Full Name");
                }

                if (string.IsNullOrEmpty(entity.TblVendor.FirstName) && !string.IsNullOrEmpty(entity.TblVendor.MiddleName) && string.IsNullOrEmpty(entity.TblVendor.LastName))
                {
                    throw new Exception("Invalid Name for Vendor, It should have First Name/Last Name");
                }
            }

            if (entity.IsLocOutsourcedCasket)
            {
                throw new Exception("Unable to edit vendor for Local Outsouced Casket.");
            }
           
            return isvld;
        }

        public bool CanDelete(VendorParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanDeleteVendor(VendorParams entity)
        {
            bool isvld = true;

            if (entity.TblVendor == null)
            {
                throw new Exception("Vendor ID not found.");
            }

            if (entity.TblVendor.UploadStat)
            {
                throw new Exception("Unable to delete vendor because vendor is already uploaded.\nPlease contact your system administrator.");
            }

            foreach(TblVendorAddress items in entity.iListVendorAddress)
            {
                if (items.UploadStat == true)
                {
                    throw new Exception("Unable to delete deposit because vendor is already uploaded.\nPlease contact your system administrator.");
                }
            }

            foreach(TblVendorATC items in entity.iListVendorATC)
            {
                if (items.UploadStat == true)
                {
                    throw new Exception("Unable to delete deposit because vendor is already uploaded.\nPlease contact your system administrator.");
                }
            }

            foreach (TblVendorBankAccount items in entity.iListGridVendorBankAccount)
            {
                if (items.UploadStat == true)
                {
                    throw new Exception("Unable to delete deposit because vendor is already uploaded.\nPlease contact your system administrator.");
                }
            }


            return isvld;
        }

        public bool CanLookUp(VendorParams _VendorParams)
        {
            bool _isVld = true;

            if (string.IsNullOrEmpty(_VendorParams.qryVendor.Column))
            {
                throw new Exception("Unable to look up. Please select vendor search by.");
            }

            if (_VendorParams.qryVendor.Vendor.Length < 3)
            {
                throw new Exception("Unable to look up. Please type atleast 3 characters.");
            }

            return _isVld;
        }
    }
}
