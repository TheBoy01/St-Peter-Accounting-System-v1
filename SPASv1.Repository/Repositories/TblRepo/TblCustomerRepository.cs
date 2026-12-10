using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblCustomerRepository : IRepository<TblCustomer>
    {
        private StringBuilder _sb;
        private AbstractRepository<TblCustomer> _AbstractRepository;
        private TblCustomer _TblCustomer;

        public TblCustomerRepository()
        {
            _AbstractRepository = new AbstractRepository<TblCustomer>();
        }

        public String GenerateCustomerID()
        {
            String YearMonth = DateTime.Now.ToString("'STPT'yyMM");
            String LatestID = String.Empty;

            _sb = new StringBuilder();
            _sb.Append("SELECT TOP 1 RIGHT(CustomerID,6) AS 'LatestID' FROM TblCustomer WHERE LEFT(CustomerID," + YearMonth.Length + ") = '" + YearMonth + "' ORDER BY CustomerID DESC");

            using (DBContext db = new DBContext())
            {
                LatestID = db.Database.SqlQuery<String>(_sb.ToString()).FirstOrDefault();
            }

            switch (LatestID)
            {
                case null: return YearMonth + "000001";

                default: return YearMonth + (int.Parse(LatestID) + 1).ToString().PadLeft(6, '0');
            }
        }

        public TblCustomer InsertCustomer(TblCustomer entity)
        {
            if (String.IsNullOrWhiteSpace(entity.CustomerID))
            {
                entity.CustomerID = this.GenerateCustomerID();
            }

            this.Create(entity);
            return this.Read(entity.CustomerID);
        }

        public IList<TblCustomer> GetActiveCustomer()
        {
            using (DBContext _context = new DBContext())
            {
                return _context.TblCustomer.Where(a => a.Active == true).ToList();
            }
        }

        public IList<TblCustomer> GetVendorEmployee()
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM vw_CustomerLookUp");

            using (DBContext _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblCustomer>(_sb.ToString()).ToList();
            }
        }

        public void DeactivateCustomer(TblCustomer entity)
        {
            _TblCustomer = new TblCustomer();
            _TblCustomer = this.Read(entity.CustomerID);

            if (_TblCustomer != null)
            {
                entity.Active = false;
                entity.AuditUser = _TblCustomer.AuditUser;
                entity.AuditDate = _TblCustomer.AuditDate;

                _AbstractRepository.Update(entity);
            }
        }

        #region IRepository

        public void Create(TblCustomer entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblCustomer Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblCustomer entityNewVal)
        {
            _TblCustomer = new TblCustomer();
            _TblCustomer = this.Read(entityNewVal.CustomerID);

            if (_TblCustomer != null)
            {
                entityNewVal.AuditUser = _TblCustomer.AuditUser;
                entityNewVal.AuditDate = _TblCustomer.AuditDate;

                _AbstractRepository.Update(entityNewVal);
            }
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
