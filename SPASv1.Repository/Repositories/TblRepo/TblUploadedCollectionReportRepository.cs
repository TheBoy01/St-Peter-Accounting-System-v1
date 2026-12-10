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
    public class TblUploadedCollectionReportRepository : IRepository<TblUploadedCollectionReport>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblUploadedCollectionReport> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblUploadedCollectionReportRepository()
        {
            _AbstractRepository = new AbstractRepository<TblUploadedCollectionReport>();
        }

        #endregion


        public void Create(TblUploadedCollectionReport entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblUploadedCollectionReport Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblUploadedCollectionReport entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        public string CheckPaymentNo(string PaymentNumber)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentNo from TblUploadedCollectionReport where PaymentNo='" + PaymentNumber + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetCheckBookIDByPaymentNo(string _PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select DepoCheckBookID from TblUploadedCollectionReport where PaymentNo='" + _PaymentNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetAccountCodeByPaymentNo(string _PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("Select BankAcctCode from TblUploadedCollectionReport where PaymentNo='" + _PaymentNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
