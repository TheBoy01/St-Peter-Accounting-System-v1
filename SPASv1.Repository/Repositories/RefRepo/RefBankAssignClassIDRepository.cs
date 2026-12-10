using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Context;
using SPASv1.Domain.Models;
using SPASv1.Repository.Repository;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefBankAssignClassIDRepository : IRepository<RefBankAssignClassID>
    {
         
        #region Private Member Variables

        private AbstractRepository<RefBankAssignClassID> _AbstractRepository;
        private DBContext _compContext;
        StringBuilder sb;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public RefBankAssignClassIDRepository()
        {
            _AbstractRepository = new AbstractRepository<RefBankAssignClassID>();
        }

        #endregion

        #region Public Methods

        public void Create(RefBankAssignClassID entity)
        {
            throw new NotImplementedException();
        }

        public RefBankAssignClassID Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefBankAssignClassID entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        #endregion


        public List<RefBankAssignClassID> ReadList()
        {
            sb = new StringBuilder();
            sb.Append("Select * From RefBankAssignClassID");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefBankAssignClassID>(sb.ToString()).ToList();
            }
        }
    }
}
