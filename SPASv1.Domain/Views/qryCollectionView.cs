using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryCollectionView
    {
        public String RefNo { get; set; }

        public String TrxMonth { get; set; }

        public Int32 TrxWeek { get; set; }

        public String Status { get; set; }

        public Int32 Rows { get; set; }

        public Decimal Amount { get; set; }

        public String AuditUser { get; set; }

        public DateTime AuditDate { get; set; }
    }
}
