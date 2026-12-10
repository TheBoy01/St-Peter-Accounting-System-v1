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
    public class RefDisbursementAccountRepository
    {
        private StringBuilder _sb;

         #region Private Member Variables

        private AbstractRepository<RefDisbursementAccount> _AbstractRepository;
        StringBuilder sb;
            
        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public RefDisbursementAccountRepository()
        {
            _AbstractRepository = new AbstractRepository<RefDisbursementAccount>();
        }

        #endregion


        public string CheckDisbursementAccount(string AccountCode)
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT AccountCode FROM RefDisbursementAccount where AccountCode='" + AccountCode + "'");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(_sb.ToString()).FirstOrDefault();
            }
        }
    }
}
