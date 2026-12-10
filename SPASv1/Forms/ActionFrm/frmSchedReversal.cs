using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPASv1.Forms.AR;
using SPASv1.Presentation.Interfaces;
using SPASv1.Presentation.Presenters;
using SPASv1.Utilities;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmSchedReversal : Form, IfrmSchedReversal
    {
        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmLoading _Loading;
        private frmSchedReversalPresenter _presenter;
        private bool _isSuccess;
        private Domain.Models.TblJVReversal _TblJVReversal;
        private int _LoadingValue;
        private ReverseSetUp _SetUp;

        public frmSchedReversal()
        {
            InitializeComponent();

            _presenter = new frmSchedReversalPresenter(this);

            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;
        }

        public enum ReverseSetUp
        {
            NEW,
            UPDATE
        }

        private bool CanSetUpReversal()
        {
            if (_SetUp == ReverseSetUp.UPDATE)
            {
                if (_MsgBox.NotifyInterface("JOURNAL VOUCHER | SCHEDULE REVERSAL", "Are you sure to set this date as schedule of reversing entries of " + txt_JVNo.Text + " ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            return true;
        }

        public void ReverseDialog(String JVNo, ReverseSetUp SetUp)
        {
            _SetUp = SetUp;

            switch (_SetUp)
            {
                case ReverseSetUp.NEW:
                    btn_Cancel.Visible = false;
                    btn_Set.Dock = DockStyle.Fill;
                    break;

                case ReverseSetUp.UPDATE:
                    btn_Cancel.Visible = true;
                    btn_Set.Dock = DockStyle.Left;
                    btn_Set.Size = new Size(pnl_Buttons.Width / 2, pnl_Buttons.Height);
                    break;
            }

            txt_JVNo.Text = JVNo;
            _TblJVReversal = new Domain.Models.TblJVReversal { JVNo = txt_JVNo.Text };
            _presenter.LoadScheduleReversal();

            if (_TblJVReversal != null)
            {
                date_Schedule.Value = _TblJVReversal.Schedule;
            }
            else
            {
                date_Schedule.Value = DateTime.Now;
            }

            this.ShowDialog();
        }

        private void btn_Set_Click(object sender, EventArgs e)
        {
            if (this.CanSetUpReversal())
            {
                _TblJVReversal = new Domain.Models.TblJVReversal
                {
                    JVNo = txt_JVNo.Text,
                    Schedule = date_Schedule.Value,
                    AuditDate = DateTime.Now,
                    AuditUser = GlobalVar.TblUser.EmpCode
                };

                _Loading = new frmLoading(this);
                _Loading.Show();

                backgroundWorker1.RunWorkerAsync();
            }
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        #region Backgroundworker

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_SetUp)
            {
                case ReverseSetUp.NEW: _presenter.SetScheduleReversal(); break;

                case ReverseSetUp.UPDATE: _presenter.UpdateScheduleReversal(); break;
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
                this.Close();
            }
        }

        #endregion

        #region IfrmSchedReversal

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(e.Message))
            {
                switch (e.Success)
                {
                    case true: _MsgBox.NotifyInterface("JOURNAL VOUCHER | SCHEDULE REVERSAL", e.Message, frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        break;

                    case false: _MsgBox.NotifyInterface("SCHEDULE REVERSAL | ERROR", e.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                        break;
                }
            }

            _isSuccess = e.Success;
        }

        public Domain.Models.TblJVReversal TblJVReversal
        {
            get { return _TblJVReversal; }

            set { _TblJVReversal = value; }
        }

        public String LoadingMessage
        {
            set { backgroundWorker1.ReportProgress(_LoadingValue, value); }
        }

        public int LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        #endregion
    }
}
