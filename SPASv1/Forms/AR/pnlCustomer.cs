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
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenters;
using SPASv1.Forms.ActionFrm;
using SPASv1.Domain.Views;

namespace SPASv1.Forms.AR
{
    public partial class pnlCustomer : pnlSlider, IpnlCustomer
    {
        #region Variables

        private Utility _utility;
        private TblCustomer _TblCustomer;
        private Form _owner;
        private String _Task;
        private String _SelectedID;
        private pnlCustomerPresenter _pnlCustomerPresenter;
        private bool _isSuccess;
        private bool _NewCust;
        private bool _EditCust;
        private frmDeleteBox _ConfirmDialog = new frmDeleteBox();
        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmLoading _Loading;
        private frmLookUp _Lookup;
        private IList<Domain.Models.TblCustomer> _ListTblCustomer;
        private IList<RefBranch> _ListRefBranch;
        private int _LoadingValue;
        private bool _CanDoTask;
        private IList<qryAccountCodes> _ListDepartment;

        #endregion

        public pnlCustomer(Form owner) : base (owner)
        {
            InitializeComponent();
            MaterialSkinColorScheme.MaterialColorScheme();
            _owner = owner;
            _utility = new Utility();
            _pnlCustomerPresenter = new pnlCustomerPresenter(this);

            this.DefaultDisplay();
            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;
        }

        #region Function

        private void DefaultDisplay()
        {
            _NewCust = false;
            _EditCust = false;
            _Task = String.Empty;
            _utility.Clear(pnl_BasicInfo);

            pnl_BasicInfo.Enabled = false;
            txt_CustomerID.ShowButton = false;

            this.EnableButtons(String.Empty);
        }

        private void NewCustomer()
        {
            _NewCust = true;
            _EditCust = false;
            _Task = "NEW CUSTOMER";
            _utility.Clear(pnl_BasicInfo);

            pnl_BasicInfo.Enabled = true;
            txt_CustomerID.ShowButton = true;

            this.EnableButtons("NEW");
        }

        private void EditCustomer()
        {
            _NewCust = false;
            _EditCust = true;
            _Task = "EDIT CUSTOMER";

            pnl_BasicInfo.Enabled = true;
            txt_CustomerID.ShowButton = false;

            this.EnableButtons("EDIT");
        }

        private void DeleteCustomer()
        {
            _Task = "DELETE CUSTOMER";

            _TblCustomer = new TblCustomer
            {
                CustomerID = txt_CustomerID.Text,
                Lastname = txt_CustomerLN.Text,
                Firstname = txt_CustomerFN.Text,
                Middlename = txt_CustomerMN.Text,
                CompanyName = txt_CustomerCode.Text,
                BranchCode = txt_CustomerBranch.Text,
                EditUser = GlobalVar.TblUser.EmpCode,
                EditDate = DateTime.Now
            };

            this.UseBackgroundWorker();
        }

        private void LoadCustomer(String ID)
        {
                _NewCust = false;
                _EditCust = false;
                _Task = "LOAD CUSTOMER";
                _TblCustomer = new TblCustomer { CustomerID = ID };
                txt_CustomerID.ShowButton = false;

                this.UseBackgroundWorker();
        }

        private void SaveCustomer()
        {
            _TblCustomer = new TblCustomer
            {
                CustomerID = txt_CustomerID.Text,
                Lastname = txt_CustomerLN.Text,
                Firstname = txt_CustomerFN.Text,
                Middlename = txt_CustomerMN.Text,
                CompanyName = txt_CustomerCode.Text,
                BranchCode = txt_CustomerBranch.Text,
                Active = true,
                AuditUser = GlobalVar.TblUser.EmpCode,
                AuditDate = DateTime.Now,
                EditUser = GlobalVar.TblUser.EmpCode,
                EditDate = DateTime.Now
            };

            this.UseBackgroundWorker();
        }

        private void EnableButtons(String function)
        {
            switch (function.ToUpper())
            {
                case "NEW":
                case "EDIT":
                    btn_CustomerOptAdd.Enabled = false;
                    btn_CustomerOptEdit.Enabled = false;
                    btn_CustomerOptDelete.Enabled = false;
                    btn_CustomerOptSave.Enabled = true; 
                    break;

                case "LOAD":
                    btn_CustomerOptAdd.Enabled = true;
                    btn_CustomerOptEdit.Enabled = true;
                    btn_CustomerOptDelete.Enabled = true;
                    btn_CustomerOptSave.Enabled = false; 
                    break;

                default :
                    btn_CustomerOptAdd.Enabled = true;
                    btn_CustomerOptEdit.Enabled = false;
                    btn_CustomerOptDelete.Enabled = false;
                    btn_CustomerOptSave.Enabled = false; 
                    break;
            }
        }

        private void UseBackgroundWorker()
        {
            _Loading = new frmLoading(this);
            _Loading.Show();

            backgroundWorker1.RunWorkerAsync();
        }

        #endregion

        #region Rule

        private Boolean CanLoad()
        {
            if (_NewCust)
            {
                if (_MsgBox.NotifyInterface("Customer | NEW", "You are currently creating new customer.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            if (_EditCust)
            {
                if (_MsgBox.NotifyInterface("Customer | EDIT", "You are currently editing.\nCancel editing ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            return true;
        }

        private Boolean CanCreate()
        {
            if (_EditCust)
            {
                if (_MsgBox.NotifyInterface("Customer | EDIT", "You are currently editing.\nCancel editing ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            return true;
        }

        private Boolean CanEdit()
        {
            if (_NewCust)
            {
                if (_MsgBox.NotifyInterface("Customer | NEW", "You are currently creating new customer.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            _pnlCustomerPresenter.CanDoTask("EDIT");

            if (_CanDoTask != true)
            {
                return false;
            }

            return true;
        }

        private Boolean CanDelete()
        {
            if (_NewCust)
            {
                _MsgBox.NotifyInterface("Customer | NEW", "You are currently creating new customer.\nInvalid action.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_EditCust)
            {
                _MsgBox.NotifyInterface("Customer | EDIT", "You are currently editing.\nInvalid action.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _SelectedID = txt_CustomerID.Text;
            _pnlCustomerPresenter.CanDoTask("DELETE");

            if (_CanDoTask != true)
            {
                return false;
            }

            if (_ConfirmDialog.ShowConfirmDialog(ref _SelectedID, frmDeleteBox.InputDialogType.Delete) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanSave()
        {
            _TblCustomer = new TblCustomer
            {
                CustomerID = txt_CustomerID.Text,
                Lastname = txt_CustomerLN.Text,
                Firstname = txt_CustomerFN.Text,
                Middlename = txt_CustomerMN.Text,
                CompanyName = txt_CustomerCode.Text,
                BranchCode = txt_CustomerBranch.Text,
                Active = true,
                AuditUser = GlobalVar.TblUser.EmpCode,
                AuditDate = DateTime.Now,
                EditUser = GlobalVar.TblUser.EmpCode,
                EditDate = DateTime.Now
            };

            _pnlCustomerPresenter.CanDoTask("SAVE");

            if (_CanDoTask != true)
            {
                return false;
            }

            if (_MsgBox.NotifyInterface("Customer | SAVE", "Customer will be saved.\nDo you want to continue ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        #endregion

        #region IpnlCustomer

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(e.Message))
            {
                switch (e.Success)
                {
                    case true: _MsgBox.NotifyInterface("CUSTOMER", e.Message, frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        break;

                    case false: _MsgBox.NotifyInterface("CUSTOMER | ERROR", e.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                        break;
                }
            }

            _isSuccess = e.Success;
        }

        public TblCustomer TblCustomer
        {
            get { return _TblCustomer; }

            set { _TblCustomer = value; }
        }

        public IList<TblCustomer> ListTblCustomer
        {
            set { _ListTblCustomer = value; }
        }

        public IList<RefBranch> ListRefBranch
        {
            set { _ListRefBranch = value; }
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

        public bool CanDoTask
        {
            set { _CanDoTask = value; }
        }

        #endregion

        #region Method

        private void pnlCustomer_Load(object sender, EventArgs e)
        {
            
        }

        private void btn_CustomerHeaderBack_Click(object sender, EventArgs e)
        {
            if (this.CanLoad())
            {
                this.swipe(false);
            }
        }

        private void btn_CustomerOptSearch_Click(object sender, EventArgs e)
        {
            _pnlCustomerPresenter.LoadAllCustomer();
            _Lookup = new frmLookUp(_utility.ToDataTable<TblCustomer>(_ListTblCustomer), "", "Customer Look Up", new int[] { 6, 7, 8, 9, 10 });
            _Lookup.ShowDialog();

            if (_Lookup.getSelectedRow() != null)
            {
                if (this.CanLoad())
                {
                    this.LoadCustomer(_Lookup.getSelectedRow().Cells["CustomerID"].Value.ToString());
                }
            }
        }

        private void btn_CustomerOptAdd_Click(object sender, EventArgs e)
        {
            if (this.CanCreate())
            {
                this.NewCustomer();
            }
        }

        private void btn_CustomerOptEdit_Click(object sender, EventArgs e)
        {
            if (this.CanEdit())
            {
                this.EditCustomer();
            }
        }

        private void btn_CustomerOptDelete_Click(object sender, EventArgs e)
        {
            if (this.CanDelete())
            {
                this.DeleteCustomer();
            }
        }

        private void btn_CustomerOptSave_Click(object sender, EventArgs e)
        {
            if (this.CanSave())
            {
                this.SaveCustomer();
            }
        }

        private void txt_CustomerBranch_ButtonClick(object sender, EventArgs e)
        {
            this.txt_CustomerBranch_KeyDown(sender, new KeyEventArgs(Keys.F2));
        }

        private void txt_CustomerBranch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.F2))
            {
                _pnlCustomerPresenter.LoadBranch();
                _Lookup = new frmLookUp(_utility.ToDataTable<qryAccountCodes>(_ListDepartment), "", "Department Look Up", new int[] { 0, 4, 6, 7, 9 });
                _Lookup.ShowDialog();

                if (_Lookup.getSelectedRow() != null)
                {
                    txt_CustomerBranch.Text = _Lookup.getSelectedRow().Cells["DeptCode"].Value.ToString();
                }
            }
        }

        #endregion
        
        #region Backgroundworker

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_Task.ToUpper())
            {
                case "LOAD CUSTOMER": _pnlCustomerPresenter.LoadCustomer(); break;

                case "NEW CUSTOMER": _pnlCustomerPresenter.InsertCustomer(); break;

                case "EDIT CUSTOMER": _pnlCustomerPresenter.EditCustomer(); break;

                case "DELETE CUSTOMER": _pnlCustomerPresenter.DeleteCustomer(); break;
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
                switch (_Task.ToUpper())
                {
                    case "NEW CUSTOMER":
                    case "EDIT CUSTOMER": this.LoadCustomer(_TblCustomer.CustomerID); break;

                    case "DELETE CUSTOMER": this.DefaultDisplay(); break;

                    case "LOAD CUSTOMER":

                        this.EnableButtons("LOAD");
                        pnl_BasicInfo.Enabled = false;

                        txt_CustomerID.Text = _TblCustomer.CustomerID;
                        txt_CustomerLN.Text = _TblCustomer.Lastname;
                        txt_CustomerFN.Text = _TblCustomer.Firstname;
                        txt_CustomerMN.Text = _TblCustomer.Middlename;
                        txt_CustomerCode.Text = _TblCustomer.CompanyName;
                        txt_CustomerBranch.Text = _TblCustomer.BranchCode;
                        break;
                }
            }
        }

        #endregion

        private void txt_CustomerID_ButtonClick(object sender, EventArgs e)
        {
            _pnlCustomerPresenter.LoadVendorEmployee();
            _Lookup = new frmLookUp(_utility.ToDataTable<TblCustomer>(_ListTblCustomer), "", "Customer Look Up", new int[] { 6, 7, 8, 9, 10 });
            _Lookup.ShowDialog();

            if (_Lookup.getSelectedRow() != null)
            {
                txt_CustomerID.Text = _Lookup.getSelectedRow().Cells["CustomerID"].Value.ToString();
                txt_CustomerLN.Text = _Lookup.getSelectedRow().Cells["Lastname"].Value.ToString();
                txt_CustomerFN.Text = _Lookup.getSelectedRow().Cells["Firstname"].Value.ToString();
                txt_CustomerMN.Text = _Lookup.getSelectedRow().Cells["Middlename"].Value.ToString();
                txt_CustomerBranch.Text = _Lookup.getSelectedRow().Cells["CompanyName"].Value.ToString();
                txt_CustomerBranch.Text = _Lookup.getSelectedRow().Cells["BranchCode"].Value.ToString();
            }
        }


        public IList<qryAccountCodes> ListDepartment
        {
            set { _ListDepartment = value; }
        }
    }
}
