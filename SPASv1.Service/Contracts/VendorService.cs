using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Rules;
using System.Data;

namespace SPASv1.Service.Contracts
{
    public class VendorService
    {
        RepositoryUnit _RepositoryUnit;
        ServiceUnit _ServiceUnit;

        public VendorService()
        {
            _RepositoryUnit = new RepositoryUnit();
            _ServiceUnit = new ServiceUnit();
        }

        public IList<RefATCType> GetATCType()
        {
            return _RepositoryUnit.RefATCTypeRepository.ATCTypeList();
        }

        public IList<RefATC> GetATC(string ATCType)
        {
            return _RepositoryUnit.RefATCRepository.GetATC(ATCType);
        }

        public RefATC GetTaxInfo(qryTaxInfo qryTaxInfo)
        {
            return _RepositoryUnit.RefATCRepository.GetTaxInfo(qryTaxInfo);
        }

        public IList<RefBank> readRefBankList()
        {
            return _RepositoryUnit.RefBankRepository.readRefBankList();
        }

        public IList<RefBankAcctType> readRefAcctType()
        {
            return _RepositoryUnit.RefBankRepository.readRefBankAcctType();
        }

        public IList<RefVendorType> readRefVendorType()
        {
            return _RepositoryUnit.RefVendorRepository.readRefVendorType();
        }

        public IList<RefAddressType> readRefAddressType()
        {
            return _RepositoryUnit.RefAddressRepository.readRefAddressType();
        }

        public IList<qryVendorLookUp> SearchVendorByVendorID(string VendorID, string Column)
        {
            return _RepositoryUnit.TblVendorRepository.SearchVendor(VendorID, Column);
        }

        public TblVendor GetVendorInfo(qryVendor qryVendor)
        {
            return _RepositoryUnit.TblVendorRepository.GetVendorInfo(qryVendor);
        }

        public IList<TblVendorAddress> ReadVendorAddress(qryVendor qryVendor)
        {
            return _RepositoryUnit.TblVendorAddressRepository.ReadVendorAddress(qryVendor);
        }

        public IList<TblVendorATC> GetVendorATC(qryVendor qryVendor)
        {
            return _RepositoryUnit.TblVendorATCRepository.GetVendorATC(qryVendor);
        }

        public IList<TblVendorBankAccount> GetVendorBank(qryVendor qryVendor)
        {
            return _RepositoryUnit.TblVendorBankAccountRepository.GetVendorBankInfo(qryVendor);
        }

        public IList<refZipcode> readZipCode()
        {
            return _RepositoryUnit.RefZipcodeRepository.readZipCode();
        }

        public bool CanCreateVendor(TblVendor tblVendor, IList<TblVendorAddress> iListVendorAddress, IList<TblVendorATC> iListVendorATC, IList<TblVendorBankAccount> iListVendorBankAccount)
        {
            VendorParams VendorParams = new VendorParams();
            VendorParams.TblVendor = tblVendor;

            VendorParams.iListVendorAddress = iListVendorAddress;

            VendorParams.iListVendorATC = iListVendorATC;

            VendorParams.iListGridVendorBankAccount = iListVendorBankAccount;

            VendorRules VendorRules = new VendorRules();

            int _CountDefault = 0;

            VendorParams.HasMoreThanDefault = false;
            VendorParams.HasMoreThanDefault = CheckDefault(iListVendorAddress, iListVendorATC, iListVendorBankAccount);

            VendorParams.HasInvalidChar = string.Empty;

            if (Utilities.Utility.HasInvalidChar(tblVendor.VendorID))
            {
                VendorParams.HasInvalidChar = "Vendor ID";
            }
            if (Utilities.Utility.HasInvalidChar(tblVendor.DisplayName))
            {
                VendorParams.HasInvalidChar = "Name";
            }

            return VendorRules.CanCreate(VendorParams);
        }

        private bool CheckDefault(IList<TblVendorAddress> iListVendorAddress, IList<TblVendorATC> iListVendorATC, IList<TblVendorBankAccount> iListVendorBankAccount)
        {
            int _CountDefault = 0;
            bool _ReturnValue = false;

            foreach (TblVendorAddress item in iListVendorAddress)
            {
                if (item.IsDefaultAddress)
                {
                    _CountDefault++;
                }
                if (_CountDefault >= 2)
                {
                    _ReturnValue = true;
                    break;
                }
            }

            if (!_ReturnValue)
            {
                _CountDefault = 0;
                foreach (TblVendorATC item in iListVendorATC)
                {
                    if (item.IsDefaultATC)
                    {
                        _CountDefault++;
                    }
                    if (_CountDefault >= 2)
                    {
                        _ReturnValue = true;
                        break;
                    }
                }
            }

            if (!_ReturnValue)
            {
                _CountDefault = 0;
                foreach (TblVendorBankAccount item in iListVendorBankAccount)
                {
                    if (item.IsDefaultBank)
                    {
                        _CountDefault++;
                    }
                    if (_CountDefault >= 2)
                    {
                        _ReturnValue = true;
                        break;
                    }
                }
            }

            return _ReturnValue;
        }

        public void CreateVendor(TblVendor tblVendor)
        {
            if (string.IsNullOrEmpty(_RepositoryUnit.TblVendorRepository.CheckVendorID(tblVendor.VendorID)))
            {
                _RepositoryUnit.TblVendorRepository.Create(tblVendor);
            }
            else
            {
                _RepositoryUnit.TblVendorRepository.ActivateVendor(tblVendor.VendorID);
            }
        }

        public void CreateVendorAddressInfo(IList<TblVendorAddress> iList_TblVendorAddress)
        {
            TblVendorAddress entity;

            IList<TblVendorAddress> Checked_VendorAddressList = new List<TblVendorAddress>();

            if (iList_TblVendorAddress.Count > 0)
            {
                int CountDefault = 0;
                CountDefault = iList_TblVendorAddress.Where(r => r.IsDefaultAddress == true).Count();
                if (CountDefault <= 0)
                {
                    foreach (TblVendorAddress item in iList_TblVendorAddress)
                    {
                        item.IsDefaultAddress = true;
                        break;
                    }
                }
            }

            foreach (TblVendorAddress VendorAddressEntity in iList_TblVendorAddress)
            {
                VendorAddressEntity.AddressID = "";
                VendorAddressEntity.AddressID = _RepositoryUnit.TblVendorAddressRepository.GenerateAddressNo();
                VendorAddressEntity.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                VendorAddressEntity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                VendorAddressEntity.Active = true;

                entity = VendorAddressEntity;

                _RepositoryUnit.TblVendorAddressRepository.Create(entity);
            }
        }

        public void CreateVendorBankInfo(IList<TblVendorBankAccount> iList_TblVendorBank)
        {
            TblVendorBankAccount entity;

            if (iList_TblVendorBank.Count > 0)
            {
                int CountDefault = 0;
                CountDefault = iList_TblVendorBank.Where(r => r.IsDefaultBank == true).Count();
                if (CountDefault <= 0)
                {
                    foreach (TblVendorBankAccount item in iList_TblVendorBank)
                    {
                        item.IsDefaultBank = true;
                        break;
                    }
                }
            }

            foreach (TblVendorBankAccount VendorBankEntity in iList_TblVendorBank)
            {
                VendorBankEntity.VendorBankID = "";
                VendorBankEntity.VendorBankID = _RepositoryUnit.TblVendorBankAccountRepository.GenerateBankID();
                VendorBankEntity.Active = true;

                entity = new TblVendorBankAccount();
                entity = VendorBankEntity;


                _RepositoryUnit.TblVendorBankAccountRepository.Create(entity);
            }
        }

        public void CreateVendorATC(IList<TblVendorATC> iList_VendorATC)
        {
            if (iList_VendorATC.Count > 0)
            {
                int CountDefault = 0;
                CountDefault = iList_VendorATC.Where(r => r.IsDefaultATC == true).Count();
                if (CountDefault <= 0)
                {
                    foreach (TblVendorATC item in iList_VendorATC)
                    {
                        item.IsDefaultATC = true;
                        break;
                    }
                }
            }

            foreach (TblVendorATC VendorATCEntity in iList_VendorATC)
            {
                TblVendorATC entity;
                entity = VendorATCEntity;
                entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                entity.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                entity.Active = true;

                _RepositoryUnit.TblVendorATCRepository.Create(entity);
            }
        }

        public void DeleteVendorByVendorID(string VendorID)
        {
            _RepositoryUnit.TblVendorRepository.Delete(VendorID);
        }

        public void DeleteVendorAddressByVendorID(string VendorID)
        {
            _RepositoryUnit.TblVendorAddressRepository.UpdateActiveAddressByVendorID(VendorID);
        }

        public void DeleteVendorATCByVendorID(string VendorID)
        {
            _RepositoryUnit.TblVendorATCRepository.UpdateActiveATCByVendorID(VendorID);
        }

        public void DeleteVendorBankInfoByVendorID(string VendorID)
        {
            _RepositoryUnit.TblVendorBankAccountRepository.UpdateActiveBankInfoByVendorID(VendorID);
        }

        public bool IsATCExist(string VendorID, string VendorATC)
        {
            bool check = true;
            string exist;

            exist = _RepositoryUnit.TblVendorATCRepository.GetATCByIDandATC(VendorID, VendorATC);

            if (exist == string.Empty || exist == null)
            {
                check = false;
            }

            return check;
        }

        public bool CanInsertTax(IList<TblVendorATC> IList_VendorATC, qryATC qryATC, string VendorID, bool IsEdit)
        {
            VendorParams _VendorParams = new VendorParams();

            _VendorParams.iListVendorATC = IList_VendorATC;
            _VendorParams.ATC = qryATC.ATC;
            _VendorParams.VendorID = VendorID;
            _VendorParams.isEdit = IsEdit;
            _VendorParams.IsUploaded = _RepositoryUnit.TblVendorATCRepository.GetUploadStat(VendorID, qryATC.ATC);
            _VendorParams.qryATC = qryATC;
            VendorTaxRules _TaxInfoRules = new VendorTaxRules();

            return _TaxInfoRules.CanCreate(_VendorParams);
        }

        public bool IsExist(string VendorID)
        {
            var x = _RepositoryUnit.TblVendorRepository.GetVendorID(VendorID);
            if (x != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public bool CanInsertBank(IList<TblVendorBankAccount> iList_TblVendorBankAccount, qryBankinfo qryBankinfo, string VendorID, bool IsEdit)
        {
            VendorBankRules _BankInfoRules = new VendorBankRules();

            VendorParams _VendorParams = new VendorParams();

            _VendorParams.RefBank = _RepositoryUnit.RefBankRepository.ReadBankName(qryBankinfo);

            _VendorParams.iListVendorBankAccount = iList_TblVendorBankAccount;

            _VendorParams.qryBankinfo = qryBankinfo;

            _VendorParams.VendorID = VendorID;

            _VendorParams.isEdit = IsEdit;

            //_VendorParams.IsUploaded = _RepositoryUnit.TblVendorBankAccountRepository.IsUploaded(VendorID);

            return _BankInfoRules.CanCreate(_VendorParams);
        }

        public bool CanInsertAddress(qryVendorAddressInfo qryVendorAddress_Grid, string VendorID, IList<TblVendorAddress> IList_TblVendorAddress, bool IsEdit)
        {
            //AddressInfoRules _AddressInfoRules = new AddressInfoRules();
            //return _AddressInfoRules.CanInsertToGrid_AddressInfo(qryVendorAddress_Grid, VendorID);

            VendorParams _VendorParams = new VendorParams();

            _VendorParams.VendorID = VendorID;
            _VendorParams.qryVendorAddressInfo = qryVendorAddress_Grid;
            _VendorParams.iListVendorAddress = IList_TblVendorAddress;
            //_VendorParams.IsUploaded = _RepositoryUnit.TblVendorAddressRepository.IsUploaded(VendorID);

            VendorAddressRules _VendorAddressRules = new VendorAddressRules();

            return _VendorAddressRules.CanCreate(_VendorParams);
        }

        public bool CanReadVendor(string VendorID, IList<TblVendorAddress> VendorAddress, IList<TblVendorATC> VendorATC, IList<TblVendorBankAccount> VendorBankInfo)
        {
            VendorParams VendorParams = new VendorParams();

            VendorParams.VendorID = VendorID;

            VendorParams.iListVendorAddress = VendorAddress;

            VendorParams.iListVendorATC = VendorATC;

            VendorParams.iListGridVendorBankAccount = VendorBankInfo;

            VendorRules _VendorRules = new VendorRules();
            return _VendorRules.CanRead(VendorParams);
        }

        public RefATC ReadATC(string ATC)
        {
            return _RepositoryUnit.RefATCRepository.ReadATCDesc(ATC);
        }

        public bool CanDeleteVendor(qryVendor qryVendor)
        {
            VendorParams VendorParams = new VendorParams();

            VendorParams.TblVendor = ReadTblVendor(qryVendor.Vendor);

            VendorParams.iListVendorAddress = ReadVendorAddress(qryVendor);
            VendorParams.iListVendorATC = ReadVendorATC(qryVendor);
            VendorParams.iListGridVendorBankAccount = ReadVendorBankAccount(qryVendor);

            VendorRules _VendorRules = new VendorRules();
            return _VendorRules.CanDeleteVendor(VendorParams);
        }

        private IList<TblVendorBankAccount> ReadVendorBankAccount(qryVendor qryVendor)
        {
            return _RepositoryUnit.TblVendorBankAccountRepository.GetVendorBankInfo(qryVendor);
        }

        private IList<TblVendorATC> ReadVendorATC(qryVendor qryVendor)
        {
            return _RepositoryUnit.TblVendorATCRepository.GetVendorATC(qryVendor);
        }

        private TblVendor ReadTblVendor(object VendorID)
        {
            return _RepositoryUnit.TblVendorRepository.Read(VendorID);
        }

        public void DeleteVendor(string VendorID)
        {
            _RepositoryUnit.TblVendorRepository.UpdateActiveVendor(VendorID);
            _RepositoryUnit.TblVendorAddressRepository.UpdateActiveAddressByVendorID(VendorID);
            _RepositoryUnit.TblVendorATCRepository.UpdateActiveATCByVendorID(VendorID);
            _RepositoryUnit.TblVendorBankAccountRepository.UpdateActiveBankInfoByVendorID(VendorID);

        }

        public bool ValidateBankInfo(IList<TblVendorBankAccount> _TblVendorBankAccount)
        {
            VendorParams _VendorParams = new VendorParams();

            _VendorParams.iListVendorBankAccount = _TblVendorBankAccount;

            VendorBankRules _VendorBankRules = new VendorBankRules();

            int _CountDefault = 0;

            _VendorParams.HasMoreThanDefault = false;

            foreach (TblVendorBankAccount item in _TblVendorBankAccount)
            {
                if (item.IsDefaultBank)
                {
                    _CountDefault++;
                }
                if (_CountDefault >= 2)
                {
                    _VendorParams.HasMoreThanDefault = true;
                    break;
                }
            }

            return _VendorBankRules.ValidateBank(_VendorParams);
        }

        public bool ValidateTaxInfo(IList<TblVendorATC> _TblVendorATC)
        {
            VendorParams _VendorParams = new VendorParams();

            _VendorParams.iListVendorATC = _TblVendorATC;

            VendorTaxRules _VendorTaxRules = new VendorTaxRules();

            int _CountDefault = 0;

            _VendorParams.HasMoreThanDefault = false;

            foreach (TblVendorATC item in _TblVendorATC)
            {
                if (item.IsDefaultATC)
                {
                    _CountDefault++;
                }
                if (_CountDefault >= 2)
                {
                    _VendorParams.HasMoreThanDefault = true;
                    break;
                }
            }

            return _VendorTaxRules.ValidateTax(_VendorParams);
        }

        public bool ValidateAddressInfo(IList<TblVendorAddress> _TblVendorAddress)
        {
            VendorParams _VendorParams = new VendorParams();
            _VendorParams.iListVendorAddress = _TblVendorAddress;
            VendorAddressRules _VendorAddressRules = new VendorAddressRules();

            int _CountDefault = 0;

            _VendorParams.HasMoreThanDefault = false;

            foreach (TblVendorAddress item in _TblVendorAddress)
            {
                if (item.IsDefaultAddress)
                {
                    _CountDefault++;
                }
                if (_CountDefault >= 2)
                {
                    _VendorParams.HasMoreThanDefault = true;
                    break;
                }
            }


            return _VendorAddressRules.ValidateAddress(_VendorParams);
        }

        public void UpdateVendor(TblVendor tblVendor, string VendorID)
        {
            tblVendor.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
            _RepositoryUnit.TblVendorRepository.Update(tblVendor, VendorID);
        }

        public void UpdateBank(IList<TblVendorBankAccount> BankInfo_List, string VendorID)
        {
            //_RepositoryUnit.TblVendorBankAccountRepository.UpdateActiveBankInfoByVendorID(VendorID);

            //TblVendorBankAccount entity;

            TblVendorBankAccount entity;

            if (BankInfo_List.Count > 0)
            {
                int CountDefault = 0;
                CountDefault = BankInfo_List.Where(r => r.IsDefaultBank == true).Count();
                if (CountDefault <= 0)
                {
                    foreach (TblVendorBankAccount item in BankInfo_List)
                    {
                        item.IsDefaultBank = true;
                        break;
                    }
                }
            }

            _RepositoryUnit.TblVendorBankAccountRepository.UpdateActiveBankInfoByVendorID(VendorID);

            foreach (TblVendorBankAccount item in BankInfo_List)
            {
                var oldEntity = _RepositoryUnit.TblVendorBankAccountRepository.ReadByVendorBankID(item.VendorBankID);

                if (oldEntity == null)
                {
                    TblVendorBankAccount _FindSameAccountNo = _RepositoryUnit.TblVendorBankAccountRepository.GetSameAccountNo(item.AccountNo, item.VendorID, item.BankCode);

                    if (_FindSameAccountNo != null)
                    {
                        entity = item;
                        entity.VendorBankID = _FindSameAccountNo.VendorBankID;
                        entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

                        _RepositoryUnit.TblVendorBankAccountRepository.UpdateByAccountNoAndBankCode(entity);
                    }
                    else
                    {
                        //insert 
                        item.VendorBankID = "";
                        item.VendorBankID = _RepositoryUnit.TblVendorBankAccountRepository.GenerateBankID();
                        entity = item;
                        entity.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                        entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                        _RepositoryUnit.TblVendorBankAccountRepository.Create(entity);
                    }
                }
                else
                {
                    entity = item;
                    entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                    _RepositoryUnit.TblVendorBankAccountRepository.UpdateBankByBankID(entity);
                }
            }

            //DEACTIVATE DELETED IN VENDOR Bank
            //_RepositoryUnit.TblVendorBankAccountRepository.EmptyDefaultBankAcct(VendorID);
            //foreach (TblVendorBankAccount item in BankInfo_List)
            //{
            //    _RepositoryUnit.TblVendorBankAccountRepository.UpdateByAccountNo(_CurrentVendorBank_item.VendorBankID);
            //}

            //IList<TblVendorBankAccount> _CurrentVendorBank = new List<TblVendorBankAccount>();
            //qryVendor _qryVendor = new qryVendor();
            //_qryVendor.VendorID = VendorID;
            //_CurrentVendorBank = _RepositoryUnit.TblVendorBankAccountRepository.GetVendorBank(_qryVendor);
            //foreach (TblVendorBankAccount _CurrentVendorBank_item in _CurrentVendorBank)
            //{
            //    if (BankInfo_List.Count <= 0)
            //    {
            //        _RepositoryUnit.TblVendorBankAccountRepository.DeactivateBankAcctByBankID(_CurrentVendorBank_item.VendorBankID);
            //        continue;
            //    }
            //    foreach (TblVendorBankAccount item in BankInfo_List)
            //    {
            //        if (item.VendorBankID != _CurrentVendorBank_item.VendorBankID)
            //        {
            //            _RepositoryUnit.TblVendorBankAccountRepository.DeactivateBankAcctByBankID(_CurrentVendorBank_item.VendorBankID);
            //        }
            //    }
            //}
            //DEACTIVATE DELETED IN VENDOR Bank GRID//
        }

        public void UpdateTax(IList<TblVendorATC> Tax_List, string VendorID, string User)
        {
            TblVendorATC entity;

            if (Tax_List.Count > 0)
            {
                int CountDefault = 0;
                CountDefault = Tax_List.Where(r => r.IsDefaultATC == true && r.ATC != "NA" && r.ATCType != "NA").Count();
                if (CountDefault <= 0)
                {
                    foreach (TblVendorATC item in Tax_List)
                    {
                        item.IsDefaultATC = true;
                        break;
                    }
                }
            }

            _RepositoryUnit.TblVendorATCRepository.UpdateActiveATCByVendorID(VendorID);

            foreach (TblVendorATC item in Tax_List)
            {
                if (item.ATC == "NA" && item.ATCType == "NA")
                {
                    continue;
                }
                var oldEntity = _RepositoryUnit.TblVendorATCRepository.ReadOldEntity(item.VendorID, item.ATC);

                if (oldEntity == null)
                {
                    //var _FindSameAccountNo = _RepositoryUnit.TblVendorBankAccountRepository.FindSameAccountNo(item.AccountNo);

                    //if (_FindSameAccountNo.Count > 0)
                    //{
                    //    entity = item;
                    //    _RepositoryUnit.TblVendorBankAccountRepository.Update(entity);
                    //}
                    //else
                    //{
                    //insert 
                    //item.VendorBankID = "";
                    //item.VendorBankID = _RepositoryUnit.TblVendorBankAccountRepository.GenerateBankID();
                    entity = item;
                    entity.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                    entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();

                    _RepositoryUnit.TblVendorATCRepository.Create(entity);
                    //}
                }
                else
                {
                    entity = item;
                    entity.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                    entity.EditUser = User;
                    _RepositoryUnit.TblVendorATCRepository.UpdateVendorATCByIDandATC(entity);
                    //_RepositoryUnit.TblVendorBankAccountRepository.Update(entity);
                }
            }

            //DEACTIVATE DELETED IN VENDOR Address
            //IList<TblVendorATC> _CurrentVendorATC = new List<TblVendorATC>();
            //qryVendor _qryVendor = new qryVendor();
            //_qryVendor.VendorID = VendorID;
            //_CurrentVendorATC = _RepositoryUnit.TblVendorATCRepository.GetVendorATC(_qryVendor);
            //foreach (TblVendorATC _CurrentATC in _CurrentVendorATC)
            //{
            //    if (Tax_List.Count <= 0)
            //    {
            //        _RepositoryUnit.TblVendorATCRepository.DeactivateVendorATCByIDandATC(VendorID, _CurrentATC.ATC);
            //        continue;
            //    }
            //    foreach (TblVendorATC item in Tax_List)
            //    {
            //        if (item.ATC != _CurrentATC.ATC)
            //        {
            //            _RepositoryUnit.TblVendorATCRepository.DeactivateVendorATCByIDandATC(VendorID, _CurrentATC.ATC);
            //        }
            //    }
            //}
            //DEACTIVATE DELETED IN VENDOR VENDOR Address GRID//

        }

        public void UpdateAddress(IList<TblVendorAddress> VendorAddress_List, string VendorID)
        {
            TblVendorAddress entity;

            if (VendorAddress_List.Count > 0)
            {
                int CountDefault = 0;
                CountDefault = VendorAddress_List.Where(r => r.IsDefaultAddress == true).Count();
                if (CountDefault <= 0)
                {
                    foreach (TblVendorAddress item in VendorAddress_List)
                    {
                        item.IsDefaultAddress = true;
                        break;
                    }
                }
            }

            _RepositoryUnit.TblVendorAddressRepository.UpdateActiveAddressByVendorID(VendorID);

            foreach (TblVendorAddress item in VendorAddress_List)
            {
                var oldEntity = _RepositoryUnit.TblVendorAddressRepository.ReadByAddressID(item.AddressID);

                if (oldEntity == null)
                {
                    //var _FindSameAccountNo = _RepositoryUnit.TblVendorBankAccountRepository.FindSameAccountNo(item.AccountNo);

                    //if (_FindSameAccountNo.Count > 0)
                    //{
                    //    entity = item;
                    //    _RepositoryUnit.TblVendorBankAccountRepository.Update(entity);
                    //}
                    //else
                    //{
                    //insert 
                    //item.AddressID = "";
                    item.AddressID = _RepositoryUnit.TblVendorAddressRepository.GenerateAddressNo();
                    item.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                    item.AuditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                    entity = item;
                    _RepositoryUnit.TblVendorAddressRepository.Create(entity);
                    //}
                }
                else
                {
                    item.EditDate = _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                    entity = item;
                    _RepositoryUnit.TblVendorAddressRepository.Update(entity);
                }
            }

            //DEACTIVATE DELETED IN VENDOR ATC GRID//
            //IList<TblVendorAddress> _CurrentVendorAddress = new List<TblVendorAddress>();
            //qryVendor _qryVendor = new qryVendor();
            //_qryVendor.VendorID = VendorID;
            //_CurrentVendorAddress = _RepositoryUnit.TblVendorAddressRepository.GetAllVendorAddress(_qryVendor);
            //foreach (TblVendorAddress _CurrentAddress in _CurrentVendorAddress)
            //{
            //    if (VendorAddress_List.Count <= 0)
            //    {
            //        _RepositoryUnit.TblVendorAddressRepository.DeactivateAddressByAddressID(_CurrentAddress.AddressID);
            //        continue;
            //    }

            //    foreach (TblVendorAddress item in VendorAddress_List)
            //    {
            //        if (item.AddressID != _CurrentAddress.AddressID)
            //        {
            //            _RepositoryUnit.TblVendorAddressRepository.DeactivateAddressByAddressID(_CurrentAddress.AddressID);
            //        }
            //    }
            //}
        }

        public bool CanRemoveBank(IList<TblVendorBankAccount> iList_VendorBankAccount,
                                  bool IsEdit,
                                  string VendorID,
                                  string SelectedAccountNo)
        {
            VendorParams _VendorParams = new VendorParams();
            _VendorParams.iListVendorBankAccount = iList_VendorBankAccount;
            _VendorParams.VendorID = VendorID;
            _VendorParams.isEdit = IsEdit;
            _VendorParams.IsUploaded = _RepositoryUnit.TblVendorBankAccountRepository.GetUploadStat(SelectedAccountNo, VendorID);
            VendorBankRules _VendorBankRules = new VendorBankRules();
            return _VendorBankRules.CanDelete(_VendorParams);
        }

        public bool CanRemoveTax(IList<TblVendorATC> iList_VendorTAX, string ATC, string VendorID, bool IsEdit)
        {
            VendorParams _VendorParams = new VendorParams();
            _VendorParams.iListVendorATC = iList_VendorTAX;
            _VendorParams.ATC = ATC;
            _VendorParams.isEdit = IsEdit;
            _VendorParams.IsUploaded = _RepositoryUnit.TblVendorATCRepository.GetUploadStat(VendorID, ATC);
            VendorTaxRules _VendorTaxRules = new VendorTaxRules();
            return _VendorTaxRules.CanDelete(_VendorParams);
        }

        public bool CanRemoveAddress(IList<TblVendorAddress> iList_VendorAddress,
                                     string VendorID,
                                     qryVendorAddressInfo qryVendorAddressInfo,
                                     bool IsEdit,
                                     string SelectedAddressID)
        {
            VendorParams _VendorParams = new VendorParams();
            _VendorParams.iListVendorAddress = iList_VendorAddress;
            _VendorParams.isEdit = IsEdit;
            _VendorParams.qryVendorAddressInfo = qryVendorAddressInfo;
            _VendorParams.IsUploaded = _RepositoryUnit.TblVendorAddressRepository.GetUploadStat(VendorID, SelectedAddressID);
            VendorAddressRules _VendorAddressRules = new VendorAddressRules();
            return _VendorAddressRules.CanDelete(_VendorParams);
        }

        public bool CanUpdateVendor(string SelectedVendorID, TblVendor TblVendor, IList<TblVendorBankAccount> TblVendorBankAccount, IList<TblVendorATC> TblVendorATC, IList<TblVendorAddress> TblVendorAddress)
        {
            VendorParams _VendorParams = new VendorParams();
            _VendorParams.SelectedVendorID = SelectedVendorID;

            _VendorParams.VendorIsUnique = true;
            _VendorParams.IsLocOutsourcedCasket = false;

            if (SelectedVendorID != TblVendor.VendorID)
            {
                TblVendor _TblVEndorCheck = new TblVendor();
                _TblVEndorCheck = ReadTblVendor(TblVendor.VendorID);
                if (_TblVEndorCheck != null)
                {
                    _VendorParams.VendorIsUnique = false;
                }
                else
                {
                    _VendorParams.VendorIsUnique = true;
                }
            }
            //else
            //{

            //} 
            _VendorParams.iListVendorBankAccount = TblVendorBankAccount;
            _VendorParams.IsUploaded = _RepositoryUnit.TblVendorRepository.GetUploadStat(TblVendor.VendorID);

            //if (_VendorParams.IsUploaded)
            //{
            //    UpdateBank(TblVendorBankAccount,TblVendor.VendorID);
            //    UpdateTax(TblVendorATC,TblVendor.VendorID);
            //    UpdateAddress(TblVendorAddress,TblVendor.VendorID);
            //}

            _VendorParams.TblVendor = TblVendor;
            if (!string.IsNullOrEmpty(_RepositoryUnit.TblDataSourceHdrRepository.CheckLocOutsourcedCasket(TblVendor.VendorID)))
            {
                _VendorParams.IsLocOutsourcedCasket = true;
            }

            _VendorParams.HasInvalidChar = string.Empty;

            if (Utilities.Utility.HasInvalidChar(TblVendor.VendorID))
            {
                _VendorParams.HasInvalidChar = "Vendor ID";
            }
            if (Utilities.Utility.HasInvalidChar(TblVendor.DisplayName))
            {
                _VendorParams.HasInvalidChar = "Name";
            }

            VendorRules _VendorRules = new VendorRules();
            return _VendorRules.CanUpdate(_VendorParams);
        }

        public bool CanUpdateBank(IList<TblVendorBankAccount> TblVendorBankAccount,
                                  qryBankinfo qryBankinfo,
                                  qryVendor qryVendor,
                                  string AccountNo)
        {
            VendorParams _VendorParams = new VendorParams();
            _VendorParams.RefBank = _RepositoryUnit.RefBankRepository.ReadBankName(qryBankinfo);
            //_VendorParams.iListVendorBankAccount = iList_TblVendorBankAccount;
            _VendorParams.iListVendorBankAccount = TblVendorBankAccount;
            //_VendorParams.iListGridVendorBankAccount = iList_TblVendorBankAccount;
            _VendorParams.qryBankinfo = qryBankinfo;
            _VendorParams.IsUploaded = _RepositoryUnit.TblVendorBankAccountRepository.GetUploadStat(AccountNo, qryVendor.Vendor);
            _VendorParams.SelectedAccountNo = AccountNo;
            //_VendorParams.iListVendorBankAccount = _RepositoryUnit.TblVendorBankAccountRepository.ReadVendorBankAccount(qryVendor.VendorID);
            VendorBankRules _VendorBankRules = new VendorBankRules();
            return _VendorBankRules.CanUpdate(_VendorParams);
        }

        public bool CanUpdateTax(IList<TblVendorATC> _TblVendorATC, qryATC qryATC, string VendorID, string SelectedATC)
        {
            VendorParams _VendorParams = new VendorParams();
            _VendorParams.iListVendorATC = _TblVendorATC;
            _VendorParams.qryATC = qryATC;
            _VendorParams.ATC = SelectedATC;
            _VendorParams.IsUploaded = _RepositoryUnit.TblVendorATCRepository.GetUploadStat(SelectedATC, VendorID);

            VendorTaxRules _VendorTaxRules = new VendorTaxRules();
            return _VendorTaxRules.CanUpdate(_VendorParams);
        }

        public bool CanUpdateAddress(IList<TblVendorAddress> _TblVendorAddress, qryVendorAddressInfo qryVendorAddressInfo, string AddressID, qryVendor qryVendor)
        {
            VendorParams _VendorParams = new VendorParams();
            _VendorParams.iListVendorAddress = _TblVendorAddress;
            _VendorParams.qryVendorAddressInfo = qryVendorAddressInfo;
            _VendorParams.SelectedAddressID = AddressID;

            _VendorParams.IsUploaded = _RepositoryUnit.TblVendorAddressRepository.GetUploadStat(qryVendor.Vendor, AddressID);
            //_VendorParams.IsUploaded = _RepositoryUnit.

            VendorAddressRules _VendorAddressRules = new VendorAddressRules();
            return _VendorAddressRules.CanUpdate(_VendorParams);
        }

        public IList<RefATC> GetRefATCList()
        {
            return _RepositoryUnit.RefATCRepository.ATCList();
        }

        public bool CanLookUpVendor(qryVendor qryVendor)
        {
            VendorParams _VendorParams = new VendorParams();
            _VendorParams.qryVendor = qryVendor;
            //_VendorParams.iListVendorATC = _TblVendorATC; 

            VendorRules _VendorRules = new VendorRules();
            return _VendorRules.CanLookUp(_VendorParams);
        }

        public List<TblVendor> GetVendorList(string SearchString)
        {
            return _RepositoryUnit.TblVendorRepository.GetTblVendorList(SearchString);
        }

        public List<TblVendorAddress> GetVendorAddressList(string SearchString)
        {
            return _RepositoryUnit.TblVendorAddressRepository.GetTblVendorAddressList(SearchString);
        }

        public List<TblVendorATC> GetATCList(string SearchString)
        {
            return _RepositoryUnit.TblVendorATCRepository.GetTblVendorATCList(SearchString);
        }

        public List<TblVendorBankAccount> GetVendorBankAcctList(string SearchString)
        {
            return _RepositoryUnit.TblVendorBankAccountRepository.GetTblVendorBankAcctList(SearchString);
        }

        public List<TblVendorContact> GetVendorContactList(string SearchString)
        {
            return _RepositoryUnit.TblVendorContactRepository.GetTblVendorContactList(SearchString);
        }

        public DataTable ReturnDt<T>(List<T> _GenericList)
        {
            return Utilities.Utility.ToDataTable(_GenericList);
        }

        public DateTime GetServerDate()
        {
            return _RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
        }
    }
}
