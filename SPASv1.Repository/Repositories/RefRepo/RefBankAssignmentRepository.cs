using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Context;
using SPASv1.Domain.Models;
using SPASv1.Repository.Repository;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefBankAssignmentRepository : IRepository<RefBankAssignment>
    {

        #region Private Member Variables

        private AbstractRepository<RefBankAssignment> _AbstractRepository;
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
        public RefBankAssignmentRepository()
        {
            _AbstractRepository = new AbstractRepository<RefBankAssignment>();
        }

        #endregion

        #region Public Methods
        public void Create(RefBankAssignment entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public RefBankAssignment Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefBankAssignment entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
        #endregion

        public List<RefBankAssignment> ReadList()
        {
            sb = new StringBuilder();
            sb.Append("Select * From RefBankAssignment");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefBankAssignment>(sb.ToString()).ToList();
            }
        }

        public string GetTopAccountNo()
        {
            sb = new StringBuilder();
            sb.Append("Select top 1 AccountNo From RefBankAssignment");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
