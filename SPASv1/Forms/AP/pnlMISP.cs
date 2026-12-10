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
using Uploadingv5.Repository.Connection;
using SPASv1.Domain.Views;
using SPASv1.Domain.Model;
using SPASv1.Forms.ActionFrm;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Models;

namespace SPASv1.Forms.AP
{
    public partial class pnlMISP : pnlSlider, IMISPView
    {
       
        #region Private Member Variables
        
        private Form _owner;

        private string _FOP;
        private string _PRStat = "NPMT";
        private string _Txt_CheckName = string.Empty;

        private int _TotalCheckedRows;

        private object ObjLookUp;

        private bool _isSuccess;
        private bool _CanCreate;
        private bool _CanProcess;
        private bool _IsAuthorizedCN;

        Utility _Utility;
        Encryption _Encryption;
        MISPPresenter _MISPPresenter;

        IList<qryPaymentTypeBankAccounts> _qryPaymentTypeBankAccounts;
        IList<qryMISP_InvoiceList> _qryMISP_InvoiceList;
        IList<qryVendorIDAndName> _qryVendorIDAndName;
        IList<RefPaymentType> _RefPaymentType;

        qryCNAuthorizationAccount _qryCNAuthorizationAccount = new qryCNAuthorizationAccount();

        tblPaymentHdr _tblPaymentHdr;

        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmDeleteBox _frmDeleteBox = new frmDeleteBox();

        #endregion

        public pnlMISP(Form owner)
            : base(owner)
        {
            InitializeComponent();
            _owner = owner;
            this.StyleManager.Update();
            MaterialSkinColorScheme.MaterialColorScheme();
        }

        private void pnlMISP_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _Encryption = new Encryption();
            _MISPPresenter = new MISPPresenter(this);
            LoadReference();
            StartingState();
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.swipe(false);
        }

        private void SIMP_txtSearchAPVNo_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                case Keys.Enter:
                    if (!BGWorker.IsBusy && ObjLookUp != null)
                    {
                        MISP_pnlLoadingBody.Visible = true;
                        MISP_LoadingProgress.IsRunning = true;
                        Cursor.Current = Cursors.WaitCursor;
                        BGWorker.RunWorkerAsync();
                    }
                    break;
            }
        }

        public void StartingState()
        {
            MISP_pnlDetailsInfos.Height = 0;
            MISP_pnlInvoiceGrid.Height = 0;
            MISP_btnSave.Visible = false;
            MISP_btnPrint.Visible = false;  
        }

        private void BGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            if (ObjLookUp != null)
            {
                switch (ObjLookUp.ToString())
                {
                    case "SearchByVendorID":

                        _MISPPresenter.GetInvoiceVendorList();
                        _MISPPresenter.GetMISP_InvoiceList();

                        break;

                    case "CheckDetails":

                        _MISPPresenter.CanProcess();

                        break;

                    case "CreatePaymentHDR":

                        _MISPPresenter.CanCreate();

                        break;
                }
            }
        }

        private void BGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            string[,] filter = new string[,] { { } };
            int[] hide = new int[] { };

            if (ObjLookUp != null)
            {
                switch (ObjLookUp.ToString())
                {
                    case "SearchByVendorID":

                        ShowInvoice(filter,hide);

                        break;

                    case "CheckDetails":

                        if (_CanProcess)
                        {
                            MISP_txtTotalAmount.Text = MISP_dgvInvoiceList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true)
                                                  .Sum(t => Math.Round(Convert.ToDecimal(t.Cells["Disbursement"].Value), 2)).ToString();
                            MISP_txtCheckName.Text = _Txt_CheckName;
                            MISP_pnlInvoiceGrid.Dock = DockStyle.Top;
                            PanelAnimation.HideAnimation(MISP_pnlInvoiceGrid);
                            PanelAnimation.ShowAnimation(MISP_pnlDetailsInfos, 200);
                            MISP_btnSave.Visible = true;
                            MISP_btnCompute.Visible = false;
                        }

                        break;

                    case "CreatePaymentHDR":

                        if (_CanCreate)
                        {
                            if (CheckNameAuthorization())
                            {
                                _MISPPresenter.InsertAuthorization();
                                _MISPPresenter.CreatePayment();
                                _MISPPresenter.UpdatePRStat();
                                _MsgBox.NotifyInterface("Success!", "MISP Created", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                                MISP_pnlDetailsInfos.Enabled = false;
                                MISP_btnSave.Visible = false;
                                MISP_btnPrint.Visible = true;
                                //_MISPPresenter.CreateMISP();
                            }
                        }
                        break;
                }
            }

            if (MISP_pnlLoadingBody.Visible)
            {
                MISP_pnlLoadingBody.Visible = false;
                MISP_LoadingProgress.IsRunning = false;
            }
            
        }

        public bool CheckNameAuthorization()
        {
            bool _IsAuthorize = false;
            bool _Cancel = false;

            Control[,] _Controls;

            System.Windows.Forms.Label lblUser = new System.Windows.Forms.Label();
            lblUser.Text = "Username:";
            lblUser.AutoSize = true;

            System.Windows.Forms.Label lblPassword = new System.Windows.Forms.Label();
            lblPassword.Text = "Password:";
            lblPassword.AutoSize = true;

            MetroFramework.Controls.MetroTextBox txtUserName = new MetroFramework.Controls.MetroTextBox();
            txtUserName.Name = "txtUserName";
            txtUserName.CharacterCasing = CharacterCasing.Upper;

            MetroFramework.Controls.MetroTextBox txtPassword = new MetroFramework.Controls.MetroTextBox();
            txtPassword.Name = "txtPassword";
            txtPassword.CharacterCasing = CharacterCasing.Upper;
            txtPassword.UseSystemPasswordChar = true;

            _Controls = new Control[,] { { lblUser, txtUserName }, { lblPassword, txtPassword } };

            frmInputBox _frmInputBox = new frmInputBox("Authorization to replace the checkname", ref _Controls);

            while (!_Cancel)
            {
                if (_frmInputBox.ShowDialog() == DialogResult.Cancel)
                {
                    _IsAuthorizedCN = false;
                    break;
                }
                else
                {
                    _qryCNAuthorizationAccount = new qryCNAuthorizationAccount();
                    _qryCNAuthorizationAccount.UserName = _Controls[0, 1].Text;
                    _qryCNAuthorizationAccount.Password = _Encryption.Encrypt(_Controls[1, 1].Text);
                    _MISPPresenter.AuthorizeCheckName();
                    if (_IsAuthorizedCN) //palitan ang name ng _IsAuthorized
                    {
                        //_MISPPresenter.InsertAuthorization(); //Insert AuthorizationCheckName
                        _MsgBox.NotifyInterface("Success!", "Authorization Complete", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        //Message box for Authorization Success!
                        _IsAuthorize = true;
                        break;
                    }
                }
            }

            if (!_IsAuthorizedCN)
            {
                _IsAuthorize = false;
            }
            return _IsAuthorize;
        }

        private void LoadReference()
        {
            _MISPPresenter.readCompanyPaymentsBankAccounts();
            _MISPPresenter.readRefPaymentTypeList();
        }

        public IList<qryPaymentTypeBankAccounts> qryPaymentTypeBankAccounts
        {
            set
            {
                MISP_cmbFOP.DataSource = value.Where(a => a.PaymentType.Contains("CHECK VOUCHER")).ToList();
                MISP_cmbFOP.DisplayMember = "PaymentType";
                MISP_cmbFOP.ValueMember = "AccountNo";
            }
        }

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            //_isSuccess = e.Success;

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

        public IList<qryMISP_InvoiceList> qryMISP_InvoiceList
        {
            set 
            {
                _qryMISP_InvoiceList = new List<qryMISP_InvoiceList>();
                _qryMISP_InvoiceList = value.ToList(); 
            }
            get
            {
                return _qryMISP_InvoiceList;
            }
        }

        public void ShowInvoice(string[,] filter, int[] hide)
        {
            filter = new string[,]
                                {
                                    {  "VendorID", MISP_txtVendorID.Text }
                                };
            //hide = new int[]
            //                    {
            //                        2,3,4,5,6,7,8,9 
            //                    };
            frmLookUp f = new frmLookUp(_Utility.ToDataTable<qryVendorIDAndName>(_qryVendorIDAndName), "VendorID", "Invoice LookUp By Vendor", filter, hide);

            f.ShowDialog();
            if (f.Records == null)
            {
                return;
            }
            MISP_txtVendorID.Text = f.Records[0].ToString();
            MISP_dgvInvoiceList.DataSource = _Utility.ToDataTable <qryMISP_InvoiceList>(this._qryMISP_InvoiceList.Where(a => a.VendorID == f.Records[0].ToString()).ToList());
            PanelAnimation.ShowAnimation(MISP_pnlInvoiceGrid, 60);
            MISP_pnlInvoiceGrid.Dock = DockStyle.Fill;
            MISP_txtVendorID.Enabled = false;
            MISP_txtVendorID.FontWeight = MetroFramework.MetroTextBoxWeight.Bold;
            MISP_btnCompute.Visible = true;
        }

        private void MISP_dgvInvoiceList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            int[] hide = new int[]
                                {
                                    0,1 
                                };
            _Utility.FormatDataGridView(ref MISP_dgvInvoiceList, true, true, true, hide);
            _Utility.AddSelectAllToDgv(MISP_dgvInvoiceList, "ChkMISP_Main");
        }

        private void MISP_dgvInvoiceList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            _Utility.AddSelectAllToDgv(MISP_dgvInvoiceList, "ChkMISP_Main");
        }

        private void MISP_txtVendorID_Enter(object sender, EventArgs e)
        {
            _Utility.LookUpEnter(ref sender,ref ObjLookUp);
        }

        private void MISP_txtVendorID_Leave(object sender, EventArgs e)
        {
            _Utility.LookUpLeave(ref sender);
        }

        public IList<qryVendorIDAndName> qryVendorIDAndName
        {
            set 
            {
                _qryVendorIDAndName = new List<qryVendorIDAndName>();
                _qryVendorIDAndName = value.ToList(); 
            }
        }

        private void MISP_dgvInvoiceList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref MISP_dgvInvoiceList, e);
            ((MaterialSkin.Controls.MaterialCheckBox)MISP_dgvInvoiceList.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkMISP_Main").ToUpper()).FirstOrDefault()).Checked =
               MISP_dgvInvoiceList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == MISP_dgvInvoiceList.RowCount;
        }

        private void MISP_btnCompute_Click(object sender, EventArgs e)
        {
            _TotalCheckedRows =  MISP_dgvInvoiceList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count();
            _qryMISP_InvoiceList = new List<qryMISP_InvoiceList>();
            foreach (DataGridViewRow dgvRow in MISP_dgvInvoiceList.Rows)
            {
                if (Convert.ToBoolean(dgvRow.Cells[0].Value) == true)
                {
                    _qryMISP_InvoiceList.Add(
                        new qryMISP_InvoiceList()
                        {
                            VendorID = dgvRow.Cells[1].Value.ToString(),
                            VendorName = dgvRow.Cells[2].Value.ToString(),
                            InvoiceNo = dgvRow.Cells[3].Value.ToString(),
                            InvoiceDate = Convert.ToDateTime(dgvRow.Cells[4].Value),
                            ReferenceNo = dgvRow.Cells[5].Value.ToString(),
                            CheckName = dgvRow.Cells[6].Value.ToString(),
                            Remarks = dgvRow.Cells[7].Value.ToString(),
                            FormOfPayment = dgvRow.Cells[8].Value.ToString(),
                            ClassID = dgvRow.Cells[9].Value.ToString(),
                            Disbursement = Convert.ToDecimal(dgvRow.Cells[10].Value),
                            AmountDue = Convert.ToDecimal(dgvRow.Cells[11].Value)
                        }
                       );
                }
                _Txt_CheckName = dgvRow.Cells[6].Value.ToString();
            }

            ObjLookUp = "CheckDetails";
            if (!BGWorker.IsBusy && ObjLookUp != null)
            {
                MISP_pnlLoadingBody.Visible = true;
                MISP_LoadingProgress.IsRunning = true;
                Cursor.Current = Cursors.WaitCursor;
                BGWorker.RunWorkerAsync();
            }
        }

        private void MISP_btnSave_Click(object sender, EventArgs e)
        {
            if (_MsgBox.NotifyInterface("Save", "Do you want to save this now?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.No)
            {
                return;
            }
            _FOP = MISP_cmbFOP.Text.Substring(0, MISP_cmbFOP.Text.IndexOf("-")).TrimEnd();
            _tblPaymentHdr = new tblPaymentHdr();
            _tblPaymentHdr.PaymentAmount = Convert.ToDecimal(MISP_txtTotalAmount.Text);
            _tblPaymentHdr.PaymentDate = MISP_dtpCheckDate.Value;
            _tblPaymentHdr.PaymentStatus = "PAID";
            _tblPaymentHdr.VendorID = MISP_txtVendorID.Text;
            _tblPaymentHdr.CheckName = MISP_txtCheckName.Text;
            _tblPaymentHdr.Remarks = string.Join("; ", MISP_dgvInvoiceList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true)
                                   .Select(a => a.Cells["InvoiceNo"].Value.ToString()).ToList());
            _tblPaymentHdr.IsPrinted = false;
            _tblPaymentHdr.AccountNo = MISP_cmbFOP.SelectedValue.ToString();
            _tblPaymentHdr.AuditUser = GlobalVar.TblEmployee.EmpCode;
            _tblPaymentHdr.EditUser = GlobalVar.TblEmployee.EmpCode;

            //_MISPPresenter.CanCreate();
                //Message box
            ObjLookUp = "CreatePaymentHDR";
            if (!BGWorker.IsBusy && ObjLookUp != null)
            {
                MISP_pnlLoadingBody.Visible = true;
                MISP_LoadingProgress.IsRunning = true;
                Cursor.Current = Cursors.WaitCursor;
                BGWorker.RunWorkerAsync();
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

        public string CheckName
        {
            get { return MISP_txtCheckName.Text; }
        }

        public DateTime CheckDate
        {
            get { return MISP_dtpCheckDate.Value; }
        }

        public int TotalCheckedRows
        {
            get { return _TotalCheckedRows; }
        }


        public tblPaymentHdr tblPaymentHdr
        {
            get
            {
                return _tblPaymentHdr;
            }
            set
            {
                _tblPaymentHdr = new tblPaymentHdr();
                _tblPaymentHdr = value;
            }
        }


        public int FOP
        {
            get
            { 
                return _Utility.GetPaymentID(_FOP,ref _RefPaymentType);
            }
        }

        public IList<RefPaymentType> RefPaymentType
        {
            set
            {
                _RefPaymentType = value.ToList();
            }
        }


        public bool CanProcess
        {
            get
            {
                return _CanProcess;
            }
            set
            {
                _CanProcess = value;
            }
        }

        public string PaymentNumber
        {
            get
            {
                return MISP_txtPaymentNumber.Text;
            }
            set
            {
                MISP_txtPaymentNumber.Text = value;
            }
        }

        public List<string> SelectedInvoiceInGrid
        {
            get
            {
                return MISP_dgvInvoiceList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true)
                                   .Select(a => a.Cells["InvoiceNo"].Value.ToString()).ToList();
            }
        }
         
        public bool IsAuthorizedCN
        {
            get
            {
                return _IsAuthorizedCN;
            }
            set
            {
                _IsAuthorizedCN = value;
            }
        }

        public qryCNAuthorizationAccount qryCNAuthorizationAccount
        {
            get { return _qryCNAuthorizationAccount; }
        }

        public string EmpID
        {
            get
            {
                return GlobalVar.TblUser.EmpID;
            }
        }

        public string EmpCode
        {
            get 
            {
                return GlobalVar.TblEmployee.EmpCode;
            }
        }

        public string PRStat
        {
            get
            {
                return _PRStat;
            }
        }

        private void MISP_btnPrint_Click(object sender, EventArgs e)
        {
            if (_MsgBox.NotifyInterface("Proceed to printing", "Are you sure to leave this module?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
            {
                this.swipe(false);
                pnlSlider _f = new pnlSlider(this._owner);
                _f = new pnlPayment(this._owner);
                _f.swipe(true);
                //
                //_SIMPPresenter.GetVoucherReport();
                //frmReportViewer VoucherReportViewFYer = new frmReportViewer(this);
                //VoucherReportViewer.Show();

                //_SIMPPresenter.GetCheckReport();
                //frmReportViewer CheckreportViewer = new frmReportViewer(this);
                //CheckreportViewer.Show();

                //_PRStat = "PCHQ";
                //_SIMPPresenter.UpdateRequestStatByInvoiceNo();
            }
        }

        private void MISP_btnRefresh_Click(object sender, EventArgs e)
        {
            _Utility.Clear(MISP_pnlInvoiceGrid);
            _Utility.Clear(MISP_pnlDetailsInfos);
            _Utility.Clear(MISP_pnlSearchVendor);
            MISP_dgvInvoiceList.Columns.Clear();
            MISP_dgvInvoiceList.Rows.Clear();

            if (MISP_pnlInvoiceGrid.Height > 0)
            {
                MISP_pnlInvoiceGrid.Dock = DockStyle.Top;
                PanelAnimation.HideAnimation(MISP_pnlInvoiceGrid);
            }

            if (MISP_pnlDetailsInfos.Height >0)
            {
                PanelAnimation.HideAnimation(MISP_pnlDetailsInfos);
            }

            if (MISP_pnlLoadingBody.Visible)
            {
                MISP_pnlLoadingBody.Visible = false;
            }

            MISP_txtVendorID.Enabled = true;
            MISP_txtVendorID.FontWeight = MetroFramework.MetroTextBoxWeight.Light;
            MISP_btnCompute.Visible = false;
            MISP_btnPrint.Visible = false;
            MISP_btnSave.Visible = false;
        }

    }
}
