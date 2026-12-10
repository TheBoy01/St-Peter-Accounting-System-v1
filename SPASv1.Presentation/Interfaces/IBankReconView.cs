using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using System.Data;

namespace SPASv1.Presentation.Interfaces
{
    public interface IBankReconView
    {
        void GetMessage(object sender, ChangeEventArgs e);
        RefCompany _RefCompany { get; }

        string FileDestination { get; }
        string LoadingMessage { set; }
        string EmpCode { get; }
        string DisplayTotalAmount { set; }
        string BankCode { get; set; }
        string BankAcctNo { get; set; }
        string NotExistsCheckNoList { set; }
        string BankRecon_RptLocalPath { get; } 

        int LoadingValue { get; set; }

        bool CanCreate { get; set; }
        bool IsCIB { get; set; }
        bool CanEndorse { get; set; }

        qryBankReconCriteria qryBankReconCriteria { get; }

        IList<qryBankReconList> qryBankReconList { set; }
        IList<qryBankList> qryBankList { set; }

        IList<TblBankReconDtl> Extracted_BankReconDtl { get; set; }

        IList<TblChkHistory> TblChkHistory { set; }
        qryChkHistoryCriteria qryChkHistoryCriteria { get; }

        IList<qryPaymentTypeBankAccounts> qryPaymentTypeBankAccounts { set; }

        IList<qryBankReconReport> qryBankReconReport { get; set; }
        qryReconReportCriteria qryReconReportCriteria { get; }

        qryLookUpCriteria qryLookUpCriteria { get; }
        IList<qryUnreconciledList> qryUnreconciledList { set; }
        IList<qryVerifiyList> qryVerifiyList { get; }
        IList<RefPaymentRequestType> RefPaymentRequestType { set; }
        IList<qryChkEndorsementList> qryChkEndorsementList { set; }

        IList<string> SelectedPyList { get; }
    }
}
