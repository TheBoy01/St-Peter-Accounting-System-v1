using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPASv1.Presentation.Interfaces;
using SPASv1.Utilities;
using SPASv1.Presentation.Presenters;
using SPASv1.Domain.Views;
using SPASv1.Forms.AR;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmPopPRFullDetails : Form, IPopPRFullInfoView
    {
        #region Private Member Variables

        public string _SelectedReqNo;

        private int _LoadingValue;

        private bool _success = true;
        private bool _isSuccess;

        private qryPopPRAuthInfo _qryPopPRAuthInfo;
        private IList<qryPopPRAPVInfo> _qryPopPRAPVInfo;
        private IList<qryPopPRPaymentInfo> _qryPopPRPaymentInfo;

        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmLoading _Loading;

        Utility _Utility;
        PopPRFullInfoPresenter _PopPRFullInfoPresenter;


        #endregion
        public frmPopPRFullDetails(string RequestNo)
        {
            InitializeComponent();
            _SelectedReqNo = RequestNo;
            CenterForm();
            SetMaximumSize();
        }

        private void frmPopPRFullDetails_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _PopPRFullInfoPresenter = new PopPRFullInfoPresenter(this);

            if (!BGWorker.IsBusy)
            {
                _Loading = new frmLoading(this);
                _Loading.Show();
                BGWorker.RunWorkerAsync();
            }
        }

        private void SetMaximumSize()
        {
            System.Drawing.Rectangle workingRectangle = Screen.GetWorkingArea(this);//Screen.PrimaryScreen.WorkingArea;

            int ScreenWidth = workingRectangle.Width;
            int ScreenHeight = workingRectangle.Height;

            //this.Size = new Size(ScreenWidth - (ScreenWidth / 3), this.Height);// = ScreenWidth - 100;
            this.Size = new Size(ScreenWidth - (ScreenWidth / 5), ScreenHeight - 150);
        }

        public void CenterForm()
        {
            System.Drawing.Rectangle workingRectangle = Screen.GetWorkingArea(this);//Screen.PrimaryScreen.WorkingArea;

            this.Location = new System.Drawing.Point(1, 1);

            int ScreenWidth = workingRectangle.Width;
            int ScreenHeight = workingRectangle.Height;

            this.Left = (ScreenWidth / 2) - (this.Width / 2);
            this.Top = (ScreenHeight / 2) - (this.Height / 2);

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


        public string Selected_RequestNo
        {
            get { return _SelectedReqNo; }
        }

        private void BGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            _PopPRFullInfoPresenter.GetFullPaymentInfo();
        }

        private void BGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
        }

        private void BGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (_qryPopPRAuthInfo != null)
            {
                PR_txtPRNo.Text = _qryPopPRAuthInfo.PRNo;
                PR_txtPRDate.Value = _qryPopPRAuthInfo.PRDate;
                PR_txtPRAmount.Text = _qryPopPRAuthInfo.PRAmount.ToString("N2");
                PR_txtPRRequestBy.Text = _qryPopPRAuthInfo.RequestedBy;
                PR_txtPRAuthBy.Text = _qryPopPRAuthInfo.AuthBy;
                PR_txtAuthDate.Value = _qryPopPRAuthInfo.AuthDate;
            }
            if (_qryPopPRAPVInfo != null && _qryPopPRAPVInfo.Count > 0)
            {
                //APV_txtAPVNo.Text = _qryPopPRAPVInfo.APVNo;
                //APV_dtpDate.Value = _qryPopPRAPVInfo.APVDate;
                //APV_txtAmount.Text = _qryPopPRAPVInfo.APVAmount.ToString("N2");
                //APV_txtStatus.Text = _qryPopPRAPVInfo.APVStatus;
                //APV_txtAuditUser.Text = _qryPopPRAPVInfo.APVAuditUser;
                //APV_dtpAuditDate.Value = _qryPopPRAPVInfo.APVAuditDate;

                //dgv_APVList.DataSource = _Utility.ToDataTable<qryPopPRAPVInfo>(_qryPopPRAPVInfo);
                foreach (qryPopPRAPVInfo item in _qryPopPRAPVInfo)
                {
                    dgv_APVList.Rows.Add(item.APVNo, item.APVDate, item.APVAmount, item.APVStatus, item.APVAuditUser, item.APVAuditDate);
                }
            }
            if (_qryPopPRPaymentInfo != null && _qryPopPRPaymentInfo.Count > 0)
            {
                foreach (qryPopPRPaymentInfo item in _qryPopPRPaymentInfo)
                {
                    dgv_APVList.Rows.Add(item.PaymentNo, item.PaymentDate, item.PaymentAmount, item.PaymentStatus, item.CheckName);
                }
            }
            _Loading.LoadingUpdate(100, "Fetching Finish");
        }

        public int BGWorker_Percentage
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        public string BGWorker_Report_Message
        {
            set { BGWorker.ReportProgress(_LoadingValue, value); }
        }


        public qryPopPRAuthInfo qryPopPRAuthInfo
        {
            set 
            {
                _qryPopPRAuthInfo = new qryPopPRAuthInfo();
                _qryPopPRAuthInfo = value;
            }
        }

        public IList<qryPopPRAPVInfo> qryPopPRAPVInfo_List
        {
            set 
            {
                _qryPopPRAPVInfo = new List<qryPopPRAPVInfo>();
                _qryPopPRAPVInfo = value;
            }
        }

        public IList<qryPopPRPaymentInfo> qryPopPRPaymentInfo
        {
            set 
            {
                _qryPopPRPaymentInfo = new List<qryPopPRPaymentInfo>();
                _qryPopPRPaymentInfo = value;
            }
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        //private void dgv_APVDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        //{
        //    _Utility.FormatDataGridView(ref dgv_APVDetails, false, true, true);
        //    dgv_APVDetails.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        //    dgv_APVDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
        //    dgv_APVDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        //}
    }
}
