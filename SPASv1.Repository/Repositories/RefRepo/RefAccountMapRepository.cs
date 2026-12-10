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

namespace SPASv1.Repository.Repository
{
    public class RefAccountMapRepository : IRepository<RefAccountMap>
    {

        #region Private Member Variables

        private AbstractRepository<RefAccountMap> _AbstractRepository;
        StringBuilder sb;
            
        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public RefAccountMapRepository()
        {
            _AbstractRepository = new AbstractRepository<RefAccountMap>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public void Create(RefAccountMap entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public void Update(RefAccountMap entityNewVal)
        {
            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }
         
        #endregion

        #region Public Functions

        public RefAccountMap Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<RefAccountMap> AccountMapList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from RefAccountMap");
            using (var _context = new SPASDbContext())
            {
                return _context.Database.SqlQuery<RefAccountMap>(sb.ToString()).ToList();
            }
        }

        #endregion


        public IList<RefAccountMap> GetRefAccountMapInfoByReqType(int ClassID)
        {
            sb = new StringBuilder();
            sb.Append("select * from refaccountmap where RequestType='" + ClassID + "' and EndDate > GETDATE() order by Hierarchy asc");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefAccountMap>(sb.ToString()).ToList();
            }
        }

        public decimal GetDebitCreditBySPRefAccountMap(string AccountCode,string RefNo, string VendorATC, int RequestType, string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_ComputeDebitCreditByAccountCode '" + AccountCode +"','" + RefNo +"','" + VendorATC + "', '"  + RequestType + "','" + VendorID + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }


        public decimal GetDebitCreditBySPRefAccountMap_BU(string AccountCode, decimal AmountDue, string VendorATC, int RequestType, string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_ComputeDebitCreditByAccountCode_BU '" + AccountCode + "','" + AmountDue + "','" + VendorATC + "', '" + RequestType + "','" + VendorID + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}

