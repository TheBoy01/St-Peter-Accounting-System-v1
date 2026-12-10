using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetroFramework.Forms;
using MetroPanelSlide.Forms.AR;
using SPASv1.Presentation.Interfaces;
using MetroFramework;
using SPASv1.Presentation.Presenters;
using SPASv1.Domain.Models;
using System.IO;
using SPASv1.Utilities;
using Transitions;
using SPASv1.Forms;
using SPASv1.Forms.AP;
using SPASv1.Panels;
using SPASv1.Forms.AR;
using MetroPanelSlide.Panels;
using SPASv1.Forms.ActionFrm;
using SPASv1.Domain.LookUps;
using Uploadingv5.Repository.Connection;

namespace MetroPanelSlide
{
    public partial class MainForm : MetroForm, ICompanyView
    {
        #region Declarations

        private Utility _utility;
        private Encryption _Encryption;
        private bool isSuccess;
        private IList<SPASv1.Domain.Models.RefCompany> _RefCompanyList;
        private MainPresenter _MainPresenter;
        private SPASv1.Domain.Models.TblPerson _tblPerson;
        private bool _conn;
        private System.Windows.Forms.DialogResult _result;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmNewTab _NewTab;
        private frmChangePass _ChangePass;
        private frmLoading _Loading;
        private string _TransactionRefType;
        private List<string> _UserListModules;
        private string _DesiredPass;
        private int _LoadingValue;
        private bool _Logout;
        private bool _BtnExit;
        private IList<TblCompanyAccess> _TblCompanyAccess;
        private IList<vwDashboard> _vwDashboard;
        private IList<TblDashboardAccess> _TblDashboardAccessList;

        #endregion

        #region Constructors
        public MainForm()
        {
            InitializeComponent();
            _utility = new Utility();
            dgv_PopDashDetails.AutoGenerateColumns = false;
             
            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;
        }
        #endregion

        #region Private Methods

        private void MainForm_Load(object sender, EventArgs e)
        {
            _Logout = false;
            _BtnExit = false;
            pShortCut.Height = 0;
            panelSettings.Width = 0;
            pnl_PopDashBody.Width = 0;
            btnShortCut.Visible = false;
            MainTabControl.TabPages.Remove(tab_Dashboard);
            MainTabControl.TabPages.Remove(tab_Home);
            lblUser.Text = GlobalVar.TblEmployee.FirstName + "!";
            _conn = false;
            MainTabControl.SelectedTab = tab_Connection;
            _MainPresenter = new MainPresenter(this);
            _MainPresenter.readRefCompanyList();
            _MainPresenter.readCompanyAccessByEmpCode();
            _MainPresenter.readDashboardAccess();
            _Encryption = new Encryption();

            this.displayList(_RefCompanyList);

            pnl_FormOptions.Location = new Point(this.Width - pnl_FormOptions.Width, 5);
            btn_Settings.Location = new Point(pnl_GLTabSelector.Width - (btn_Settings.Width + 10),(pnl_GLTabSelector.Height / 2) - (btn_Settings.Height / 2));
            pnl_CompanyBody.Location = new Point(((tab_Connection.Width / 2) - (pnl_CompanyBody.Width / 2)), ((tab_Connection.Height / 2) - (pnl_CompanyBody.Height / 2)));
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!_Logout && !_BtnExit)
            {
                if (_MsgBox.NotifyInterface("Closing SPAS", "Are you sure to close SPAS?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.No)
                {
                    e.Cancel = true;
                }
            }
        }

        private void btn_Minimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btn_Exit_Click(object sender, EventArgs e)
        {
            if (_MsgBox.NotifyInterface("Closing SPAS", "Are you sure to close SPAS?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
            {
                _BtnExit = true;
                Application.Exit();
            }
        }

        private void MyConnection_btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(MyConnection_cmbCompanyList.Text) || !CheckCompanyAccess())
                {
                    _MsgBox.NotifyInterface("COMPANY | CONNECTION", "You must select a company to proceed.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                    return;
                }
                //if (_MsgBox.NotifyInterface("HOME | CONNECTION", "Connect to " + MyConnection_cmbCompanyList.Text + "?", 
                //    frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == System.Windows.Forms.DialogResult.Yes)
                //{
                GlobalVar.RefCompany = _RefCompanyList.Where(a => a.CompanyName == MyConnection_cmbCompanyList.Text).SingleOrDefault(); //listComp.SelectedItems[0].Text
                Utility.updateConfigFile(_RefCompanyList.Where(a => a.CompanyName == MyConnection_cmbCompanyList.Text).Select(a => a.CompanyCode).SingleOrDefault());
                lblConn.Text = MyConnection_cmbCompanyList.Text;
                _conn = true;
                btn_SettingsDC.Text = "Disconnect";
                btn_SettingsDC.Enabled = _conn;

                //_MsgBox.NotifyInterface("HOME | CONNECTION", "Connected Successfully.", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);

                _utility.CreateSPASReportFolder();

                MainTabControl.TabPages.Insert(1, tab_Dashboard);
                MainTabControl.TabPages.Insert(2, tab_Home);
                MainTabControl.SelectedIndex = 1;
                MainTabControl.TabPages.Remove(tab_Connection);

                this.CheckCompanyCode();
                _MainPresenter.GetUserAccessByEmpCode(); 
            }
            catch (Exception)
            {
                _MsgBox.NotifyInterface("OOPS..", "Choose your company to connect.", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
            }
        }

        private void MyConnection_btnConnect_MouseEnter(object sender, EventArgs e)
        {
            MyConnection_btnConnect.ForeColor = Color.White;
        }

        private void MyConnection_btnConnect_MouseLeave(object sender, EventArgs e)
        {
            MyConnection_btnConnect.ForeColor = Color.FromArgb(243, 119, 53);
        }

        private void MainTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.Text = MainTabControl.SelectedTab.Tag.ToString();
            this.PopDetailsShow(false, new Point(0, 0));

            if (MainTabControl.SelectedTab == tab_Connection)
            {
                btnShortCut.Visible = false;
            }
            else
            {
                btnShortCut.Visible = true;
            }

            if (MainTabControl.SelectedTab == tab_Dashboard)
            {
                pnl_Transactions.Width = tab_Dashboard.Width / 2;
                pnl_TransactionsToday.Height = pnl_Transactions.Height / 2;
                this.LoadDashboard();
            }

            if (MainTabControl.SelectedTab == tab_Home)
            {
                pnl_MainMenu.Location = new Point(((tab_Home.Width / 2) - (pnl_MainMenu.Width / 2)), ((tab_Home.Height / 2) - (pnl_MainMenu.Height / 2)));
            }
        }

        #region Settings

        private void btnSettings_Click(object sender, EventArgs e)
        {
            Transition _transasition = new Transitions.Transition(new TransitionType_EaseInEaseOut(500));
            _transasition.add(panelSettings, "Width", 200);
            _transasition.run();
            btn_SettingsDC.Enabled = _conn;
        }

        private void btn_SettingsBack_Click(object sender, EventArgs e)
        {
            Transition _transasition = new Transitions.Transition(new TransitionType_EaseInEaseOut(500));
            _transasition.add(panelSettings, "Width", 0);
            _transasition.run();
        }

        private void btn_SettingsDC_Click(object sender, EventArgs e)
        {
            this.btn_SettingsBack_Click(sender, e);
            this.panelEx2_Click(null, null);
            _conn = false;
            lblConn.Text = "Not Connected";

            if (_conn == false)
            {
                MainTabSelector.BaseTabControl = null;
                MainTabControl.TabPages.Insert(0, tab_Connection);
                MainTabSelector.BaseTabControl = MainTabControl;
                MainTabControl.TabPages.Remove(tab_Dashboard);
                MainTabControl.TabPages.Remove(tab_Home);
                MainTabControl.SelectedTab = tab_Connection;

                for (int i = 0; i < Application.OpenForms.Count; i++)
                {
                    if (Application.OpenForms[i].Name == "frmNewTab")
                    {
                        Application.OpenForms[i].Close();
                        i--;
                    }
                }
            }
        }

        private void btn_SettingsUpdatePass_Click(object sender, EventArgs e)
        {
            _ChangePass = new frmChangePass();

            if (_ChangePass.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                _DesiredPass = _Encryption.Encrypt(_ChangePass.getNewPass());
                _MainPresenter.UpdatePassword();

                if (isSuccess)
                {
                    GlobalVar.TblUser.UserPassword = _DesiredPass;
                }
            }
        }

        private void btn_SettingsLogOut_Click(object sender, EventArgs e)
        {
            _result = _MsgBox.NotifyInterface("HOME | LOGGING OUT", GlobalVar.TblEmployee.FirstName + ", Continue Logging Out?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo);

            if (_result == System.Windows.Forms.DialogResult.Yes)
            {
                _Logout = true;
                frmLogIn f = new frmLogIn();
                f.Show();
                for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
                {
                    if (Application.OpenForms[i].Name != "frmLogIn")
                        Application.OpenForms[i].Hide();
                }
            }
        }

        #endregion

        #region Modules

        private void btn_Modules_Click(object sender, EventArgs e)
        {
            pnlSlider _f = new pnlSlider(this);
            Control _control = (Control)sender;

            if (_conn == true)
            {
                if (CanAccessModule(_control.Tag.ToString()))
                {
                    switch (_control.Tag.ToString().ToUpper())
                    {
                        case "PAYMENT REQUEST": _f = new pnlPaymentRequest(this); break;

                        case "INVOICE": _f = new pnlInvoice(this); break;

                        case "PAYMENT": _f = new pnlPaymentSelection(this); break;

                        case "COLLECTION": _f = new pnlCollection(this); break;

                        case "AR": _f = new pnlProduction(this); break;

                        case "CMDM": _f = new pnlCMDM(this); break;

                        case "JV": _f = new pnlJV(this); break;

                        case "REPORT": _f = new pnlReports(this); break;

                        case "BANK RECON": _f = new pnlBankRecon(this); break;

                        case "MAINTENANCE": _f = new pnlMaintenance(this); break;

                        default: break;
                    }

                    //this.disableModule(((Button)_control), _f, _control.Tag.ToString());

                    ((Button)_control).Enabled = false;
                    _f.Closed += _pnlone_Closed;
                    _f.Shown += _pnlone_Shown;
                    _f.swipe(true);
                }
            }
            else
            {
                _MsgBox.NotifyInterface("HOME | CONNECTION ERROR", "Unable to connect. Please select a company.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            }
        }

        private void btnShortCut_MouseHover(object sender, EventArgs e)
        {
            if (_conn == true)
            {
                Transition _transasition = new Transitions.Transition(new TransitionType_EaseInEaseOut(500));
                _transasition.add(pShortCut, "Height", 68);
                _transasition.run();
            }
        }

        private void panelEx2_Click(object sender, EventArgs e)
        {
            if (_conn == true)
            {
                Transition _transasition = new Transitions.Transition(new TransitionType_EaseInEaseOut(500));
                _transasition.add(pShortCut, "Height", 0);
                _transasition.run();
            }
        }

        private void OpenInNewTab(object sender, EventArgs e)
        {
            if (_conn == true)
            {
                _NewTab = new frmNewTab();
                Control _control = (Control)sender;

                if (CanAccessModule(_control.Tag.ToString().ToUpper()))
                {
                    switch (_control.Tag.ToString().ToUpper())
                    {
                        case "PAYMENT REQUEST": _NewTab.ShowPaymentRequest(""); break;

                        case "INVOICE": _NewTab.ShowAPV("", "NEW TAB"); break;

                        case "PAYMENT": MainMenuStrip.Items.Clear();
                                        MainMenuStrip.Items.Add(Context_PDC);
                                        MainMenuStrip.Items.Add(Context_Payment);
                                        MainMenuStrip.Items.Add(Context_PaymentMaintenance);
                                        this.ShowContextMenu(sender);
                                        break;

                        case "AR": _NewTab.ShowAR(null, true, false); break;

                        case "COLLECTION": _NewTab.ShowCollection(String.Empty, false); break;

                        case "CMDM": _NewTab.ShowCMDM(String.Empty, false); break;

                        case "JV": _NewTab.ShowJV(String.Empty, false); break;

                        case "REPORT": MainMenuStrip.Items.Clear();
                                       MainMenuStrip.Items.Add(Context_CheckCutting);
                                       MainMenuStrip.Items.Add(Context_BIR);
                                       MainMenuStrip.Items.Add(Context_Transmittal);
                                       MainMenuStrip.Items.Add(Context_Advances);
                                       MainMenuStrip.Items.Add(Context_TF);
                                       MainMenuStrip.Items.Add(Context_GL);
                                       this.ShowContextMenu(sender);
                                       break;

                        case "MAINTENANCE": MainMenuStrip.Items.Clear();
                                            MainMenuStrip.Items.Add(Context_Vendor);
                                            MainMenuStrip.Items.Add(Context_COA);
                                            MainMenuStrip.Items.Add(Context_BankMaintenance);
                                            MainMenuStrip.Items.Add(Context_AssignCheckNo);
                                            MainMenuStrip.Items.Add(Context_Customer);
                                            this.ShowContextMenu(sender);
                                            break;
                    }
                }
            }
            else
            {
                _MsgBox.NotifyInterface("HOME | CONNECTION ERROR", "Unable to connect. Please select a company.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            }
        }

        private void ShowContextMenu(object sender)
        {
            Button btnSender = (Button)sender;
            Point ptLowerLeft = new Point(0, btnSender.Height);
            ptLowerLeft = btnSender.PointToScreen(ptLowerLeft);
            MainMenuStrip.Show(ptLowerLeft);
        }

        private void ContextItemClick(object sender, EventArgs e)
        {
            //_NewTab = new frmNewTab();

            switch (((ToolStripMenuItem)sender).Tag.ToString().ToUpper())
            {
                case "PAYMENT": _NewTab.ShowPayment(""); break;

                case "PDC": _NewTab.ShowPDC(); break;

                case "PAYMENT MAINTENANCE": _NewTab.ShowPaymentMaintenance(); break;

                case "CHECK": break;

                case "TRANSMITTAL": break;

                case "CMDM": _NewTab.ShowCMDMReport(); break;

                case "GL": _NewTab.ShowGL(); break;

                case "VENDOR": _NewTab.ShowVendor(); break;

                case "COA": _NewTab.ShowCOA(); break;

                case "BANK": _NewTab.ShowBankmaintenance(); break;

                case "CUSTOMER": break;
            }
        }

        #endregion

        #endregion

        #region Interface

        public SPASv1.Domain.Models.TblPerson TblPerson
        {
            set { _tblPerson = value; }
        }

        public void GetMessage(object sender, SPASv1.Presentation.Presenter.ChangeEventArgs e)
        {
            if (e.Success == false)
            {
                _MsgBox.NotifyInterface(this.Text, e.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            }
            else
            {
                _MsgBox.NotifyInterface(this.Text, e.Message, frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
            }
            isSuccess = e.Success;
        }

        public IList<SPASv1.Domain.Models.RefCompany> RefCompanyList
        {
            get
            {
                return _RefCompanyList;
            }
            set
            {
                _RefCompanyList = value;
            }
        }

        public IList<qryDashboard> ListForProcess
        {
            set { this.CreateBoxes(value); }
        }

        public IList<SPASv1.Domain.LookUps.qryDashboard> ListDashboardToday
        {
            set { this.CreatePanels(value, flow_TrxToday, false, false); }
        }

        public IList<SPASv1.Domain.LookUps.qryDashboard> ListDashboardForPosting
        {
            set { this.CreatePanels(value, flow_TrxForPosting, true, true); }
        }

        public IList<vwDashboard> ListTransactions
        {
            set
            {
                _vwDashboard = new List<vwDashboard>();
                _vwDashboard = value.ToList();
                //value.OrderBy(x => x.AuditDate).ToList();
                dgv_PopDashDetails.DataSource = _vwDashboard.OrderBy(x => x.AuditDate).ToList();
                dgv_PopDashDetails.ClearSelection();
            }
        }

        public string TransactionRefType
        {
            get { return _TransactionRefType; }
        }

        public string DesiredPass
        {
            get { return _DesiredPass; }
        }

        public TblUser TblUser
        {
            get { return GlobalVar.TblUser; }
        }

        public List<string> UserListModules
        {
            set
            {
                _UserListModules = new List<string>();
                _UserListModules = value;
                GlobalVar.UserModuleAccessList = value;
            }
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

        public IList<TblCompanyAccess> TblCompanyAccess
        {
            set
            {
                _TblCompanyAccess = new List<TblCompanyAccess>();
                _TblCompanyAccess = value.ToList();
            }
        }

        #endregion

        #region Control Properties

        void _pnlone_Shown(object sender, EventArgs e)
        {

        }

        void _pnlone_Closed(object sender, EventArgs e)
        {
            btn_PaymentRequest.Enabled = true;
            btn_Invoice.Enabled = true;
            btn_Payment.Enabled = true;
            btn_Collection.Enabled = true;
            btn_CMDM.Enabled = true;
            btn_JV.Enabled = true;
            btn_Reports.Enabled = true;
            btn_BankRecon.Enabled = true;
            btn_Maintenance.Enabled = true;

            this.CheckCompanyCode();
            this.Text = MainTabControl.SelectedTab.Tag.ToString();
        }

        private void disableModule(Button button, pnlSlider panel, string Tag)
        {
            switch (Tag)
            {
                case "PAYMENT REQUEST":
                    //metroTile1.Enabled = false;
                    //btnMod1.Enabled = false;
                        break;
                    case "INVOICE": 
                        break;

                    case "PAYMENT":
                        break;

                    case "JV":
                        break;

                    case "COLLECTION": 
                        break;

                    case "CMDM": 
                        break;

                    case "REPORT": 
                        break;

                    case "UTILITIES": 
                        break;

                    case "MAINTENANCE": 
                        break;
            }

            button.Enabled = false;
            panel.Closed += _pnlone_Closed;
            panel.Shown += _pnlone_Shown;
            panel.swipe(true);
        }

        #endregion

        #region Dashboard

        private void PopDetailsShow(bool Show, Point DtlLocation)
        {
            Transition _transasition = new Transitions.Transition(new TransitionType_EaseInEaseOut(500));

            switch (Show)
            {
                case true:
                    pnl_PopDashBody.Location = DtlLocation;
                    pnl_PopDashDetails.Width = pnl_Process.Width - 14;
                    pnl_PopDashDetails.Height = pnl_Process.Height - 4;
                    _utility.CreateRadius(pnl_PopDashDetails, 5);

                    _transasition.add(pnl_PopDashBody, "Width", pnl_Process.Width - 10);
                    _transasition.run();
                    break;

                case false:
                    _transasition.add(pnl_PopDashBody, "Width", 0);
                    _transasition.run();
                    break;
            }
        }

        private void CreateBoxes(IList<qryDashboard> ListItems)
        {
            flowLayoutPanel1.Invoke(new MethodInvoker(delegate { flowLayoutPanel1.Controls.Clear(); }));

            foreach (qryDashboard _forProcess in ListItems)
            {
                //Pang samantagal 
                if (_forProcess.ReferenceType.ToUpper() == "PAYROLL")
                {
                    if (_TblDashboardAccessList.Count <= 0)
                    {
                        continue;
                    }
                }

                Panel _Pnl = new Panel();
                _Pnl.BackColor = Color.FromArgb(243, 119, 53);
                _Pnl.Size = new Size(180, 180);
                _utility.CreateRadius(_Pnl, 10);

                Label _lbl = new Label();
                _Pnl.Controls.Add(_lbl);
                _lbl.AutoSize = false;
                _lbl.BackColor = Color.Transparent;
                _lbl.Dock = DockStyle.Fill;
                _lbl.Font = new Font("Century Gothic", 24, FontStyle.Bold);

                if (_forProcess.ReferenceType.Length <= 7)
                {
                    _lbl.Text = _forProcess.ReferenceType.ToUpper() + "\n" + _forProcess.Count.ToString("N0");
                }
                else
                {
                    _lbl.Font = new Font("Century Gothic", 16, FontStyle.Bold);
                    _lbl.Text = "";

                    foreach (String _clasId in _forProcess.ReferenceType.Split('/'))
                    {
                        _lbl.Text = _lbl.Text + _clasId.ToUpper() + "\n";
                    }

                    _lbl.Text = _lbl.Text + _forProcess.Count.ToString("N0");
                }

                _lbl.ForeColor = Color.White;
                _lbl.TextAlign = ContentAlignment.MiddleCenter;

                Button _btn = new Button();
                _Pnl.Controls.Add(_btn);
                //_btn.BackColor = Color.Black;
                _btn.FlatAppearance.BorderSize = 0;
                _btn.FlatStyle = FlatStyle.Flat;
                _btn.Font = new Font("Century Gothic",9, FontStyle.Regular);
                _btn.ForeColor = Color.White;
                _btn.Location = new Point(35, 140);
                _btn.Size = new Size(115, 25);
                _btn.Tag = _forProcess.ReferenceType.ToUpper();
                _btn.Text = "View Details";
                _btn.BringToFront();
                _utility.CreateRadius(_btn, 5);
                _btn.Click += new EventHandler(btn_ShowListLeft_Click);

                flowLayoutPanel1.Invoke(new MethodInvoker(delegate { flowLayoutPanel1.Controls.Add(_Pnl); }));
            }
        }

        private void CreatePanels(IList<qryDashboard> ListItems, FlowLayoutPanel flowPanel, bool hasButton, bool withClick)
        {
            flowPanel.Invoke(new MethodInvoker(delegate { flowPanel.Controls.Clear(); })); 

            foreach (qryDashboard _item in ListItems)
            {
                Panel _Pnl = new Panel();
                _Pnl.BackColor = Color.FromArgb(243, 119, 53);
                _Pnl.Size = new Size(flow_TrxForPosting.Width - 30, 45);
                _utility.CreateRadius(_Pnl, 5);

                Label _RefType = new Label();
                Label _TypeCount = new Label();

                _Pnl.Controls.Add(_RefType);
                _Pnl.Controls.Add(_TypeCount);

                _RefType.AutoSize = false;
                _RefType.BackColor = Color.Transparent;
                _RefType.Dock = DockStyle.Left;
                _RefType.Font = new Font("Century Gothic", 9, FontStyle.Bold);
                _RefType.ForeColor = Color.White;
                _RefType.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
                _RefType.Size = new Size(_Pnl.Width / 2, 45);
                _RefType.Tag = _item.ReferenceType;
                _RefType.Text = _item.ReferenceType;
                _RefType.TextAlign = ContentAlignment.MiddleLeft;

                if (hasButton)
                {
                    Button _btnList = new Button();
                    _Pnl.Controls.Add(_btnList);

                    _btnList.BackColor = Color.FromArgb(243, 119, 53);
                    _btnList.Cursor = Cursors.Hand;
                    _btnList.Dock = DockStyle.Right;
                    _btnList.FlatStyle = FlatStyle.Flat;
                    _btnList.FlatAppearance.BorderSize = 0;
                    _btnList.FlatAppearance.MouseDownBackColor = Color.FromArgb(255, 192, 128);
                    _btnList.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 192, 128);
                    _btnList.Image = SPASv1.Properties.Resources.shortcut_16;
                    _btnList.ImageAlign = ContentAlignment.MiddleCenter;
                    _btnList.Size = new Size(45, 45);
                    _btnList.Tag = _item.ReferenceType;
                    _btnList.Click += new EventHandler(btn_ShowListRight_Click);
                    metroToolTip1.SetToolTip(_btnList, "View List");
                }

                _TypeCount.AutoSize = false;
                _TypeCount.BackColor = Color.Transparent;
                _TypeCount.Dock = DockStyle.Fill;
                _TypeCount.Font = new Font("Century Gothic", 12, FontStyle.Bold);
                _TypeCount.ForeColor = Color.White;
                _TypeCount.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
                _TypeCount.Tag = _item.ReferenceType;
                _TypeCount.Text = _item.Count.ToString("0.#");
                _TypeCount.TextAlign = ContentAlignment.MiddleRight;
                _TypeCount.BringToFront();

                if (withClick)
                {
                    _RefType.Cursor = Cursors.Hand;
                    _TypeCount.Cursor = Cursors.Hand;
                    _RefType.Click += new EventHandler(DashboardShortcut_Click);
                    _TypeCount.Click += new EventHandler(DashboardShortcut_Click);
                }

                flowPanel.Invoke(new MethodInvoker(delegate { flowPanel.Controls.Add(_Pnl); })); 
            }
        }

        private void DashboardShortcut_Click(object sender, EventArgs e)
        {

        }

        private void btn_ShowListRight_Click(object sender, EventArgs e)
        {
            lbl_PopDashHeader.Text = ((Button)sender).Tag.ToString();
            _TransactionRefType = ((Button)sender).Tag.ToString();
            _MainPresenter.LoadTransactions();

            pnl_PopDashBody.Height = pnl_Process.Height;
            this.PopDetailsShow(true, pnl_Process.Location);
        }

        private void btn_ShowListLeft_Click(object sender, EventArgs e)
        {
            lbl_PopDashHeader.Text = ((Button)sender).Tag.ToString();
            _TransactionRefType = ((Button)sender).Tag.ToString();
            _MainPresenter.LoadTransactions();

            pnl_PopDashBody.Height = pnl_Transactions.Height;
            this.PopDetailsShow(true, new Point(5, 0));
        }

        private void btn_PopDashClose_Click(object sender, EventArgs e)
        {
            this.PopDetailsShow(false, pnl_PopDashBody.Location);
        }

        private void dgv_PopDashDetails_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Focus);
            e.Handled = true;

            if (e.RowIndex == -1 && e.ColumnIndex > -1)
            {
                //using (Brush b = new SolidBrush(dgv_GLDetails.DefaultCellStyle.BackColor))
                //{
                //    e.Graphics.FillRectangle(b, e.CellBounds);
                //}
                using (Pen p = new Pen(Brushes.Black))
                {
                    p.DashStyle = System.Drawing.Drawing2D.DashStyle.Solid;
                    e.Graphics.DrawLine(p, new Point(0, e.CellBounds.Bottom - 1), new Point(e.CellBounds.Right, e.CellBounds.Bottom - 1));
                }
                e.PaintContent(e.ClipBounds);
            }
        }

        private void dgv_PopDashDetails_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv_PopDashDetails.SelectedRows.Count > 0 && CanAccessModule(lbl_PopDashHeader.Text.ToUpper()))
            {
                _NewTab = new frmNewTab();

                switch (lbl_PopDashHeader.Text.ToUpper())
                {
                    case "COLLECTION": if (GlobalVar.RefCompany.CompanyClass.ToUpper() == "CH")
                        {
                            _NewTab.ShowAR(Convert.ToInt32(dgv_PopDashDetails.Rows[e.RowIndex].Cells[0].Value.ToString()), false, false);
                        }
                        else { _NewTab.ShowCollection(String.Empty, true); }
                        break;

                    case "PRODUCTION": _NewTab.ShowAR(Convert.ToInt32(dgv_PopDashDetails.Rows[e.RowIndex].Cells[0].Value.ToString()), true, false); break;

                    case "DEBIT MEMO":
                    case "CREDIT MEMO":
                    case "INCREASE ADJUSTMENTS": _NewTab.ShowCMDM(String.Empty, true); break;

                    case "JOURNAL VOUCHER": _NewTab.ShowJV(String.Empty, true); break;

                    case "PAYMENT REQUEST - BATCH UPLOAD":
                    case "PAYMENT REQUEST - ENCODED": _NewTab.ShowPaymentRequest(lbl_PopDashHeader.Text.ToUpper()); break;

                    case "APV - BATCH UPLOAD":
                    case "ROP":
                    case "EROP":
                    case "CSP":
                    case "CSV":
                    case "CSV2":
                    case "CAB/ECAB/ADB":
                    case "USB":
                    case "PAYROLL":
                    case "PAYMENT TO SUPPLIER":
                    case "APV - PAYMENT REQUEST": _NewTab.ShowAPV(dgv_PopDashDetails.Rows[e.RowIndex].Cells[0].Value.ToString(), lbl_PopDashHeader.Text.ToUpper()); break;

                    case "PAYMENT": _NewTab.ShowPayment(dgv_PopDashDetails.Rows[e.RowIndex].Cells[0].Value.ToString()); break;

                    default:
                        _NewTab.ShowAPV(dgv_PopDashDetails.Rows[e.RowIndex].Cells[0].Value.ToString(), lbl_PopDashHeader.Text.ToUpper()); 
                        break;
                }
            }
        }

        private void pnl_Process_Resize(object sender, EventArgs e)
        {
            pnl_PopDashBody.Height = pnl_Process.Height;
        }

        private void pnl_PopDashBody_SizeChanged(object sender, EventArgs e)
        {
            if (pnl_PopDashBody.Width > 0)
            {
                _utility.CreateRadius(pnl_PopDashBody, 5);
            }
        }

        #endregion

        #region Functions

        private void displayList(IList<RefCompany> RefCompanyList)
        {
            MyConnection_cmbCompanyList.Items.AddRange(RefCompanyList.Where(a => _TblCompanyAccess.Any(x => x.CompanyCode == a.CompanyCode)).Select(a => a.CompanyName).ToArray());
            //MyConnection_cmbCompanyList.Items.AddRange(RefCompanyList.Where(a => a.CompanyCode == "TSPLP").Select(a => a.CompanyName).ToArray());
        }

        private bool CheckCompanyAccess()
        {
            bool _IsValid = false;

            foreach (RefCompany Company in _RefCompanyList)
            {
                if (Company.CompanyName.ToUpper() == MyConnection_cmbCompanyList.Text.ToUpper())
                {
                    foreach (TblCompanyAccess item in _TblCompanyAccess)
                    {
                        if (Company.CompanyCode == item.CompanyCode)
                        {
                            _IsValid = true;
                            break;
                        }
                    }
                }
            }

            return _IsValid;
        }

        private void CheckCompanyCode()
        {
            switch (GlobalVar.RefCompany.CompanyClass.ToUpper())
            {
                case "CH": pnl_Collection.Visible = false;
                           btn_Collection.Enabled = false;
                           pnl_AccountsReceivable.Visible = true;
                           btn_AccountsReceivable.Enabled = true;
                           btnShrt_Collection.Visible = false;
                           btnShrt_Collection.Enabled = false;
                           btnShrt_AR.Visible = true;
                           btnShrt_AR.Enabled = true;
                           break;

                default: pnl_Collection.Visible = true;
                         btn_Collection.Enabled = true;
                         pnl_AccountsReceivable.Visible = false;
                         btn_AccountsReceivable.Enabled = false;
                         btnShrt_Collection.Visible = true;
                         btnShrt_Collection.Enabled = true;
                         btnShrt_AR.Visible = false;
                         btnShrt_AR.Enabled = false;
                         break;
            }
        }

        private void LoadDashboard()
        {
            _Loading = new frmLoading(this);
            _Loading.Show();

            backgroundWorker1.RunWorkerAsync();
        }

        #region User Access

        private bool CanAccessModule(string _Module)
        {
            if (_UserListModules.Where(a => a == "ALL").Count() > 0) { return true; }

            else if (_UserListModules.Where(a => a.ToUpper().Trim() == _Module.ToUpper().Trim()).Count() > 0) { return true; }

            else
            {
                _MsgBox.NotifyInterface("HOME | MODULE", "You don't have access to this module.\nPlease request an access.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false; 
            }
        }

        #endregion

        #endregion

        #region BackgroudWorker

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            _MainPresenter.LoadDashboard();
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {

        }

        #endregion


        public RefCompany RefSelectedCompany
        {
            get { return GlobalVar.RefCompany; }
        }

        private void btnSortRT_Click(object sender, EventArgs e)
        {
            dgv_PopDashDetails.DataSource = _vwDashboard.OrderBy(name => name.Remarks.Substring(0, 2) == "RT").Reverse().ToList();//value.OrderBy(x => x.AuditDate).ToList();
            dgv_PopDashDetails.ClearSelection();
        }


        public IList<TblDashboardAccess> TblDashboardAccess
        {
            set 
            {
                _TblDashboardAccessList = new List<TblDashboardAccess>();
                _TblDashboardAccessList = value.Where(a => a.TrxType.ToUpper().Equals("ALL") && a.EmpCode.Equals(GlobalVar.TblUser.EmpCode)).ToList();
            }
        }
    }
}
