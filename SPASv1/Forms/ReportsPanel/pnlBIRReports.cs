using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetroPanelSlide.Panels;
using SPASv1.Utilities;
using SPASv1.Presentation.Interfaces;
using SPASv1.Presentation.Presenters;
using SPASv1.Domain.Views;
using SPASv1.Forms.ActionFrm;
using SPASv1.Domain.LookUps;
using System.Collections;
using SPASv1.Domain.Models;
using Uploadingv5.Repository.Connection;
using SPASv1.Forms.AR;

namespace SPASv1.Forms.ReportsPanel
{
    public partial class pnlBIRReports : pnlSlider, IBIRReportView
    {

        #region Private Member Variables

        private Form _owner;
        Utility _Utility;
        BIRReportPresenter _BIRReportPresenter;

        private bool _success = true;
        private bool _isSuccess;
        private frmMessageBox _MsgBox = new frmMessageBox();

        private int _LoadingValue;



        private object objTask;
        private frmLoading _Loading;

        private qryBIRReportCriteria _qryBIRReportCriteria;
        private IList<qryBIR_InputTaxReport> _qryBIR_InputTaxReport;

       
        #endregion

        public pnlBIRReports(Form owner)
            : base(owner)
        {
            InitializeComponent();
            _owner = owner;
            this.StyleManager.Update();
            MaterialSkinColorScheme.MaterialColorScheme();
        }

        private void pnlBIRReports_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _BIRReportPresenter = new BIRReportPresenter(this);

            LoadReferences();
        }

        private void InputTax_btnLookUp_Click(object sender, EventArgs e)
        {
            if (BGWorker.IsBusy)
            {
                return;
            }
            objTask = "SEARCH INPUT TAX";
            _Loading = new frmLoading(this);
            _Loading.Show();
            _qryBIRReportCriteria = new qryBIRReportCriteria();
            _qryBIRReportCriteria.StartDate = InputTax_dtpStartDate.Value.Date;
            _qryBIRReportCriteria.EndDate = InputTax_dtpEndDate.Value.Date;  
            Cursor.Current = Cursors.WaitCursor;
            BGWorker.RunWorkerAsync();
        }
        
        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            _success = e.Success;

            if (e.Success == false)
            {
                _MsgBox.NotifyInterface(this.Text, e.Message, frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                //MetroMessageBox.Show(this, e.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                _MsgBox.NotifyInterface(this.Text, e.Message, frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                //MetroMessageBox.Show(this, e.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            _isSuccess = e.Success;
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.swipe(false);
        }

        private void BGWorker_DoWork(object sender, DoWorkEventArgs e)
        { 
            switch (objTask.ToString())
            {
                case "SEARCH INPUT TAX":
                    _BIRReportPresenter.SearchInputTaxReport();
                    break;

                case "PRINT INPUT TAX REPORT":
                    _BIRReportPresenter.PrintInputTaxReport_Excel();
                    break;
            }
        }

        private void BGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        { 
            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
        }

        private void BGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {  
            switch (objTask.ToString())
            {
                case "SEARCH INPUT TAX":
                    InputTax_dgvInputTaxList.DataSource = _Utility.ToDataTable<qryBIR_InputTaxReport>(_qryBIR_InputTaxReport);
                    InputTax_lblTotalRows.Text = _qryBIR_InputTaxReport.Count.ToString();
                    InputTax_lblTotalAmount.Text = _qryBIR_InputTaxReport.Sum(a => a.TOTALAMT).ToString("N2");
                   
                    break;
            }
            _Loading.LoadingUpdate(100, "Fetching Finish");

        }

        private void LoadReferences()
        {
            _Utility.GetStartDateEndDate(ref InputTax_dtpStartDate,ref InputTax_dtpEndDate);
        }

        public qryBIRReportCriteria qryBIRReportCriteria
        {
            get
            {
                return _qryBIRReportCriteria;
            }
        }

        public IList<qryBIR_InputTaxReport> qryBIR_InputTaxReport_List
        {
            get 
            {
                return _qryBIR_InputTaxReport.ToList();
            }
            set
            { 
                _qryBIR_InputTaxReport = value.ToList();
            }
        }
         
        public string LoadingMessage
        {
            set { BGWorker.ReportProgress(_LoadingValue, value); }
        }

        public int LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        private void InputTax_dgvInputTaxList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            InputTax_dgvInputTaxList.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            InputTax_dgvInputTaxList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            InputTax_dgvInputTaxList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void InputTax_btnPrint_Click(object sender, EventArgs e)
        {
            if (BGWorker.IsBusy)
            {
                return;
            }
            objTask = "PRINT INPUT TAX REPORT";
            _Loading = new frmLoading(this);
            _Loading.Show();
            Cursor.Current = Cursors.WaitCursor;
            BGWorker.RunWorkerAsync();
        }
    }
}
