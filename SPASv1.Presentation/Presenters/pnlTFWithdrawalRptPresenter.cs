using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Interfaces;
using SPASv1.Presentation.Presenter;
using SPASv1.Domain.Models;
using System.Data;
using ClosedXML.Excel;
using System.Diagnostics;
using System.IO;

namespace SPASv1.Presentation.Presenters
{
    public class pnlTFWithdrawalRptPresenter : Notification
    {
        private ServiceUnit _service;
        private IpnlTFWithdrawalRpt _view;
        private DataTable _dtSummary;
        private XLWorkbook wb;
        private String _path;
        private String _FileName;

        public pnlTFWithdrawalRptPresenter(IpnlTFWithdrawalRpt view)
        {
            _view = view;
            _service = new ServiceUnit();
            Change += _view.GetMessage;
        }

        public void LoadPaymentRequestType()
        {
            try
            {
                _view.ListRefPaymentRequestType = new List<RefPaymentRequestType>();
                _view.ListRefPaymentRequestType = _service.APVSummaryReportService.getPaymentRequestType();
            }
            catch(Exception ex)
            {
                this.NotifyInterface(ex.Message, false);
            }
        }

        public void ViewROPTFReport()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Retrieving Data ...";

                _view.TotalSaved = _service.APVSummaryReportService.getTotalSaved("ROP", _view.StartDate, _view.EndDate);

                _view.DtTFDetails = new DataTable();
                _view.DtTFDetails = _service.APVSummaryReportService.getROPDetails(_view.StartDate, _view.EndDate, _view.tblUser.EmpCode);

                //_view.ListROPSource = _service.APVSummaryReportService.getROPTFReport(_view.StartDate, _view.EndDate, _view.tblUser.EmpCode);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Retrieving Data ...";

                this.NotifyInterface("", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void GenerateROPSummaryExcel()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Retrieving Data ...";

                _dtSummary = new DataTable();
                _dtSummary = _service.APVSummaryReportService.getROPDetails(_view.StartDate, _view.EndDate, _view.tblUser.EmpCode);

                _view.LoadingValue = 25;
                _view.LoadingMessage = "Generating ROP Excel ...";

                _path = Path.Combine(_view.ReportPath, @"ROP\");
                _FileName = _path + "ROP_" + DateTime.Now.ToString("MMddyy_hhmmtt") + ".xlsx";

                if (!Directory.Exists(_path))
                {
                    Directory.CreateDirectory(_path);
                }

                wb = new XLWorkbook(XLEventTracking.Disabled);
                var ws = wb.Worksheets.Add("ROP Summary");

                ws.Cell("A1").Value = "SUMMARY OF SCHEDULED RELEASE OF RETURN OF PREMIUM";
                ws.Cell("A2").Value = "Period Covered : " + _view.StartDate.ToString("MM/dd/yyyy") + " - " + _view.EndDate.ToString("MM/dd/yyyy");

                ws.Range("A1:J1").Row(1).Merge();
                ws.Range("A2:J2").Row(1).Merge();

                _view.LoadingValue = 30;
                _view.LoadingMessage = "Generating ROP Excel 30 %";

                //ws.Cell(4, 1).InsertData(_dtCSPSummary);
                ws.Cell(4, 1).InsertTable(_dtSummary);
                //ws.Cell(4, 1).InsertTable(_view.DtTFDetails);

                _view.LoadingValue = 75;
                _view.LoadingMessage = "Generating ROP Excel 75 %";

                var wsRange = ws.Range("E4", "E" + (_dtSummary.Rows.Count + 4).ToString());
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00)";

                wsRange = ws.Range("G4", "G" + (_dtSummary.Rows.Count + 4).ToString());
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00)";

                ws.Columns(1, _dtSummary.Columns.Count).AdjustToContents();

                _view.LoadingValue = 85;
                _view.LoadingMessage = "Generating ROP Excel 85 %";

                wb.SaveAs(_FileName);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Generating ROP Excel 100 %";

                this.NotifyInterface("Successfully saved!", true);

                Process.Start(_FileName);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                wb.Dispose();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }


        public void ViewCSPTFReport()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Retrieving Data ...";

                _view.TotalSaved = _service.APVSummaryReportService.getTotalSaved("CSP", _view.StartDate, _view.EndDate);

                _view.DtTFDetails = new DataTable();
                _view.DtTFDetails = _service.APVSummaryReportService.getCSPDetails(_view.StartDate, _view.EndDate, _view.tblUser.EmpCode);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Retrieving Data ...";

                this.NotifyInterface("", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void GenerateCSPSummaryExcel()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Retrieving Data ...";

                //_dtSummary = new DataTable();
                //_dtSummary = _service.APVSummaryReportService.getCSPDetails(_view.StartDate, _view.EndDate, _view.tblUser.EmpCode);

                _view.LoadingValue = 25;
                _view.LoadingMessage = "Generating CSP Excel ...";

                _path = Path.Combine(_view.ReportPath, @"CSP\");
                _FileName = _path + "CSP_" + DateTime.Now.ToString("MMddyy_hhmmtt") + ".xlsx";

                if (!Directory.Exists(_path))
                {
                    Directory.CreateDirectory(_path);
                }

                wb = new XLWorkbook(XLEventTracking.Disabled);
                var ws = wb.Worksheets.Add("CSP Summary");

                ws.Cell("A1").Value = "SUMMARY OF MEMORIAL SERVICE BILLING STATEMENT";
                ws.Cell("A2").Value = "Period Covered : " + _view.StartDate.ToString("MM/dd/yyyy") + " - " + _view.EndDate.ToString("MM/dd/yyyy");

                ws.Range("A1:L1").Row(1).Merge();
                ws.Range("A2:L2").Row(1).Merge();

                _view.LoadingValue = 30;
                _view.LoadingMessage = "Generating CSP Excel 30 %";

                //ws.Cell(4, 1).InsertData(_dtCSPSummary);
                //ws.Cell(4, 1).InsertTable(_dtSummary);
                ws.Cell(4, 1).InsertTable(_view.DtTFDetails);

                _view.LoadingValue = 75;
                _view.LoadingMessage = "Generating CSP Excel 75 %";

                var wsRange = ws.Range("K4", "L" + (_view.DtTFDetails.Rows.Count + 4).ToString());
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00)";

                ws.Columns(1, _view.DtTFDetails.Columns.Count).AdjustToContents();

                _view.LoadingValue = 85;
                _view.LoadingMessage = "Generating CSP Excel 85 %";

                wb.SaveAs(_FileName);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Generating CSP Excel 100 %";

                this.NotifyInterface("Successfully saved!", true);

                Process.Start(_FileName);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                wb.Dispose();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }

        public void ViewCSVSPFCReport()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Retrieving Data ...";

                _view.TotalSaved = _service.APVSummaryReportService.getTotalSaved("CSV2", _view.StartDate, _view.EndDate);

                _view.DtTFDetails = new DataTable();
                _view.DtTFDetails = _service.APVSummaryReportService.getCSVSPFCDetails(_view.StartDate, _view.EndDate, _view.tblUser.EmpCode);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Retrieving Data ...";

                this.NotifyInterface("", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void GenerateCSVSPFCExcel()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Retrieving Data ...";

                _view.LoadingValue = 25;
                _view.LoadingMessage = "Generating CSV SPFC Excel ...";

                _path = Path.Combine(_view.ReportPath, @"CSV_SPFC\");
                _FileName = _path + "CSV_SPFC_" + DateTime.Now.ToString("MMddyy_hhmmtt") + ".xlsx";

                if (!Directory.Exists(_path))
                {
                    Directory.CreateDirectory(_path);
                }

                wb = new XLWorkbook(XLEventTracking.Disabled);
                var ws = wb.Worksheets.Add("CSV SPFC Summary");

                ws.Cell("A1").Value = "SUMMARY APPLICATION FOR CASH SURRENDER/TERMINATION VALUE";
                ws.Cell("A2").Value = "Period Covered : " + _view.StartDate.ToString("MM/dd/yyyy") + " - " + _view.EndDate.ToString("MM/dd/yyyy");

                ws.Range("A1:L1").Row(1).Merge();
                ws.Range("A2:L2").Row(1).Merge();

                _view.LoadingValue = 30;
                _view.LoadingMessage = "Generating CSV SPFC Excel 30 %";

                ws.Cell(4, 1).InsertTable(_view.DtTFDetails);

                _view.LoadingValue = 75;
                _view.LoadingMessage = "Generating CSV SPFC Excel 75 %";

                var wsRange = ws.Range("F4", "F" + (_view.DtTFDetails.Rows.Count + 4).ToString());
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00)";

                wsRange = ws.Range("H4", "H" + (_view.DtTFDetails.Rows.Count + 4).ToString());
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00)";

                wsRange = ws.Range("K4", "K" + (_view.DtTFDetails.Rows.Count + 4).ToString());
                wsRange.Style.NumberFormat.Format = "#,###,###;(#,###,###);0";

                ws.Columns(1, _view.DtTFDetails.Columns.Count).AdjustToContents();

                _view.LoadingValue = 85;
                _view.LoadingMessage = "Generating CSV SPFC Excel 85 %";

                wb.SaveAs(_FileName);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Generating CSV SPFC Excel 100 %";

                this.NotifyInterface("Successfully saved!", true);

                Process.Start(_FileName);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                wb.Dispose();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }

        public void ViewCSVReport()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Retrieving Data ...";

                _view.TotalSaved = _service.APVSummaryReportService.getTotalSaved("CSV", _view.StartDate, _view.EndDate);

                _view.DtTFDetails = new DataTable();
                _view.DtTFDetails = _service.APVSummaryReportService.getCSVDetails(_view.StartDate, _view.EndDate, _view.tblUser.EmpCode);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Retrieving Data ...";

                this.NotifyInterface("", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void GenerateCSVExcel()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Retrieving Data ...";

                _view.LoadingValue = 25;
                _view.LoadingMessage = "Generating CSV Excel ...";

                _path = Path.Combine(_view.ReportPath, @"CSV\");
                _FileName = _path + "CSV_" + DateTime.Now.ToString("MMddyy_hhmmtt") + ".xlsx";

                if (!Directory.Exists(_path))
                {
                    Directory.CreateDirectory(_path);
                }

                wb = new XLWorkbook(XLEventTracking.Disabled);
                var ws = wb.Worksheets.Add("CSV Summary");

                ws.Cell("A1").Value = "SUMMARY APPLICATION FOR CASH SURRENDER/TERMINATION VALUE";
                ws.Cell("A2").Value = "Period Covered : " + _view.StartDate.ToString("MM/dd/yyyy") + " - " + _view.EndDate.ToString("MM/dd/yyyy");

                ws.Range("A1:L1").Row(1).Merge();
                ws.Range("A2:L2").Row(1).Merge();

                _view.LoadingValue = 30;
                _view.LoadingMessage = "Generating CSV Excel 30 %";

                ws.Cell(4, 1).InsertTable(_view.DtTFDetails);

                _view.LoadingValue = 75;
                _view.LoadingMessage = "Generating CSV Excel 75 %";

                var wsRange = ws.Range("F4", "F" + (_view.DtTFDetails.Rows.Count + 4).ToString());
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00)";

                wsRange = ws.Range("H4", "H" + (_view.DtTFDetails.Rows.Count + 4).ToString());
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00)";

                wsRange = ws.Range("K4", "K" + (_view.DtTFDetails.Rows.Count + 4).ToString());
                wsRange.Style.NumberFormat.Format = "#,###,###;(#,###,###);0";

                ws.Columns(1, _view.DtTFDetails.Columns.Count).AdjustToContents();

                _view.LoadingValue = 85;
                _view.LoadingMessage = "Generating CSV Excel 85 %";

                wb.SaveAs(_FileName);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Generating CSV Excel 100 %";

                this.NotifyInterface("Successfully saved!", true);

                Process.Start(_FileName);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                wb.Dispose();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }


        public void ViewCABeCABReport()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Retrieving Data ...";

                _view.TotalSaved = _service.APVSummaryReportService.getTotalSaved("CAB/ECAB/ADB", _view.StartDate, _view.EndDate);

                _view.DtTFDetails = new DataTable();
                _view.DtTFDetails = _service.APVSummaryReportService.getCABDetails(_view.StartDate, _view.EndDate, _view.tblUser.EmpCode);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Retrieving Data ...";

                this.NotifyInterface("", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void GenerateCABeCABExcel()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Retrieving Data ...";

                _view.LoadingValue = 25;
                _view.LoadingMessage = "Generating CAB/ECAB/ADB Excel ...";

                _path = Path.Combine(_view.ReportPath, @"CAB_ECAB_ADB\");
                _FileName = _path + "CAB_ECAB_ADB_" + DateTime.Now.ToString("MMddyy_hhmmtt") + ".xlsx";

                if (!Directory.Exists(_path))
                {
                    Directory.CreateDirectory(_path);
                }

                wb = new XLWorkbook(XLEventTracking.Disabled);
                var ws = wb.Worksheets.Add("CAB ECAB ADB");

                //ws.Cell("A1").Value = "SUMMARY APPLICATION FOR CASH SURRENDER/TERMINATION VALUE";
                //ws.Cell("A2").Value = "Period Covered : " + _view.StartDate.ToString("MM/dd/yyyy") + " - " + _view.EndDate.ToString("MM/dd/yyyy");

                //ws.Range("A1:L1").Row(1).Merge();
                //ws.Range("A2:L2").Row(1).Merge();

                _view.LoadingValue = 30;
                _view.LoadingMessage = "Generating CAB/ECAB/ADB Excel 30 %";

                ws.Cell(1, 1).InsertTable(_view.DtTFDetails);

                _view.LoadingValue = 75;
                _view.LoadingMessage = "Generating CAB/ECAB/ADB Excel 75 %";

                var wsRange = ws.Range("C1", "E" + (_view.DtTFDetails.Rows.Count + 1).ToString());
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00)";

                wsRange = ws.Range("J1", "J" + (_view.DtTFDetails.Rows.Count + 1).ToString());
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00);-";

                //wsRange = ws.Range("K4", "K" + (_view.DtTFDetails.Rows.Count + 4).ToString());
                //wsRange.Style.NumberFormat.Format = "#,###,###;(#,###,###);0";

                ws.Columns(1, _view.DtTFDetails.Columns.Count).AdjustToContents();

                _view.LoadingValue = 85;
                _view.LoadingMessage = "Generating CAB/ECAB/ADB Excel 85 %";

                wb.SaveAs(_FileName);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Generating CAB/ECAB/ADB Excel 100 %";

                this.NotifyInterface("Successfully saved!", true);

                Process.Start(_FileName);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                wb.Dispose();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }

        public void ViewUSBReport()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Retrieving Data ...";

                _view.TotalSaved = _service.APVSummaryReportService.getTotalSaved("USB", _view.StartDate, _view.EndDate);

                _view.DtTFDetails = new DataTable();
                _view.DtTFDetails = _service.APVSummaryReportService.getUSBDetails(_view.StartDate, _view.EndDate, _view.tblUser.EmpCode);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Retrieving Data ...";

                this.NotifyInterface("", true);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
        }

        public void GenerateUSBExcel()
        {
            try
            {
                _view.LoadingValue = 0;
                _view.LoadingMessage = "Retrieving Data ...";

                _view.LoadingValue = 25;
                _view.LoadingMessage = "Generating USB Excel ...";

                _path = Path.Combine(_view.ReportPath, @"USB\");
                _FileName = _path + "USB_" + DateTime.Now.ToString("MMddyy_hhmmtt") + ".xlsx";

                if (!Directory.Exists(_path))
                {
                    Directory.CreateDirectory(_path);
                }

                wb = new XLWorkbook(XLEventTracking.Disabled);
                var ws = wb.Worksheets.Add("USB");

                //ws.Cell("A1").Value = "SUMMARY APPLICATION FOR CASH SURRENDER/TERMINATION VALUE";
                //ws.Cell("A2").Value = "Period Covered : " + _view.StartDate.ToString("MM/dd/yyyy") + " - " + _view.EndDate.ToString("MM/dd/yyyy");

                //ws.Range("A1:L1").Row(1).Merge();
                //ws.Range("A2:L2").Row(1).Merge();

                _view.LoadingValue = 30;
                _view.LoadingMessage = "Generating USB Excel 30 %";

                ws.Cell(1, 1).InsertTable(_view.DtTFDetails);

                _view.LoadingValue = 75;
                _view.LoadingMessage = "Generating USB Excel 75 %";

                var wsRange = ws.Range("C1", "E" + (_view.DtTFDetails.Rows.Count + 1).ToString());
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00);-";

                wsRange = ws.Range("I1", "I" + (_view.DtTFDetails.Rows.Count + 1).ToString());
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00);-";

                wsRange = ws.Range("K1", "K" + (_view.DtTFDetails.Rows.Count + 1).ToString());
                wsRange.Style.NumberFormat.Format = "#,###,###.00;(#,###,###.00);-";

                ws.Columns(1, _view.DtTFDetails.Columns.Count).AdjustToContents();

                _view.LoadingValue = 85;
                _view.LoadingMessage = "Generating USB Excel 85 %";

                wb.SaveAs(_FileName);

                _view.LoadingValue = 100;
                _view.LoadingMessage = "Generating USB Excel 100 %";

                this.NotifyInterface("Successfully saved!", true);

                Process.Start(_FileName);
            }
            catch (Exception ex)
            {
                _view.LoadingValue = 100;
                _view.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                wb.Dispose();
                GC.Collect();
                GC.WaitForPendingFinalizers();
                GC.Collect();
            }
        }
    }
}
