using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Rules;
using SPASv1.Repository.Utility;
using System.Data;
using System.Globalization;
using SPASv1.Presentation.Interfaces;
using System.Text.RegularExpressions;
using SPASv1.Service.Utilities;

namespace SPASv1.Service.Contracts
{
    public class BIRReportService
    { 
        
        RepositoryUnit _RepositoryUnit;
        ServiceUnit _ServiceUnit;
        //StringBuilder sb;
        //IInvoiceRules _IInvoiceRules;
        //bool success = false;

        public BIRReportService()
        {
            _RepositoryUnit = new RepositoryUnit();
            _ServiceUnit = new ServiceUnit();

        }

        public IList<qryBIR_InputTaxReport> SearchInputTaxReport(qryBIRReportCriteria qryBIRReportCriteria)
        {
           return _RepositoryUnit.TblPaymentHdrRepository.SearchInputTaxReport(qryBIRReportCriteria);
        }

        public qryBIR_InputTaxReport GetInputTaxDetails(qryBIR_InputTaxReport qryBIR_InputTaxReport)
        {
            string _VendorID = _RepositoryUnit.TblInvoiceHdrRepository.GetVendorIDByInvoiceNo(qryBIR_InputTaxReport.OPNO);

            qryBIR_InputTaxReport _qryBIR_InputTaxReport = new qryBIR_InputTaxReport
            {
                PaymentNumber = qryBIR_InputTaxReport.PaymentNumber,
                Purpose = qryBIR_InputTaxReport.Purpose,
                OPDATE = qryBIR_InputTaxReport.OPDATE,
                NAMESTR = qryBIR_InputTaxReport.NAMESTR,
                TIN = qryBIR_InputTaxReport.TIN,
                ADDR = _RepositoryUnit.TblVendorAddressRepository.GetVendorAddress(qryBIR_InputTaxReport.OPNO, _VendorID),
                TOTALAMT = qryBIR_InputTaxReport.TOTALAMT,
                INPUT = _RepositoryUnit.TblInvoiceDtlRepository.GetInputTax(qryBIR_InputTaxReport.OPNO),
                AP = _RepositoryUnit.TblInvoiceDtlRepository.GetAPAmount(qryBIR_InputTaxReport.OPNO),
                WTAX = _RepositoryUnit.TblInvoiceDtlRepository.GetWTaxAmount(qryBIR_InputTaxReport.OPNO),
                OPNO = qryBIR_InputTaxReport.OPNO,
                TRANSREF = qryBIR_InputTaxReport.TRANSREF,
                CVNAME = qryBIR_InputTaxReport.CVNAME
            };

            return _qryBIR_InputTaxReport;
        }
    }
}
