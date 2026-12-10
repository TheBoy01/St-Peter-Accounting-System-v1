using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Context;
using System.Data.Entity.Validation;
using System.Data;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefRptISBranchHdrRepository : IRepository<RefRptISBranchHdr>
    {

        #region Private Member Variables

        private AbstractRepository<RefRptISBranchHdr> _AbstractRepository;
        StringBuilder sb;

        #endregion

        public RefRptISBranchHdrRepository()
        {
            _AbstractRepository = new AbstractRepository<RefRptISBranchHdr>();
        }

        public void Create(RefRptISBranchHdr entity)
        {
            throw new NotImplementedException();
        }

        public RefRptISBranchHdr Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefRptISBranchHdr entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public IList<RefRptISBranchHdr> GetISBranchHDRList()
        {
            sb = new StringBuilder();
            sb.Append("SELECT * FROM RefRptISBranchHdr order by SortNo asc");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<RefRptISBranchHdr>(sb.ToString()).ToList();
            }
        }

        public int GetISBranchHdrRowLoc(string _Header)
        {
            sb = new StringBuilder();
            sb.Append("SELECT TOP 1 RowLoc FROM RefRptISBranchHdr where HeaderName='" + _Header +"' ORDER BY SortNo Desc");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }

    }
}
