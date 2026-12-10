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
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblCreditAdviceEmailRepository : IRepository<TblCreditAdviceEmail>
    {
         #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblCreditAdviceEmail> _AbstractRepository;
        StringBuilder sb;

        #endregion

           #region Constructors

        public TblCreditAdviceEmailRepository()
        {
            _AbstractRepository = new AbstractRepository<TblCreditAdviceEmail>();
        }

           #endregion

        public void Create(TblCreditAdviceEmail entity)
        {
            throw new NotImplementedException();
        }

        public TblCreditAdviceEmail Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblCreditAdviceEmail entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public qryCreditAdviceEmail Get__CreditAdviceEmailUser()
        {
            sb = new StringBuilder();
            sb.Append("Select top 1 Email_User,Email_Pw from TblCreditAdviceEmail where IsActive=1");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryCreditAdviceEmail>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
