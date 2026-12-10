using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using System.Data;
using SPASv1.Domain.Views;

namespace SPASv1.Presentation.Interfaces
{
    public interface IProductionView : IMsgBox, ILoading
    {
        TblUser TblUser { get; }
        TblEmployee TblEmployee { get; } 
        IList<RefProdDocType> RefProdDocType { set; }
        IList<RefProductionType> RefProductionType { set; }
        IList<TblCustomer> ListTblCustomer { set; }
        IList<TblChartOfAccounts> ListTblChartOfAccounts { set; }
        IList<qryAccountCodes> ListqryAccountCodes { set; }
        IList<vw_Production> ListvwProduction { set; }
        IList<vw_ProdCollection> ListVwProdCollection { set; }
        vw_Production vw_Production { get; set; }
        TblProductionHdr TblProductionHdr { get; set; }
        DataTable DtProductionDtl { get; set; }
        vw_ProdCollection vw_ProdCollection { get; set; }
        TblProdCollectionHdr TblProdCollectionHdr { get; set; }
        DataTable DtCollectionDtl { get; set; }
        TblProductionBatch TblProductionBatch { get; } 
        DataTable DtProdBatch { get; set; }
        Boolean CanDoTask { set; }
        String CompanyCode { get; }
        String ExcelFile { get; }
    }
}
