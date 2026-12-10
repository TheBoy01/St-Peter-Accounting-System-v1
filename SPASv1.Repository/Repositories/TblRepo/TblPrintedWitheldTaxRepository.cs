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
    public class TblPrintedWitheldTaxRepository : IRepository<TblPrintedWitheldTax>
    {

        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblPrintedWitheldTax> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblPrintedWitheldTaxRepository()
        {
            _AbstractRepository = new AbstractRepository<TblPrintedWitheldTax>();
        }

        #endregion

        public void Create(TblPrintedWitheldTax entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblPrintedWitheldTax Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblPrintedWitheldTax entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public string CheckIfPrintedFormByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();

            sb.Append("select top 1 InvoiceNo from TblPrintedWitheldTax where InvoiceNo='"+ InvoiceNo +"'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void InsertPrintedInvoice(TblPrintedWitheldTax _TblPrintedWitheldTax)
        {
            sb = new StringBuilder();

            sb.Append("Insert into TblPrintedWitheldTax values ('"+_TblPrintedWitheldTax.InvoiceNo+"','"+_TblPrintedWitheldTax.PrintUser+"','"+_TblPrintedWitheldTax.PrintDate+"')");

            using (var _compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }
    }
}
