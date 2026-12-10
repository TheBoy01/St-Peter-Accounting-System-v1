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
using SPASv1.Domain.Models;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmChkOverride : Form, IChkOverrideView
    {
        #region Private Member Variables

        private int _BG_Percentage = 0;

        private bool _success = true;
        private bool _CanCreate;

        qryChkOverrideCriteria _qryChkOverrideCriteria;
        TblChkHistory _TblChkHistory;

        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmLoading _Loading;

        Utility _Utility;
        ChkOverridePresenter _ChkOverridePresenter;

        private object _Task;

        #endregion

        public frmChkOverride(qryChkOverrideCriteria qryChkOverrideCriteria)
        {
            InitializeComponent();
            _qryChkOverrideCriteria = new qryChkOverrideCriteria();
            _qryChkOverrideCriteria = qryChkOverrideCriteria;
        }

        private void frmChkOverride_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _ChkOverridePresenter = new ChkOverridePresenter(this);

            txt_paymentno.Text = _qryChkOverrideCriteria.PaymentNumber;
            txt_oldcheckno.Text = _qryChkOverrideCriteria.OldCheckNo;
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
        }

        private void BGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_Task.ToString())
            {
                case "SAVE CHK HISTORY":

                    _ChkOverridePresenter.CanSaveChkHistory();
                    if (_CanCreate)
                    {
                        _ChkOverridePresenter.SaveChkHistory();
                    }

                    break; 
            }
        }

        private void BGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
        }

        private void BGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _Loading.LoadingUpdate(100,"Process Finish!");

            switch (_Task.ToString())
            {
                case "SAVE CHK HISTORY":
                    if (_CanCreate)
                    {
                        _MsgBox.NotifyInterface("Success", "Check No. has been Updated!",
                            frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        this.Close();
                    }
                    break;
            }
        }

        public qryChkOverrideCriteria qryChkOverrideCriteria
        {
            get 
            {
                return _qryChkOverrideCriteria; 
            }
        }

        public TblChkHistory TblChkHistory
        {
            get { return _TblChkHistory; }
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            _TblChkHistory = new TblChkHistory();
            _TblChkHistory.BankReconNo = _qryChkOverrideCriteria.BankReconNo == string.Empty ? " " : _qryChkOverrideCriteria.BankReconNo;
            _TblChkHistory.PaymentNumber = _qryChkOverrideCriteria.PaymentNumber;
            _TblChkHistory.OldCheckNo = _qryChkOverrideCriteria.OldCheckNo;
            _TblChkHistory.NewCheckNo = txt_newcheckno.Text;
            _TblChkHistory.Note = txt_note.Text;
            _TblChkHistory.AuditUser = GlobalVar.TblUser.EmpCode;

            _Task = "SAVE CHK HISTORY";
            _Loading = new frmLoading(this);
            _Loading.Show();
            BGWorker.RunWorkerAsync();
        }
         
        public string LoadingMessage
        {
            set { BGWorker.ReportProgress(_BG_Percentage, value); }
        }

        public int LoadingValue
        {
            get
            {
                return _BG_Percentage;
            }
            set
            {
                _BG_Percentage = value;
            }
        }

        public bool CanCreate
        {
            set { _CanCreate = value; }
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
