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
    public class TblPDCRepository : IRepository<TblPDC>
    {

        #region Private Member Variables

        private DBContext _compContext; 
        StringBuilder sb;
        private AbstractRepository<TblPDC> _AbstractRepository;

        #endregion

        #region Constructors
        public TblPDCRepository()
        {
            _AbstractRepository = new AbstractRepository<TblPDC>();
        }

        #endregion

        public void Create(TblPDC entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblPDC Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblPDC entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public string GetPaymentNumberByPaymentNo(string SelectedPaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentNumber from TblPDC where PaymentNumber='" + SelectedPaymentNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void CreateJVReversalPDC(string PaymentNumber,string EmpCode)
        {
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand("sp_CreatePDCJV '" + PaymentNumber + "', '" + EmpCode + "'");
            }
        }

    }
}
