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
    public class TblVendorATCRepository : IRepository<TblVendorATC>
    {

#region Private Member Variables
private AbstractRepository<TblVendorATC> _AbstractRepository;
private DBContext _compContext;
StringBuilder sb;

#endregion

#region Constructors
public TblVendorATCRepository()
{
    _AbstractRepository = new AbstractRepository<TblVendorATC>();
}
#endregion 

        public IList<TblVendorATC> GetVendorATC(qryVendor qryVendor)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from TblVendorATC where VendorID ='" + qryVendor.Vendor + "' and active=1");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendorATC>(sb.ToString()).ToList();
            }
        }

        public IList<TblVendorATC> GetVendorATC(string VendorID)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from TblVendorATC where VendorID ='" + VendorID + "' and active=1");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendorATC>(sb.ToString()).ToList();
            }
        }

        public void Create(TblVendorATC entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblVendorATC Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblVendorATC entity)
        {

            //var oldEntity = this.Read(entityNewVal.AccountNo);

            //if (oldEntity.EditDate < entityNewVal.EditDate)
            //{
            //    entityNewVal.AuditUser = oldEntity.AuditUser;
            //    entityNewVal.AuditDate = oldEntity.AuditDate;

           
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        public void UpdateActiveATCByVendorID(string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("Update TblVendorATC set Active=0 where VendorID = '" + VendorID + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public string GetATCByIDandATC(string VendorID, string VendorATC)
        {
            sb = new StringBuilder();
            sb.Append("Select ATC  from TblVendorATC where VendorID='" + VendorID + "' and ATC='" + VendorATC + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public TblVendorATC ReadOldEntity(string VendorID, string ATC)
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                sb.Append("select * from TblVendorATC where VendorID='" + VendorID + "' and ATC='" + ATC + "'");
                using (_compContext = new DBContext())
                {
                    return _compContext.Database.SqlQuery<TblVendorATC>(sb.ToString()).FirstOrDefault();
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        public bool GetUploadStat(string ATC, string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("Select UploadStat  from TblVendorATC where VendorID='" + VendorID + "' and ATC='" + ATC + "' and Active=1");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<bool>(sb.ToString()).FirstOrDefault();
            }
        }

        public void UpdateVendorATCByIDandATC(TblVendorATC entityNewVal)
        {
            sb = new StringBuilder();

            sb.Append("Update TblVendorATC set ATCType='" + entityNewVal.ATCType + "', ATC='" + entityNewVal.ATC + "', IsDefaultATC='" + entityNewVal.IsDefaultATC + "', IsSubjToVAT='" + entityNewVal.IsSubjToVAT + "',UploadStat='" + entityNewVal.UploadStat + "',EditUser='" + entityNewVal.EditUser + "',EditDate='" + entityNewVal.EditDate + "',Active='" + entityNewVal.Active + "' where VendorID='" + entityNewVal.VendorID + "' and ATC='" + entityNewVal.ATC + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public string ReadWithholdingTax(string ATC)
        {
            sb = new StringBuilder();

            sb.Append("select CONCAT(ATC, '=' , TaxRate) from RefATC where ATC='" + ATC + "' and StartDate <=  CAST(CURRENT_TIMESTAMP AS DATE) and EndDate >= CAST(CURRENT_TIMESTAMP AS DATE)");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        //public decimal GetTaxRateByVendorID(string VendorID)
        //{
        //    sb = new StringBuilder();

        //    sb.Append("select  b.TaxRate from TblVendorATC a INNER JOIN RefATC b ON b.ATC = a.ATC where VendorID ='" + VendorID + "' and IsDefaultATC =1");
        //    using (var _context = new DBContext())
        //    {
        //        return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
        //    }
        //}

        public IList<qryInvoiceVendorATC> GetInvoiceVendorBankList(string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("select ATC,IsDefaultATC from  TblVendorATC where VendorID='" + VendorID + "' and Active=1");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryInvoiceVendorATC>(sb.ToString()).ToList();
            }
        }
         
        public string CheckVendorATC(string VendorID, string VendorATC)
        {
            sb = new StringBuilder();

            sb.Append("Select ATC from TblVendorATC where VendorID='" + VendorID + "' and ATC='" + VendorATC + "' and Active=1 and ATC != 'NA' ");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public IList<qryVendorTaxList> GetVendorTaxList(string VendorID)
        {
            sb = new StringBuilder();

            sb.Append("exec sp_GetVendorTaxListByVendorID '"+ VendorID+ "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryVendorTaxList>(sb.ToString()).ToList();
            }
        }

        public string Get_DefaultVendorATCByVendorID(string VendorID)
        {
            string DefaultATC = "";
            sb = new StringBuilder();

            sb.Append("Select ATC from TblVendorATC where IsDefaultATC=1 and Active=1 and VendorID='"+ VendorID +"'");

            using (var _compContext = new DBContext())
            {
                DefaultATC = _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }

            if (DefaultATC == "NA")
            {
                DefaultATC = "";
            }

            return DefaultATC;
        }

        public bool CheckATCVAT(string VendorATC, string VendorID)
        {
            sb = new StringBuilder();

            sb.Append("Select IsSubjToVAT from TblVendorATC where ATC='" + VendorATC + "' and VendorID='" + VendorID + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<bool>(sb.ToString()).FirstOrDefault();
            }
        }

        public void DeactivateVendorATCByIDandATC(string VendorID, string ATC)
        {
            sb = new StringBuilder();

            sb.Append("Update TblVendorATC set Active=0 where ATC='" + ATC + "' and VendorID='" + VendorID + "'");

            using (var _compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public List<string> GetVendorATCByVendorID(string VendorID)
        {
            sb = new StringBuilder();

            sb.Append("Select ATC from TblVendorATC where VendorID='" + VendorID + "' and Active=1 order by IsDefaultATC asc");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }
         
        public List<TblVendorATC> GetTblVendorATCList(string SearchString)
        {
            sb = new StringBuilder();
            sb.Append("Select * From TblVendorATC " + SearchString + "");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendorATC>(sb.ToString()).ToList();
            }
        }
    }
}
