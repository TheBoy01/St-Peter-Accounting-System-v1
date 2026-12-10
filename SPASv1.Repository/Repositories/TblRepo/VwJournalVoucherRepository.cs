using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Views;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class VwJournalVoucherRepository
    {
        private StringBuilder _sb;

        public VwJournalVoucherRepository()
        {
        }

        public IList<vw_JournalVoucher> GetJVList(DateTime From, DateTime To, String SubClass, String Status)
        {
            using (DBContext db = new DBContext())
            {
                switch (SubClass.ToUpper())
                {
                    case "ALL": return db.vw_JournalVoucher.Where(a => a.JVDate >= From && a.JVDate <= To && a.Status.ToUpper() == Status.ToUpper()).ToList();

                    default: return db.vw_JournalVoucher.Where(a => a.JVDate >= From && a.JVDate <= To && a.Status.ToUpper() == Status.ToUpper() && a.SubClass.ToUpper() == SubClass.ToUpper()).ToList();
                }
            }
        }

        public IList<vw_JournalVoucher> GetJVForHistory(DateTime From, DateTime To, String SubClass, String AuditUser)
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM vw_JournalVoucher ");
            _sb.Append("WHERE CONVERT(DATE, JVDate) BETWEEN CONVERT(DATE, '" + From + "') AND CONVERT(DATE, '" + To + "') ");

            if (SubClass.ToUpper() != "ALL")
            {
                _sb.Append("AND SubClass = '" + SubClass + "' ");
            }

            if (AuditUser.ToUpper() != "ALL" && !String.IsNullOrWhiteSpace(AuditUser))
            {
                _sb.Append("AND Author = '" + AuditUser + "' ");
            }

            _sb.Append("ORDER BY JVNo");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<vw_JournalVoucher>(_sb.ToString()).ToList();
            }
        }
    }
}
