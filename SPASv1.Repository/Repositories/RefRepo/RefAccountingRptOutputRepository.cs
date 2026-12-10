using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefAccountingRptOutputRepository
    {
        private StringBuilder _sb;

        public RefAccountingRptOutputRepository()
        {
        }

        public IList<RefAccountingRptOutput> getRefReportOutput()
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT OutputName, Hierarchy, AuditUser, AuditDate FROM RefAccountingRptOutput ORDER BY Hierarchy ASC");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefAccountingRptOutput>(_sb.ToString()).ToList();
            }
        }
    }
}
