using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Context;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Repository;

namespace SPASv1.Repository.Repositories
{
    public class TblVendorAddressRepository : IRepository<TblVendorAddress>
    {
#region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblVendorAddress> _AbstractRepository;
        StringBuilder sb;

        #endregion
#region Constructors
        public TblVendorAddressRepository()
        {
            _AbstractRepository = new AbstractRepository<TblVendorAddress>();
        }

        #endregion

        public IList<TblVendorAddress> ReadVendorAddress(qryVendor qryVendor)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select *  from TblVendorAddress where VendorID ='" + qryVendor.Vendor + "' and active=1");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendorAddress>(sb.ToString()).ToList();
            }
        }

        public void Create(TblVendorAddress entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblVendorAddress ReadByAddressID(string PrimaryKey)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from TblVendorAddress where AddressID='" + PrimaryKey + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendorAddress>(sb.ToString()).FirstOrDefault();
            }
        }

        public void Update(TblVendorAddress entityNewVal)
        {
            var oldEntity = this.ReadByAddressID(entityNewVal.AddressID);

            if (oldEntity.EditDate < entityNewVal.EditDate)
            {
                entityNewVal.AuditUser = oldEntity.AuditUser;
                entityNewVal.AuditDate = oldEntity.AuditDate;

            }
            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        public string GenerateAddressNo()
        {
            string YearMonth = DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");

            sb = new StringBuilder();
            sb.Append("select top 1 right(AddressID,6) as NewAddressID from TblVendorAddress where left(AddressID,5)= '" + YearMonth + "' order by NewAddressID desc;");

            var latestAddressNo = GetLatestAddressNo(sb);

            if (latestAddressNo != null) //meron data
            {
                int NewAddressNo = int.Parse(latestAddressNo) + 1;
                return YearMonth + "-" + NewAddressNo.ToString().PadLeft(6, '0');
            }
            else //wala
            {
                return YearMonth + "-" + "000001";
            }
        }

        public string  GetLatestAddressNo(StringBuilder sb)
        {
            //StringBuilder sb = new StringBuilder();

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }
        }

        public void UpdateActiveAddressByVendorID(string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("Update TblVendorAddress set Active=0 where VendorID = '" + VendorID + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public bool GetUploadStat(string VendorID, string AddressID)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select UploadStat from TblVendorAddress where AddressID='" + AddressID + "' and  VendorID = '" + VendorID + "' and Active=1");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<bool>(sb.ToString()).FirstOrDefault();
            }
        } 

        public string GetDefaultAddressIDByVendorID(string VendorID)
        {
            string _DefaultAddress = string.Empty;

            StringBuilder sb = new StringBuilder();
            sb.Append("select top 1 AddressID from TblVendorAddress where VendorID='" + VendorID + "' and  IsDefaultAddress = 1 and Active=1");
            using (_compContext = new DBContext())
            {
                _DefaultAddress = _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }

            return _DefaultAddress;
        }

        public IList<TblVendorAddress> GetAllVendorAddress(qryVendor _qryVendor)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from TblVendorAddress where VendorID ='" + _qryVendor.Vendor + "' and active=1");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendorAddress>(sb.ToString()).ToList();
            }
        }

        public void DeactivateAddressByAddressID(string AddressID)
        {
            sb = new StringBuilder();

            sb.Append("Update TblVendorAddress set Active=0 where  AddressID='" + AddressID + "'");

            using (var _compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public string GetVendorAddressByAdressID(string _AddressID)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("select AddressNo + ' ' + Street + ' ' + Barangay +  ' ' + District + ' ' + City + ' ' + Province  from TblVendorAddress  where AddressID='" + _AddressID + "' and Active=1");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public TblVendorAddress Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void FixVendorAddressByVendorID(string InvoiceNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("update a ");
            sb.Append("set ");
            sb.Append("a.addressID=b.addressID ");
            sb.Append("from ");
            sb.Append("TblInvoicevendoraddress as a ");
            sb.Append("inner join TblVendorAddress as b on a.VendorID=b.VendorID ");
            sb.Append("where ");
            sb.Append("a.AddressID='' ");
            sb.Append("and  b.Active=1 and b.IsDefaultAddress=1 and a.InvoiceNo ='" + InvoiceNo + "' ");
            using (_compContext = new DBContext())
            {
                 _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public List<TblVendorAddress> GetTblVendorAddressList(string SearchString)
        {
            sb = new StringBuilder();
            sb.Append("Select * From TblVendorAddress " + SearchString + "");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendorAddress>(sb.ToString()).ToList();
            }
        }

        public string GetVendorAddress(string _InvoiceNo, string _VendorID)
        {
            sb = new StringBuilder();
            sb.Append("select * From fn_GetVendorDefaultAddress ('" + _InvoiceNo + "','" + _VendorID +"')");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
