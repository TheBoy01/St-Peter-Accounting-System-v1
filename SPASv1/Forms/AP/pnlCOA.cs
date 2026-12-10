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
using Transitions;
using MetroFramework;
using DevComponents.DotNetBar.Controls;
using System.Configuration;
using System.Runtime.InteropServices;
using SPASv1.Presentation.Interfaces;
using SPASv1.Presentation.Presenters;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using SPASv1.Domain.Models;
using SPASv1.Forms.ActionFrm;
using SPASv1.Forms.AR;
using MaterialSkin.Controls;
using System.IO;


namespace SPASv1.Forms.AP
{
    public partial class pnlCOA : pnlSlider , ICOAView
    {
        #region variables

        COAPresenter _COAPresenter;
        IList<qryCOADivisionLookUp> _ListqryDivisionCOALookUp;
        IList<qryCOADepartmentLookUp> _ListqryDepartmentCOALookUp;
        IList<RefType> _RefType;
        IList<RefCategory> _RefCategory;
        IList<RefNormalBalance> _RefNormalBalance;

        private List<MetroFramework.Controls.MetroTextBox> ListTxt = new List<MetroFramework.Controls.MetroTextBox>();

        Utility _Utility = new Utility();
        private Form _owner;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private string _Task;
        private Domain.Models.TblChartOfAccounts _TblChartOfAccounts;
        private bool _new;
        private bool _edit;
        private bool _isSuccess;
        private int _LoadingValue;
        private frmLoading _Loading;
        private IList<Domain.Models.TblChartOfAccounts> _ListTblChartOfAccounts;
        private OpenFileDialog _ofd;
        private string _ExcelFile;
        private DataTable _DtChartOfAccounts;
        private bool _CanDoTask;
        private AutoCompleteStringCollection _UserSuggest;
        private Domain.Models.TblChartOfAccountsTerritory _TblChartOfAccountsTerritory;
        private Domain.Models.TblChartOfAccountsDivision _TblChartOfAccountsDivision;
        private Domain.Models.TblChartOfAccountsDepartment _TblChartOfAccountsDepartment;
        private DataTable _DtCodes;
        private IList<Domain.Models.TblChartOfAccountsTerritory> _ListTblChartOfAccountsTerritory;
        private String _LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("LoaderTemplate_Path");
        private String _COALoaderPath = Path.Combine(ConfigurationManager.AppSettings.Get("Outbox"), GlobalVar.RefCompany.CompanyCode, "COA");
        private IList<RefGroupAccountType> _ListRefGroupAccountType;
        private Domain.Models.RefGroupAccount _RefGroupAccount;
        private IList<Domain.Models.RefGroupAccount> _ListGroupAccount;
        private IList<vw_GroupAccount> _ListCOAGrouping;

        #endregion

        public pnlCOA(Form owner):base(owner)
        {
            InitializeComponent();
            _owner = owner;
            _owner.Text = this.Tag.ToString();
            this.StyleManager.Update();
            MaterialSkinColorScheme.MaterialColorScheme();

            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;

            dgv_COADetails.AutoGenerateColumns = false;
            dgvCode_Details.AutoGenerateColumns = false;
        }

        #region Function

        public void COAComboPopulate()
        {
            _COAPresenter.PopulateCmbCOAClassCode();
            _COAPresenter.PopulateCmbCOACategory();
            _COAPresenter.PopulateCmbCOANormalBalance();
            _COAPresenter.PopulateCmbGrpAccountType();

            cmb_COAClassCode.DataSource = _RefType.Select(a => a.Type).ToList();
            cmb_COACategory.DataSource = _RefCategory.Select(a => a.Category).ToList();
            cmb_COATypicalBalance.DataSource = _RefNormalBalance.Select(a => a.NormalBalance).ToList();
            _Utility.SetCmbDataSource(cmb_GrpType, "GrpType", "GrpType", _Utility.ToDataTable<RefGroupAccountType>(_ListRefGroupAccountType));

            this.RefreshCOAGrouping();
        }

        private void RefreshCOAGrouping()
        {
            _COAPresenter.LoadViewCOAGroup();

            dgv_GrpCOA.DataSource = _Utility.ToDataTable<vw_GroupAccount>(_ListCOAGrouping);

            cmb_GroupingFilter.DisplayMember = "Display";
            cmb_GroupingFilter.ValueMember = "Value";
            cmb_GroupingFilter.DataSource = dgv_GrpCOA.Columns.Cast<DataGridViewColumn>().Where(a => !String.IsNullOrWhiteSpace(a.HeaderText)).Select(a => new { Display = a.HeaderText, Value = a.DataPropertyName }).ToList();
        }

        public void Show_COA_NewTab()
        {
            this.NewTab();
            btnbk1.Visible = false;
            pnlSeperator.Visible = false;
        }

        private void EnableControls(Boolean enable, Control parentControl, String ControlName)
        {
            foreach (Control _ctrl in parentControl.Controls.Cast<Control>().Where(a => a.Name != ControlName))
            {
                _ctrl.Enabled = enable;
            }
        }

        private void EnableButtons(String function)
        {
            switch (function.ToUpper())
            {
                case "LOAD": btn_MainCOANew.Enabled = true;
                    btn_MainCOAUpload.Enabled = true;
                    btn_MainCOAUpdate.Enabled = true;
                    btn_MainCOADelete.Enabled = true;
                    btn_MainCOASave.Enabled = false;
                    btn_MainCOACancel.Enabled = false;
                    btn_MainCOATemplate.Enabled = true;
                    break;

                case "NEW": btn_MainCOANew.Enabled = false;
                    btn_MainCOAUpload.Enabled = true;
                    btn_MainCOAUpdate.Enabled = false;
                    btn_MainCOADelete.Enabled = false;
                    btn_MainCOASave.Enabled = true;
                    btn_MainCOACancel.Enabled = true;
                    btn_MainCOATemplate.Enabled = true;
                    break;

                case "EDIT": btn_MainCOANew.Enabled = false;
                    btn_MainCOAUpload.Enabled = false;
                    btn_MainCOAUpdate.Enabled = false;
                    btn_MainCOADelete.Enabled = false;
                    btn_MainCOASave.Enabled = true;
                    btn_MainCOACancel.Enabled = true;
                    btn_MainCOATemplate.Enabled = true;
                    break;

                case "LOAD GRP": btn_GrpNew.Enabled = true;
                    btn_GrpEdit.Enabled = true;
                    btn_GrpDelete.Enabled = true;
                    btn_GrpSave.Enabled = false;
                    btn_GrpCancel.Enabled = false;
                    break;

                case "NEW GRP": btn_GrpNew.Enabled = false;
                    btn_GrpEdit.Enabled = false;
                    btn_GrpDelete.Enabled = false;
                    btn_GrpSave.Enabled = true;
                    btn_GrpCancel.Enabled = true;
                    break;

                case "EDIT GRP": btn_GrpNew.Enabled = false;
                    btn_GrpEdit.Enabled = false;
                    btn_GrpDelete.Enabled = false;
                    btn_GrpSave.Enabled = true;
                    btn_GrpCancel.Enabled = true;
                    break;

                case "LOAD CODE": btn_CodeNew.Enabled = true;
                    btn_CodeUpload.Enabled = false;
                    btn_CodeEdit.Enabled = true;
                    btn_CodeDelete.Enabled = true;
                    btn_CodeSave.Enabled = false;
                    btn_CodeCancel.Enabled = false;
                    btn_CodeTemplate.Enabled = true;
                    break;

                case "NEW CODE": btn_CodeNew.Enabled = false;
                    btn_CodeUpload.Enabled = true;
                    btn_CodeEdit.Enabled = false;
                    btn_CodeDelete.Enabled = false;
                    btn_CodeSave.Enabled = true;
                    btn_CodeCancel.Enabled = true;
                    btn_CodeTemplate.Enabled = true;
                    break;

                case "EDIT CODE": btn_CodeNew.Enabled = false;
                    btn_CodeUpload.Enabled = false;
                    btn_CodeEdit.Enabled = false;
                    btn_CodeDelete.Enabled = false;
                    btn_CodeSave.Enabled = true;
                    btn_CodeCancel.Enabled = true;
                    btn_CodeTemplate.Enabled = true;
                    break;

                default: btn_MainCOANew.Enabled = true;
                    btn_MainCOAUpload.Enabled = true;
                    btn_MainCOAUpdate.Enabled = false;
                    btn_MainCOADelete.Enabled = false;
                    btn_MainCOASave.Enabled = false;
                    btn_MainCOACancel.Enabled = false;
                    btn_MainCOATemplate.Enabled = true;
                    btn_GrpNew.Enabled = true;
                    btn_GrpEdit.Enabled = false;
                    btn_GrpDelete.Enabled = false;
                    btn_GrpSave.Enabled = false;
                    btn_GrpCancel.Enabled = false;
                    btn_CodeNew.Enabled = true;
                    btn_CodeUpload.Enabled = true;
                    btn_CodeEdit.Enabled = false;
                    btn_CodeDelete.Enabled = false;
                    btn_CodeSave.Enabled = false;
                    btn_CodeCancel.Enabled = false;
                    btn_CodeTemplate.Enabled = true;
                    break;
            }
        }

        private void UseBackgroundWorker()
        {
            _Loading = new frmLoading(this);
            _Loading.Show();

            backgroundWorker1.RunWorkerAsync();
        }

        private void DefaultDisplayCOA()
        {
            _new = false;
            _edit = false;
            _Task = String.Empty;
            _Utility.Clear(panel1);
            _DtChartOfAccounts = new DataTable();

            this.EnableButtons(String.Empty);
            this.EnableControls(false, panel1, "txtCOAAccountCode");

            txtCOAAccountCode.ShowButton = true;
            txtCOAAccountCode.ReadOnly = true;

            panel2.Visible = false;
        }

        private void LoadCOA()
        {
            this.DefaultDisplayCOA();
            this.EnableButtons("LOAD");

            _Task = "LOAD COA";
            this.UseBackgroundWorker();
        }

        private void NewCOA()
        {
            _new = true;
            _edit = false;
            _Task = "NEW COA";
            _Utility.Clear(panel1);
            _DtChartOfAccounts = new DataTable();

            this.EnableButtons("NEW");
            this.EnableControls(true, panel1, "txtCOAAccountCode");

            txtCOAAccountCode.ShowButton = false;
            txtCOAAccountCode.ReadOnly = false;

            panel2.Visible = false;
        }

        private void EditCOA()
        {
            _new = false;
            _edit = true;
            _Task = "EDIT COA";

            this.EnableButtons("EDIT");
            this.EnableControls(true, panel1, "txtCOAAccountCode");

            txtCOAAccountCode.ShowButton = false;
            txtCOAAccountCode.ReadOnly = true;
            panel2.Visible = false;
        }

        private void DefaultDisplayGroup()
        {
            _new = false;
            _edit = false;
            _Task = String.Empty;
            _Utility.Clear(pnl_GrpParameters);

            this.EnableButtons(String.Empty);
            this.EnableControls(false, pnl_GrpParameters, "txt_GrpCode");

            txt_GrpCode.ShowButton = true;
            txt_GrpCode.ReadOnly = true;
        }

        private void LoadGroup()
        {
            this.DefaultDisplayGroup();
            this.EnableButtons("LOAD GRP");

            _Task = "LOAD GRP";
            this.UseBackgroundWorker();
        }

        private void NewGroup()
        {
            _new = true;
            _edit = false;
            _Task = "NEW GRP";
            _Utility.Clear(pnl_GrpParameters);

            this.EnableButtons("NEW GRP");
            this.EnableControls(true, pnl_GrpParameters, "");

            txt_GrpCode.ShowButton = false;
            txt_GrpCode.ReadOnly = false;
        }

        private void EditGroup()
        {
            _new = false;
            _edit = true;
            _Task = "EDIT GRP";

            this.EnableButtons("EDIT GRP");
            this.EnableControls(true, pnl_GrpParameters, "txt_GrpCode");

            cmb_GrpType.Enabled = false;
        }

        private void DefaultDisplayCode()
        {
            _new = false;
            _edit = false;
            _Task = String.Empty;

            this.EnableButtons(String.Empty);
            this.CodeAnimation(pnlCode_ParameterField, 0);
            this.EnableControls(true, pnlCode_ParameterType, String.Empty);
            this.EnableControls(false, pnlCode_ParameterField, "txtCode_AccountCode");

            cmbCode_Type.SelectedIndex = -1;
            txtCode_AccountCode.ShowButton = true;
            txtCode_AccountCode.ReadOnly = true;

            _DtCodes = new DataTable();
            pnlCode_Details.Visible = false;
        }

        private void CodeAnimation(Panel Panel, int _height)
        {
            while (Panel.Height != 0)
            {
                Panel.Height -= 1;
            }

            _Utility.Clear(Panel);

            Panel.Visible = false;
            Panel.Height = _height;
            Panel.BringToFront();
            Panel.Visible = true;

            PanelAnimation.ShowAnimation(Panel, _height);
        }

        private void DisplayTerritory()
        {
            this.EnableButtons(String.Empty);
            this.CodeAnimation(pnlCode_ParameterField, 160);
            this.EnableControls(false, pnlCode_ParameterField, "txtCode_AccountCode");

            pnlCode_Parameter.Size = new Size(pnlCode_Parameter.Size.Width, 220);
            lblCode_AccountCode.Visible = true;
            lblCode_TerritoryCode.Visible = true;
            lblCode_DivisionCode.Visible = false;
            lblCode_DepartmentCode.Visible = false;
            lblCode_Description.Visible = true;
            lblCode_Head.Visible = true;
            txtCode_AccountCode.Visible = true;
            txtCode_TerritoryCode.Visible = true;
            txtCode_DivisionCode.Visible = false;
            txtCode_DepartmentCode.Visible = false;
            txtCode_Description.Visible = true;
            txtCode_Head.Visible = true;
            lblCode_AccountCode.Location = new Point(16, 30);
            lblCode_TerritoryCode.Location = new Point(16, 57);
            lblCode_Description.Location = new Point(16, 84);
            lblCode_Head.Location = new Point(16, 111);
            txtCode_AccountCode.Location = new Point(178, 30);
            txtCode_TerritoryCode.Location = new Point(178, 57);
            txtCode_Description.Location = new Point(178, 84);
            txtCode_Head.Location = new Point(178, 111);

            txtCode_AccountCode.ShowButton = true;
            txtCode_AccountCode.ReadOnly = true;
            txtCode_TerritoryCode.ReadOnly = false;
            txtCode_TerritoryCode.ShowButton = false;

            _DtCodes = new DataTable();
            pnlCode_Details.Visible = false;
        }

        private void LoadTerritory()
        {
            this.DisplayTerritory();
            this.EnableButtons("LOAD CODE");

            _Task = "LOAD TERRITORY";
            this.UseBackgroundWorker();
        }

        private void NewTerritory()
        {
            _new = true;
            _edit = false;
            _Task = "NEW TERRITORY";
            _DtCodes = new DataTable();
            _Utility.Clear(pnlCode_ParameterField);

            this.EnableButtons("NEW CODE");
            this.EnableControls(true, pnlCode_ParameterField, "txtCode_AccountCode");
            this.EnableControls(false, pnlCode_ParameterType, String.Empty);

            txtCode_AccountCode.ShowButton = false;
            txtCode_AccountCode.ReadOnly = false;
            txtCode_TerritoryCode.ReadOnly = false;
        }

        private void DisplayDivision()
        {
            this.EnableButtons(String.Empty);
            this.CodeAnimation(pnlCode_ParameterField, 185);
            this.EnableControls(false, pnlCode_ParameterField, "txtCode_AccountCode");

            pnlCode_Parameter.Size = new Size(pnlCode_Parameter.Size.Width, 245);
            lblCode_AccountCode.Visible = true;
            lblCode_TerritoryCode.Visible = true;
            lblCode_DivisionCode.Visible = true;
            lblCode_DepartmentCode.Visible = false;
            lblCode_Description.Visible = true;
            lblCode_Head.Visible = true;
            txtCode_AccountCode.Visible = true;
            txtCode_TerritoryCode.Visible = true;
            txtCode_DivisionCode.Visible = true;
            txtCode_DepartmentCode.Visible = false;
            txtCode_Description.Visible = true;
            txtCode_Head.Visible = true;
            lblCode_AccountCode.Location = new Point(16, 30);
            lblCode_TerritoryCode.Location = new Point(16, 57);
            lblCode_DivisionCode.Location = new Point(16, 84);
            lblCode_Description.Location = new Point(16, 111);
            lblCode_Head.Location = new Point(16, 138);
            txtCode_AccountCode.Location = new Point(178, 30);
            txtCode_TerritoryCode.Location = new Point(178, 57);
            txtCode_DivisionCode.Location = new Point(178, 84);
            txtCode_Description.Location = new Point(178, 111);
            txtCode_Head.Location = new Point(178, 138);

            txtCode_TerritoryCode.ReadOnly = true;
            txtCode_TerritoryCode.ShowButton = true;
            txtCode_DivisionCode.ReadOnly = false;
            txtCode_DivisionCode.ShowButton = false;

            _DtCodes = new DataTable();
            pnlCode_Details.Visible = false;
        }

        private void LoadDivision()
        {
            this.DisplayDivision();
            this.EnableButtons("LOAD CODE");

            _Task = "LOAD DIVISION";
            this.UseBackgroundWorker();
        }

        private void NewDivision()
        {
            _new = true;
            _edit = false;
            _Task = "NEW DIVISION";
            _DtCodes = new DataTable();
            _Utility.Clear(pnlCode_ParameterField);

            this.EnableButtons("NEW CODE");
            this.EnableControls(true, pnlCode_ParameterField, "txtCode_AccountCode");
            this.EnableControls(false, pnlCode_ParameterType, String.Empty);

            txtCode_AccountCode.ShowButton = false;
            txtCode_AccountCode.ReadOnly = false;
            txtCode_DivisionCode.ReadOnly = false;
        }

        private void DisplayDepartment()
        {
            this.EnableButtons(String.Empty);
            this.CodeAnimation(pnlCode_ParameterField, 185);
            this.EnableControls(false, pnlCode_ParameterField, "txtCode_AccountCode");

            pnlCode_Parameter.Size = new Size(pnlCode_Parameter.Size.Width, 245);
            lblCode_AccountCode.Visible = true;
            lblCode_TerritoryCode.Visible = false;
            lblCode_DivisionCode.Visible = true;
            lblCode_DepartmentCode.Visible = true;
            lblCode_Description.Visible = true;
            lblCode_Head.Visible = true;
            txtCode_AccountCode.Visible = true;
            txtCode_TerritoryCode.Visible = false;
            txtCode_DivisionCode.Visible = true;
            txtCode_DepartmentCode.Visible = true;
            txtCode_Description.Visible = true;
            txtCode_Head.Visible = true;
            lblCode_AccountCode.Location = new Point(16, 30);
            lblCode_DivisionCode.Location = new Point(16, 57);
            lblCode_DepartmentCode.Location = new Point(16, 84);
            lblCode_Description.Location = new Point(16, 111);
            lblCode_Head.Location = new Point(16, 138);
            txtCode_AccountCode.Location = new Point(178, 30);
            txtCode_DivisionCode.Location = new Point(178, 57);
            txtCode_DepartmentCode.Location = new Point(178, 84);
            txtCode_Description.Location = new Point(178, 111);
            txtCode_Head.Location = new Point(178, 138);

            txtCode_DivisionCode.ReadOnly = true;
            txtCode_DivisionCode.ShowButton = true;
            txtCode_DepartmentCode.ReadOnly = false;
            txtCode_DepartmentCode.ShowButton = false;

            _DtCodes = new DataTable();
            pnlCode_Details.Visible = false;
        }

        private void LoadDepartment()
        {
            this.DisplayDepartment();
            this.EnableButtons("LOAD CODE");

            _Task = "LOAD DEPARTMENT";
            this.UseBackgroundWorker();
        }

        private void NewDepartment()
        {
            _new = true;
            _edit = false;
            _Task = "NEW DEPARTMENT";
            _DtCodes = new DataTable();
            _Utility.Clear(pnlCode_ParameterField);

            this.EnableButtons("NEW CODE");
            this.EnableControls(true, pnlCode_ParameterField, "txtCode_AccountCode");
            this.EnableControls(false, pnlCode_ParameterType, String.Empty);

            txtCode_AccountCode.ShowButton = false;
            txtCode_AccountCode.ReadOnly = false;
            txtCode_DepartmentCode.ReadOnly = false;
        }

        private void EditCode()
        {
            _new = false;
            _edit = true;
            _Task = "EDIT " + cmbCode_Type.Text.ToUpper();

            this.EnableButtons("EDIT CODE");
            this.EnableControls(true, pnlCode_ParameterField, "txtCode_AccountCode");

            txtCode_AccountCode.ShowButton = false;
            txtCode_AccountCode.ReadOnly = true;
            txtCode_TerritoryCode.ReadOnly = true;
            txtCode_DivisionCode.ReadOnly = true;
            txtCode_DepartmentCode.ReadOnly = true;
        }

        private void DisplayCodeColumns()
        {
            switch (_Task.ToUpper())
            {
                case "EXCEL TERRITORY": dgvCode_Details.Columns["CodeCol_AccountCode"].Visible = true;
                                        dgvCode_Details.Columns["CodeCol_Territory"].Visible = true;
                                        dgvCode_Details.Columns["CodeCol_Division"].Visible = false;
                                        dgvCode_Details.Columns["CodeCol_Dept"].Visible = false;
                                        dgvCode_Details.Columns["CodeCol_Desc"].Visible = true;
                                        dgvCode_Details.Columns["CodeCol_Officer"].Visible = true;
                                        break;

                case "EXCEL DIVISION": dgvCode_Details.Columns["CodeCol_AccountCode"].Visible = true;
                                       dgvCode_Details.Columns["CodeCol_Territory"].Visible = true;
                                       dgvCode_Details.Columns["CodeCol_Division"].Visible = true;
                                       dgvCode_Details.Columns["CodeCol_Dept"].Visible = false;
                                       dgvCode_Details.Columns["CodeCol_Desc"].Visible = true;
                                       dgvCode_Details.Columns["CodeCol_Officer"].Visible = true;
                                       break;

                case "EXCEL DEPARTMENT": dgvCode_Details.Columns["CodeCol_AccountCode"].Visible = true;
                                         dgvCode_Details.Columns["CodeCol_Territory"].Visible = false;
                                         dgvCode_Details.Columns["CodeCol_Division"].Visible = true;
                                         dgvCode_Details.Columns["CodeCol_Dept"].Visible = true;
                                         dgvCode_Details.Columns["CodeCol_Desc"].Visible = true;
                                         dgvCode_Details.Columns["CodeCol_Officer"].Visible = true;
                                         break;
            }

            _Task = "LIST " + _Task.Split().LastOrDefault().ToUpper();
        }

        #endregion

        #region Rules

        private Boolean CanLoadCOA()
        {
            if (_new)
            {
                if (_MsgBox.NotifyInterface("CHART OF ACCOUNT", "You are currently creating a new Chart of Account.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            if (_edit)
            {
                if (_MsgBox.NotifyInterface("CHART OF ACCOUNT", "You are currently editing" + txtCOAAccountCode.Text + ".\nCancel editing ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            return true;
        }

        private Boolean isAllowToCreate()
        {
            _COAPresenter.CanDoTask("ALLOW NEW");

            if (_CanDoTask != true) { return false; }

            return true;
        }

        private Boolean isAllowToUpdate()
        {
            _COAPresenter.CanDoTask("ALLOW EDIT COA");

            if (_CanDoTask != true) { return false; }

            return true;
        }

        private Boolean CanDeleteCOA()
        {
            _COAPresenter.CanDoTask("DELETE COA");

            if (_CanDoTask != true) { return false; }

            if (_MsgBox.NotifyInterface("CHART OF ACCOUNTS | DELETE", "Are you sure to delete "+ txtCOAAccountCode.Text +"?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanUploadCOA()
        {
            if (_edit)
            {
                _MsgBox.NotifyInterface("CHART OF ACCOUNT", "You are currently editing" + txtCOAAccountCode.Text + ".\nInvalid action.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (_DtChartOfAccounts.Rows.Count > 0)
            {
                if (_MsgBox.NotifyInterface("CHART OF ACCOUNTS | UPLOAD FILE", "Uploading file will remove current COA.\nAre you sure you want to upload the file ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            _ofd = new OpenFileDialog();
            _ofd.Filter = "All Microsoft Excel Files|*.xl*; *.xls; *.xlt; *.htm;";

            if (_ofd.ShowDialog() == DialogResult.OK)
            {
                _ExcelFile = _ofd.FileName;
                _COAPresenter.CanDoTask("EXCEL COA");

                if (_CanDoTask != true) { return false; }

                if (!_new) { this.NewCOA(); }
            }
            else
            {
                return false;
            }

            return true;
        }

        private Boolean CanSaveCOA()
        {
            switch (_Task.ToUpper())
            {
                case "NEW COA": _TblChartOfAccounts = new TblChartOfAccounts
                                {
                                    AccountCode = txtCOAAccountCode.Text,
                                    AccountDesc = txtCOADesc.Text,
                                    Type = cmb_COAClassCode.Text,
                                    Category = cmb_COACategory.Text,
                                    NormalBalance = cmb_COATypicalBalance.Text,
                                    AuditUser = GlobalVar.TblUser.EmpCode,
                                    EditUser = GlobalVar.TblUser.EmpCode
                                };
                                
                                _COAPresenter.CanDoTask("NEW COA");
                                break;

                case "EDIT COA": _TblChartOfAccounts.AccountCode = txtCOAAccountCode.Text;
                                 _TblChartOfAccounts.AccountDesc = txtCOADesc.Text;
                                 _TblChartOfAccounts.Type = cmb_COAClassCode.Text;
                                 _TblChartOfAccounts.Category = cmb_COACategory.Text;
                                 _TblChartOfAccounts.NormalBalance = cmb_COATypicalBalance.Text;
                                 _TblChartOfAccounts.EditUser = GlobalVar.TblUser.EmpCode;

                                 _COAPresenter.CanDoTask("EDIT COA");
                                 break;

                case "LIST NEW COA": _COAPresenter.CanDoTask("LIST COA"); break;
            }

            if (_CanDoTask != true) { return false; }

            if (_MsgBox.NotifyInterface("CHART OF ACCOUNTS | SAVE", "Are you sure to save new account code?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanLoadGrp()
        {
            if (_new)
            {
                if (_MsgBox.NotifyInterface("CHART OF ACCOUNT", "You are currently creating a new Group Account.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            if (_edit)
            {
                if (_MsgBox.NotifyInterface("CHART OF ACCOUNT", "You are currently editing a Group Account.\nCancel editing ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            return true;
        }

        private Boolean CanEditGrp()
        {
            _COAPresenter.CanDoTask("EDIT GRP");

            if (_CanDoTask != true) { return false; }

            return true;
        }

        private Boolean CanSaveGrp()
        {
            switch (_Task.ToUpper())
            {
                case "NEW GRP":
                    _RefGroupAccount = new RefGroupAccount
                    {
                        GrpCode = txt_GrpCode.Text,
                        GrpDesc = txt_GrpDescription.Text,
                        GrpType = cmb_GrpType.Text,
                        AuditUser = GlobalVar.TblUser.EmpCode,
                        EditUser = GlobalVar.TblUser.EmpCode
                    };
                    break;

                case "EDIT GRP":
                    _RefGroupAccount = new RefGroupAccount
                    {
                        GrpCode = _RefGroupAccount.GrpCode,
                        GrpDesc = txt_GrpDescription.Text,
                        GrpType = cmb_GrpType.Text,
                        Active = _RefGroupAccount.Active,
                        AuditUser = _RefGroupAccount.AuditUser,
                        AuditDate = _RefGroupAccount.AuditDate,
                        EditUser = GlobalVar.TblUser.EmpCode
                    };
                    break;
            }

            _COAPresenter.CanDoTask("SAVE GRP");

            if (_CanDoTask != true) { return false; }

            if (_MsgBox.NotifyInterface("CHART OF ACCOUNTS | SAVE", "Are you sure to save new group account?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanDeleteGrp()
        {
            _COAPresenter.CanDoTask("DELETE GRP");

            if (_CanDoTask != true) { return false; }

            if (_MsgBox.NotifyInterface("CHART OF ACCOUNTS | DELETE", "Are you sure to delete " + txt_GrpDescription.Text + "?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanLoadCode()
        {
            if (_new)
            {
                if (_MsgBox.NotifyInterface("CHART OF ACCOUNT", "You are currently creating a new " + cmbCode_Type.Text + ".\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            if (_edit)
            {
                if (_MsgBox.NotifyInterface("CHART OF ACCOUNT", "You are currently editing" + txtCode_AccountCode.Text + ".\nCancel editing ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            return true;
        }

        private Boolean CanCreateCode()
        {
            if (!this.isAllowToCreate())
            {
                return false;
            }
            else if (cmbCode_Type.SelectedItem == null)
            {
                _MsgBox.NotifyInterface("CHART OF ACCOUNTS | NEW", "Please select first what type of account you want to create.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            }
            //else if (_Task.ToUpper() == "NEW TERRITORY" || _Task.ToUpper() == "NEW DIVISION" || _Task.ToUpper() == "NEW DEPARTMENT")
            else if (_new)
            {
                if (_MsgBox.NotifyInterface("CHART OF ACCOUNTS | NEW", "You are currently creating an account.\nContinue action?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            return true;
        }

        private Boolean CanEditCode()
        {
            if (!this.isAllowToUpdate())
            {
                return false;
            }
            else if (cmbCode_Type.SelectedItem == null)
            {
                _MsgBox.NotifyInterface("CHART OF ACCOUNTS | EDIT", "Please select first what type of account you want to edit.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            }
            //else if (_Task.ToUpper() == "NEW TERRITORY" || _Task.ToUpper() == "NEW DIVISION" || _Task.ToUpper() == "NEW DEPARTMENT")
            else if (_new)
            {
                if (_MsgBox.NotifyInterface("CHART OF ACCOUNTS | EDIT", "You are currently creating an account.\nContinue action?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            return true;
        }

        private Boolean CanDeleteCode()
        {
            if (cmbCode_Type.SelectedItem == null)
            {
                _MsgBox.NotifyInterface("CHART OF ACCOUNTS | DELETE", "No selected account type to delete.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            }

            _COAPresenter.CanDoTask("DELETE " + cmbCode_Type.Text.ToUpper());

            if (_CanDoTask != true) { return false; }

            if (_MsgBox.NotifyInterface("CHART OF ACCOUNTS | DELETE", "Are you sure to delete " + txtCOAAccountCode.Text + "?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanSaveCode()
        {
            switch (_Task.ToUpper())
            {
                case "NEW TERRITORY": _TblChartOfAccountsTerritory = new TblChartOfAccountsTerritory
                                      {
                                          AccountCode = txtCode_AccountCode.Text,
                                          TerritoryCode = txtCode_TerritoryCode.Text,
                                          TerritoryDesc = txtCode_Description.Text,
                                          TerritoryHead = txtCode_Head.Text,
                                          UploadStat = false,
                                          AuditUser = GlobalVar.TblUser.EmpCode,
                                          EditUser = GlobalVar.TblUser.EmpCode
                                      };
                                      break;

                case "EDIT TERRITORY": _TblChartOfAccountsTerritory.TerritoryCode = txtCode_AccountCode.Text;
                                       _TblChartOfAccountsTerritory.TerritoryDesc = txtCode_Description.Text;
                                       _TblChartOfAccountsTerritory.TerritoryHead = txtCode_Head.Text;
                                       break;

                case "NEW DIVISION": _TblChartOfAccountsDivision = new TblChartOfAccountsDivision
                                     {
                                         TerritoryCode = txtCode_TerritoryCode.Text,
                                         AccountCode = txtCode_AccountCode.Text,
                                         DivisionCode = txtCode_DivisionCode.Text,
                                         DivisionDesc = txtCode_Description.Text,
                                         DivisionHead = txtCode_Head.Text,
                                         UploadStat = false,
                                         AuditUser = GlobalVar.TblUser.EmpCode,
                                         EditUser = GlobalVar.TblUser.EmpCode
                                     };
                                     break;

                case "EDIT DIVISION": _TblChartOfAccountsDivision.TerritoryCode = txtCode_TerritoryCode.Text;
                                      _TblChartOfAccountsDivision.DivisionCode = txtCode_DivisionCode.Text;
                                      _TblChartOfAccountsDivision.DivisionDesc = txtCode_Description.Text;
                                      _TblChartOfAccountsDivision.DivisionHead = txtCode_Head.Text;
                                      break;

                case "NEW DEPARTMENT": _TblChartOfAccountsDepartment = new TblChartOfAccountsDepartment
                                       {
                                           DivisionCode = txtCode_DivisionCode.Text,
                                           AccountCode = txtCode_AccountCode.Text,
                                           DeptCode = txtCode_DepartmentCode.Text,
                                           DeptDesc = txtCode_Description.Text,
                                           DeptHead = txtCode_Head.Text,
                                           UploadStat = false,
                                           AuditUser = GlobalVar.TblUser.EmpCode,
                                           EditUser = GlobalVar.TblUser.EmpCode
                                       };
                                       break;

                case "EDIT DEPARTMENT": _TblChartOfAccountsDepartment.DivisionCode = txtCode_DivisionCode.Text;
                                        _TblChartOfAccountsDepartment.DeptCode = txtCode_DepartmentCode.Text;
                                        _TblChartOfAccountsDepartment.DeptDesc = txtCode_Description.Text;
                                        _TblChartOfAccountsDepartment.DeptHead = txtCode_Head.Text;
                                        break;
            }

            _COAPresenter.CanDoTask(_Task.ToUpper());
            if (_CanDoTask != true) { return false; }

            if (_MsgBox.NotifyInterface("CHART OF ACCOUNTS | SAVE", "Are you sure to save " + _Task.Split().LastOrDefault().ToLower() + "?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanUploadCode()
        {
            if (_edit)
            {
                _MsgBox.NotifyInterface("CHART OF ACCOUNTS | EDIT", "You are currently editing" + txtCode_AccountCode.Text + ".\nInvalid action.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (cmbCode_Type.SelectedItem == null)
            {
                _MsgBox.NotifyInterface("CHART OF ACCOUNTS | NEW", "Please select first what type of account you want to create.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (_DtCodes != null && _DtCodes.Rows.Count > 0)
            {
                if (_MsgBox.NotifyInterface("CHART OF ACCOUNTS | UPLOAD FILE", "Uploading file will remove current COA.\nAre you sure you want to upload the file ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            _ofd = new OpenFileDialog();
            _ofd.Filter = "All Microsoft Excel Files|*.xl*; *.xls; *.xlt; *.htm;";

            if (_ofd.ShowDialog() == DialogResult.OK)
            {
                _ExcelFile = _ofd.FileName;
                _COAPresenter.CanDoTask("EXCEL " + cmbCode_Type.Text.ToUpper());

                if (_CanDoTask != true) { return false; }

                if (!_new)
                {
                    switch (cmbCode_Type.Text.ToUpper())
                    {
                        case "TERRITORY": this.NewTerritory(); break;

                        case "DIVISION": this.NewDivision(); break;

                        case "DEPARTMENT": this.NewDepartment(); break;
                    }
                }
            }
            else
            {
                return false;
            }

            return true;
        }

        #endregion

        #region Events

        #region MAIN COA

        private void btn_MainCOANew_Click(object sender, EventArgs e)
        {
            if (this.isAllowToCreate()) { this.NewCOA(); }
        }

        private void btn_MainCOAUpload_Click(object sender, EventArgs e)
        {
            if (this.CanUploadCOA())
            {
                _Task = "UPLOAD EXCEL";
                this.UseBackgroundWorker();
            }
        }

        private void btn_MainCOAUpdate_Click(object sender, EventArgs e)
        {
            if (this.isAllowToUpdate()) { this.EditCOA(); }
        }

        private void btn_MainCOADelete_Click(object sender, EventArgs e)
        {
            if (this.CanDeleteCOA())
            {
                _Task = "DELETE COA";
                this.UseBackgroundWorker();
            }
        }

        private void btn_MainCOASave_Click(object sender, EventArgs e)
        {
            if (this.CanSaveCOA())
            {
                this.UseBackgroundWorker();
            }
        }        
        
        private void btn_MainCOACancel_Click(object sender, EventArgs e)
        {
            if(this.CanLoadCOA())
            {
                if(_new)
                {
                    this.DefaultDisplayCOA();
                }
                else if(_edit)
                {
                    this.LoadCOA();
                }
            }
        }

        private void btn_DownloadTemplate_Click(object sender, EventArgs e)
        {
            _Utility.CreateFolder(_COALoaderPath);
            _Utility.Download_Template_Loader(new string[] { "COA_LOADER_TEST" }, _LoaderTemplate_Path, _COALoaderPath + @"\", false);
            _ExcelFile = _COALoaderPath + @"\COA_LOADER_TEST.xls";
            _COAPresenter.UpdateCOALoader();
        }

        private void txtCOAAccountCode_ButtonClick(object sender, EventArgs e)
        {
            _COAPresenter.GetAllCOA();

            frmLookUp f = new frmLookUp(_Utility.ToDataTable<TblChartOfAccounts>(_ListTblChartOfAccounts), "AccountCode", "COA Look Up", new String[,] { { "AccountCode", "" } }, new int[] { 7, 8, 9, 10, 11 });
            f.ShowDialog();

            if (f.getSelectedRow() != null)
            {
                if (this.CanLoadCOA())
                {
                    _TblChartOfAccounts = new TblChartOfAccounts { AccountCode = f.getSelectedRow().Cells["AccountCode"].Value.ToString() };

                    this.LoadCOA();
                }
            }
        }

        private void txtCOAAccountCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            _Utility.ValidateKeyPress(ref e, Utility.State.Numeric, ((MetroFramework.Controls.MetroTextBox)sender));
        }

        private void dgv_COADetails_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            _Utility.AddIndexOnDgv(sender, e);
        }

        private void dgv_COADetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            lbl_CRTJVTotalRow.Text = "Total Rows : " + dgv_COADetails.RowCount.ToString("N0");
        }

        private void dgv_COADetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            lbl_CRTJVTotalRow.Text = "Total Rows : " + dgv_COADetails.RowCount.ToString("N0");
        }

        private void dgv_COADetails_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            dgv_COADetails.BeginEdit(true);
        }

        private void dgv_COADetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox)
            {
                switch (dgv_COADetails.Columns[dgv_COADetails.CurrentCell.ColumnIndex].Name)
                {
                    case "COACol_COA":
                        ((TextBox)e.Control).MaxLength = 6;
                        ((TextBox)e.Control).KeyPress += txt_KeyPressNumeric;
                        break;

                    case "COACol_Desc":
                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Upper;
                        ((TextBox)e.Control).KeyPress -= txt_KeyPressNumeric;
                        break;

                    case "COACol_ClassCode":
                        _UserSuggest = new AutoCompleteStringCollection();
                        _UserSuggest.AddRange(_RefType.Select(a => a.Type).ToArray());
                        ((TextBox)e.Control).AutoCompleteCustomSource = _UserSuggest;
                        ((TextBox)e.Control).AutoCompleteMode = AutoCompleteMode.Suggest;
                        ((TextBox)e.Control).AutoCompleteSource = AutoCompleteSource.CustomSource;
                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Upper;
                        ((TextBox)e.Control).KeyPress -= txt_KeyPressNumeric;
                        break;

                    case "COACol_Category":
                        _UserSuggest = new AutoCompleteStringCollection();
                        _UserSuggest.AddRange(_RefCategory.Select(a => a.Category).ToArray());
                        ((TextBox)e.Control).AutoCompleteCustomSource = _UserSuggest;
                        ((TextBox)e.Control).AutoCompleteMode = AutoCompleteMode.Suggest;
                        ((TextBox)e.Control).AutoCompleteSource = AutoCompleteSource.CustomSource;
                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Upper;
                        ((TextBox)e.Control).KeyPress -= txt_KeyPressNumeric;
                        break;

                    case "COACol_TypicalBalance":
                        _UserSuggest = new AutoCompleteStringCollection();
                        _UserSuggest.AddRange(_RefNormalBalance.Select(a => a.NormalBalance).ToArray());
                        ((TextBox)e.Control).AutoCompleteCustomSource = _UserSuggest;
                        ((TextBox)e.Control).AutoCompleteMode = AutoCompleteMode.Suggest;
                        ((TextBox)e.Control).AutoCompleteSource = AutoCompleteSource.CustomSource;
                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Upper;
                        ((TextBox)e.Control).KeyPress -= txt_KeyPressNumeric;
                        break;
                }
            }
        }

        #endregion

        #region Group Account

        private void pnl_GrpCOA_SizeChanged(object sender, EventArgs e)
        {
        }

        private void btn_GrpNew_Click(object sender, EventArgs e)
        {
            if (this.isAllowToCreate()) { this.NewGroup(); }
        }

        private void btn_GrpEdit_Click(object sender, EventArgs e)
        {
            if (this.CanEditGrp())
            {
                this.EditGroup();
            }
        }

        private void btn_GrpDelete_Click(object sender, EventArgs e)
        {
            if (this.CanDeleteGrp())
            {
                _Task = "DELETE GRP";
                this.UseBackgroundWorker();
            }
        }

        private void btn_GrpSave_Click(object sender, EventArgs e)
        {
            if (this.CanSaveGrp()) { this.UseBackgroundWorker(); }
        }

        private void btn_GrpCancel_Click(object sender, EventArgs e)
        {
            if (this.CanLoadGrp())
            {
                if (_new)
                {
                    this.DefaultDisplayGroup();
                }
                else if (_edit)
                {
                    this.LoadGroup();
                }
            }
        }

        private void btn_GrpRefresh_Click(object sender, EventArgs e)
        {
            this.RefreshCOAGrouping();
        }

        private void txt_GrpCode_KeyPress(object sender, KeyPressEventArgs e)
        {
            _Utility.ValidateKeyPress(ref e, Utility.State.Numeric, ((MetroFramework.Controls.MetroTextBox)sender));
        }

        private void txt_GrpCode_ButtonClick(object sender, EventArgs e)
        {
            _COAPresenter.GetAllGroupAccount();

            frmLookUp f = new frmLookUp(_Utility.ToDataTable<RefGroupAccount>(_ListGroupAccount), "GrpDesc", "Group Account Look Up", new String[,] { { "GrpDesc", "" } }, new int[] { 3, 4, 5, 6, 7 });
            f.ShowDialog();

            if (f.getSelectedRow() != null)
            {
                if (this.CanLoadGrp())
                {
                    _RefGroupAccount = new Domain.Models.RefGroupAccount
                    {
                        GrpCode = f.getSelectedRow().Cells["GrpCode"].Value.ToString(),
                        GrpDesc = f.getSelectedRow().Cells["GrpDesc"].Value.ToString(),
                        GrpType = f.getSelectedRow().Cells["GrpType"].Value.ToString(),
                    };

                    this.LoadGroup();
                }
            }
        }

        private void txt_GroupingFilterSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (dgv_GrpCOA.DataSource != null && e.KeyCode.Equals(Keys.Enter))
            {
                _Utility.FilterDataGridView(dgv_GrpCOA, txt_GroupingFilterSearch.Text, cmb_GroupingFilter.SelectedValue.ToString());
            }
        }

        private void txt_GroupingFilterSearch_ButtonClick(object sender, EventArgs e)
        {
            this.txt_GroupingFilterSearch_ButtonClick(sender, new KeyEventArgs(Keys.Enter));
        }

        private void dgv_GrpCOA_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            _Utility.DgvChangeSortColor(sender, e);
        }

        private void dgv_GrpCOA_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            _Utility.AddIndexOnDgv(sender, e);
        }

        #endregion

        #region Territory, Division, Department

        private void cmbCode_Type_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbCode_Type.SelectedItem != null)
            {
                switch (cmbCode_Type.Text.ToUpper())
                {
                    case "TERRITORY": this.DisplayTerritory(); break;

                    case "DIVISION": this.DisplayDivision(); break;

                    case "DEPARTMENT": this.DisplayDepartment(); break;
                }
            }
            else
            {
                this.DefaultDisplayCode();
            }
        }

        private void btn_CodeNew_Click(object sender, EventArgs e)
        {
            if (this.CanCreateCode())
            {
                if (cmbCode_Type.SelectedItem != null)
                {
                    switch (cmbCode_Type.Text.ToUpper())
                    {
                        case "TERRITORY": this.NewTerritory(); break;

                        case "DIVISION": this.NewDivision(); break;

                        case "DEPARTMENT": this.NewDepartment(); break;
                    }
                }
            }
        }

        private void btn_CodeUpload_Click(object sender, EventArgs e)
        {
            if (this.CanUploadCode())
            {
                _COAPresenter.GetAllTerritory();
                _COAPresenter.GetAllDivision();

                _Task = "EXCEL " + cmbCode_Type.Text.ToUpper();
                this.UseBackgroundWorker();
            }
        }

        private void btn_CodeEdit_Click(object sender, EventArgs e)
        {
            if (this.CanEditCode())
            {
                this.EditCode();
            }
        }

        private void btn_CodeDelete_Click(object sender, EventArgs e)
        {
            if (this.CanDeleteCode())
            {
                _Task = "DELETE " + cmbCode_Type.Text.ToUpper();
                this.UseBackgroundWorker();
            }
        }

        private void btn_CodeSave_Click(object sender, EventArgs e)
        {
            if (this.CanSaveCode())
            {
                this.UseBackgroundWorker();
            }
        }

        private void btn_CodeCancel_Click(object sender, EventArgs e)
        {
            if (this.CanLoadCode())
            {
                if (_new) { this.DefaultDisplayCode(); }

                else if (_edit)
                {
                    if (cmbCode_Type.SelectedItem != null)
                    {
                        switch (cmbCode_Type.Text.ToUpper())
                        {
                            case "TERRITORY": this.LoadTerritory(); break;

                            case "DIVISION": this.LoadDivision(); break;

                            case "DEPARTMENT": this.LoadDepartment(); break;
                        }
                    }
                    else { this.DefaultDisplayCode(); }
                }
            }
        }

        private void txtCode_AccountCode_ButtonClick(object sender, EventArgs e)
        {

            if (cmbCode_Type.SelectedItem != null)
            {
                switch (cmbCode_Type.Text.ToUpper())
                {
                    case "TERRITORY": _COAPresenter.GetAllTerritory();
                        frmLookUp fter = new frmLookUp(_Utility.ToDataTable<TblChartOfAccountsTerritory>(_ListTblChartOfAccountsTerritory), "AccountCode", "Territory Look Up", new String[,] { { "AccountCode", "" } }, new int[] { 4, 5, 6, 7, 8, 9, 10 });
                        fter.ShowDialog();

                        if (fter.getSelectedRow() != null)
                        {
                            if (this.CanLoadCode())
                            {
                                _TblChartOfAccountsTerritory = new Domain.Models.TblChartOfAccountsTerritory { AccountCode = fter.getSelectedRow().Cells["AccountCode"].Value.ToString(), TerritoryCode = fter.getSelectedRow().Cells["TerritoryCode"].Value.ToString() };

                                this.LoadTerritory();
                            }
                        }
                        break;

                    case "DIVISION": _COAPresenter.GetAllDivision();
                        frmLookUp fdiv = new frmLookUp(_Utility.ToDataTable<qryCOADivisionLookUp>(_ListqryDivisionCOALookUp), "AccountCode", "Division Look Up", new String[,] { { "AccountCode", "" } }, new int[] { });
                        fdiv.ShowDialog();

                        if (fdiv.getSelectedRow() != null)
                        {
                            if (this.CanLoadCode())
                            {
                                _TblChartOfAccountsDivision = new Domain.Models.TblChartOfAccountsDivision { AccountCode = fdiv.getSelectedRow().Cells["AccountCode"].Value.ToString(), DivisionCode = fdiv.getSelectedRow().Cells["DivisionCode"].Value.ToString() };

                                this.LoadDivision();
                            }
                        }
                        break;

                    case "DEPARTMENT": _COAPresenter.GetAllDepartment();
                        frmLookUp fdep = new frmLookUp(_Utility.ToDataTable<qryCOADepartmentLookUp>(_ListqryDepartmentCOALookUp), "AccountCode", "Department Look Up", new String[,] { { "AccountCode", "" } }, new int[] { });
                        fdep.ShowDialog();

                        if (fdep.getSelectedRow() != null)
                        {
                            if (this.CanLoadCode())
                            {
                                _TblChartOfAccountsDepartment = new Domain.Models.TblChartOfAccountsDepartment { AccountCode = fdep.getSelectedRow().Cells["AccountCode"].Value.ToString(), DeptCode = fdep.getSelectedRow().Cells["DeptCode"].Value.ToString() };

                                this.LoadDepartment();
                            }
                        }
                        break;
                }
            }
        }

        private void txtCode_TerritoryCode_ButtonClick(object sender, EventArgs e)
        {
            _COAPresenter.GetAllTerritory();
            frmLookUp fter = new frmLookUp(_Utility.ToDataTable<TblChartOfAccountsTerritory>(_ListTblChartOfAccountsTerritory), "AccountCode", "Territory Look Up", new String[,] { { "AccountCode", "" } }, new int[] { 4, 5, 6, 7, 8, 9, 10 });
            fter.ShowDialog();

            if (fter.getSelectedRow() != null)
            {
                txtCode_TerritoryCode.Text = fter.getSelectedRow().Cells["TerritoryCode"].Value.ToString().ToUpper();
            }
        }

        private void txtCode_DivisionCode_ButtonClick(object sender, EventArgs e)
        {
            _COAPresenter.GetAllDivision();
            frmLookUp fdiv = new frmLookUp(_Utility.ToDataTable<qryCOADivisionLookUp>(_ListqryDivisionCOALookUp), "AccountCode", "Division Look Up", new String[,] { { "AccountCode", "" } }, new int[] { });
            fdiv.ShowDialog();

            if (fdiv.getSelectedRow() != null)
            {
                txtCode_DivisionCode.Text = fdiv.getSelectedRow().Cells["DivisionCode"].Value.ToString().ToUpper();
            }
        }

        private void dgvCode_Details_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            dgvCode_Details.BeginEdit(true);
        }

        private void dgvCode_Details_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox)
            {
                switch (dgvCode_Details.Columns[dgvCode_Details.CurrentCell.ColumnIndex].Name)
                {
                    case "CodeCol_AccountCode": 
                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Upper;
                        ((TextBox)e.Control).MaxLength = 6;
                        ((TextBox)e.Control).KeyPress += txt_KeyPressNumeric;
                        ((TextBox)e.Control).KeyPress -= txt_KetPressAlphaNumeric;
                        break;

                    case "CodeCol_Territory": if (cmbCode_Type.Text.ToUpper() == "DIVISION")
                        {
                            _UserSuggest = new AutoCompleteStringCollection();
                            _UserSuggest.AddRange(_ListTblChartOfAccountsTerritory.Select(a => a.TerritoryCode).ToArray());
                            ((TextBox)e.Control).AutoCompleteCustomSource = _UserSuggest;
                            ((TextBox)e.Control).AutoCompleteMode = AutoCompleteMode.Suggest;
                            ((TextBox)e.Control).AutoCompleteSource = AutoCompleteSource.CustomSource;
                        }

                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Upper;
                        ((TextBox)e.Control).MaxLength = 6;
                        ((TextBox)e.Control).KeyPress -= txt_KeyPressNumeric;
                        ((TextBox)e.Control).KeyPress += txt_KetPressAlphaNumeric;
                        break;

                    case "CodeCol_Division": if (cmbCode_Type.Text.ToUpper() == "DEPARTMENT")
                        {
                            _UserSuggest = new AutoCompleteStringCollection();
                            _UserSuggest.AddRange(_ListqryDivisionCOALookUp.Select(a => a.DivisionCode).ToArray());
                            ((TextBox)e.Control).AutoCompleteCustomSource = _UserSuggest;
                            ((TextBox)e.Control).AutoCompleteMode = AutoCompleteMode.Suggest;
                            ((TextBox)e.Control).AutoCompleteSource = AutoCompleteSource.CustomSource;
                        }

                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Upper;
                        ((TextBox)e.Control).MaxLength = 6;
                        ((TextBox)e.Control).KeyPress -= txt_KeyPressNumeric;
                        ((TextBox)e.Control).KeyPress += txt_KetPressAlphaNumeric;
                        break;

                    case "CodeCol_Dept": 
                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Upper;
                        ((TextBox)e.Control).MaxLength = 6;
                        ((TextBox)e.Control).KeyPress -= txt_KeyPressNumeric;
                        ((TextBox)e.Control).KeyPress += txt_KetPressAlphaNumeric;
                        break;
                }
            }
        }

        #endregion

        private void pnlCOA_Load(object sender, EventArgs e)
        {
            _COAPresenter = new COAPresenter(this);
            COAComboPopulate();

            this.DefaultDisplayCOA();
            this.DefaultDisplayGroup();
            this.DefaultDisplayCode();
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.swipe(false);
        }

        private void TabControl_Body_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage != tab_MainCOA)
            {
                switch (this.CanLoadCOA())
                {
                    case true: if (e.TabPage == tab_GroupCOA) { this.DefaultDisplayGroup(); }
                               else if (e.TabPage == tab_Code) { this.DefaultDisplayCode(); }
                               break;

                    case false: e.Cancel = true; return;
                }
            }
            else if (e.TabPage != tab_GroupCOA)
            {
                switch (this.CanLoadGrp())
                {
                    case true: if (e.TabPage == tab_MainCOA) { this.DefaultDisplayCOA(); }
                               else if (e.TabPage == tab_Code) { this.DefaultDisplayCode(); }
                               break;

                    case false: e.Cancel = true; return;
                }
            }
            else if (e.TabPage != tab_Code)
            {
                switch (this.CanLoadCode())
                {
                    case true: if (e.TabPage == tab_MainCOA) { this.DefaultDisplayCOA(); }
                        else if (e.TabPage == tab_GroupCOA) { this.DefaultDisplayGroup(); }
                        break;

                    case false: e.Cancel = true; return;
                }
            }
        }

        private void TabControl_Body_SelectedIndexChanged(object sender, EventArgs e)
        {
            this._owner.Text = this.Tag.ToString() + " - " + TabControl_Body.SelectedTab.Tag.ToString();
        }

        private void txt_KeyPressNumeric(object sender, KeyPressEventArgs e)
        {
            _Utility.ValidateKeyPress(ref e, Utility.State.Numeric, ((TextBox)sender));
        }

        private void txt_KetPressAlphaNumeric(object sender, KeyPressEventArgs e)
        {
            _Utility.ValidateKeyPress(ref e, Utility.State.AlphaNumeric, ((TextBox)sender));
        }

        #region ContextMenu

        private void DataGridViewContextMenu_Opening(object sender, CancelEventArgs e)
        {
            switch (((MaterialContextMenuStrip)sender).SourceControl.Tag.ToString().ToUpper())
            {
                case "COA": if (dgv_COADetails.SelectedRows.Count <= 0) { e.Cancel = true; }
                    Context_Delete.Visible = true;
                    Context_CodeDelete.Visible = false;
                    break;

                case "CODE": if (dgvCode_Details.SelectedRows.Count <= 0) { e.Cancel = true; }
                    Context_Delete.Visible = false;
                    Context_CodeDelete.Visible = true;
                    break;
            }
        }

        private void Context_Delete_Click(object sender, EventArgs e)
        {
            if (dgv_COADetails.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow _row in dgv_COADetails.SelectedRows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false))
                {
                    //_DtChartOfAccounts.Rows.Remove(_DtChartOfAccounts.Rows[dgv_COADetails.SelectedRows[0].Index]);
                    _DtChartOfAccounts.Rows.Remove(_DtChartOfAccounts.Rows[_row.Index]);
                    //dgv_COADetails.Rows.Remove(_row);
                }
            }
        }

        private void Context_CodeDelete_Click(object sender, EventArgs e)
        {
            if (dgvCode_Details.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow _row in dgvCode_Details.SelectedRows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false))
                {
                    _DtCodes.Rows.Remove(_DtCodes.Rows[_row.Index]);
                }
            }
        }

        #endregion

        #endregion

        #region BackgroundWorker

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_Task.ToUpper())
            {
                case "LOAD COA": _COAPresenter.LoadSelectedCOA(); break;

                case "NEW COA": _COAPresenter.SaveNewCOA(); break;

                case "EDIT COA": _COAPresenter.UpdateCOA(); break;

                case "UPLOAD EXCEL": _COAPresenter.GetExcelCOA(); break;

                case "LIST NEW COA": _COAPresenter.SaveListNewCOA(); break;

                case "DELETE COA": _COAPresenter.DeleteCOA(); break;

                case "LOAD GRP": _COAPresenter.LoadSelectedGroup(); break;

                case "NEW GRP": _COAPresenter.SaveNewGroup(); break;

                case "EDIT GRP": _COAPresenter.UpdateGroup(); break;

                case "DELETE GRP": _COAPresenter.DeleteGroup(); break;

                case "LOAD TERRITORY": _COAPresenter.LoadSelectedTerritory(); break;

                case "LOAD DIVISION": _COAPresenter.LoadSelectedDivision(); break;

                case "LOAD DEPARTMENT": _COAPresenter.LoadSelectedDepartment(); break;

                case "NEW TERRITORY": _COAPresenter.SaveNewTerritory(); break;

                case "NEW DIVISION": _COAPresenter.SaveNewDivision(); break;

                case "NEW DEPARTMENT": _COAPresenter.SaveNewDepartment(); break;

                case "EXCEL TERRITORY": 
                case "EXCEL DIVISION":
                case "EXCEL DEPARTMENT": _COAPresenter.GetExcelCodes(_Task.Split().LastOrDefault().ToUpper()); break;

                case "LIST TERRITORY": _COAPresenter.SaveListTerritory(); break;

                case "LIST DIVISION": _COAPresenter.SaveListDivision(); break;

                case "LIST DEPARTMENT": _COAPresenter.SaveListDepartment(); break;

                case "DELETE TERRITORY": _COAPresenter.DeleteTerritory(); break;

                case "DELETE DIVISION": _COAPresenter.DeleteDivision(); break;

                case "DELETE DEPARTMENT": _COAPresenter.DeleteDepartment(); break;

                case "EDIT TERRITORY": _COAPresenter.UpdateTerritory(); break;

                case "EDIT DIVISION": _COAPresenter.UpdateDivision(); break;

                case "EDIT DEPARTMENT": _COAPresenter.UpdateDepartment(); break;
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
                    case "LOAD COA": txtCOAAccountCode.Text = _TblChartOfAccounts.AccountCode;
                                     txtCOADesc.Text = _TblChartOfAccounts.AccountDesc;
                                     cmb_COAClassCode.Text = _TblChartOfAccounts.Type;
                                     cmb_COACategory.Text = _TblChartOfAccounts.Category;
                                     cmb_COATypicalBalance.Text = _TblChartOfAccounts.NormalBalance;
                                     break;

                    case "NEW COA":
                    case "DELETE COA":
                    case "LIST NEW COA": this.DefaultDisplayCOA(); break;

                    case "EDIT COA": this.LoadCOA(); break;

                    case "UPLOAD EXCEL": _Task = "LIST NEW COA";
                                         panel2.Visible = true;
                                         dgv_COADetails.DataSource = _DtChartOfAccounts;
                                         break;

                    case "LOAD GRP": txt_GrpCode.Text = _RefGroupAccount.GrpCode;
                                     txt_GrpDescription.Text = _RefGroupAccount.GrpDesc;
                                     cmb_GrpType.Text = _RefGroupAccount.GrpType;
                                     break;

                    case "NEW GRP":
                    case "EDIT GRP": this.LoadGroup(); 
                                     this.RefreshCOAGrouping();
                                     break;

                    case "DELETE GRP": this.DefaultDisplayGroup();
                                       this.RefreshCOAGrouping();
                                       break;

                    case "LOAD TERRITORY": txtCode_AccountCode.Text = _TblChartOfAccountsTerritory.AccountCode;
                                           txtCode_TerritoryCode.Text = _TblChartOfAccountsTerritory.TerritoryCode;
                                           txtCode_Description.Text = _TblChartOfAccountsTerritory.TerritoryDesc;
                                           txtCode_Head.Text = _TblChartOfAccountsTerritory.TerritoryHead;
                                           break;

                    case "LOAD DIVISION": txtCode_AccountCode.Text = _TblChartOfAccountsDivision.AccountCode;
                                          txtCode_TerritoryCode.Text = _TblChartOfAccountsDivision.TerritoryCode;
                                          txtCode_DivisionCode.Text = _TblChartOfAccountsDivision.DivisionCode;
                                          txtCode_Description.Text = _TblChartOfAccountsDivision.DivisionDesc;
                                          txtCode_Head.Text = _TblChartOfAccountsDivision.DivisionHead; 
                                          break;

                    case "LOAD DEPARTMENT": txtCode_AccountCode.Text = _TblChartOfAccountsDepartment.AccountCode;
                                            txtCode_DivisionCode.Text = _TblChartOfAccountsDepartment.DivisionCode;
                                            txtCode_DepartmentCode.Text = _TblChartOfAccountsDepartment.DeptCode;
                                            txtCode_Description.Text = _TblChartOfAccountsDepartment.DeptDesc;
                                            txtCode_Head.Text = _TblChartOfAccountsDepartment.DeptHead; 
                                            break;

                    case "NEW TERRITORY":
                    case "NEW DIVISION":
                    case "NEW DEPARTMENT":
                    case "LIST TERRITORY":
                    case "LIST DIVISION":
                    case "LIST DEPARTMENT":
                    case "DELETE TERRITORY":
                    case "DELETE DIVISION":
                    case "DELETE DEPARTMENT": this.DefaultDisplayCode(); break;

                    case "EXCEL TERRITORY": 
                    case "EXCEL DIVISION": 
                    case "EXCEL DEPARTMENT": pnlCode_Details.Visible = true;
                                             dgvCode_Details.DataSource = _DtCodes;
                                             this.DisplayCodeColumns();
                                             break;

                    case "EDIT TERRITORY": this.LoadTerritory(); break;

                    case "EDIT DIVISION": this.LoadDivision(); break;

                    case "EDIT DEPARTMENT": this.LoadDepartment(); break;
                }
            }
        }

        #endregion

        #region Interface

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(e.Message))
            {
                switch (e.Success)
                {
                    case true: _MsgBox.NotifyInterface("CHART OF ACCOUNTS", e.Message, frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        break;

                    case false: _MsgBox.NotifyInterface("CHART OF ACCOUNTS | ERROR", e.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                        break;
                }
            }

            _isSuccess = e.Success;
        }

        public TblUser TblUser
        {
            get { return GlobalVar.TblUser; }
        }

        public RefCompany RefCompany
        {
            get { return GlobalVar.RefCompany; }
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

        public TblChartOfAccounts TblChartOfAccounts
        {
            get { return _TblChartOfAccounts; }

            set { _TblChartOfAccounts = value; }
        }

        public IList<TblChartOfAccounts> ListTblChartOfAccounts
        {
            set { _ListTblChartOfAccounts = value; }
        }

        public string ExcelFile
        {
            get { return _ExcelFile; }
        }

        public DataTable DtChartOfAccounts
        {
            get { return _DtChartOfAccounts; }

            set { _DtChartOfAccounts = value; }
        }

        public bool CanDoTask
        {
            set { _CanDoTask = value; }
        }

        public IList<TblChartOfAccountsTerritory> ListTblChartOfAccountsTerritory
        {
            set { _ListTblChartOfAccountsTerritory = value; }
        }

        public IList<qryCOADivisionLookUp> ListqryDivisionCOALookUp
        {
            set { _ListqryDivisionCOALookUp = value; }
        }

        public IList<qryCOADepartmentLookUp> ListqryDepartmentCOALookUp
        {
            set { _ListqryDepartmentCOALookUp = value; }
        }

        public TblChartOfAccountsTerritory TblChartOfAccountsTerritory
        {
            get { return _TblChartOfAccountsTerritory; }

            set { _TblChartOfAccountsTerritory = value; }
        }

        public TblChartOfAccountsDivision TblChartOfAccountsDivision
        {
            get { return _TblChartOfAccountsDivision; }

            set { _TblChartOfAccountsDivision = value; }
        }

        public TblChartOfAccountsDepartment TblChartOfAccountsDepartment
        {
            get { return _TblChartOfAccountsDepartment; }

            set { _TblChartOfAccountsDepartment = value; }
        }

        public DataTable DtCodes
        {
            get { return _DtCodes; }

            set { _DtCodes = value; }
        }

        public IList<RefType> RefType
        {
            set { _RefType = value; }
        }

        public IList<RefCategory> RefCategory
        {
            set { _RefCategory = value; }
        }

        public IList<RefNormalBalance> RefNormalBalance
        {
            set { _RefNormalBalance = value; }
        }

        public IList<RefGroupAccountType> ListRefGroupAccountType
        {
            set { _ListRefGroupAccountType = value; }
        }

        public RefGroupAccount RefGroupAccount
        {
            get { return _RefGroupAccount; }

            set { _RefGroupAccount = value; }
        }

        public IList<RefGroupAccount> ListGroupAccount
        {
            set { _ListGroupAccount = value; }
        }


        public IList<vw_GroupAccount> ListCOAGrouping
        {
            set { _ListCOAGrouping = value; }
        }

        #endregion

    }
}
