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

namespace SPASv1.Forms.AP
{
    public partial class pnlPDC : pnlSlider, IPDCView
    {
        #region Private Member Variables

        private DataTable _PrintDT = new DataTable();

        private Form _owner;

        private bool _isSuccess;
        private bool _CanCreate;
        private bool _IsCheckNameChanged;
        private bool _IsAuthorizedCN;

        private int _BG_Percentage;
        private int _LoadingValue;

        private string _VendorName;
        private string _OriginalCheckName;
        private string _BatchNo;
        private string _GeneratedPaymentNo;
        private string _PRStat = "NPMT";
        private string _WindowName = string.Empty;
        private string _ReportName = string.Empty;
        private string _SelectionFormula = string.Empty;

        private decimal _GridTotalAmount;

        private object ObjLookUp;

        private qryCNAuthorizationAccount _qryCNAuthorizationAccount;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmDeleteBox _frmDeleteBox = new frmDeleteBox();
        private TextBox txtTotalAmount;

        Utility _Utility;
        Encryption _Encryption;
        PDCPresenter _SIMPPresenter;

        qryPDCInfos _qryPDCInfo;

        IList<qryPaymentTypeBankAccounts> _qryPaymentTypeBankAccounts;
        IList<qryPostedInvoiceList> _qryPostedInvoiceList;
        IList<qryISIMP_Grid_Info> _qryISIMP_MPSI_PaymentList;
        IList<qryVendorIDAndName> _qryVendorIDAndName;

        private qryPDCCriteria _qryPDCCriteria;
        private frmLoading _Loading;

        #endregion

        public pnlPDC(Form owner)
            : base(owner)
        {
            _owner = owner;
            InitializeComponent();
            //this.StyleManager.Update();
            MaterialSkinColorScheme.MaterialColorScheme();
            _owner.Text = this.Tag.ToString() + " - " + TabControl_Body.SelectedTab.Text.ToString();
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.swipe(false);
        }

        private void pnlSIMP_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _Encryption = new Encryption();
            _SIMPPresenter = new PDCPresenter(this);
            LoadReference();
            StartingState();
        }

        private void StartingState()
        {
            SIMP_pnlDetails.Height = 0;
            SIMP_pnlByAPVNo.Height = 0;
            SIMP_pnlByVendorName.Height = 0;
            PDC_dgvDetails.AutoGenerateColumns = false;
        }

        private void LoadReference()
        {
            //_SIMPPresenter.readCompanyPaymentsBankAccounts();
        }

        private void SIMP_cmbTrxType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //switch (SIMP_cmbTrxType.Text)
            //{
            //    case "PDC":
            //SIMP_pnlDetails.Dock = DockStyle.Top;
            //PanelAnimation.HideAnimation(SIMP_pnlDetails);
            //PanelAnimation.ShowAnimation(SIMP_pnlSearchAPV, 168);
            //if (SIMP_pnlSearchAPV.Height != 0)
            //{
            //    SIMP_pnlDetails.Dock = DockStyle.Top;
            //    PanelAnimation.HideAnimation(SIMP_pnlDetails);
            //}

            if (SIMP_pnlSearchAPV.Height == 0)
            {
                PanelAnimation.ShowAnimation(SIMP_pnlSearchAPV, 168);
            }
            //        break;

            //    case "Custom":
            //        PanelAnimation.HideAnimation(SIMP_pnlSearchAPV);
            //        PanelAnimation.ShowAnimation(SIMP_pnlDetails, 365);
            //        SIMP_pnlDetails.Dock = DockStyle.Fill;
            //        if (SIMP_pnlSearchBy.Height != 0)
            //        {
            //            PanelAnimation.HideAnimation(SIMP_pnlSearchAPV);
            //        }

            //        if (SIMP_pnlDetails.Height == 0)
            //        {
            //            PanelAnimation.ShowAnimation(SIMP_pnlSearchAPV, 168);
            //            SIMP_pnlDetails.Dock = DockStyle.Fill;
            //        }
            //        break;
            //}

        }

        private void cmbSearchBy_SelectionChangeCommitted(object sender, EventArgs e)
        {
            if (SIMP_pnlSearchAPV.Height <= 0)
            {
                PanelAnimation.ShowAnimation(SIMP_pnlSearchAPV, 60);
            }

            switch (PDC_cmbSearchBy.Text)
            {
                case "APV No.":
                    if (SIMP_pnlByVendorName.Height > 0)
                    {
                        PanelAnimation.HideAnimation(SIMP_pnlByVendorName);
                    }
                    if (SIMP_pnlByAPVNo.Height != 32)
                    {
                        PanelAnimation.ShowAnimation(SIMP_pnlByAPVNo, 36);
                    }

                    break;

                case "Vendor Name":
                    if (SIMP_pnlByAPVNo.Height > 0)
                    {
                        PanelAnimation.HideAnimation(SIMP_pnlByAPVNo);
                    }
                    if (SIMP_pnlByVendorName.Height != 36)
                    {
                        PanelAnimation.ShowAnimation(SIMP_pnlByVendorName, 36);
                    }
                    break;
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

        private void BGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            if (ObjLookUp != null)
            {
                switch (ObjLookUp.ToString())
                {
                    case "SEARCH BY VENDOR NAME":
                    case "SEARCH BY APV NO":

                        _SIMPPresenter.GetPostedCheckInvoice();
                        _SIMPPresenter.GetVendorList();
                        break;

                    case "Compute":

                        _SIMPPresenter.Compute();

                        break;

                    case "CheckDetails":

                        _SIMPPresenter.CanCreate();

                        break;

                    case "Check_CheckName":
                        _SIMPPresenter.IsCheckNameChanged();
                        break;

                    case "Create":
                        _SIMPPresenter.GenerateBatchNo();
                        _SIMPPresenter.InsertInvoice();
                        _SIMPPresenter.UpdateRequestStatByInvoiceNo();
                        _SIMPPresenter.Insert_CheckNameAuthList();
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
                    case "SEARCH BY VENDOR NAME":
                    case "SEARCH BY APV NO":

                        SearchInvoice(filter, hide);
                        //  DataGridViewComboBoxColumn CmbCol = (DataGridViewComboBoxColumn)PDC_dgvDetails.Columns["VendorName"];
                        ////CmbCol.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;
                        ////CmbCol.FlatStyle = FlatStyle.Flat;
                        //CmbCol.DataSource = _Utility.ToDataTable<qryVendorIDAndName>(_qryVendorIDAndName);
                        //CmbCol.DisplayMember = "VendorName";
                        //CmbCol.ValueMember = "VendorID";
                        HideLoadingPanel();
                        break;

                    case "Compute":

                        Compute();
                        HideLoadingPanel();
                        PanelAnimation.ShowAnimation(SIMP_pnlTransactionInfo, 57);
                        SIMP_pnlTransactionInfo.Dock = DockStyle.Fill;
                        break;

                    case "CheckDetails":
                        _Loading.LoadingUpdate(100, "");
                        if (_CanCreate)
                        {
                            ObjLookUp = "Check_CheckName";
                            _Loading = new frmLoading(this);
                            _Loading.Show();
                            Cursor.Current = Cursors.WaitCursor;
                            BGWorker.RunWorkerAsync();
                        }
                        HideLoadingPanel();
                        break;

                    case "Check_CheckName":

                        if (_CanCreate)
                        {
                            if (_IsCheckNameChanged)
                            {
                                if (CheckNameAuthorization())
                                {
                                    ObjLookUp = "Create";
                                    Cursor.Current = Cursors.WaitCursor;
                                    BGWorker.RunWorkerAsync();
                                }
                            }
                            else
                            {
                                ObjLookUp = "Create";
                                Cursor.Current = Cursors.WaitCursor;
                                BGWorker.RunWorkerAsync();
                            }
                        }

                        break;

                    case "Create":

                        Create_End(sender, e);

                        break;
                }
            }

        }

        public void Create_End(object sender, RunWorkerCompletedEventArgs e)
        {
            Compute();
            HideLoadingPanel();
            SIMP_btnCompute.Visible = false;
            SIMP_btnPrint.Visible = true;
            PDC_dgvDetails.ReadOnly = true;
            btn_PLIBankMaintRefresh_Click(sender, e);
            _MsgBox.NotifyInterface("Success", "Payment(s) has been saved!",
             frmMessageBox.NotifyInterfaceType.Information,
             frmMessageBox.NotifyInterfaceButton.OK);
        }

        public void HideLoadingPanel()
        {
            Cursor.Current = Cursors.Arrow;
        }

        public void Compute()
        {
            PDC_dgvDetails.Enabled = true;
            PDC_dgvDetails.Rows.Clear();
            //PDC_dgvDetails.DataSource = null;
            //SIMP_dgvDetails.Columns["VendorName"].ReadOnly = false;
            //DataGridViewTextBoxColumn TextCol = (DataGridViewTextBoxColumn)SIMP_dgvDetails.Columns["VendorName"];

            foreach (qryISIMP_Grid_Info item in _qryISIMP_MPSI_PaymentList)
            {
                if (string.IsNullOrEmpty(item.PaymentNumber) && string.IsNullOrWhiteSpace(item.PaymentNumber))
                {
                    PDC_dgvDetails.Rows.Add("", item.PaymentDate, item.PaymentAmount, item.CheckName, item.VendorID);
                }
                else
                {
                    PDC_dgvDetails.Rows.Add(item.PaymentNumber, item.PaymentDate, item.PaymentAmount, item.CheckName, item.VendorID);
                }
                _OriginalCheckName = item.CheckName;
            }
            ComputeTotalAmount();
        }

        //public void Do_Custom()
        //{
        //    SIMP_dgvDetails.Rows.Clear();
        //    //this.SIMP_dgvDetails[4,0] = new DataGridViewComboBoxCell();
        //    //foreach (DataGridViewColumn column in this.SIMP_dgvDetails.Columns)
        //    //{
        //    //    if (column.Name == "")
        //    //    {
        //    //        DataGridViewComboBoxColumn CmbCol = new DataGridViewComboBoxColumn();
        //    //        column.ValueType = CmbCol;
        //    //    }
        //    //    column.ValueType = typeof(DateTime);
        //    //}
        //    SIMP_dgvDetails.Columns["VendorName"].ReadOnly = false;
        //    foreach (qryISIMP_MPSI_PaymentList item in _qryISIMP_MPSI_PaymentList)
        //    {
        //        SIMP_dgvDetails.Rows.Add("", "", item.PaymentAmount, "");
        //    }
        //}

        public void SearchInvoice(string[,] filter, int[] hide)
        {

            frmLookUp f = new frmLookUp(_Utility.ToDataTable<qryPostedInvoiceList>(_qryPostedInvoiceList), "", "APV No. Look Up", filter, hide);
            switch (PDC_cmbSearchBy.Text)
            {
                case "APV No.":
                    //filter = new string[,]
                    //           {
                    //               {  "InvoiceNo",PDC_txtSearchAPVNo.Text }
                    //           };
                    f = new frmLookUp(_Utility.ToDataTable<qryPostedInvoiceList>(_qryPostedInvoiceList), "InvoiceNo", "APV Look Up");

                    break;
                case "Vendor Name":
                    f = new frmLookUp(_Utility.ToDataTable<qryPostedInvoiceList>(_qryPostedInvoiceList), "Payee", "Vendor Look Up");

                    break;
            }

            f.ShowDialog();
            if (f.Records == null)
            {
                return;
            }
            _VendorName = string.Empty;
            PanelAnimation.HideAnimation(SIMP_pnlSearchAPV);
            PanelAnimation.ShowAnimation(SIMP_pnlDetails, 365);
            SIMP_pnlDetails.Dock = DockStyle.Fill;
            PDC_txtAPVNo.Text = f.Records[0].ToString();
            PDC_txtSearchVendorName.Text = f.Records[2].ToString();
            PDC_txtTotalAPVAmount.Text = Math.Round(Convert.ToDecimal(f.Records[5]), 2).ToString();
            _VendorName = f.Records[2].ToString();
            PDC_cmbSearchBy.Enabled = false;
            PDC_cmbSearchBy.FontWeight = MetroFramework.MetroComboBoxWeight.Bold;
            SIMP_pnlTransactionInfo.Dock = DockStyle.Top;
            SIMP_pnlTransactionInfo.Height = 0;
        }

        public IList<qryPostedInvoiceList> qryPostedInvoiceList
        {
            set
            {
                _qryPostedInvoiceList = new List<qryPostedInvoiceList>();
                _qryPostedInvoiceList = value.ToList();
            }
        }

        private void SIMP_txtSearchNo_Enter(object sender, EventArgs e)
        {
            _Utility.LookUpEnter(ref sender, ref ObjLookUp);
        }

        private void SIMP_txtSearchNo_Leave(object sender, EventArgs e)
        {
            _Utility.LookUpLeave(ref sender);
        }

        private void SIMP_txtSearchNo_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                case Keys.Enter:
                    ObjLookUp = "SEARCH BY APV NO";
                    if (!BGWorker.IsBusy && ObjLookUp != null)
                    {
                        Get_PDC_Criteria();
                        _Loading = new frmLoading(this);
                        _Loading.Show();
                        Cursor.Current = Cursors.WaitCursor;
                        BGWorker.RunWorkerAsync();
                    }
                    break;
            }
        }

        private void SIMP_btnCompute_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(PDC_txtAmortAmount.Text) || string.IsNullOrEmpty(PDC_txtMonthsNo.Text))
            {
                PDC_dgvDetails.Rows.Clear();
                return;
            }

            if (!BGWorker.IsBusy && ObjLookUp != null)
            {
                ObjLookUp = "Compute";
                _qryPDCInfo = new qryPDCInfos();
                _qryPDCInfo.MonthsToPay = int.Parse(PDC_txtMonthsNo.Text);
                _qryPDCInfo.StartCheckDate = PDC_dtpCheckStartDate.Value;
                _qryPDCInfo.MonthlyAmount = Convert.ToDecimal(PDC_txtAmortAmount.Text);
                _qryPDCInfo.InvoiceNo = PDC_txtAPVNo.Text;
                _Loading = new frmLoading(this);
                _Loading.Show();
                Cursor.Current = Cursors.WaitCursor;
                BGWorker.RunWorkerAsync();
            }
        }

        private void SIMP_txtMonthsNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            _Utility.ValidateKeyPress(ref e, Utility.State.Numeric, PDC_txtMonthsNo);


        }

        private void SIMP_txtMonthsNo_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(PDC_txtMonthsNo.Text))
            {
                PDC_txtAmortAmount.Text = "";
                return;
            }

            if (int.Parse(PDC_txtMonthsNo.Text) <= 0)
            {
                _MsgBox.NotifyInterface("Invalid Input", "Months should be less than 360 and greater than 1.",
              frmMessageBox.NotifyInterfaceType.Error,
              frmMessageBox.NotifyInterfaceButton.OK);
                PDC_txtMonthsNo.Text = "";
                PDC_txtAmortAmount.Text = "";
            }
            else
            {
                ComputeAmortAmount();
            }
        }

        private void ComputeAmortAmount()
        {
            decimal _AmortMonth = 0.00M;

            _AmortMonth = Math.Round(Convert.ToDecimal(PDC_txtTotalAPVAmount.Text) / Convert.ToDecimal(PDC_txtMonthsNo.Text), 2);

            PDC_txtAmortAmount.Text = _AmortMonth.ToString();
        }

        public qryPDCInfos qrySIMPInfos
        {
            get
            {
                return _qryPDCInfo;
            }
        }

        public IList<qryISIMP_Grid_Info> qryISIMP_MPSI_PaymentList
        {
            get
            {
                return _qryISIMP_MPSI_PaymentList;
            }
            set
            {
                _qryISIMP_MPSI_PaymentList = new List<qryISIMP_Grid_Info>();
                _qryISIMP_MPSI_PaymentList = value.ToList();
            }
        }


        private void Refresh()
        {
            _Utility.Clear(SIMP_pnlByAPVNo);
            _Utility.Clear(SIMP_pnlDetails);
            PDC_dgvDetails.Enabled = true;
        }

        private void btn_PLIBankMaintRefresh_Click(object sender, EventArgs e)
        {
            _Utility.Clear(SIMP_pnlSearchAPV);
            _Utility.Clear(SIMP_pnlDetails);
            PDC_cmbSearchBy.FontWeight = MetroFramework.MetroComboBoxWeight.Regular;
            PDC_cmbSearchBy.Enabled = true;
            SIMP_btnCompute.Visible = true;
            SIMP_btnPrint.Visible = false;
            SIMP_lblRows.Text = "";
            SIMP_lblTotalPayment.Text = "";
            //if (SIMP_pnlSearchAPV.Height > 0)
            //{
            //    PanelAnimation.HideAnimation(SIMP_pnlSearchAPV);
            //}
            if (SIMP_pnlDetails.Height > 0)
            {
                SIMP_pnlDetails.Dock = DockStyle.Top;
                PanelAnimation.HideAnimation(SIMP_pnlDetails);
            }
            if (SIMP_pnlByAPVNo.Height > 0)
            {
                PanelAnimation.HideAnimation(SIMP_pnlByAPVNo);
            }
            if (SIMP_pnlByVendorName.Height > 0)
            {
                PanelAnimation.HideAnimation(SIMP_pnlByVendorName);
            }
        }

        public IList<qryVendorIDAndName> VendorList
        {
            set { _qryVendorIDAndName = value.ToList(); }
        }

        private void SIMP_dgvDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            if (PDC_dgvDetails.Rows.Count > 0)
            {
                //SIMP_dgvDetails.Rows[e.RowIndex].Cells["VendorName"].Value = _qryVendorIDAndName.Select(a => a.VendorName).FirstOrDefault();

            }

        }

        private void SIMP_dgvDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is ComboBox)
            {
                ComboBox _cmb = (ComboBox)e.Control;

                if (_cmb != null)
                {
                    _cmb.ItemHeight = 17;
                    _cmb.DropDownHeight = 150;
                    _cmb.MaxDropDownItems = 10;
                    _cmb.FlatStyle = FlatStyle.Flat;
                    _cmb.DropDownStyle = ComboBoxStyle.DropDown;
                    _cmb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                    _cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
                }
            }
            e.Control.KeyPress -= new KeyPressEventHandler(HandleCurrency);
            e.Control.Leave -= new EventHandler(TotalAmount_Leave);
            if (PDC_dgvDetails.CurrentCell.ColumnIndex == 2 && e.Control is TextBox)
            {
                //txtBaseAmount = e.Control as TextBox;
                TextBox txtAmount = (TextBox)e.Control;
                if (txtAmount != null)
                {
                    txtAmount.KeyPress += new KeyPressEventHandler(HandleCurrency);
                    txtAmount.Leave += new System.EventHandler(TotalAmount_Leave);
                    //((TextBox)e.Control).KeyPress += new KeyPressEventHandler(HandleCurrency);
                }
                //ADD ROW USING CURRENT ROW
                //DataGridViewRow rowIndex = (DataGridViewRow)SIMP_dgvDetails.Rows[SIMP_dgvDetails.CurrentRow.Index];
                //rowIndex.Cells["PaymentNo"].Value = "asfgasdasd";
            }
            //if ()
            //{

            //}
        }

        private void HandleCurrency(object sender, KeyPressEventArgs e)
        {
            TextBox _textBox = (TextBox)sender;
            _Utility.ValidateKeyPress(ref e, Utility.State.Float, _textBox);
            ComputeTotalAmount();
        }

        public void ComputeTotalAmount()
        {
            SIMP_pnlTotal.Visible = true;
            SIMP_lblTotalPayment.Text = Convert.ToString(PDC_dgvDetails.Rows.Cast<DataGridViewRow>().Sum(row => Math.Round(Convert.ToDecimal(row.Cells["PaymentAmount"].Value), 2)));
            SIMP_lblRows.Text = PDC_dgvDetails.Rows.Count.ToString();
            //decimal _TotalAmount = 0; 
            //for (int i = 0; i < SIMP_dgvDetails.Rows.Count; i++)
            //{
            //    DataGridViewRow rw = (DataGridViewRow)SIMP_dgvDetails.Rows[i];
            //    _TotalAmount += Convert.ToDecimal(rw.Cells["PaymentAmount"].Value);
            //}
            //SIMP_lblTotalPayment.Text = Convert.ToString(Math.Round(_TotalAmount, 2));
        }

        private void TotalAmount_Leave(object sender, System.EventArgs e)
        {
            //SIMP_dgvDetails.ClearSelection();
            //SIMP_dgvDetails.Refresh();
            SIMP_lblTotalPayment.Text = Convert.ToString(PDC_dgvDetails.Rows.Cast<DataGridViewRow>().Sum(row => Math.Round(Convert.ToDecimal(row.Cells["PaymentAmount"].Value), 2)));
            //if (!string.IsNullOrEmpty(txtTotalAmount.Text))
            //{
            //    decimal BaseAmnt = Convert.ToDecimal(txtTotalAmount.Text);
            //    decimal Ans = Math.Round(SIMP_dgvDetails.Rows.Cast<DataGridViewRow>().Sum(row => Convert.ToDecimal(row.Cells["PaymentAmount"].Value)), 2);
            //    SIMP_dgvDetails.CurrentRow.Cells["PaymentAmount"].Value = string.Format("{0:#,0.00}", Convert.ToDecimal(Ans));
            //    SIMP_lblTotalPayment.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(Ans));
            //}
            //else
            //{
            //    SIMP_lblTotalPayment.Text = "0.00";
            //}
        }

        public bool CheckNameAuthorization()
        {
            bool _IsAuthorize = false;
            bool _Cancel = false;
            //if (_OriginalCheckName.ToUpper() == txtAdditionalCV.Text)
            //{
            //    _IsAuthorize = true;
            //}
            //else
            //{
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

            //frmInputBox frmInputBox = new frmInputBox("Enter Debit of " + f.Records[1].ToString(),
            //                                                 ref _Controls);
            //frmInputBox.ShowDialog();1

            frmInputBox _frmInputBox = new frmInputBox("Authorization to replace the checkname", ref _Controls);
            //string Post = "all selected items?";

            //TESTING

            while (!_Cancel)
            {
                if (_frmInputBox.ShowDialog() == DialogResult.Cancel)
                {
                    if (_MsgBox.NotifyInterface("Cancelling Authorization", "Changes in check names will back to original, are you sure to cancel anyway?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                    {
                        break;
                    }
                }
                else
                {
                    _qryCNAuthorizationAccount = new qryCNAuthorizationAccount();
                    _qryCNAuthorizationAccount.UserName = _Controls[0, 1].Text;
                    _qryCNAuthorizationAccount.Password = _Encryption.Encrypt(_Controls[1, 1].Text);
                    _SIMPPresenter.AuthorizeCheckName();
                    if (_IsAuthorizedCN) //palitan ang name ng _IsAuthorized
                    {

                        //_SIMPPresenter.InsertAuthorization(); //Insert AuthorizationCheckName
                        _MsgBox.NotifyInterface("Success!", "Authorization Complete", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        //Message box for Authorization Success!
                        _IsAuthorize = true;
                        break;
                    }
                }

            }

            if (!_IsAuthorizedCN)
            {
                foreach (DataGridViewRow item in PDC_dgvDetails.Rows)
                {
                    item.Cells["CheckName"].Value = _OriginalCheckName;
                }
                _IsAuthorize = false;
            }
            return _IsAuthorize;
        }

        private void btn_PLIBankMaintSave_Click(object sender, EventArgs e)
        {
            if (PDC_dgvDetails.Rows.Count <= 0)
            {
                return;
            }

            if (_MsgBox.NotifyInterface("PDC", "Are you sure to SAVE payment(s)?",
                   frmMessageBox.NotifyInterfaceType.Question,
                   frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
            {
                GetGridData();
                ComputeTotalAmount();
                ObjLookUp = "CheckDetails";
                _Loading = new frmLoading(this);
                _Loading.Show();
                Cursor.Current = Cursors.WaitCursor;
                BGWorker.RunWorkerAsync();
            }
        }

        private void GetGridData()
        {
            _qryISIMP_MPSI_PaymentList = new List<qryISIMP_Grid_Info>();
            foreach (DataGridViewRow dgvrow in PDC_dgvDetails.Rows)
            {
                _qryISIMP_MPSI_PaymentList.Add
               (
                   new qryISIMP_Grid_Info()
                   {
                       PaymentDate = Convert.ToDateTime(dgvrow.Cells[1].Value),
                       PaymentAmount = Math.Round(Convert.ToDecimal(dgvrow.Cells[2].Value), 2),
                       CheckName = dgvrow.Cells[3].Value.ToString(),
                       VendorID = dgvrow.Cells[4].Value.ToString()
                   }
                    );
            }

            _qryPDCInfo = new qryPDCInfos();
            _qryPDCInfo.MonthsToPay = int.Parse(PDC_txtMonthsNo.Text);
            _qryPDCInfo.StartCheckDate = PDC_dtpCheckStartDate.Value;
            _qryPDCInfo.MonthlyAmount = Convert.ToDecimal(PDC_txtAmortAmount.Text);
            _qryPDCInfo.InvoiceNo = PDC_txtAPVNo.Text;
            _GridTotalAmount = Math.Round(PDC_dgvDetails.Rows.Cast<DataGridViewRow>().Sum(row => Convert.ToDecimal(row.Cells["PaymentAmount"].Value)), 2);
        }

        //}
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

        public decimal GridTotalAmount
        {
            get
            {
                return _GridTotalAmount;
            }
        }

        public bool IsCheckNameChanged
        {
            set { _IsCheckNameChanged = value; }
        }

        public qryCNAuthorizationAccount qryCNAuthorizationAccount
        {
            get
            {
                return _qryCNAuthorizationAccount;
            }
        }

        public bool IsAuthorized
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



        public string EmpCode
        {
            get { return GlobalVar.TblEmployee.EmpCode; }
        }

        public string EmpID
        {
            get { return GlobalVar.TblUser.EmpID; }
        }

        public int BGWorker_Percentage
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

        public string BGWorker_Report_Message
        {
            set { BGWorker.ReportProgress(_BG_Percentage, value); }
        }

        private void BGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            switch (ObjLookUp.ToString().ToUpper())
            {
                default:
                    _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
                    break;
            }
        }

        public string GeneratedBatchNo
        {
            get
            {
                return _BatchNo;
            }
            set
            {
                _BatchNo = value;
            }
        }

        public string GeneratedPaymentNo
        {
            get
            {
                return _GeneratedPaymentNo;
            }
            set
            {
                _GeneratedPaymentNo = value;
            }
        }

        private void SIMP_dgvDetails_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            //ComputeTotalAmount();
        }

        public string PRStat
        {
            get { return _PRStat; }
        }

        private void SIMP_btnPrint_Click(object sender, EventArgs e)
        {
            if (SIMP_btnCompute.Visible)
            {
                return;
            }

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
            //_MsgBox.NotifyInterface("Success", "Check and Voucher Report Completed!",
            //                        frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
        }


        public string PrintPaymentNoList
        {
            get { return string.Join(",", _qryISIMP_MPSI_PaymentList.Select(a => a.PaymentNumber).ToList()); }
        }

        public TblEmployee TblEmployee
        {
            get { return GlobalVar.TblEmployee; }
        }

        public RefCompany RefCompany
        {
            get { return GlobalVar.RefCompany; }
        }

        public string WindowName
        {
            get
            {
                return _WindowName;
            }
            set
            {
                _WindowName = value;
            }
        }

        public string ReportName
        {
            get
            {
                return _ReportName;
            }
            set
            {
                _ReportName = value;
            }
        }

        public string SelectionFormula
        {
            get
            {
                return _SelectionFormula;
            }
            set
            {
                _SelectionFormula = value;
            }
        }

        public DataTable FormulaFields
        {
            get
            {
                return _PrintDT;
            }
            set
            {
                _PrintDT = value;
            }
        }

        public string LookUp_LoadingMessage
        {
            set { BGWorker.ReportProgress(_LoadingValue, value); }
        }

        public int LookUp_LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        public qryPDCCriteria qryPDCCriteria
        {
            get { return _qryPDCCriteria; }
        }

        public void Get_PDC_Criteria()
        {
            _qryPDCCriteria = new qryPDCCriteria();
            _qryPDCCriteria.APVNo = PDC_txtSearchAPVNo.Text;
            _qryPDCCriteria.PayeeName = PDC_txtSearchVendorName.Text;
        }

        private void PDC_txtSearchVendorName_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.F2:
                case Keys.Enter:
                    ObjLookUp = "SEARCH BY VENDOR NAME";
                    if (!BGWorker.IsBusy && ObjLookUp != null)
                    {
                        Get_PDC_Criteria();
                        _Loading = new frmLoading(this);
                        _Loading.Show();
                        Cursor.Current = Cursors.WaitCursor;
                        BGWorker.RunWorkerAsync();
                    }
                    break;
            }
        }


        public DataTable ParameterFields
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                throw new NotImplementedException();
            }
        }

        private void TabControl_Body_SelectedIndexChanged(object sender, EventArgs e)
        {
            this._owner.Text = this.Tag.ToString() + " - " + TabControl_Body.SelectedTab.Text.ToString();
        }

        public void Show_PDC_NewTab()
        {
            this.NewTab();
            btnbk1.Visible = false;
            pnlSeperator.Visible = false;
        }

    }
}
