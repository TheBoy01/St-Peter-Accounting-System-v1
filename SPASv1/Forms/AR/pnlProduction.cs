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
using SPASv1.Forms.ActionFrm;
using SPASv1.Presentation.Interfaces;
using SPASv1.Presentation.Presenters;
using SPASv1.Domain.Models;
using MaterialSkin.Controls;
using SPASv1.Domain.Views;
using System.Configuration;

namespace SPASv1.Forms.AR
{
    public partial class pnlProduction : pnlSlider, IProductionView
    {
        #region Variables

        private Form _owner;
        private Utility _utility;
        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmLoading _Loading;
        private bool _NewProd;
        private bool _EditProd;
        private bool _isSuccess;
        private pnlProductionPresenter _presenter;
        private IList<Domain.Models.RefProductionType> _RefProductionType;
        private string _Task;
        private int _LoadingValue;
        private Domain.Models.TblProductionHdr _TblProductionHdr;
        private frmLookUp _frmLookUp;
        private DataTable _DtProductionDtl;
        private Domain.Models.TblProdCollectionHdr _TblProdCollectionHdr;
        private DataTable _DtCollectionDtl;
        private DataTable _DtProdBatch;
        private Domain.Models.TblProductionBatch _TblProductionBatch;
        private frmNewTab _NewTab;
        private bool _CanDoTask;
        private IList<TblChartOfAccounts> _ListTblChartOfAccounts;
        private IList<Domain.Views.qryAccountCodes> _ListqryAccountCodes;
        private AutoCompleteStringCollection _UserSuggest;
        private IList<TblCustomer> _ListTblCustomer;
        private IList<vw_ProdCollection> _ListVwProdCollection;
        private Domain.Views.vw_ProdCollection _vw_ProdCollection;
        private IList<vw_Production> _ListvwProduction;
        private Domain.Views.vw_Production _vw_Production;
        private OpenFileDialog _ofd;
        private string _ExcelFile;

        private String _LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("LoaderTemplate_Path");
        private String _LoaderPath = ConfigurationManager.AppSettings.Get("JV_Loader");

        #endregion

        public pnlProduction(Form owner) : base(owner)
        {
            InitializeComponent();
            MaterialSkinColorScheme.MaterialColorScheme();

            _owner = owner;
            _owner.Text = this.Tag.ToString() + " - " + ARTabControl.SelectedTab.Tag.ToString();
            _utility = new Utility();
            _presenter = new pnlProductionPresenter(this);

            dgv_ProdEntry.AutoGenerateColumns = false;
            dgv_CollectionEntry.AutoGenerateColumns = false;
            dgv_ForPosting.AutoGenerateColumns = false;

            cal_ProdCalendar.LostFocus += cal_ProdCalendar_LostFocus;
            backgroundWorker1.WorkerReportsProgress = true;
            backgroundWorker1.ProgressChanged += backgroundWorker1_ProgressChanged;
            bgReference.WorkerReportsProgress = true;
            bgReference.ProgressChanged += bgReference_ProgressChanged;
            bgReference.RunWorkerAsync();

            this.DefaultProd();
        }

        #region Function

        public void ARNewTab(bool isProd, bool posting)
        {
            pnl_ARHeaderSeperator.Visible = false;
            btn_ARHeaderBack.Visible = false;
            this.NewTab();

            if (posting)
            {
                ARTabControl.SelectedTab = tab_Posting;
                return;
            }

            switch (isProd)
            {
                case true: ARTabControl.SelectedTab = tab_Production; break;

                case false: ARTabControl.SelectedTab = tab_Collection; break;
            }
        }

        public void LoadProduction(int SelectedRefNo)
        {
            _EditProd = false;
            _Task = "LOAD PROD";
            _utility.Clear(pnl_ProdForm);
            _TblProductionHdr = new Domain.Models.TblProductionHdr { ReferenceNo = SelectedRefNo };
            this.EnableButtons("LOAD");
            this.EnableControls(false, pnl_ProdForm);
            this.UseBackgroundWorker();

            txt_ProdRefNo.Enabled = true;
            txt_ProdRefNo.ShowButton = true;
        }

        public void LoadCollection(int SelectedRefNo)
        {
            _NewProd = false;
            _EditProd = false;
            _Task = "LOAD COL";
            _utility.Clear(pnl_ColForm);
            _TblProdCollectionHdr = new Domain.Models.TblProdCollectionHdr { ReferenceNo = SelectedRefNo };
            this.EnableButtons("LOAD COL");
            this.EnableControls(false, pnl_ColForm);
            this.UseBackgroundWorker();

            txt_ColRefNo.Enabled = true;
            txt_ColRefNo.ShowButton = true;
        }

        private void DefaultProd()
        {
            _utility.Clear(pnl_ProdForm);
            _EditProd = false;
            _presenter.NewProductionEntrySource();

            this.EnableButtons("PROD");
            this.EnableControls(false, pnl_ProdForm);
            this.ControlVisible(false, new List<Control>() { lbl_ProdFormStatus });
            PanelAnimation.ShowAnimation(pnl_ProdDetailsRightObj, 0);

            txt_ProdRefNo.Enabled = true;
            txt_ProdRefNo.ShowButton = true;
            dgv_ProdEntry.ReadOnly = true;
            dgv_ProdEntry.AllowUserToAddRows = false;
        }

        private void DefaultCol()
        {
            _NewProd = false;
            _EditProd = false;
            _utility.Clear(pnl_ColForm);
            _presenter.NewCollectionEntrySource();

            this.EnableButtons("COL");
            this.EnableControls(false, pnl_ColForm);

            txt_ColRefNo.Enabled = true;
            txt_ColRefNo.ShowButton = true;
            lbl_ColFormStatus.Visible = false;
            dgv_CollectionEntry.ReadOnly = true;
            dgv_CollectionEntry.AllowUserToAddRows = false;
        }

        private void AtNeed()
        {
            _utility.Clear(pnl_ProdDetailsRight);
            this.ControlVisible(true, new List<Control>() { lbl_ProdTaxSched, lbl_ProdDiscount, txt_ProdTaxSchedule, txt_ProdDiscount });

            lbl_ProdTaxSched.Location = new Point(425, 2);
            lbl_ProdOnAccount.Location = new Point(425, 30);
            lbl_ProdSales.Location = new Point(425, 58);
            lbl_ProdDiscount.Location = new Point(425, 86);
            lbl_ProdTotal.Location = new Point(425, 114);

            txt_ProdTaxSchedule.Location = new Point(575, 2);
            txt_ProdOnAccount.Location = new Point(575, 30);
            txt_ProdSales.Location = new Point(575, 58);
            txt_ProdDiscount.Location = new Point(575, 86);
            txt_ProdTotal.Location = new Point(575, 114);
        }

        private void PreNeed()
        {
            _utility.Clear(pnl_ProdDetailsRight);
            this.ControlVisible(false, new List<Control>() { lbl_ProdTaxSched, lbl_ProdDiscount, txt_ProdTaxSchedule, txt_ProdDiscount});

            lbl_ProdOnAccount.Location = new Point(425, 2);
            lbl_ProdSales.Location = new Point(425, 30);
            lbl_ProdTotal.Location = new Point(425, 58);

            txt_ProdOnAccount.Location = new Point(575, 2);
            txt_ProdSales.Location = new Point(575, 30);
            txt_ProdTotal.Location = new Point(575, 58);
        }

        private void EditProduction()
        {
            _EditProd = true;
            _Task = "EDIT PROD";

            this.EnableButtons("EDIT");
            this.EnableControls(true, pnl_ProdForm);

            txt_ProdRefNo.ShowButton = false;
            dgv_ProdEntry.ReadOnly = false;
            dgv_ProdEntry.AllowUserToAddRows = true;
        }

        private void NewCollection()
        {
            _NewProd = true;
            _EditProd = false;
            _Task = "NEW COL";
            _utility.Clear(pnl_ColForm);
            _presenter.NewCollectionEntrySource();

            this.EnableButtons("NEW COL"); 
            this.EnableControls(true, pnl_ColForm);

            txt_ColRefNo.ShowButton = false;
            dgv_CollectionEntry.ReadOnly = false;
            dgv_CollectionEntry.AllowUserToAddRows = true;
        }

        private void EditCollection()
        {
            _NewProd = false;
            _EditProd = true;
            _Task = "EDIT COL";

            this.EnableButtons("EDIT COL");
            this.EnableControls(true, pnl_ColForm);

            txt_ColRefNo.ShowButton = false;
            dgv_CollectionEntry.ReadOnly = false;
            dgv_CollectionEntry.AllowUserToAddRows = true;
        }

        private void LoadForPosting()
        {
            _Task = "LOAD POST";
            this.UseBackgroundWorker();
        }

        private void EnableControls(bool isEnable, Control _panel)
        {
            foreach (Control _ctrl in _panel.Controls)
            {
                if (_ctrl is MetroFramework.Controls.MetroTextBox ||
                        _ctrl is MetroFramework.Controls.MetroDateTime ||
                        _ctrl is ComboBox || _ctrl is DataGridView || _ctrl is Button)
                {
                    _ctrl.Enabled = isEnable;
                }
                else if (_ctrl is Panel)
                {
                    this.EnableControls(isEnable, _ctrl);
                }
            }
        }

        private void EnableButtons(String Function)
        {
            switch (Function.ToUpper())
            {
                case "PROD": btn_ProdOptEdit.Enabled = false;
                    btn_ProdOptSave.Enabled = false;
                    btn_ProdOptCancel.Enabled = false;
                    break;

                case "EDIT": btn_ProdOptEdit.Enabled = false;
                    btn_ProdOptSave.Enabled = true;
                    btn_ProdOptCancel.Enabled = true;
                    break;

                case "LOAD": btn_ProdOptEdit.Enabled = true;
                    btn_ProdOptSave.Enabled = false;
                    btn_ProdOptCancel.Enabled = false;
                    break;

                case "COL": btn_ColOptAdd.Enabled = true;
                    btn_ColOptExcel.Enabled = false;
                    btn_ColOptEdit.Enabled = false;
                    btn_ColOptSave.Enabled = false;
                    btn_ColOptCancel.Enabled = false;
                    break;

                case "NEW COL": btn_ColOptAdd.Enabled = false;
                    btn_ColOptExcel.Enabled = true;
                    btn_ColOptEdit.Enabled = false;
                    btn_ColOptSave.Enabled = true;
                    btn_ColOptCancel.Enabled = true;
                    break;

                case "EDIT COL": btn_ColOptAdd.Enabled = false;
                    btn_ColOptExcel.Enabled = false;
                    btn_ColOptEdit.Enabled = false;
                    btn_ColOptSave.Enabled = true;
                    btn_ColOptCancel.Enabled = true;
                    break;

                case "LOAD COL": btn_ColOptAdd.Enabled = true;
                    btn_ColOptExcel.Enabled = false;
                    btn_ColOptEdit.Enabled = true;
                    btn_ColOptSave.Enabled = false;
                    btn_ColOptCancel.Enabled = false;
                    break;
            }
        }

        private void ControlVisible(bool isVisible, List<Control> _controls)
        {
            foreach (Control _ctrl in _controls)
            {
                _ctrl.Visible = isVisible;
            }
        }

        private void ProdTypeAnimation(Panel Panel, int _height)
        {
            while (Panel.Height != 0)
            {
                Panel.Height -= 1;
            }

            _utility.Clear(Panel);

            Panel.Visible = false;
            Panel.Height = _height;
            Panel.BringToFront();
            Panel.Visible = true;

            PanelAnimation.ShowAnimation(Panel, _height);
            if (_height == 0) { return; }

            switch (Convert.ToBoolean(_RefProductionType.Where(a => a.ProdID == cmb_ProdType.SelectedValue.ToString()).Select(a => a.HasTaxSched).FirstOrDefault()))
            {
                case true: this.AtNeed(); break;

                case false: this.PreNeed(); break;

                default: dgv_ProdEntry.ReadOnly = true;
                    dgv_ProdEntry.AllowUserToAddRows = false;
                    break;
            }
        }

        private void ComputeDgvTotal(String Tag)
        {
            switch (Tag.ToUpper())
            {
                case "PROD": lbl_ProdTotalRow.Text = "Total Rows : " + dgv_ProdEntry.RowCount.ToString();
                             lbl_ProdTotalDebit.Text = _utility.DgvComputeTotal(ref dgv_ProdEntry, "colProd_Debit").ToString("N2");
                             lbl_ProdTotalCredit.Text = _utility.DgvComputeTotal(ref dgv_ProdEntry, "colProd_Credit").ToString("N2");
                             break;

                case "COL":  lbl_ColTotalRow.Text = "Total Rows : " + dgv_CollectionEntry.RowCount.ToString();
                             lbl_ColTotalDebit.Text = _utility.DgvComputeTotal(ref dgv_CollectionEntry, "colCol_Debit").ToString("N2");
                             lbl_ColTotalCredit.Text = _utility.DgvComputeTotal(ref dgv_CollectionEntry, "colCol_Credit").ToString("N2");
                             break;

                case "FOR POSTING": lbl_PostRows.Text = "Total Rows : " + dgv_ForPosting.RowCount.ToString(); 
                                    _utility.AddSelectAllToDgv(dgv_ForPosting, "PostingCheckAll");
                                    break;
            }
        }

        private void UseBackgroundWorker()
        {
            _Loading = new frmLoading(this);
            _Loading.Show();

            backgroundWorker1.RunWorkerAsync();
        }

        private void SelectAccountCodes(String Tag, String ColHeader, DataGridViewRow DgvRow)
        {
            if (DgvRow.IsNewRow) { return; }

            switch (Tag.ToUpper())
            {
                case "PROD": switch (ColHeader)
                             {
                                 case "Description": DgvRow.Cells["colProd_COA"].Value = _ListTblChartOfAccounts.Where(a => a.AccountDesc == DgvRow.Cells["colProd_Description"].Value.ToString()).Select(a => a.AccountCode).FirstOrDefault(); break;

                                 case "Department Code": DgvRow.Cells["colProd_Territory"].Value = _ListqryAccountCodes.Where(a => a.DeptCode == DgvRow.Cells["colProd_Department"].Value.ToString()).Select(a => a.TerritoryAcc).FirstOrDefault();
                                                         DgvRow.Cells["colProd_Region"].Value = _ListqryAccountCodes.Where(a => a.DeptCode == DgvRow.Cells["colProd_Department"].Value.ToString()).Select(a => a.DivisionAcc).FirstOrDefault();
                                                         DgvRow.Cells["colProd_DepartmentAcc"].Value = _ListqryAccountCodes.Where(a => a.DeptCode == DgvRow.Cells["colProd_Department"].Value.ToString()).Select(a => a.DeptAcc).FirstOrDefault();
                                                         break;

                                 case "Debit":
                                 case "Credit": decimal _debit, _credit;
                                                decimal.TryParse(DgvRow.Cells["colProd_Debit"].Value.ToString(), out _debit);
                                                decimal.TryParse(DgvRow.Cells["colProd_Credit"].Value.ToString(), out _credit);
                                                DgvRow.Cells["colProd_Debit"].Value = _debit.ToString("N2");
                                                DgvRow.Cells["colProd_Credit"].Value = _credit.ToString("N2");

                                                this.ComputeDgvTotal(dgv_ProdEntry.Tag.ToString());
                                                break;
                             }
                             break;

                case "COL": switch (ColHeader)
                             {
                                 case "Description": DgvRow.Cells["colCol_COA"].Value = _ListTblChartOfAccounts.Where(a => a.AccountDesc == DgvRow.Cells["colCol_Description"].Value.ToString()).Select(a => a.AccountCode).FirstOrDefault(); break;

                                 case "Department Code": DgvRow.Cells["colCol_Territory"].Value = _ListqryAccountCodes.Where(a => a.DeptCode == DgvRow.Cells["colCol_Department"].Value.ToString()).Select(a => a.TerritoryAcc).FirstOrDefault();
                                                         DgvRow.Cells["colCol_Region"].Value = _ListqryAccountCodes.Where(a => a.DeptCode == DgvRow.Cells["colCol_Department"].Value.ToString()).Select(a => a.DivisionAcc).FirstOrDefault();
                                                         DgvRow.Cells["colCol_DepartmentAcc"].Value = _ListqryAccountCodes.Where(a => a.DeptCode == DgvRow.Cells["colCol_Department"].Value.ToString()).Select(a => a.DeptAcc).FirstOrDefault();
                                                         break;
                                 case "Debit":
                                 case "Credit": decimal _debit, _credit;
                                                decimal.TryParse(DgvRow.Cells["colCol_Debit"].Value.ToString(), out _debit);
                                                decimal.TryParse(DgvRow.Cells["colCol_Credit"].Value.ToString(), out _credit);
                                                DgvRow.Cells["colCol_Debit"].Value = _debit.ToString("N2");
                                                DgvRow.Cells["colCol_Credit"].Value = _credit.ToString("N2");

                                                this.ComputeDgvTotal(dgv_CollectionEntry.Tag.ToString());
                                                break;
                             }
                             break;
            }
        }

        #endregion

        #region Rules

        private Boolean CanLoadProd()
        {
            if (_EditProd)
            {
                if (_MsgBox.NotifyInterface("PRODUCTION | EDIT", "You're currently editing a production.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            return true;
        }

        private Boolean CanEditProd()
        {
            if (_EditProd)
            {
                _MsgBox.NotifyInterface("PRODUCTION | EDIT", "You're already editing a production.", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _presenter.CanEditProduction();
            if (_CanDoTask == false) { return false; }

            return true;
        }

        private Boolean CanSaveProd()
        {
            switch (_Task.ToUpper())
            {
                case "EDIT PROD":

                    _TblProductionHdr = new TblProductionHdr
                    {
                        ReferenceNo = String.IsNullOrWhiteSpace(txt_ProdRefNo.Text) ? 0 : Convert.ToInt32(txt_ProdRefNo.Text),
                        BatchID = txt_ProdBatchID.Text,
                        TransactionDate = String.IsNullOrWhiteSpace(txt_ProdDate.Text) ? new DateTime(1900, 1, 1) : Convert.ToDateTime(txt_ProdDate.Text),
                        DocType = cmb_ProdDocType.SelectedValue == null ? "" : cmb_ProdDocType.SelectedValue.ToString(),
                        ProdType = cmb_ProdType.SelectedValue == null ? "" : cmb_ProdType.SelectedValue.ToString(),
                        IntegrationID = txt_ProdIntegration.Text,
                        CustomerID = txt_ProdCustomerID.Text,
                        Description = txt_ProdDescription.Text,
                        TaxSched = String.IsNullOrWhiteSpace(txt_ProdTaxSchedule.Text) ? new DateTime(1900, 1, 1) : Convert.ToDateTime(txt_ProdTaxSchedule.Text),
                        OnAccount = String.IsNullOrWhiteSpace(txt_ProdOnAccount.Text) ? 0 : Convert.ToDecimal(txt_ProdOnAccount.Text),
                        Sales = String.IsNullOrWhiteSpace(txt_ProdSales.Text) ? 0 : Convert.ToDecimal(txt_ProdSales.Text),
                        TradeDiscount = String.IsNullOrWhiteSpace(txt_ProdDiscount.Text) ? 0 : Convert.ToDecimal(txt_ProdDiscount.Text),
                        Total = String.IsNullOrWhiteSpace(txt_ProdTotal.Text) ? 0 : Convert.ToDecimal(txt_ProdTotal.Text),
                        Status = _vw_Production != null ? _vw_Production.Status : "",
                        AuditUser = _vw_Production != null ? _vw_Production.AuditUser : GlobalVar.TblUser.EmpCode,
                        AuditDate = _vw_Production != null ? _vw_Production.AuditDate : DateTime.Now,
                        EditUser = GlobalVar.TblUser.EmpCode
                    };

                    _presenter.canSaveProduction();
                    if (_CanDoTask == false) { return false; }
                    break;

                default: return false;
            }

            if (_MsgBox.NotifyInterface("PRODUCTION | SAVE", "Production will be saved.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanLoadCol()
        {
            if (_NewProd && _MsgBox.NotifyInterface("COLLECTION | NEW", "You're currently creating a collection.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }
            else if (_EditProd && _MsgBox.NotifyInterface("COLLECTION | EDIT", "You're currently editing a collection.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanCreateCol()
        {
            if (_NewProd)
            {
                _MsgBox.NotifyInterface("COLLECTION | NEW", "You're already creating a new collection.", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (_EditProd && _MsgBox.NotifyInterface("COLLECTION | NEW", "You're currently editing a collection.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanEditCol()
        {
            if (_NewProd)
            {
                _MsgBox.NotifyInterface("COLLECTION | EDIT", "You're currently creating a collection.", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }
            else if (_EditProd)
            {
                _MsgBox.NotifyInterface("COLLECTION | EDIT", "You're already editing a collection.", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            _presenter.CanEditCollection();
            if (_CanDoTask == false) { return false; }

            return true;
        }

        private Boolean CanSaveCol()
        {
            switch (_Task.ToUpper())
            {
                case "NEW COL": _TblProdCollectionHdr = new TblProdCollectionHdr
                                {
                                    TransactionDate = String.IsNullOrWhiteSpace(txt_ColDate.Text) ? new DateTime(1900, 1, 1) : Convert.ToDateTime(txt_ColDate.Text),
                                    Description = txt_ColDescription.Text,
                                    CustomerID = txt_ColCustomerID.Text,
                                    CheckBookID = txt_ColCheckBookID.Text,
                                    Amount = String.IsNullOrWhiteSpace(txt_ColAmount.Text) ? 0 : Convert.ToDecimal(txt_ColAmount.Text),
                                    Status = "PENDING",
                                    AuditUser = GlobalVar.TblUser.EmpCode,
                                    EditUser = GlobalVar.TblUser.EmpCode
                                };
                                break;

                case "EDIT COL": _TblProdCollectionHdr = new TblProdCollectionHdr
                                 {
                                     ReferenceNo = String.IsNullOrWhiteSpace(txt_ColRefNo.Text) ? 0 : Convert.ToInt32(txt_ColRefNo.Text),
                                     BatchID = txt_ColBatchID.Text,
                                     IntegrationID = txt_ColIntegrationID.Text,
                                     TransactionDate = String.IsNullOrWhiteSpace(txt_ColDate.Text) ? new DateTime(1900, 1, 1) : Convert.ToDateTime(txt_ColDate.Text),
                                     Description = txt_ColDescription.Text,
                                     CustomerID = txt_ColCustomerID.Text,
                                     CheckBookID = txt_ColCheckBookID.Text,
                                     Amount = String.IsNullOrWhiteSpace(txt_ColAmount.Text) ? 0 : Convert.ToDecimal(txt_ColAmount.Text),
                                     Status = _vw_ProdCollection != null ? _vw_ProdCollection.Status : "",
                                     AuditUser = _vw_ProdCollection != null ? _vw_ProdCollection.AuditUser : GlobalVar.TblUser.EmpCode,
                                     AuditDate = _vw_ProdCollection != null ? _vw_ProdCollection.AuditDate : DateTime.Now,
                                     EditUser = GlobalVar.TblUser.EmpCode
                                 };
                                 break;
                    
                default: return false;
            }

            _presenter.CanSaveCollection();
            if (_CanDoTask == false) { return false; }

            if (_MsgBox.NotifyInterface("COLLECTION | SAVE", "Collection will be saved.\nContinue action ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanPostBatch()
        {
            _Loading = new frmLoading(this);
            _Loading.Show();

            _presenter.CanPost();

            _Loading.Close();

            if (_CanDoTask == false) { return false; }

            if (_MsgBox.NotifyInterface("BATCH POST | POST", "Are you sure you want to POST selected batch ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanVoidBatch()
        {
            _presenter.CanVoid();
            if (_CanDoTask == false) { return false; }

            if (_MsgBox.NotifyInterface("BATCH POST | VOID", "Are you sure you want to VOID selected batch ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
            {
                return false;
            }

            return true;
        }

        private Boolean CanUploadExcel()
        {
            if (dgv_CollectionEntry.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow != true).Count() > 0)
            {
                if (_MsgBox.NotifyInterface("ACCOUNTS RECEIVABLE | UPLOAD FILE", "Uploading file will remove current entries.\nAre you sure you want to upload file ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) != DialogResult.Yes)
                {
                    return false;
                }
            }

            _ofd = new OpenFileDialog();
            _ofd.Filter = "All Microsoft Excel Files|*.xl*; *.xls; *.xlt; *.htm;";

            if (_ofd.ShowDialog() == DialogResult.OK)
            {
                _ExcelFile = _ofd.FileName;

                //_pnlJVPresenter.CanDoTask("EXCEL");

                //if (_CanDoTask != true)
                //{
                //    return false;
                //}
            }
            else
            {
                return false;
            }

            return true;
        }

        #endregion

        #region Events

        private void btn_ARHeaderBack_Click(object sender, EventArgs e)
        {
            if (this.CanLoadProd())
            {
                this.swipe(false);
            }
        }

        private void pnlProduction_Load(object sender, EventArgs e)
        {
            dgv_ForPosting.Columns["colPost_Rows"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_ForPosting.Columns["colPost_Sales"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_ForPosting.Columns["colPost_Trade"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgv_ForPosting.Columns["colPost_Total"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }

        private void ARTabControl_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (e.TabPage != tab_Production)
            {
                switch (this.CanLoadProd())
                {
                    case true: this.DefaultProd(); break;

                    case false: e.Cancel = true; return;
                }
            }
            else if (e.TabPage != tab_Collection)
            {
                switch (this.CanLoadCol())
                {
                    case true: this.DefaultCol(); break;

                    case false: e.Cancel = true; return;
                }
            }

            switch (e.TabPage.Name)
            {
                case "tab_Production": this.DefaultProd(); break;

                case "tab_Collection": this.DefaultCol(); break;

                case "tab_Posting": this.LoadForPosting(); break;
            }
        }

        private void ARTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            this._owner.Text = this.Tag.ToString() + " - " + ARTabControl.SelectedTab.Tag.ToString();
        }

        #region Production

        private void btn_ProdOptEdit_Click(object sender, EventArgs e)
        {
            if (this.CanEditProd())
            {
                this.EditProduction();
            }
        }

        private void btn_ProdOptSave_Click(object sender, EventArgs e)
        {
            if (this.CanSaveProd())
            {
                this.UseBackgroundWorker();
            }
        }

        private void btn_ProdOptCancel_Click(object sender, EventArgs e)
        {
            if (this.CanLoadProd() && _EditProd)
            {
                this.LoadProduction(Convert.ToInt32(txt_ProdRefNo.Text));
            }
        }

        private void txt_ProdRefNo_ButtonClick(object sender, EventArgs e)
        {
            this.LookUp_KeyDown(sender, new KeyEventArgs(Keys.F2));
        }

        private void txt_ProdCustomerID_ButtonClick(object sender, EventArgs e)
        {
            this.LookUp_KeyDown(sender, new KeyEventArgs(Keys.F2));
        }

        private void cmb_ProdType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_ProdType.SelectedIndex < 0)
            {
                this.ProdTypeAnimation(pnl_ProdDetailsRightObj, 0);

                dgv_ProdEntry.ReadOnly = true;
                dgv_ProdEntry.AllowUserToAddRows = false;
            }
            else
            {
                this.ProdTypeAnimation(pnl_ProdDetailsRightObj, 160);
            }
        }

        private void txt_ProdDate_ButtonClick(object sender, EventArgs e)
        {
            Point ptLowerLeft = new Point(0, txt_ProdDate.Height);
            ptLowerLeft = txt_ProdDate.PointToScreen(ptLowerLeft);
            cal_ProdCalendar.Location = new Point((ptLowerLeft.X + 3), (ptLowerLeft.Y - (pnl_ARHeader.Height + GLTabSelector.Height + txt_ProdDate.Height)));
            cal_ProdCalendar.Tag = txt_ProdDate.Tag.ToString();
            cal_ProdCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_ProdDate.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_ProdDate.Text);
            cal_ProdCalendar.Visible = true;
            this.ActiveControl = cal_ProdCalendar;
        }

        private void txt_ProdTaxSchedule_ButtonClick(object sender, EventArgs e)
        {
            Point ptLowerLeft = new Point(0, txt_ProdTaxSchedule.Height);
            ptLowerLeft = txt_ProdTaxSchedule.PointToScreen(ptLowerLeft);
            cal_ProdCalendar.Location = new Point((ptLowerLeft.X + 3), (ptLowerLeft.Y - (pnl_ARHeader.Height + GLTabSelector.Height + txt_ProdTaxSchedule.Height)));
            cal_ProdCalendar.Tag = txt_ProdTaxSchedule.Tag.ToString();
            cal_ProdCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_ProdTaxSchedule.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_ProdTaxSchedule.Text);
            cal_ProdCalendar.Visible = true;
            this.ActiveControl = cal_ProdCalendar;
        }

        private void cal_ProdCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            switch (cal_ProdCalendar.Tag.ToString().ToUpper())
            {
                case "DATE": txt_ProdDate.Text = cal_ProdCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "TAX": txt_ProdTaxSchedule.Text = cal_ProdCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;

                case "COLDATE": txt_ColDate.Text = cal_ProdCalendar.SelectionStart.ToString("MM/dd/yyyy"); break;
            }

            cal_ProdCalendar.Visible = false;
        }

        private void cal_ProdCalendar_LostFocus(object sender, EventArgs e)
        {
            cal_ProdCalendar.Visible = false;
        }

        private void TxtProdCurrency_Leave(object sender, EventArgs e)
        {
            _utility.txt_convertToDecimal_Leave(sender, e);

            decimal _sales = String.IsNullOrWhiteSpace(txt_ProdSales.Text) ? 0 : Convert.ToDecimal(txt_ProdSales.Text);
            decimal _discount = String.IsNullOrWhiteSpace(txt_ProdDiscount.Text) ? 0 : Convert.ToDecimal(txt_ProdDiscount.Text);

            txt_ProdOnAccount.Text = (_sales - _discount).ToString("N2");
            txt_ProdTotal.Text = (_sales - _discount).ToString("N2");
        }

        private void txt_ProdTaxSchedule_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = true;
        }

        private void txt_ProdTaxSchedule_TextChanged(object sender, EventArgs e)
        {
            _utility.ShowTxtBoxClearButton(sender, e);
        }

        private void btnProd_ShowNote_Click(object sender, EventArgs e)
        {
            switch (dgv_ProdEntry.Columns["colProd_Note"].Visible)
            {
                case true: dgv_ProdEntry.Columns["colProd_Note"].Visible = false; break;

                case false: dgv_ProdEntry.Columns["colProd_Note"].Visible = true; break;
            }
        }

        private void dgv_ProdEntry_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            this.SelectAccountCodes(dgv_ProdEntry.Tag.ToString(), dgv_ProdEntry.CurrentCell.OwningColumn.HeaderText, dgv_ProdEntry.Rows[e.RowIndex]);
        }

        #endregion

        #region Collection
    
        private void btn_ColOptAdd_Click(object sender, EventArgs e)
        {
            if (this.CanCreateCol())
            {
                this.NewCollection();
            }
        }

        private void btn_ColOptEdit_Click(object sender, EventArgs e)
        {
            if (this.CanEditCol())
            {
                this.EditCollection();
            }
        }

        private void btn_ColOptSave_Click(object sender, EventArgs e)
        {
            if (this.CanSaveCol())
            {
                this.UseBackgroundWorker();
            }
        }

        private void btn_ColOptCancel_Click(object sender, EventArgs e)
        {
            if (this.CanLoadCol())
            {
                if (_NewProd) { this.DefaultCol(); }

                else if (_EditProd) { this.LoadCollection(Convert.ToInt32(txt_ColRefNo.Text)); }
            }
        }

        private void txt_ColRefNo_ButtonClick(object sender, EventArgs e)
        {
            this.LookUp_KeyDown(sender, new KeyEventArgs(Keys.F2));
        }

        private void txt_ColCustomerID_ButtonClick(object sender, EventArgs e)
        {
            this.LookUp_KeyDown(sender, new KeyEventArgs(Keys.F2));
        }

        private void txt_ColDate_ButtonClick(object sender, EventArgs e)
        {
            Point ptLowerLeft = new Point(0, txt_ColDate.Height);
            ptLowerLeft = txt_ColDate.PointToScreen(ptLowerLeft);
            cal_ProdCalendar.Location = new Point((ptLowerLeft.X + 3), (ptLowerLeft.Y - (pnl_ARHeader.Height + GLTabSelector.Height + txt_ColDate.Height)));
            cal_ProdCalendar.Tag = txt_ColDate.Tag.ToString();
            cal_ProdCalendar.SelectionStart = String.IsNullOrWhiteSpace(txt_ColDate.Text) == true ? DateTime.Now : Convert.ToDateTime(txt_ColDate.Text);
            cal_ProdCalendar.Visible = true;
            this.ActiveControl = cal_ProdCalendar;
        }

        private void btnCol_ShowNote_Click(object sender, EventArgs e)
        {
            switch (dgv_CollectionEntry.Columns["colCol_Note"].Visible)
            {
                case true: dgv_CollectionEntry.Columns["colCol_Note"].Visible = false; break;

                case false: dgv_CollectionEntry.Columns["colCol_Note"].Visible = true; break;
            }
        }

        private void dgv_CollectionEntry_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            this.SelectAccountCodes(dgv_CollectionEntry.Tag.ToString(), dgv_CollectionEntry.CurrentCell.OwningColumn.HeaderText, dgv_CollectionEntry.Rows[e.RowIndex]);
        }

        #endregion

        #region Posting

        private void btn_PSTOptPost_Click(object sender, EventArgs e)
        {
            if (this.CanPostBatch())
            {
                _Task = "POST BATCH";
                this.UseBackgroundWorker();
            }
        }

        private void btn_PSTOptVoid_Click(object sender, EventArgs e)
        {
            if (this.CanVoidBatch())
            {
                _Task = "VOID BATCH";
                this.UseBackgroundWorker();
            }
        }

        private void btn_PSTOptRefresh_Click(object sender, EventArgs e)
        {
            this.LoadForPosting();
        }

        private void cmb_PostAuthor_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmb_PostAuthor.SelectedItem != null)
            {
                _utility.MultipleFilterDGV(dgv_ForPosting, new List<string>() { "AuditUser", cmb_PostFilter.SelectedValue.ToString() }, new List<string>() { cmb_PostAuthor.SelectedValue.ToString(), txt_PostSearch.Text });
            }
        }

        private void txt_PostSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                _utility.MultipleFilterDGV(dgv_ForPosting, new List<string>() { "AuditUser", cmb_PostFilter.SelectedValue.ToString() }, new List<string>() { cmb_PostAuthor.SelectedValue.ToString(), txt_PostSearch.Text });
            }
        }

        private void txt_PostSearch_ButtonClick(object sender, EventArgs e)
        {
            this.txt_PostSearch_KeyDown(sender, new KeyEventArgs(Keys.Enter));
        }

        private void dgv_ForPosting_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgv_ForPosting.SelectedRows.Count == 1 && e.RowIndex > -1)
            {
                _TblProductionBatch = new TblProductionBatch
                {
                    BatchID = dgv_ForPosting.SelectedRows[0].Cells["colPost_BatchID"].Value.ToString(),
                    GroupType = dgv_ForPosting.SelectedRows[0].Cells["colPost_GroupType"].Value.ToString()
                };

                _presenter.LookUpBatchDetails();

                switch (_TblProductionBatch.GroupType.ToUpper())
                {
                    case "PRODUCTION": _frmLookUp = new frmLookUp(_utility.ToDataTable<vw_Production>(_ListvwProduction), "", "Batch Details", new String[,] { { "ReferenceNo", "" } }, new int[] { 14, 15, 16 });
                                       _frmLookUp.ShowDialog();
                        
                                       if (_frmLookUp.getSelectedRow() != null)
                                       {
                                           _NewTab = new frmNewTab();
                                           _NewTab.ShowAR(Convert.ToInt32(_frmLookUp.getSelectedRow().Cells["ReferenceNo"].Value.ToString()), true, false);
                                       }
                                       break;

                    case "COLLECTION": _frmLookUp = new frmLookUp(_utility.ToDataTable<vw_ProdCollection>(_ListVwProdCollection), "", "Batch Details", new String[,] { { "ReferenceNo", "" } }, new int[] { 9, 10, 11 });
                                       _frmLookUp.ShowDialog();

                                       if (_frmLookUp.getSelectedRow() != null)
                                       {
                                           _NewTab = new frmNewTab();
                                           _NewTab.ShowAR(Convert.ToInt32(_frmLookUp.getSelectedRow().Cells["ReferenceNo"].Value.ToString()), false, false);
                                       }
                                       break;
                }
            }
        }

        private void dgv_ForPosting_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            _utility.DgvChangeSortColor(sender, e);
        }

        #endregion

        private void LookUp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.F2))
            {
                switch (((MetroFramework.Controls.MetroTextBox)sender).Tag.ToString().ToUpper())
                {
                    case "PROD": _presenter.LookUpProduction();
                                 _frmLookUp = new frmLookUp(_utility.ToDataTable<vw_Production>(_ListvwProduction), "", "Production Look Up", new String[,] { { "ReferenceNo", "" } }, new int[] { 15, 16 });
                                 _frmLookUp.ShowDialog();

                                 if (_frmLookUp.getSelectedRow() != null)
                                 {
                                     if (this.CanLoadProd())
                                     {
                                         this.LoadProduction(Convert.ToInt32(_frmLookUp.getSelectedRow().Cells["ReferenceNo"].Value.ToString()));
                                     }
                                 }
                                 break;

                    case "PRODCUST": _presenter.LookUpCustormer();
                                     _frmLookUp = new frmLookUp(_utility.ToDataTable<TblCustomer>(_ListTblCustomer), "", "Customer Look Up", new String[,] { { "CustomerID", txt_ProdCustomerID.Text } }, new int[] { 6, 7, 8, 9, 10 });
                                     _frmLookUp.ShowDialog();

                                     if (_frmLookUp.getSelectedRow() != null)
                                     {
                                         txt_ProdCustomerID.Text = _frmLookUp.getSelectedRow().Cells["CustomerID"].Value.ToString();
                                         txt_ProdCustomerName.Text = String.IsNullOrWhiteSpace(_frmLookUp.getSelectedRow().Cells["CompanyName"].Value.ToString()) ? _frmLookUp.getSelectedRow().Cells["Lastname"].Value.ToString() + ", " + _frmLookUp.getSelectedRow().Cells["FirstName"].Value.ToString() + " " + _frmLookUp.getSelectedRow().Cells["Middlename"].Value.ToString().Substring(0, 1) + "." : _frmLookUp.getSelectedRow().Cells["CompanyName"].Value.ToString();
                                     }
                                     break;

                    case "COL": _presenter.LookUpCollection();
                                _frmLookUp = new frmLookUp(_utility.ToDataTable<vw_ProdCollection>(_ListVwProdCollection), "", "Collection Look Up", new String[,] { { "ReferenceNo", "" } }, new int[] { 10, 11 });
                                _frmLookUp.ShowDialog();

                                if (_frmLookUp.getSelectedRow() != null)
                                {
                                    if (this.CanLoadCol())
                                    {
                                        this.LoadCollection(Convert.ToInt32(_frmLookUp.getSelectedRow().Cells["ReferenceNo"].Value.ToString()));
                                    }
                                }
                                break;

                    case "COLCUST": _presenter.LookUpCustormer();
                                    _frmLookUp = new frmLookUp(_utility.ToDataTable<TblCustomer>(_ListTblCustomer), "", "Customer Look Up", new String[,] { { "CustomerID", txt_ColCustomerID.Text } }, new int[] { 6, 7, 8, 9, 10 });
                                    _frmLookUp.ShowDialog();
                        
                                    if (_frmLookUp.getSelectedRow() != null)
                                    {
                                        txt_ColCustomerID.Text = _frmLookUp.getSelectedRow().Cells["CustomerID"].Value.ToString();
                                        txt_ColCustomerName.Text = String.IsNullOrWhiteSpace(_frmLookUp.getSelectedRow().Cells["CompanyName"].Value.ToString()) ? _frmLookUp.getSelectedRow().Cells["Lastname"].Value.ToString() + ", " + _frmLookUp.getSelectedRow().Cells["FirstName"].Value.ToString() + " " + _frmLookUp.getSelectedRow().Cells["Middlename"].Value.ToString().Substring(0, 1) + "." : _frmLookUp.getSelectedRow().Cells["CompanyName"].Value.ToString();
                                    }
                                    break;
                }
            }

        }

        private void TxtCurrency_KeyPress(object sender, KeyPressEventArgs e)
        {
            _utility.ValidateKeyPress(ref e, Utility.State.Float, ((MetroFramework.Controls.MetroTextBox)sender));
        }

        private void dgv_CurrencyKeyPress(object sender, KeyPressEventArgs e)
        {
            switch (((TextBox)sender).Tag.ToString())
            {
                case "Account Code":
                case "Description":
                case "Department Code": _utility.ValidateKeyPress(ref e, Utility.State.Alphabet, (TextBox)sender); break;

                case "Debit":
                case "Credit": if (e.KeyChar != 3 && e.KeyChar != 22)
                    {
                        _utility.ValidateKeyPress(ref e, Utility.State.Float, (TextBox)sender); 
                    }
                break;
            }
        }

        private void dgv_CellEnter(object sender, DataGridViewCellEventArgs e)
        {
            switch (((DataGridView)sender).Columns[e.ColumnIndex].HeaderText)
            {
                case "Description":
                case "Department Code":
                case "Debit":
                case "Credit": ((DataGridView)sender).BeginEdit(true); break;

                case "Account Code":
                case "Territory Code":
                case "Region Code": SendKeys.Send("{TAB}"); break;
            }
        }

        private void dgv_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox)
            {
                switch (((DataGridView)sender).Columns[((DataGridView)sender).CurrentCell.ColumnIndex].HeaderText)
                {
                    case "Description": _UserSuggest = new AutoCompleteStringCollection();
                                        _UserSuggest.AddRange(_ListTblChartOfAccounts.Select(a => a.AccountDesc).ToArray());
                                        ((TextBox)e.Control).AutoCompleteCustomSource = _UserSuggest;
                                        ((TextBox)e.Control).AutoCompleteMode = AutoCompleteMode.Suggest;
                                        ((TextBox)e.Control).AutoCompleteSource = AutoCompleteSource.CustomSource;
                                        ((TextBox)e.Control).CharacterCasing = CharacterCasing.Normal;
                                        ((TextBox)e.Control).Tag = ((DataGridView)sender).Columns[((DataGridView)sender).CurrentCell.ColumnIndex].HeaderText;
                                        ((TextBox)e.Control).KeyPress -= dgv_CurrencyKeyPress; 
                                        break;

                    case "Department Code": _UserSuggest = new AutoCompleteStringCollection();
                                            _UserSuggest.AddRange(_ListqryAccountCodes.Select(a => a.DeptCode).ToArray());
                                            ((TextBox)e.Control).AutoCompleteCustomSource = _UserSuggest;
                                            ((TextBox)e.Control).AutoCompleteMode = AutoCompleteMode.Suggest;
                                            ((TextBox)e.Control).AutoCompleteSource = AutoCompleteSource.CustomSource;
                                            ((TextBox)e.Control).CharacterCasing = CharacterCasing.Upper;
                                            ((TextBox)e.Control).Tag = ((DataGridView)sender).Columns[((DataGridView)sender).CurrentCell.ColumnIndex].HeaderText;
                                            ((TextBox)e.Control).KeyPress -= dgv_CurrencyKeyPress; 
                                            break;

                    case "Debit":
                    case "Credit": ((TextBox)e.Control).KeyPress += dgv_CurrencyKeyPress; 
                                   ((TextBox)e.Control).Tag = ((DataGridView)sender).Columns[((DataGridView)sender).CurrentCell.ColumnIndex].HeaderText;
                                   break;
                }
            }
        }

        private void dgv_RowPostPaint(object sender, DataGridViewRowPostPaintEventArgs e)
        {
            _utility.AddIndexOnDgv(sender, e);
        }

        private void dgv_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            this.ComputeDgvTotal(((Control)sender).Tag.ToString().ToUpper());
        }

        private void dgv_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            this.ComputeDgvTotal(((Control)sender).Tag.ToString().ToUpper());
        }

        private void Panel_Resize(object sender, EventArgs e)
        {
            switch (((Panel)sender).Tag.ToString().ToUpper())
            {
                case "PROD": lbl_ProdTotalDebit.Width = dgv_ProdEntry.Columns["colProd_Debit"].Width;
                             lbl_ProdTotalCredit.Width = dgv_ProdEntry.Columns["colProd_Credit"].Width;
                             break;

                case "COL": lbl_ColTotalDebit.Width = dgv_CollectionEntry.Columns["colCol_Debit"].Width;
                            lbl_ColTotalCredit.Width = dgv_CollectionEntry.Columns["colCol_Credit"].Width;
                            break;

                case "POST": border_PostFilter.Location = new Point((pnl_PostHeader.Width + 1) - (border_PostFilter.Width + txt_PostSearch.Width), 3);
                             txt_PostSearch.Location = new Point(pnl_PostHeader.Width - txt_PostSearch.Width, 3);
                             cmb_PostFilter.Location = new Point(border_PostFilter.Location.X + 3, 5);

                             border_PostAuthor.Location = new Point(border_PostFilter.Location.X - (border_PostAuthor.Width + 5), 3);
                             lbl_PostAuthor.Location = new Point(border_PostAuthor.Location.X - (lbl_PostAuthor.Width - 1), 3);
                             cmb_PostAuthor.Location = new Point(border_PostAuthor.Location.X + 3, 5); 
                             break;
            }
        }

        private void DataGridViewContextMenu_Opening(object sender, CancelEventArgs e)
        {
            if (!_NewProd && !_EditProd) { e.Cancel = true; }

            switch (((MaterialContextMenuStrip)sender).SourceControl.Tag.ToString().ToUpper())
            {
                case "PROD": if (dgv_ProdEntry.SelectedRows.Count <= 0) { e.Cancel = true; }
                    break;

                case "COL": if (dgv_CollectionEntry.SelectedRows.Count <= 0) { e.Cancel = true; }
                    break;
            }
        }

        private void Context_DeleteEntry_Click(object sender, EventArgs e)
        {
            if (dgv_ProdEntry.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow _row in dgv_ProdEntry.SelectedRows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false))
                {
                    dgv_ProdEntry.Rows.Remove(_row);
                }
            }
            else if (dgv_CollectionEntry.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow _row in dgv_CollectionEntry.SelectedRows.Cast<DataGridViewRow>().Where(a => a.IsNewRow == false))
                {
                    dgv_CollectionEntry.Rows.Remove(_row);
                }
            }
        }

        #endregion

        #region IProductionView

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            if (!String.IsNullOrWhiteSpace(e.Message))
            {
                switch (e.Success)
                {
                    case true: _MsgBox.NotifyInterface("ACCOUNTS RECEIVABLE", e.Message, frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK); break;

                    case false: _MsgBox.NotifyInterface("ACCOUNTS RECEIVABLE | ERROR", e.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK); break;
                }
            }

            _isSuccess = e.Success;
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

        public TblUser TblUser
        {
            get { return GlobalVar.TblUser; }
        }

        public IList<TblCustomer> ListTblCustomer
        {
            set { _ListTblCustomer = value; }
        }

        public IList<TblChartOfAccounts> ListTblChartOfAccounts
        {
            set { _ListTblChartOfAccounts = value; }
        }

        public IList<Domain.Views.qryAccountCodes> ListqryAccountCodes
        {
            set { _ListqryAccountCodes = value; }
        }

        public IList<RefProdDocType> RefProdDocType
        {
            set { _utility.InvokeComboBox(cmb_ProdDocType, "DocumentDesc", "DocumentID", _utility.ToDataTable<RefProdDocType>(value)); }
        }

        public IList<RefProductionType> RefProductionType
        {
            set
            {
                _RefProductionType = value;
                _utility.InvokeComboBox(cmb_ProdType, "ProdDesc", "ProdID", _utility.ToDataTable<RefProductionType>(value));
            }
        }

        public TblProductionHdr TblProductionHdr
        {
            get { return _TblProductionHdr; }
            set { _TblProductionHdr = value; }
        }

        public DataTable DtProductionDtl
        {
            get { return _DtProductionDtl; }
            set 
            { 
                _DtProductionDtl = value;

                if (!dgv_ProdEntry.InvokeRequired)
                {
                    dgv_ProdEntry.DataSource = _DtProductionDtl;
                }
            }
        }

        public TblProdCollectionHdr TblProdCollectionHdr
        {
            get { return _TblProdCollectionHdr; }
            set { _TblProdCollectionHdr = value; }
        }

        public DataTable DtCollectionDtl
        {
            get { return _DtCollectionDtl; }
            set
            {
                _DtCollectionDtl = value;

                if (!dgv_CollectionEntry.InvokeRequired)
                {
                    dgv_CollectionEntry.DataSource = _DtCollectionDtl;
                }
            }
        }

        public DataTable DtProdBatch
        {
            get { return _DtProdBatch; }
            set { _DtProdBatch = value; }
        }

        public TblProductionBatch TblProductionBatch
        {
            get { return _TblProductionBatch; }
        }

        public bool CanDoTask
        {
            set { _CanDoTask = value; }
        }

        public string CompanyCode
        {
            get { return GlobalVar.RefCompany.CompanyCode; }
        }

        public TblEmployee TblEmployee
        {
            get { return GlobalVar.TblEmployee; }
        }

        public IList<vw_ProdCollection> ListVwProdCollection
        {
            set { _ListVwProdCollection = value; }
        }

        public vw_ProdCollection vw_ProdCollection
        {
            get { return _vw_ProdCollection; }

            set { _vw_ProdCollection = value; }
        }

        public IList<vw_Production> ListvwProduction
        {
            set { _ListvwProduction = value; }
        }

        public vw_Production vw_Production
        {
            get { return _vw_Production; }

            set { _vw_Production = value; }
        }

        #endregion

        #region BackgroundWorker

        private void bgReference_DoWork(object sender, DoWorkEventArgs e)
        {
            _presenter.LoadReferences();
        }

        private void bgReference_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
        }

        private void bgReference_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {

        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (_Task.ToUpper())
            {
                case "LOAD PROD": _presenter.LoadSelectedProduction(); break;

                case "EDIT PROD": _presenter.UpdateProduction(); break;

                case "LOAD COL": _presenter.LoadSelectedCollection(); break;

                case "NEW COL": _presenter.CreateCollection(); break;

                case "EDIT COL": _presenter.UpdateCollection(); break;

                case "LOAD POST": _presenter.LoadBatchForPosting(); break;

                case "POST BATCH": _presenter.PostSelectedBatch(); break;

                case "VOID BATCH": _presenter.VoidSelectedBatch(); break;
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
                    case "VOID PROD": this.DefaultProd(); break;

                    case "LOAD PROD": txt_ProdRefNo.Text = _vw_Production.ReferenceNo.ToString();
                        txt_ProdBatchID.Text = _vw_Production.BatchID;
                        txt_ProdDate.Text = _vw_Production.TransactionDate.ToString("MM/dd/yyyy");
                        cmb_ProdDocType.SelectedValue = _vw_Production.DocType;
                        cmb_ProdType.SelectedValue = _vw_Production.ProdType;
                        txt_ProdIntegration.Text = _vw_Production.IntegrationID;
                        txt_ProdCustomerID.Text = _vw_Production.CustomerID;
                        txt_ProdCustomerName.Text = _vw_Production.CustomerName;
                        //txt_ProdAddressID.Text = _TblProductionHdr.AddressID;
                        txt_ProdDescription.Text = _vw_Production.Description;
                        txt_ProdTaxSchedule.Text = _vw_Production.TaxSched.Equals(new DateTime(1900, 01, 01)) == true ? "" : _TblProductionHdr.TaxSched.ToString("MM/dd/yyyy");
                        txt_ProdOnAccount.Text = _vw_Production.OnAccount.ToString("N2");
                        txt_ProdSales.Text = _vw_Production.Sales.ToString("N2");
                        txt_ProdDiscount.Text = _vw_Production.TradeDiscount.ToString("N2");
                        txt_ProdTotal.Text = _vw_Production.Total.ToString("N2");
                        lbl_ProdFormStatus.Text = "STATUS : " + _vw_Production.Status;
                        lbl_ProdFormStatus.Visible = true;
                        dgv_ProdEntry.DataSource = _DtProductionDtl;
                        dgv_ProdEntry.AllowUserToAddRows = false;
                        dgv_ProdEntry.ReadOnly = true;
                        dgv_ProdEntry.ClearSelection();
                        break;

                    case "EDIT PROD": this.LoadProduction(_TblProductionHdr.ReferenceNo); break;

                    case "VOID COL": this.DefaultCol(); break;

                    case "LOAD COL": txt_ColRefNo.Text = _vw_ProdCollection.ReferenceNo.ToString();
                        txt_ColBatchID.Text = _vw_ProdCollection.BatchID;
                        txt_ColIntegrationID.Text = _vw_ProdCollection.IntegrationID;
                        txt_ColDate.Text = _vw_ProdCollection.TransactionDate.ToString("MM/dd/yyyy");
                        txt_ColDescription.Text = _vw_ProdCollection.Description;
                        txt_ColCustomerID.Text = _vw_ProdCollection.CustomerID;
                        txt_ColCustomerName.Text = _vw_ProdCollection.CustomerName;
                        txt_ColCheckBookID.Text = _vw_ProdCollection.CheckBookID;
                        txt_ColAmount.Text = _vw_ProdCollection.Amount.ToString("N2");
                        lbl_ColFormStatus.Text = "STATUS : " + _vw_ProdCollection.Status;
                        lbl_ColFormStatus.Visible = true;
                        dgv_CollectionEntry.DataSource = _DtCollectionDtl;
                        dgv_CollectionEntry.AllowUserToAddRows = false;
                        dgv_CollectionEntry.ReadOnly = true;
                        dgv_CollectionEntry.ClearSelection();
                        break;

                    case "NEW COL":
                    case "EDIT COL": this.LoadCollection(_TblProdCollectionHdr.ReferenceNo); break;

                    case "LOAD POST": dgv_ForPosting.DataSource = _DtProdBatch;
                        dgv_ForPosting.ClearSelection();

                        cmb_PostFilter.DisplayMember = "Display";
                        cmb_PostFilter.ValueMember = "Value";
                        cmb_PostFilter.DataSource = dgv_ForPosting.Columns.Cast<DataGridViewColumn>().Where(a => !String.IsNullOrWhiteSpace(a.HeaderText)).Select(a => new { Display = a.HeaderText, Value = a.DataPropertyName }).ToList();

                        var _comboSource = _DtProdBatch.AsEnumerable().Select(a => new { Display = a["AuditUser"].ToString(), Value = a["AuditUser"].ToString() }).Distinct().OrderBy(a => a.Display).ToList();
                        _comboSource.Insert(0, new { Display = "ALL", Value = "" });
                        cmb_PostAuthor.DisplayMember = "Display";
                        cmb_PostAuthor.ValueMember = "Value";
                        cmb_PostAuthor.DataSource = _comboSource;
                        break;

                    case "POST BATCH":
                    case "VOID BATCH": this.LoadForPosting(); break;
                }
            }
            else
            {
                switch (_Task.ToUpper())
                {
                    case "LOAD PROD": this.DefaultProd(); break;

                    case "LOAD COL": this.DefaultCol(); break;
                }
            }
        }

        #endregion

        private void btn_CRTJVOptUpload_Click(object sender, EventArgs e)
        {
            if (this.CanUploadExcel())
            {
                //this.Cursor = Cursors.WaitCursor;
                _presenter.UploadExcelFile();
                //this.Cursor = Cursors.Default;
            }
        }



        public string ExcelFile
        {
            get { return _ExcelFile; }
        }

        private void btn_ColOptDownload_Click(object sender, EventArgs e)
        {
            string[] FileNames = new string[] { GlobalVar.RefCompany.CompanyClass.ToUpper() == "CH" ? "JV_LOADER_CH" : "JV_LOADER" };
            _utility.Download_Template_Loader(FileNames, _LoaderTemplate_Path, _LoaderPath, true);
        }
    }
}
