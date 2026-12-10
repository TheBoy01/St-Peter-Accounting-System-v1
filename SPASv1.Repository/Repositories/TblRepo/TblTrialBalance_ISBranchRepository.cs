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
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblTrialBalance_ISBranchRepository : IRepository<TblTrialBalance_ISBranch>
    {
        
        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblTrialBalance_ISBranch> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public TblTrialBalance_ISBranchRepository()
        {
            _AbstractRepository = new AbstractRepository<TblTrialBalance_ISBranch>();
        }

        #endregion



        public void Create(TblTrialBalance_ISBranch entity)
        {
            throw new NotImplementedException();
        }

        public TblTrialBalance_ISBranch Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblTrialBalance_ISBranch entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public decimal GetAmountByAccountCode(string AccountCode, string Year)
        {
            sb = new StringBuilder();
            sb.Append("SELECT isnull(sum(Debit + Credit),0.00) FROM TblTrialBalance_ISBranch where AccountCode='" + AccountCode + "' and TrxYear='" + Year + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }
         
        public decimal GetEVAT()
        {
            sb = new StringBuilder();
            sb.Append("Exec sp_GetEVAT");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
