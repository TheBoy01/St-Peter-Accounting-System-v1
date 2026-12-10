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
    public class TblProductionHdrRepository : IRepository<TblProductionHdr>
    {
        private AbstractRepository<TblProductionHdr> _AbstractRepository;

        public TblProductionHdrRepository()
        {
            _AbstractRepository = new AbstractRepository<TblProductionHdr>();
        }

        #region IRepository

        public void Create(TblProductionHdr entity)
        {
            throw new NotImplementedException();
        }

        public TblProductionHdr Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblProductionHdr entityNewVal)
        {
            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        #endregion

        public vw_Production getVwProduction(int ReferenceNo)
        {
            using (DBContext db = new DBContext())
            {
                return db.vw_Production.Where(a => a.ReferenceNo == ReferenceNo).FirstOrDefault();
            }
        }

        public IList<vw_Production> getVwProductionAll()
        {
            using (DBContext db = new DBContext())
            {
                return db.vw_Production.OrderByDescending(a => a.ReferenceNo).ToList();
            }
        }

        public IList<vw_Production> getProductionByBatchID(String BatchID)
        {
            using (DBContext db = new DBContext())
            {
                return db.vw_Production.Where(a => a.BatchID == BatchID).OrderBy(a => a.ReferenceNo).ToList();
            }
        }
    }
}
