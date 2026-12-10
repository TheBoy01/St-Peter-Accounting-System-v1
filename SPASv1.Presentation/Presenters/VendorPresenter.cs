using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;
using ClosedXML.Excel;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views; 
using System.IO;

namespace SPASv1.Presentation.Presenters
{
   public class VendorPresenter
    {
       IVendorView _IVendorView;
       private ServiceUnit _ServiceUnit;
       private XLWorkbook wb;

       public VendorPresenter(IVendorView IVendorView)
       {
           this._IVendorView = IVendorView;
           _ServiceUnit = new ServiceUnit();
           Change += IVendorView.GetMessage;
       }

       public void readATCType()
       {
           try
           {
               this._IVendorView.RefATCType_IList = _ServiceUnit.VendorService.GetATCType();
           }

           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
           }
       }

       public void GetATC()
       {
           try
           {
               this._IVendorView.RefATC_IList = _ServiceUnit.VendorService.GetATC(_IVendorView.SelectedATCType);
               //this._IVendorView.RefATC_IList = _ServiceUnit.VendorService.GetATCList();
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
           }
       }

       public void GetTaxInfo()
       {
           try
           {
               this._IVendorView.RefATC = _ServiceUnit.VendorService.GetTaxInfo(_IVendorView.qryTaxInfo);
           }
           catch (Exception e)
           {

               this.NotifyInterface(e.Message, false);
           }
       }

       public void readRefBankList()
       {
           try
           {
               _IVendorView.RefBankList = _ServiceUnit.VendorService.readRefBankList();
           }
           catch (Exception e)
           {

               this.NotifyInterface(e.Message, false);
           }
       }

       public void readRefBankAcctType()
       {
           try
           {
               _IVendorView.RefBankAcctTypeList = _ServiceUnit.VendorService.readRefAcctType();
           }
           catch (Exception e)
           {

               this.NotifyInterface(e.Message, false);
           }
       }

       public void readRefVendorType()
       {
           try
           {
               _IVendorView.RefVendorTypeList = _ServiceUnit.VendorService.readRefVendorType();
           }
           catch (Exception e)
           {

               this.NotifyInterface(e.Message, false);
           }
       }

       public void readRefAddressType()
       {
           try
           {
               _IVendorView.RefAddressTypeList = _ServiceUnit.VendorService.readRefAddressType();
           }
           catch (Exception e)
           {

               this.NotifyInterface(e.Message, false);
           }
       }

       public void GetVendorByVendorID()
       {
           try
           {
               this._IVendorView.qryVendorLookUp = _ServiceUnit.VendorService.SearchVendorByVendorID(_IVendorView.qrySearchVendor.Vendor,_IVendorView.qrySearchVendor.Column);
           }
           catch (Exception e)
           {

               this.NotifyInterface(e.Message, false);
           }
       }

       public void GetVendorByVendorName()
       {
           try
           {
               this._IVendorView.qryVendorLookUp = _ServiceUnit.VendorService.SearchVendorByVendorID(_IVendorView.qrySearchVendor.Vendor, "DisplayName");
           }
           catch (Exception e)
           {

               this.NotifyInterface(e.Message, false);
           }
       }

       public void ReadVendorInfo()
       {
           try
           {
               this._IVendorView.TblVendor = _ServiceUnit.VendorService.GetVendorInfo(_IVendorView.qrySearchVendor);
           }
           catch (Exception e)
           {
               _IVendorView.CanRead = false;
               this.NotifyInterface(e.Message, false);
           }
       }

       public void ReadVendorAddress()
       {
           try
           {
               this._IVendorView.tblVendorAddress = _ServiceUnit.VendorService.ReadVendorAddress(_IVendorView.qrySearchVendor);
           }
           catch (Exception e)
           {
               _IVendorView.CanRead = false;
               this.NotifyInterface(e.Message, false);
           }
       }


       public void ReadVendorATC()
       {
           try
           {
               this._IVendorView.TblVendorATC = _ServiceUnit.VendorService.GetVendorATC(_IVendorView.qrySearchVendor);
           }
           catch (Exception e)
           {
               _IVendorView.CanRead = false;
               this.NotifyInterface(e.Message, false);
           }
       }

       public void ReadVendorBankInfo()
       {
           try
           {
               this._IVendorView.TblVendorBankAccount = _ServiceUnit.VendorService.GetVendorBank(_IVendorView.qrySearchVendor);
           }
           catch (Exception e)
           {
               _IVendorView.CanRead = false;
               this.NotifyInterface(e.Message, false);
           }
       }

       public void readZipCode()
       {
           try
           {
               _IVendorView.refZipcode = _ServiceUnit.VendorService.readZipCode();
           }
           catch (Exception e)
           {

               this.NotifyInterface(e.Message, false);
           }
       }

       public void CanInsertAddress()
       {
           try
           {
               _IVendorView.CanInsertToGrid = _ServiceUnit.VendorService.CanInsertAddress(_IVendorView.qryVendorAddressInfo,
                                                                                          _IVendorView.qrySearchVendor.Vendor,
                                                                                          _IVendorView.tblVendorAddress,
                                                                                          _IVendorView.IsEdit);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanInsertToGrid = false;
           }
       }

       public void CanInsertBank()
       {
           try
           {
               _IVendorView.CanInsertToGrid = _ServiceUnit.VendorService.CanInsertBank(_IVendorView.TblVendorBankAccount,
                                                                                       _IVendorView.qryBankAccount,
                                                                                       _IVendorView.SelectedVendorID,
                                                                                       _IVendorView.IsEdit);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanInsertToGrid = false;
           }
       }

       public void CanInsertTax()
       {
           try
           {
               _IVendorView.CanInsertToGrid = _ServiceUnit.VendorService.CanInsertTax(_IVendorView.TblVendorATC,
                                                                                      _IVendorView.qryATC,
                                                                                      _IVendorView.qrySearchVendor.Vendor,
                                                                                      _IVendorView.IsEdit);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanInsertToGrid = false;
           }
       }

       public void CanCreate()
       {
           try
           {
               _IVendorView.CanCreateVendor = _ServiceUnit.VendorService.CanCreateVendor(_IVendorView.TblVendor,
                                                                                         _IVendorView.tblVendorAddress,
                                                                                         _IVendorView.TblVendorATC,
                                                                                         _IVendorView.TblVendorBankAccount);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanCreateVendor = false;
           }
       }

       public void CanRead()
       {
           try
           {
               _IVendorView.CanRead = _ServiceUnit.VendorService.CanReadVendor(_IVendorView.qrySearchVendor.Vendor,
                                                                               _IVendorView.tblVendorAddress,
                                                                               _IVendorView.TblVendorATC,
                                                                               _IVendorView.TblVendorBankAccount);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanRead = false;
           }
       }
     

       private event EventHandler<ChangeEventArgs> Change;

       private void OnChange(ChangeEventArgs e)
       {
           if (Change != null)
           {
               Change(this, e);
           }
       }

       private void NotifyInterface(string message, bool success)
       {
           OnChange(new ChangeEventArgs { Message = message, Success = success });
           
       }

       //public void GenerateAddressID()
       //{
       //    try
       //    {
       //        _IVendorView.VendorAddressID = _ServiceUnit.VendorService.GenerateAddressID(_IVendorView.TmpVar);
       //    }
       //    catch (Exception)
       //    {
               
       //        throw;
       //    }
       //}

       public void CreateVendor()
       {
           try
           {
              _ServiceUnit.VendorService.CreateVendor(_IVendorView.TblVendor);

           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanCreateVendor = false;
           }
       }

       public void CreateVendorAddress()
       {
           try
           {
               _ServiceUnit.VendorService.CreateVendorAddressInfo(_IVendorView.tblVendorAddress);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanCreateVendor = false;
           }
       }

       public void CreateVendorATC()
       {
           try
           {
               _ServiceUnit.VendorService.CreateVendorATC(_IVendorView.TblVendorATC);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanCreateVendor = false;
           }
       }

       public void CreateVendorBankInfo()
       {
           try
           {
               _ServiceUnit.VendorService.CreateVendorBankInfo(_IVendorView.TblVendorBankAccount);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanCreateVendor = false;
           }
       }

       public void DeleteVendorByVendorID()
       {
           _ServiceUnit.VendorService.DeleteVendorByVendorID(_IVendorView.SelectedVendorID);
       }

       public void DeleteVendorAddressByVendorID()
       {
           _ServiceUnit.VendorService.DeleteVendorAddressByVendorID(_IVendorView.SelectedVendorID);
       }

       public void DeleteVendorATCByVendorID()
       {
           _ServiceUnit.VendorService.DeleteVendorATCByVendorID(_IVendorView.SelectedVendorID);
       }

       public void DeleteVendorBankInfoByVendorID()
       {
           _ServiceUnit.VendorService.DeleteVendorBankInfoByVendorID(_IVendorView.SelectedVendorID);
       }

       public void ReadATC()
       {
           try
           {
               _IVendorView.RefATC = _ServiceUnit.VendorService.ReadATC(_IVendorView.ATCDesc);
           }
           catch (Exception e)
           {
                this.NotifyInterface(e.Message, false);
           }
       }

       public void CanDelete()
       {
           try
           {
               _IVendorView.CanDelete = _ServiceUnit.VendorService.CanDeleteVendor(_IVendorView.qrySearchVendor);
           }
           catch (Exception e)
           {
               _IVendorView.CanDelete = false;
               this.NotifyInterface(e.Message, false);
           }
       }

       public void DeleteVendor()
       {
           try
           {
               _ServiceUnit.VendorService.DeleteVendor(_IVendorView.SelectedVendorID);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
           }
       }

       public void CanEdit()
       {
           try
           {


           }
           catch (Exception)
           {
               
               throw;
           }
       }

       public void CanUpdate()
       {
           try
           {
               _IVendorView.CanUpdate = _ServiceUnit.VendorService.CanUpdateVendor(_IVendorView.SelectedVendorID.ToUpper(),_IVendorView.TblVendor, _IVendorView.TblVendorBankAccount, _IVendorView.TblVendorATC, _IVendorView.tblVendorAddress);
               _IVendorView.CanUpdate = _ServiceUnit.VendorService.ValidateBankInfo(_IVendorView.TblVendorBankAccount);
               _IVendorView.CanUpdate = _ServiceUnit.VendorService.ValidateTaxInfo(_IVendorView.TblVendorATC);
               _IVendorView.CanUpdate = _ServiceUnit.VendorService.ValidateAddressInfo(_IVendorView.tblVendorAddress);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanUpdate = false;
           }
       }

       public void CanUpdateAddress()
       {
           try
           {
               _IVendorView.CanUpdate = _ServiceUnit.VendorService.CanUpdateAddress(_IVendorView.tblVendorAddress,
                                                                                    _IVendorView.qryVendorAddressInfo,
                                                                                    _IVendorView.SelectedAddressID,
                                                                                    _IVendorView.qrySearchVendor);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanUpdate = false;
           }
       }

       public void CanUpdateBankInfo()
       {
           try
           {
               _IVendorView.CanUpdate = _ServiceUnit.VendorService.CanUpdateBank(_IVendorView.TblVendorBankAccount, 
                                                                                 _IVendorView.qryBankAccount, 
                                                                                 _IVendorView.qrySearchVendor, 
                                                                                 _IVendorView.SelectedBankAccountNo);

           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanUpdate = false;
           }
       }

       public void CanUpdateTaxInfo()
       {
           try
           {
               _IVendorView.CanUpdate = _ServiceUnit.VendorService.CanUpdateTax(_IVendorView.TblVendorATC, 
                                                                                _IVendorView.qryATC,
                                                                                _IVendorView.SelectedVendorID, 
                                                                                _IVendorView.SelectedATC);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanUpdate = false;
           }

         
       }

       public void CanRemoveAddress()
       {
           try
           {
               _IVendorView.CanDelete = _ServiceUnit.VendorService.CanRemoveAddress(_IVendorView.tblVendorAddress,
                                                                                    _IVendorView.SelectedVendorID,
                                                                                    _IVendorView.qryVendorAddressInfo,
                                                                                    _IVendorView.IsEdit,
                                                                                    _IVendorView.SelectedAddressID);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanDelete = false;
           }
       }

       public void CanRemoveBank()
       {
           try
           {
               _IVendorView.CanDelete = _ServiceUnit.VendorService.CanRemoveBank(_IVendorView.TblVendorBankAccount,
                                                                                 _IVendorView.IsEdit,
                                                                                 _IVendorView.SelectedVendorID,
                                                                                 _IVendorView.SelectedBankAccountNo);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanDelete = false;
           }
       }

       public void CanRemoveTax()
       {
           try
           {
                _IVendorView.CanDelete = _ServiceUnit.VendorService.CanRemoveTax(_IVendorView.TblVendorATC,_IVendorView.qryATC.ATC,
                                                                                 _IVendorView.SelectedVendorID,_IVendorView.IsEdit);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanDelete = false;
           }
       }

       public void UpdateVendor()
       {
           try
           {
              _ServiceUnit.VendorService.UpdateVendor(_IVendorView.TblVendor,_IVendorView.SelectedVendorID);
              _ServiceUnit.VendorService.UpdateBank(_IVendorView.TblVendorBankAccount, _IVendorView.SelectedVendorID);
              _ServiceUnit.VendorService.UpdateTax(_IVendorView.TblVendorATC, _IVendorView.SelectedVendorID,_IVendorView.UserEmpCode);
              _ServiceUnit.VendorService.UpdateAddress(_IVendorView.tblVendorAddress, _IVendorView.SelectedVendorID);
           }
           catch (Exception e)
           { 
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanUpdate = false;
           }
       }

       public void UpdateBankInfo()
       {
           try
           {
               _ServiceUnit.VendorService.UpdateBank(_IVendorView.TblVendorBankAccount,_IVendorView.SelectedVendorID);
           }
           catch (Exception)
           {
               
               throw;
           }
       }


       public void GetVendorTaxList()
       {
           _IVendorView.qryVendorTaxList = _ServiceUnit.PaymentRequestService.GetVendorTaxList(_IVendorView.VendorID_TaxTotal);
       }

       public void TaxTotal_GetVendor()
       {
           try
           {
               this._IVendorView.qryVendorLookUp = _ServiceUnit.VendorService.SearchVendorByVendorID(_IVendorView.VendorID_TaxTotal,"VendorID");
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
           }
       }

       public void CanLookUpVendor()
       {
           try
           {
               _IVendorView.CanLookUp = _ServiceUnit.VendorService.CanLookUpVendor(_IVendorView.qrySearchVendor);
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanLookUp = false;
           }
       }

       public void SearchVendor()
       {
           try
           {
               switch (_IVendorView.qrySearchVendor.Column.ToUpper())
               {
                   case "VENDORID":
                       GetVendorByVendorID();
                       break;
                   case "FULLNAME":
                       GetVendorByVendorName();
                       break;
                   default:
                       break;
               }
           }
           catch (Exception e)
           {
               this.NotifyInterface(e.Message, false);
               _IVendorView.CanLookUp = false;
           }
       }


       public void ExtractVendor()
       {
           List<TblVendor> _VendorList = new List<TblVendor>();
           List<TblVendorAddress> _VendorAddressList = new List<TblVendorAddress>();
           List<TblVendorATC> _VendorATCList = new List<TblVendorATC>();
           List<TblVendorBankAccount> _VendorBankAccountList = new List<TblVendorBankAccount>();
           List<TblVendorContact> _VendorContactList = new List<TblVendorContact>();
           string _SearchTemp = "";

           if (!_IVendorView.VendorTemp)
           {
               _SearchTemp = " where VendorID not like '%TEMP00%'";
           }

           _IVendorView.LoadingValue = 20;
           _IVendorView.LoadingMessage = "Fetching Vendor Details";

           _VendorList = _ServiceUnit.VendorService.GetVendorList(_SearchTemp);
           _VendorAddressList = _ServiceUnit.VendorService.GetVendorAddressList(_SearchTemp);
           _VendorATCList = _ServiceUnit.VendorService.GetATCList(_SearchTemp);
           _VendorBankAccountList = _ServiceUnit.VendorService.GetVendorBankAcctList(_SearchTemp);
           _VendorContactList = _ServiceUnit.VendorService.GetVendorContactList(_SearchTemp);

           wb = new XLWorkbook(XLEventTracking.Disabled);
           var VendorWb = wb.Worksheets.Add("Vendors");
           var VendorAddressWb = wb.Worksheets.Add("Vendor Address");
           var VendorATCWb = wb.Worksheets.Add("Vendor ATC");
           var VendorBankAcctWb = wb.Worksheets.Add("Vendor Bank Account");
           var VendorContactsWb = wb.Worksheets.Add("Vendor Contact");

           // Insert DataTable to an Excel worksheet.
           _IVendorView.LoadingValue = 50;
           _IVendorView.LoadingMessage = "Generating sheet and columns" + _IVendorView.LoadingValue + "%";

           //VendorWb.Cell("A1").Value = "Vendor ID";
           //VendorWb.Cell("B1").Value = "Vendor Type";
           //VendorWb.Cell("C1").Value = "Company Name";
           //VendorWb.Cell("D1").Value = "Last Name";
           //VendorWb.Cell("E1").Value = "First Name";
           //VendorWb.Cell("F1").Value = "Middle Name";
           //VendorWb.Cell("G1").Value = "Display Name";
           //VendorWb.Cell("H1").Value = "TIN";
           //VendorWb.Cell("I1").Value = "Is Active";

           //var wsRange2 = VendorWb.Range(1, 1, 1, 8);
           //wsRange2.Style.Font.Bold = true; 
           
           //add the other vendor details

           VendorWb.Cell(1, 1).InsertTable(_ServiceUnit.VendorService.ReturnDt((
                                                                                from item in _VendorList
                                                                                select new qryVendorList 
                                                                                {
                                                                                    VendorID = item.VendorID,
                                                                                    VendorType = item.VendorType,
                                                                                    CompanyName = item.CompanyName,
                                                                                    LastName = item.LastName,
                                                                                    FirstName = item.FirstName,
                                                                                    MiddleName = item.MiddleName,
                                                                                    DisplayName = item.DisplayName,
                                                                                    TIN = item.TIN,
                                                                                    IsActive = item.Active == false ? "NO" : "YES"
                                                                                }
                                                                                ).ToList()));

           VendorWb.Columns().AdjustToContents();

           VendorAddressWb.Cell(1, 1).InsertTable(_ServiceUnit.VendorService.ReturnDt((
                                                                                from item in _VendorAddressList
                                                                                select new qryVendorAddressList
                                                                                {
                                                                                    VendorID = item.VendorID,
                                                                                    AddressType = item.AddressType,
                                                                                    AddressNo = item.AddressNo,
                                                                                    Street = item.Street,
                                                                                    Barangay = item.Barangay,
                                                                                    District = item.District,
                                                                                    City = item.City,
                                                                                    Province = item.Province,
                                                                                    ZipCode = item.ZIPCode,
                                                                                    IsDefault = item.IsDefaultAddress == false ? "NO" : "YES",
                                                                                    IsActive = item.Active == false ? "NO" : "YES"
                                                                                }
                                                                                ).ToList()));
           VendorAddressWb.Columns().AdjustToContents();

           VendorATCWb.Cell(1, 1).InsertTable(_ServiceUnit.VendorService.ReturnDt((
                                                                                from item in _VendorATCList
                                                                                select new rptATCList
                                                                                {
                                                                                   VendorID = item.VendorID,
                                                                                   ATCType = item.ATCType,
                                                                                   ATC = item.ATC,
                                                                                   IsSubjToVat = item.IsSubjToVAT == false ? "NO" : "YES",
                                                                                   IsDefault = item.IsDefaultATC == false ? "NO" : "YES",
                                                                                   IsActive = item.Active == false ? "NO" : "YES"
                                                                                }
                                                                                ).ToList()));
           VendorATCWb.Columns().AdjustToContents();

           VendorBankAcctWb.Cell(1, 1).InsertTable(_ServiceUnit.VendorService.ReturnDt((
                                                                                from item in _VendorBankAccountList
                                                                                select new rptVendorBankAcctList
                                                                                {
                                                                                    VendorID = item.VendorID, 
                                                                                    BankCode = item.BankCode,
                                                                                    AccountType = item.AccountType,
                                                                                    AccountNo = item.AccountNo,
                                                                                    IsDefault = item.IsDefaultBank == false ? "NO" : "YES",
                                                                                    IsActive = item.Active == false ? "NO" : "YES"
                                                                                }
                                                                                ).ToList()));
           VendorBankAcctWb.Columns().AdjustToContents();

           VendorContactsWb.Cell(1, 1).InsertTable(_ServiceUnit.VendorService.ReturnDt((
                                                                               from item in _VendorContactList
                                                                               select new rptVendorContactList
                                                                               {
                                                                                   VendorID = item.VendorID,
                                                                                   Email = item.Vendor_EmailAddress,
                                                                                   ContactNo = item.Vendor_ContactNo,
                                                                                   BranchCode = item.Vendor_DeptCode,
                                                                                   IsDefault = item.IsDefaultContact == false ? "NO" : "YES",
                                                                                   IsActive = item.Active == false ? "NO" : "YES"
                                                                               }
                                                                               ).ToList()));
           VendorContactsWb.Columns().AdjustToContents();

           _IVendorView.LoadingValue = 90;
           _IVendorView.LoadingMessage = "Saving Vendor Report " + _IVendorView.LoadingValue + "%";



           _IVendorView.LoadingValue = 85;
           _IVendorView.LoadingMessage = "Exporting to Excel " + _IVendorView.LoadingValue + " %";

           wb.SaveAs(_IVendorView.Filepath);

           this.NotifyInterface("Export to excel success!", true);
           System.Diagnostics.Process.Start(_IVendorView.Filepath);

          
       }

    }
}
