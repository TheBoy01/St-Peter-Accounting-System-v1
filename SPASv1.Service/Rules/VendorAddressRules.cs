using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Parameter;
using SPASv1.Domain.Models;

namespace SPASv1.Service.Rules
{
    public class VendorAddressRules : IRules<VendorParams>
    {

        public bool CanCreate(VendorParams entity)
        {
            bool isvld = true;

            //if (entity.IsUploaded && entity.isEdit)
            //{
            //    isvld = false;
            //    throw new Exception("Unable to update because it is already uploaded. \nPlease contact your administrator.");	
            //}

            if (string.IsNullOrEmpty(entity.VendorID))
            {
                isvld = false;
                throw new Exception("Basic Information is Incomplete.");
            }

            if (!Utilities.Utility.IsValidEntity(entity.qryVendorAddressInfo))
            {
                isvld = false;
            }

            foreach (TblVendorAddress item in entity.iListVendorAddress)
            {
                if (!Utilities.Utility.IsValidEntity(entity.iListVendorAddress))
                {
                    isvld = false;
                }

                if (item.AddressNo == entity.qryVendorAddressInfo.AddressNo
                    && item.Street == entity.qryVendorAddressInfo.Street
                    && item.Barangay == entity.qryVendorAddressInfo.Barangay
                    && item.District == entity.qryVendorAddressInfo.District
                    && item.City == entity.qryVendorAddressInfo.City
                    && item.Province == entity.qryVendorAddressInfo.Province
                    && item.ZIPCode == entity.qryVendorAddressInfo.ZIPCode)
                {
                    throw new Exception("Duplicate Address is invalid.");
                }
            }

            return isvld;
        }

        public bool CanRead(VendorParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate(VendorParams entity)
        {
            bool isvld = true;
            //bool _Active = false;

            //if (!_Active)
            //{
            //    throw new Exception("Please select atleast 1 Default Bank.");
            //}

            if (entity.IsUploaded)
            {
                isvld = false;
                throw new Exception("Unable to Update because Address Information of the vendor has been uploaded. \nPlease Contact your administrator.");
            }

            if (string.IsNullOrEmpty(entity.SelectedAddressID))
            {
                throw new Exception("Select info you want to update.");
            }

            if (!Utilities.Utility.IsValidEntity(entity.qryVendorAddressInfo))
            {
                isvld = false;
            }

            //foreach (qryGrid_BankInfo item in entity.qryGrid_BankInfo)
            //{
            //    if (entity.qryBankinfo.BankAccountNo == item.AccountNo)
            //    {
            //        throw new Exception("Duplicate Account No. is invalid.");
            //    }
            //}

            //    {
            //        isvld = false;
            //        throw new Exception("Unable to Update because Bank Information of the vendor has been uploaded. \nPlease Contact your administrator.");
            //    }

            return isvld;
        }

        public bool CanDelete(VendorParams entity)
        {
            bool isvld = true;
            int Rows = 0;

            if (entity.IsUploaded && entity.isEdit)
            {
                isvld = false;
                throw new Exception("Unable to update because it is already uploaded. \nPlease contact your administrator.");	
            }

            foreach (TblVendorAddress item in entity.iListVendorAddress)
	        {
		        if (item.Active)
                {
                    Rows++;
                }
	        }

            //if (Rows <= 1 && entity.isEdit)
            //{
            //    isvld = false;
            //    throw new Exception("Info cannot be empty.");
            //}

            //if (foreach )
            //{
            //    
            //}

            return isvld;
        }

        public bool ValidateAddress(VendorParams entity)
        {

            bool isvld = true;
            bool _Default = false;

            foreach (TblVendorAddress Items in entity.iListVendorAddress)
            {
                if (Items.IsDefaultAddress && Items.Active)
                {
                    _Default = true;
                }
            }

            //if (!_Default)
            //{
            //    throw new Exception("Please select atleast 1 Default Address.");
            //}

            //to search if Entity has duplicate data
            bool Address = entity.iListVendorAddress
               .Any(s => entity.iListVendorAddress.Count(x => x.AddressNo == s.AddressNo && x.Street == s.Street && x.Active && s.Active) > 1);

            if (Address)
            {
                throw new Exception("Duplicate Address has detected.");
            }

            if (entity.HasMoreThanDefault)
            {
                throw new Exception("Unable to save. Address has more than 2 defaults.");
            }

            return isvld;
        }
    }
}
