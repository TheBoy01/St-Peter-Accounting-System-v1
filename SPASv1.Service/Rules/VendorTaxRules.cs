using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using SPASv1.Domain.Models;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Views;

namespace SPASv1.Service.Rules
{
    public class VendorTaxRules : IRules<VendorParams>
    {
        ServiceUnit _ServiceUnit;

        public VendorTaxRules()
        {
            _ServiceUnit = new ServiceUnit();
        }

        public bool CanCreate(VendorParams entity)
        {
            bool isvld = true;

            if (string.IsNullOrEmpty(entity.qryATC._ATCValue) || string.IsNullOrEmpty(entity.qryATC.ATC))
            {
                isvld = false;
                throw new Exception("ATC information is incompelete.");
            }



            if (entity.IsUploaded && entity.isEdit)
            {
                isvld = false;
                throw new Exception("Unable to update because it is already uploaded. \nPlease contact your administrator.");
            }

            if (string.IsNullOrEmpty(entity.VendorID))
            {
                isvld = false;
                throw new Exception("Basic Information is Incomplete.");
            }

            foreach (TblVendorATC item in entity.iListVendorATC)
            {
                if (item.ATC == entity.qryATC._ATCValue.Substring(0, 6) && item.Active)
                {
                    throw new Exception("Duplicate Tax is invalid.");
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
                throw new Exception("Unable to Update because Tax Information of the vendor has been uploaded. \nPlease Contact your administrator.");
            }

            if (string.IsNullOrEmpty(entity.ATC))
            {
                throw new Exception("Select info you want to update.");  
            }

            if (!Utilities.Utility.IsValidEntity(entity.qryATC))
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
            //int Rows = 0;

            if (entity.IsUploaded && entity.isEdit)
            {
                isvld = false;
                throw new Exception("Unable to update because it is already uploaded. \nPlease contact your administrator.");	
            }


            //foreach (TblVendorATC item in entity.iListVendorATC)
            //{
            //    if (item.Active)
            //    {
            //        Rows++;
            //    }
            //}

            //if (Rows <= 1 && entity.isEdit)
            //{
            //    isvld = false;
            //    throw new Exception("Info cannot be empty.");
            //}

            //if (entity.iListVendorATC.Count <= 1 && entity.isEdit)
            //{
            //        isvld = false;
            //        throw new Exception("Info cannot be empty.");
            //}

            return isvld;
        }

        public bool ValidateTax(VendorParams entity)
        {
            bool isvld = true;
            bool _Default = false;

            //if (entity.iListVendorATC.Count > 0)
            //{
            //    foreach (TblVendorATC Items in entity.iListVendorATC)
            //    {
            //        switch (Items.Active)
            //        { 
            //            case true:
            //                if (Items.IsDefaultATC)
            //                { _Default = true; }
            //                break;
            //        }
            //    }

            //    if (!_Default) 
            //    {
            //        throw new Exception("Please select atleast 1 Default Tax.");
            //    }
                
            //}

            //to search if Entity has duplicate data
            bool Tax = entity.iListVendorATC
               .Any(s => entity.iListVendorATC.Count(x => x.ATC == s.ATC && x.Active && s.Active) > 1);

            if (Tax)
            {
                throw new Exception("Duplicate Tax has detected.");
            }

            if (entity.HasMoreThanDefault)
            {
                throw new Exception("Unable to save. ATC has more than 2 defaults.");
            }

            return isvld;
        }
    }
}
