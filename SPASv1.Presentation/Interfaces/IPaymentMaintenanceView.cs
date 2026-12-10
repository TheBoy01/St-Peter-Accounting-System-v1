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
    public interface IPaymentMaintenanceView
    {
        void GetMessage(object sender, ChangeEventArgs e);
        RefCompany RefCompany { get; }

        IList<qryPaymentTypeBankAccounts> qryPostingTypeOfPayment_List { set; }
        qryPaymentMaintenanceCriteria qryPaymentMaintenanceCriteria { get; }
        string LookUp_LoadingMessage { set; }
        int LookUp_LoadingValue { get; set; }
        string Uploading_LoadingMessage { set; }
        int Uploading_LoadingValue { get; set; }
        string Posting_LoadingMessage { set; }
        int Posting_LoadingValue { get; set; }
        IList<qryPaymentsList> qryPaymentListForPosting { set; }
        bool IsMISPSelected { get; }
        List<string> PaymentList { get; }
        string EmpCode { get; }
        string PaymentStat { get; }
        string ICR_ExcelFile_Path { get; }
        TblEmployee TblEmployee { get; }
        DataTable ICR_Excel_Details { get; set; }
        bool IsReadyToUpload_ICR { get; set; }
        bool CanUpload { get; set; }
        IList<qryICRCheckNoList> qryICRCheckNoList { get; set; }
        IList<qryICR_Uploading_Result> qryICR_Uploading_Result { set; }
        string BankCode { get; set; }
        bool CanPost { set; }
        IList<qryICR_DailySummary> qryICR_DailySummary { get; set; }
        qryICR_DailySummaryCriteria qryICR_DailySummaryCriteria { get; }
        bool CanPrint { set; }
        string DailyICRSummary_Template_Report_Path { get; }
        string DailyICRSummary_SavePath { get; }
        DateTime PostingDate { get; }
        bool IsAuthorized { get; set; }
        qryCNAuthorizationAccount qryCNAuthorizationAccount { get; }
        string EmpID { get; }
        DateTime NewTab_SelectedPaymentDate { set; }
        string NewTabSelected_PaymentNo { get; }
        IList<qryAdvisePaymentList> qryAdvisePaymentList { set; }
        qryAdvisePaymentListCriteria qryAdvisePaymentListCriteria { get; }
        IList<qryAdvisePaymentList> SelectedAdviseList { get; }
        string CIBCheckNo { get; }
        bool IsCIB { get; }
        bool IsSuccessAdvise { get; }
        bool CanSendAdvise { set; }
        IList<TblUploadedCollectionReport> UploadedCollRepList { get; set; }
        List<string> IncompletePaymentNoList { set; }
    }
}
