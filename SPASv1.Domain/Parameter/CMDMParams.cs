using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using System.Data;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;

namespace SPASv1.Domain.Parameter
{
    public class CMDMParams
    {
        public TblUser TblUser { get; set; }

        public TblCMDM TblCMDM { get; set; }

        public DataTable DtCMDMEntry { get; set; }

        public DataTable DtUploadHeader { get; set; }

        public DataTable DtUploadEntry { get; set; }

        public IList<TblChartOfAccounts> ListCOA { get; set; }

        public IList<qryAccountCodes> ListBranchAcc { get; set; }

        public IList<tblAsignatory> ListAsignatory { get; set; }

        public IList<qryUploadCMDM> ListUploadHeader { get; set; }

        //public IList<qryUploadCMDMEntry> ListUploadEntry { get; set; }

        public IList<TblCustomer> ListCustomer { get; set; }

        public IList<RefCMDMAdvancesType> ListAdvances { get; set; }

        public IList<RefCMDMSettlement> ListSettlement { get; set; }

        public IList<TblEntry> ListEntry { get; set; }

        public Boolean CanPost { get; set; }

        public Boolean CanVoid { get; set; }

        public Boolean AuditUserCanPost { get; set; }

        public Boolean AuditUserCanVoid { get; set; }
    }
}
