using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Repositories;
using System.Data.Entity;
using SPASv1.Domain.Views;
using SPASv1.Repository.Repository;
namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefAccountingRptTypeRepository : IRepository<RefAccountingRptType>
    {

        #region Private Member Variables

        private AbstractRepository<RefAccountingRptType> _AbstractRepository;
        StringBuilder sb;
        private DBContext _compContext;

        #endregion

        #region Constructors
        public RefAccountingRptTypeRepository()
        {
            _AbstractRepository = new AbstractRepository<RefAccountingRptType>();
        }

        #endregion

        public void Create(RefAccountingRptType entity)
        {
            throw new NotImplementedException();
        }

        public RefAccountingRptType Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefAccountingRptType entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public IList<RefAccountingRptType> GetAcctRptList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from RefAccountingRptType order by hierarchy asc");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefAccountingRptType>(sb.ToString()).ToList();
            }
        }
    }
}
