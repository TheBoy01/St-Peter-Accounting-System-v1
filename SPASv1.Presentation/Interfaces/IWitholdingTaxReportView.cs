using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.Models;
using SPASv1.Domain.LookUps;
using CrystalDecisions.CrystalReports.Engine;

namespace SPASv1.Presentation.Interfaces
{
    public interface IWitholdingTaxReportView : IReport
    {

        void GetMessage(object sender, ChangeEventArgs e);
        IList<RefPaymentRequestType> RefPaymentRequestType { set; }
        IList<qryTaxListingReport> qryTaxListingReport { get; set; }
        List<string> _PrintedInvoiceList { get; set; }
        string SelectedInvoiceTax { get; set; }
        ReportDocument RptDoc { get; set; }
        TblUser User { get; }
        bool CanPrint { set; }
        List<string> UsersList { set; }
        RefCompany RefCompany { get; }
    }
}
