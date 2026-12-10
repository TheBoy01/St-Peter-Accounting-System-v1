using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Repository.Repository;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblProdCollectionDtlRepository : IRepository<TblProdCollectionDtl>
    {
        private StringBuilder _sb;
        private AbstractRepository<TblProdCollectionDtl> _AbstractRepository;

        public TblProdCollectionDtlRepository()
        {
            _AbstractRepository = new AbstractRepository<TblProdCollectionDtl>();
        }

        #region IRepository

        public void Create(TblProdCollectionDtl entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblProdCollectionDtl Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblProdCollectionDtl entityNewVal)
        {
            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        #endregion

        public void DeleteNotInUpdate(String IntegrationID, String Condition)
        {
            _sb = new StringBuilder();
            _sb.Append("DELETE FROM TblProdCollectionDtl WHERE IntegrationID = '" + IntegrationID + "'");

            if (!String.IsNullOrWhiteSpace(Condition))
            {
                _sb.Append(" AND EntryID NOT IN (" + Condition + ")");
            }

            using (DBContext db = new DBContext())
            {
                db.Database.ExecuteSqlCommand(_sb.ToString());
            }
        }

        public IList<TblProdCollectionDtl> getCollectionDtl(String IntegrationID)
        {
            using (DBContext db = new DBContext())
            {
                return db.TblProdCollectionDtl.Where(a => a.IntegrationID == IntegrationID).ToList();
            }
        }

        public  TblProdCollectionDtl CheckDebit(String IntegrationID, String AccountCode)
        {
            using (DBContext db = new DBContext())
            {
                return db.TblProdCollectionDtl.Where(a => a.IntegrationID == IntegrationID && a.AccountCode == AccountCode).FirstOrDefault();
            }
        }

        public void UpdateDebitCollection(TblProdCollectionDtl _CheckCIB)
        {
            _sb = new StringBuilder();
            _sb.Append("Update TblProdCollectionDtl set Debit='" + _CheckCIB.Debit + "',EditUser='" + _CheckCIB.EditUser + "',EditDate='" + _CheckCIB.EditDate +"' where EntryID='" + _CheckCIB.EntryID + "'");
 
            using (DBContext db = new DBContext())
            {
                db.Database.ExecuteSqlCommand(_sb.ToString());
            }
        }
    }
}
