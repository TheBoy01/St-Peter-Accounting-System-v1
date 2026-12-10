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
using SPASv1.Forms.AR;
using SPASv1.Forms.ActionFrm;
using SPASv1.Domain.Views;
using SPASv1.Presentation.Presenters;
using SPASv1.Presentation.Interfaces;
using SPASv1.Domain.Models;

namespace SPASv1.Forms.AP
{
    public partial class pnlPLIBankMaintMainPanel : pnlSlider, IPLIBankMaintenanceView
    {
        Utility _Utility;
        private object objLookUp;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmLoading _Loading;
        private IList<qryPLIBankMaintenanceList> _qryPLIBankMaintenance_List;
        private RefBankAccount _RefBankAccount_NewEntity;
        private RefBankAccount _RefBankAccount_OldEntity;
        private string _BankAccountNumber;
        private string _BankCode;
        private bool _success;
        private bool _isSuccess;
        private bool _IsNew;
        private bool _IsUpdate;
        private bool _CanCreate;
        private bool _CanUpdate;
        private int _LoadingValue;

        private IList<RefBank> _BankList;
        private List<string> _CurrencyList;
        private List<string> _BankAccountType;
        private List<RefBankBranch> _BranchCode;
        private List<string> _PaymentType;
        private List<string> _FundTransferType;

        private frmDeleteBox _frmDeleteBox = new frmDeleteBox();

        PLIBankMaintenancePresenter _PLIBankMaintenancePresenter;

        private void pnlPLIBankMaintMainPanel_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _PLIBankMaintenancePresenter = new PLIBankMaintenancePresenter(this);
            LoadReferences();
            StartingState();
            IsStartingState_EnableControls();
            DisableFields();
        }

        public pnlPLIBankMaintMainPanel(Form owner)
            : base(owner)
        {
            InitializeComponent();
            //this.StyleManager.Update();
            MaterialSkinColorScheme.MaterialColorScheme();
        }

        public void StartingState()
        {
            BankMaintenance_cmbBank.DisplayMember = "BankName";
            BankMaintenance_cmbBank.ValueMember = "BankCode";
            BankMaintenance_cmbBank.DataSource = _BankList.Select(a => new
            {
                BankName = a.BankName,
                BankCode = a.BankCode
            }).OrderBy(x => x.BankName).ToList();
            BankMaintenance_cmbBank.SelectedIndex = -1;
            BankMaintenance_cmbCurrency.DataSource = _CurrencyList.ToList();
            BankMaintenance_cmbCurrency.SelectedIndex = -1;
            BankMaintenance_cmbBankAcctType.DataSource = _BankAccountType.ToList();
            BankMaintenance_cmbBankAcctType.SelectedIndex = -1;
            BankMaintenance_cmbBranchCode.DisplayMember = "BranchDesc";
            BankMaintenance_cmbBranchCode.ValueMember = "BranchCode"; 
            BankMaintenance_cmbBranchCode.SelectedIndex = -1;
            BankMaintenance_cmbPaymentType.DataSource = _PaymentType.ToList();
            BankMaintenance_cmbPaymentType.SelectedIndex = -1;
            BankMaintenance_cmbBankAcctType.DataSource = _BankAccountType.ToList();
            BankMaintenance_cmbBankAcctType.SelectedIndex = -1;
            BankMaintenance_cmbFundType.DataSource = _FundTransferType.ToList();
            BankMaintenance_cmbFundType.SelectedIndex = -1;

            BankMaintenance_txtAccountNo.Text = "";
            BankMaintenance_txtAcctCode.Text = "";
            BankMaintenance_txtLastUsedCheckNo.Text = "";
        }

        public void LoadReferences()
        {
            _PLIBankMaintenancePresenter.GetBankList();
            _PLIBankMaintenancePresenter.GetBankCurrencyList();
            _PLIBankMaintenancePresenter.GetBankAccountType();
            _PLIBankMaintenancePresenter.GetBankPaymentType();
            _PLIBankMaintenancePresenter.GetBankFundTransferType();
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.swipe(false);
        } 

        private void btn_PLIBankMaintLookUp_Click(object sender, EventArgs e)
        {
            if (!btn_PLIBankMaintLookUp.Enabled)
            {
                return;
            }
            if (BGWorker.IsBusy)
            {
                BGWorker.CancelAsync();
                return;
            }
            BankMaintenance_txtAccountNo.Select();
            objLookUp = "PLI BANK MAINTENANCE";
            _Loading = new frmLoading(this);
            _Loading.Show();
            _BankAccountNumber = BankMaintenance_txtAccountNo.Text.TrimStart().TrimEnd(); 
            Cursor.Current = Cursors.WaitCursor;
            BGWorker.RunWorkerAsync();
        }

        private void BankMaintenance_txtAccountNo_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                case Keys.F2:
                    btn_PLIBankMaintLookUp_Click(sender,e);
                    break;
            }
        }

        private void BGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            if (objLookUp != null && !string.IsNullOrEmpty(objLookUp.ToString()))
            {
                switch (objLookUp.ToString().ToUpper())
                {
                    case "PLI BANK MAINTENANCE":
                        {
                            _PLIBankMaintenancePresenter.GetBank_ByBankAccount();
                        }
                        break;

                    case "CREATE BANK":
                        {
                            _PLIBankMaintenancePresenter.CanCreate();
                            if (_CanCreate)
                            {
                                _PLIBankMaintenancePresenter.Create();
                            }
                        }
                        break;

                    case "UPDATE BANK":
                        {
                            _PLIBankMaintenancePresenter.CanUpdate();
                            if (_CanUpdate)
                            {
                                _PLIBankMaintenancePresenter.Update();
                            }
                        }
                        break;

                    case "DEACTIVATE BANK ACCOUNT":
                        {
                            _PLIBankMaintenancePresenter.Delete();
                        }
                        break;
                }
            }
        }

        private void BGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            switch (objLookUp.ToString().ToUpper())
            { 
                default:
                    _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
                    break;
            }
        }

        private void BGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (objLookUp != null && !string.IsNullOrEmpty(objLookUp.ToString()))
            {
                switch (objLookUp.ToString().ToUpper())
                {
                    case "PLI BANK MAINTENANCE":
                        {
                            //if (_qryPLIBankMaintenance_List.Count > 0)
                            //{
                                int[] HiddenFields = new int[] { 9,10 };
                                DataTable dt = new DataTable();
                                dt = _Utility.ToDataTable<qryPLIBankMaintenanceList>(_qryPLIBankMaintenance_List);
                                frmLookUp f = new frmLookUp(dt, "AccountNo", "Look Up Bank Info", HiddenFields);
                                f.ShowDialog();

                                if (f.Records == null)
                                {
                                    return;
                                }
                                BankMaintenance_txtAccountNo.Text = f.Records[0].ToString().TrimStart().TrimEnd();
                                BankMaintenance_cmbBank.SelectedValue = f.Records[1].ToString();
                                BankMaintenance_cmbCurrency.Text = f.Records[2].ToString();
                                BankMaintenance_cmbBankAcctType.Text = f.Records[3].ToString();
                                //BankMaintenance_TransactionType.Text = f.Records[5].ToString();
                                BankMaintenance_cmbPaymentType.Text = f.Records[5].ToString();
                                BankMaintenance_txtAcctCode.Text = f.Records[6].ToString();
                                //BankMaintenance_AcctType.Text = f.Records[8].ToString();
                                BankMaintenance_txtLastUsedCheckNo.Text = f.Records[7].ToString();
                                BankMaintenance_cmbFundType.Text = f.Records[8].ToString();
                                _BankCode = f.Records[10].ToString();
                                BankMaintenance_txtBookletSize.Value = Convert.ToInt32(f.Records[11].ToString());
                                BankMaintenance_cmbBank.SelectedValue = f.Records[10].ToString();
                                
                                _RefBankAccount_OldEntity = new RefBankAccount();
                                _RefBankAccount_OldEntity.AccountNo = f.Records[0].ToString();
                                _RefBankAccount_OldEntity.BranchCode = Convert.ToInt32(f.Records[9]);
                                _RefBankAccount_OldEntity.BankCode = f.Records[10].ToString();
                                _RefBankAccount_OldEntity.PaymentType = f.Records[5].ToString();

                                IsUpdating_EnableButtons(); 
                                _PLIBankMaintenancePresenter.GetBankBranchCode();

                                BankMaintenance_cmbBranchCode.SelectedValue = Convert.ToInt32(f.Records[9].ToString());
                                
                            //}
                        }
                        break;

                    case "CREATE BANK":
                        { 
                            if (_CanCreate)
                            {
                                _MsgBox.NotifyInterface("Bank Created Successfully","", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                            }
                        }
                        break;

                    case "UPDATE BANK":
                        {
                            if (_CanUpdate)
                            {
                                _MsgBox.NotifyInterface("Bank Updated Successfully", "", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                            }
                        }
                        break;

                    case "DEACTIVATE BANK ACCOUNT":
                        {
                            _MsgBox.NotifyInterface("Bank Deactivated Successfully", "", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        }
                        break;
                }
            }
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

        public IList<qryPLIBankMaintenanceList> qryPLIBankMaintenanceList
        {
            set 
            {
                _qryPLIBankMaintenance_List = new List<qryPLIBankMaintenanceList>();
                _qryPLIBankMaintenance_List = value.ToList(); 
            }
        }

        public string BankAccountNo
        {
            get { return _BankAccountNumber; }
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


        public List<RefBank> BankList
        {
            set 
            {
                _BankList = new List<RefBank>();
                _BankList = value.ToList(); 
            }
        }

        public List<string> CurrencyList
        {
            set 
            { 
                _CurrencyList = new List<string>();
                _CurrencyList = value.ToList(); 
            }
        }

        public List<string> BankAccountType
        {
            set 
            { 
                _BankAccountType = new List<string>();
                _BankAccountType = value.ToList(); 
            }
        }

        public List<RefBankBranch> BranchCode
        {
            set 
            {
                _BranchCode = new List<RefBankBranch>();
                _BranchCode = value.ToList();

                BankMaintenance_cmbBranchCode.DataSource = _BranchCode.Select(a => new
                {
                    BranchCode = a.BranchCode,
                    BranchDesc = a.BranchDesc
                }).OrderBy(x => x.BranchDesc).ToList();

            }
        }

        public List<string> PaymentType
        {
            set 
            {
                _PaymentType = new List<string>();
                _PaymentType = value.ToList();
            }
        }

        public List<string> FundTransferType
        {
            set 
            {
                _FundTransferType = new List<string>();
                _FundTransferType = value.ToList();
            }
        }

        public void Collect_Bank_New_Info()
        {
            _RefBankAccount_NewEntity = new RefBankAccount();
            _RefBankAccount_NewEntity.AccountNo = BankMaintenance_txtAccountNo.Text.TrimStart().TrimEnd();
            _RefBankAccount_NewEntity.LastUsedChequeNo = BankMaintenance_txtLastUsedCheckNo.Text;
            _RefBankAccount_NewEntity.BranchCode = Convert.ToInt32(BankMaintenance_cmbBranchCode.SelectedValue);
            _RefBankAccount_NewEntity.AccountType = BankMaintenance_cmbBankAcctType.Text;
            _RefBankAccount_NewEntity.BankCode = BankMaintenance_cmbBank.SelectedValue.ToString();
            _RefBankAccount_NewEntity.FundType = BankMaintenance_cmbFundType.Text;
            _RefBankAccount_NewEntity.AccountCode = BankMaintenance_txtAcctCode.Text;
            _RefBankAccount_NewEntity.PaymentType = BankMaintenance_cmbPaymentType.Text;
            _RefBankAccount_NewEntity.BookletSize = Convert.ToInt32(BankMaintenance_txtBookletSize.Value);
        }

        private void btn_PLIBankMaintSave_Click(object sender, EventArgs e)
        {
            if (BGWorker.IsBusy)
            {
                BGWorker.CancelAsync();
                return;
            }

            if (_IsNew)
            {
                objLookUp = "CREATE BANK";
                Collect_Bank_New_Info();
                _Loading = new frmLoading(this);
                _Loading.Show(); 
                Cursor.Current = Cursors.WaitCursor;
                BGWorker.RunWorkerAsync(); 
               
                return;
            }

            if (_IsUpdate)
            {
                objLookUp = "UPDATE BANK";
                Collect_Bank_New_Info();
                _Loading = new frmLoading(this);
                _Loading.Show();
                Cursor.Current = Cursors.WaitCursor;
                BGWorker.RunWorkerAsync();

                return;
            } 
        }

        public TblEmployee TblEmployee
        {
            get { return GlobalVar.TblEmployee; }
        }

        public RefCompany RefCompany
        {
            get { return GlobalVar.RefCompany; }
        }

        public bool CanCreate
        {
            set { _CanCreate = value; }
        }

        public RefBankAccount NewBankInfo
        {
            get { return _RefBankAccount_NewEntity; }
        }
         
        public RefBankAccount OldBankInfo
        {
            get { return _RefBankAccount_OldEntity; }
        }

        private void btn_PLIBankMaintDelete_Click(object sender, EventArgs e)
        {
            if (BGWorker.IsBusy)
            {
                BGWorker.CancelAsync();
                return;
            }
            if (_MsgBox.NotifyInterface("DEACTIVATE", "Are you sure to DEACTIVATE this Bank Account No.?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
            {
                string Delete = "Bank Account No: " + BankMaintenance_txtAccountNo.Text.TrimStart().TrimEnd();
                _frmDeleteBox = new frmDeleteBox();
                //if (_frmDeleteBox.ShowConfirmDialog(ref Delete, frmDeleteBox.InputDialogType.Delete) == DialogResult.Yes)
                //{
                    objLookUp = "DEACTIVATE BANK ACCOUNT";
                    Collect_Bank_New_Info();
                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    Cursor.Current = Cursors.WaitCursor;
                    BGWorker.RunWorkerAsync();
                    btn_PLIBankMaintRefresh_Click(sender,e);
                //}
            }
        }

        public void DisableFields()
        {
            BankMaintenance_cmbBank.Enabled = false;
            BankMaintenance_cmbBank.BackColor = SystemColors.ControlLight;
            BankMaintenance_cmbCurrency.Enabled = false;
            BankMaintenance_cmbCurrency.BackColor = SystemColors.ControlLight;
            BankMaintenance_cmbBankAcctType.Enabled = false;
            BankMaintenance_cmbBankAcctType.BackColor = SystemColors.ControlLight;
            BankMaintenance_cmbBranchCode.Enabled = false;
            BankMaintenance_cmbBranchCode.BackColor = SystemColors.ControlLight;
            BankMaintenance_cmbPaymentType.Enabled = false;
            BankMaintenance_cmbPaymentType.BackColor = SystemColors.ControlLight;
            BankMaintenance_txtAcctCode.ReadOnly = true;
            BankMaintenance_txtAcctCode.BackColor = SystemColors.ControlLight;
            BankMaintenance_txtLastUsedCheckNo.ReadOnly = true;
            BankMaintenance_txtLastUsedCheckNo.BackColor = SystemColors.ControlLight;
            BankMaintenance_txtBookletSize.Enabled = false;
            BankMaintenance_txtBookletSize.BackColor = SystemColors.ControlLight;
        }

        public void EnableFields()
        {
            BankMaintenance_cmbBank.Enabled = true;
            BankMaintenance_cmbBank.BackColor = SystemColors.ControlLightLight;
            BankMaintenance_cmbCurrency.Enabled = true;
            BankMaintenance_cmbCurrency.BackColor = SystemColors.ControlLightLight;
            BankMaintenance_cmbBankAcctType.Enabled = true;
            BankMaintenance_cmbBankAcctType.BackColor = SystemColors.ControlLightLight;
            BankMaintenance_cmbBranchCode.Enabled = true;
            BankMaintenance_cmbBranchCode.BackColor = SystemColors.ControlLightLight;
            BankMaintenance_cmbPaymentType.Enabled = true;
            BankMaintenance_cmbPaymentType.BackColor = SystemColors.ControlLightLight;
            BankMaintenance_txtAcctCode.ReadOnly = false;
            BankMaintenance_txtAcctCode.BackColor = SystemColors.ControlLightLight;
            BankMaintenance_txtLastUsedCheckNo.ReadOnly = false;
            BankMaintenance_txtLastUsedCheckNo.BackColor = SystemColors.ControlLightLight;
            BankMaintenance_cmbFundType.Enabled = true;
            BankMaintenance_cmbFundType.BackColor = SystemColors.ControlLightLight;
            BankMaintenance_txtBookletSize.Enabled = true;
            BankMaintenance_txtBookletSize.BackColor = SystemColors.ControlLightLight;
        }

        public void IsUpdating_EnableButtons()
        {
            btn_PLIBankMaintAdd.Enabled = false;
            btn_PLIBankMaintRefresh.Enabled = true;
            btn_PLIBankMaintEdit.Enabled = true;
            btn_PLIBankMaintDelete.Enabled = true;
            //btn_PLIBankMaintSave.Enabled = true;
            btn_PLIBankMaintLookUp.Enabled = true;
            btn_PLIBankMaintClear.Enabled = true;
            DisableFields();
        }

        public void IsNew_EnableButtons()
        {
            btn_PLIBankMaintAdd.Enabled = false;
            btn_PLIBankMaintRefresh.Enabled = true;
            btn_PLIBankMaintEdit.Enabled = false;
            btn_PLIBankMaintDelete.Enabled = false;
            btn_PLIBankMaintSave.Enabled = true;
            btn_PLIBankMaintLookUp.Enabled = false;
            btn_PLIBankMaintClear.Enabled = true;
        }

        public void IsStartingState_EnableControls()
        {
            btn_PLIBankMaintAdd.Enabled = true;
            btn_PLIBankMaintRefresh.Enabled = false;
            btn_PLIBankMaintEdit.Enabled = false;
            btn_PLIBankMaintDelete.Enabled = false;
            btn_PLIBankMaintSave.Enabled = false;
            btn_PLIBankMaintLookUp.Enabled = true;
            btn_PLIBankMaintClear.Enabled = false;
            StartingState();
            DisableFields();
        }

        private void btn_PLIBankMaintRefresh_Click(object sender, EventArgs e)
        {
            IsStartingState_EnableControls();
        }

        private void btn_PLIBankMaintAdd_Click(object sender, EventArgs e)
        {
            IsNew_EnableButtons();
            EnableFields();
            _IsNew = true;
            _IsUpdate = false;
        }

        private void btn_PLIBankMaintEdit_Click(object sender, EventArgs e)
        {
            _IsNew = false;
            _IsUpdate = true;
            btn_PLIBankMaintAdd.Enabled = false;
            btn_PLIBankMaintRefresh.Enabled = true;
            btn_PLIBankMaintEdit.Enabled = false;
            btn_PLIBankMaintDelete.Enabled = false;
            btn_PLIBankMaintSave.Enabled = true;
            btn_PLIBankMaintLookUp.Enabled = false;
            btn_PLIBankMaintClear.Enabled = true;
            EnableFields();
        }

        private void btn_PLIBankMaintClear_Click(object sender, EventArgs e)
        {
            StartingState();
        } 

        public void Show_Bank_NewTab()
        {
            this.NewTab();
            btnbk1.Visible = false;
            pnlSeperator.Visible = false;
        }

        public string BankCode
        {
            get { return _BankCode; }
        }

        private void BankMaintenance_cmbBankAcctType_SelectionChangeCommitted(object sender, EventArgs e)
        {
 
        } 

        private void BankMaintenance_cmbBank_SelectionChangeCommitted(object sender, EventArgs e)
        {
            _BankCode = BankMaintenance_cmbBank.SelectedValue.ToString();
            _PLIBankMaintenancePresenter.GetBankBranchCode();
        }


        public bool CanUpdate
        {
            set { _CanUpdate = value; }
        }
    }
}
