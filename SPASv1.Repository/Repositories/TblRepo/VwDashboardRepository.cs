using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Context;
using System.Data.Entity.Infrastructure;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class VwDashboardRepository
    {
        private StringBuilder _sb;

        public VwDashboardRepository()
        {
        }

        public IList<qryDashboard> getDashboardOutput(String DashType, String UserID)
        {
            _sb = new StringBuilder();
            _sb.Append("sp_GetDashboardCount '" + DashType.ToUpper() + "', '" + UserID + "'");

            using (var _context = new DBContext())
            {
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;

                objectContext.CommandTimeout = 0;
                return _context.Database.SqlQuery<qryDashboard>(_sb.ToString()).ToList();
            }
        }

        //public IList<qryDashboard> getTransactionsToday()
        //{
        //    IList<qryDashboard> _ListTrx = new List<qryDashboard>();

        //    using (DBContext db = new DBContext())
        //    {
        //        _ListTrx = db.Database.SqlQuery<qryDashboard>("SELECT ReferenceType, COUNT(ReferenceNo) AS 'Count' FROM [vw_Dashboard] WHERE AuditDate = FORMAT(GETDATE(), 'MM-dd-yyyy') GROUP BY ReferenceType").ToList();
        //        _ListTrx = _ListTrx.Concat(db.Database.SqlQuery<qryDashboard>("SELECT DISTINCT ReferenceType, 0 AS 'Count' FROM [vw_Dashboard] WHERE ReferenceType NOT IN (SELECT ReferenceType FROM [vw_Dashboard] WHERE AuditDate = FORMAT(GETDATE(), 'MM-dd-yyyy') GROUP BY ReferenceType)").ToList()).ToList();
        //    }

        //    return _ListTrx;
        //}

        //public IList<qryDashboard> getForPosting()
        //{
        //    using (DBContext db = new DBContext())
        //    {
        //        return db.Database.SqlQuery<qryDashboard>("SELECT ReferenceType, COUNT(ReferenceNo) AS 'Count' FROM [vw_Dashboard] WHERE Status IN ('NEW', 'PENDING','PAID') GROUP BY ReferenceType ").ToList();
        //    }
        //}

        public IList<vwDashboard> getDetailsPerType(String ReferenceType)
        {
            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<vwDashboard>("SELECT * FROM [vw_Dashboard] WHERE ReferenceType = '" + ReferenceType + "' AND Status NOT IN ('POSTED', 'VOID') order by AuditDate asc ").ToList();
            }
        }
    }
}
