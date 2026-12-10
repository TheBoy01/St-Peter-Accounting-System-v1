using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;
using System.Data;
using SPASv1.Domain.Views;

namespace SPASv1.Presentation.Presenters
{
    public class PDCPresenter
    {
        IPDCView _IPDCView;
        private ServiceUnit _ServiceUnit;

        public PDCPresenter(IPDCView ISIMPView)
        {
            this._IPDCView = ISIMPView;
            _ServiceUnit = new ServiceUnit();
            Change += ISIMPView.GetMessage;
        }

        private event EventHandler<ChangeEventArgs> Change;

        private void OnChange(ChangeEventArgs e)
        {
            if (Change != null)
            {
                Change(this, e);
            }
        }

        private void NotifyInterface(string message, bool success)
        {
            OnChange(new ChangeEventArgs { Message = message, Success = success });

        }

        public void readCompanyPaymentsBankAccounts()
        {
            //_IPDCView.qryPaymentTypeBankAccounts = _ServiceUnit.MISPService.readCompanyPaymentsBankAccounts();
        }

        public void GetPostedCheckInvoice()
        {
            _IPDCView.LookUp_LoadingMessage = "Fetching Data";
            _IPDCView.qryPostedInvoiceList = _ServiceUnit.SIMPService.GetPostedCheckInvoice(_IPDCView.qryPDCCriteria);
            _IPDCView.LookUp_LoadingValue = 100;
            _IPDCView.LookUp_LoadingMessage = "Fetching Data Finish";
        }

        public void Compute()
        {
            _IPDCView.LookUp_LoadingMessage = "Computing APV";
            _IPDCView.qryISIMP_MPSI_PaymentList = _ServiceUnit.SIMPService.Compute(_IPDCView.qrySIMPInfos);
            _IPDCView.LookUp_LoadingValue = 100;
            _IPDCView.LookUp_LoadingMessage = "Computing APV Finish";
        } 

        public void GetVendorList()
        {
            _IPDCView.VendorList = _ServiceUnit.SIMPService.GetVendorList();
        }

        public void CanCreate()
        {
            try
            {
                _IPDCView.LookUp_LoadingValue = 0;
                _IPDCView.LookUp_LoadingMessage = "Checking Details";
                _IPDCView.CanCreate = _ServiceUnit.SIMPService.CanCreate(_IPDCView.qryISIMP_MPSI_PaymentList, _IPDCView.GridTotalAmount, _IPDCView.qrySIMPInfos);
                _IPDCView.LookUp_LoadingMessage = "Checking Finish";
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IPDCView.CanCreate = false;
                //_IPDCView.LookUp_LoadingValue = 100;
            }
        }

        public void IsCheckNameChanged()
        {
            _IPDCView.LookUp_LoadingMessage = "Checking Check Name";
            _IPDCView.LookUp_LoadingValue = 0;
            _IPDCView.IsCheckNameChanged = _ServiceUnit.SIMPService.IsCheckNameChanged(_IPDCView.qryISIMP_MPSI_PaymentList, _IPDCView.qrySIMPInfos.InvoiceNo);
            _IPDCView.LookUp_LoadingMessage = "Checking Finish";
        }

        public void InsertInvoice()
        {
            IList<qryISIMP_Grid_Info> _qryISIMP_MPSI_PaymentList = new List<qryISIMP_Grid_Info>();
            for (int i = 0; i < _IPDCView.qryISIMP_MPSI_PaymentList.Count; i++)
            {
                int row = i + 1;
                decimal Percentage = row / Convert.ToDecimal(_IPDCView.qryISIMP_MPSI_PaymentList.Count);
                //_IPDCView.LookUp_LoadingValue = Convert.ToInt32(Percentage * 100);
                _IPDCView.LookUp_LoadingMessage = "Generating Payment No " + Convert.ToInt32(Percentage * 100).ToString() + "%";
                _IPDCView.GeneratedPaymentNo = _ServiceUnit.SIMPService.GeneratePaymentNo();
                //_ISIMPView.BGWorker_Report_Message = "Generating Batch No";
                _IPDCView.LookUp_LoadingMessage = "Inserting Payment" + Convert.ToInt32(Percentage * 100).ToString() + "%";
                _ServiceUnit.SIMPService.InsertInvoiceHdr(_IPDCView.GeneratedBatchNo, _IPDCView.GeneratedPaymentNo, _IPDCView.qrySIMPInfos,
                                                          _IPDCView.EmpCode, _IPDCView.qryISIMP_MPSI_PaymentList[i]);
                _ServiceUnit.SIMPService.InsertInvoiceDtl(_IPDCView.GeneratedPaymentNo, 
                                                          _IPDCView.qrySIMPInfos.InvoiceNo,_IPDCView.EmpCode,3,
                                                          _IPDCView.qryISIMP_MPSI_PaymentList[i].PaymentAmount);
                _ServiceUnit.SIMPService.CreatePDC(_IPDCView.GeneratedPaymentNo);
                _IPDCView.qryISIMP_MPSI_PaymentList[i].PaymentNumber = _IPDCView.GeneratedPaymentNo;
                _qryISIMP_MPSI_PaymentList.Add(_IPDCView.qryISIMP_MPSI_PaymentList[i]);
            }

            _IPDCView.qryISIMP_MPSI_PaymentList = _qryISIMP_MPSI_PaymentList.ToList();
        }


        public void GenerateBatchNo()
        {

            _IPDCView.LookUp_LoadingMessage = "Generating Batch No";
            _IPDCView.GeneratedBatchNo = _ServiceUnit.SIMPService.GenerateBatchNo();
            _IPDCView.LookUp_LoadingMessage = "Batch No. Generated Successfully";
        }
        public void AuthorizeCheckName()
        {
            try
            {
                _IPDCView.IsAuthorized = _ServiceUnit.SIMPService.AuthorizeCheckName(_IPDCView.qryCNAuthorizationAccount,_IPDCView.EmpID);
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                _IPDCView.IsAuthorized = false;
            }
        }

        public void InsertAuthorization()
        {
            //_ServiceUnit.SIMPService.InsertAuthorization(_ISIMPView.qrySIMPInfos.InvoiceNo, _IInvoiceView.OldCheckName, _IInvoiceView.TblInvoiceHdr.CheckName, _IInvoiceView.EmpID);
        }

        public void UpdateRequestStatByInvoiceNo()
        {
            _IPDCView.LookUp_LoadingMessage = "Updating APV Request";
            _ServiceUnit.SIMPService.UpdatePR(_IPDCView.PRStat,_IPDCView.qrySIMPInfos.InvoiceNo,_IPDCView.EmpCode);
        }

        public void GetVoucherReport()
        {
            Report _Report = new Report();

            _Report = _ServiceUnit.SIMPService.ReadVoucherReport(_IPDCView.PrintPaymentNoList, _IPDCView.TblEmployee, _IPDCView.RefCompany);
            _IPDCView.ReportName = _Report.ReportName;
            _IPDCView.WindowName = _Report.WindowName;
            _IPDCView.SelectionFormula = _Report.SelectionFormula;
            _IPDCView.FormulaFields = _Report.FormulaFields;
        }

        public void GetCheckReport()
        {
            Report _Report = new Report();

            _Report = _ServiceUnit.SIMPService.ReadCheckReport(_IPDCView.PrintPaymentNoList, _IPDCView.TblEmployee, _IPDCView.RefCompany);
            _IPDCView.ReportName = _Report.ReportName;
            _IPDCView.WindowName = _Report.WindowName;
            _IPDCView.SelectionFormula = _Report.SelectionFormula;
            _IPDCView.FormulaFields = _Report.FormulaFields;
        }

        public void Insert_CheckNameAuthList()
        {
            _IPDCView.LookUp_LoadingMessage = "Inserting Authorization";
            _ServiceUnit.SIMPService.Insert_CheckNameAuthList(_IPDCView.qryISIMP_MPSI_PaymentList, _IPDCView.qrySIMPInfos.InvoiceNo,_IPDCView.EmpID);
            _IPDCView.LookUp_LoadingValue = 100;
            _IPDCView.LookUp_LoadingMessage = "Inserting Authorization Finish";
        }
    }
}
