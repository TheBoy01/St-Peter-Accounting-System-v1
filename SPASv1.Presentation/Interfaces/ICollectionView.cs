using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using System.Data;

namespace SPASv1.Presentation.Interfaces
{
    public interface ICollectionView
    {
        void GetMessage(object sender, ChangeEventArgs e);

        int LoadingValue { get; set; }
        String LoadingMessage { set; }
        TblUser TblUser { get; }
        String ExcelFile { get; }
        Boolean CanDoTask { set; }
        String SelectedRefNo { get; }
        DataTable DtCollectionDtl { get; set; }
        TblCollectionHdr TblCollectionHdr { get; set; }
        IList<qryAccountCodes> ListqryAccountCodes { set; }
        IList<qryCollectionView> ListqryCollectionView { set; }
        IList<TblChartOfAccounts> ListTblChartOfAccounts { set; }
        IList<TblCollectionHdr> ListCollectionToBeApprovePost { get; }
        DateTime SelectedTrxDate { get; }
        int SelectedTrxWeek { get; }
        RefCompany RefCompany { get; } 
    }
}
