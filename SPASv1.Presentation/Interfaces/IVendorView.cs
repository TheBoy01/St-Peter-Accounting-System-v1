using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using SPASv1.Presentation.Presenter;
using System.Data;

namespace SPASv1.Presentation.Interfaces
{
    public interface IVendorView
    {
        void GetMessage(object sender, ChangeEventArgs e);
        qryATC qryATC { get; }
        qryTaxInfo qryTaxInfo { get; }
        qryVendor qrySearchVendor { get; }

        RefATC RefATC { set; }

        IList<RefATC> RefATC_IList { get; set; }
        IList<RefATCType> RefATCType_IList { set; }
        IList<RefBank> RefBankList { get; set; }
        IList<RefBankAcctType> RefBankAcctTypeList { get; set; }
        IList<RefVendorType> RefVendorTypeList { get; set; }
        IList<RefAddressType> RefAddressTypeList { get; set; }
        IList<qryVendorLookUp> qryVendorLookUp { get; set; }
        IList<qryVendorTaxList> qryVendorTaxList { set; }

        //IList<qryGrid_BankInfo> qryGrid_BankInfo { get; }
        //IList<qryGrid_TaxInfo> qryGrid_TaxInfo { get; }
        
        //IList<qryVendorAddress> qryVendorAddress { set; }
        //IList<qryVendorATC> qryVendorATC { set; }
        //IList<qryVendorBankAccount> qryVendorBankAccount { set; }
        qryBankinfo qryBankAccount { get; }

        qryVendorAddressInfo qryVendorAddressInfo { get; }

        IList<refZipcode> refZipcode { set; }

        TblVendor TblVendor { get; set; }
        IList<TblVendorAddress> tblVendorAddress { get; set; }
        IList<TblVendorATC> TblVendorATC { get; set; }
        IList<TblVendorBankAccount> TblVendorBankAccount { get; set; }
        //IList<TblVendorATC> TblVendorATC { get; }
        //IList<TblVendorBankAccount> TblVendorBankAccount { get; }

        bool CanDelete { get; set; }
        bool CanCreateVendor { get; set; }
        bool CanRead { get; set; }
        bool CanInsertToGrid { get; set; }
        bool CanUpdate { get; set; }
        bool IsEdit { get; set; }
        bool CanLookUp { get; set; }
        bool VendorTemp { get; }

        string VendorAddressID { get; set; }
        string ATCDesc { get;  set; }
        string SelectedBankAccountNo { get; }
        string SelectedATC { get; }
        string SelectedAddressID { get; }
        string VendorID_TaxTotal { get; }
        string SelectedATCType { get; }
        string UserEmpCode { get; } 
        string SelectedVendorID { get; }
        string LoadingMessage { set; }
        string Filepath { get; }

        int LoadingValue { get; set; }

        //string OldVendorID { get; set; }

        //string EmpCode { get; }
        //string TmpVar { get; }

        //List<string> Dgv_Bank { get; }
    }
}
