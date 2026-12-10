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
using SPASv1.Forms.ActionFrm;
using SPASv1.Presentation.Presenters;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using System.Configuration;
using System.IO;

namespace SPASv1.Forms.AR
{
    public partial class pnlGL : pnlSlider, IpnlGL, IReport
    {
        #region Variables

        private Form _owner;
        private Utility _utility;
        private frmLookUp _Lookup;
        private frmLoading _Loading;
        private frmPopSelection _PopSelection;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmNewTab _NewTab;
        private pnlGLPresenter _presenter;
        private bool _isSuccess;
        private int _LoadingValue;
        private DataTable _DtGLReport;
        private DataTable _DtRptManagerReport;
        private DataTable _DtSelectedCOA;
        private DataTable _DtSelectedJournalType;
        private DataTable _DtSelectedGLColumn;
        private RefaccountingDate _SelectedAcctDateTrx;
        private DateTime _StartDate;
        private DateTime _EndDate;

        private String _Task;
        private IList<string> _COAFilter;
        private IList<string> _VisibleCol;
        private IList<string> _SourceType;
        private string _WindowName;
        private string _ReportName;
        private string _SelectionFormula;
        private DataTable _FormulaFields;
        private DataTable _ParameterFields;

        private int _BSTrxYear;
        private int _GLViewType;

        private IList<RefaccountingDate> _RefaccountingDate_List;
        private IList<RefAccountingBooks> _RefAccountingBooks_List;
        private IList<RefAccountingRptType> _RefAccountingRptType_List;
        private IList<qryPurchaseJournalPerTrx> _qryPurchaseJournalPerTrx;

        private string _RptManager_LocalPath = ConfigurationManager.AppSettings.Get("RptManager_Path");
        private string _ReturnRptPath;

        private qryRptManagerCriteria _qryRptManagerCriteria;
        private string _RptFileExtension;
        private string _SelectedOption;
        private string _RptOutput;

        private IList<qryISBranch> _qryISBranch_List;
        private string _ExcelFileName;
        private DataTable _DtSelectedTerritory;
        private DataTable _DtSelectedDivision;
        private DataTable _DtSelectedDepartment;
        private IList<string> _DepartmentFilter;
        private IList<string> _DivisionFilter;
        private IList<string> _TerritoryFilter;
        private IList<TblChartOfAccountsDivision> _ListRefDivision;
        private IList<qryAccountCodes> _ListRefDepartment;

        #endregion

        public pnlGL(Form owner) : base(owner)
        {
            InitializeComponent();
            MaterialSkinColorScheme.MaterialColorScheme();

            _owner = owner;
            _owner.Text = this.Tag.ToString();

            cal_GLCalendar.LostFocus += cal_GLCalendar_LostFocus;
            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;

            dgvGL_COA.AutoGenerateColumns = false;
            dgvGL_Details.AutoGenerateColumns = false;
            dgvGL_JournalType.AutoGenerateColumns = false;
            dgvGL_Output.AutoGenerateColumns = false;
        }

        #region Function

        public void GLNewTab()
        {
            pnl_GLHeaderSeperator.Visible = false;
            btn_GLHeaderBack.Visible = false;
            this.NewTab();
        }

        private void ComputeGLDetails()
        {
            lblGL_DetailsTotalRow.Text = "Total Rows : " + dgvGL_Details.RowCount.ToString("N0");

            switch (dgvGL_Details.Columns["colGL_Amount"].Visible)
            {
                case true: lblGL_DetailsTotalAmount.Visible = true;
                           lblGL_DetailsTotalAmount.Text = "Total Amount : " + dgvGL_Details.Rows.Cast<DataGridViewRow>().Sum(a => Convert.ToDecimal(a.Cells["colGL_Amount"].Value)).ToString("N2"); break;

                case false: lblGL_DetailsTotalAmount.Visible = false;
                            lblGL_DetailsTotalAmount.Text = "Total Amount : 0.00"; break;
            }
        }

        private void SetViewGLParameter(String viewTask)
        {
            _COAFilter = new List<String>();
            _SourceType = new List<String>();
            _TerritoryFilter = new List<String>();
            _DivisionFilter = new List<String>();
            _DepartmentFilter = new List<String>();

            _StartDate = Convert.ToDateTime(txtGL_DateFrom.Text);
            _EndDate = Convert.ToDateTime(txtGL_DateTo.Text);

            switch (viewTask.ToUpper())
            {
                case "VIEW GL": foreach (DataGridViewColumn _col in dgvGL_Details.Columns)
                                {
                                    if (_DtSelectedGLColumn.AsEnumerable().Where(a => a["GLColumn"].ToString() == _col.DataPropertyName).Count() > 0 || _col.DataPropertyName == "Status")
                                    {
                                        _col.Visible = true;
                                    }
                                    else
                                    {
                                        _col.Visible = false;
                                    }
                                }
                                break;

                case "EXPORT GL": _VisibleCol = new List<String>();
                                  _VisibleCol = _DtSelectedGLColumn.AsEnumerable().Select(a => a["GLColumn"].ToString()).ToList();
                                  _VisibleCol.Add("Status");
                                  break;
            }

            if (_DtSelectedCOA != null && _DtSelectedCOA.Rows.Count > 0) { _COAFilter = _DtSelectedCOA.AsEnumerable().Select(a => a["AccountCode"].ToString()).ToList(); }
            else if (cmbGL_AccountCode.SelectedItem != null) { _COAFilter.Add(cmbGL_AccountCode.SelectedValue.ToString()); }

            if (_DtSelectedJournalType != null && _DtSelectedJournalType.Rows.Count > 0) { _SourceType = _DtSelectedJournalType.AsEnumerable().Select(a => a["SourceType"].ToString()).ToList(); }
            else if (cmbGL_JournalType.SelectedItem != null) { _SourceType.Add(cmbGL_JournalType.SelectedValue.ToString()); }

            if (_DtSelectedTerritory != null && _DtSelectedTerritory.Rows.Count > 0) { _TerritoryFilter = _DtSelectedTerritory.AsEnumerable().Select(a => a["AccountCode"].ToString()).ToList(); }
            else if (cmbGL_Territory.SelectedItem != null) { _TerritoryFilter.Add(cmbGL_Territory.SelectedValue.ToString()); }

            if (_DtSelectedDivision != null && _DtSelectedDivision.Rows.Count > 0) { _DivisionFilter = _DtSelectedDivision.AsEnumerable().Select(a => a["AccountCode"].ToString()).ToList(); }
            else if (cmbGL_Division.SelectedItem != null) { _DivisionFilter.Add(cmbGL_Division.SelectedValue.ToString()); }

            if (_DtSelectedDepartment != null && _DtSelectedDepartment.Rows.Count > 0) { _DepartmentFilter = _DtSelectedDepartment.AsEnumerable().Select(a => a["DeptAcc"].ToString()).ToList(); }
            else if (cmbGL_Department.SelectedItem != null) { _DepartmentFilter.Add(cmbGL_Department.SelectedValue.ToString()); }
        }

        private void UseBackgroundWorker()
        {
            _Loading = new frmLoading(this);
            _Loading.Show();

            backgroundWorker1.RunWorkerAsync();
        }

        private void GetRptManagerCriteria()
        {
            _qryRptManagerCriteria = new qryRptManagerCriteria();
            _qryRptManagerCriteria.StartDate = String.IsNullOrWhiteSpace(txtRM_DateFrom.Text) ? new DateTime(1900, 01, 01) : Convert.ToDateTime(txtRM_DateFrom.Text);
            _qryRptManagerCriteria.EndDate = String.IsNullOrWhiteSpace(txtRM_DateTo.Text) ? new DateTime(1900, 01, 01) : Convert.ToDateTime(txtRM_DateTo.Text);
            _qryRptManagerCriteria.BookID = RptManager_cmbBookType.SelectedValue.ToString();
            _qryRptManagerCriteria.RptType = RptManager_cmbRptType.Text;
        }

        #endregion

        #region Rules

        private Boolean CanViewGeneralLedger()
        {
            if (String.IsNullOrWhiteSpace(txtGL_DateFrom.Text) || String.IsNullOrWhiteSpace(txtGL_DateTo.Text))
            {
                _MsgBox.NotifyInterface("GENERAL LEDGER | VIEW", "Please indicate date range you want to view.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (!_utility.isValidDate(txtGL_DateFrom.Text, "GENERAL LEDGER | VIEW") || !_utility.isValidDate(txtGL_DateTo.Text, "GENERAL LEDGER | VIEW")) { return false; }

            //if (_StartDate == null)
            //{
            //    _MsgBox.NotifyInterface("GENERAL LEDGER | VIEW", "Please select start date.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            //    return false;
            //}
            //else if (_EndDate == null)
            //{
            //    _MsgBox.NotifyInterface("GENERAL LEDGER | VIEW", "Please select end date.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            //    return false;
            //}
            //else if (_DtSelectedCOA == null && cmbGL_AccountCode.SelectedItem == null)
            //{
            //    _MsgBox.NotifyInterface("GENERAL LEDGER | VIEW", "Please select account code(s) you want to view.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            //    return false;
            //}
            //else if (_DtSelectedJournalType == null)
            //{
            //    _MsgBox.NotifyInterface("GENERAL LEDGER | VIEW", "Please select journal type you want to view.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            //    return false;
            //}
            else if (_DtSelectedGLColumn == null)
            {
                _MsgBox.NotifyInterface("GENERAL LEDGER | VIEW", "Please select output you want to view.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            return true;
        }

        private Boolean CanGenerateGL()
        {
            if (dgvGL_Details.RowCount <= 0)
            {
                _MsgBox.NotifyInterface("GENERAL LEDGER | EXPORT", "No GL Details to print!", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            return true;
        }

        private Boolean CanViewReport()
        {
            if (String.IsNullOrWhiteSpace(txtRM_DateFrom.Text) || String.IsNullOrWhiteSpace(txtRM_DateTo.Text))
            {
                _MsgBox.NotifyInterface("REPORT MANAGER | VIEW", "Please indicate date range you want to view.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (!_utility.isValidDate(txtRM_DateFrom.Text, "REPORT MANAGER | VIEW") || !_utility.isValidDate(txtRM_DateTo.Text, "GENERAL LEDGER | VIEW")) { return false; }

            else if (RptManager_cmbBookType.SelectedItem == null)
            {
                _MsgBox.NotifyInterface("REPORT MANAGER | VIEW", "Please book type to view.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (RptManager_cmbRptType.SelectedItem == null)
            {
                _MsgBox.NotifyInterface("REPORT MANAGER | VIEW", "Please select type of record to view.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (backgroundWorker1.IsBusy)
            {
                _MsgBox.NotifyInterface("REPORT MANAGER | VIEW", "Please generate report one at a time.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _StartDate = Convert.ToDateTime(txtRM_DateFrom.Text);
            _EndDate = Convert.ToDateTime(txtRM_DateTo.Text);

            return true;
        }

        private Boolean CanExportReport()
        {
            if (String.IsNullOrWhiteSpace(comboBox1.Text))
            {
                _MsgBox.NotifyInterface("REPORT MANAGER | EXPORT", "Please select output type you want.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            return true;
        }

        #endregion

        #region IpnlGL

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(e.Message))
            {
                switch (e.Success)
                {
                    case true: _MsgBox.NotifyInterface("GL REPORT", e.Message, frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                               break;

                    case false: _MsgBox.NotifyInterface("GL REPORT | ERROR", e.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                                break;
                }
            }

            _isSuccess = e.Success;
        }

        public IList<String> COAFilter
        {
            get { return _COAFilter; }
        }

        public IList<String> VisibleCol
        {
            get { return _VisibleCol; }
        }

        public IList<String> SourceType
        {
            get { return _SourceType; }
        }

        public IList<TblChartOfAccounts> ListRefChartOfAccount
        {
            set
            {
                cmbGL_AccountCode.DataSource = value.OrderBy(a => a.AccountDesc).ToList();
                cmbGL_AccountCode.ValueMember = "AccountCode";
                cmbGL_AccountCode.DisplayMember = "AccountDesc";
                cmbGL_AccountCode.SelectedIndex = -1;
                cmbGL_AccountCode.AutoCompleteMode = AutoCompleteMode.Suggest;
                cmbGL_AccountCode.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
        }


        public IList<RefGLOption> ListRefGLOption
        {
            set
            {
                cmbGL_Option.ValueMember = "TemplateCode";
                cmbGL_Option.DisplayMember = "Description";
                cmbGL_Option.DataSource = value.OrderBy(a => a.Description).ToList();
                cmbGL_Option.SelectedIndex = -1;
                //cmbGL_Option.AutoCompleteMode = AutoCompleteMode.Suggest;
                //cmbGL_Option.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
        }

        public IList<qryGLReport> ListGLReport
        {
            set { _DtGLReport = _utility.ToDataTable<qryGLReport>(value); }
        }

        public DataTable DtGLReport
        {
            get { return _DtGLReport; }
        }

        public DateTime StartDate
        {
            get { return _StartDate; }

            set { _StartDate = value; }
        }

        public DateTime EndDate
        {
            get { return _EndDate; }

            set { _EndDate = value; }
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

        public String PrinterBy
        {
            get { return GlobalVar.TblEmployee.FirstName; }
        }

        public String RefCompany
        {
            get { return GlobalVar.RefCompany.CompanyName; }
        }

        public string TrialBalanceTemplate
        {
            get { return ConfigurationManager.AppSettings.Get("GL_TrialBalanceTemplate"); }
        }

        public string TrialBalancePath
        {
            get { return ConfigurationManager.AppSettings.Get("GL_TrialBalancePath"); }
        }

        public List<int> BS_TrxYear
        {
            set
            {
                BSReport_cmbTrxYear.DataSource = value.ToList();
                BSReport_cmbTrxYear.SelectedIndex = -1;
            }
        }

        public int BS_Selected_TrxYear
        {
            get { return _BSTrxYear; }
        }

        public string BSIS_Path
        {
            get { return ConfigurationManager.AppSettings.Get("BSIS_Path"); }
        }

        public string GLReportPath
        {
            get { return ConfigurationManager.AppSettings.Get("GL_Path"); }
        }

        public int GLViewType
        {
            get { return _GLViewType; }
        }

        public IList<RefaccountingDate> RefaccountingDate
        {
            set
            {
                _RefaccountingDate_List = new List<RefaccountingDate>();
                _RefaccountingDate_List = value.ToList();

                RptManager_cmbAcctDate.DataSource = value.Select(x => x.TrxDateName).ToList();
                cmbGL_AccountingDate.DataSource = value.Select(x => x.TrxDateName).ToList();
            }
        }

        public IList<RefAccountingBooks> RefAccountingBooks
        {
            set
            {
                _RefAccountingBooks_List = new List<RefAccountingBooks>();
                _RefAccountingBooks_List = value.ToList();

                RptManager_cmbBookType.ValueMember = "BookTypeID";
                RptManager_cmbBookType.DisplayMember = "BookTypeDesc";
                RptManager_cmbBookType.DataSource = value.ToList();
                RptManager_cmbBookType.SelectedIndex = -1;
            }
        }

        public IList<RefAccountingRptType> RefAccountingRptType
        {
            set
            {
                _RefAccountingRptType_List = new List<RefAccountingRptType>();
                _RefAccountingRptType_List = value.ToList();
            }
        }

        public RefaccountingDate SelectedAcctDateTrx
        {
            get
            {
                return _SelectedAcctDateTrx;
                //return _RefaccountingDate_List.Where(x => x.TrxDateName == RptManager_cmbAcctDate.Text).FirstOrDefault();
            }
        }

        public qryRptManagerCriteria qryRptManagerCriteria
        {
            get
            {
                return _qryRptManagerCriteria;
            }
        }

        public IList<qryPurchaseJournalPerTrx> PurchaseJournalPerTrxList
        {
            set
            {
                //_qryPurchaseJournalPerTrx = new List<qryPurchaseJournalPerTrx>();
                //_qryPurchaseJournalPerTrx = value.ToList();
                _DtRptManagerReport = _utility.ToDataTable<qryPurchaseJournalPerTrx>(value);
            }
        }

        public DataTable DtRptManagerReport
        {
            get { return _DtRptManagerReport; }

            set { _DtRptManagerReport = value; }
        }

        public string RptManager_LocalPath
        {
            get { return _ReturnRptPath; }
        }

        public string RptFileExtension
        {
            get { return _RptFileExtension; }
        }

        public string SelectedOption
        {
            get { return _SelectedOption; }
        }

        public DataTable DtSelectedCOA
        {
            get { return _DtSelectedCOA; }

            set { _DtSelectedCOA = value; }
        }

        public DataTable DtSelectedJournalType
        {
            get { return _DtSelectedJournalType; }

            set { _DtSelectedJournalType = value; }
        }

        public DataTable DtSelectedColumn
        {
            get { return _DtSelectedGLColumn; }

            set { _DtSelectedGLColumn = value; }
        }

        public RefCompany SelectedCompany
        {
            get { return GlobalVar.RefCompany; }
        }

        public IList<qryISBranch> qryISBranch_List
        {
            get { return _qryISBranch_List; }
        }

        public string ExcelFileName
        {
            get { return _ExcelFileName; }
        }

        #region IReport

        public string WindowName
        {
            get { return _WindowName; }
            set { _WindowName = value; }
        }

        public string ReportName
        {
            get { return _ReportName; }
            set { _ReportName = value; }
        }

        public string SelectionFormula
        {
            get { return _SelectionFormula; }
            set { _SelectionFormula = value; }
        }

        public DataTable FormulaFields
        {
            get { return _FormulaFields; }
            set { _FormulaFields = value; }
        }

        public DataTable ParameterFields
        {
            get { return _ParameterFields; }
            set { _ParameterFields = value; }
        }

        #endregion

        #endregion

        #region Events

        private void pnlGL_Load(object sender, EventArgs e)
        {
            _utility = new Utility();
            _presenter = new pnlGLPresenter(this);
            _presenter.LoadReference();
            this.ComputeGLDetails();
        }

        private void btn_GLHeaderBack_Click(object sender, EventArgs e)
        {
            this.swipe(false);
        }

        private void HandleDate(object sender, KeyPressEventArgs e)
        {
            _utility.ValidateKeyPress(ref e, Utility.State.Date, ((MetroFramework.Controls.MetroTextBox)sender));
        }

        private void cal_GLCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            switch (cal_GLCalendar.Tag.ToString().ToUpper())
            {
                case "GLFROM": txtGL_DateFrom.Text = cal_GLCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "GLTO": txtGL_DateTo.Text = cal_GLCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "RMFROM": txtRM_DateFrom.Text = cal_GLCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "RMTO": txtRM_DateTo.Text = cal_GLCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;
            }

            cal_GLCalendar.Visible = false;
        }

        private void cal_GLCalendar_LostFocus(object sender, EventArgs e)
        {
            cal_GLCalendar.Visible = false;
        }

        private void GLTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (GLTabControl.SelectedTab == Tab_GeneralLedger)
            {
                cmbGL_AccountingDate.SelectedItem = _SelectedAcctDateTrx.TrxDateName;
                txtGL_DateFrom.Text = _StartDate.ToString("MM/dd/yyyy");
                txtGL_DateTo.Text = _EndDate.ToString("MM/dd/yyyy");
            }
            else if (GLTabControl.SelectedTab == tab_RptManager)
            {
                RptManager_cmbAcctDate.SelectedItem = _SelectedAcctDateTrx.TrxDateName;
                txtRM_DateFrom.Text = _StartDate.ToString("MM/dd/yyyy");
                txtRM_DateTo.Text = _EndDate.ToString("MM/dd/yyyy");
            }
            else
            {
            }
        }

        #region General Ledger

        private void btnGL_ViewOutput_Click(object sender, EventArgs e)
        {
            if (this.CanViewGeneralLedger())
            {
                _GLViewType = 0;
                _Task = "VIEW GL";
                this.SetViewGLParameter(_Task);
                this.UseBackgroundWorker();
            }
        }

        private void btnGL_Export_Click(object sender, EventArgs e)
        {
            if (this.CanGenerateGL())
            {
                _Task = "EXPORT GL";
                this.SetViewGLParameter(_Task);
                this.UseBackgroundWorker();
            }
        }

        private void cmbGL_Option_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbGL_Option.SelectedItem != null)
            {
                _SelectedOption = cmbGL_Option.SelectedValue.ToString();
            }
            else
            {
                _SelectedOption = String.Empty;
            }

            _presenter.GetSelectedOption();

            dgvGL_COA.DataSource = _DtSelectedCOA;
            dgvGL_JournalType.DataSource = _DtSelectedJournalType;
            dgvGL_Output.DataSource = _DtSelectedGLColumn;
        }

        private void cmbGL_AccountingDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbGL_AccountingDate.SelectedItem != null)
            {
                _SelectedAcctDateTrx = new Domain.Models.RefaccountingDate();
                _SelectedAcctDateTrx = _RefaccountingDate_List.Where(x => x.TrxDateName == cmbGL_AccountingDate.Text).FirstOrDefault();
                _presenter.GetRptStartDate();
                _presenter.GetRptEndDate();

                txtGL_DateFrom.Text = _StartDate.ToString("MM/dd/yyyy");
                txtGL_DateTo.Text = _EndDate.ToString("MM/dd/yyyy");
            }
        }

        private void btnGL_SelectAccountCode_Click(object sender, EventArgs e)
        {
            _PopSelection = new frmPopSelection(frmPopSelection.SelectionType.ChartOfAccount, _DtSelectedCOA);

            if (_PopSelection.ShowDialog() == DialogResult.OK)
            {
                _DtSelectedCOA = new DataTable();
                _DtSelectedCOA = _PopSelection.getSelected();
                dgvGL_COA.DataSource = _DtSelectedCOA;
            }
        }

        private void btnGL_SelectJournalType_Click(object sender, EventArgs e)
        {
            _PopSelection = new frmPopSelection(frmPopSelection.SelectionType.JournalType, _DtSelectedJournalType);

            if (_PopSelection.ShowDialog() == DialogResult.OK)
            {
                _DtSelectedJournalType = new DataTable();
                _DtSelectedJournalType = _PopSelection.getSelected();
                dgvGL_JournalType.DataSource = _DtSelectedJournalType;
            }

        }

        private void btnGL_SelectOutput_Click(object sender, EventArgs e)
        {
            _PopSelection = new frmPopSelection(frmPopSelection.SelectionType.GeneralLedgerOutput, _DtSelectedGLColumn);

            if (_PopSelection.ShowDialog() == DialogResult.OK)
            {
                _DtSelectedGLColumn = new DataTable();
                _DtSelectedGLColumn = _PopSelection.getSelected();
                dgvGL_Output.DataSource = _DtSelectedGLColumn;
            }
        }

        private void btnGL_SelectTerritory_Click(object sender, EventArgs e)
        {
            _PopSelection = new frmPopSelection(frmPopSelection.SelectionType.Territory, _DtSelectedTerritory);

            if (_PopSelection.ShowDialog() == DialogResult.OK)
            {
                _DtSelectedTerritory = new DataTable();
                _DtSelectedTerritory = _PopSelection.getSelected();
                dgvGL_Territory.DataSource = _DtSelectedTerritory;

                if (_DtSelectedDivision != null && _DtSelectedTerritory.Rows.Count > 0)
                {
                    foreach (String division in _DtSelectedDivision.AsEnumerable().Where(a => !_DtSelectedTerritory.AsEnumerable().Any(b => b["TerritoryCode"].ToString() == a["TerritoryCode"].ToString())).Select(a => a["DivisionCode"].ToString()).ToList())
                    {
                        _DtSelectedDivision.Rows.Remove(_DtSelectedDivision.AsEnumerable().Where(a => a["DivisionCode"].ToString() == division).FirstOrDefault());
                    }
                }

                if (_DtSelectedDepartment != null && _DtSelectedTerritory.Rows.Count > 0)
                {
                    foreach (String department in _DtSelectedDepartment.AsEnumerable().Where(a => !_DtSelectedTerritory.AsEnumerable().Any(b => b["TerritoryCode"].ToString() == a["TerritoryCode"].ToString())).Select(a => a["DeptCode"].ToString()).ToList())
                    {
                        _DtSelectedDepartment.Rows.Remove(_DtSelectedDepartment.AsEnumerable().Where(a => a["DeptCode"].ToString() == department).FirstOrDefault());
                    }
                }
            }
        }

        private void btnGL_SelectDivision_Click(object sender, EventArgs e)
        {
            _PopSelection = new frmPopSelection(frmPopSelection.SelectionType.Division, _DtSelectedDivision,
                _DtSelectedTerritory == null ? null : _DtSelectedTerritory.AsEnumerable().Select(a => a["TerritoryCode"].ToString()).ToList(), 
                null);

            if (_PopSelection.ShowDialog() == DialogResult.OK)
            {
                _DtSelectedDivision = new DataTable();
                _DtSelectedDivision = _PopSelection.getSelected();
                dgvGL_Division.DataSource = _DtSelectedDivision;

                if (_DtSelectedDepartment != null && _DtSelectedDivision.Rows.Count > 0)
                {
                    foreach (String department in _DtSelectedDepartment.AsEnumerable().Where(a => !_DtSelectedDivision.AsEnumerable().Any(b => b["DivisionCode"].ToString() == a["DivisionCode"].ToString())).Select(a => a["DeptCode"].ToString()).ToList())
                    {
                        _DtSelectedDepartment.Rows.Remove(_DtSelectedDepartment.AsEnumerable().Where(a => a["DeptCode"].ToString() == department).FirstOrDefault());
                    }
                }
            }
        }

        private void btnGL_SelectDepartment_Click(object sender, EventArgs e)
        {
            _PopSelection = new frmPopSelection(frmPopSelection.SelectionType.Department, _DtSelectedDepartment,
                _DtSelectedTerritory == null ? null : _DtSelectedTerritory.AsEnumerable().Select(a => a["TerritoryCode"].ToString()).ToList(),
                _DtSelectedDivision == null ? null : _DtSelectedDivision.AsEnumerable().Select(a => a["DivisionCode"].ToString()).ToList());

            if (_PopSelection.ShowDialog() == DialogResult.OK)
            {
                _DtSelectedDepartment = new DataTable();
                _DtSelectedDepartment = _PopSelection.getSelected();
                dgvGL_Department.DataSource = _DtSelectedDepartment; 
            }
        }

        private void txtGL_DateFrom_ButtonClick(object sender, EventArgs e)
        {
            Point ptLowerLeft = new Point(0, txtGL_DateFrom.Height);
            ptLowerLeft = txtGL_DateFrom.PointToScreen(ptLowerLeft);
            cal_GLCalendar.Location = new Point((ptLowerLeft.X - 28), (ptLowerLeft.Y - (pnl_GLHeader.Height + GLTabSelector.Height + txtGL_DateFrom.Height)));
            cal_GLCalendar.Tag = txtGL_DateFrom.Tag.ToString();
            cal_GLCalendar.SelectionStart = String.IsNullOrWhiteSpace(txtGL_DateFrom.Text) == true ? DateTime.Now : Convert.ToDateTime(txtGL_DateFrom.Text);
            cal_GLCalendar.Visible = true;
            this.ActiveControl = cal_GLCalendar;
        }

        private void txtGL_DateTo_ButtonClick(object sender, EventArgs e)
        {
            Point ptLowerLeft = new Point(0, txtGL_DateTo.Height);
            ptLowerLeft = txtGL_DateTo.PointToScreen(ptLowerLeft);
            cal_GLCalendar.Location = new Point((ptLowerLeft.X - 28), (ptLowerLeft.Y - (pnl_GLHeader.Height + GLTabSelector.Height + txtGL_DateTo.Height)));
            cal_GLCalendar.Tag = txtGL_DateTo.Tag.ToString();
            cal_GLCalendar.SelectionStart = String.IsNullOrWhiteSpace(txtGL_DateTo.Text) == true ? DateTime.Now : Convert.ToDateTime(txtGL_DateTo.Text);
            cal_GLCalendar.Visible = true;
            this.ActiveControl = cal_GLCalendar;
        }

        private void dgvGL_Details_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            this.ComputeGLDetails();
        }

        private void dgvGL_Details_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            this.ComputeGLDetails();
        }

        #endregion

        //private void strip_ViewDetails_Click(object sender, EventArgs e)
        //{
        //    if (dgv_GLDetails.SelectedRows.Count == 1)
        //    {
        //        _NewTab = new frmNewTab();

        //        switch (dgv_GLDetails.SelectedRows[0].Cells["Dtl_SourceType"].Value.ToString().ToUpper())
        //        {
        //            case "BNK":
        //            case "CM":
        //            case "DM": _NewTab.ShowCMDM(dgv_GLDetails.SelectedRows[0].Cells["Dtl_SourceDoc"].Value.ToString(), false); break;

        //            case "COL": _NewTab.ShowCollection(dgv_GLDetails.SelectedRows[0].Cells["Dtl_SourceDoc"].Value.ToString(), false); break;

        //            case "JV": _NewTab.ShowJV(dgv_GLDetails.SelectedRows[0].Cells["Dtl_SourceDoc"].Value.ToString(), false); break;
        //        }
        //    }
        //}

        #region BSIS

        private void BSReport_btnPrint_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(BSReport_cmbTrxYear.Text))
            {
                return;
            }

            _BSTrxYear = Convert.ToInt32(BSReport_cmbTrxYear.Text);
            _Task = "BS EXCEL";
            this.UseBackgroundWorker();

            //Button btnSender = (Button)sender;
            //Point ptLowerLeft = new Point(0, btnSender.Height);
            //ptLowerLeft = btnSender.PointToScreen(ptLowerLeft);

            //BSIS_MenuStrip.Show(ptLowerLeft); 
        }

        private void BSReport_btnRefresh_Click(object sender, EventArgs e)
        {
            BSReport_cmbTrxYear.Text = "";
        }

        private void BSIS_TsPrintBS_Click(object sender, EventArgs e)
        {

        }

        private void BSIS_TsPrintIS_Click(object sender, EventArgs e)
        {
            _BSTrxYear = Convert.ToInt32(BSReport_cmbTrxYear.Text);
            _Task = "IS EXCEL";
            this.UseBackgroundWorker();
        }

        #endregion

        #region Report Manager

        private void RptManager_cmbAcctDate_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RptManager_cmbAcctDate.SelectedItem != null)
            {
                _SelectedAcctDateTrx = new Domain.Models.RefaccountingDate();
                _SelectedAcctDateTrx = _RefaccountingDate_List.Where(x => x.TrxDateName == RptManager_cmbAcctDate.Text).FirstOrDefault();
                _presenter.GetRptStartDate();
                _presenter.GetRptEndDate();

                txtRM_DateFrom.Text = _StartDate.ToString("MM/dd/yyyy");
                txtRM_DateTo.Text = _EndDate.ToString("MM/dd/yyyy");
            }
        }

        private void RptManager_btnLookUp_Click(object sender, EventArgs e)
        {
            if (this.CanViewReport())
            {
                GetRptManagerCriteria();
                _Task = "VIEW RPT " + RptManager_cmbBookType.SelectedValue.ToString();
                this.UseBackgroundWorker();
            }
        }

        private void RptManager_btnGenPdf_Click(object sender, EventArgs e)
        {
            if (this.CanExportReport() && !backgroundWorker1.IsBusy)
            {
                //GetRptManagerCriteria();
                //_RptFileExtension = ".pdf";
                //_Task = "GENERATE " + RptManager_cmbBookType.SelectedValue.ToString();
                //_ReturnRptPath = Path.Combine(_RptManager_LocalPath, RptManager_cmbBookType.Text, RptManager_cmbRptType.Text);
                //this.UseBackgroundWorker();

                _StartDate = String.IsNullOrWhiteSpace(txtRM_DateFrom.Text) ? new DateTime(1900, 01, 01) : Convert.ToDateTime(txtRM_DateFrom.Text);
                _EndDate = String.IsNullOrWhiteSpace(txtRM_DateTo.Text) ? new DateTime(1900, 01, 01) : Convert.ToDateTime(txtRM_DateTo.Text);

                GetRptManagerCriteria();
                _RptFileExtension = ".pdf";
                _RptOutput = comboBox1.Text;
                _Task = "GENERATE " + RptManager_cmbBookType.SelectedValue.ToString();
                _ReturnRptPath = Path.Combine(_RptManager_LocalPath, RptManager_cmbBookType.Text, RptManager_cmbRptType.Text);

                _Loading = new frmLoading(this);
                _Loading.Show();
                backgroundWorker2.RunWorkerAsync();
            }
        }

        private void RptManager_btnGenExcel_Click(object sender, EventArgs e)
        {
            if (this.CanExportReport() && !backgroundWorker1.IsBusy)
            {
                //GetRptManagerCriteria();
                //_RptFileExtension = ".xlsx";
                //_Task = "GENERATE " + RptManager_cmbBookType.SelectedValue.ToString();
                //_ReturnRptPath = Path.Combine(_RptManager_LocalPath, RptManager_cmbBookType.Text, RptManager_cmbRptType.Text);

                //switch (RptManager_cmbRptType.Text.ToUpper())
                //{
                //    case "INCOME STATEMENT - BRANCH":
                //        frmISBranch _frmISBranch = new frmISBranch();
                //        _frmISBranch.ShowDialog();

                //        if (_frmISBranch.SelectedBranchList == null)
                //        {
                //            return;
                //        }

                //        if (_frmISBranch.SelectedBranchList.Count <= 0)
                //        {
                //            return;
                //        }

                //        _qryISBranch_List = new List<qryISBranch>();
                //        _qryISBranch_List = _frmISBranch.SelectedBranchList;

                //        break;
                //}

                //this.UseBackgroundWorker();

                _StartDate = String.IsNullOrWhiteSpace(txtRM_DateFrom.Text) ? new DateTime(1900, 01, 01) : Convert.ToDateTime(txtRM_DateFrom.Text);
                _EndDate = String.IsNullOrWhiteSpace(txtRM_DateTo.Text) ? new DateTime(1900, 01, 01) : Convert.ToDateTime(txtRM_DateTo.Text);

                GetRptManagerCriteria();
                _RptFileExtension = ".xlsx";
                _RptOutput = comboBox1.Text;
                _Task = "GENERATE " + RptManager_cmbBookType.SelectedValue.ToString();
                _ReturnRptPath = Path.Combine(_RptManager_LocalPath, RptManager_cmbBookType.Text, RptManager_cmbRptType.Text);

                switch (RptManager_cmbRptType.Text.ToUpper())
                {
                    case "INCOME STATEMENT - BRANCH":
                        frmISBranch _frmISBranch = new frmISBranch();
                        _frmISBranch.ShowDialog();

                        if (_frmISBranch.SelectedBranchList == null)
                        {
                            return;
                        }

                        if (_frmISBranch.SelectedBranchList.Count <= 0)
                        {
                            return;
                        }

                        _qryISBranch_List = new List<qryISBranch>();
                        _qryISBranch_List = _frmISBranch.SelectedBranchList;

                        break;
                }

                _Loading = new frmLoading(this);
                _Loading.Show();
                backgroundWorker2.RunWorkerAsync();
            }
        }

        private void RptManager_btnGenTxtFile_Click(object sender, EventArgs e)
        {
            if (this.CanExportReport() && !backgroundWorker1.IsBusy)
            {
                //GetRptManagerCriteria();
                //_RptFileExtension = ".csv";
                //_Task = "GENERATE " + RptManager_cmbBookType.SelectedValue.ToString();
                //_ReturnRptPath = Path.Combine(_RptManager_LocalPath, RptManager_cmbBookType.Text, RptManager_cmbRptType.Text);
                //this.UseBackgroundWorker();

                _StartDate = String.IsNullOrWhiteSpace(txtRM_DateFrom.Text) ? new DateTime(1900, 01, 01) : Convert.ToDateTime(txtRM_DateFrom.Text);
                _EndDate = String.IsNullOrWhiteSpace(txtRM_DateTo.Text) ? new DateTime(1900, 01, 01) : Convert.ToDateTime(txtRM_DateTo.Text);

                GetRptManagerCriteria();
                _RptFileExtension = ".csv";
                _RptOutput = comboBox1.Text;
                _Task = "GENERATE " + RptManager_cmbBookType.SelectedValue.ToString();
                _ReturnRptPath = Path.Combine(_RptManager_LocalPath, RptManager_cmbBookType.Text, RptManager_cmbRptType.Text);

                _Loading = new frmLoading(this);
                _Loading.Show();
                backgroundWorker2.RunWorkerAsync();
            }
        }

        private void RptManager_btnRefresh_Click(object sender, EventArgs e)
        {
            //RptManager_dgvRptDetails.DataSource = null;
            //RptManager_dgvRptDetails.Refresh();
            //RptManager_lblTotalRows.Text = "Total Rows: 0";

            GetRptManagerCriteria();
            _RptFileExtension = ".pdf";
            _Task = "GENERATE " + RptManager_cmbBookType.SelectedValue.ToString();
            _ReturnRptPath = Path.Combine(_RptManager_LocalPath, RptManager_cmbBookType.Text, RptManager_cmbRptType.Text);

            _Loading = new frmLoading(this);
            _Loading.Show();
            backgroundWorker2.RunWorkerAsync();
        }

        private void txtRM_DateFrom_ButtonClick(object sender, EventArgs e)
        {
            Point ptLowerLeft = new Point(0, txtRM_DateFrom.Height);
            ptLowerLeft = txtRM_DateFrom.PointToScreen(ptLowerLeft);
            cal_GLCalendar.Location = new Point((ptLowerLeft.X - 28), (ptLowerLeft.Y - (pnl_GLHeader.Height + GLTabSelector.Height + txtRM_DateFrom.Height)));
            cal_GLCalendar.Tag = txtRM_DateFrom.Tag.ToString();
            cal_GLCalendar.SelectionStart = String.IsNullOrWhiteSpace(txtRM_DateFrom.Text) == true ? DateTime.Now : Convert.ToDateTime(txtRM_DateFrom.Text);
            cal_GLCalendar.Visible = true;
            this.ActiveControl = cal_GLCalendar;
        }

        private void txtRM_DateTo_ButtonClick(object sender, EventArgs e)
        {
            Point ptLowerLeft = new Point(0, txtRM_DateTo.Height);
            ptLowerLeft = txtRM_DateTo.PointToScreen(ptLowerLeft);
            cal_GLCalendar.Location = new Point((ptLowerLeft.X - 28), (ptLowerLeft.Y - (pnl_GLHeader.Height + GLTabSelector.Height + txtRM_DateTo.Height)));
            cal_GLCalendar.Tag = txtRM_DateTo.Tag.ToString();
            cal_GLCalendar.SelectionStart = String.IsNullOrWhiteSpace(txtRM_DateTo.Text) == true ? DateTime.Now : Convert.ToDateTime(txtRM_DateTo.Text);
            cal_GLCalendar.Visible = true;
            this.ActiveControl = cal_GLCalendar;
        }

        private void RptManager_cmbBookType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (RptManager_cmbBookType.SelectedItem != null && _RefAccountingRptType_List != null)
            {
                RptManager_cmbRptType.DataSource = _RefAccountingRptType_List.Where(x => x.BookID == RptManager_cmbBookType.SelectedValue.ToString()).Select(x => x.RptDesc).ToList();
                RptManager_cmbRptType.SelectedIndex = 0;
            }
        }

        private void RptManager_dgvRptDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            RptManager_dgvRptDetails.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            RptManager_dgvRptDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            RptManager_dgvRptDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            RptManager_lblTotalRows.Text = "Total Rows: " + _DtRptManagerReport.Rows.Count.ToString("N0");
        }

        private void RptManager_dgvRptDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            RptManager_lblTotalRows.Text = "Total Rows: " + _DtRptManagerReport.Rows.Count.ToString("N0");
        }

        #endregion

        #endregion

        #region BackgroundWorker

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            //_presenter.UpdateGLAccountNameToLatest();

            switch (_Task.ToUpper())
            {
                case "VIEW GL": _presenter.LoadGLReport(); break;

                case "EXPORT GL": _presenter.ExportGLReport(); break;

                case "TRIAL CRYSTAL": _presenter.TrialBalanceCrystal(); break;

                case "BS EXCEL": _presenter.ExportBalanceSheetExcel(); break;


                case "VIEW RPT CRJ": _presenter.LoadCashReceiptsJournal(); break;

                case "VIEW RPT PJ": _presenter.ViewRptData(); break;

                case "VIEW RPT GL": _presenter.LoadGeneralLedger(); break;

                case "VIEW RPT GJ": _presenter.LoadGeneralJournal(); break;

                case "VIEW RPT TB": _presenter.LoadTrialBalance(); break;


                //case "GENERATE CRJ": _presenter.GenerateCashReceiptsJournal(); break;
                case "GENERATE CRJ": _presenter.CreateCRJCrystal(); break;

                case "GENERATE PJ": _presenter.GeneratePJCrystalRpt(); break;

                //case "GENERATE GL": _presenter.GenerateGeneralLedger(); break;
                case "GENERATE GL": _presenter.CreateGeneralLedgerCrystal(); break;

                //case "GENERATE GJ": _presenter.GenerateGeneralJournal(); break;
                case "GENERATE GJ": _presenter.CreateGeneralJournalCrystal(); break;

                case "GENERATE TB": _presenter.GenerateTrialBalance(); break;

                case "GENERATE IS": _presenter.GenerateISBranch(); break; 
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
                    case "VIEW GL": dgvGL_Details.DataSource = _DtGLReport; break;

                    case "TRIAL CRYSTAL": frmReportViewer TransmittalReportViewer = new frmReportViewer(this);
                                          TransmittalReportViewer.Show();
                                          break;

                    case "VIEW RPT PJ": 
                    case "VIEW RPT GL":
                    case "VIEW RPT GJ":
                    case "VIEW RPT TB":
                    case "VIEW RPT CRJ": RptManager_dgvRptDetails.DataSource = null;
                                         RptManager_dgvRptDetails.DataSource = _DtRptManagerReport;
                                         _utility.FormatDataGridView(ref RptManager_dgvRptDetails, false, false, false);
                                         break;

                    case "GENERATE PJ":
                    case "GENERATE CRJ":
                    case "GENERATE GJ":
                    case "GENERATE GL":  _Loading.LoadingUpdate(85, "Converting to file 85 %");

                                         frmReportViewer reportViewer = new frmReportViewer(this);

                                         switch (_RptFileExtension)
                                         {
                                             case ".pdf": reportViewer.ExportToFileFormat(ConfigurationManager.AppSettings.Get("GL_Path") + _Task.Split(' ').LastOrDefault().ToUpper() + DateTime.Now.ToString("_MMddyy_hhmmtt") + _RptFileExtension, CrystalDecisions.Shared.ExportFormatType.PortableDocFormat); break;

                                             case ".xlsx": reportViewer.DownloadToExcel(_ExcelFileName = ConfigurationManager.AppSettings.Get("GL_Path") + _Task.Split(' ').LastOrDefault().ToUpper() + DateTime.Now.ToString("_MMddyy_hhmmtt") + _RptFileExtension);
                                                 _Loading.LoadingUpdate(90, "Converting to file 90 %");
                                                 _presenter.ConvertToXLSX(_Task.Split(' ').LastOrDefault().ToUpper(), reportViewer.getTotalPage());
                                                 break;

                                             case ".csv": reportViewer.ExportToFileFormat(ConfigurationManager.AppSettings.Get("GL_Path") + _Task.Split(' ').LastOrDefault().ToUpper() + DateTime.Now.ToString("_MMddyy_hhmmtt") + _RptFileExtension, CrystalDecisions.Shared.ExportFormatType.CharacterSeparatedValues); break;
                                         }
                                         //reportViewer.Show();
                                         _Loading.LoadingUpdate(100, "Converting to file 100 %");
                                         break;
                }
            }
        }


        private void backgroundWorker2_DoWork(object sender, DoWorkEventArgs e)
        {
            _Loading.Invoke(new Action(() => _Loading.LoadingUpdate(0, "Generating report ...")));

            List<Tuple<DateTime, DateTime>> _DateSelection = new List<Tuple<DateTime, DateTime>>();

            switch (_RptOutput.ToUpper())
            {
                case "CUSTOM": _DateSelection.Add(new Tuple<DateTime, DateTime>(_StartDate, _EndDate)); break;

                case "MONTHLY":
                    for (int _year = _StartDate.Year; _year <= _EndDate.Year; _year++)
                    {
                        int _SMonth, _EMonth, _SDate, _EDate;

                        if (_year == _StartDate.Year) { _SMonth = _StartDate.Month; }
                        else { _SMonth = 1; }

                        if (_year == _EndDate.Year) { _EMonth = _EndDate.Month; }
                        else { _EMonth = 12; }

                        for (int _month = _SMonth; _month <= _EMonth; _month++)
                        {
                            if (_year == _StartDate.Year && _month == _StartDate.Month) { _SDate = _StartDate.Day; }
                            else { _SDate = 1; }

                            if (_year == _EndDate.Year && _month == _EndDate.Month) { _EDate = _EndDate.Day; }
                            else { _EDate = DateTime.DaysInMonth(_year, _month); }

                            _DateSelection.Add(new Tuple<DateTime, DateTime>(new DateTime(_year, _month, _SDate), new DateTime(_year, _month, _EDate)));
                        }
                    } 
                    break;

                case "QUARTERLY":
                    for (int _year = _StartDate.Year; _year <= _EndDate.Year; _year++)
                    {
                        int _SQuarter, _EQuarter, _QSDate, _QEDate, _QSMonth, _QEMonth;

                        if (_year == _StartDate.Year) { _SQuarter = (_StartDate.Month + 2) / 3; }
                        else { _SQuarter = 1; }

                        if (_year == _EndDate.Year) { _EQuarter = (_EndDate.Month + 2) / 3; }
                        else { _EQuarter = 4; }

                        for (int _Quarter = _SQuarter; _Quarter <= _EQuarter; _Quarter++)
                        {
                            if (_year == _StartDate.Year && ((_StartDate.Month + 2) / 3) == _Quarter) { _QSMonth = _StartDate.Month; _QSDate = _StartDate.Day; }
                            else { _QSMonth = (_Quarter * 3) - 2; _QSDate = 1; }

                            if (_year == _EndDate.Year && ((_EndDate.Month + 2) / 3) == _Quarter) { _QEMonth = _EndDate.Month; _QEDate = _EndDate.Day; }
                            else { _QEMonth = (_Quarter * 3); _QEDate = DateTime.DaysInMonth(_year, (_Quarter * 3)); }

                            _DateSelection.Add(new Tuple<DateTime, DateTime>(new DateTime(_year, _QSMonth, _QSDate), new DateTime(_year, _QEMonth, _QEDate)));
                        }
                    }
                    break;

                case "ANNUALLY":
                    for (int _year = _StartDate.Year; _year <= _EndDate.Year; _year++)
                    {
                        int _SMonth, _EMonth, _SDate, _EDate;

                        if (_year == _StartDate.Year) { _SMonth = _StartDate.Month; _SDate = _StartDate.Day; }
                        else { _SMonth = 1; _SDate = 1; }

                        if (_year == _EndDate.Year) { _EMonth = _EndDate.Month; _EDate = _EndDate.Day; }
                        else { _EMonth = 12; _EDate = DateTime.DaysInMonth(_year, _EMonth); }

                        _DateSelection.Add(new Tuple<DateTime, DateTime>(new DateTime(_year, _SMonth, _SDate), new DateTime(_year, _EMonth, _EDate)));
                    }
                    break;
            }

            foreach (var _range in _DateSelection)
            {
                _StartDate = _range.Item1;
                _EndDate = _range.Item2;

                _Loading.Invoke(new Action(() => _Loading.LoadingUpdate(((_DateSelection.IndexOf(_range) + 1) / _DateSelection.Count) * 99, "Generating Report " + (_DateSelection.IndexOf(_range) + 1) + "/" + _DateSelection.Count)));

                switch (_RptOutput.ToUpper())
                {
                    case "CUSTOM": _ExcelFileName = ConfigurationManager.AppSettings.Get("GL_Path") + _Task.Split(' ').LastOrDefault().ToUpper() + DateTime.Now.ToString("_MMddyy_hhmmtt") + _RptFileExtension; break;

                    case "MONTHLY": _ExcelFileName = ConfigurationManager.AppSettings.Get("GL_Path") + _Task.Split(' ').LastOrDefault().ToUpper() + _StartDate.ToString("_MMMyy").ToUpper() + DateTime.Now.ToString("_MMddyy_hhmmtt") + _RptFileExtension; break;

                    case "QUARTERLY": _ExcelFileName = ConfigurationManager.AppSettings.Get("GL_Path") + _Task.Split(' ').LastOrDefault().ToUpper() + _StartDate.ToString("_yyyy").ToUpper() + "Q" + ((_StartDate.Month + 2) / 3).ToString() + DateTime.Now.ToString("_MMddyy_hhmmtt") + _RptFileExtension; break;

                    case "ANNUALLY": _ExcelFileName = ConfigurationManager.AppSettings.Get("GL_Path") + _Task.Split(' ').LastOrDefault().ToUpper() + _EndDate.ToString("_yyyy").ToUpper() + DateTime.Now.ToString("_MMddyy_hhmmtt") + _RptFileExtension; break;
                }

                switch (_Task.ToUpper())
                {
                    case "GENERATE CRJ": _presenter.CreateCRJCrystal(); break;

                    case "GENERATE PJ": _presenter.GeneratePJCrystalRpt(); break;

                    case "GENERATE GL": _presenter.CreateGeneralLedgerCrystal(); break;

                    case "GENERATE GJ": _presenter.CreateGeneralJournalCrystal(); break;

                    case "GENERATE TB": if (_RptFileExtension == ".pdf") { _presenter.TrialBalanceCrystal(); }
                                        else { _presenter.GenerateTrialBalance(); } 
                                        break;

                    //case "GENERATE IS": _presenter.GenerateISBranch(); break;
                }

                _Loading.Invoke(new Action(() => _Loading.LoadingUpdate(((_DateSelection.IndexOf(_range) + 1) / _DateSelection.Count) * 99, "Converting to file " + (_DateSelection.IndexOf(_range) + 1) + "/" + _DateSelection.Count)));

                if (_Task.ToUpper() != "GENERATE TB" || (_Task.ToUpper() == "GENERATE TB" && _RptFileExtension == ".pdf"))
                {
                    frmReportViewer reportViewer = new frmReportViewer(this);

                    switch (_RptFileExtension)
                    {
                        case ".pdf": reportViewer.ExportToFileFormat(_ExcelFileName, CrystalDecisions.Shared.ExportFormatType.PortableDocFormat); break;

                        case ".xlsx": reportViewer.DownloadToExcel(_ExcelFileName);
                                      _presenter.ConvertToXLSX(_Task.Split(' ').LastOrDefault().ToUpper(), reportViewer.getTotalPage());
                                      break;

                        case ".csv": reportViewer.ExportToFileFormat(_ExcelFileName, CrystalDecisions.Shared.ExportFormatType.CharacterSeparatedValues); break;
                    }
                }
            }
        }

        private void backgroundWorker2_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _Loading.LoadingUpdate(100, "Generation of report success!");
        }

        #endregion 

        private void dgvGL_Details_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            _utility.DgvChangeSortColor(sender, e);
        }


        public IList<qryCommercialLoans> ListCommercialLoans
        {
            set { throw new NotImplementedException(); }
        }

        public DataTable DtSelectedTerritory
        {
            get { return _DtSelectedTerritory; }

            set { _DtSelectedTerritory = value; }
        }

        public DataTable DtSelectedDivision
        {
            get { return _DtSelectedDivision; }

            set { _DtSelectedDivision = value; }
        }

        public DataTable DtSelectedDepartment
        {
            get { return _DtSelectedDepartment; }

            set { _DtSelectedDepartment = value; }
        }

        public IList<string> TerritoryFilter
        {
            get { return _TerritoryFilter; }
        }

        public IList<string> DivisionFilter
        {
            get { return _DivisionFilter; }
        }

        public IList<string> DepartmentFilter
        {
            get { return _DepartmentFilter; }
        }

        private void pnlGL_Parameters_SizeChanged(object sender, EventArgs e)
        {
            //if (pnlGL_Parameters.HorizontalScroll.Visible == true)
            //{
            //    pnlGL_Parameters.Size = new Size(pnlGL_Parameters.Size.Width, pnlGL_Parameters.Size.Height + 5);
            //}
        }


        public IList<RefGLSourceType> ListRefGLSourceType
        {
            set
            {
                cmbGL_JournalType.DataSource = value.OrderBy(a => a.Description).ToList();
                //comboBox1.ValueMember = "SourceType";
                //comboBox1.DisplayMember = "Description";
                cmbGL_JournalType.SelectedIndex = -1;
                //comboBox1.AutoCompleteMode = AutoCompleteMode.Suggest;
                //comboBox1.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
        }


        public IList<TblChartOfAccountsTerritory> ListRefTerritory
        {
            set
            {
                cmbGL_Territory.DataSource = value.OrderBy(a => a.TerritoryCode).ToList();
                //cmbGL_Territory.ValueMember = "AccountCode";
                //cmbGL_Territory.DisplayMember = "TerritoryCode";
                cmbGL_Territory.SelectedIndex = -1;
                //cmbGL_Territory.AutoCompleteMode = AutoCompleteMode.Suggest;
                //cmbGL_Territory.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
        }

        public IList<TblChartOfAccountsDivision> ListRefDivision
        {
            set 
            { 
                _ListRefDivision = value;

                cmbGL_Division.DataSource = _ListRefDivision.OrderBy(a => a.DivisionCode).ToList();
                cmbGL_Division.SelectedIndex = -1;
            }
        }

        public IList<qryAccountCodes> ListRefDepartment
        {
            set 
            { 
                _ListRefDepartment = value;

                cmbGL_Department.DataSource = _ListRefDepartment.OrderBy(a => a.DeptCode).ToList();
                cmbGL_Department.SelectedIndex = -1;
            }
        }

        private void cmbGL_Territory_TextChanged(object sender, EventArgs e)
        {
            if (_ListRefDivision != null)
            {
                if (cmbGL_Territory.SelectedItem != null)
                {
                    cmbGL_Division.DataSource = _ListRefDivision.Where(a => a.TerritoryCode == cmbGL_Territory.Text).OrderBy(a => a.DivisionCode).ToList();
                }
                else
                {
                    cmbGL_Division.DataSource = _ListRefDivision.OrderBy(a => a.DivisionCode).ToList();
                }

                cmbGL_Division.SelectedIndex = -1;
            }

            if (_ListRefDepartment != null)
            {
                if (cmbGL_Territory.SelectedItem != null)
                {
                    cmbGL_Department.DataSource = _ListRefDepartment.Where(a => a.TerritoryCode == cmbGL_Territory.Text).OrderBy(a => a.DeptCode).ToList();
                }
                else
                {
                    cmbGL_Department.DataSource = _ListRefDepartment.OrderBy(a => a.DeptCode).ToList();
                }

                cmbGL_Department.SelectedIndex = -1;
            }
        }

        private void cmbGL_Division_TextChanged(object sender, EventArgs e)
        {
            if (_ListRefDepartment != null)
            {
                if (cmbGL_Division.SelectedItem != null)
                {
                    cmbGL_Department.DataSource = _ListRefDepartment.Where(a => a.DivisionCode == cmbGL_Division.Text).OrderBy(a => a.DeptCode).ToList();
                }
                else
                {
                    cmbGL_Department.DataSource = _ListRefDepartment.OrderBy(a => a.DeptCode).ToList();
                }

                cmbGL_Department.SelectedIndex = -1;
            }
        }

        public IList<RefAccountingRptOutput> RefAccountingRptOutput
        {
            set
            {
                comboBox1.DataSource = value.OrderBy(a => a.Hierarchy).ToList();
                comboBox1.ValueMember = "OutputName";
                comboBox1.DisplayMember = "OutputName";
                comboBox1.SelectedIndex = -1;
            }
        }
    }
}
