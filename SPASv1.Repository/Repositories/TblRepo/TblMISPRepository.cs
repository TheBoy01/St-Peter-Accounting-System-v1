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
    public class TblMISPRepository : IRepository<TblMISP>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblMISP> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblMISPRepository()
        {
            _AbstractRepository = new AbstractRepository<TblMISP>();
        }

        #endregion

        public void Create(TblMISP entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblMISP Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblMISP entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public string GenerateMasterInvoiceNo()
        {
            string YearMonth = "MI" +  DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");

            sb = new StringBuilder();
            sb.Append("select top 1 right(MasterInvoiceNo,6) as NewMasterInvoiceNo from TblMISP where left(MasterInvoiceNo,7)= '" + YearMonth + "' order by NewMasterInvoiceNo desc;");
            string latestMINo = string.Empty;

            using (_compContext = new DBContext())
            {
                latestMINo = _compContext.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }

            if (latestMINo != null) //meron data
            {
                int NewMINo = int.Parse(latestMINo) + 1;
                return YearMonth + "-" + NewMINo.ToString().PadLeft(6, '0');
            }
            else //wala
            {
                return YearMonth + "-" + "000001";
            }
        }


        public void Update_PaymentNoByMasterInvNo(string Generated_MasterInvoice, string InvoiceNo, string Generated_PaymentNumber)
        {
            sb = new StringBuilder();
            sb.Append("Update TblMISP set PaymentNo='"+Generated_PaymentNumber+"' where MasterInvoiceNo='"+Generated_MasterInvoice+"' and InvoiceNo='"+InvoiceNo+"'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public string GetTopOneAPVNoByMasterAPVNo(string MasterInvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 InvoiceNo from TblMISP where MasterInvoiceNo='" + MasterInvoiceNo +"'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
