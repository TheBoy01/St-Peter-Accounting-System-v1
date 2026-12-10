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
    public class RefPNBInstapayBankRepository : IRepository<RefPNBInstapayBank>
    {

        #region Private Member Variables

        private AbstractRepository<RefPNBInstapayBank> _AbstractRepository;
        StringBuilder sb;

        #endregion

            #region Constructors
        public RefPNBInstapayBankRepository()
        {
            _AbstractRepository = new AbstractRepository<RefPNBInstapayBank>();
        }

        #endregion

        #region Public Methods

        public void Create(RefPNBInstapayBank entity)
        {
            throw new NotImplementedException();
        }

        public RefPNBInstapayBank Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefPNBInstapayBank entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
        
        #endregion

        public string GetBankCodeByBankValue(string BankValue)
        {
            sb = new StringBuilder();
            sb.Append("select BankCode from RefPNBInstapayBank where BankValue = '" + BankValue + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetBankDescByBankValue(string BankValue)
        {
            sb = new StringBuilder();
            sb.Append("select BankDesc from RefPNBInstapayBank where BankValue = '" + BankValue + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
         
        public int GetChannelCodeByBankCode(string BankCode)
        {
            sb = new StringBuilder();
            sb.Append("select BankValue from RefPNBInstapayBank where BankCode = '" + BankCode + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }

        //public string CheckBankValue(string BankValue)
        //{
        //    sb = new StringBuilder();
        //    sb.Append("select BankValue from RefPNBInstapayBank where BankCode = '" + BankCode + "'");

        //    using (DBContext db = new DBContext())
        //    {
        //        return db.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
        //    }
        //}
    }
}
