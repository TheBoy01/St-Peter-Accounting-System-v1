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
    public class RefFundTypeRepository
    {

        #region Private Member Variables

        private AbstractRepository<RefFundType> _AbstractRepository;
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
        public RefFundTypeRepository()
        {
            _AbstractRepository = new AbstractRepository<RefFundType>();
        }

        #endregion


        public List<string> GetBankFundTransferType()
        {
            sb = new StringBuilder();
            sb.Append("select FundType from RefFundType");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }
    }
}
