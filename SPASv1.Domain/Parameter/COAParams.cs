using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using System.Data;

namespace SPASv1.Domain.Parameter
{
    public class COAParams
    {
        public String ExcelFile { get; set; }
        public TblChartOfAccounts TblChartOfAccounts { get; set; }
        public RefGLOption_COA RefGLOption_COA { get; set; }
        public RefGroupAccount RefGroupAccount { get; set; } 
        public DataTable DtChartOfAccounts { get; set; }
        public DataTable DtCodes { get; set; }
        public TblChartOfAccountsTerritory TblChartOfAccountsTerritory { get; set; }
        public TblChartOfAccountsDivision TblChartOfAccountsDivision { get; set; }
        public TblChartOfAccountsDepartment TblChartOfAccountsDepartment { get; set; }
        public RefGLOption RefGLOption { get; set; }
        public IList<RefGLOption_COA> ListRefGLOption_COA { get; set; }
        public Boolean CanCreate { get; set; }
        public Boolean CanUpdate { get; set; }
        public Boolean CanDelete { get; set; }
    }
}
