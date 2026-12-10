using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using System.Data;
using SPASv1.Domain.Views;

namespace SPASv1.Domain.Parameter
{
    public class JVParams
    {
        public TblUser TblUser { get; set; }

        public TblJournalVoucher TblJournalVoucher { get; set; }

        public DataTable DtTblJournalVoucherDetails { get; set; }

        public IList<qryAccountCodes> ListBranchAcc { get; set; }

        public IList<TblChartOfAccounts> ListCOA { get; set; }

        public IList<tblAsignatory> ListAsignatory { get; set; }

        public IList<TblEntry> ListEntry { get; set; }

        public TblJVReversal TblJVReversal { get; set; }

        public Boolean isReverseEntry { get; set; }

        public String PrimaryJVNo { get; set; }

        public Boolean CanPost { get; set; }

        public Boolean CanVoid { get; set; }

        public Boolean AuditUserCanPost { get; set; }

        public Boolean AuditUserCanVoid { get; set; }
    }
}
