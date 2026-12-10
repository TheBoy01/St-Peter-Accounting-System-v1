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
    public class TblPrintedPaymentRepository : IRepository<TblPrintedPayment>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblPrintedPayment> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public TblPrintedPaymentRepository()
        {
            _AbstractRepository = new AbstractRepository<TblPrintedPayment>();
        }

        #endregion

        public void Create(TblPrintedPayment entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblPrintedPayment Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public void Update(TblPrintedPayment entityNewVal)
        {
            //var oldEntity = this.Read(entityNewVal.InvoiceNo);

            //if (oldEntity.EditDate < entityNewVal.EditDate)
            //{
            //    entityNewVal.AuditUser = oldEntity.AuditUser;
            //    entityNewVal.AuditDate = oldEntity.AuditDate;

            //    _AbstractRepository.Update(entityNewVal);
            //}

            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }


        public string CheckPaymentNumber(string PaymentNumber)
        {
            sb = new StringBuilder();

            sb.Append("select PaymentNumber from TblPrintedPayment where PaymentNumber='" + PaymentNumber + "'");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
