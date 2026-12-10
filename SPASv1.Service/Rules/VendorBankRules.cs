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
    public class VendorBankRules : IRules<VendorParams>
    {
         ServiceUnit _ServiceUnit;

         public VendorBankRules()
        {
            _ServiceUnit = new ServiceUnit();
        }


         public bool CanCreate(VendorParams entity)
        {
            bool isvld = true;

            //if (entity.IsUploaded && entity.isEdit)
            //{
            //    isvld = false;
            //    throw new Exception("Unable to update because it is already uploaded. \nPlease contact your administrator.");
            //}

            if (!Utilities.Utility.IsValidEntity(entity.qryBankinfo))
            {
                isvld = false;
            }

            if (string.IsNullOrEmpty(entity.VendorID))
            {
                isvld = false;
                throw new Exception("Basic Information is Incomplete.");
            }

            if (entity.RefBank == null)
            {
                throw new Exception("Bank Name is incorrect. Please choose only the suggested bank name.");
            }

            if (entity.iListVendorBankAccount != null || entity.iListVendorBankAccount.Count > 0)
            {
                foreach (TblVendorBankAccount item in entity.iListVendorBankAccount)
                {
                    if (entity.qryBankinfo.BankAccountNo == item.AccountNo && item.Active)
                    {
                        throw new Exception("Duplicate Account No. is invalid.");
                    } 
                }
            }

            //if (entity.iListVendorBankAccount.Count > 0)
            //{
            //    foreach (TblVendorBankAccount item in entity.iListVendorBankAccount)
            //    {
                    switch (entity.qryBankinfo.BankCode)
                    {
                        case "BDO":
                            if (entity.qryBankinfo.BankAccountNo.Length != 10)
                            {
                                throw new Exception("Invalid BDO Account No. it should be equal to 10 characters.");
                            }
                            break;

                        case "UBP":
                            if (entity.qryBankinfo.BankAccountNo.Length != 12)
                            {
                                throw new Exception("Invalid UBP Account No. it should be equal to 12 characters..");
                            }
                            break;
                    }
            //    }
            //}
            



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

            //foreach (TblVendorBankAccount Items in entity.iListVendorBankAccount)
            //{
            //    if (Items.Active)
            //    {
            //        _Active = true;
            //    }
            //}

            //if (!_Active)
            //{
            //    throw new Exception("Please select atleast 1 Default Bank.");
            //}

            //foreach (TblVendorBankAccount GridItems in entity.iListGridVendorBankAccount)
            //{
            //    if (Items.VendorBankID == GridItems.VendorBankID && Items.VendorID == GridItems.VendorID && Items.AccountNo == GridItems.AccountNo)
            //    {
            //        throw new Exception("");
            //    }
            //}
            //}

            if (entity.IsUploaded)
            {
                isvld = false;
                throw new Exception("Unable to Update because Bank Information of the vendor has been uploaded. \nPlease Contact your administrator.");
            }

            if (string.IsNullOrEmpty(entity.SelectedAccountNo))
            {
                throw new Exception("Select info you want to update.");
            }

            if (!Utilities.Utility.IsValidEntity(entity.qryBankinfo))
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

            if (entity.RefBank == null)
            {
                throw new Exception("Bank Name is incorrect. Please choose only the suggested bank name.");
            }

            switch (entity.qryBankinfo.BankCode)
            {
                case "BDO":
                    if (entity.qryBankinfo.BankAccountNo.Length != 10)
                    {
                        throw new Exception("Invalid BDO Account No. it should be equal to 10 characters.");
                    }
                    break;

                case "UBP":
                    if (entity.qryBankinfo.BankAccountNo.Length != 12)
                    {
                        throw new Exception("Invalid UBP Account No. it should be equal to 12 characters..");
                    }
                    break;
            }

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

            if (entity.IsUploaded)
            {
                isvld = false;
                throw new Exception("Unable to remove because it is already uploaded. \nPlease contact your administrator.");
            }

            //foreach (TblVendorBankAccount item in entity.iListVendorBankAccount)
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

            //if (entity.iListVendorBankAccount.Count <= 1 && entity.isEdit && entity.)
            //{
            //    isvld = false;
            //    throw new Exception("Info cannot be empty.");
            //}

            return isvld;
        }

        //public bool CanInsertToGrid_TaxInfo(VendorParams _VendorParams)
        //{
           
        //}

        public bool ValidateBank(VendorParams entity)
        {
            bool isvld = true;
            bool _Default = false;

            //foreach (TblVendorBankAccount Items in entity.iListVendorBankAccount )
            //{
            //    if (Items.IsDefaultBank && Items.Active)
            //    {
            //        _Default = true;
            //    }
            //}

            //if (!_Default)
            //{
            //    throw new Exception("Please select atleast 1 Default Bank.");
            //}

            bool AccountNo = entity.iListVendorBankAccount
               .Any(s => entity.iListVendorBankAccount.Count(x => x.AccountNo == s.AccountNo && x.Active && s.Active) > 1);

            if (AccountNo)
            {
                throw new Exception("Duplicate Account No. has detected.");
            }

            if (entity.HasMoreThanDefault)
            {
                throw new Exception("Unable to save. Bank Account has more than 2 defaults.");
            }

            return isvld;
        }


    }
}
