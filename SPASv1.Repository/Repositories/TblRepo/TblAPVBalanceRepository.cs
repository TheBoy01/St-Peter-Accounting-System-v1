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
using System.Data.Entity.Infrastructure;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblAPVBalanceRepository : IRepository<TblAPVBalance>
    {
        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblAPVBalance> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public TblAPVBalanceRepository()
        {
            _AbstractRepository = new AbstractRepository<TblAPVBalance>();
        }

        #endregion



        public void Create(TblAPVBalance entity)
        {
            throw new NotImplementedException();
        }

        public TblAPVBalance Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblAPVBalance entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        public decimal GetBalanceByAPVNo(string APVNo)
        {
            sb = new StringBuilder();
            sb.Append("Select APVBalance from TblAPVBalance Where APVNo='" + APVNo + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<decimal>(sb.ToString()).FirstOrDefault();
            }
        }

        public void UpdateBalance(string APVNo, decimal _TotalBalance)
        {
            sb = new StringBuilder();
            sb.Append("Update TblAPVBalance set APVBalance='" + _TotalBalance +"' where APVNo='" + APVNo +"' ");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void RecomputeAPVBalance(string _InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("sp_RecomputeAPVBalance '" + _InvoiceNo + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }
    }
}
