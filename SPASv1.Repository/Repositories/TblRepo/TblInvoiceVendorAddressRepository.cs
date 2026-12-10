using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblInvoiceVendorAddressRepository
    { 
        #region Private Member Variables 

        StringBuilder sb;
        private DBContext _compContext;

        #endregion

        public TblInvoiceVendorAddressRepository()
        {

        }
         
        public void Create(TblInvoiceVendorAddress _TblInvoiceVendorAddress)
        {
            sb = new StringBuilder();
            sb.Append("Insert into TblInvoiceVendorAddress values ('" + _TblInvoiceVendorAddress.InvoiceNo + "','" + _TblInvoiceVendorAddress.AddressID + "','" + _TblInvoiceVendorAddress.VendorID + "');");

            using (_compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }


        public string CheckInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Select InvoiceNo from TblInvoiceVendorAddress where InvoiceNo='" + InvoiceNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public void UpdateInvoiceVendorAddress(TblInvoiceVendorAddress _TblInvoiceVendorAddress)
        {
            sb = new StringBuilder();
            sb.Append("Update TblInvoiceVendorAddress set AddressID='"+_TblInvoiceVendorAddress.AddressID+"',VendorID='"+_TblInvoiceVendorAddress.VendorID+"' where InvoiceNo= '"+_TblInvoiceVendorAddress.InvoiceNo+"'");

            using (_compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public string GetAddressIDBy(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("Select AddressID from TblInvoiceVendorAddress where InvoiceNo='" + InvoiceNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
