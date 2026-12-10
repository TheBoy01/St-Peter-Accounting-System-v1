using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;

namespace SPASv1.Presentation.Presenters
{
    public class WitholdingTaxReportPresenter
    {
        IWitholdingTaxReportView _IWitholdingTaxReportView;
        public ServiceUnit _ServiceUnit;

        public WitholdingTaxReportPresenter(IWitholdingTaxReportView IWitholdingTaxReportView)
        {
            this._IWitholdingTaxReportView = IWitholdingTaxReportView;
            _ServiceUnit = new ServiceUnit();
            Change += IWitholdingTaxReportView.GetMessage;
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


        public void readClassIDs()
        {
            _IWitholdingTaxReportView.RefPaymentRequestType = _ServiceUnit.WitholdingTaxReportService.readClassIDs();
        }

        public void GetInvoiceTaxInfoList()
        {
            _IWitholdingTaxReportView.qryTaxListingReport = _ServiceUnit.WitholdingTaxReportService.GetInvoiceTaxInfoList();
        }

        public void GetWitholdingTaxReport()
        {
            Report _Report = new Report();
           // _Report = _ServiceUnit.WitholdingTaxReportService.ReadTaxReport(_IWitholdingTaxReportView.SelectedInvoiceTax,_IWitholdingTaxReportView.User.EmpCode);
           //_IWitholdingTaxReportView.RptDoc = _ServiceUnit.WitholdingTaxReportService.GetWitholdingTaxReport(_IWitholdingTaxReportView.qryTaxListingReport,
                                                                           //_IWitholdingTaxReportView.SelectedInvoiceTax,
                                                                           //_IWitholdingTaxReportView.RptDoc);
            _IWitholdingTaxReportView.ReportName = _Report.ReportName;
            _IWitholdingTaxReportView.WindowName = _Report.WindowName;
            _IWitholdingTaxReportView.SelectionFormula = _Report.SelectionFormula;
            _IWitholdingTaxReportView.FormulaFields = _Report.FormulaFields;
        }

        public void CheckInvoicePrinted()
        {
            try
            {
                _IWitholdingTaxReportView.CanPrint = _ServiceUnit.WitholdingTaxReportService.AuthorizeTaxForm(_IWitholdingTaxReportView._PrintedInvoiceList, _IWitholdingTaxReportView.User.EmpID);
        
            }
            catch (Exception e)
            {
                this.NotifyInterface(e.Message, false);
                if (e.Message == "Only authorize user can re-print all selected invoice.")
                {
                    _IWitholdingTaxReportView.CanPrint = false;
                }
                if (e.Message.Contains("Only authorize user can re-print this"))
                {
                    _IWitholdingTaxReportView.CanPrint = true;
                }
                else
                {
                    _IWitholdingTaxReportView.CanPrint = false;
                }
            }
         }

        public void GetInvoiceToPrint()
        {
            _IWitholdingTaxReportView.SelectedInvoiceTax = _ServiceUnit.WitholdingTaxReportService.GetInvoiceList(_IWitholdingTaxReportView._PrintedInvoiceList, _IWitholdingTaxReportView.User.EmpID);
        }

        public void InsertPrintedInvoice()
        {
            _ServiceUnit.WitholdingTaxReportService.InsertPrintedInvoice(_IWitholdingTaxReportView.SelectedInvoiceTax, _IWitholdingTaxReportView.User.EmpCode);
        }

        public void readUsers()
        {
            _IWitholdingTaxReportView.UsersList = _ServiceUnit.WitholdingTaxReportService.GetUsersList(_IWitholdingTaxReportView.RefCompany.CompanyCode);
        }
    }
}
