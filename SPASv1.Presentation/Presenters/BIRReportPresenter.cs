using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Presentation.Interfaces;
using SPASv1.Service.Contracts;
using SPASv1.Presentation.Presenter;
using System.Data;
using SPASv1.Domain.Views;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;

namespace SPASv1.Presentation.Presenters
{
    public class BIRReportPresenter
    {
        IBIRReportView _IBIRReportView;
        private ServiceUnit _ServiceUnit;
        
        private Excel.Application xlApp;
        private Excel.Workbook xlWorkBook;
        private Excel.Worksheet xlWorkSheet;

        public BIRReportPresenter(IBIRReportView IBIRReportView)
        {
            this._IBIRReportView = IBIRReportView;
            _ServiceUnit = new ServiceUnit();
            Change += IBIRReportView.GetMessage;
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

        public void SearchInputTaxReport()
        {
            _IBIRReportView.qryBIR_InputTaxReport_List = _ServiceUnit.BIRReportService.SearchInputTaxReport(_IBIRReportView.qryBIRReportCriteria);
            _IBIRReportView.LoadingMessage = "Fetching Data";
            _IBIRReportView.LoadingValue = 50;

            IList<qryBIR_InputTaxReport> qryBIR_InputTaxReport_List = new List<qryBIR_InputTaxReport>();

            for (int i = 0; i < _IBIRReportView.qryBIR_InputTaxReport_List.Count; i++)
            {
                int _CurrentRow = i + 1;
                _IBIRReportView.LoadingMessage = "Fetching Row Data " + _CurrentRow.ToString("N0") + " out of " + _IBIRReportView.qryBIR_InputTaxReport_List.Count.ToString("N0") + " - " + (i * 100) / _IBIRReportView.qryBIR_InputTaxReport_List.Count + " %";
                qryBIR_InputTaxReport_List.Add(_ServiceUnit.BIRReportService.GetInputTaxDetails(_IBIRReportView.qryBIR_InputTaxReport_List[i]));
            }

            _IBIRReportView.qryBIR_InputTaxReport_List = qryBIR_InputTaxReport_List;
        }

        public void PrintInputTaxReport_Excel()
        {
            try
            {
                _IBIRReportView.LoadingValue = 0;
                _IBIRReportView.LoadingMessage = "Generating Excel ...";

                object misValue = System.Reflection.Missing.Value;

                xlApp = new Microsoft.Office.Interop.Excel.Application();
                xlWorkBook = xlApp.Workbooks.Add(misValue);
                xlWorkSheet = (Excel.Worksheet)xlWorkBook.Worksheets.get_Item(1);
                xlWorkSheet.Name = _IBIRReportView.qryBIRReportCriteria.StartDate.ToString("MMM dd - ") + _IBIRReportView.qryBIRReportCriteria.EndDate.ToString("MMM dd yyyy"); ;
                xlApp.DisplayAlerts = false; 

                xlWorkSheet.Cells[1, 1] = "Payment Number";
                xlWorkSheet.Cells[1, 2] = "Purpose";
                xlWorkSheet.Cells[1, 3] = "OP Date";
                xlWorkSheet.Cells[1, 4] = "NAMESTR";
                xlWorkSheet.Cells[1, 5] = "TIN";
                xlWorkSheet.Cells[1, 6] = "ADDR";
                xlWorkSheet.Cells[1, 7] = "Total Amount";
                xlWorkSheet.Cells[1, 8] = "Input";
                //xlWorkSheet.Cells[1, 9] = "Rent";
                xlWorkSheet.Cells[1, 9] = "AP";
                xlWorkSheet.Cells[1, 10] = "WTAX";
                xlWorkSheet.Cells[1, 11] = "OPNO";
                xlWorkSheet.Cells[1, 12] = "TRANSREF";
                xlWorkSheet.Cells[1, 13] = "CVNAME";

                for (int _row = 0; _row < _IBIRReportView.qryBIR_InputTaxReport_List.Count; _row++)
                {
                    xlWorkSheet.Cells[_row + 2, 1] = "'" + _IBIRReportView.qryBIR_InputTaxReport_List[_row].PaymentNumber;
                    xlWorkSheet.Cells[_row + 2, 2] = _IBIRReportView.qryBIR_InputTaxReport_List[_row].Purpose;
                    xlWorkSheet.Cells[_row + 2, 3] = _IBIRReportView.qryBIR_InputTaxReport_List[_row].OPDATE;
                    xlWorkSheet.Cells[_row + 2, 4] = "'" + _IBIRReportView.qryBIR_InputTaxReport_List[_row].NAMESTR;
                    xlWorkSheet.Cells[_row + 2, 5] = _IBIRReportView.qryBIR_InputTaxReport_List[_row].TIN;
                    xlWorkSheet.Cells[_row + 2, 6] = _IBIRReportView.qryBIR_InputTaxReport_List[_row].ADDR;
                    xlWorkSheet.Cells[_row + 2, 7] = _IBIRReportView.qryBIR_InputTaxReport_List[_row].TOTALAMT.ToString("N2");
                    xlWorkSheet.Cells[_row + 2, 8] = _IBIRReportView.qryBIR_InputTaxReport_List[_row].INPUT.ToString("N2");
                    //xlWorkSheet.Cells[_row + 2, 9] = _IBIRReportView.qryBIR_InputTaxReport_List[_row].RENT.ToString("N2");
                    xlWorkSheet.Cells[_row + 2, 9] = _IBIRReportView.qryBIR_InputTaxReport_List[_row].AP.ToString("N2");
                    xlWorkSheet.Cells[_row + 2, 10] = _IBIRReportView.qryBIR_InputTaxReport_List[_row].WTAX.ToString("N2");
                    xlWorkSheet.Cells[_row + 2, 11] = "'" + _IBIRReportView.qryBIR_InputTaxReport_List[_row].OPNO;
                    xlWorkSheet.Cells[_row + 2, 12] = _IBIRReportView.qryBIR_InputTaxReport_List[_row].TRANSREF;
                    xlWorkSheet.Cells[_row + 2, 13] = _IBIRReportView.qryBIR_InputTaxReport_List[_row].CVNAME;
                    //_IBIRReportView.LoadingValue = ((_row * 100) / _IBIRReportView.qryBIR_InputTaxReport_List.Count);
                    _IBIRReportView.LoadingMessage = "Loading For Printing " + (_row * 100) / _IBIRReportView.qryBIR_InputTaxReport_List.Count + " %";
                }

                //xlWorkSheet.Cells[1, 1].Font.Bold = true;

                xlWorkSheet.Columns.AutoFit();
                xlApp.Visible = true;

                _IBIRReportView.LoadingValue = 100;
                _IBIRReportView.LoadingMessage = "Loading For Printing " + _IBIRReportView.LoadingValue.ToString() + " %";

                this.NotifyInterface("Report Successfully Generated!", true);
            }
            catch (Exception ex)
            {
                _IBIRReportView.LoadingValue = 100;
                _IBIRReportView.LoadingMessage = "Error";

                this.NotifyInterface(ex.Message, false);
            }
            finally
            {
                Marshal.ReleaseComObject(xlWorkSheet);
                Marshal.ReleaseComObject(xlWorkBook);
                Marshal.ReleaseComObject(xlApp);
            }
        }
    }
}
