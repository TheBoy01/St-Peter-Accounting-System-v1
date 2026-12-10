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
    public class RefISCombiAcctRepository
    {
        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<RefISCombiAcct> _AbstractRepository;
        StringBuilder sb; 
        #endregion

           #region Constructors
        public RefISCombiAcctRepository()
        {
            _AbstractRepository = new AbstractRepository<RefISCombiAcct>();
        }

        #endregion

        public List<string> GetISCombiAcctListByMainAcct (string MainAcctCode)
        {
            sb = new StringBuilder();
            sb.Append("select AccountCode From RefISCombiAcct where MainAcctCode='" + MainAcctCode +"'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }


    }
}
