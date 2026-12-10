using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Repository.Repository;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblProdCollectionHdrRepository : IRepository<TblProdCollectionHdr>
    {
        private AbstractRepository<TblProdCollectionHdr> _AbstractRepository;

        public TblProdCollectionHdrRepository()
        {
            _AbstractRepository = new AbstractRepository<TblProdCollectionHdr>();
        }

        #region IRepository

        public void Create(TblProdCollectionHdr entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblProdCollectionHdr Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblProdCollectionHdr entityNewVal)
        {
            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        #endregion

        public TblProdCollectionHdr ReadByBatchIntegration(String BatchID, String IntegrationID)
        {
            using (DBContext db = new DBContext())
            {
                return db.TblProdCollectionHdr.Where(a => a.BatchID == BatchID && a.IntegrationID == IntegrationID).FirstOrDefault();
            }
        }

        public vw_ProdCollection GetVwCollection(int ReferenceNo)
        {
            using (DBContext db = new DBContext())
            {
                return db.vw_ProdCollection.Where(a => a.ReferenceNo == ReferenceNo).FirstOrDefault();
            }
        }

        public IList<vw_ProdCollection> getVwProdCollectionAll()
        {
            using (DBContext db = new DBContext())
            {
                return db.vw_ProdCollection.OrderByDescending(a => a.ReferenceNo).ToList();
            }
        }

        public IList<vw_ProdCollection> getCollectionByBatchID(String BatchID)
        {
            using (DBContext db = new DBContext())
            {
                return db.vw_ProdCollection.Where(a => a.BatchID == BatchID).OrderBy(a => a.ReferenceNo).ToList();
            }
        }

        public TblProdCollectionHdr GetCollectionModelByBatchID(String BatchID)
        {
            StringBuilder sb = new StringBuilder();
            sb = new StringBuilder();
            sb.Append("select top 1 * from TblProdCollectionHdr where BatchID='" + BatchID + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblProdCollectionHdr>(sb.ToString()).FirstOrDefault();
            }
        }

        public void CombineCollectionByIntegrationID(TblProdCollectionHdr TblProdCollectionHdr)
        {
            StringBuilder sb = new StringBuilder();
            sb = new StringBuilder();
            sb.Append("Update TblProdCollectionHdr set Amount='" + TblProdCollectionHdr.Amount + "',EditUser='" + TblProdCollectionHdr.EditUser + "',EditDate='" + TblProdCollectionHdr.EditDate + "' where IntegrationID='" + TblProdCollectionHdr.IntegrationID + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public IList<TblProdCollectionHdr> getTblProdCollectionHdrAll()
        {
            return _AbstractRepository.GetTEntity();
        }

        public int CountRows()
        {
            StringBuilder sb = new StringBuilder();
            sb = new StringBuilder();
            sb.Append("select count(IntegrationID) from TblProdCollectionHdr");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
