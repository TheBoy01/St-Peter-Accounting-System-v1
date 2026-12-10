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

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefAPDeductionListRepository : IRepository<RefAPDeductionList>
    {

        #region Private Member Variables

        private AbstractRepository<RefAPDeductionList> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public RefAPDeductionListRepository()
        {
            _AbstractRepository = new AbstractRepository<RefAPDeductionList>();
        }

        #endregion

        public IList<RefAPDeductionList> GetAPDeductionsList()
        {
            sb = new StringBuilder();
            sb.Append("select * from RefAPDeductionList");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefAPDeductionList>(sb.ToString()).ToList();
            }
        }

        #region Public Functions

        public void Create(RefAPDeductionList entity)
        {
            throw new NotImplementedException();
        }

        public RefAPDeductionList Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefAPDeductionList entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
