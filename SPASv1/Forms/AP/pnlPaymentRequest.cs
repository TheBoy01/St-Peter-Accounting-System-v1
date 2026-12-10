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
using System.IO;
using MetroFramework;
using SPASv1.Forms.ActionFrm;
using SPASv1.Presentation.Interfaces;
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenters;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using MaterialSkin.Controls;
using System.Text.RegularExpressions;
using System.Globalization;
using System.Data.OleDb;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using Microsoft.CSharp.RuntimeBinder;
using System.Configuration;
using SPASv1.Forms.AR;

namespace SPASv1.Forms.AP
{
    public partial class pnlPaymentRequest : pnlSlider, IPaymentRequestView
    {

        #region Private Member Variables

        Utility _Utility;
        PaymentRequestPresenter _PaymentRequestPresenter;

        private MaterialCheckBox _SelectAllCharges;
        private MaterialCheckBox _SelectAllRequest;
        private MaterialCheckBox _SelectAllCharge;

        private Transition _transition;
        private Form _owner;

        private IList<TblChartOfAccountsDepartment> _RefDepartment;
        private IList<RefPaymentRequestStatus> _RefPaymentRequestStatus;
        private IList<qryVendorLookUp> _LookUpVendor;
        private IList<qryDeptSegment> _LookUpDeptSegment;
        private IList<qryPaymentRequestList> _qryPaymentRequestList;
        private IList<qryUploadedRequestList> _qryUploadedRequestList;
        private IList<qryEncodedRequestList> _qryEncodedRequestList;
        private IList<qryBatchPaymentRequestList> _qryBatchPaymentRequestList;
        private IList<RefPaymentRequestPurpose> _RefPaymentRequestPurpose;
        private IList<qryRequestUpload> _qryExcelFileContent_PRDetails;
        private IList<qryPRBatchUpload> _qryExcelFileContent_PRBatchUpload;
        private IList<qryPopupRequestList> _qryPopupRequestList;
        private IList<qryEncodedRequestList> _qryReprintPRList_Encoded;
        private IList<qryUploadedRequestList> _qryReprintPRList_Uploaded;

        private List<string> _qryVendorATCList;

        private IList<TblPaymentRequestHdr> _TblPaymentRequestHdr;
        private IList<TblPaymentRequestDtl> _TblPaymentRequestDtl;

        private List<string> _AttachmentsList;

        private qryRequestListCriteria _RequestListCriteria;
        private qryReprintCriteria _qryReprintCriteria;

        private TblAuthorizationHdr _TblAuthorizationHdr;

        //private List<string> _DtlDeletedList = new List<string>();

        private object objTask;
        private object objUpload;

        //private List<MetroFramework.Controls.MetroTextBox> TxtLists = new List<MetroFramework.Controls.MetroTextBox>();
        private string[] TxtLists;
        private string ChargeAbleDeptCode = string.Empty;
        private string ChargeAbleDivCode = string.Empty;
        private string ChargeAbleTerCode = string.Empty;
        private string _DeptCode = string.Empty;
        private string StatusCode = string.Empty;
        private string GeneratedReqNo = string.Empty;
        private string _SelectedRequestNo = string.Empty;
        private string _ViewSelectedRequestNo = string.Empty;
        private string _SelectedFileName = string.Empty;
        private string _AttachedFileCount = "0";
        private string _AttachedFileSize = "0";
        private string[] FileNames;

        //Attachment Downloaded/View in Transaction
        private string PR_ServerPath = Path.Combine(ConfigurationManager.AppSettings.Get("PR_ServerPath"), GlobalVar.RefCompany.CompanyCode, "PR Docs\\"); //ConfigurationManager.AppSettings.Get("PR_ServerPath");
        //Attachment Uploaded in Transaction
        private string PR_Path = Path.Combine(ConfigurationManager.AppSettings.Get("PR_Path"), GlobalVar.RefCompany.CompanyCode, "PR_Docs\\");

        //Attachment kung saan idodownload ang Loaders
        private string _LoaderTemplate_Path = Path.Combine(ConfigurationManager.AppSettings.Get("LoaderTemplate_Path"), GlobalVar.RefCompany.CompanyCode);
        //Attachment ng Loaders
        private string PR_LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("PR_LoaderTemplate_Path");

        //Attachment na inupload sa Batch
        private string PRBatch_ServerPath = Path.Combine(ConfigurationManager.AppSettings.Get("PRBatch_ServerPath"), GlobalVar.RefCompany.CompanyCode, "Payment Request Batch Upload\\");
        //Attachment na inupload sa Dtl
        private string PRDtlUpload_ServerPath = Path.Combine(ConfigurationManager.AppSettings.Get("PRDtlUpload_ServerPath"), GlobalVar.RefCompany.CompanyCode, "Payment Request Dtl Upload\\");
        private string _PR_BatchScannedDocs = Path.Combine(ConfigurationManager.AppSettings.Get("PR_BatchScannedDocs"), GlobalVar.RefCompany.CompanyCode);
        private string _Destfile = string.Empty;
        private string _RequesterName;
        private string _SearchString;
        private string _Search_Dtl_DeptDesc;
        public string _SelectedPRBatchFileName;
        private string _ForPrinting_RequestNo;
        private string _WindowName = string.Empty;
        private string _ReportName = string.Empty;
        private string _SelectionFormula = string.Empty;
        private string _PopPR_RequestNo;
        private string _UploadedFileName = string.Empty;

        //private string _ApprovedRequestReqNo;

        private bool isEmptyFields = false;
        private bool _success;
        private bool _isNew = false;
        private bool _isEdit = false;
        private bool _CanInsertToGrid = false;
        private bool _AllSelectedCharge;
        private bool _AllSelectedRequest;
        private bool _CanCreate = false;
        private bool _CanUpdateChargeInGrid = false;
        private bool isSuccess;
        private bool _IsCancelled = false;
        private bool _IsAuthorized;
        private bool _IsDuplicate_Reference;
        private bool _CanUpdate;
        private bool _CanDelete;
        private bool _ApprovedPRIsOne = false;
        private bool _CanUpload;
        private bool _CanAuthorize;

        private int _SelectedPRDtl;
        private int _SelectedPRPosting = 0;
        private int _SelectedChargeIndex;
        private int _InsertedRows = 0;
        private int _TotalRowBeforeUpload = 0;
        private int _RowIndex_Attachment;
        private int _TotalRows = 0;
        private int _BGW_BU_Percentage = 0;
        private int _LoadingValue;

        private decimal _ToBeInsertChargeAmount = 0;
        private decimal _SelectedCharge = 0;

        private DataTable dt = new DataTable();
        DataTable _FormulaFields = new DataTable();
        DataTable _ParameterFields = new DataTable();

        qryChargeInfo _qryChargeInfo;
        qryRequestForm _qryRequestForm;
        qryRequestUpload _qryRequestUpload = new qryRequestUpload();
        qryPRBatchUpload _qryPRBatchUpload = new qryPRBatchUpload();

        private List<string> _SelectedRequest_List;

        Excel.Application xlApp;
        Excel.Workbook xlWorkBook;
        Excel.Worksheet xlWorkSheet;
        Excel.Range xlRange;
        object misValue = System.Reflection.Missing.Value;

        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmDeleteBox _frmDeleteBox = new frmDeleteBox();
        private frmLoading _Loading;
        private frmNewTab _NewTab;
        //private IList<>

        #endregion

        //private Panel _pnlRequestForm;
        public pnlPaymentRequest(Form owner)
            : base(owner)
        {
            _owner = owner;

            InitializeComponent();
            _Utility = new Utility();

            _PaymentRequestPresenter = new PaymentRequestPresenter(this);

            StartingState();
            isSuccess = true;

            ColumnRight();
            OpenDialogProperties();
            LoadReference();
            //_PaymentRequestPresenter.readRefRequestType();
            //_PaymentRequestPresenter.readRefRequestStatus();
            //_PaymentRequestPresenter.readRefDepartments();
            ////_PaymentRequestPresenter.readRequestList();
            //_PaymentRequestPresenter.readUserDept();
            //_PaymentRequestPresenter.readPRListEncodedByUser();
            //_PaymentRequestPresenter.ReadRefPurpose();
            pnlNewRequest.Width = 0;
            pnlLookUp.Height = 0;
            //cmbSubClass.Text = "LIGHT AND WATER";
            //dgv_PRChargeinfo.Rows.Add("GMA", "NCT2-4", "100.00", "5,385.36", "");
            //dgv_RequestPosting.Rows.Add("View", 0, "1234", "For Approval", "RUDY BOY", "APR - MAR 2019", "FINANCE AND ACCOUNTING", "+", "ROBBIE", DateTime.Today.Date.Month + "/" + DateTime.Today.Date.Day + "/" + DateTime.Today.Date.Year);
            //cmbLookUpType.Text = "Vendor Name";

            AutoCompleteStringCollection DepartmentsDataCollection = new AutoCompleteStringCollection();
            CollectDepts(DepartmentsDataCollection);
            txtDept.AutoCompleteCustomSource = DepartmentsDataCollection;
            MaterialSkinColorScheme.MaterialColorScheme();
            _owner.Text = this.Tag.ToString() + " - " + TabControl_Body.SelectedTab.Text.ToString();

            //dgv_RequestList.AutoGenerateColumns = false;
        }

        private void pnlPaymentRequest_Load(object sender, EventArgs e)
        {
            //_Utility.GetStartDateEndDate(ref RequestList_dtpStartDate, ref RequestList_dtpEndDate);
            _Utility.GetStartDateEndDate(ref Reprint_dtpStartDate, ref Reprint_dtpEndDate);
            Reprint_cmbtrxtype.SelectedIndex = 0;
        }

        public void Show_PaymentRequest_NewTab()
        {
            //metroPanel2.Visible = false;
            //btnbk1.Visible = false;
            this.NewTab();
            btnbk1.Visible = false;
            pnlSeperator.Visible = false;

            //if (!string.IsNullOrEmpty(ReferenceNo))
            //{
            //   tabControl_Body.SelectedTab = Tab_Posting;
            //}
        }

        #region Main Buttons Function (ADD EDIT DELETE REFRESH LOOKUP)

        private void btn_ApproveRequest_Click(object sender, EventArgs e)
        {
            if (_Utility.DgvHasChecked(dgv_RequestPosting))
            {
                GetRequestsListForAuthorization(dgv_RequestPosting);
                _PaymentRequestPresenter.CanAuthorize();
                if (!_CanAuthorize)
                {
                    return;
                }
                if (_MsgBox.NotifyInterface("Approve", "Are you sure to Approve selected request(s)?",
                    frmMessageBox.NotifyInterfaceType.Question,
                    frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    switch (PRAuthorize_cmbTransactionType.Text.ToUpper())
                    {
                        case "ENCODED REQUEST":
                            objTask = "APPROVE ENCODED REQUEST";
                            break;
                        default:
                            objTask = "APPROVE UPLOADED BATCH REQUEST";
                            break;
                    }

                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    BGworker.RunWorkerAsync();
                }
            }
            return;
        }

        private void btn_RejectRequest_Click(object sender, EventArgs e)
        {
            Deny(sender, e);
        }

        private void btn_AuthorizeRefresh_Click(object sender, EventArgs e)
        {
            dgv_RequestPosting.Columns.Clear();
            dgv_RequestPosting.DataSource = null;
            //dgv_RequestPosting.ContextMenuStrip = null;
            dgv_RequestPosting.ClearSelection();

        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            if (_isEdit || _isNew)
            {
                if (_MsgBox.NotifyInterface("Exit", "Your data is not yet been saved/updated. Do you want to exit?",
                    frmMessageBox.NotifyInterfaceType.Question,
                    frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    this.swipe(false);
                }
                //if (MetroMessageBox.Show(this, "", "", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == System.Windows.Forms.DialogResult.Yes)
                //{

                //}
            }
            else
            {
                this.swipe(false);
            }
        }

        private void btn_RequestEdit_Click(object sender, EventArgs e)
        {
            if (btn_RequestEdit.Enabled)
            {
                if (string.IsNullOrEmpty(txtRequesterName.Text))
                {
                    txtRequesterName.Text = txtRequesterName.WaterMark;
                }

                EditState();
                HideLookUp();
                ChargeAbleInfo_Animation();
                dtRPDate.Select();
                DisableAmountDue();
                HideCharges();
                if (!BGworker.IsBusy)
                {
                    objTask = "PR_REFERENCE";
                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    BGworker.RunWorkerAsync();
                }
                //PaymentRequestPanel.Enabled = true;
                //PaymentRequestChargeableInfoPanel.Enabled = true;
                //pnl_PRCharge.Enabled = true;
            }

        }

        private void btn_RequestDelete_Click(object sender, EventArgs e)
        {
            if (btn_RequestDelete.Enabled)
            {
                Delete();
                dgv_PRChargeinfo.CurrentCell = null;
            }
        }

        private void btn_RequestClear_Click(object sender, EventArgs e)
        {
            if (btn_RequestClear.Enabled)
            {
                _Utility.Clear(tab_Request);

                dgv_PRChargeinfo.Rows.Clear();
                dgv_PRChargeinfo.Refresh();
            }
        }

        private void btn_RequestRefresh_Click(object sender, EventArgs e)
        {
            if (btn_RequestRefresh.Enabled)
            {
                StartingState();
                LoadReference();
                HideChargeAbleInfo();
                RefreshDgvChkBox(dgv_PRChargeinfo);
                cmbVendorATC.DataSource = null;
            }
        }

        private void btn_RequestSave_Click(object sender, EventArgs e)
        {
            if (btn_RequestSave.Enabled)
            {
                Save();
                SaveUpdate();
                LookUpDocs();
            }
        }

        private void btn_RequestLookUp_Click(object sender, EventArgs e)
        {
            if (btn_RequestLookUp.Enabled)
            {
                if (string.IsNullOrEmpty(cmbLookUpType.Text) && !_isNew && !_isEdit)
                {
                    switch (pnlLookUp.Height)
                    {
                        case 0: PanelAnimation.ShowAnimation(pnlLookUp, 50);
                            break;

                        case 50: PanelAnimation.HideAnimation(pnlLookUp);
                            cmbLookUpType.Text = "";
                            break;
                    }
                    return;
                }

                if (objTask == null)
                {
                    return;
                }
                switch (objTask.ToString())
                {
                    case "VendorName":
                        VendorLookUp();
                        break;

                    case "Department":
                        DepartmentLookUp();
                        break;

                    case "PRLookUp":
                        PaymentRequest_LookUp();
                        break;

                    default:
                        break;
                }
            }
        }

        private void btn_RequestAdd_Click(object sender, EventArgs e)
        {
            if (btn_RequestAdd.Enabled)
            {
                ChargeAbleInfo_Animation();
                EnableControls();
                NewState();
                HideLookUp();
                _Utility.Clear(PaymentRequestChargeableInfoPanel);
                objTask = "PR_Reference";
                HideCharges();
                txtRef_TextChanged(sender, e);
            }
        }

        private void btn_UpdateChargeInfo_Click(object sender, EventArgs e)
        {
            _PaymentRequestPresenter.CanUpdateChargeGrid();

            if (_CanUpdateChargeInGrid)
            {
                DataGridViewRow rowIndex = (DataGridViewRow)dgv_PRChargeinfo.Rows[_SelectedChargeIndex];

                rowIndex.Cells[3].Value = ChargeAbleDeptCode;
                rowIndex.Cells[4].Value = txtChargeDept.Text;
                rowIndex.Cells[5].Value = txtDivTer.Text;
                rowIndex.Cells[6].Value = txtCharge.Text;
                rowIndex.Cells[7].Value = txtChargeAmount.Text;
                rowIndex.Cells[8].Value = txtReason.Text;

                //ShowSelectAllCharge();
                //CheckStateofDgv_PRChargeInfo();

                RefreshDgvChkBox(dgv_PRChargeinfo);
                CheckStateDgv(dgv_PRChargeinfo);
                Label _label = new Label();
                ComputeDebitCredit(dgv_PRChargeinfo, lblTotalCharge, lblChargeAmount, lblChargeTotalRowCount, _label);
                dgv_PRChargeinfo.CurrentCell = null;
                _Utility.Clear(pnlNewRequest);
                btn_UpdateChargeInfo.Visible = false;
            }
        }

        private void btn_CancelLoading_Click(object sender, EventArgs e)
        {
            BGworker_Uploading.CancelAsync();
        }

        #endregion

        #region Methods

        public void GetRequestsListForAuthorization(DataGridView Dgv)
        {
            _SelectedRequest_List = new List<string>();
            foreach (DataGridViewRow row in Dgv.Rows)
            {
                DataGridViewRow rw = (DataGridViewRow)Dgv.Rows[row.Index];

                if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                {
                    _SelectedRequest_List.Add(rw.Cells[1].Value.ToString());
                }
            }
        }


        public void Deny(object Sender, EventArgs e)
        {
            if (_Utility.DgvHasChecked(dgv_RequestPosting))
            {
                if (_MsgBox.NotifyInterface("Deny", "Are you sure to Deny selected request(s)?",
                    frmMessageBox.NotifyInterfaceType.Question,
                    frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    GetRequestsListForAuthorization(dgv_RequestPosting);
                    switch (PRAuthorize_cmbTransactionType.Text.ToUpper())
                    {
                        case "ENCODED REQUEST":
                            objTask = "DENY ENCODED REQUEST";
                            break;
                        default:
                            objTask = "DENY UPLOADED BATCH REQUEST";
                            break;
                    }

                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    BGworker.RunWorkerAsync();
                    //_frmDeleteBox = new frmDeleteBox();
                    //string Approve = "all selected items?";
                    ////if (_frmDeleteBox.ShowConfirmDialog(ref Approve, frmDeleteBox.InputDialogType.Deny) == DialogResult.Yes)
                    ////{
                    //for (int i = 0; i < _SelectedPRPosting; i++)
                    //{
                    //    foreach (DataGridViewRow row in dgv_RequestPosting.Rows)
                    //    {
                    //        DataGridViewRow rw = (DataGridViewRow)dgv_RequestPosting.Rows[row.Index];

                    //        if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                    //        {
                    //            _IsAuthorized = true;
                    //            _SelectedRequestNo = rw.Cells[1].Value.ToString();
                    //            _PaymentRequestPresenter.Deny();
                    //            dgv_RequestPosting.Rows.Remove(rw);
                    //        }
                    //    }
                    //}
                    ////_PaymentRequestPresenter.readRequestList();
                    //btn_RequestRefresh_Click(Sender, e);
                    //_MsgBox.NotifyInterface("Success", "Request Denied Successfully",
                    //    frmMessageBox.NotifyInterfaceType.Information,
                    //    frmMessageBox.NotifyInterfaceButton.OK);
                    //}
                }
            }
            return;
        }

        public void RefreshDgvPaymentRequest()
        {
            dgv_RequestPosting.DataSource = null;
            //_PaymentRequestPresenter.readRequestList();
        }

        //private void CancelUpload()
        //{
        //    //DataGridViewRowCollection dgRowColllection = dgv_PRChargeinfo.Rows;
        //    //lbl_Status.Invoke(new Action(() => lbl_Status.Text = "Canceling"));
        //    _TotalRowBeforeUpload = Convert.ToInt32(lblChargeTotalRowCount.Text) - _InsertedRows;
        //    DataGridViewRowCollection dgRowColllection = dgv_PRChargeinfo.Rows;
        //    DataGridViewRow dgv = new DataGridViewRow();
        //    for (int c = dgv_PRChargeinfo.RowCount; c-- > 0; )
        //    {
        //        for (int i = _InsertedRows; i-- > _TotalRowBeforeUpload + 1; )
        //        {
        //            if (xlRange.Cells[i, 1].value != null && xlRange.Cells[i, 2].value != null
        //                          && xlRange.Cells[i, 3].value != null && xlRange.Cells[i, 4].value != null
        //                          && xlRange.Cells[i, 5].value != null && xlRange.Cells[i, 6].value != null)
        //            {

        //                if (xlRange.Cells[i, 1].value.ToString() == dgRowColllection[i].Cells[3].Value.ToString() && xlRange.Cells[i, 2].value.ToString() == dgRowColllection[i].Cells[4].Value.ToString()
        //                 && xlRange.Cells[i, 3].value.ToString() == dgRowColllection[i].Cells[5].Value.ToString() && xlRange.Cells[i, 4].value.ToString() == dgRowColllection[i].Cells[6].Value.ToString()
        //                 && xlRange.Cells[i, 5].value.ToString() == dgRowColllection[i].Cells[7].Value.ToString() && xlRange.Cells[i, 6].value.ToString() == dgRowColllection[i].Cells[8].Value.ToString())
        //                {
        //                    dgv_PRChargeinfo.Invoke(new Action(() => dgv_PRChargeinfo.Rows.RemoveAt(dgRowColllection[i].Index)));
        //                }
        //            }
        //        }
        //    }
        //}

        private void ColumnRight()
        {
            this.dgv_PRChargeinfo.Columns[6].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgv_PRChargeinfo.Columns[6].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgv_PRChargeinfo.Columns[6].SortMode = DataGridViewColumnSortMode.NotSortable;

            this.dgv_PRChargeinfo.Columns[7].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgv_PRChargeinfo.Columns[7].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            this.dgv_PRChargeinfo.Columns[7].SortMode = DataGridViewColumnSortMode.NotSortable;

            this.dgv_PRChargeinfo.Columns[8].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.dgv_PRChargeinfo.Columns[8].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            this.dgv_PRChargeinfo.Columns[8].SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        private void CleanAfterUpload()
        {

            //close and release
            xlWorkBook.Close();
            xlApp.Quit();

            _Utility.releaseObject(xlWorkSheet);
            _Utility.releaseObject(xlWorkBook);
            _Utility.releaseObject(xlApp);

            txtUploadChargeInfo.Invoke(new Action(() => txtUploadChargeInfo.Text = ""));
            Cursor.Current = Cursors.Default;
        }

        private string GetRequestStatDesc(string Stat)
        {
            string StatDesc = string.Empty;

            foreach (RefPaymentRequestStatus item in _RefPaymentRequestStatus)
            {
                if (Stat == item.RequestStatus)
                {
                    StatDesc = item.StatusDesc;
                }
            }

            return StatDesc;
        }

        public void DisableAmountDue()
        {
            if (dgv_PRChargeinfo.Rows.Count > 0 && txtStatus.Text != "FOR APPROVAL")
            {
                txtAmountDue.ReadOnly = true;
            }
            else
            {
                txtAmountDue.ReadOnly = false;
            }

            foreach (DataGridViewRow row in dgv_PRChargeinfo.Rows)
            {
                if (row.Visible && txtStatus.Text != "FOR APPROVAL")
                {
                    txtAmountDue.ReadOnly = true;
                    break;
                }
                else
                {
                    txtAmountDue.ReadOnly = false;
                }
            }
        }

        public void Save()
        {
            if (!_isEdit)
            {
                switch (_isNew)
                {
                    case true:
                        {
                            if (_MsgBox.NotifyInterface("Save", "Are you sure to save this request?",
                                frmMessageBox.NotifyInterfaceType.Question,
                                frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                            {
                                _PaymentRequestPresenter.CanCreate();

                                if (_CanCreate)
                                {
                                    _PaymentRequestPresenter.Create();
                                    dgv_PRChargeinfo.Rows.Clear();
                                    _PaymentRequestPresenter.LookUpPaymentRequestDtl();
                                    Create_UploadDocs();
                                    LookUpState();
                                    _MsgBox.NotifyInterface("Success", "Info Saved!",
                                        frmMessageBox.NotifyInterfaceType.Information,
                                        frmMessageBox.NotifyInterfaceButton.OK);
                                }
                            }
                            break;
                        }
                    case false:
                        {
                            break;
                        }
                }
            }
        }

        private void SaveUpdate()
        {
            if (!_isNew)
            {
                switch (_isEdit)
                {
                    case true:
                        {
                            if (_MsgBox.NotifyInterface("Update", "Are you sure to save this request?",
                                frmMessageBox.NotifyInterfaceType.Question,
                                frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                            {
                                _PaymentRequestPresenter.CanUpdate(); //CAN UPDATE
                                if (_CanUpdate)
                                {
                                    _PaymentRequestPresenter.UpdatePaymentRequestHdr();
                                    _PaymentRequestPresenter.UpdatePaymentRequestDtl();
                                    Update_UploadDocs();
                                    LookUpState();
                                    _MsgBox.NotifyInterface("Success", "Info Updated!",
                                       frmMessageBox.NotifyInterfaceType.Information,
                                       frmMessageBox.NotifyInterfaceButton.OK);
                                }
                            }
                            break;
                        }

                    case false:
                        {
                            break;
                        }
                }
            }
        }

        public void CollectDepts(AutoCompleteStringCollection col)
        {
            foreach (TblChartOfAccountsDepartment item in _RefDepartment)
            {
                col.Add(item.DeptDesc);
            }
        }

        private void EnterLookup(object sender, EventArgs e)
        {
            //if (_isNew || _isEdit)
            //{
            _Utility.LookUpEnter(ref sender, ref objTask);
            //}

            //if (txtInfoNo == sender)
            //{
            //    _Utility.LookUpEnter(ref sender, ref objLookUp);
            //}
        }

        private void LeaveLookUp(object sender, EventArgs e)
        {
            objTask = null;
            _Utility.LookUpLeave(ref sender);
            if (string.IsNullOrEmpty(txtVendorID.Text))
            {
                txtCheckName.Enabled = false;
                txtCheckName.BackColor = SystemColors.ControlLight;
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
            isSuccess = e.Success;
        }

        private void EnableControls()
        {
            //txtRequestNo.Enabled = true;
            //txtRequestNo.BackColor = SystemColors.ControlLightLight;
            //dtRPDate.Enabled = true;
            //dtRPDate.CalendarTitleBackColor = SystemColors.ControlLightLight;
            //txtRequesterName.Enabled = true;
            //txtRequesterName.BackColor = SystemColors.ControlLightLight;
            txtDept.Enabled = true;
            txtDept.BackColor = SystemColors.ControlLightLight;

            //txtCheckName.Enabled = true;
            //txtCheckName.BackColor = SystemColors.ControlLightLight;
            txtVendorID.Enabled = true;
            txtVendorID.BackColor = SystemColors.ControlLightLight;
            cmbRequestType.Enabled = true;
            cmbRequestType.BackColor = SystemColors.ControlLightLight;
            txtAmountDue.Enabled = true;
            txtAmountDue.BackColor = SystemColors.ControlLightLight;
            cmbVendorATC.Enabled = true;
            cmbVendorATC.BackColor = SystemColors.ControlLightLight;

            dtpDueDate.Enabled = true;
            dtpDueDate.CalendarTitleBackColor = SystemColors.ControlLightLight;
            txtRef.Enabled = true;
            txtRef.BackColor = SystemColors.ControlLightLight;
            txtPurpose.Enabled = true;
            txtPurpose.BackColor = SystemColors.ControlLightLight;

            txtUploadChargeInfo.Enabled = true;
            txtUploadChargeInfo.BackColor = SystemColors.ControlLightLight;
            txtChargeDept.Enabled = true;
            txtChargeDept.BackColor = SystemColors.ControlLightLight;
            txtDivTer.Enabled = true;
            txtDivTer.BackColor = SystemColors.ControlLightLight;
            txtCharge.Enabled = true;
            txtCharge.BackColor = SystemColors.ControlLightLight;
            txtChargeAmount.Enabled = true;
            txtChargeAmount.BackColor = SystemColors.ControlLightLight;
            txtReason.Enabled = true;
            txtReason.BackColor = SystemColors.ControlLightLight;

            dgv_PRChargeinfo.Enabled = true;
            dgv_PRChargeinfo.BackgroundColor = SystemColors.ControlLightLight;
            btn_AddChargeInfo.Enabled = true;
            btn_AddChargeInfo.BackColor = SystemColors.ControlLightLight;
            PR_btnUploadDocs.Enabled = true;
            PR_btnUploadDocs.BackColor = Color.FromArgb(243, 119, 53);
        }

        private void DisableControls()
        {
            txtRequestNo.Enabled = false;
            txtRequestNo.BackColor = SystemColors.ControlLight;
            dtRPDate.Enabled = false;
            dtRPDate.CalendarTitleBackColor = SystemColors.ControlLight;
            txtRequesterName.Enabled = false;
            txtRequesterName.BackColor = SystemColors.ControlLight;
            txtDept.Enabled = false;
            txtDept.BackColor = SystemColors.ControlLight;
            txtDeptHead.Enabled = false;
            txtDeptHead.BackColor = SystemColors.ControlLight;
            txtStatus.Enabled = false;
            txtStatus.BackColor = SystemColors.ControlLight;
            txtCheckName.Enabled = false;
            txtCheckName.BackColor = SystemColors.ControlLight;
            txtVendorID.Enabled = false;
            txtVendorID.BackColor = SystemColors.ControlLight;
            cmbRequestType.Enabled = false;
            cmbRequestType.BackColor = SystemColors.ControlLight;
            txtAmountDue.Enabled = false;
            txtAmountDue.BackColor = SystemColors.ControlLight;
            dtpDueDate.Enabled = false;
            dtpDueDate.CalendarTitleBackColor = SystemColors.ControlLight;
            txtRef.Enabled = false;
            txtRef.BackColor = SystemColors.ControlLight;
            txtPurpose.Enabled = false;
            txtPurpose.BackColor = SystemColors.ControlLight;
            txtUploadChargeInfo.Enabled = false;
            txtUploadChargeInfo.BackColor = SystemColors.ControlLight;
            txtChargeDept.Enabled = false;
            txtChargeDept.BackColor = SystemColors.ControlLight;
            txtDivTer.Enabled = false;
            txtDivTer.BackColor = SystemColors.ControlLight;
            txtCharge.Enabled = false;
            txtCharge.BackColor = SystemColors.ControlLight;
            txtChargeAmount.Enabled = false;
            txtChargeAmount.BackColor = SystemColors.ControlLight;
            txtReason.Enabled = false;
            txtReason.BackColor = SystemColors.ControlLight;
            dgv_PRChargeinfo.Enabled = false;
            dgv_PRChargeinfo.BackgroundColor = SystemColors.ControlLight;
            PR_btnUploadDocs.Enabled = false;
            PR_btnUploadDocs.BackColor = SystemColors.ControlLight;
            cmbVendorATC.Enabled = false;
            cmbVendorATC.BackColor = SystemColors.ControlLight;

            btnbk1.Enabled = true;
        }

        private void HideLookUp()
        {
            switch (pnlLookUp.Height)
            {
                case 50: PanelAnimation.HideAnimation(pnlLookUp);
                    cmbLookUpType.Text = "";
                    break;
            }
        }

        private void HideChargeAbleInfo()
        {
            switch (pnlNewRequest.Visible)
            {
                case true: //AnimateHide(pnlNewRequest, pnlNewRequest.Height);
                    //pnlNewRequest.Visible = false;
                    Transition _transasition = new Transitions.Transition(new TransitionType_EaseInEaseOut(500));
                    _transasition.add(pnlNewRequest, "Height", 0);
                    _transasition.run();
                    _transasition.TransitionCompletedEvent += new EventHandler<Transition.Args>(_transition_finish_event);
                    break;
            }
        }

        private void ChargeAbleInfo_Animation()
        {
            pnlNewRequest.Height = 68;

            switch (pnlNewRequest.Visible)
            {
                //case true: //AnimateHide(pnlNewRequest, pnlNewRequest.Height);
                //    //pnlNewRequest.Visible = false;
                //    Transition _transasition = new Transitions.Transition(new TransitionType_EaseInEaseOut(500));
                //    _transasition.add(pnlNewRequest, "Height", 0);
                //    _transasition.run();
                //    _transasition.TransitionCompletedEvent += new EventHandler<Transition.Args>(_transition_finish_event);
                //    break;

                case false: //AnimateShow(pnlNewRequest, pnlNewRequest.Height);
                    pnlNewRequest.Height = 0;
                    pnlNewRequest.Visible = true;
                    _transition = new Transitions.Transition(new TransitionType_EaseInEaseOut(500));
                    _transition.add(pnlNewRequest, "Height", 68);
                    _transition.run();
                    break;
            }
        }

        private void NewState()
        {
            _isNew = true;

            EnableControls();
            ClearData();
            btn_RequestAdd.Enabled = false;
            btn_RequestEdit.Enabled = false;
            btn_RequestDelete.Enabled = false;
            btn_RequestSave.Enabled = true;
            btn_RequestRefresh.Enabled = true;
            btn_RequestClear.Enabled = true;
            btn_RequestLookUp.Enabled = true;

            txtStatus.Text = "";
            txtRequesterName.Text = "";
            txtStatus.WaterMark = "FOR APPROVAL";
            txtRequesterName.WaterMark = GlobalVar.TblEmployee.FirstName + " "
                                       + GlobalVar.TblEmployee.MiddleName.Substring(0, 1) + ". "
                                       + GlobalVar.TblEmployee.LastName;
            txtRequestNo.Text = "";
            txtRequesterName.Select();
            btnbk1.Enabled = false;

        }

        private void StartingState()
        {
            PR_lblFileSize.Text = "0";
            _isNew = false;
            _isEdit = false;

            DisableControls();

            _Utility.Clear(tab_Request);
            ClearData();
            btn_RequestEdit.Enabled = false;
            btn_RequestDelete.Enabled = false;
            btn_RequestSave.Enabled = false;
            btn_RequestRefresh.Enabled = false;
            btn_RequestClear.Enabled = false;
            btn_RequestAdd.Enabled = true;
            btn_RequestLookUp.Enabled = true;

            RequestList_dtpStartDate.Value = new DateTime(DateTime.Now.AddYears(-2).Year, DateTime.Now.Month, 1);
            RequestList_dtpEndDate.Value = DateTime.Now;
            if (!_isNew)
            {
                txtRequesterName.WaterMark = "";
                txtStatus.WaterMark = "";
            }

        }

        private void LookUpState()
        {
            _isEdit = false; _isNew = false;
            HideChargeAbleInfo();
            DisableControls();
            btn_RequestAdd.Enabled = true;
            btn_RequestEdit.Enabled = true;
            btn_RequestDelete.Enabled = false;
            btn_RequestRefresh.Enabled = true;
            btn_RequestLookUp.Enabled = true;
            btn_RequestClear.Enabled = true;

            btn_RequestSave.Enabled = false;
            //PR_dgvAttachment.Rows.Clear();
        }

        private void EditState()
        {
            _isNew = false;
            _isEdit = true;

            btn_RequestAdd.Enabled = false;
            btn_RequestDelete.Enabled = true;
            btn_RequestSave.Enabled = true;
            btn_RequestRefresh.Enabled = true;
            btn_RequestClear.Enabled = false;
            btn_RequestEdit.Enabled = false;
            EnableControls();
        }

        private void ComputeDebitCredit(DataGridView _dgv, Label _debit, Label _credit, Label _rows, Label _tax)
        {
            //Decimal _totalCharge = 0;
            //Decimal _ChargeAmount = 0;
            Decimal _totalTax = 0;
            decimal _totalCharge = 0;
            double _ChargeAmount = 0;
            int rows = 0;

            if (_dgv.Rows.Count <= 0)
            {
                lblTotalCharge.Text = "0.00";
                lblChargeAmount.Text = "0.00";
                btn_UpdateChargeInfo.Visible = false;
            }

            foreach (DataGridViewRow _row in _dgv.Rows)
            {
                foreach (DataGridViewCell _cell in _row.Cells)
                {
                    //if (_cell.Visible == true)
                    //{
                    switch (_cell.OwningColumn.HeaderText)
                    {
                        case "% Charge":
                            if (!string.IsNullOrEmpty(_cell.Value.ToString()))
                            {
                                //_totalCharge  += double.Parse(_cell.Value.ToString());
                                if (_cell.Visible)
                                {
                                    //_totalCharge += Convert.ToDecimal(_cell.Value.ToString()) / 100;

                                    _totalCharge += (Convert.ToDecimal(_cell.Value.ToString()));

                                    lblTotalCharge.Text = _totalCharge.ToString("0.00");

                                }
                                else
                                {
                                    lblTotalCharge.Text = _totalCharge.ToString("0.00");
                                }
                            }
                            break;


                        case "Charge Amount":
                            if (!string.IsNullOrEmpty(_cell.Value.ToString()))
                            {
                                //_ChargeAmount += Convert.ToDecimal(_cell.Value);
                                if (_cell.Visible)
                                {
                                    _ChargeAmount += double.Parse(_cell.Value.ToString());
                                    lblChargeAmount.Text = string.Format("{0:#,00.00}", Convert.ToDecimal(_ChargeAmount.ToString()));
                                }
                                else
                                {
                                    lblChargeAmount.Text = string.Format("{0:#,00.00}", Convert.ToDecimal(_ChargeAmount.ToString()));
                                }
                            }

                            break;

                        case "Tax":
                            if (!string.IsNullOrEmpty(_cell.Value.ToString()))
                            {
                                _totalTax += Convert.ToDecimal(_cell.Value);
                            }
                            break;
                    }
                    //}

                }

                if (_row.Visible)
                {
                    rows++;
                }

            }

            _rows.Text = rows.ToString();
            _tax.Text = _totalTax.ToString("N");

            _dgv.ClearSelection();
            //}
            //else
            //{

            //}

            //_debit.Text = _totalCharge.ToString("N");
            //_credit.Text = _ChargeAmount.ToString("N");

        }

        private void Delete()
        {
            //_PaymentRequestPresenter.CanDelete();

            //if (_CanDelete)
            //{

            if (_isEdit)
            {
                _PaymentRequestPresenter.CanDelete();
                if (!_CanDelete)
                {
                    return;
                }
                if (_MsgBox.NotifyInterface("DELETE", "Are you sure to DELETE this Request?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    string Delete = "Payment Request?" + txtRequestNo.Text;
                    _frmDeleteBox = new frmDeleteBox();
                    //if (_frmDeleteBox.ShowConfirmDialog(ref Delete, frmDeleteBox.InputDialogType.Delete) == DialogResult.Yes)
                    //{

                    _PaymentRequestPresenter.Delete();

                    _MsgBox.NotifyInterface("Success", "Info Deleted",
                    frmMessageBox.NotifyInterfaceType.Information,
                    frmMessageBox.NotifyInterfaceButton.OK);

                    _Utility.Clear(tab_Request);
                    //}
                }
            }
        }

        private void AddToGrid(string[] txts, DataGridView dgv)
        {
            dgv.Rows.Add(txts);
        }

        private void _transition_finish_event(object sender, Transition.Args e)
        {
            pnlNewRequest.Visible = false;
        }

        public void ClearData()
        {
            if (_TblPaymentRequestHdr != null && _TblPaymentRequestDtl != null)
            {
                _TblPaymentRequestHdr.Clear();
                _TblPaymentRequestDtl.Clear();
            }
            else
            {
                return;
            }
        }

        public void InsertChargeAbleToGrid(DataGridView dgv)
        {
            //string[] _AccountInfo;

            dgv_PRChargeinfo.Rows.Add(0, "Dtl_No", "Req_No", ChargeAbleDeptCode,
                                                                      txtChargeDept.Text,
                                                                      txtDivTer.Text,
                //(Convert.ToDecimal(txtCharge.Text) * 100).ToString("0.00"),
                                                                      txtCharge.Text,
                                                                      txtChargeAmount.Text,
                                                                      txtReason.Text);
            _Utility.Clear(pnlNewRequest);
        }

        //private void CheckStateofDgv_PRChargeInfo()
        //{
        //    _AllSelectedCharge = true;
        //    _SelectedChargeRows = 0;

        //    foreach (DataGridViewRow _row in dgv_PRChargeinfo.Rows)
        //    {
        //        if (Convert.ToBoolean(_row.Cells[0].Value) == true)
        //        {
        //            _SelectedChargeRows += 1;

        //        }
        //        else
        //        {
        //            _AllSelectedCharge = false;
        //            //break;
        //        }
        //    } 
        //    _SelectAllCharges.Checked = _AllSelectedCharge;
        //}

        //private void CheckStateofDgv_RequestPosting()
        //{
        //    if (dgv_RequestPosting.Rows.Count > 0)
        //    {
        //        _AllSelectedRequest = true;
        //        _SelectedRequestRows = 0;

        //        foreach (DataGridViewRow _row in dgv_RequestPosting.Rows)
        //        {
        //            if (Convert.ToBoolean(_row.Cells[0].Value) == true)
        //            {
        //                _SelectedRequestRows += 1;

        //            }
        //            else
        //            {
        //                _AllSelectedRequest = false;
        //                //break;
        //            }
        //        }

        //        _SelectAllRequest.Checked = _AllSelectedRequest;
        //    }
        //}

        //private void ShowSelectAllCharge()
        //{
        //    foreach (Control _ctrl in dgv_PRChargeinfo.Controls)
        //    {
        //        if (_ctrl is MaterialSkin.Controls.MaterialCheckBox)
        //        {
        //            dgv_PRChargeinfo.Invoke(new Action(() => dgv_PRChargeinfo.Controls.Remove(_ctrl)));
        //            break;
        //        }
        //    }

        //    foreach (DataGridViewRow row in dgv_PRChargeinfo.Rows)
        //    {
        //        if (row.Visible)
        //        {
        //            _SelectAllCharges = new MaterialSkin.Controls.MaterialCheckBox();
        //            _SelectAllCharges.Name = "ChkCharge_SelectAll";
        //            _SelectAllCharges.Size = new Size(dgv_PRChargeinfo.FirstDisplayedCell.ContentBounds.Width, dgv_PRChargeinfo.FirstDisplayedCell.ContentBounds.Height);
        //            _SelectAllCharges.Location = new Point(dgv_PRChargeinfo.FirstDisplayedCell.ContentBounds.X , dgv_PRChargeinfo.FirstDisplayedCell.ContentBounds.Y);
        //            _SelectAllCharges.MouseClick += new MouseEventHandler(_ChargeInfoSelectAll_CheckedChanged);
        //            dgv_PRChargeinfo.Invoke(new Action(() => dgv_PRChargeinfo.Controls.Add(_SelectAllCharges)));

        //            break;
        //        }
        //    }
        //}

        //private void ShowSelectAllRequest()
        //{
        //    foreach (Control _ctrl in dgv_RequestPosting.Controls)
        //    {
        //        if (_ctrl is MaterialSkin.Controls.MaterialCheckBox)
        //        {
        //            dgv_RequestPosting.Invoke(new Action(() => dgv_RequestPosting.Controls.Remove(_ctrl)));
        //            break;
        //        }
        //    }

        //    foreach (DataGridViewRow row in dgv_RequestPosting.Rows)
        //    {
        //        if (row.Visible)
        //        {
        //            _SelectAllRequest = new MaterialSkin.Controls.MaterialCheckBox();
        //            _SelectAllRequest.Name = "ChkRequest_SelectAll";
        //            _SelectAllRequest.Size = new Size(dgv_RequestPosting.FirstDisplayedCell.ContentBounds.Width, dgv_RequestPosting.FirstDisplayedCell.ContentBounds.Height);
        //            _SelectAllRequest.Location = new Point(dgv_RequestPosting.FirstDisplayedCell.ContentBounds.X, dgv_RequestPosting.FirstDisplayedCell.ContentBounds.Y);
        //            _SelectAllRequest.MouseClick += new MouseEventHandler(_RequestSelectAll_CheckedChanged);
        //            dgv_RequestPosting.Invoke(new Action(() => dgv_RequestPosting.Controls.Add(_SelectAllRequest)));

        //            break;
        //        }
        //    }
        //}

        public string GetReqName()
        {
            string ReqName = string.Empty;
            if (!_isEdit && _isNew)
            {
                ReqName = txtRequesterName.WaterMark;
            }
            if (_isEdit && !_isNew)
            {
                ReqName = txtRequesterName.Text;
            }

            return ReqName;
        }


        #endregion

        #region DataGridAction

        //private void dgv_RequestPosting_MouseClick(object sender, MouseEventArgs e)
        //{
        //    if (e.Button == System.Windows.Forms.MouseButtons.Right && dgv_RequestPosting.CurrentCell != null)
        //    {
        //        ContMenuView.Show(Cursor.Position.X, Cursor.Position.Y);
        //    }
        //}

        private void dgv_RequestPosting_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left || e.Button == MouseButtons.Right)
            {
                try
                {
                    if (e.RowIndex >= 0)
                    {
                        dgv_RequestPosting.CurrentCell = dgv_RequestPosting.Rows[e.RowIndex].Cells[e.ColumnIndex];

                        dgv_RequestPosting.Rows[e.RowIndex].Selected = true;
                        dgv_RequestPosting.Focus();

                        switch (PRAuthorize_cmbTransactionType.Text)
                        {
                            case "Encoded Request":
                                //dgv_RequestPosting.ContextMenuStrip = null;
                                _ViewSelectedRequestNo = dgv_RequestPosting.Rows[e.RowIndex].Cells["RequestNo"].Value.ToString();
                                break;

                            case "Uploaded Batch Request":
                                //dgv_RequestPosting.ContextMenuStrip = ContMenuView;
                                _SelectedPRBatchFileName = dgv_RequestPosting.Rows[e.RowIndex].Cells["PR_FileName"].Value.ToString();
                                break;
                        }
                        // _ViewSelectedRequestNo = dgv_RequestPosting.Rows[e.RowIndex].Cells["RequestNo"].Value.ToString();
                    }
                }
                catch (Exception)
                {

                }
            }
        }

        private void dgv_PRChargeinfo_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            Label _label = new Label();
            ComputeDebitCredit(dgv_PRChargeinfo, lblTotalCharge, lblChargeAmount, lblChargeTotalRowCount, _label);
            DisableAmountDue();
            RefreshDgvChkBox(dgv_PRChargeinfo);
            CheckStateDgv(dgv_PRChargeinfo);
        }

        private void dgv_PRChargeinfo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgv_PRChargeinfo.SelectedRows.Count > 0)
            {
                DataGridViewRow rw = (DataGridViewRow)dgv_PRChargeinfo.Rows[e.RowIndex];
                btn_UpdateChargeInfo.Visible = true;
                _SelectedChargeIndex = rw.Index;
                _SelectedCharge = Convert.ToDecimal(dgv_PRChargeinfo.SelectedRows[0].Cells[7].Value + string.Empty);

                ChargeAbleDeptCode = dgv_PRChargeinfo.SelectedRows[0].Cells[3].Value + string.Empty;
                txtChargeDept.Text = dgv_PRChargeinfo.SelectedRows[0].Cells[4].Value + string.Empty;
                txtDivTer.Text = dgv_PRChargeinfo.SelectedRows[0].Cells[5].Value + string.Empty;
                txtCharge.Text = dgv_PRChargeinfo.SelectedRows[0].Cells[6].Value + string.Empty;
                txtChargeAmount.Text = dgv_PRChargeinfo.SelectedRows[0].Cells[7].Value + string.Empty;
                txtReason.Text = dgv_PRChargeinfo.SelectedRows[0].Cells[8].Value + string.Empty;

            }
        }

        private void dgv_PRChargeinfo_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            Label _label = new Label();
            ComputeDebitCredit(dgv_PRChargeinfo, lblTotalCharge, lblChargeAmount, lblChargeTotalRowCount, _label);
            DisableAmountDue();
            RefreshDgvChkBox(dgv_PRChargeinfo);
            CheckStateDgv(dgv_PRChargeinfo);
        }

        private void dgv_PRChargeinfo_Resize(object sender, EventArgs e)
        {
            lbl_ChargeTotal.Width = (dgv_PRChargeinfo.Columns[0].Width * 2) - (150);
            lblTotalCharge.Width = dgv_PRChargeinfo.Columns[0].Width;
            lblChargeAmount.Width = dgv_PRChargeinfo.Columns[0].Width;
        }

        private void dgv_PRChargeinfo_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            //if (dgv_PRChargeinfo.RowCount > 0)
            //{
            //    MetroMessageBox.Show(this, "\nPlease finish editing the selected item before sorting.", "JOURNAL VOUCHER | 'EDIT JV", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            //}
        }

        private void dgv_PRChargeinfo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgv_PRChargeinfo.Columns[0].Index)
            {
                DataGridViewRow rw = (DataGridViewRow)dgv_PRChargeinfo.Rows[e.RowIndex];

                switch (Convert.ToBoolean(rw.Cells[0].Value))
                {
                    case true: rw.Cells[0].Value = false;

                        break;

                    case false: rw.Cells[0].Value = true;

                        break;
                }
                CheckStateDgv(dgv_PRChargeinfo);
            }


            return;
        }

        private void dgv_RequestPosting_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref dgv_RequestPosting, e);

            ((MaterialCheckBox)dgv_RequestPosting.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("PRAuthorizationSelectAll").ToUpper()).FirstOrDefault()).Checked =
                dgv_RequestPosting.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true && a.Cells[0].Visible == true).Count() == dgv_RequestPosting.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow != true).Count();
            //if (e.ColumnIndex == dgv_RequestPosting.Columns[0].Index)
            //{
            //    DataGridViewRow rw = (DataGridViewRow)dgv_RequestPosting.Rows[e.RowIndex];

            //    switch (Convert.ToBoolean(rw.Cells[0].Value))
            //    {
            //        case true: rw.Cells[0].Value = false;

            //            break;

            //        case false: rw.Cells[0].Value = true;

            //            break;
            //    }
            //}
            //CheckStateDgv(dgv_RequestPosting);
        }

        #endregion

        #region Properties

        public string RequestNo
        {
            get
            {
                return txtRequestNo.Text;
            }
            //set
            //{
            //    _RequestNo = value;
            //}
        }

        public string GeneratedRequestNo
        {
            get { return GeneratedReqNo; }
            set { GeneratedReqNo = value; txtRequestNo.Text = value; }
        }

        public TblAuthorizationHdr TblAuthorizationHdr
        {
            get
            {
                this._TblAuthorizationHdr = new TblAuthorizationHdr()
                {
                    RefNo = _SelectedRequestNo,
                    SourceDoc = "PR",
                    IsAuthorized = _IsAuthorized,
                    AuthorizedDate = DateTime.Now,
                    AuthorizedBy = GlobalVar.TblEmployee.EmpCode,
                };
                return this._TblAuthorizationHdr;
            }
        }

        public bool CanUpdateChargeInGrid
        {
            get
            {
                return _CanUpdateChargeInGrid;
            }
            set
            {
                _CanUpdateChargeInGrid = value;
            }
        }

        public IList<RefPaymentRequestStatus> RefPaymentRequestStatus
        {
            set { _RefPaymentRequestStatus = value; }
        }

        public IList<TblPaymentRequestHdr> TblPaymentRequestHdr
        {
            get
            {
                string ReqName = GetReqName();
                string DeptCode = string.Empty;

                _TblPaymentRequestHdr = new List<TblPaymentRequestHdr>();

                _TblPaymentRequestHdr.Add
                    (
                        new TblPaymentRequestHdr()
                        {
                            RequestNo = txtRequestNo.Text,
                            RequestDate = dtRPDate.Value,
                            RequesterName = ReqName,
                            DeptCode = GlobalVar.TblEmployee.DeptCode,
                            RequestStatus = StatusCode,
                            CheckName = _Utility.Replace_SpecialChar(txtCheckName.Text),
                            VendorID = txtVendorID.Text,
                            VendorATC = cmbVendorATC.Text.ToUpper() == "NA" ? "" : cmbVendorATC.Text.ToUpper(),
                            RequestType = Convert.ToInt32(cmbRequestType.SelectedValue),
                            AmountDue = Convert.ToDecimal(string.Format("{0:0.####}", Convert.ToDecimal(txtAmountDue.Text))),
                            DueDate = dtpDueDate.Value,
                            Reference = txtRef.Text.TrimStart().TrimEnd(),
                            Purpose = txtPurpose.Text,
                            AuditUser = GlobalVar.TblEmployee.EmpCode,
                            AuditDate = DateTime.Now,
                            EditUser = GlobalVar.TblEmployee.EmpCode,
                            EditDate = DateTime.Now,
                        }
                    );

                return _TblPaymentRequestHdr;
            }
            set
            {
                _TblPaymentRequestHdr = value;
            }
        }

        public IList<TblPaymentRequestDtl> TblPaymentRequestDtl
        {
            get
            {
                _TblPaymentRequestDtl = new List<TblPaymentRequestDtl>();

                foreach (DataGridViewRow dr in dgv_PRChargeinfo.Rows)
                {
                    _TblPaymentRequestDtl.Add
                        (
                            new TblPaymentRequestDtl()
                            {
                                RequestDtlNo = dr.Cells[1].Value.ToString(),
                                RequestNo = dr.Cells[2].Value.ToString(),
                                DeptCode = dr.Cells[3].Value.ToString(),
                                PercentCharge = Convert.ToDecimal(string.Format("{0:0.####}", Convert.ToDecimal(dr.Cells[6].Value.ToString()))),
                                ChargeAmount = Convert.ToDecimal(string.Format("{0:0.####}", Convert.ToDecimal(dr.Cells[7].Value.ToString()))),
                                //ChargeAmount = Convert.ToDecimal(dr.Cells[7].Value.ToString()),
                                Reason = _Utility.Replace_SpecialChar(dr.Cells[8].Value.ToString()),
                                AuditUser = GlobalVar.TblEmployee.EmpCode,
                                AuditDate = DateTime.Now,
                                EditUser = GlobalVar.TblEmployee.EmpCode,
                                EditDate = DateTime.Now,
                            }

                        );
                }
                return _TblPaymentRequestDtl;

            }
            set
            {
                _TblPaymentRequestDtl = value;
                _PaymentRequestPresenter.LookUpDeptSegment();
                foreach (TblPaymentRequestDtl item in _TblPaymentRequestDtl)
                {
                    string Dept = string.Empty;
                    string DvsnTrtry = string.Empty;

                    foreach (qryDeptSegment DeptSegment in _LookUpDeptSegment)
                    {
                        if (item.DeptCode == DeptSegment.DeptCode)
                        {
                            Dept = DeptSegment.DeptDesc;
                            DvsnTrtry = DeptSegment.DivDesc + " - " + DeptSegment.TerDesc;
                            break;
                        }
                    }

                    dgv_PRChargeinfo.Rows.Add(0,
                                              item.RequestDtlNo,
                                              item.RequestNo,
                                              item.DeptCode,
                                              Dept,
                                              DvsnTrtry,
                                              item.PercentCharge.ToString("0.##"),
                                              item.ChargeAmount.ToString("0.##"),
                                              item.Reason
                                              );
                }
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

        public IList<RefPaymentRequestType> RefPaymentRequestType
        {
            set
            {
                cmbRequestType.DataSource = _Utility.ToDataTable<RefPaymentRequestType>(value);
                cmbRequestType.ValueMember = "RequestType";
                cmbRequestType.DisplayMember = "RequestDesc";
                cmbRequestType.SelectedIndex = -1;

                RefPaymentRequestType _RefPaymentRequestType = new RefPaymentRequestType();
                _RefPaymentRequestType.RequestDesc = "ALL";
                _RefPaymentRequestType.RequestType = 0;
                value.Add(_RefPaymentRequestType);

                RequestList_cmbClassID.DataSource = value.Select(a => new
                {
                    RequestType = a.RequestType,
                    RequestDesc = a.RequestDesc
                }).OrderBy(x => x.RequestDesc).ToList();
                RequestList_cmbClassID.ValueMember = "RequestType";
                RequestList_cmbClassID.DisplayMember = "RequestDesc";
                RequestList_cmbClassID.SelectedIndex = 0;

                Reprint_cmbClassID.DataSource = value.Select(a => new
                {
                    RequestType = a.RequestType,
                    RequestDesc = a.RequestDesc
                }).OrderBy(x => x.RequestDesc).ToList();
                Reprint_cmbClassID.ValueMember = "RequestType";
                Reprint_cmbClassID.DisplayMember = "RequestDesc";
                Reprint_cmbClassID.SelectedIndex = 0;

                switch (GlobalVar.TblEmployee.DeptCode)
                {
                    case "MRDEV":
                    case "MRWB":
                    case "AUDIT":
                        cmbRequestType.SelectedValue = 9;
                        cmbRequestType.Enabled = false;
                        break;

                    default:
                        break;
                }

            }
        }

        public IList<TblChartOfAccountsDepartment> RefDepartment
        {
            set
            {
                _RefDepartment = value;
            }
        }

        public IList<qryVendorLookUp> LookUpVendor
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                _LookUpVendor = value;
            }
        }

        public IList<qryDeptSegment> LookUpLocations
        {
            set
            {
                _LookUpDeptSegment = value;
            }
        }

        public bool CanInsertToGrid
        {
            get
            {
                return _CanInsertToGrid;
            }
            set
            {
                _CanInsertToGrid = value;
            }
        }

        public qryChargeInfo qryChargeInfo
        {

            get
            {

                //if (string.IsNullOrEmpty(txtAmountDue.Text))
                //{
                //    txtAmountDue.Text = "0";
                //}
                //if (string.IsNullOrEmpty(txtCharge.Text))
                //{
                //    txtCharge.Text ="0";
                //}
                //if (string.IsNullOrEmpty(txtTotalCharge.Text))
                //{
                //    txtTotalCharge.Text = "0";
                //}

                decimal PercentCharge;
                decimal ChargeAmount;
                decimal AmountDue;
                //decimal TotalChargeAmountInGrid;

                this._qryChargeInfo = new qryChargeInfo()
                {
                    DepartmentCode = ChargeAbleDeptCode,
                    DivisionTerritory = txtDivTer.Text,
                    PercentCharge = decimal.TryParse(txtCharge.Text, out PercentCharge) ? PercentCharge : 0,
                    ChargeAmount = decimal.TryParse(txtChargeAmount.Text, out ChargeAmount) ? ChargeAmount : 0,
                    Reason = txtReason.Text,
                    AmountDue = decimal.TryParse(txtAmountDue.Text, out AmountDue) ? AmountDue : 0,
                    ToBeInsertChargeAmount = _ToBeInsertChargeAmount,
                    TotalChargeAmountInGrid = decimal.TryParse(lblChargeAmount.Text, out ChargeAmount) ? ChargeAmount : 0,
                    TotalPercentCharge = decimal.TryParse(lblTotalCharge.Text, out PercentCharge) ? PercentCharge : 0
                };
                return _qryChargeInfo;
            }
        }

        public qryRequestForm qryRequestForm
        {
            get
            {
                string ReqName = GetReqName();
                decimal AmountDue;

                if (_isNew)
                { StatusCode = "FA"; }

                this._qryRequestForm = new qryRequestForm()
                {
                    RequestDate = dtRPDate.Value,
                    RequesterName = ReqName,
                    DeptCode = _DeptCode,
                    RequestStatus = StatusCode,
                    CheckName = txtCheckName.Text,
                    VendorID = txtVendorID.Text,
                    RequestType = Convert.ToInt32(cmbRequestType.SelectedValue),
                    AmountDue = decimal.TryParse(txtAmountDue.Text, out AmountDue) ? AmountDue : 0,
                    DueDate = Convert.ToDateTime(dtpDueDate.Value),
                    Reference = txtRef.Text,
                    Purpose = txtPurpose.Text,
                    SelectedATC = cmbVendorATC.Text
                };

                return _qryRequestForm;
            }
        }

        public decimal SelectedChargeAmount
        {
            get
            {
                return _SelectedCharge;
            }
        }

        public string VendorID
        {
            get
            {
                string _VendorID = string.Empty;
                txtVendorID.Invoke(new Action(() => _VendorID = txtVendorID.Text));
                return _VendorID;
            }
        }

        public qryRequestUpload qryRequestUpload
        {
            get
            {
                return _qryRequestUpload;
            }
        }

        public string EmpCode
        {
            get { return GlobalVar.TblEmployee.EmpCode; }
        }

        public IList<qryPaymentRequestList> qryRequestList
        {
            set
            {
                _qryPaymentRequestList = new List<qryPaymentRequestList>();
                _qryPaymentRequestList = value.ToList();
            }
        }

        #endregion

        #region AddToGrid Buttons

        private void btnAddChargeInfo_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCharge.Text) || txtCharge.Text == "." || Convert.ToDecimal(txtChargeAmount.Text) <= 0)
            {
                return;
            }

            _ToBeInsertChargeAmount = Convert.ToDecimal(txtChargeAmount.Text) + Convert.ToDecimal(lblChargeAmount.Text);

            _PaymentRequestPresenter.CanInsertToGrid();

            if (_CanInsertToGrid)
            {
                //TxtLists = new string[] { "0002", "1002 - 0000", txtCharge.Text, txtTotalCharge.Text, txtReason.Text };
                //AddToGrid(TxtLists, dgv_PRChargeinfo);
                InsertChargeAbleToGrid(dgv_PRChargeinfo);
                RefreshDgvChkBox(dgv_PRChargeinfo);
                CheckStateDgv(dgv_PRChargeinfo);
            }

        }

        #endregion

        #region TextBoxes Properties

        private void txtUploadChargeInfo_Click(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtAmountDue.Text))
                {
                    OpenFileDialog dialog = new OpenFileDialog();
                    dialog.Filter = "Excel WorkBook 97-2003|*.xls|Excel WorkBook|*.xlsx"; // file types, that will be allowed to upload
                    dialog.FilterIndex = 1;
                    dialog.RestoreDirectory = true;
                    dialog.Multiselect = false; // allow/deny user to upload more than one file at a time
                    if (dialog.ShowDialog() == DialogResult.OK) // if user clicked OK
                    {
                        if (dialog.FileName != "")
                        {
                            String path = dialog.FileName; // get name of file
                            using (StreamReader reader = new StreamReader(new FileStream(path, FileMode.Open), new UTF8Encoding())) // do anything you want, e.g. read it
                            {
                                txtUploadChargeInfo.Text = path;
                            }
                        }
                        else
                        {
                            _MsgBox.NotifyInterface("Notice", "choose Excel sheet path..",
                            frmMessageBox.NotifyInterfaceType.Information,
                            frmMessageBox.NotifyInterfaceButton.OK);
                            //MetroMessageBox.Show(this, "", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                }
                else
                {
                    _MsgBox.NotifyInterface("Error", "Amount Due is empty",
                            frmMessageBox.NotifyInterfaceType.Error,
                            frmMessageBox.NotifyInterfaceButton.OK);
                }
            }
            catch (Exception ex)
            {
                _MsgBox.NotifyInterface("Error", ex.Message,
                            frmMessageBox.NotifyInterfaceType.Error,
                            frmMessageBox.NotifyInterfaceButton.OK);
            }
        }

        private void txtPaymentNo_TextChanged(object sender, EventArgs e)
        {

            DataTable dt = _Utility.ToDataTable<qryPaymentRequestList>(this._qryPaymentRequestList);
            DataView DV = new DataView(dt);

            if (Auth_txtPaymentNo.Text != string.Empty && _qryPaymentRequestList != null)
            {
                //foreach (DataGridViewRow row in dgv_RequestPosting.Rows)
                //{
                //    if (row.Cells[1].Value.ToString().Trim().Contains(txtPaymentNo.Text.Trim()))
                //    {
                //        row.Visible = true;
                //    }
                //    else
                //        row.Visible = false;
                //}
                DV.RowFilter = string.Format("RequestNo LIKE '%{0}%'", Auth_txtPaymentNo.Text);
                dgv_RequestPosting.DataSource = DV;
                //(dt).DefaultView.RowFilter = string.Format("RequestNo LIKE '%{0}%'", txtPaymentNo.Text);

            }
            else
            {
                //_PaymentRequestPresenter.readRequestList();
            }
        }

        private void txtPayeeName_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                //if (!string.IsNullOrWhiteSpace(txtVendorName.Text.Trim()))
                //{

                //    string[] _List;
                //    DataTable dtbl = new DataTable();

                //    dtbl.Columns.Add(new DataColumn("Vendor ID", typeof(string)));
                //    dtbl.Columns.Add(new DataColumn("Name of Vendor", typeof(string)));
                //    dtbl.Columns.Add(new DataColumn("Vendor Type", typeof(string)));

                //    dtbl.Rows.Add("1864", "MERALCO", "COMPANY");
                //    frmLookUp f = new frmLookUp(dtbl, "");
                //    f.ShowDialog();

                //    if (f.Records != null)
                //    {
                //        txtVendorName.Text = f.Records[1].ToString();
                //    }
                //}
                //else
                //{

                //}
            }

        }

        private void txtUploadChargeInfo_ButtonClick(object sender, EventArgs e)
        {
            if (BGworker_Uploading.IsBusy == false && !string.IsNullOrEmpty(txtUploadChargeInfo.Text))
            {
                string destFile = System.IO.Path.Combine(PRDtlUpload_ServerPath, Path.GetFileName(txtUploadChargeInfo.Text));
                _Utility.Upload_AttachmentToServer(destFile, txtUploadChargeInfo.Text);

                objUpload = "UPLOAD REQUEST DTL";
                _Loading = new frmLoading(this);
                _Loading.Show();
                Cursor.Current = Cursors.WaitCursor;
                BGworker_Uploading.RunWorkerAsync();
            }
        }

        private void txtDept_TextChanged(object sender, EventArgs e)
        {
            foreach (TblChartOfAccountsDepartment _ref in _RefDepartment)
            {
                if (_DeptCode == _ref.DeptCode)
                {
                    txtDept.Text = _ref.DeptDesc;
                    txtDeptHead.WaterMark = _ref.DeptHead;
                    break;
                }
            }
        }

        private void txtAmountDue_KeyPress(object sender, KeyPressEventArgs e)
        {
            _Utility.ValidateKeyPress(ref e, Utility.State.Float, txtAmountDue);
        }

        private void txtAmountDue_Leave(object sender, EventArgs e)
        {
            if (txtAmountDue.Text.Trim().Length <= 0)
            {
                txtCharge.ReadOnly = true;
                return;
            }
            txtCharge.ReadOnly = false;
            txtAmountDue.Text = string.Format("{0:0#,0.00}", Convert.ToDecimal(txtAmountDue.Text));

            switch (GlobalVar.TblEmployee.DeptCode)
            {
                case "MRDEV":
                case "MRWB":
                case "AUDIT":
                    dgv_PRChargeinfo.Rows.Clear();
                    ChargeAbleDeptCode = "MO";
                    txtChargeDept.Text = "HEAD OFFICE";
                    txtDivTer.Text = "HEAD OFFICE - HEAD OFFICE";
                    txtCharge.Text = "100";
                    txtChargeAmount.Text = txtAmountDue.Text;
                    txtReason.Text = "";

                    InsertChargeAbleToGrid(dgv_PRChargeinfo);
                    break;
            }

            if (txtStatus.Text == "FOR APPROVAL")
            {
                Label _label = new Label();
                dgv_PRChargeinfo.Rows[0].Cells["ChargeAmount"].Value = txtAmountDue.Text;
                ComputeDebitCredit(dgv_PRChargeinfo, lblTotalCharge, lblChargeAmount, lblChargeTotalRowCount, _label);
            }


            //txtCharge.Text ="100.0000";
            //double Percentage = (100 * double.Parse(txtAmountDue.Text) / 100);
            //txtChargeAmount.Text = Percentage.ToString("0,0.0000");

            //if (Convert.ToDecimal(txtCharge.Text) > 100)
            //{
            //    MetroMessageBox.Show(this, "", "Charge Percentage should not be greater than 100.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            //    txtCharge.Text = "100";
            //}

            //txtChargeAmount.Text = string.Format("{0:#,0.00##}", Math.Round(Convert.ToDecimal(txtAmount.Text) * Convert.ToDecimal(this._Rate / 100))); 

            //txtCharge.Text = (Convert.ToDecimal(txtCharge.Text) / 100).ToString("0.0000");
        }

        private void txtAmountDue_Enter(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtAmountDue.Text))
            {
                txtAmountDue.Text = string.Format("{0:0.##}", Convert.ToDecimal(txtAmountDue.Text));
            }
        }

        private void txtCharge_TextChanged(object sender, EventArgs e)
        {
            //if (_Change)
            //{

            //txtAmountDue.Text = string.Format("{0:0.####}", Convert.ToDecimal(txtAmountDue.Text));


            //else
            //{
            //    txtTotalCharge.Text = "";
            //}
            //}
            //if (!string.IsNullOrEmpty(txtCharge.Text) && Convert.ToDecimal(txtCharge.Text) > 100)
            //{
            //    txtCharge.Text = "100";
            //}
            //if (txtCharge.Text == "")
            //{
            //    txtCharge.Text = "";
            //}
            //else
            //{

            //}
        }

        private void txtCharge_Enter(object sender, EventArgs e)
        {

        }

        private void txtCharge_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtCharge.Text) && !string.IsNullOrEmpty(txtAmountDue.Text))
            {
                if (Convert.ToDecimal(txtCharge.Text) > 100)
                {
                    MetroMessageBox.Show(this, "", "Charge Percentage should not be greater than 100.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    txtCharge.Text = "100";
                }

                double Percentage = (double.Parse(txtCharge.Text) * double.Parse(txtAmountDue.Text) / 100);
                txtChargeAmount.Text = string.Format("{0:#,0.00}", Percentage); //Percentage.ToString("0,0.00");

                //txtChargeAmount.Text = string.Format("{0:#,0.00}", Math.Round(Convert.ToDecimal(txtAmountDue.Text) * Convert.ToDecimal(this._Rate / 100))); 

                //txtCharge.Text = (Convert.ToDecimal(txtCharge.Text) / 100).ToString("0.00");
            }
            else
            {
                txtCharge.Text = "";
                _MsgBox.NotifyInterface("Error", "Amount is Empty.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            }
        }

        private void txtCharge_KeyPress(object sender, KeyPressEventArgs e)
        {
            _Utility.ValidateKeyPress(ref e, Utility.State.Float, txtCharge);



        }

        private void txtAmountDue_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtAmountDue.Text))
            {
                //txtCharge.ReadOnly = false;
            }
            else
            {
                //txtCharge.ReadOnly = true;
                txtCharge.Text = "";
                txtChargeAmount.Text = "";

            }
        }

        #endregion

        #region CheckBox Properties

        private void _ChargeInfoSelectAll_CheckedChanged(object sender, MouseEventArgs e)
        {
            switch (_SelectAllCharges.Checked)
            {
                case true:
                    foreach (DataGridViewRow _row in dgv_PRChargeinfo.Rows)
                    {
                        _row.Cells[0].Value = true;
                    }
                    break;

                case false:
                    foreach (DataGridViewRow _row in dgv_PRChargeinfo.Rows)
                    {
                        _row.Cells[0].Value = false;
                    }
                    break;
            }

            CheckStateDgv(dgv_PRChargeinfo);
        }

        private void _RequestSelectAll_CheckedChanged(object sender, MouseEventArgs e)
        {
            switch (_SelectAllRequest.Checked)
            {
                case true:
                    foreach (DataGridViewRow _row in dgv_RequestPosting.Rows)
                    {
                        _row.Cells[0].Value = true;
                    }
                    break;

                case false:
                    foreach (DataGridViewRow _row in dgv_RequestPosting.Rows)
                    {
                        _row.Cells[0].Value = false;
                    }
                    break;
            }

            CheckStateDgv(dgv_RequestPosting);
        }


        #endregion

        #region BgWorker

        private void BGworker_DoWork(object sender, DoWorkEventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            if (objTask != null && !string.IsNullOrEmpty(objTask.ToString()))
            {
                switch (objTask.ToString().ToUpper())
                {
                    //case "REPRINT SELECTED REQUESTS":
                    //    { 

                    //    }
                    //    break; 
                    case "SEARCH REPRINT UPLOADED REQUEST LIST":
                        {
                            _PaymentRequestPresenter.GetReprintPRList_Uploaded();
                        }
                        break;
                    case "SEARCH REPRINT ENCODED REQUEST LIST":
                        {
                            _PaymentRequestPresenter.GetReprintPRList_Encoded();
                        }
                        break;
                    //case "PRINT AUTHORIZE REQUEST LIST":
                    //    {
                    //        _PaymentRequestPresenter.PrintAuthorizedPaymentRequests();
                    //    }
                    //break;
                    case "GET LIST REQUEST BY BATCH NAME":
                        {
                            _PaymentRequestPresenter.GetListRequestByBatchName();
                        }
                        break;
                    case "DENY ENCODED REQUEST":
                        {
                            _PaymentRequestPresenter.DenyEncodedRequest();
                        }
                        break;
                    case "DENY UPLOADED BATCH REQUEST":
                        {
                            _PaymentRequestPresenter.DenyUploadedRequest();
                        }
                        break;
                    case "APPROVE ENCODED REQUEST":
                        {
                            _PaymentRequestPresenter.Approve_Print_EncodedRequest();
                        }
                        break;

                    case "APPROVE UPLOADED BATCH REQUEST":
                        {
                            _PaymentRequestPresenter.Approve_Print_UploadedRequest();
                        }
                        break;

                    case "SEARCH REQUEST BY VENDOR ID":
                        {
                            _PaymentRequestPresenter.LookUpPaymentRequestHdr_ByVendorID();
                        }
                        break;

                    case "SEARCH REQUEST BY REQUEST NO":
                        {
                            _PaymentRequestPresenter.LookUpPaymentRequestHdr_ByReqNo();
                        }
                        break;

                    case "SEARCH REQUEST BY REFERENCE":
                        {
                            _PaymentRequestPresenter.LookUpPaymentRequestHdr_ByReference();
                        }
                        break;
                    case "DEPARTMENT":
                        {
                            _PaymentRequestPresenter.LookUpDeptSegment();
                        }
                        break;
                    case "VENDOR NAME":
                        {
                            _PaymentRequestPresenter.LookUpVendor();
                        }
                        break;
                    case "FOR AUTH UPLOADED REQUEST LIST":
                        {
                            _PaymentRequestPresenter.GetUploadedRequestList();
                        }
                        break;
                    case "FOR AUTH ENCODED REQUEST LIST":
                        {
                            _PaymentRequestPresenter.readRequestList();
                        }
                        break;
                    case "PR_REFERENCE":
                        {
                            if (_isNew)
                            {
                                _PaymentRequestPresenter.New_CheckPRReference();
                            }

                            if (_isEdit)
                            {
                                _PaymentRequestPresenter.Update_CheckPRReference();
                            }
                        }
                        break;
                    //case "READ UPLOADED REQUEST LIST":
                    //    {
                    //        _PaymentRequestPresenter.readPRListUploadedByUser();
                    //    }
                    //    break;
                    case "READ REQUEST LIST":
                        {
                            _PaymentRequestPresenter.readPRListEncodedByUser();
                        }
                        break;
                }
            }
        }

        private void BGworker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (objTask != null && !string.IsNullOrEmpty(objTask.ToString()))
            {
                _SearchString = string.Empty;
                string[,] filter;
                _Loading.LoadingUpdate(100, "Fetching Finish");
                switch (objTask.ToString().ToUpper())
                {
                    case "SEARCH REPRINT UPLOADED REQUEST LIST":
                        {
                            //DataTable dt;
                            Reprint_dgvRequestlist.DataSource = _Utility.ToDataTable<qryUploadedRequestList>(this._qryReprintPRList_Uploaded); //dt.DefaultView;
                            Cursor.Current = Cursors.Default;
                            objTask = null;
                        }
                        break;
                    case "SEARCH REPRINT ENCODED REQUEST LIST":
                        {
                            Reprint_dgvRequestlist.DataSource = _Utility.ToDataTable<qryEncodedRequestList>(this._qryReprintPRList_Encoded);
                            Cursor.Current = Cursors.Default;
                            objTask = null;
                        }
                        break;
                    //case "PRINT AUTHORIZE REQUEST LIST":
                    //    {
                    //        frmReportViewer reportViewer = new frmReportViewer(this);
                    //        reportViewer.Show();
                    //    }
                    //    break;
                    case "GET LIST REQUEST BY BATCH NAME":
                        {
                            _Loading.LoadingUpdate(100, "Fetching Finish");
                            Show_RequestListByBatchName();
                        }
                        break;

                    case "DENY ENCODED REQUEST":
                    case "DENY UPLOADED BATCH REQUEST":
                        {
                            //if (_SelectedPRPosting == 1)
                            //{
                            //    _ApprovedPRIsOne = true;
                            //}
                            //_PaymentRequestPresenter.readRequestList();
                            //btn_RequestRefresh_Click(Sender, e);
                            //SelectTransactionForAuthorization();
                            dgv_RequestPosting.DataSource = null;
                            _MsgBox.NotifyInterface("Success", "Denied Requests Completed",
                                frmMessageBox.NotifyInterfaceType.Information,
                                frmMessageBox.NotifyInterfaceButton.OK);
                        }
                        break;

                    case "APPROVE ENCODED REQUEST":
                        {
                            //if (_SelectedPRPosting == 1)
                            //{
                            //    _ApprovedPRIsOne = true;
                            //}
                            //_PaymentRequestPresenter.readRequestList();
                            //btn_RequestRefresh_Click(Sender, e);

                            //_MsgBox.NotifyInterface("Success", "Approved Complete",
                            //    frmMessageBox.NotifyInterfaceType.Information,
                            //    frmMessageBox.NotifyInterfaceButton.OK);
                            if (!_CanCreate)
                            {
                                return;
                            }
                            _MsgBox.NotifyInterface("Success", "Email Notifification & Approval has been completed.",
                               frmMessageBox.NotifyInterfaceType.Information,
                               frmMessageBox.NotifyInterfaceButton.OK);
                            dgv_RequestPosting.DataSource = null;
                            frmReportViewer reportViewer = new frmReportViewer(this);
                            reportViewer.Show();
                            ReDirectToInvoice(false);
                        }
                        break;

                    case "APPROVE UPLOADED BATCH REQUEST":
                        {
                            if (!_CanCreate)
                            {
                                return;
                            }
                            //SelectTransactionForAuthorization();
                            _MsgBox.NotifyInterface("Success", "Email Notifification & Approval has been completed.",
                                frmMessageBox.NotifyInterfaceType.Information,
                                frmMessageBox.NotifyInterfaceButton.OK);
                            dgv_RequestPosting.DataSource = null;
                            foreach (string item in _SelectedRequest_List)
                            {
                                _SelectedPRBatchFileName = item;
                                _PaymentRequestPresenter.GetRequestNoListByBatchName();
                                _PaymentRequestPresenter.Do_PrintAuthorizedPaymentRequest();
                                frmReportViewer reportViewer = new frmReportViewer(this);
                                reportViewer.Show();
                            }
                            ReDirectToInvoice(true);
                        }
                        break;

                    case "SEARCH REQUEST BY VENDOR ID":
                    case "SEARCH REQUEST BY REQUEST NO":
                    case "SEARCH REQUEST BY REFERENCE":
                        {
                            string LookUpType = Regex.Replace(cmbLookUpType.Text, @"\s", "");

                            filter = new string[,]
                                {
                                    { LookUpType.Trim(), txtLookUp.Text.Trim() }
                                };

                            int[] hide = new int[] { 1, 
                                                               2, 
                                                               3, 
                                                               4, 
                                                               5, 
                                                               7, 
                                                               8, 
                                                               9, 
                                                               11, 
                                                               12, 
                                                               13, 
                                                               14, 
                                                               15};

                            frmLookUp f = new frmLookUp(_Utility.ToDataTable<TblPaymentRequestHdr>(_TblPaymentRequestHdr), LookUpType.Trim(), "Payment Requests Look Up", filter, hide);
                            f.ShowDialog();

                            if (f.Records == null)
                            {
                                return;
                            }

                            _Utility.Clear(PaymentRequestChargeableInfoPanel);
                            string Dept = string.Empty;
                            string DeptHead = string.Empty;
                            foreach (TblChartOfAccountsDepartment item in _RefDepartment)
                            {
                                if (item.DeptCode == f.Records[3].ToString())
                                {
                                    Dept = item.DeptDesc;
                                    DeptHead = item.DeptHead;
                                }
                            }

                            string StatDesc = GetRequestStatDesc(f.Records[4].ToString());
                            LookUpState();
                            txtRequestNo.Text = f.Records[0].ToString();
                            dtRPDate.Value = Convert.ToDateTime(f.Records[1].ToString());
                            txtRequesterName.Text = f.Records[2].ToString();
                            _DeptCode = f.Records[3].ToString();
                            //txtDept.Text = Dept;
                            //txtDeptHead.Text = DeptHead;
                            txtStatus.Text = StatDesc;
                            StatusCode = f.Records[4].ToString();
                            txtCheckName.Text = f.Records[5].ToString();
                            txtVendorID.Text = f.Records[6].ToString();
                            cmbRequestType.SelectedValue = Convert.ToInt32(f.Records[7].ToString());
                            txtAmountDue.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(f.Records[8].ToString()));
                            dtpDueDate.Value = Convert.ToDateTime(f.Records[9].ToString());
                            txtRef.Text = f.Records[10].ToString();
                            txtPurpose.Text = f.Records[12].ToString();

                            _PaymentRequestPresenter.GetVendorATCByVendorID();
                            _PaymentRequestPresenter.LookUpPaymentRequestDtl();
                            _PaymentRequestPresenter.GetInvoiceNo();
                            _PaymentRequestPresenter.GetPaymentNo();
                            RefreshDgvChkBox(dgv_PRChargeinfo);
                            CheckStateDgv(dgv_PRChargeinfo);
                        }
                        break;
                    case "DEPARTMENT":
                        {
                            filter = new string[,]
                                {
                                    { "DeptDesc", txtChargeDept.Text.Trim() }
                                };

                            int[] hide = new int[] { 0, 2, 4 };

                            frmLookUp f = new frmLookUp(_Utility.ToDataTable<qryDeptSegment>(_LookUpDeptSegment),
                                "DeptDesc", "Look Up Department Segments", filter, hide);
                            f.ShowDialog();

                            if (f.Records == null)
                            {
                                return;
                            }

                            txtChargeDept.Text = f.Records[1].ToString();
                            txtDivTer.Text = f.Records[3].ToString() + "-" + f.Records[5].ToString();
                            ChargeAbleDeptCode = f.Records[0].ToString();
                            ChargeAbleDivCode = f.Records[2].ToString();
                            ChargeAbleTerCode = f.Records[4].ToString();
                        }
                        break;
                    case "VENDOR NAME":
                        {
                            filter = new string[,]
                                {
                                    { "VendorID", txtVendorID.Text.Trim() }
                                };

                            frmLookUp f = new frmLookUp(_Utility.ToDataTable<qryVendorLookUp>(_LookUpVendor), "VendorID", "Look Up Vendor", filter);
                            f.ShowDialog();

                            if (f.Records == null)
                            {
                                return;
                            }
                            txtVendorID.Text = f.Records[0].ToString();
                            txtCheckName.Enabled = true;
                            txtCheckName.BackColor = SystemColors.ControlLightLight;
                            txtCheckName.Text = f.Records[1].ToString();

                            _PaymentRequestPresenter.GetVendorATCByVendorID();
                            if (!BGworker.IsBusy && !string.IsNullOrEmpty(txtRef.Text))
                            {
                                objTask = "PR_REFERENCE";
                                BGworker.RunWorkerAsync();
                            }
                        }
                        break;
                    case "FOR AUTH UPLOADED REQUEST LIST":
                        {
                            DataTable dt;
                            //dt = _Utility.ToDataTable<qryUploadedRequestList>(this._qryUploadedRequestList);
                            dgv_RequestPosting.DataSource = _Utility.ToDataTable<qryUploadedRequestList>(this._qryUploadedRequestList); //dt.DefaultView;
                            Cursor.Current = Cursors.Default;
                            objTask = null;
                        }
                        break;
                    case "FOR AUTH ENCODED REQUEST LIST":
                        {
                            DataTable dt;
                            dt = _Utility.ToDataTable<qryPaymentRequestList>(this._qryPaymentRequestList);
                            dgv_RequestPosting.DataSource = dt.DefaultView;
                            Cursor.Current = Cursors.Default;
                            objTask = null;
                        }
                        break;
                    //case "READ UPLOADED REQUEST LIST":
                    //    {

                    //        RequestList_dgv_RequestList.DataSource = _Utility.ToDataTable<qryBatchPaymentRequestList>(_qryBatchPaymentRequestList.ToList());
                    //        //ShowSelectAllRequest();
                    //        //CheckStateofDgv_RequestPosting(); 
                    //        Cursor.Current = Cursors.Default;
                    //        objLookUp = null; ;
                    //        _Loading.LoadingUpdate(100, "Fetching Finish");
                    //    }

                    //    break;
                    case "READ REQUEST LIST":
                        {
                            dgv_RequestList.DataSource = _Utility.ToDataTable<qryEncodedRequestList>(_qryEncodedRequestList.ToList());
                            //ShowSelectAllRequest();
                            //CheckStateofDgv_RequestPosting(); 
                            Cursor.Current = Cursors.Default;
                            objTask = null; ;
                            _Loading.LoadingUpdate(100, "Fetching Finish");
                        }
                        break;
                    case "PR_REFERENCE":
                        {
                            //pnl_LoadingBody.Visible = false;
                            //LoadingProgress.IsRunning = false;
                            Image Correct = new Bitmap(@"\\192.168.5.25\sis$\SPASv1\Images Repository\Correct.png");
                            Image Duplicated = new Bitmap(@"\\192.168.5.25\sis$\SPASv1\Images Repository\Warning.png");

                            switch (_IsDuplicate_Reference)
                            {
                                case true:
                                    txtRef.Icon = Duplicated;
                                    break;
                                case false:
                                    txtRef.Icon = Correct;
                                    break;
                            }
                        }
                        Cursor.Current = Cursors.Arrow;
                        break;
                }
            }
            //objLookUp = null;

        }

        public void Show_RequestListByBatchName()
        {
            //Control[,] _Ctrls;

            //DataGridView dgv = new DataGridView();
            ////dgv.DataSource = _Utility.ToDataTable<qryInvoiceList>(_qryInvoiceList.ToList());

            //dgv.DataSource = _Utility.ToDataTable<qryPopupRequestList>(_qryPopupRequestList.ToList()); ;
            //dgv.Dock = DockStyle.Fill;
            //dgv.AutoGenerateColumns = true;
            //dgv.RowHeadersVisible = false;
            //dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            //dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            //dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //dgv.AllowUserToResizeColumns = true;
            //dgv.AllowUserToAddRows = false;
            //dgv.AllowUserToDeleteRows = false;
            //dgv.AllowUserToResizeRows = false;
            //dgv.ReadOnly = true;
            //dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;
            //dgv.BorderStyle = BorderStyle.None;
            //dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;
            //dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            //dgv.MultiSelect = false;
            //dgv.ScrollBars = ScrollBars.Both;

            //dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 224, 192);
            //dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(55, 55, 55);
            //dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            //dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 119, 53);
            //dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            //dgv.DefaultCellStyle.BackColor = SystemColors.Window;
            //dgv.DefaultCellStyle.Font = new Font("Century Gothic", 9, FontStyle.Regular);
            //dgv.DefaultCellStyle.ForeColor = Color.FromArgb(55, 55, 55);
            //dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 192, 128);
            //dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(55, 55, 55);
            //dgv.GridColor = SystemColors.ControlDark;
            //dgv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            //dgv.BackgroundColor = Color.White;
            //Panel pnlBottom = new Panel();
            //Label lblTotalRecord = new Label();
            //Label lblTotalAmount = new Label();

            //pnlBottom.Dock = DockStyle.Bottom;
            //pnlBottom.Height = 100;

            //lblTotalRecord.Font = new Font("Century Gothic", 11, FontStyle.Regular);
            //lblTotalRecord.Dock = DockStyle.Left;
            //lblTotalAmount.Font = new Font("Century Gothic", 11, FontStyle.Regular);

            //lblTotalAmount.Location = new Point(500, 0);

            //lblTotalRecord.AutoSize = true;
            //lblTotalAmount.AutoSize = true;
            //lblTotalRecord.Text = "Total Record: " + _qryPopupRequestList.Count;
            //lblTotalAmount.Text = "Total Amount: " + _qryPopupRequestList.Sum(Amount => Convert.ToDecimal(Amount.AmountDue)).ToString("#,##0.00");
            //pnlBottom.Controls.Add(lblTotalRecord);
            //pnlBottom.Controls.Add(lblTotalAmount);
            //_Ctrls = new Control[,] { { dgv, pnlBottom } };

            //frmShowDialogBox _ShowDialogBox = new frmShowDialogBox("Request List", ref _Ctrls, false);
            //_ShowDialogBox.ShowDialog();
            string[,] filter;

            filter = new string[,]
                                {
                                    //{ "RequestNo", txtVendorID.Text.Trim() }
                                };

            frmLookUp f = new frmLookUp(_Utility.ToDataTable<qryPopupRequestList>(_qryPopupRequestList), "RequestNo", "List of Requests", filter);
            f.ShowDialog();

            if (f.Records == null)
            {
                return;
            }
            _ViewSelectedRequestNo = f.Records[0].ToString();
            ShowPRInfo();
        }

        public double ComputePercentage(int Index, int TotalRows)
        {
            double Percentage = (double)Index / TotalRows;
            Percentage = Percentage * 100;

            return Percentage;
        }

        private void BGworker_Uploading_DoWork(object sender, DoWorkEventArgs e)
        {
            //if (BGworker_Uploading.IsBusy)
            //{
            //    return;
            //}
            try
            {
                switch (objUpload.ToString())
                {
                    case "UPLOAD REQUEST DTL":

                        PR_Dtl_Uploading();

                        break;

                    case "PR BATCH UPLOAD SELECT FILE":

                        _PaymentRequestPresenter.Check_UniqueFileName();
                        if (_CanUpload)
                        {
                            PR_Batch_Uploading();
                        }

                        break;

                    case "PR BATCH UPLOAD CREATE":
                        _PaymentRequestPresenter.PR_CanBatchUpload();
                        if (CanCreate)
                        {
                            _PaymentRequestPresenter.PR_CreateBatch();
                        }
                        break;
                }
            }
            catch (Exception ex)
            {
                _MsgBox.NotifyInterface("Error", "Uploading Failed - " + ex.Message, frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            }
        }

        private void BGworker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            //switch (objLookUp.ToString().ToUpper())
            //{
            //    default:
            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
            //break;
            //}
            //lbl_Loading.Text = Convert.ToString(e.ProgressPercentage);
            //lblBatchUploadStat.Text = Convert.ToString(e.UserState + " " + e.ProgressPercentage + "%");
        }

        private void BGworker_Uploading_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (!BGworker_Uploading.CancellationPending || !_IsCancelled)
            {
                switch (objUpload.ToString())
                {
                    case "PR BATCH UPLOAD CREATE":
                        {
                            string destFile = System.IO.Path.Combine(PRBatch_ServerPath, Path.GetFileName(txtBatchUploadFile.Text));
                            _Utility.Upload_AttachmentToServer(destFile, txtBatchUploadFile.Text);
                            switch (_CanCreate)
                            {
                                case true:
                                    dgvBatchUpload.DataSource = null;
                                    lblBUTotalRows.Text = "";
                                    lblBUTotalAmount.Text = "";
                                    txtBatchUploadFile.ReadOnly = false;
                                    txtBatchUploadFile.Enabled = true;
                                    txtBatchUploadFile.Text = "";
                                    objUpload = string.Empty;

                                    if (_qryExcelFileContent_PRBatchUpload != null)
                                    {
                                        _qryExcelFileContent_PRBatchUpload = null;
                                    }

                                    GetAttachedFileInfo();
                                    PRBatch_lblFileSize.Text = _AttachedFileSize;

                                    _MsgBox.NotifyInterface("Success", "Request Batch Upload Complete!",
                                    frmMessageBox.NotifyInterfaceType.Information,
                                    frmMessageBox.NotifyInterfaceButton.OK);
                                    //MetroMessageBox.Show(this, " Successfully", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    break;
                            }
                        }
                        break;

                    case "PR BATCH UPLOAD SELECT FILE":
                        if (_CanUpload)
                        {
                            dgvBatchUpload.DataSource = _Utility.ToDataTable<qryPRBatchUpload>(_qryExcelFileContent_PRBatchUpload);
                            ComputeAmountInPostingInvoice(lblBUTotalAmount, dgvBatchUpload);
                            txtBatchUploadFile.Enabled = false;
                            GetAttachedFileInfo();
                            PRBatch_lblFileSize.Text = _AttachedFileSize;
                        }
                        else
                        {
                            txtBatchUploadFile.Text = string.Empty;
                        }
                        break;

                    case "UPLOAD REQUEST DTL":

                        if (_qryExcelFileContent_PRDetails == null)
                        {
                            return;
                        }
                        if (_qryExcelFileContent_PRDetails.Count <= 0)
                        {
                            return;
                        }
                        for (int i = 0; i < _qryExcelFileContent_PRDetails.Count; i++)
                        {
                            double Percentage = ComputePercentage(i, _TotalRows);
                            //BGUpload.ReportProgress(Convert.ToInt32(Percentage));

                            //_UserDeptCode = _qryExcelFileContent[i].DepartmentCode;
                            dgv_PRChargeinfo.Rows.Add(0, "Dtl_No", "Request_No", _qryExcelFileContent_PRDetails[i].DepartmentCode,
                                                                                _qryExcelFileContent_PRDetails[i].Department,
                                                                      _qryExcelFileContent_PRDetails[i].DivTer,
                                                                      _qryExcelFileContent_PRDetails[i].PercentCharge,
                                                                      _qryExcelFileContent_PRDetails[i].ChargeAmount,
                                                                      _qryExcelFileContent_PRDetails[i].Reason);
                        }

                        _MsgBox.NotifyInterface("Success", "File Upload Complete!",
                        frmMessageBox.NotifyInterfaceType.Information,
                        frmMessageBox.NotifyInterfaceButton.OK);

                        break;
                }
            }
            Cursor.Current = Cursors.Arrow;
            _Loading.LoadingUpdate(100, "Finish");
            //pnl_LoadingBody.Visible = false;
            //LoadingProgress.IsRunning = false;
            //pnlBatchUploadLoading.Visible = false;
            //BUploadingProgress.IsRunning = false;
        }

        private void PR_Batch_Uploading()
        {
            bool IsCheckingFinished = false;
            //lbl_Status.Invoke(new Action(() => lbl_Status.Text = "Reading File Content"));

            _PaymentRequestPresenter.readBatchUploadExcel();

            foreach (DataRow row in dt.Rows)
            {
                _TotalRows = dt.Rows.Count;

                _qryExcelFileContent_PRBatchUpload = (from DataRow dr in dt.Rows
                                                      select new qryPRBatchUpload()
                                                      {
                                                          RequesterName = _Utility.Replace_SpecialChar(GlobalVar.TblEmployee.FirstName + " "
                                               + GlobalVar.TblEmployee.MiddleName.Substring(0, 1) + ". "
                                               + GlobalVar.TblEmployee.LastName),
                                                          DeptCode = GlobalVar.TblEmployee.DeptCode,
                                                          VendorID = dr[8].ToString(),
                                                          CheckName = _Utility.Replace_SpecialChar(dr[9].ToString()),
                                                          CompanyName = _Utility.Replace_SpecialChar(dr[2].ToString()),
                                                          ClassID = dr[1].ToString(),
                                                          AmountDue = Convert.ToDecimal(dr[3].ToString()),
                                                          DueDate = Convert.ToDateTime(dr[0].ToString()),
                                                          ReferenceNo = dr[4].ToString(),
                                                          Reason = dr[5].ToString(),
                                                          DtlDeptCode = dr[7].ToString(),
                                                          VendorATC = dr[10].ToString(),
                                                          Purpose = dr[6].ToString()
                                                      }).ToList();
                break;
            }

            if (_qryExcelFileContent_PRBatchUpload == null)
            {
                return;
            }

            _PaymentRequestPresenter.CanUpload_BatchUpload();

            //while (!IsCheckingFinished)
            //{
            //    lbl_Status.Invoke(new Action(() => lbl_Status.Text = "Checking Content"));


            //    IsCheckingFinished = true;
            //}
        }

        private string GetDivTer(string DeptCode, bool DivTerOrDeptDesc, ref string DepartmentDesc)
        {
            string Data = "";

            switch (DivTerOrDeptDesc)
            {
                case true:
                    _SearchString = DeptCode;
                    _PaymentRequestPresenter.GetDeptDescByDeptCode();
                    Data = _Search_Dtl_DeptDesc;
                    DepartmentDesc = Data;
                    break;

                case false:
                    _SearchString = DepartmentDesc;
                    _PaymentRequestPresenter.LookUpDeptSegment();
                    foreach (qryDeptSegment item in _LookUpDeptSegment)
                    {
                        if (item.DeptCode == DeptCode)
                        {
                            Data = item.DivDesc + "-" + item.TerDesc;
                            break;
                        }
                    }
                    break;
            }

            return Data;
        }

        private void PR_Dtl_Uploading()
        {
            bool IsCheckingFinished = false;
            txtUploadChargeInfo.Invoke(new Action(() => _Destfile = txtUploadChargeInfo.Text));

            _PaymentRequestPresenter.readDtlUpload_ExcelFileContents();

            foreach (DataRow row in dt.Rows)
            {
                _TotalRows = dt.Rows.Count;
                string DepartmentDesc = string.Empty;
                _qryExcelFileContent_PRDetails = (from DataRow dr in dt.Rows
                                                  select new qryRequestUpload()
                                                  {
                                                      DepartmentCode = dr[0].ToString(),
                                                      Department = GetDivTer(dr[0].ToString(), true, ref DepartmentDesc),
                                                      DivTer = GetDivTer(dr[0].ToString(), false, ref DepartmentDesc),
                                                      PercentCharge = Convert.ToDecimal(dr[1].ToString()),
                                                      ChargeAmount = Convert.ToDecimal(dr[2].ToString()),
                                                      Reason = dr[3].ToString()
                                                  }).ToList();
                break;
            }

            if (_qryExcelFileContent_PRDetails == null)
            {
                return;
            }

            while (!IsCheckingFinished)
            {
                for (int i = 0; i < _qryExcelFileContent_PRDetails.Count; i++)
                {
                    _qryRequestUpload = _qryExcelFileContent_PRDetails[i];
                    _PaymentRequestPresenter.CanUpload();
                    if (!_CanInsertToGrid)
                    {
                        break;
                    }
                }
                IsCheckingFinished = true;
            }
        }


        #endregion

        #region ToolStrip

        private void tsMakeInvoice_Click(object sender, EventArgs e)
        {
            //this.swipe(false);

            //pnlSlider _f = new pnlSlider(this._owner);

            //_f = new pnlInvoice(this._owner);
            //_f.swipe(true);

        }

        #endregion

        //private void txtCharge_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyData == Keys.Enter && !string.IsNullOrEmpty(txtChargeAmount.Text))
        //    {
        //        double Percentage = (double.Parse(txtCharge.Text) * double.Parse(txtAmountDue.Text) / 100);
        //        txtChargeAmount.Text = Percentage.ToString("0#,0.0000");

        //        if (Convert.ToDecimal(txtCharge.Text) > 100)
        //        {
        //            MetroMessageBox.Show(this, "", "Charge Percentage should not be greater than 100.", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        //            txtCharge.Text = "100";
        //        }

        //        //txtChargeAmount.Text = string.Format("{0:#,0.00##}", Math.Round(Convert.ToDecimal(txtAmount.Text) * Convert.ToDecimal(this._Rate / 100))); 

        //        txtCharge.Text = (Convert.ToDecimal(txtCharge.Text) / 100).ToString("0.0000");
        //        //txtReason.Select();
        //    }
        //} 

        public string DeptCode
        {
            get
            {
                return _DeptCode;
            }
            set
            {
                _DeptCode = value;
                txtDept.Text = value;
            }
        }

        public string InvoiceNo
        {
            set { txtInvoiceNo.Text = value; }
        }

        public string SelectedRequestNo
        {
            get { return _SelectedRequestNo; }
        }

        private void TabControl_Body_Selected(object sender, TabControlEventArgs e)
        {
            switch (e.TabPage.Name)
            {
                case "tab_Authorize":
                    //btn_AuthorizeRefresh_Click(sender, e);
                    break;

                case "tab_RequestList":
                    //_PaymentRequestPresenter.readPRListEncodedByUser();
                    break;
            }
        }


        private void RefreshDgvChkBox(DataGridView dgv)
        {
            //var x = dgv_InvoiceDetails.GetCellDisplayRectangle(0, 0, true);

            foreach (Control _ctrl in dgv.Controls)
            {
                if (_ctrl is MaterialSkin.Controls.MaterialCheckBox)
                {
                    dgv.Invoke(new Action(() => dgv.Controls.Remove(_ctrl)));
                    break;
                }
            }

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (row.Visible)
                {
                    _SelectAllCharge = new MaterialSkin.Controls.MaterialCheckBox();
                    _SelectAllCharge.Name = dgv.Name;
                    _SelectAllCharge.Size = new Size(dgv.FirstDisplayedCell.ContentBounds.Width + 2, dgv.FirstDisplayedCell.ContentBounds.Height);
                    _SelectAllCharge.Location = new Point(dgv.FirstDisplayedCell.ContentBounds.X, dgv.FirstDisplayedCell.ContentBounds.Y);
                    //_SelectAllCharge.Location = new Point(headerCellLocation.X + 8, headerCellLocation.Y + 2);
                    _SelectAllCharge.MouseClick += new MouseEventHandler(_ChargesInfoSelectAll_CheckedChanged);
                    dgv.Invoke(new Action(() => dgv.Controls.Add(_SelectAllCharge)));
                    //dgv.Invoke(new Action(() => dgv.Controls.Add(_SelectAllCharge)));

                    break;
                }
            }
        }

        private void _ChargesInfoSelectAll_CheckedChanged(object sender, MouseEventArgs e)
        {
            MaterialCheckBox _sender = (MaterialCheckBox)sender;
            //DataGridView _dgv = (DataGridView)sender;

            switch (_sender.Name)
            {
                case "dgv_PRChargeinfo":
                    _Utility.CheckDgv(_SelectAllCharge, dgv_PRChargeinfo);
                    CheckStateDgv(dgv_PRChargeinfo);
                    break;

                case "dgv_RequestPosting":
                    _Utility.CheckDgv(_SelectAllCharge, dgv_RequestPosting);
                    CheckStateDgv(dgv_RequestPosting);
                    break;
            }
        }

        public void CheckStateDgv(DataGridView dgv)
        {
            if (dgv.Rows.Count > 0)
            {
                _AllSelectedRequest = true;
                _SelectedPRDtl = 0;
                _SelectedPRPosting = 0;

                foreach (DataGridViewRow _row in dgv.Rows)
                {
                    if (Convert.ToBoolean(_row.Cells[0].Value) == true)
                    {
                        switch (dgv.Name)
                        {
                            case "dgv_PRChargeinfo":
                                _SelectedPRDtl += 1;
                                break;

                            case "dgv_RequestPosting":
                                _SelectedPRPosting += 1;
                                break;
                        }
                    }
                    else
                    {
                        //switch (dgv.Name)
                        //{
                        //    case "dgv_PRChargeinfo":
                        //        _SelectedPRDtl = 0;
                        //        break;

                        //    case "dgv_RequestPosting":
                        //        _SelectedPRPosting = 0;
                        //        break;
                        //} 
                        _AllSelectedRequest = false;
                        //break;
                    }
                }

                _SelectAllCharge.Checked = _AllSelectedRequest;
            }
        }

        public DateTime DueDate
        {
            get { return dtpDueDate.Value.Date; }
        }

        private void txtVendorID_TextChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtVendorID.Text))
            {
                txtCheckName.Text = "";
            }
        }

        private void dtpDueDate_ValueChanged(object sender, EventArgs e)
        {
            //if (dtpDueDate.Value.Date < DateTime.Now.Date)
            //{
            //    MetroMessageBox.Show(this, "", "Due Date should be greater than date today.",
            //    MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    //dtpDueDate.Value = DateTime.Now;
            //}
        }

        private void dtpDueDate_Leave(object sender, EventArgs e)
        {
            if (dtpDueDate.Value.Date < DateTime.Now.Date)
            {
                _MsgBox.NotifyInterface("Date Error", "Due Date should be greater than date today.",
                frmMessageBox.NotifyInterfaceType.Error,
                frmMessageBox.NotifyInterfaceButton.OK);

                //MetroMessageBox.Show(this, "", "",
                //MessageBoxButtons.OK, MessageBoxIcon.Error);
                //dtpDueDate.Value = DateTime.Now;
            }
        }

        public string PaymentNo
        {
            set { txtPaymentNumber.Text = value; }
        }

        private void txtRef_Enter(object sender, EventArgs e)
        {
            _Utility.LookUpEnter(ref sender, ref objTask);
        }

        private void txtRef_Leave(object sender, EventArgs e)
        {
            objTask = null;
            _Utility.LookUpLeave(ref sender);
        }

        private void txtRef_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtRef.Text) && !string.IsNullOrEmpty(txtRef.Text) && !BGworker.IsBusy && objTask == "PR_Reference" && !string.IsNullOrEmpty(txtVendorID.Text))
            {
                Cursor.Current = Cursors.WaitCursor;
                BGworker.RunWorkerAsync();
            }
            else
            {
                txtRef.Icon = null;
            }
        }

        public bool IsDuplicated_Reference
        {
            get
            {
                return _IsDuplicate_Reference;
            }
            set
            {
                _IsDuplicate_Reference = value;
            }
        }

        public string Reference
        {
            get { return txtRef.Text.TrimStart().TrimEnd(); }
        }

        public void OpenDialogProperties()
        {
            this.openFileDialog1.Filter =
           "Images (*.DOC;*.PDF;*.xls)|*.xlsx;*.JPG;*.GIF|" +
           "All files (*.*)|*.*";

            //  Allow the user to select multiple images.
            this.openFileDialog1.Multiselect = true;
            //                   ^  ^  ^  ^  ^  ^  ^

            this.openFileDialog1.Title = "Browse Documents to Upload";
        }

        public void Update_UploadDocs()
        {
            _Utility.Update_UploadDocs(ref PR_dgvAttachment, txtRequestNo.Text, PR_ServerPath);
        }

        public void Create_UploadDocs()
        {
            _Utility.Create_UploadDocs(ref PR_dgvAttachment, txtRequestNo.Text, PR_ServerPath);
        }

        public IList<qryEncodedRequestList> qryEncodedRequestList
        {
            set
            {
                _qryEncodedRequestList = new List<qryEncodedRequestList>();
                _qryEncodedRequestList = value.ToList();
            }
        }

        public bool CanUpdate
        {
            get
            {
                return _CanUpdate;
            }
            set
            {
                _CanUpdate = value;
            }
        }

        private void RequestList_btnRefresh_Click(object sender, EventArgs e)
        {
            //_PaymentRequestPresenter.readPRListEncodedByUser();
            //dgv_RequestList.DataSource = null;
            _Utility.Clear(tab_Request);
            RequestList_dtpStartDate.Value = new DateTime(DateTime.Now.AddYears(-2).Year, DateTime.Now.Month, 1);
            RequestList_dtpEndDate.Value = DateTime.Now;
        }

        public IList<RefPaymentRequestPurpose> RefPaymentRequestPurpose
        {
            set
            {
                _RefPaymentRequestPurpose = new List<RefPaymentRequestPurpose>();
                _RefPaymentRequestPurpose = value.ToList();

                //txtPurpose.DataSource = value.Select(a => a.PurposeDesc).ToList();
            }
        }

        private void RequestList_txtSearchRequest_TextChanged(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(RequestList_txtSearchRequest.Text))
            //{

            //DV.RowFilter = string.Format("Reference LIKE '%{0}%'", RequestList_txtSearchRequest.Text);
            //RequestList_dgv_RequestList.DataSource = DV; 
            //}
            //else
            //{
            //    RequestList_dgv_RequestList.DataSource = _Utility.ToDataTable<qryEncodedRequestList>(_qryEncodedRequestList.ToList());
            //}
        }

        private void PR_btnUploadDocs_Click(object sender, EventArgs e)
        {
            _Utility.CopyToGridDocs(ref openFileDialog1, ref PR_dgvAttachment);
            PR_lblFileSize.Text = _Utility.GetFileSizeUploadedDocs(PR_dgvAttachment.Rows.Cast<DataGridViewRow>().Where(a => a.Cells[0] != null || a.Visible).Select(x => x.Cells[0].Value.ToString()).ToList());
            _AttachedFileSize = PR_lblFileSize.Text;
        }

        private void PR_dgvAttachment_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                try
                {
                    if (e.RowIndex >= 0)
                    {
                        PR_dgvAttachment.CurrentCell = PR_dgvAttachment.Rows[e.RowIndex].Cells[e.ColumnIndex];

                        PR_dgvAttachment.Rows[e.RowIndex].Selected = true;
                        PR_dgvAttachment.Focus();

                        _RowIndex_Attachment = e.RowIndex;
                    }
                }
                catch (Exception)
                {

                }
            }
        }

        private void LookUpDocs()
        {
            //string[] AllFiles = Directory.GetFiles(PR_ServerPath,txtRequestNo.Text);

            //IEnumerable<string> dirs = Directory.EnumerateDirectories(PR_ServerPath, "*", SearchOption.AllDirectories).Where(x => x.Contains(txtRequestNo.Text));

            //string[] fileEntries = Directory.GetFiles(PR_ServerPath);
            //foreach (string fileName in fileEntries) 
            //{
            //    if (fileName.Contains(txtRequestNo.Text.Replace(@"-", string.Empty)))
            //    {
            //        PR_dgvAttachment.Rows.Add(fileName, Path.GetFileName(fileName));
            //    }
            //}
            _Utility.LookUpDocs(ref PR_dgvAttachment, txtRequestNo.Text, PR_ServerPath);
        }

        private void ContMenuView_Opening(object sender, CancelEventArgs e)
        {
            switch (ContMenuView.SourceControl.Name)
            {
                case "dgv_RequestPosting":
                    if (dgv_RequestPosting.SelectedRows.Count <= 0)
                    {
                        e.Cancel = true;
                    }
                    else
                    {
                        PR_MSViewDetails.Visible = true;
                        PR_MSViewAttachment.Visible = false;
                        PR_MSRemove.Visible = false;
                        PR_ViewRequestHistory.Visible = false;
                    }

                    break;

                case "dgv_RequestList":
                    if (dgv_RequestList.SelectedRows.Count <= 0)
                    {
                        e.Cancel = true;
                    }
                    else
                    {
                        PR_MSViewDetails.Visible = false;
                        PR_MSViewAttachment.Visible = false;
                        PR_MSRemove.Visible = false;
                        PR_ViewRequestHistory.Visible = true;
                    }

                    break;

                case "PR_dgvAttachment":
                    if (PR_dgvAttachment.SelectedRows.Count <= 0)
                    {
                        e.Cancel = true;
                    }
                    else
                    {
                        PR_MSViewDetails.Visible = false;
                        PR_MSViewAttachment.Visible = true;
                        PR_MSRemove.Visible = true;
                        PR_ViewRequestHistory.Visible = false;
                    }
                    break;
            }
        }

        private void PR_MSViewAttachment_Click(object sender, EventArgs e)
        {
            _Utility.ViewAttachment(ref PR_dgvAttachment, _RowIndex_Attachment, PR_Path);
        }

        private void PR_MSRemove_Click(object sender, EventArgs e)
        {
            _Utility.RemoveAttachment(ref PR_dgvAttachment, _RowIndex_Attachment);
            PR_lblFileSize.Text = _Utility.GetFileSizeUploadedDocs(PR_dgvAttachment.Rows.Cast<DataGridViewRow>().Where(a => a.Cells[0] != null && a.Visible).Select(x => x.Cells[0].Value.ToString()).ToList());
            _AttachedFileSize = PR_lblFileSize.Text;
        }

        private void RequestList_dgv_RequestList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {

            int[] HiddenFields = new int[] {8, 9 };

            _Utility.FormatDataGridView(ref dgv_RequestList, false, true, true, HiddenFields);
            dgv_RequestList.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgv_RequestList.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.dgv_RequestList.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.dgv_RequestList.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            this.dgv_RequestList.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.dgv_RequestList.Columns[4].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.dgv_RequestList.Columns[5].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.dgv_RequestList.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            //this.dgv_RequestList.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //this.dgv_RequestList.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
            //dgv_RequestList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            //dgv_RequestList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        public DataTable Dt
        {
            get
            {
                return dt;
            }
            set { dt = value; }
        }

        public string SourceFile
        {
            get
            {
                return _Destfile;
            }
        }

        private void btn_DeleteCharge_Click(object sender, EventArgs e)
        {
            if (_SelectedPRDtl > 0)
            {
                if (_MsgBox.NotifyInterface("DELETE", "Are you sure to DELETE this Charge?",
                    frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    string Delete = "Chargeable Detail?" + txtRequestNo.Text;
                    _frmDeleteBox = new frmDeleteBox();
                    //if (_frmDeleteBox.ShowConfirmDialog(ref Delete, frmDeleteBox.InputDialogType.Delete) == DialogResult.Yes)
                    //{
                    for (int i = 0; i < dgv_PRChargeinfo.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["CB"].Value) == true).Count(); i++)
                    {
                        //foreach (DataGridViewRow row in dgv_PRChargeinfo.Rows)
                        //{
                        DataGridViewRow rw = dgv_PRChargeinfo.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["CB"].Value) == true).FirstOrDefault();
                        if (_isEdit)
                        {
                            //_DtlDeletedList.Add(rw.Cells[1].Value.ToString());
                            rw.Cells[2].Value = "Deleted";
                            rw.Visible = false;
                        }
                        if (_isNew)
                        {
                            dgv_PRChargeinfo.Rows.RemoveAt(rw.Index);
                        }
                        //}
                    }

                    RefreshDgvChkBox(dgv_PRChargeinfo);
                    CheckStateDgv(dgv_PRChargeinfo);
                    if (_isEdit)
                    {
                        Label _label = new Label();
                        ComputeDebitCredit(dgv_PRChargeinfo, lblTotalCharge, lblChargeAmount, lblChargeTotalRowCount, _label);
                        DisableAmountDue();
                    }
                    _MsgBox.NotifyInterface("Success", "Info Deleted!",
                    frmMessageBox.NotifyInterfaceType.Information,
                    frmMessageBox.NotifyInterfaceButton.OK);
                    //}
                }

                //frmDeleteDialog _frmDeleteDialog = new frmDeleteDialog(ref Delete,"DELETE");
                //_frmDeleteDialog.ShowDialog();

                //if (_frmDeleteDialog.Result != false)
                //{

                //}
                //else
                //{
                //    _MsgBox.NotifyInterface("Cancelled", "Delete Cancelled",
                //    frmMessageBox.NotifyInterfaceType.Information,
                //    frmMessageBox.NotifyInterfaceButton.OK);
                //}
            }
        }

        private void dgv_RequestPosting_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            switch (PRAuthorize_cmbTransactionType.Text.ToUpper())
            {
                case "ENCODED REQUEST":
                    ShowPRInfo();
                    break;

                default:
                    if (string.IsNullOrEmpty(_SelectedPRBatchFileName))
                    {
                        return;
                    }

                    if (BGworker.IsBusy)
                    {
                        return;
                    }

                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    objTask = "GET LIST REQUEST BY BATCH NAME";
                    Cursor.Current = Cursors.WaitCursor;
                    //dgv_RequestPosting.DataSource = null;
                    BGworker.RunWorkerAsync();
                    break;
            }
        }

        private void RequestList_dgv_RequestList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            ShowPRInfo();
        }

        public void ShowPRInfo()
        {
            if (!string.IsNullOrEmpty(_ViewSelectedRequestNo))
            {
                string Dept = string.Empty;
                string DeptHead = string.Empty;

                _Utility.Clear(tab_Request);
                LookUpState();

                _SelectedRequestNo = _ViewSelectedRequestNo;
                TabControl_Body.SelectedIndex = 1;
                _PaymentRequestPresenter.readPaymentRequestHdrByRequestNo();
                _PaymentRequestPresenter.readpaymentRequestDtlByRequestNo();


                foreach (TblPaymentRequestHdr item in _TblPaymentRequestHdr)
                {
                    //foreach (RefDepartment Depts in _RefDepartment)
                    //{
                    //    if (Depts.DeptCode == item.DeptCode)
                    //    {
                    //        Dept = Depts.DeptDesc;
                    //        DeptHead = Depts.DeptHead;
                    //    }
                    //}
                    txtRequestNo.Text = item.RequestNo;
                    dtRPDate.Value = item.RequestDate;
                    txtRequesterName.Text = item.RequesterName;
                    //txtDept.Text = Dept;
                    //txtDeptHead.Text = DeptHead;
                    txtStatus.Text = GetRequestStatDesc(item.RequestStatus);
                    StatusCode = item.RequestStatus;
                    txtCheckName.Text = item.CheckName;
                    txtVendorID.Text = item.VendorID;
                    cmbRequestType.SelectedValue = item.RequestType;
                    txtAmountDue.Text = item.AmountDue.ToString();
                    dtpDueDate.Value = item.DueDate;
                    txtRef.Text = item.Reference;
                    txtPurpose.Text = item.Purpose;
                    cmbVendorATC.SelectedText = item.VendorATC;
                    //Vendor ATC
                    _PaymentRequestPresenter.GetVendorATCByVendorID();
                    if (string.IsNullOrEmpty(item.VendorATC))
                    {
                        cmbVendorATC.Text = "NA";
                    }
                    //
                }

                LookUpDocs();
                _ViewSelectedRequestNo = string.Empty;
            }
        }

        public bool CanDelete
        {
            get
            {
                return _CanDelete;
            }
            set
            {
                _CanDelete = value;
            }
        }

        public string PRStatus
        {
            get { return txtStatus.Text; }
        }

        private void txtBatchUploadFile_Click_1(object sender, EventArgs e)
        {
            _Utility.SelectExcelFile(ref txtBatchUploadFile);
            if (BGworker_Uploading.IsBusy == false && !string.IsNullOrEmpty(txtBatchUploadFile.Text) && File.Exists(txtBatchUploadFile.Text))
            {
                //_PaymentRequestPresenter.GenerateBatchNo();
                _Destfile = txtBatchUploadFile.Text;
                _RequesterName = GetReqName();
                Cursor.Current = Cursors.WaitCursor;
                //pnlBatchUploadLoading.Visible = true;
                //BUploadingProgress.IsRunning = true;
                objUpload = "PR BATCH UPLOAD SELECT FILE";
                _Loading = new frmLoading(this);
                _Loading.Show();
                BGworker_Uploading.RunWorkerAsync();
            }
        }

        private void txtUploadChargeInfo_Enter(object sender, EventArgs e)
        {
            _Utility.LookUpEnter(ref sender, ref objUpload);
        }

        private void txtUploadChargeInfo_Leave(object sender, EventArgs e)
        {
            _Utility.LookUpLeave(ref sender);
        }

        private void txtBatchUploadFile_Enter(object sender, EventArgs e)
        {
            _Utility.LookUpEnter(ref sender, ref objUpload);
        }

        private void txtBatchUploadFile_Leave(object sender, EventArgs e)
        {
            _Utility.LookUpLeave(ref sender);
        }

        public qryPRBatchUpload qryPRBatchUpload
        {
            get
            {
                return _qryPRBatchUpload;
            }
        }



        private void dgvBatchUpload_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {

            int[] HiddenFields = new int[] { 0, 1, 2 };

            _Utility.FormatDataGridView(ref dgvBatchUpload, false, true, true, HiddenFields);
            dgvBatchUpload.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvBatchUpload.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            dgvBatchUpload.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (dgvBatchUpload.Rows.Count > 0)
            {
                lblBUTotalRows.Text = dgvBatchUpload.RowCount.ToString();
            }
            else
            {
                PRBatch_lblFileSize.Text = "Attached File Size: 0 Mb";
            }
        }

        private void dgvBatchUpload_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (dgvBatchUpload.Rows.Count <= 0)
            {
                lblBUTotalRows.Text = dgvBatchUpload.RowCount.ToString();
            }
        }

        private void btnBU_Save_Click_1(object sender, EventArgs e)
        {
            if (dgvBatchUpload.Rows.Count <= 0)
            {
                return;
            }
            if (BGworker_Uploading.IsBusy)
            {
                return;
            }
            try
            {
                if (_MsgBox.NotifyInterface("Upload Batch with " + _AttachedFileCount + " ATTACHED FILES", "You have loaded " + _AttachedFileCount + " attachments on this batch. Are you sure to upload this batch requests?",
                   frmMessageBox.NotifyInterfaceType.Question,
                   frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    objUpload = "PR BATCH UPLOAD CREATE";
                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    //Cursor.Current = Cursors.WaitCursor;
                    //PBarBatchUpload.Visible = true;
                    //BUploadingProgress.IsRunning = true;
                    BGworker_Uploading.RunWorkerAsync();
                }
            }
            catch (Exception)
            {

                throw;

            }
        }

        public IList<qryPRBatchUpload> qryExcelFileContent_PRBatchUpload
        {
            get
            {
                return _qryExcelFileContent_PRBatchUpload;
            }
            set
            {
                _qryExcelFileContent_PRBatchUpload = value;
            }
        }

        public string BGUpload_Report_Message
        {
            set { BGworker_Uploading.ReportProgress(_BGW_BU_Percentage, value); }
        }

        public int BGUpload_Percentage
        {
            get
            {
                return _BGW_BU_Percentage;
            }
            set
            {
                _BGW_BU_Percentage = value;
            }
        }

        private void ComputeAmountInPostingInvoice(Label lbl, DataGridView Dgv)
        {
            Decimal _total = 0;
            //int left = 0;
            //int y = 0;
            //int width = 0;
            //int height = 0;

            foreach (DataGridViewRow _row in Dgv.Rows)
            {
                foreach (DataGridViewCell _cell in _row.Cells)
                {
                    if (_cell.Visible == true)
                    {
                        switch (_cell.OwningColumn.HeaderText)
                        {
                            case "Amount":

                                if (!string.IsNullOrEmpty(_cell.Value.ToString()))
                                {
                                    _total += Convert.ToDecimal(_cell.Value);
                                    //left = _cell.ContentBounds.X;
                                    //y = _cell.ContentBounds.Y;
                                    //width = _cell.ContentBounds.Width;
                                    //height = _cell.ContentBounds.Height;
                                }

                                break;

                            case "AmountDue":

                                if (!string.IsNullOrEmpty(_cell.Value.ToString()))
                                {
                                    _total += Convert.ToDecimal(_cell.Value);
                                    //left = _cell.ContentBounds.X;
                                    //y = _cell.ContentBounds.Y;
                                    //width = _cell.ContentBounds.Width;
                                    //height = _cell.ContentBounds.Height;
                                }

                                break;


                        }
                    }
                }
            }

            lbl.Text = _total.ToString("N");

            //lblTotalInvoice.Location = dgv_InvoicePosting.PointToScreen(dgv_InvoicePosting.GetCellDisplayRectangle(3,0,false).Location);
        }

        private void btnBU_Clear_Click(object sender, EventArgs e)
        {
            dgvBatchUpload.DataSource = null;
            lblBUTotalRows.Text = "";
            lblBUTotalAmount.Text = "";
            txtBatchUploadFile.ReadOnly = false;
            txtBatchUploadFile.Enabled = true;
            txtBatchUploadFile.Text = "";
            GetAttachedFileInfo();
            PRBatch_lblFileSize.Text = _AttachedFileSize;
        }

        public string SearchString
        {
            get { return _SearchString; }
        }

        public string Search_Dtl_DeptDesc
        {
            set { _Search_Dtl_DeptDesc = value; }
        }

        private void btnBU_DownloadTemplates_Click(object sender, EventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            FileNames = new string[] { "PAYMENT REQUEST LOADER -BATCH" };
            _PaymentRequestPresenter.UpdateLoder();
            _Utility.Download_Template_Loader(FileNames, LoaderTemplate_Path, PR_LoaderTemplate_Path, true);
        }

        private void MakeRequest_btnDownloadLoader_Click(object sender, EventArgs e)
        {
            //string[] FileNames = new string[] { "PAYMENT REQUEST LOADER- SINGLE" };
            FileNames = new string[] { "PAYMENT REQUEST LOADER- SINGLE" };
            _PaymentRequestPresenter.UpdateLoder();
            _Utility.Download_Template_Loader(FileNames, LoaderTemplate_Path, PR_LoaderTemplate_Path, true);
        }

        public void ReDirectToInvoice(bool IsPRBatchUpload)
        {
            if (GlobalVar.UserModuleAccessList.Contains("ALL") || GlobalVar.UserModuleAccessList.Contains("APV"))//_SelectedRequest_List.Count == 1 && GlobalVar.TblEmployee.DeptCode == "FINACC" && GlobalVar.RefCompany.CompanyCode != "TSPLP")
            {
                foreach (string item in _SelectedRequest_List)
                {
                    _SelectedRequestNo = item;
                    break;
                }
                if (_MsgBox.NotifyInterface("Proceed to APV", "Approved Succesfully! Do you want to Process it on APV?",
                      frmMessageBox.NotifyInterfaceType.Question,
                      frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _NewTab = new frmNewTab();
                    switch (IsPRBatchUpload)
                    {
                        case true:
                            _NewTab.ShowAPV(_SelectedRequestNo, "PR BATCH UPLOAD TO APV");
                            //_f = new pnlInvoice(this);
                            break;

                        case false:
                            _NewTab.ShowAPV(_SelectedRequestNo, "SINGLE PR TO APV");
                            break;
                    }
                    //_f.swipe(true);
                }
            }
            else
            {
                _MsgBox.NotifyInterface("Success", "Approved Complete",
                    frmMessageBox.NotifyInterfaceType.Information,
                    frmMessageBox.NotifyInterfaceButton.OK);
            }
            //SelectTransactionForAuthorization();
        }

        private void dgv_RequestPosting_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            _Utility.FormatDataGridView(ref dgv_RequestPosting, true, true, true);
            dgv_RequestPosting.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv_RequestPosting.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            dgv_RequestPosting.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _Utility.AddSelectAllToDgv(dgv_RequestPosting, "PRAuthorizationSelectAll");
        }

        public bool CanUpload
        {
            set { _CanUpload = value; }
        }

        public string LookUp_LoadingMessage
        {
            set { BGworker.ReportProgress(_LoadingValue, value); }
        }

        public int LookUp_LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        public string Upload_LoadingMessage
        {
            set { BGworker_Uploading.ReportProgress(_LoadingValue, value); }
        }

        public int Upload_LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }


        private void PRAuthorize_cmbTransactionType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //_Utility.AddSelectAllToDgv(dgv_RequestPosting, "PRAuthorizationSelectAll");
            dgv_RequestPosting.Controls.Remove(dgv_RequestPosting.Controls.Cast<Control>().
                Where(a => a is MaterialCheckBox && a.Name.ToUpper() == "PRAuthorizationSelectAll".ToUpper()).FirstOrDefault());
            switch (PRAuthorize_cmbTransactionType.Text.ToUpper())
            {
                case "ENCODED REQUEST": // pagclick ng search transaction type dito na yung auto search ng i-aapprove.
                    objTask = "FOR AUTH ENCODED REQUEST LIST";

                    break;
                default:
                    objTask = "FOR AUTH UPLOADED REQUEST LIST";
                    break;
            }
            _Loading = new frmLoading(this);
            _Loading.Show();
            Cursor.Current = Cursors.WaitCursor;
            dgv_RequestPosting.DataSource = null;
            BGworker.RunWorkerAsync();
            //SelectTransactionForAuthorization();
        }

        public IList<qryUploadedRequestList> qryUploadedRequestList
        {
            set
            {
                _qryUploadedRequestList = new List<qryUploadedRequestList>();
                _qryUploadedRequestList = value.ToList();
            }
        }

        private void txtRequestNo_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtVendorID_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.F2)
            {
                VendorLookUp();
            }
        }

        private void VendorLookUp()
        {
            _SearchString = txtVendorID.Text;
            //btn_MakeInvoiceLookUp_Click(sender, e); 
            if (!_Utility.Check_ThreeMaxChar_Search(_SearchString))
            {
                return;
            }
            _Loading = new frmLoading(this);
            _Loading.Show();
            objTask = "VENDOR NAME";
            Cursor.Current = Cursors.WaitCursor;
            dgv_RequestPosting.DataSource = null;
            BGworker.RunWorkerAsync();
        }

        private void txtChargeDept_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Back)
            {
                txtDivTer.Text = "";
                ChargeAbleDeptCode = "";
            }

            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.F2)
            {
                DepartmentLookUp();
            }
        }

        private void DepartmentLookUp()
        {
            _SearchString = txtChargeDept.Text;
            if (!_Utility.Check_ThreeMaxChar_Search(_SearchString))
            {
                return;
            }
            _Loading = new frmLoading(this);
            _Loading.Show();
            objTask = "DEPARTMENT";
            Cursor.Current = Cursors.WaitCursor;
            dgv_RequestPosting.DataSource = null;
            BGworker.RunWorkerAsync();
        }

        private void txtLookUp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter || e.KeyCode == Keys.F2)
            {
                PaymentRequest_LookUp();
            }
        }

        private void PaymentRequest_LookUp()
        {
            _SearchString = txtLookUp.Text;
            if (!_Utility.Check_ThreeMaxChar_Search(_SearchString))
            {
                return;
            }
            if (string.IsNullOrEmpty(cmbLookUpType.Text))
            {
                _MsgBox.NotifyInterface("Error", "Unable to lookup. Look Up type is empty.",
                    frmMessageBox.NotifyInterfaceType.Error,
                    frmMessageBox.NotifyInterfaceButton.OK);
                return;
            }

            _Loading = new frmLoading(this);
            _Loading.Show();

            switch (cmbLookUpType.Text)
            {
                case "Vendor ID":
                    objTask = "SEARCH REQUEST BY VENDOR ID";
                    break;

                case "Request No":
                    objTask = "SEARCH REQUEST BY REQUEST NO";
                    break;

                case "Reference":
                    objTask = "SEARCH REQUEST BY REFERENCE";
                    break;
            }
            Cursor.Current = Cursors.WaitCursor;
            dgv_RequestPosting.DataSource = null;
            BGworker.RunWorkerAsync();
        }

        public List<string> SelectedRequestToApproveList
        {
            get { return _SelectedRequest_List; }
        }

        public void Show_PaymentRequest_AuthorizationNewTab(string ReferenceNo)
        {
            this.NewTab();
            TabControl_Body.SelectedTab = tab_Authorize;
            btnbk1.Visible = false;
            pnlSeperator.Visible = false;

            switch (ReferenceNo)
            {
                case "PAYMENT REQUEST - ENCODED":
                    PRAuthorize_cmbTransactionType.Text = "Encoded Request";
                    break;

                default:
                    PRAuthorize_cmbTransactionType.Text = "Uploaded Batch Request";
                    break;
            }
            //Do Algo
            switch (PRAuthorize_cmbTransactionType.Text.ToUpper())
            {
                case "ENCODED REQUEST": // pagclick ng search transaction type dito na yung auto search ng i-aapprove.
                    objTask = "ENCODED REQUEST LIST";

                    break;
                default:
                    objTask = "UPLOADED REQUEST LIST";
                    break;
            }
            _Loading = new frmLoading(this);
            _Loading.Show();
            Cursor.Current = Cursors.WaitCursor;
            dgv_RequestPosting.DataSource = null;
            BGworker.RunWorkerAsync();
        }

        private void TabControl_Body_SelectedIndexChanged(object sender, EventArgs e)
        {
            this._owner.Text = this.Tag.ToString() + " - " + TabControl_Body.SelectedTab.Text.ToString();
        }

        private void RequestList_cmbTrxType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //switch (RequestList_cmbTrxType.Text.ToUpper())
            //{
            //    case "ENCODED REQUEST": // pagclick ng search transaction type dito na yung auto search ng i-aapprove.
            //        objLookUp = "READ ENCODED REQUEST LIST";

            //        break;
            //    default:
            //        objLookUp = "READ UPLOADED REQUEST LIST";
            //        break;
            //}
            //_Loading = new frmLoading(this);
            //_Loading.Show();
            //Cursor.Current = Cursors.WaitCursor;
            //RequestList_dgv_RequestList.DataSource = null; 
            //BGworker.RunWorkerAsync();
        }


        public IList<qryBatchPaymentRequestList> qryBatchPaymentRequestList
        {
            set
            {
                _qryBatchPaymentRequestList = new List<qryBatchPaymentRequestList>();
                _qryBatchPaymentRequestList = value.ToList();
            }
        }

        private void RequestList_btnSearch_Click(object sender, EventArgs e)
        {
            _RequestListCriteria = new qryRequestListCriteria();
            _RequestListCriteria.StartDate = RequestList_dtpStartDate.Value;
            _RequestListCriteria.EndDate = RequestList_dtpEndDate.Value;
            _RequestListCriteria.ClassID = RequestList_cmbClassID.SelectedValue.ToString();
            _RequestListCriteria.DeptCode = RequestList_txtDept.Text;
            if (RequestList_cmbClassID.Text == "ALL")
            {
                _RequestListCriteria.ClassID = "";
            }
            _Loading = new frmLoading(this);
            _Loading.Show();
            objTask = "READ REQUEST LIST";
            Cursor.Current = Cursors.WaitCursor;
            dgv_RequestList.DataSource = null;
            BGworker.RunWorkerAsync();
        }

        public qryRequestListCriteria qryRequestListCriteria
        {
            get
            {
                return _RequestListCriteria;
            }
        }

        private void PR_MSViewDetails_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(_SelectedPRBatchFileName);



        }

        public IList<qryPopupRequestList> qryPopupRequestList
        {
            set
            {
                _qryPopupRequestList = new List<qryPopupRequestList>();
                _qryPopupRequestList = value;
            }
        }

        public string SelectedPRBatchFileName
        {
            get { return _SelectedPRBatchFileName; }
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

        public DataTable FormulaFields
        {
            get
            {
                return _FormulaFields;
            }
            set
            {
                _FormulaFields = value;
            }
        }

        public DataTable ParameterFields
        {
            get
            {
                return _ParameterFields;
            }
            set
            {
                _ParameterFields = value;
            }
        }

        public RefCompany RefCompany
        {
            get { return GlobalVar.RefCompany; }
        }

        public string RequestNoList_ForPrinting
        {
            get { return _ForPrinting_RequestNo; }

            set { _ForPrinting_RequestNo = string.Empty; _ForPrinting_RequestNo = value; }
        }

        private void Auth_txtPaymentNo_TextChanged_1(object sender, EventArgs e)
        {
            //DataView DV;
            //switch (PRAuthorize_cmbTransactionType.Text)
            //{
            //    case "Encoded Request":
            //         DV = new DataView(_Utility.ToDataTable<qryPaymentRequestList>(this._qryPaymentRequestList));

            //         if (_qryPaymentRequestList != null)
            //         {
            //             if (_qryPaymentRequestList.Count <= 0)
            //             {
            //                 return;
            //             }
            //         }
            //         else
            //         {
            //             return;
            //         }

            //         if (!string.IsNullOrEmpty(Auth_txtPaymentNo.Text))
            //         {
            //             DV.RowFilter = string.Format("Reference LIKE '%{0}%'", Auth_txtPaymentNo.Text);
            //             dgv_RequestPosting.DataSource = DV;
            //         }
            //         else
            //         {
            //             dgv_RequestPosting.DataSource = _Utility.ToDataTable<qryPaymentRequestList>(this._qryPaymentRequestList);
            //         }
            //        break;

            //    default:
            //         DV = new DataView(_Utility.ToDataTable<qryUploadedRequestList>(this._qryUploadedRequestList));

            //         if (_qryUploadedRequestList != null)
            //         {
            //             if (_qryUploadedRequestList.Count <= 0)
            //             {
            //                 return;
            //             }
            //         }
            //         else
            //         {
            //             return;
            //         }

            //         if (!string.IsNullOrEmpty(Auth_txtPaymentNo.Text))
            //         {
            //             DV.RowFilter = string.Format("Reference LIKE '%{0}%'", Auth_txtPaymentNo.Text);
            //             dgv_RequestPosting.DataSource = DV;
            //         }
            //         else
            //         {
            //             dgv_RequestPosting.DataSource = _Utility.ToDataTable<qryUploadedRequestList>(this._qryUploadedRequestList);
            //         }
            //        break;
            //} 
        }

        private void Reprint_btnLookUp_Click(object sender, EventArgs e)
        {
            if (BGworker.IsBusy)
            {
                return;
            }
            Reprint_dgvRequestlist.Controls.Remove(Reprint_dgvRequestlist.Controls.Cast<Control>().
              Where(a => a is MaterialCheckBox && a.Name.ToUpper() == "PRReprintAll".ToUpper()).FirstOrDefault());
            _qryReprintCriteria = new qryReprintCriteria();
            _qryReprintCriteria.StartDate = Reprint_dtpStartDate.Value;
            _qryReprintCriteria.EndDate = Reprint_dtpEndDate.Value;
            _qryReprintCriteria.ClassID = Reprint_cmbClassID.SelectedValue.ToString();

            switch (Reprint_cmbtrxtype.Text.ToUpper())
            {
                case "ENCODED REQUEST":
                    objTask = "SEARCH REPRINT ENCODED REQUEST LIST";

                    break;
                default:
                    objTask = "SEARCH REPRINT UPLOADED REQUEST LIST";
                    break;
            }

            _Loading = new frmLoading(this);
            _Loading.Show();
            Cursor.Current = Cursors.WaitCursor;
            dgv_RequestPosting.DataSource = null;
            BGworker.RunWorkerAsync();
        }



        public qryReprintCriteria qryReprintCriteria
        {
            get { return _qryReprintCriteria; }
        }

        public IList<qryEncodedRequestList> qryEncodedRequestList_Reprint
        {
            set
            {
                _qryReprintPRList_Encoded = new List<qryEncodedRequestList>();
                _qryReprintPRList_Encoded = value.ToList();
            }
        }

        public IList<qryUploadedRequestList> qryBatchPaymentRequestList_Reprint
        {
            set
            {
                _qryReprintPRList_Uploaded = new List<qryUploadedRequestList>();
                _qryReprintPRList_Uploaded = value.ToList();
            }
        }

        private void Reprint_btnRefresh_Click(object sender, EventArgs e)
        {
            objTask = null;
            Reprint_dgvRequestlist.DataSource = null;

            Reprint_dgvRequestlist.Controls.Remove(Reprint_dgvRequestlist.Controls.Cast<Control>().
                Where(a => a is MaterialCheckBox && a.Name.ToUpper() == "PRReprintAll".ToUpper()).FirstOrDefault());

        }

        private void Reprint_dgvRequestlist_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            _Utility.FormatDataGridView(ref Reprint_dgvRequestlist, true, true, true);
            Reprint_dgvRequestlist.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            Reprint_dgvRequestlist.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            Reprint_dgvRequestlist.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _Utility.AddSelectAllToDgv(Reprint_dgvRequestlist, "PRReprintAll");
        }

        private void Reprint_dgvRequestlist_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref Reprint_dgvRequestlist, e);

            ((MaterialCheckBox)Reprint_dgvRequestlist.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("PRReprintAll").ToUpper()).FirstOrDefault()).Checked =
                Reprint_dgvRequestlist.Rows.Cast<DataGridViewRow>().
                Where(a => Convert.ToBoolean(a.Cells[0].Value) == true && a.Cells[0].Visible == true).Count() ==
                Reprint_dgvRequestlist.Rows.Cast<DataGridViewRow>().Where(a => a.IsNewRow != true).Count();
        }

        private void Reprint_btnPrint_Click(object sender, EventArgs e)
        {
            if (Reprint_dgvRequestlist.Rows.Count <= 0)
            {
                return;
            }
            if (_Utility.DgvHasChecked(Reprint_dgvRequestlist))
            {
                GetRequestsListForAuthorization(Reprint_dgvRequestlist);

                _Loading = new frmLoading(this);
                _Loading.Show();
                Cursor.Current = Cursors.WaitCursor;

                switch (Reprint_cmbtrxtype.Text.ToUpper())
                {
                    case "ENCODED REQUEST":
                        _ForPrinting_RequestNo = string.Join(",", _SelectedRequest_List);
                        _PaymentRequestPresenter.Do_PrintAuthorizedPaymentRequest();
                        break;

                    default:

                        foreach (DataGridViewRow row in Reprint_dgvRequestlist.Rows)
                        {
                            DataGridViewRow rw = (DataGridViewRow)Reprint_dgvRequestlist.Rows[row.Index];

                            if (Convert.ToBoolean(rw.Cells[0].Value) == true)
                            {
                                _UploadedFileName = rw.Cells[1].Value.ToString();
                                _PaymentRequestPresenter.RePrintSelectedBatch();
                                frmReportViewer reportViewer = new frmReportViewer(this);
                                reportViewer.Show();
                            }
                        }
                        break;
                }

                _Loading.LoadingUpdate(100, "Reprinting Finish");
            }
        }

        private void RequestList_txtSearchRequest_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _Utility.DynamicFilterDgv(dgv_RequestList, RequestList_txtSearchRequest.Text);
            }
        }

        private void Auth_txtPaymentNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _Utility.DynamicFilterDgv(dgv_RequestPosting, Auth_txtPaymentNo.Text);
            }
        }

        private void Reprint_txtReference_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _Utility.DynamicFilterDgv(Reprint_dgvRequestlist, Reprint_txtReference.Text);
            }
        }

        private void Reprint_dgvRequestlist_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                try
                {
                    if (e.RowIndex >= 0)
                    {
                        switch (Reprint_cmbtrxtype.Text)
                        {
                            case "Encoded Request":
                                //dgv_RequestPosting.ContextMenuStrip = null;
                                _ViewSelectedRequestNo = Reprint_dgvRequestlist.Rows[e.RowIndex].Cells["RequestNo"].Value.ToString();
                                break;

                            case "Uploaded Batch Request":
                                //dgv_RequestPosting.ContextMenuStrip = ContMenuView;
                                _SelectedPRBatchFileName = Reprint_dgvRequestlist.Rows[e.RowIndex].Cells["PR_FileName"].Value.ToString();
                                break;
                        }
                        // _ViewSelectedRequestNo = dgv_RequestPosting.Rows[e.RowIndex].Cells["RequestNo"].Value.ToString();
                    }
                }
                catch (Exception)
                {

                }
            }
        }

        private void Reprint_dgvRequestlist_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            switch (Reprint_cmbtrxtype.Text.ToUpper())
            {
                case "ENCODED REQUEST":
                    ShowPRInfo();
                    break;

                default:
                    if (string.IsNullOrEmpty(_SelectedPRBatchFileName))
                    {
                        return;
                    }

                    if (BGworker.IsBusy)
                    {
                        return;
                    }

                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    objTask = "GET LIST REQUEST BY BATCH NAME";
                    Cursor.Current = Cursors.WaitCursor;
                    //dgv_RequestPosting.DataSource = null;
                    BGworker.RunWorkerAsync();
                    break;
            }
        }

        private void dgv_RequestPosting_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            _Utility.AddSelectAllToDgv(dgv_RequestPosting, "PRAuthorizationSelectAll");
        }

        private void Reprint_dgvRequestlist_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            _Utility.AddSelectAllToDgv(Reprint_dgvRequestlist, "PRReprintAll");
        }

        public void Show_PopPRFullInfo()
        {
            frmPopPRFullDetails _frmPopPRFullDetails = new frmPopPRFullDetails(_PopPR_RequestNo);
            _frmPopPRFullDetails.ShowDialog();
        }

        private void PR_ViewRequestHistory_Click(object sender, EventArgs e)
        {
            Show_PopPRFullInfo();
        }

        public List<string> VendorATC
        {
            set
            {
                _qryVendorATCList = new List<string>();
                _qryVendorATCList = value;
                _qryVendorATCList.Add("NA");
                cmbVendorATC.DataSource = _qryVendorATCList.ToList();
            }
        }

        private void dgv_RequestList_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {

            try
            {
                if (e.RowIndex >= 0)
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        _ViewSelectedRequestNo = dgv_RequestList.Rows[e.RowIndex].Cells["RequestNo"].Value.ToString();
                        dgv_RequestList.ContextMenuStrip = null;
                    }
                    if (e.Button == MouseButtons.Right)
                    {
                        dgv_RequestList.CurrentCell = dgv_RequestList.Rows[e.RowIndex].Cells[e.ColumnIndex];

                        dgv_RequestList.Rows[e.RowIndex].Selected = true;
                        dgv_RequestList.Focus();
                        dgv_RequestList.ContextMenuStrip = ContMenuView;
                        _PopPR_RequestNo = dgv_RequestList.Rows[e.RowIndex].Cells["RequestNo"].Value.ToString();
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        public string UploadedFileName
        {
            get
            {
                return _UploadedFileName;
            }
        }

        public string PR_ScannedDocsPath
        {
            get
            {
                return _PR_BatchScannedDocs;
            }
        }

        public string PR_Docs_ServerPath
        {
            get
            {
                return PR_ServerPath;
            }
        }

        public void HideCharges()
        {
            switch (GlobalVar.TblEmployee.DeptCode)
            {
                case "MRDEV":
                //case "MRWB":
                case "AUDIT":
                    cmbRequestType.SelectedValue = 9;
                    pnlNewRequest.Visible = false;
                    cmbRequestType.Enabled = false;
                    break;

                default:
                    pnlNewRequest.Visible = true;
                    cmbRequestType.Enabled = true;
                    break;
            }
        }

        public string UserDeptCode
        {
            get { return GlobalVar.TblEmployee.DeptCode; }
        }

        public bool CanAuthorize
        {
            set { _CanAuthorize = value; }
        }


        public List<string> EmailAttachmentsList
        {
            get
            {
                return _AttachmentsList;
            }
            set
            {
                _AttachmentsList = new List<string>();
                _AttachmentsList = value;
            }
        }

        public void LoadReference()
        {
            _PaymentRequestPresenter.readRefRequestType();
            _PaymentRequestPresenter.readRefRequestStatus();
            _PaymentRequestPresenter.readRefDepartments();
            //_PaymentRequestPresenter.readRequestList();
            _PaymentRequestPresenter.readUserDept();
        }

        private void GetAttachedFileInfo()
        {
            string _ReturnScannedDocs_Msg = string.Empty;

            List<string> _AttachmentList = new List<string>();
            long length = 0;

            foreach (DataGridViewRow item in dgvBatchUpload.Rows)
            {
                string _FileName = string.Empty;
                _FileName = item.Cells["ReferenceNo"].Value.ToString();

                if (!string.IsNullOrEmpty(_FileName) && !GlobalVar.InvalidFileNamChar.Any(_FileName.Contains))
                {
                    DirectoryInfo _PRBatchScannedDocs_Directory = new DirectoryInfo(_PR_BatchScannedDocs);
                    List<FileInfo> FileList = new List<FileInfo>();
                    //var exts = new string[] { "*" + item + "*.*" };
                    try
                    {
                        FileList = _PRBatchScannedDocs_Directory.GetFiles("*" + _FileName.TrimStart().TrimEnd().ToUpper() + "*.*", SearchOption.AllDirectories).ToList();
                    }
                    catch (Exception)
                    {

                    }

                    foreach (FileInfo FileInfo in FileList)
                    {
                        if (Path.GetFileNameWithoutExtension(FileInfo.FullName.ToUpper()) != _FileName.ToUpper())
                        {
                            continue;
                        }
                        length += FileInfo.Length;
                        _AttachmentList.Add(FileInfo.FullName);
                    }
                }
            }

            length = length / (1024 * 1024);

            //_ReturnScannedDocs_Msg = "You have loaded " + _AttachmentList.Count.ToString() + " Attachments for this batch.";
            _AttachedFileCount = _AttachmentList.Count.ToString();
            _AttachedFileSize = length.ToString();
        }

        public int FileSize
        {
            get
            {
                return Convert.ToInt32(_AttachedFileSize);
            }
        }

        private void PR_dgvAttachment_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            PR_lblFileSize.Text = _Utility.GetFileSizeUploadedDocs(PR_dgvAttachment.Rows.Cast<DataGridViewRow>().Where(a => a.Cells[0] != null || a.Visible).Select(x => x.Cells[0].Value.ToString()).ToList());
            _AttachedFileSize = PR_lblFileSize.Text;
        }

        private void PRBatch_btnFileSizeRefresh_Click(object sender, EventArgs e)
        {
            GetAttachedFileInfo();
            PRBatch_lblFileSize.Text = _AttachedFileSize;
        }

        private void PR_dgvAttachment_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {

        }

        private void btnBU_OpenAttachments_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start(_PR_BatchScannedDocs);
        }



        public List<char> CharList
        {
            get
            {
                return GlobalVar.InvalidFileNamChar;
            }
        }


        public TblEmployee TblEmployee
        {
            get { return GlobalVar.TblEmployee; }
        }


        public string[] LoaderArray
        {
            get { return FileNames; }
        }

        public string LoaderTemplate_Path
        {
            get { return _LoaderTemplate_Path; }
        }

        private void dgv_RequestList_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        { 
          //  DataGridViewCell cell =
          //this.dgv_RequestList.Rows[e.RowIndex].Cells[e.ColumnIndex];

          //  cell.ToolTipText = "Purpose: " + this.dgv_RequestList.Rows[e.RowIndex].Cells[this.dgv_RequestList.Columns["Purpose"].Index].Value.ToString();
        }

        private void RequestList_txtDept_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.F2)
            {
                RequestList_btnSearch_Click(sender, e);
            }
        }

        private void dgv_RequestList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            DataGridViewCell cell = this.dgv_RequestList.Rows[e.RowIndex].Cells[e.ColumnIndex];

            cell.ToolTipText = this.dgv_RequestList.Rows[e.RowIndex].Cells[this.dgv_RequestList.Columns["Purpose"].Index].Value.ToString();
        }
    }
}
