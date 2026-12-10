using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Repository.Repository;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblProductionDtlRepository : IRepository<TblProductionDtl>
    {
        private AbstractRepository<TblProductionDtl> _AbstractRepository;
        private StringBuilder _sb;

        public TblProductionDtlRepository()
        {
            _AbstractRepository = new AbstractRepository<TblProductionDtl>();
        }

        public IList<TblProductionDtl> getProductionDtl(String IntegrationID)
        {
            using (DBContext db = new DBContext())
            {
                return db.TblProductionDtl.Where(a => a.IntegrationID == IntegrationID).ToList();
            }
        }

        #region IRepository

        public void Create(TblProductionDtl entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblProductionDtl Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblProductionDtl entityNewVal)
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
            _sb.Append("DELETE FROM TblProductionDtl WHERE IntegrationID = '" + IntegrationID + "'");

            if (!String.IsNullOrWhiteSpace(Condition))
            {
                _sb.Append(" AND EntryID NOT IN (" + Condition + ")");
            }

            using (DBContext db = new DBContext())
            {
                db.Database.ExecuteSqlCommand(_sb.ToString());
            }
        }
    }
}
