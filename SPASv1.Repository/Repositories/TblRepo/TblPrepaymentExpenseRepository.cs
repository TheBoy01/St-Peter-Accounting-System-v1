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

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblPrepaymentExpenseRepository : IRepository<TblPrepaymentExpense>
    {

        #region Private Member Variables

        private AbstractRepository<TblPrepaymentExpense> _AbstractRepository;
        StringBuilder sb;

        #endregion

        public TblPrepaymentExpenseRepository()
        {
            _AbstractRepository = new AbstractRepository<TblPrepaymentExpense>();
        }

        public void Create(TblPrepaymentExpense entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblPrepaymentExpense Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblPrepaymentExpense entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        public string CheckPrepaymentApvNo(string APVNo)
        {
            sb = new StringBuilder();
            sb.Append("SELECT APVNo FROM TblPrepaymentExpense WHERE APVNo = '" + APVNo + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckExpenseByAPVNo(string APVNo)
        {
            sb = new StringBuilder();
            sb.Append("SELECT top 1 ExpenseAcctCode FROM TblPrepaymentExpense WHERE APVNo = '" + APVNo + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

    }
}
