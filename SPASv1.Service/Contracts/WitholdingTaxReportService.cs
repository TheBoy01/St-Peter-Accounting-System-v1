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
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using SPASv1.Presentation.Interfaces;


namespace SPASv1.Service.Contracts
{
    public class WitholdingTaxReportService
    {
        RepositoryUnit _RepositoryUnit;
        ServiceUnit _ServiceUnit;

        private string DatabaseUserName = "sa"; //from settings but not in app.config
        private string DatabasePassword = "5T8U67Yitd2016";

        public WitholdingTaxReportService()
        {
            _RepositoryUnit = new RepositoryUnit();
            _ServiceUnit = new ServiceUnit();
        }

        public IList<RefPaymentRequestType> readClassIDs()
        {
            return _RepositoryUnit.RefPaymentRequestTypeRepository.ReadRefRequestType();
        }

        public IList<qryTaxListingReport> GetInvoiceTaxInfoList()
        {
            qryInvoiceWitholdingTax _qryInvoiceWitholdingTax = new qryInvoiceWitholdingTax();
            return _RepositoryUnit.TblInvoiceHdrRepository.GetInvoiceTaxInfoList(_qryInvoiceWitholdingTax, "");
        }

        public ReportDocument GetWitholdingTaxReport(IList<qryTaxListingReport> _qryTaxListingReport, string SelectedInvoiceTax,
                                           ReportDocument _RptDoc)
        {
            qryTaxListingReport _ReportDetails = new qryTaxListingReport();




            //for (int i = 0; i < _qryTaxListingReport.Cast<qryTaxListingReport>().
            //    Where(a => a.InvoiceNo == SelectedInvoiceTax).Count(); i++)
            //{
            for (int i = 0; i < _qryTaxListingReport.Count; i++)
            {
                if (_qryTaxListingReport[i].InvoiceNo == SelectedInvoiceTax)
                {
                    _ReportDetails = _qryTaxListingReport[i];
                    break;
                }
            }

            //DateTime _InvoiceDateTo = GetInvoiceDateTo(_ReportDetails.InvoiceDate);


            _RptDoc.Refresh();
            _RptDoc.RecordSelectionFormula = "{sp_GetWitholdingTax_2307;1.InvoiceNo} = '" + SelectedInvoiceTax + "'";
            //_RptDoc.SetParameterValue("PayeeTIN",_ReportDetails.TIN);
            //_RptDoc.SetParameterValue("PayeeName",_ReportDetails.Payee);
            //_RptDoc.SetParameterValue("InvoiceDate",_ReportDetails.InvoiceDate);
            //_RptDoc.SetParameterValue("PayeeAddress",_ReportDetails.Address);
            //_RptDoc.SetParameterValue("PayeeZipCode",_ReportDetails.ZipCode);

            //string Path = @"C:\Tax\\" + _ReportDetails.InvoiceNo + " - Witholding Tax.pdf";
            //RptDocument.ExportToDisk(ExportFormatType.PortableDocFormat, _SOAAttachmentPath);

            //RptDocument.SaveAs(_SOAAttachmentPath);

            //ExportOptions CrExportOptions;
            //DiskFileDestinationOptions CrDiskFileDestinationOptions = new DiskFileDestinationOptions();
            //PdfRtfWordFormatOptions CrFormatTypeOptions = new PdfRtfWordFormatOptions();
            //CrDiskFileDestinationOptions.DiskFileName = Path;
            //CrExportOptions = _RptDoc.ExportOptions;
            //{
            //    CrExportOptions.ExportDestinationType = ExportDestinationType.DiskFile;
            //    CrExportOptions.ExportFormatType = ExportFormatType.PortableDocFormat;
            //    CrExportOptions.DestinationOptions = CrDiskFileDestinationOptions;
            //    CrExportOptions.FormatOptions = CrFormatTypeOptions;
            //}
            //_RptDoc.Export();
            return _RptDoc;

        }

        public DateTime GetInvoiceDateTo(DateTime InvoiceDate)
        {
            DateTime _InvoiceDateTo = InvoiceDate;
            switch (InvoiceDate.Month)
            {
                case 1:
                case 4:
                case 7:
                case 10:
                    //_InvoiceDateTo.AddMonths(1);
                    _InvoiceDateTo = new DateTime(InvoiceDate.Year, InvoiceDate.Month, DateTime.DaysInMonth(InvoiceDate.Year, InvoiceDate.Month));
                    break;

                case 2:
                case 5:
                case 8:
                case 11:
                    //_InvoiceDateTo.AddMonths();
                    break;

                case 3:
                case 6:
                case 9:
                case 12:

                    break;
            }

            return _InvoiceDateTo;
        }

        public Report ReadTaxReport(string InvoiceNo, string User, qryInvoiceWitholdingTax _qryInvoiceWitholdingTax,
                                    RefCompany _RefCompany)
        {
            //auto update address id for printing tax 
            //ensure mo na ung string Invoice mo dito ay multiple invoice na bago ka mag cast ng report.
            Report _Report = new Report();
            DataTable formulaFields = new DataTable();
            DataTable ParameterFields = new DataTable();
            RefSignatories _RefSignatories = new RefSignatories();
            _RefSignatories = _RepositoryUnit.RefSignatoriesRepository.Read("WitholdingTax");

            _RepositoryUnit.TblVendorAddressRepository.FixVendorAddressByVendorID(InvoiceNo);

            if (!_RefCompany.CompanyCode.Contains("SPLP") || _RefCompany.CompanyName.Contains("FINANCE"))
            {
                _Report.WindowName = "Witheld Tax 2307";
                _Report.ReportName = "rpt2307SPG.rpt";
                _Report.SelectionFormula = "{sp_GetWitholdingTax_2307;1.InvoiceNo} IN '" + InvoiceNo + "'";
                ParameterFields.Columns.Add("ParameterName", typeof(string));
                ParameterFields.Columns.Add("ParameterDetails", typeof(string));
                ParameterFields.Columns.Add("ParameterDataType", typeof(string));

                //foreach (string APVNo in APVList)
                //{
                //qry2307rpt _qry2307rpt = new qry2307rpt();
                //_qry2307rpt = _RepositoryUnit.TblInvoiceHdrRepository.Get2307RptByAPVNo(InvoiceNo);

                //DateTime date = _qry2307rpt.InvoiceDate; //b_RepositoryUnit.RefServerDateRepository.GetServerDate_Today();
                //var firstDayOfMonth = new DateTime(date.Year, date.Month, 1);
                //var lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddDays(-1);

                //ParameterFields.Rows.Add("StartDate", firstDayOfMonth.ToString("MM dd yyyy"), "string");
                //ParameterFields.Rows.Add("EndDate", lastDayOfMonth.ToString("MM dd yyyy"), "string"); 
                //ParameterFields.Rows.Add("PayeeTIN", _qry2307rpt.TIN, "string");
                //ParameterFields.Rows.Add("PayeeName", _qry2307rpt.Payee, "string");
                //ParameterFields.Rows.Add("PayeeAddress", _qry2307rpt.Address, "string");
                //ParameterFields.Rows.Add("PayeeZIP", _qry2307rpt.ZipCode, "string");
                ParameterFields.Rows.Add("CompanyTIN", _RefCompany.TIN, "string");
                ParameterFields.Rows.Add("CompanyName", _RefCompany.CompanyName, "string");
                ParameterFields.Rows.Add("CompanyAddress", _RefCompany.Address, "string");
                ParameterFields.Rows.Add("CompanyZIP", "", "string");
                ParameterFields.Rows.Add("CompanyType", _RefCompany.CompanyClass, "string");
                ParameterFields.Rows.Add("2307-1", _RefSignatories.VerifiedBy, "string");
                ParameterFields.Rows.Add("2307-2", _RefSignatories.RecommendedBy, "string");
                ParameterFields.Rows.Add("2307-3", _RefSignatories.ApprovedBy, "string");
                //ParameterFields.Rows.Add("ATC", _qry2307rpt.ATC, "string");
                //ParameterFields.Rows.Add("ATCDesc", _qry2307rpt.ATCDesc, "string");
                //ParameterFields.Rows.Add("Q1", _qry2307rpt.FirstMonth, "decimal"); // == 0.00m ? null : _qry2307rpt.FirstMonth, "decimal");
                //ParameterFields.Rows.Add("Q2", _qry2307rpt.SecondMonth, "decimal"); //== 0.00m ? null : _qry2307rpt.SecondMonth, "decimal");
                //ParameterFields.Rows.Add("Q3", _qry2307rpt.ThirdMonth, "decimal"); //== 0.00m ? null : _qry2307rpt.ThirdMonth, "decimal");
                //ParameterFields.Rows.Add("QTotal", _qry2307rpt.Total, "decimal");
                //ParameterFields.Rows.Add("Tax", _qry2307rpt.Tax, "decimal");// == 0.00m ? null : _qry2307rpt.Tax, "decimal");

                //}

                _Report.ParameterFields = ParameterFields;
                //_Report.SelectionFormula = null;
            }
            else
            { 

                _Report.WindowName = "Witheld Tax 2307";
                _Report.ReportName = "rptWitheldTax2307.rpt";
                _Report.SelectionFormula = "{sp_GetWitholdingTax_2307;1.InvoiceNo} IN '" + InvoiceNo + "'";
                ParameterFields.Columns.Add("ParameterName", typeof(string));
                ParameterFields.Columns.Add("ParameterDetails", typeof(string));
                ParameterFields.Columns.Add("ParameterDataType", typeof(string));

                ParameterFields.Rows.Add("CompanyAddress", _RefCompany.Address, "string");

                _Report.FormulaFields = null;
                _Report.ParameterFields = ParameterFields;
                //_Report.ParameterFields = null;
            }

            //""
            //{sp_GetWitholdingTax_2307;1.InvoiceNo} in ["", "1", "2"]
            //_Report.SelectionFormula = "{sp_GetWitholdingTax_2307 " + "'" + _qryInvoiceWitholdingTax.ClassID + "', '" +_qryInvoiceWitholdingTax.User +"';1.InvoiceNo} IN '" + InvoiceNo + "'";
            //ung stored proc mo parameter mo paisa isa lang. dpat multiple din.

            return _Report;
        }

        public bool AuthorizeTaxForm(List<string> _PrintedInvoiceList, string EmpID)
        {
            WitheldTaxRules _WitheldTaxRules = new WitheldTaxRules();
            WitheldTaxParams _WitheldTaxParams = new WitheldTaxParams();
            List<string> _IsPrintedForm2307List = new List<string>();

            string IsAuthorized = _RepositoryUnit.TblAuthorizeUserRepository.CheckAuthorizeUserByEmpID(EmpID);
            if (string.IsNullOrWhiteSpace(IsAuthorized) && string.IsNullOrEmpty(IsAuthorized))
            {
                foreach (string InvoiceNo in _PrintedInvoiceList)
                {
                    string IsPrinted = _RepositoryUnit.TblPrintedWitheldTaxRepository.CheckIfPrintedFormByInvoiceNo(InvoiceNo);
                    if (!string.IsNullOrEmpty(IsPrinted) && !string.IsNullOrWhiteSpace(IsPrinted))
                    {
                        _IsPrintedForm2307List.Add(IsPrinted);
                    }
                }
            }

            _WitheldTaxParams.IsAuthorized = IsAuthorized;
            _WitheldTaxParams.IsPrintedForm2307List = _IsPrintedForm2307List;
            _WitheldTaxParams.SelectedInvoiceList = _PrintedInvoiceList;

            return _WitheldTaxRules.CanPrint(_WitheldTaxParams);

        }

        public string GetInvoiceList(List<string> _PrintedInvoiceList, string EmpID)
        {
            //List<string> _IsPrintedForm2307List = new List<string>();
            //List<string> PrintedInvoiceList = new 
            string IsAuthorized = _RepositoryUnit.TblAuthorizeUserRepository.CheckAuthorizeUserByEmpID(EmpID);
            if (string.IsNullOrWhiteSpace(IsAuthorized) && string.IsNullOrEmpty(IsAuthorized))
            {
                foreach (string InvoiceNo in _PrintedInvoiceList.ToList())
                {
                    string IsPrinted = _RepositoryUnit.TblPrintedWitheldTaxRepository.CheckIfPrintedFormByInvoiceNo(InvoiceNo);
                    if (!string.IsNullOrEmpty(IsPrinted) && !string.IsNullOrWhiteSpace(IsPrinted))
                    {
                        _PrintedInvoiceList.Remove(InvoiceNo);
                        //_IsPrintedForm2307List.Add(IsPrinted);
                    }
                }
                return string.Join(",", _PrintedInvoiceList);
            }
            else
            {
                return string.Join(",", _PrintedInvoiceList);
            }
        }

        public void InsertPrintedInvoice(string SelectedInvoiceTax, string EmpCode)
        {
            List<string> InvoiceList = new List<string>();
            InvoiceList = SelectedInvoiceTax.Split(',').ToList();

            foreach (string item in InvoiceList)
            {
                TblPrintedWitheldTax _TblPrintedWitheldTax = new TblPrintedWitheldTax();
                _TblPrintedWitheldTax.InvoiceNo = item;
                _TblPrintedWitheldTax.PrintUser = EmpCode;
                _TblPrintedWitheldTax.PrintDate = DateTime.Now;
                _RepositoryUnit.TblPrintedWitheldTaxRepository.InsertPrintedInvoice(_TblPrintedWitheldTax);
            }
        }

        public List<string> GetUsersList(string CompanyCode)
        {
            return _RepositoryUnit.TblInvoiceHdrRepository.GetReportUsers(CompanyCode);
        }

    }
}
