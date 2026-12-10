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
    public class TblUpdatedChequeNoRepository
    {
        #region Private Member Variables

        StringBuilder sb;

        #endregion

        public void Insert_PaymentCheque(TblUpdatedChequeNo _TblUpdatedChequeNo)
        {
            sb = new StringBuilder();
            sb.Append("Insert into TblUpdatedChequeNo values ('" + _TblUpdatedChequeNo.PaymentNumber + "','" + _TblUpdatedChequeNo.OldCheckNo + "','" + _TblUpdatedChequeNo.NewCheckNo + "','" + _TblUpdatedChequeNo.AuditDate + "','" + _TblUpdatedChequeNo.AuditUser + "')");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }


        public string CheckPaymentIfUploaded(string PaymentNumber)
        {
            sb = new StringBuilder();
            sb.Append("Select top 1 PaymentNumber from TblUpdatedChequeNo where PaymentNumber='"+PaymentNumber+"' ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public List<string> GetPaymentNoListByCheckNo(string _CheckNo)
        {
            sb = new StringBuilder();
            sb.Append("Select distinct PaymentNumber from TblUpdatedChequeNo where NewCheckNo like '%" + _CheckNo + "%' ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }
    }
}
