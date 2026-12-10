using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using System.Data;
using SPASv1.Domain.Views;

namespace SPASv1.Domain.Parameter
{
    public class ARParams
    {
        public String CompanyCode { get; set; }
        public IList<TblChartOfAccounts> ListTblChartOfAccounts { get; set; }
        public IList<qryAccountCodes> ListqryAccountCodes { get; set; }
        public IList<tblAsignatory> ListAsignatory { get; set; }
        public TblProductionHdr TblProductionHdr { get; set; }
        public DataTable DtProductionDtl { get; set; }
        public TblProdCollectionHdr TblProdCollectionHdr { get; set; }
        public vw_ProdCollection vw_ProdCollection { get; set; }
        public DataTable DtCollectionDtl { get; set; }
        public DataTable DtBatch { get; set; }
        public Boolean CanProceed { get; set; }
        public Boolean AuditUserCanPostVoid { get; set; }
    }
}
