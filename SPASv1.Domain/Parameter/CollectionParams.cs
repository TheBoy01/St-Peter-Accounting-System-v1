using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using System.Data;
using SPASv1.Domain.Views;

namespace SPASv1.Domain.Parameter
{
    public class CollectionParams
    {
        public TblUser TblUser { get; set; }

        public TblCollectionHdr TblCollectionHdr { get; set; }

        public IList<TblCollectionDtl> ListTblCollectionDtl { get; set; }

        public DataTable DtCollectionDtl { get; set; }

        public IList<String> ListFilename { get; set; }

        public IList<TblChartOfAccounts> ListCOA { get; set; }

        public IList<qryAccountCodes> ListBrancAcc { get; set; }

        public IList<tblAsignatory> ListAsignatory { get; set; }

        public DateTime TrxDate { get; set; }

        public Int32 TrxWeek { get; set; }

        public Boolean CanPost { get; set; }

        public Boolean CanVoid { get; set; }

        public Boolean AuditUserCanPost { get; set; }

        public Boolean AuditUserCanVoid { get; set; }
    }
}
