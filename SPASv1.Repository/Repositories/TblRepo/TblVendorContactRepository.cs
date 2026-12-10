using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using System.Data.Entity.Validation;
using System.Data;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblVendorContactRepository : IRepository<TblVendorContact>
    {
         #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblVendorContact> _AbstractRepository;
        StringBuilder sb;

        #endregion

           #region Constructors

        public TblVendorContactRepository()
        {
            _AbstractRepository = new AbstractRepository<TblVendorContact>();
        }

           #endregion


        public void Create(TblVendorContact entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblVendorContact Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblVendorContact entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        public List<string> GetVendorEmailByVendorID(string _vendorID)
        {
            sb = new StringBuilder();
            sb.Append("select  Vendor_EmailAddress from TblVendorContact where VendorID='" + _vendorID + "' and Vendor_EmailAddress like '%@%' and Vendor_EmailAddress != '' ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        } 

        public string GetDeptCodeByVendorID(string _VendorID)
        {
            sb = new StringBuilder();
            sb.Append("select  Vendor_DeptCode from TblVendorContact where VendorID='" + _VendorID + "' and IsDefaultContact=1");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetVendorContactNoByVendorID(string _VendorID)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 Vendor_ContactNo from TblVendorContact where VendorID='" + _VendorID + "' and IsDefaultContact=1");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetDefaultEmailByVendorID(string _VendorID)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 Vendor_EmailAddress from TblVendorContact where VendorID='" + _VendorID + "' and IsDefaultContact=1");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public List<TblVendorContact> GetTblVendorContactList(string SearchString)
        {
            sb = new StringBuilder();
            sb.Append("Select * From TblVendorContact " + SearchString + "");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendorContact>(sb.ToString()).ToList();
            }
        }

    }
}
