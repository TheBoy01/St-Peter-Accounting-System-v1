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
    public class RefRptISBranchDtlRepository : IRepository<RefRptISBranchDtl>
    {

        #region Private Member Variables

        private AbstractRepository<RefRptISBranchDtl> _AbstractRepository;
        StringBuilder sb;

        #endregion

        public RefRptISBranchDtlRepository()
        {
            _AbstractRepository = new AbstractRepository<RefRptISBranchDtl>();
        }

        public void Create(RefRptISBranchDtl entity)
        {
            throw new NotImplementedException();
        }

        public RefRptISBranchDtl Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefRptISBranchDtl entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public IList<RefRptISBranchDtl> GetISBranchDTLList()
        {
            sb = new StringBuilder();
            sb.Append("SELECT * FROM RefRptISBranchDtl order by SortNo asc");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<RefRptISBranchDtl>(sb.ToString()).ToList();
            }
        }
    }
}
