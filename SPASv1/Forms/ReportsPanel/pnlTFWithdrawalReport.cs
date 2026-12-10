using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetroPanelSlide.Panels;
using SPASv1.Presentation.Interfaces;
using SPASv1.Presentation.Presenters;
using SPASv1.Utilities;
using SPASv1.Forms.AR;
using SPASv1.Forms.ActionFrm;
using System.Configuration;
using SPASv1.Domain.Models;

namespace SPASv1.Forms.ReportsPanel
{
    public partial class pnlTFWithdrawalReport : pnlSlider, IpnlTFWithdrawalRpt
    {
        private Utility _utility;
        private pnlTFWithdrawalRptPresenter _presenter;
        private DateTime _StartDate;
        private DateTime _EndDate;
        private frmLoading _Loading;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private int _LoadingValue;
        private String _task;
        private bool _isSuccess;
        private Form _owner;
        private DataTable _DtTFDetails;
        private Decimal _TotalSaved;

        public pnlTFWithdrawalReport(Form owner) : base(owner)
        {
            InitializeComponent();
            _owner = owner;
            _owner.Text = this.Tag.ToString();
            _utility = new Utility();
            _presenter = new pnlTFWithdrawalRptPresenter(this);

            cal_TFCalendar.LostFocus += cal_TFCalendar_LostFocus;
            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;

            dgv_TFCSPDtl.AutoGenerateColumns = false;
            dgv_TFROPDtl.AutoGenerateColumns = false;
            dgv_TFCSVDtl.AutoGenerateColumns = false;
            dgv_TFCABDtl.AutoGenerateColumns = false;
            dgv_TFUSBDtl.AutoGenerateColumns = false;
        }

        #region Interface

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(e.Message))
            {
                switch (e.Success)
                {
                    case true: _MsgBox.NotifyInterface("TF REPORT", e.Message, frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        break;

                    case false: _MsgBox.NotifyInterface("TF REPORT | ERROR", e.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                        break;
                }
            }

            _isSuccess = e.Success;
        }

        public string LoadingMessage
        {
            set { backgroundWorker1.ReportProgress(_LoadingValue, value); }
        }

        public int LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        public Domain.Models.TblUser tblUser
        {
            get { return GlobalVar.TblUser; }
        }

        public DateTime StartDate
        {
            get { return _StartDate; }
        }

        public DateTime EndDate
        {
            get { return _EndDate; }
        }

        public IList<Domain.Models.RefPaymentRequestType> ListRefPaymentRequestType
        {
            set
            {
                cmb_APVRptClassID.DataSource = value;
                cmb_APVRptClassID.DisplayMember = "RequestDesc";
                cmb_APVRptClassID.ValueMember = "RequestType";
                cmb_APVRptClassID.SelectedIndex = -1;
            }
        }

        public string ReportPath
        {
            get { return ConfigurationManager.AppSettings.Get("TF_Path"); }
        }

        public DataTable DtTFDetails
        {
            get { return _DtTFDetails; }

            set { _DtTFDetails = value; }
        }

        public Decimal TotalSaved
        {
            set { _TotalSaved = value; }
        }

        #endregion

        #region Function

        private void DefaultDisplay()
        {
            pnl_TFDetails.Visible = false;
            pnl_TFSummary.Visible = false;
            
            txt_TFStartDate.Text = DateTime.Now.ToString("MM/dd/yyyy");
            txt_TFEndDate.Text = DateTime.Now.ToString("MM/dd/yyyy");
        }

        private void UseBackgroundWorker()
        {
            _Loading = new frmLoading(this);
            _Loading.Show();

            backgroundWorker1.RunWorkerAsync();
        }

        private void DataGridViewTotal(String _TagSender)
        {
            switch (_TagSender.ToUpper())
            {
                case "CSP": lbl_TFTotalRows.Text = "Total Rows : " + dgv_TFCSPDtl.RowCount.ToString("N0");
                            lbl_TFTotalAmount.Text = "Total Amount : " + dgv_TFCSPDtl.Rows.Cast<DataGridViewRow>().Sum(a => Convert.ToDecimal(a.Cells["CSP_Amount"].Value.ToString())).ToString("N2");
                            break;

                case "CSV": lbl_TFTotalRows.Text = "Total Rows : " + dgv_TFCSVDtl.RowCount.ToString("N0");
                            lbl_TFTotalAmount.Text = "Total Amount : " + dgv_TFCSVDtl.Rows.Cast<DataGridViewRow>().Sum(a => Convert.ToDecimal(a.Cells["CSV_Amount"].Value.ToString())).ToString("N2");
                            break;

                case "ROP": lbl_TFTotalRows.Text = "Total Rows : " + dgv_TFROPDtl.RowCount.ToString("N0");
                            lbl_TFTotalAmount.Text = "Total Amount : " + dgv_TFROPDtl.Rows.Cast<DataGridViewRow>().Sum(a => Convert.ToDecimal(a.Cells["ROP_Amount"].Value.ToString())).ToString("N2");
                            break;

                case "CAB": lbl_TFTotalRows.Text = "Total Rows : " + dgv_TFCABDtl.RowCount.ToString("N0");
                            lbl_TFTotalAmount.Text = "Total Amount : " + dgv_TFCABDtl.Rows.Cast<DataGridViewRow>().Sum(a => Convert.ToDecimal(a.Cells["CAB_Net"].Value.ToString())).ToString("N2");
                            break;

                case "USB": lbl_TFTotalRows.Text = "Total Rows : " + dgv_TFUSBDtl.RowCount.ToString("N0");
                            lbl_TFTotalAmount.Text = "Total Amount : " + dgv_TFUSBDtl.Rows.Cast<DataGridViewRow>().Sum(a => Convert.ToDecimal(a.Cells["USB_Amount"].Value.ToString())).ToString("N2");
                            break; 
            }
        }

        #endregion

        #region Rules

        private Boolean CanGenerateExcel()
        {
            if (cmb_APVRptClassID.SelectedItem == null || String.IsNullOrWhiteSpace(cmb_APVRptClassID.Text))
            {
                _presenter.NotifyInterface("Please select Payment Request Type!", false);
                return false;
            }
            else if (_DtTFDetails.Rows.Count <= 0)
            {
                _presenter.NotifyInterface("Nothing to export.", false);
                return false;
            }

            return true;
        }

        #endregion

        #region Events

        private void pnlAPVSummaryReport_Load(object sender, EventArgs e)
        {
            this.DefaultDisplay();
            _presenter.LoadPaymentRequestType();
        }

        private void module_btnBack_Click(object sender, EventArgs e)
        {
            this.swipe(false);
        }

        private void btn_TFOptExport_Click(object sender, EventArgs e)
        {
            if (this.CanGenerateExcel())
            {
                _StartDate = String.IsNullOrWhiteSpace(txt_TFStartDate.Text) ? new DateTime(1900, 01, 01) : Convert.ToDateTime(txt_TFStartDate.Text);
                _EndDate = String.IsNullOrWhiteSpace(txt_TFEndDate.Text) ? new DateTime(1900, 01, 01) : Convert.ToDateTime(txt_TFEndDate.Text);
                _task = cmb_APVRptClassID.Text.ToUpper();

                this.UseBackgroundWorker();
            }
        }

        private void btn_TFOptView_Click(object sender, EventArgs e)
        {
            _StartDate = String.IsNullOrWhiteSpace(txt_TFStartDate.Text) ? new DateTime(1900, 01, 01) : Convert.ToDateTime(txt_TFStartDate.Text);
            _EndDate = String.IsNullOrWhiteSpace(txt_TFEndDate.Text) ? new DateTime(1900, 01, 01) : Convert.ToDateTime(txt_TFEndDate.Text);
            _task = "VIEW " + cmb_APVRptClassID.Text.ToUpper();
            pnl_TFDetails.Visible = true;
            pnl_TFSummary.Visible = true;

            dgv_TFCSPDtl.Visible = _task.ToUpper() == "VIEW CSP" ? true : false;
            dgv_TFCSVDtl.Visible = _task.ToUpper() == "VIEW CSV" ? true : _task.ToUpper() == "VIEW CSV2" ? true : false;
            dgv_TFROPDtl.Visible = _task.ToUpper() == "VIEW ROP" ? true : false;
            dgv_TFCABDtl.Visible = _task.ToUpper() == "VIEW CAB/ECAB/ADB" ? true : false;
            dgv_TFUSBDtl.Visible = _task.ToUpper() == "VIEW USB" ? true : false;

            this.UseBackgroundWorker();
        }

        private void txt_TFStartDate_ButtonClick(object sender, EventArgs e)
        {
            Point ptLowerLeft = new Point(0, txt_TFStartDate.Height);
            ptLowerLeft = txt_TFStartDate.PointToScreen(ptLowerLeft);
            cal_TFCalendar.Location = new Point((ptLowerLeft.X), (ptLowerLeft.Y - (module_Header.Height + module_TabSelector.Height + txt_TFStartDate.Height)));
            cal_TFCalendar.Tag = txt_TFStartDate.Tag.ToString();
            cal_TFCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_TFStartDate.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_TFStartDate.Text);
            cal_TFCalendar.Visible = true;
            this.ActiveControl = cal_TFCalendar;
        }

        private void txt_TFEndDate_ButtonClick(object sender, EventArgs e)
        {
            Point ptLowerLeft = new Point(0, txt_TFEndDate.Height);
            ptLowerLeft = txt_TFEndDate.PointToScreen(ptLowerLeft);
            cal_TFCalendar.Location = new Point((ptLowerLeft.X), (ptLowerLeft.Y - (module_Header.Height + module_TabSelector.Height + txt_TFEndDate.Height)));
            cal_TFCalendar.Tag = txt_TFEndDate.Tag.ToString();
            cal_TFCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_TFEndDate.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_TFEndDate.Text);
            cal_TFCalendar.Visible = true;
            this.ActiveControl = cal_TFCalendar;
        }

        private void cal_TFCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            switch (cal_TFCalendar.Tag.ToString().ToUpper())
            {
                case "START": txt_TFStartDate.Text = cal_TFCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "END": txt_TFEndDate.Text = cal_TFCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;
            }

            cal_TFCalendar.Visible = false;
        }

        private void cal_TFCalendar_LostFocus(object sender, EventArgs e)
        {
            cal_TFCalendar.Visible = false;
        }

        private void dgv_TFROPDtl_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            _utility.DgvChangeSortColor(sender, e);
        }

        private void dataGridView_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            this.DataGridViewTotal(((Control)sender).Tag.ToString());
        }

        private void dataGridView_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            this.DataGridViewTotal(((Control)sender).Tag.ToString());
        }

        #endregion

        #region BackgroundWorker

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_task.ToUpper())
            {
                case "VIEW CSP": _presenter.ViewCSPTFReport(); break;

                case "CSP": _presenter.GenerateCSPSummaryExcel(); break;

                case "VIEW ROP": _presenter.ViewROPTFReport(); break;

                case "ROP": _presenter.GenerateROPSummaryExcel(); break;

                case "VIEW CSV": _presenter.ViewCSVReport(); break;

                case "CSV": _presenter.GenerateCSVExcel(); break;

                case "VIEW CAB/ECAB/ADB": _presenter.ViewCABeCABReport(); break;

                case "CAB/ECAB/ADB": _presenter.GenerateCABeCABExcel(); break;

                case "VIEW USB": _presenter.ViewUSBReport(); break;

                case "USB": _presenter.GenerateUSBExcel(); break;

                case "VIEW CSV2": _presenter.ViewCSVSPFCReport(); break;

                case "CSV2": _presenter.GenerateCSVSPFCExcel(); break;
            }
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (_isSuccess)
            {
                switch (_task.ToUpper())
                {
                    case "VIEW CSP": dgv_TFCSPDtl.DataSource = _DtTFDetails;
                                     lbl_TotalSavedCount.Text = _TotalSaved.ToString("N2");
                                     break; 

                    case "VIEW ROP": dgv_TFROPDtl.DataSource = _DtTFDetails;
                                     lbl_TotalSavedCount.Text = _TotalSaved.ToString("N2");
                                     break;

                    case "VIEW CSV2":
                    case "VIEW CSV": dgv_TFCSVDtl.DataSource = _DtTFDetails; 
                                     lbl_TotalSavedCount.Text = _TotalSaved.ToString("N2");
                                     break;

                    case "VIEW CAB/ECAB/ADB": dgv_TFCABDtl.DataSource = _DtTFDetails;
                                              lbl_TotalSavedCount.Text = _TotalSaved.ToString("N2");
                                              break;


                    case "VIEW USB": dgv_TFUSBDtl.DataSource = _DtTFDetails;
                                     lbl_TotalSavedCount.Text = _TotalSaved.ToString("N2");
                                     break;
                }
            }
        }

        #endregion
    }
}
