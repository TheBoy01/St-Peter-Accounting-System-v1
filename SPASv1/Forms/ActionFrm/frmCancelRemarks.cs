using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPASv1.Presentation.Presenters;
using SPASv1.Presentation.Interfaces;
using SPASv1.Utilities;
using SPASv1.Domain.Models;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmCancelRemarks : Form, IfrmCancelRemarksView
    {
        #region Private Member Variables
        private string _Remarks;

        private bool _success;
        private bool _CanCreate;

        frmCancelRemarksPresenter _frmCancelRemarksPresenter;
        TblCancellationRemarks _TblCancellationRemarks = new TblCancellationRemarks();
        Utility _Utility;

        private frmMessageBox _MsgBox = new frmMessageBox();
        #endregion

        public frmCancelRemarks()
        {
            InitializeComponent();

        }

        private void PopPrep_btn_Cancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void PopPrep_btn_Ok_Click(object sender, EventArgs e)
        {
            //_TblCancellationRemarks = new TblCancellationRemarks
            //{
            //    SourceDoc = _SourceDoc,
            //    SourceType = _SourceType,
            //    Remarks = txtRemarks.Text,
            //    AuditUser = GlobalVar.TblUser.EmpCode
            //};

            //_frmCancelRemarksPresenter.CreateCancellationRemarks();
            _Remarks = txtRemarks.Text;
            _frmCancelRemarksPresenter.CanCreate();
            if (_CanCreate)
            {

                this.Close();
            }
        }

        private void frmCancelRemarks_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _frmCancelRemarksPresenter = new frmCancelRemarksPresenter(this);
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
            //_isSuccess = e.Success;
        }

        public string Remarks
        {
            get
            {
                return _Remarks;
            }
        }

        public bool CanCreate
        {
            get
            {
                return _CanCreate;
            }
            set
            {
                _CanCreate = value;
            }
        }


        public TblCancellationRemarks TblCancellationRemarks
        {
            get { throw new NotImplementedException(); }
        }
    }
}
