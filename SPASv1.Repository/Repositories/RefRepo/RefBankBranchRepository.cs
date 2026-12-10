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
    public class RefBankBranchRepository
    { 
         #region Private Member Variables

        private AbstractRepository<RefBankBranch> _AbstractRepository;
        StringBuilder sb;
        private DBContext _compContext;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public RefBankBranchRepository()
        {
            _AbstractRepository = new AbstractRepository<RefBankBranch>();
        }

        #endregion


        public List<RefBankBranch> GetBankBranchCode(string BankCode)
        {
            sb = new StringBuilder();
            sb.Append("select * from RefBankBranch where BankCode= '" + BankCode + "'");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefBankBranch>(sb.ToString()).ToList();
            }
        }

    }
}
