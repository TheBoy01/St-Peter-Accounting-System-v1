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
using System.Configuration;
using SPASv1.Forms.ActionFrm;
using SPASv1.Presentation.Presenters;
using SPASv1.Utilities;

namespace SPASv1.Forms.AR
{
    public partial class pnlAdvancesReport : pnlSlider, IpnlAdvancesReport
    {
        private int _LoadingValue;
        private frmLoading _Loading;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private bool _isSuccess;
        private Form _owner;
        private pnlAdvancesReportPresenter _pnlAdvancesReportPresenter;
        private string _Task;

        public pnlAdvancesReport(Form owner) : base(owner)
        {
            InitializeComponent();
            MaterialSkinColorScheme.MaterialColorScheme();

            _owner = owner;
            _owner.Text = this.Tag.ToString();
            _pnlAdvancesReportPresenter = new pnlAdvancesReportPresenter(this);

            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;
        }

        #region Interface

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(e.Message))
            {
                switch (e.Success)
                {
                    case true: _MsgBox.NotifyInterface("CMDM", e.Message, frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        break;

                    case false: _MsgBox.NotifyInterface("CMDM | ERROR", e.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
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

        public string AdvancesTemplate
        {
            get { return ConfigurationManager.AppSettings.Get("Adv_Template"); }
        }

        public string AdvancesOutput
        {
            get { return ConfigurationManager.AppSettings.Get("Adv_Path"); }
        }

        public DateTime DateFrom
        {
            get { return date_GLStartDate.Value; }
        }

        public DateTime DateTo
        {
            get { return date_GLEndDate.Value; }
        }

        #endregion

        #region Backgroundworker

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_Task.ToUpper())
            {
                case "EXPORT XLS": _pnlAdvancesReportPresenter.ExportToExcel(); break;

                case "EXPORT PDF": _pnlAdvancesReportPresenter.ExportToPDF(); break;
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
            }
        }

        #endregion

        private void btn_GLOptPrint_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            Point ptLowerLeft = new Point(0, btnSender.Height);
            ptLowerLeft = btnSender.PointToScreen(ptLowerLeft);

            Context_Excel.Visible = true;
            Context_Pdf.Visible = true;

            AdvMenuStrip.Show(ptLowerLeft);
        }

        private void UseBackgroundWorker()
        {
            _Loading = new frmLoading(this);
            _Loading.Show();

            backgroundWorker1.RunWorkerAsync();
        }

        private void Context_Excel_Click(object sender, EventArgs e)
        {
            _Task = "EXPORT XLS";
            this.UseBackgroundWorker();
        }

        private void Context_Pdf_Click(object sender, EventArgs e)
        {
            _Task = "EXPORT PDF";
            this.UseBackgroundWorker();
        }

        private void btn_GLHeaderBack_Click(object sender, EventArgs e)
        {
            this.swipe(false);
        }

        public void AdvancesNewTab()
        {
            pnl_GLHeaderSeperator.Visible = false;
            btn_GLHeaderBack.Visible = false;
            this.NewTab();
        }
    }
}
