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
using Microsoft.VisualBasic;
using System.Configuration;
using Uploadingv5.Repository.Connection;
using SPASv1.Forms.AR;

namespace SPASv1.Forms.AP
{
    public partial class pnlInvoice : pnlSlider, IInvoiceView, IReport
    {

        #region Private Member Variables

        Utility _Utility;
        Encryption _Encryption;
        InvoicePresenter _InvoicePresenter;

        private Form _owner;

        private object objLookUp;
        private object misValue = System.Reflection.Missing.Value;
        private object objUpload;
        private object objPosting;

        private bool _isEmpty = false;
        private bool _isChangeClassID = false;
        private bool _isEdit = false;
        private bool _isNew = false;
        private bool _isAdded = false;
        private bool _isLookUp = false;
        private bool _isSuccess;
        private bool _IsCmbClick = false;
        private bool _IsAuthorizedCN;

        private bool _CanInsertToGrid = false;
        private bool _CanUpdateDtlToGrid;
        private bool _CanCreate = false;
        private bool _CanRead = false;
        private bool _CanDelete = false;
        private bool _CanUpdate = false;
        private bool _CanUpload = false;
        private bool _success;
        private bool _AllSelectedRequest;
        private bool _Clear_Details;
        private bool _IsRF;
        private bool _CanPrint;
        private bool _CanPost;
        private bool _CanVoid;
        private bool _CanEdit;
        private bool _HasMoreDecimals;

        private bool _CanRead_Payroll;

        private bool _NoTransmittalReport;

        private string _TransStat_Payee = string.Empty;
        private string _RefNo = string.Empty;
        private string _VendorID = string.Empty;
        private string _ExcelDeptCode = string.Empty;
        private string _SelectedATC = string.Empty;
        private string _DivCode = string.Empty;
        private string _TerCode = string.Empty;
        private string _SelectedInvoiceParameter = string.Empty;
        private string _SelectedPostingBatchNo = string.Empty;
        private string _SelectedBURefNo = string.Empty;
        private string _ClickedBURefNo = string.Empty;
        private string _Destfile = string.Empty;
        private string _InvoiceDeptCode = string.Empty;
        private string _GeneratedBatchNo = string.Empty;
        private string _BatchNo = string.Empty;
        private string _RequestStat;
        private string _OriginalCheckName;
        private string _Remarks;
        private string _SearchString;
        private string _SearchBy;
        private string _Searched_RequestNo;
        private string _PrepaymentSelected_ExpenseAcctCode;
        private string _SelectedBatchName;
        private List<string> _BatchNumbers;
        private List<qryVendorName> _InvoiceTransStat_VendorList;
        private string _ExcelFile;


        private string InvoiceBatch_ServerPath = Path.Combine(ConfigurationManager.AppSettings.Get("InvoiceBatch_ServerPath"), GlobalVar.RefCompany.CompanyCode, "Invoice Batch Upload\\");
        private string InvoiceDtl_ServerPath = Path.Combine(ConfigurationManager.AppSettings.Get("InvoiceDtlUpload_ServerPath"), GlobalVar.RefCompany.CompanyCode, "Invoice Dtl Upload\\");

        private string InvoiceDocs_ServerPath = Path.Combine(ConfigurationManager.AppSettings.Get("InvoiceDocs_ServerPath"), GlobalVar.RefCompany.CompanyCode, "Invoice Docs\\");
        private string InvoiceDownloadDocs_LocalPath = Path.Combine(ConfigurationManager.AppSettings.Get("Invoice_Path"), GlobalVar.RefCompany.CompanyCode, "Invoice_Docs\\");
        private string InvoicePath_ROPTransmittal_LocalPath = Path.Combine(ConfigurationManager.AppSettings.Get("Invoice_Path"), GlobalVar.RefCompany.CompanyCode, "Invoice_Docs\\ROP Transmittal Docs\\");
        private string InvoicePath_CSVTransmittal_LocalPath = Path.Combine(ConfigurationManager.AppSettings.Get("Invoice_Path"), GlobalVar.RefCompany.CompanyCode, "Invoice_Docs\\CSVTransmittal Docs\\");
        private string InvoicePath_CABProcessSheet_LocalPath = Path.Combine(ConfigurationManager.AppSettings.Get("Invoice_Path"), GlobalVar.RefCompany.CompanyCode, "Invoice_Docs\\CAB Process Sheet\\");
        private string InvoicePath_USBProcessSheet_LocalPath = Path.Combine(ConfigurationManager.AppSettings.Get("Invoice_Path"), GlobalVar.RefCompany.CompanyCode, "Invoice_Docs\\USB Process Sheet\\");
        private string InvoicePath_APVAttachmentSheet_LocalPath = Path.Combine(ConfigurationManager.AppSettings.Get("Invoice_Path"), GlobalVar.RefCompany.CompanyCode);
        private string InvoicePath_InvLOC_ProcessSheet_LocalPath = Path.Combine(ConfigurationManager.AppSettings.Get("Invoice_Path"), GlobalVar.RefCompany.CompanyCode, "Invoice_Docs\\Inventory Process Sheet\\");
        private string InvoicePath_CSP_ProcessSheet_LocalPath = Path.Combine(ConfigurationManager.AppSettings.Get("Invoice_Path"), GlobalVar.RefCompany.CompanyCode, "Invoice_Docs\\CSP Process Sheet\\");
        private string _APV_TransmittalServerPath = Path.Combine(ConfigurationManager.AppSettings.Get("APV_TransmittalServerPath"), GlobalVar.RefCompany.CompanyCode, "Transmittal\\");

        private string PR_ServerPath = Path.Combine(ConfigurationManager.AppSettings.Get("PR_ServerPath"), GlobalVar.RefCompany.CompanyCode, "PR Docs\\");

        private string _LoaderTemplate_Path = Path.Combine(ConfigurationManager.AppSettings.Get("LoaderTemplate_Path"), GlobalVar.RefCompany.CompanyCode);
        private string APV_LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("APV_LoaderTemplate_Path");
        private string APV_ROP_TransmittalRpt_Path = ConfigurationManager.AppSettings.Get("APV_ROP_TransmittalRpt_Path");
        private string APV_CSV_TransmittalRpt_Path = ConfigurationManager.AppSettings.Get("APV_CSV_TransmittalRpt_Path");
        private string APV_CAB_ProcessSheetRpt_Path = ConfigurationManager.AppSettings.Get("APV_CAB_ProcessSheetRpt_Path");
        private string APV_USB_ProcessSheetRpt_Path = ConfigurationManager.AppSettings.Get("APV_USB_ProcessSheetRpt_Path");
        private string APV_CSP_ProcessSheetRpt_Path = ConfigurationManager.AppSettings.Get("APV_CSP_ProcessSheetRpt_Path");
        private string APV_InventoryLOC_Path = ConfigurationManager.AppSettings.Get("APV_LOC_ProcessSheetRpt_Path");

        private string APV_ROP_TransmittalRpt_Path_Test = ConfigurationManager.AppSettings.Get("APV_ROP_TransmittalRpt_Path_Test");
        private string APV_CSV_TransmittalRpt_Path_Test = ConfigurationManager.AppSettings.Get("APV_CSV_TransmittalRpt_Path_Test");
        private string APV_CAB_ProcessSheetRpt_Path_Test = ConfigurationManager.AppSettings.Get("APV_CAB_ProcessSheetRpt_Path_Test");
        private string APV_USB_ProcessSheetRpt_Path_Test = ConfigurationManager.AppSettings.Get("APV_USB_ProcessSheetRpt_Path_Test");
        private string APV_InventoryLOC_Path_Test = ConfigurationManager.AppSettings.Get("APV_LOC_ProcessSheetRpt_Path_Test");
        private string APV_CSP_ProcessSheetRpt_Path_Test = ConfigurationManager.AppSettings.Get("APV_CSP_ProcessSheetRpt_Path_Test");
        private string APV_LOC_AttachmentsPath = ConfigurationManager.AppSettings.Get("APV_LOC_AttachmentsPath");
        //private string APV_LoaderTemplate_Path = ConfigurationManager.AppSettings.Get("APV_LoaderTemplate_Path");

        private List<string> _PrintedInvoiceList;
        private string _SelectedInvoiceTax;
        private string _WindowName = string.Empty;
        private string _ReportName = string.Empty;
        private string _SelectionFormula = string.Empty;
        private string _Created_InvoiceNo;
        private string _SelectedClassID;
        private string _SelectedPayrollNo;
        private List<string> _InvoiceTransStat_PayeeList;
        private List<string> _InvoiceList_ForPosting;
        private List<string> _InvoiceList_ForVoid;
        private List<string> _InvoiceList_ForAPVTrxBatch;
        private string _ReqNoFromRequest;
        private string _PRRefNo;
        private string _UploadedRequestFileName;
        private string _BU_SelectedTransaction;
        private string _AutomatedTransactionType;
        private string _AccountNo;
        private string _NewTabSelected_InvoiceNo;
        private string _PopPayment_PaymentNumber;
        private string _APVNo_OnEdit;
        private string[] FileNames;

        private int _ClassIDVal = 0;
        private int _SelectedTax = 0;
        private int _SelectedInvoiceDtl = 0;
        private int _SelectedInvoicePosting = 0;
        private int _SelectedInvoiceIndex = 0;
        private int _SelectedBUInvoice = 0;
        private int _TotalRows = 0;
        private int _BGW_BU_Percentage = 0;
        private int _RowIndex_Attachment;
        private int _LoadingValue;
        private int _PaymentType;

        private decimal _AmountDue = 0;
        private decimal _DisbursementAmount = 0;
        private decimal _OriginalAmountDue = 0;

        private DateTime _PostingDate;
        private DateTime _NewTab_SelectedInvoiceDate;
        private DateTime _BU_APVDate;

        private IList<qryRequestListByRefNo> _qryRequestListByRefNo;
        private TblPaymentRequestHdr _TblPaymentRequestHdr;
        private IList<qryVendorLookUp> _LookUpVendor;
        //private IList<qryInvoiceVendorBankList> _qryInvoiceVendorBankList; vc
        private IList<qryWithHoldingTax> _qryWithHoldingTax;
        private IList<qryPayablesAccounts> _qryPayablesAccounts;
        private IList<TblChartOfAccounts> _TblChartOfAccounts;
        private IList<qryGetInvoiceRefCOA> _qryGetInvoiceRefCOA;
        private IList<qryInvoiceLookUp> _qryInvoiceLookUp;
        private IList<qryPostingInvoiceList> _qryPostingInvoiceList;
        private IList<RefPaymentType> _RefPaymentType;
        private IList<qryPaymentTypeBankAccounts> _qryPaymentTypeBankAccounts;
        private qrySingleLoaderContents _CheckFile;
        private IList<qryBatchLoaderContents> _qryBatchLoaderContents;
        private IList<qryInvoiceBU_ExcelDetails_RF> _qryInvoiceBU_ExcelDetails_RF;
        private IList<qryInvoiceBUHdr> _qryInvoiceBUHdrs;
        private IList<qryInvoiceBUDtl> _qryInvoiceBUDtls;
        private IList<qryPaymentsListByBatch> _qryPaymentsListByBatch;
        private IList<qryInvoice_TransStat> _qryInvoice_TransStat;
        private IList<qryUserList> _qryTransStat_UserList;
        private IList<qryTaxListingReport> _qryTaxListingReport;
        private qryPayrollInfo _qryPayrollInfo;
        private List<qryUserList> _qryUserList = new List<qryUserList>();
        private IList<qryVoidAPV> _qryVoidAPV;
        private IList<qryPRUploadedBatch> _TblUploadedPRBatch_List;
        private IList<qryCSPList> _qryCSPList;
        private IList<qryPaymentDetails> _qryPaymentDetails;
        private IList<qryROPList> _qryROPList;
        private IList<qryROPList> _qryEROPList;
        private IList<qryCSVList> _qryCSVList;
        private IList<qryCABList> _qryCABList;
        private IList<qryUSBList> _qryUSBList;
        private IList<rptAPVStatExcel> _rptAPVStatExcel_List;

        private MaterialCheckBox _SelectAllCharge;

        private qryCNAuthorizationAccount _qryCNAuthorizationAccount;
        private qryAccountCodesByAccountDept _qryAccountCodesByAccountDept;
        private qryGridInvoiceDtl _qryGridInvoiceDetails;
        private TblInvoiceHdr _TblInvoiceHdr;
        private qryTotalInvoiceDebitCredit _qryTotalInvoiceDebitCredit;
        private IList<TblInvoiceDtl> _TblInvoiceDtl;
        private IList<TblInvoiceDtl> _TblInvoiceDtl_FourDecimals;
        private qryAccountCodesByAccountDept _qryInvoice_MainCompanyDept;
        private qryInvoiceWitholdingTax _qryInvoiceWitholdingTax;
        private qryInvoiceTransaction _qryInvoiceTransaction;
        private qryInvoicePosting _qryInvoicePosting;
        //private qryInvoiceHdrPK _qryInvoiceHdrPK;
        private qryGetRequestInfoCriteria _qryGetRequestInfoCriteria;
        private qryVoidAPVCriteria _qryVoidAPVCriteria;
        private IList<qrySingleLoaderContents> _qrySingleLoaderContents;
        private qryReadPRUploadedBatchCriteria _qryReadPRUploadedBatchCriteria;
        private TblPrepaymentExpense _TblPrepaymentExpense;

        private qryDataSource _qryDataSource;

        private frmMessageBox _MsgBox = new frmMessageBox();

        private List<TblBatchUploadInvoiceHdr> _BatchNoList;

        private TextBox txtBaseAmount;
        private TextBox txt_DgvDebit_Credit;

        private ComboBox cmb_DgvAcctCode;
        private ComboBox cmb_DgvAcctDesc;
        private ComboBox cmb_DgvDept;

        private DataTable Presenter_DataTable = new DataTable();
        DataTable _FormulaFields = new DataTable();
        DataTable _ParameterFields = new DataTable();

        private DataTable _DtExcelRpt = new DataTable();

        private frmDeleteBox _frmDeleteBox = new frmDeleteBox();
        private frmLoading _Loading;

        private SaveFileDialog _sfd;

        Excel.Application xlApp;
        Excel.Workbook xlWorkBook;
        Excel.Worksheet xlWorkSheet;
        Excel.Range xlRange;

        #endregion

        public pnlInvoice(Form owner)
            : base(owner)
        {
            InitializeComponent();
            MaterialSkinColorScheme.MaterialColorScheme();
            _owner = owner;
            _owner.Text = this.Tag.ToString() + " - " + tab_Invoice.SelectedTab.Text.ToString();
            //this.StyleManager.Update();

            //_ReqNoFromRequest = PR_RefNo;
            //_UploadedRequestFileName = PR_RefNo;
            //_AutomatedTransactionType = TransactionType;
        }

        private void pnlInvoice_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();
            _Encryption = new Encryption();
            _InvoicePresenter = new InvoicePresenter(this);
            pnl_LookUpApprovedRequest.Height = 0;
            //pnl_AddInvoice.Height = 0;
            //pnlSearchByBatch.Height = 0;
            //pnlSearchByDate.Height = 0;           
            //pnlSearchByUsername.Height = 0;
            //MakeInvoice_pnlLookUp.Height = 0;         
            //pnlStatus.Height = 0;
            pnlTotalCheckedInvoice.Height = 0;
            MakeInvoice_pnlNote.Height = 0;
            BU_pnlCriteria.Height = 0;
            //InvoiceTransStat_pnlClassID.Height = 0;
            //InvoiceTransStat_pnlUsername.Height = 0;
            //InvoiceTransStat_pnlVendor.Height = 0;

            Posting_pnlPostingDate.Height = 0;
            LoadReferences();
            StartingState();
            //CheckAutomatedTransaction();
        }

        //public void CheckAutomatedTransaction()
        //{
        //    switch (_AutomatedTransactionType)
        //    {
        //        case "PR BATCH APPROVED":
        //            //GetPRUploadedBatchByFileName();
        //            break;

        //        case "SINGLE PR APPROVED":
        //            GetInvoiceInfoByRequestNo();
        //            break;

        //        case "GET POSTED LIST FROM DASHBOARD":

        //            break;
        //    }
        //}

        #region Main Buttons Functions (ADD, EDIT, DELETE, REFRESH, LOOK UP)

        private void btn_MakeInvoiceRefresh_Click(object sender, EventArgs e)
        {
            LoadReferences();
            if (btn_MakeInvoiceRefresh.Enabled != false)
            {
                ActiveControl = null;

                _isNew = false;
                _isEdit = false;
                _isLookUp = false;
                _SelectedBURefNo = string.Empty;
                _ClickedBURefNo = string.Empty;

                StartingState();
                //txtStatus.WaterMark = "";
                lblAPVStatus.Text = "";
                MakeAPV_lblEndorsedDate.Text = "";
                //lbl_Status.Text = "";
                _Utility.Clear(tab_MakeInvoice);
                objLookUp = null;
                objUpload = null;

            }
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            if (btnbk1.Enabled != false)
            {
                if (!string.IsNullOrEmpty(_APVNo_OnEdit))
                {
                    _InvoicePresenter.RemoveAPVOnEditingByUser();
                }
                this.swipe(false);
            }
        }

        private void btn_MakeInvoiceSave_Click(object sender, EventArgs e)
        {
            if (btn_MakeInvoiceSave.Enabled != false)
            {
                //ActiveControl = null;

                //if (_SelectedBURefNo != string.Empty)
                //{
                //    _InvoicePresenter.CanUpdate_BU();
                //    if (_CanUpdate)
                //    {
                //        _InvoicePresenter.Update_BU();
                //        _MsgBox.NotifyInterface("Success", _SelectedBURefNo + " Updated!",
                //        frmMessageBox.NotifyInterfaceType.Information,
                //        frmMessageBox.NotifyInterfaceButton.OK);
                //    }
                //    return;
                //}


                if (_isNew)
                {
                    Save();
                    return;
                }

                if (_isEdit)
                {
                    Update();
                    if (!string.IsNullOrEmpty(_APVNo_OnEdit))
                    {
                        _InvoicePresenter.RemoveAPVOnEditingByAPVNo();
                    }
                    return;
                }
            }
        }

        private void btn_MakeInvoiceAdd_Click(object sender, EventArgs e)
        {
            if (btn_MakeInvoiceAdd.Enabled != false)
            {
                ////PanelAnimation.ShowAnimation(pnl_AddInvoice, 63);
                PanelAnimation.HideAnimation(pnl_LookUpApprovedRequest);

                txtRefNo.ReadOnly = false;
                txtRefNo.Enabled = true;
                txtRefNo.BackColor = SystemColors.ControlLightLight;
                txtRefNo.Select();
                cmbClassID.Enabled = true;
                cmbClassID.BackColor = SystemColors.ControlLightLight;
                cmbClassID.SelectedIndex = 0;
                MakeInvoice_cmbSearchRequest.SelectedIndex = 0;
                btn_MakeInvoiceRefresh.Enabled = true;
                objLookUp = "REFERENCE";
            }
        }

        private void btn_MakeInvoiceClear_Click(object sender, EventArgs e)
        {
            if (btn_MakeInvoiceClear.Enabled != false)
            {
                ClearAPVInfo();

                if (_isEdit)
                {
                    cmbATC.SelectedItem = null;
                    cmbTypeOfPayment.SelectedItem = null;
                    txtReason.Text = "";
                    ////_Utility.Clear(pnl_AddInvoice);
                    //dgv_InvoiceDetails.Rows.Clear();
                    dgvWithHoldingTaxComputation.Rows.Clear();
                    return;
                }
                //_Utility.Clear(InvoiceMainPanel);
                //btn_MakeInvoiceAdd_Click(sender,e); 
                DisableControls();
                btn_MakeInvoiceAdd.Enabled = true;
                btn_MakeInvoiceEdit.Enabled = false;
                btn_MakeInvoiceDelete.Enabled = false;
                btn_MakeInvoiceSave.Enabled = false;
                btn_MakeInvoiceRefresh.Enabled = true;
                btn_MakeInvoiceLookUp.Enabled = true;
                btn_MakeInvoiceClear.Enabled = true;
                txtRefNo.Enabled = true;
                txtRefNo.BackColor = SystemColors.ControlLightLight;
                txtRefNo.Select();
                _isNew = true;
                _isEdit = false;
                _SelectedBURefNo = string.Empty;
                _ClickedBURefNo = string.Empty;

            }
        }

        private void btn_MakeInvoiceLookUp_Click(object sender, EventArgs e)
        {
            if (btn_MakeInvoiceLookUp.Enabled != false)
            {
                if (objLookUp == null)
                {
                    if (!_isNew && !_isEdit)
                    {
                        switch (pnl_LookUpApprovedRequest.Height)
                        {
                            case 0: PanelAnimation.ShowAnimation(pnl_LookUpApprovedRequest, 53);
                                break;

                            case 53: PanelAnimation.HideAnimation(pnl_LookUpApprovedRequest);
                                break;
                        }
                    }
                }
                else
                {
                    if (objLookUp.ToString().ToUpper() == "INVOICE" && string.IsNullOrEmpty(cmbLookUpType.Text))
                    {
                        _MsgBox.NotifyInterface("Error", "Unable to lookup. Look Up type is empty.",
                        frmMessageBox.NotifyInterfaceType.Error,
                        frmMessageBox.NotifyInterfaceButton.OK);
                        return;
                    }

                    switch (objLookUp.ToString().ToUpper())
                    {
                        case "INVOICE":
                        case "APV NO.":
                        case "REMARKS":
                        case "CLASS ID":
                        case "USERNAME":
                            {
                                switch (cmbLookUpType.Text.ToUpper())
                                {
                                    case "VENDOR NAME":
                                    case "APV NO.":
                                    case "REMARKS":

                                        _SearchString = txtLookUp.Text;
                                        break;

                                    case "CLASS ID":

                                        _SearchString = MakeInvoice_cmbClassID.Text;
                                        break;

                                    case "USERNAME":

                                        _SearchString = MakeInvoice_cmbUsernames.Text;
                                        break;
                                }
                                objLookUp = cmbLookUpType.Text;

                                if (_Utility.Check_ThreeMaxChar_Search(_SearchString))
                                {
                                    MakeInvoice_cmbSearchRequest.SelectedIndex = 0;
                                    _Loading = new frmLoading(this);
                                    _Loading.Show();
                                    Cursor.Current = Cursors.WaitCursor;
                                    BGInvoiceLookUp.RunWorkerAsync();
                                }
                                break;
                            }
                        case "REFERENCE":
                            {
                                SearchRequestByRefNo();
                                break;
                            }
                    }
                }
            }
        }

        private void btn_MakeInvoiceDelete_Click(object sender, EventArgs e)
        {
            if (btn_MakeInvoiceDelete.Enabled == true)
            {
                //if (btn_MakeInvoiceDelete.Enabled != false)
                //{
                //    if (MetroMessageBox.Show(this, "", "Delete this Profile?", MessageBoxButtons.YesNo,
                //        MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                //    {
                //        MetroMessageBox.Show(this, "", "Info Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    }
                //    else
                //    {
                //        MetroMessageBox.Show(this, "", "Info Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                //    }
                //} 

                Void_SingleAPV();

            }

        }

        private void btn_MakeInvoiceEdit_Click(object sender, EventArgs e)
        {
            if (btn_MakeInvoiceEdit.Enabled != false)
            {
                _InvoicePresenter.CanEdit();

                if (!_CanEdit)
                {
                    return;
                }
                _InvoicePresenter.CheckDecimal();
                //InvoiceDetailsPanel.Enabled = true;
                //MakeInvoicePanel.Enabled = true;
                //pnl_LookUpApprovedRequest.Enabled = true;
                //dgvWithHoldingTaxComputation.ReadOnly = false;
                //dgv_InvoiceDetails.ReadOnly = false;
                PanelAnimation.HideAnimation(pnl_LookUpApprovedRequest);
                //PanelAnimation.ShowAnimation(pnl_AddInvoice, 63); 

                _isNew = false;
                _isLookUp = false;
                _isEdit = true;
                txtRefNo.ReadOnly = true;

                btn_MakeInvoiceAdd.Enabled = false;
                btn_MakeInvoiceEdit.Enabled = false;
                btn_MakeInvoiceDelete.Enabled = true;
                btn_MakeInvoiceSave.Enabled = true;
                btn_MakeInvoiceRefresh.Enabled = true;
                btn_MakeInvoiceLookUp.Enabled = false;
                btn_MakeInvoiceClear.Enabled = true;

                EnableControls();

                if (_HasMoreDecimals)
                {
                    Do4Decimals();
                }

                _APVNo_OnEdit = txtInvoiceNo.Text;
                _InvoicePresenter.InsertOnEditing();
            }
        }

        #endregion

        #region Methods

        private void Do4Decimals()
        {
            //if (cmbClassID.Text == "CSP")
            //{
            //_InvoicePresenter.Make4DecimalsOnAmount();
            txtOverallAmount.Text = _AmountDue.ToString("N4");
            txtDisbursement.Text = _DisbursementAmount.ToString("N4");
            dgv_InvoiceDetails.Rows.Clear();
            for (int i = 0; i < _TblInvoiceDtl_FourDecimals.Count; i++)
            {
                dgv_InvoiceDetails.Rows.Add
             (
                     _TblInvoiceDtl_FourDecimals[i].InvoiceDtlNo,
                     _TblInvoiceDtl_FourDecimals[i].InvoiceNo,
                     _TblInvoiceDtl_FourDecimals[i].AccountCode,
                     _TblInvoiceDtl_FourDecimals[i].AccountDesc,
                     _TblInvoiceDtl_FourDecimals[i].TerritoryCode,
                     _TblInvoiceDtl_FourDecimals[i].DivisionCode,
                     _TblInvoiceDtl_FourDecimals[i].DepartmentCode,
                    //string.Format("{0:#,0.####}", Convert.ToDecimal(value[i].Debit)),
                     _TblInvoiceDtl_FourDecimals[i].Debit.ToString("N4"),
                    //string.Format("{0:#,0.####}", Convert.ToDecimal(value[i].Credit)),
                     _TblInvoiceDtl_FourDecimals[i].Credit.ToString("N4"),
                     _TblInvoiceDtl_FourDecimals[i].Note
                    //AccountCode = item.Cells[0].Value.ToString(),
                    //AccountDesc = item.Cells[1].Value.ToString(),
                    //TerritoryCode = item.Cells[2].Value.ToString(),
                    //DivisionCode = item.Cells[3].Value.ToString(),
                    //DepartmentCode = item.Cells[4].Value.ToString(),
                    //Debit = decimal.TryParse(item.Cells[4].Value.ToString(), out _debit) ? _debit : 0,
                    //Credit = decimal.TryParse(item.Cells[5].Value.ToString(), out _credit) ? _credit : 0, 
             );
                //(Convert.ToDecimal(lblTotalCredit.Text) + (_TblInvoiceDtl_FourDecimals[i].Credit)).ToString();
                //(Convert.ToDecimal(lblTotalDebit.Text) + (_TblInvoiceDtl_FourDecimals[i].Debit)).ToString();
            }
            Label tax = new Label();
            ComputeDebitCredit(dgv_InvoiceDetails, lblTotalDebit, lblTotalCredit, lblTotalRowCount, tax);

            //if (cmbClassID.Text == "CSP")
            //{
            //lblTotalCredit.Text = Convert.ToDecimal(lblTotalCredit.Text).ToString("N4");
            //lblTotalDebit.Text = Convert.ToDecimal(lblTotalDebit.Text).ToString("N4");
            //}
        }

        public void Save()
        {

            _InvoicePresenter.CanCreate();
            if (_CanCreate)
            {
                if (_MsgBox.NotifyInterface("Save", "Are you sure to save this request?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    //if (CheckNameAuthorization())
                    //{
                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    _Loading.LoadingUpdate(50, "Creating APV");
                    _InvoicePresenter.CreateInvoice();
                    if (string.IsNullOrEmpty(_Created_InvoiceNo))
                    {
                        _Loading.LoadingUpdate(100, "APV Created");
                        return;
                    }
                    _RequestStat = "NINV";
                    _InvoicePresenter.UpdateRequestStat();
                    _MsgBox.NotifyInterface("Success", "Info Saved!", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                    _InvoicePresenter.GetInvoiceInfoByCreated_InvoiceNo();
                    _Utility.Create_UploadDocs(ref MI_dgvAttachmentList, "INV-" + txtInvoiceNo.Text, InvoiceDocs_ServerPath);
                    //if (_OriginalCheckName.ToUpper() != txtAdditionalCV.Text)
                    //{
                    //_InvoicePresenter.InsertAuthorization(); //Insert AuthorizationCheckName
                    //}
                    _Utility.LookUpDocs(ref MI_dgvAttachmentList, "INV" + txtInvoiceNo.Text, InvoiceDocs_ServerPath);
                    _Loading.LoadingUpdate(100, "APV Created");

                    //}
                }
                //if (MetroMessageBox.Show(this, "", "Are you sure to save this request?", 
                //    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                //{ 
                //}
                else
                {
                    _MsgBox.NotifyInterface("Cancelled", "Inserting Cancelled", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                }
            }
        }

        public void Update()
        {
            Cursor.Current = Cursors.WaitCursor;
            _InvoicePresenter.CanUpdate();
            if (_CanUpdate)
            {
                if (_MsgBox.NotifyInterface("Update", "Are you sure to update this request?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    //if (CheckNameAuthorization())  --> AUTHORIZATION REQUIRED, REMOVE COMMENT AFTER TESTING
                    //{
                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    _Loading.LoadingUpdate(50, "Updating APV");
                    _InvoicePresenter.Update();
                    _MsgBox.NotifyInterface("Success", "Info Updated!",
                    frmMessageBox.NotifyInterfaceType.Information,
                    frmMessageBox.NotifyInterfaceButton.OK);
                    IsInvoiceLookUpState();

                    //if (_OriginalCheckName.ToUpper() != txtAdditionalCV.Text)
                    //{
                    //_InvoicePresenter.InsertAuthorization(); //Insert AuthorizationCheckName --> AUTHORIZATION REQUIRED, REMOVE COMMENT AFTER TESTING
                    //} 
                    _Loading.LoadingUpdate(100, "APV Updated");
                    //}
                }
                else
                {
                    _MsgBox.NotifyInterface("Cancelled", "Updating Cancelled", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                    //MetroMessageBox.Show(this, "Witty Quotes", "Update Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                //if (MetroMessageBox.Show(this, "", "",
                //   MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                //{ 
                //    //_InvoicePresenter.readInvoiceHdr();
                //    //_InvoicePresenter.GetInvoiceVendorATC();
                //    ////_InvoicePresenter.GetInvoiceDetailsByRefNo();
                //    //_InvoicePresenter.GetListInvoiceDtlByInvoiceNo();
                //    //_InvoicePresenter.GetWithholdingTax(); 
                //}
            }
            _Utility.Update_UploadDocs(ref MI_dgvAttachmentList, "INV-" + txtInvoiceNo.Text, InvoiceDocs_ServerPath);
            _Utility.LookUpDocs(ref MI_dgvAttachmentList, txtInvoiceNo.Text, InvoiceDocs_ServerPath);
        }

        public bool CheckNameAuthorization()
        {
            bool _IsAuthorize = false;

            if (_OriginalCheckName.ToUpper() == txtAdditionalCV.Text)
            {
                _IsAuthorize = true;
            }
            else
            {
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
                //frmInputBox.ShowDialog();

                frmInputBox _frmInputBox = new frmInputBox("Authorization Login", ref _Controls);
                //string Post = "all selected items?";

                //TESTING


                while (_frmInputBox.ShowDialog() == DialogResult.OK)
                {
                    _qryCNAuthorizationAccount = new qryCNAuthorizationAccount();
                    _qryCNAuthorizationAccount.UserName = _Controls[0, 1].Text;
                    _qryCNAuthorizationAccount.Password = _Encryption.Encrypt(_Controls[1, 1].Text);
                    _InvoicePresenter.AuthorizeCheckName();
                    if (_IsAuthorizedCN) //palitan ang name ng _IsAuthorized
                    {
                        _MsgBox.NotifyInterface("Success!", "Authorization Complete", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        //Message box for Authorization Success!
                        _IsAuthorize = true;
                        break;
                    }
                }

                if (!_IsAuthorizedCN && _frmInputBox.ShowDialog() == DialogResult.Cancel)
                {
                    _MsgBox.NotifyInterface("Notice", "User Cancelled",
                                frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                    //MetroMessageBox.Show(this, "", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtAdditionalCV.Text = _OriginalCheckName;
                    _IsAuthorize = false;
                }
            }

            return _IsAuthorize;
        }

        public void LoadReferences()
        {
            _InvoicePresenter.readInvoiceTypes();
            _InvoicePresenter.readClassIDs();
            _InvoicePresenter.readCompanyPaymentsBankAccounts();
            _InvoicePresenter.readUserDepts();
            _InvoicePresenter.readAccountsCodes();
            _InvoicePresenter.readRefCOADepartments();
            _InvoicePresenter.readRefFormOfPayment();
            _InvoicePresenter.readRefUsernames();
            _InvoicePresenter.readInvoiceTransStat_UserList();
            //_InvoicePresenter.InvoiceTransStat_GetVendorList();
        }

        public void RegisterAutoCompleteFunctions()
        {
            //AutoCompleteStringCollection AccountCodesCollections = new AutoCompleteStringCollection();
            //CollectAccountCodes(AccountCodesCollections);
            //txtAccountCode.AutoCompleteCustomSource = AccountCodesCollections;

            //AutoCompleteStringCollection AccountDescCollections = new AutoCompleteStringCollection();
            //CollectAccountsDesc(AccountDescCollections);
            //txtDesc.AutoCompleteCustomSource = AccountDescCollections;
        }

        public void ClearData()
        {
            _RefNo = string.Empty;
            _VendorID = string.Empty;
            //_DeptCode = string.Empty;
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

        private void LeaveLookUp(object sender, EventArgs e)
        {
            objLookUp = null;
            _Utility.LookUpLeave(ref sender);
        }

        private void EnterUpload(object sender, EventArgs e)
        {

        }

        private void LeaveUpload(object sender, EventArgs e)
        {

        }

        public void NewState()
        {
            _isNew = true;
            _isEdit = false;
            _isLookUp = false;

            btn_MakeInvoiceAdd.Enabled = false;
            btn_MakeInvoiceEdit.Enabled = false;
            btn_MakeInvoiceDelete.Enabled = false;
            btn_MakeInvoiceSave.Enabled = true;
            btn_MakeInvoiceRefresh.Enabled = true;
            btn_MakeInvoiceLookUp.Enabled = true;
            btn_MakeInvoiceClear.Enabled = true;
            //txtStatus.WaterMark = "NEW";
            lblAPVStatus.Text = "NEW";
            btn_MakeInvoiceRefresh.Enabled = true;
            MakeInvoice_cmbSearchRequest.SelectedIndex = 0;
        }

        public void EnableControls()
        {
            //txtInvoiceNo.Enabled = true;
            //txtInvoiceNo.BackColor = SystemColors.ControlLightLight;
            //cmbInvoiceType.Enabled = true;
            //cmbInvoiceType.BackColor = SystemColors.ControlLightLight; 

            txtRefNo.Enabled = true;
            txtRefNo.BackColor = SystemColors.ControlLightLight;

            cmbClassID.Enabled = true;
            cmbClassID.BackColor = SystemColors.ControlLightLight;

            //txtvendorname.Enabled = true;
            //txtvendorname.BackColor = SystemColors.ControlLightLight;

            //txtDepartment.Enabled = true;
            //txtDepartment.BackColor = SystemColors.ControlLightLight;

            //txtStatus.Enabled = true;
            //txtStatus.BackColor = SystemColors.ControlLightLight;

            dtpInvoiceDate.Enabled = true;
            dtpInvoiceDate.CalendarTitleBackColor = SystemColors.ControlLightLight;

            cmbTypeOfPayment.Enabled = true;
            cmbTypeOfPayment.BackColor = SystemColors.ControlLightLight;

            cmbBank.Enabled = true;
            cmbBank.BackColor = SystemColors.ControlLightLight;

            txtOverallAmount.Enabled = true;
            txtOverallAmount.BackColor = SystemColors.ControlLightLight;

            txtDisbursement.Enabled = true;
            txtDisbursement.BackColor = SystemColors.ControlLightLight;

            txtAdditionalCV.Enabled = true;
            txtAdditionalCV.BackColor = SystemColors.ControlLightLight;

            txtUploadInvoiceDetails.Enabled = true;
            txtUploadInvoiceDetails.BackColor = SystemColors.ControlLightLight;



            //cmbTer.Enabled = true;
            //cmbTer.BackColor = SystemColors.ControlLightLight;

            //cmbDiv.Enabled = true;
            //cmbDiv.BackColor = SystemColors.ControlLightLight; 

            txtReason.Enabled = true;
            txtReason.BackColor = SystemColors.ControlLightLight;

            txtPurpose.Enabled = true;
            txtPurpose.BackColor = SystemColors.ControlLightLight;

            dgv_InvoiceDetails.Enabled = true;
            dgvWithHoldingTaxComputation.Enabled = true;

            cmbATC.Enabled = true;
            cmbATC.BackColor = SystemColors.ControlLightLight;

            MakeInvoice_btnShowDetail.Enabled = true;
            MakeInvoice_ShowNote.Enabled = true;
            MakeInvoice_HideNote.Enabled = true;
            MakeInvoice_btnNote.Enabled = true;
        }

        public void DisableControls()
        {
            //txtInvoiceNo.Enabled = false;
            //txtInvoiceNo.BackColor = SystemColors.ControlLight;
            cmbInvoiceType.Enabled = false;
            cmbInvoiceType.BackColor = SystemColors.ControlLight;

            txtRefNo.Enabled = false;
            txtRefNo.BackColor = SystemColors.ControlLight;

            cmbClassID.Enabled = false;
            cmbClassID.BackColor = SystemColors.ControlLight;

            txtvendorname.Enabled = false;
            txtvendorname.BackColor = SystemColors.ControlLight;

            txtDepartment.Enabled = false;
            txtDepartment.BackColor = SystemColors.ControlLight;

            //txtStatus.Enabled = false;
            //txtStatus.BackColor = SystemColors.ControlLight;

            dtpInvoiceDate.Enabled = false;
            dtpInvoiceDate.CalendarTitleBackColor = SystemColors.ControlLight;

            cmbTypeOfPayment.Enabled = false;
            cmbTypeOfPayment.BackColor = SystemColors.ControlLight;

            cmbBank.Enabled = false;
            cmbBank.BackColor = SystemColors.ControlLight;

            txtOverallAmount.Enabled = false;
            txtOverallAmount.BackColor = SystemColors.ControlLight;

            txtDisbursement.Enabled = false;
            txtDisbursement.BackColor = SystemColors.ControlLight;

            txtAdditionalCV.Enabled = false;
            txtAdditionalCV.BackColor = SystemColors.ControlLight;

            txtUploadInvoiceDetails.Enabled = false;
            txtUploadInvoiceDetails.BackColor = SystemColors.ControlLight;

            //cmbTer.Enabled = false;
            //cmbTer.BackColor = SystemColors.ControlLight;

            //cmbDiv.Enabled = false;
            //cmbDiv.BackColor = SystemColors.ControlLight;

            txtReason.Enabled = false;
            txtReason.BackColor = SystemColors.ControlLight;

            txtPurpose.Enabled = false;
            txtPurpose.BackColor = SystemColors.ControlLight;

            dgv_InvoiceDetails.Enabled = false;
            dgvWithHoldingTaxComputation.Enabled = false;

            cmbATC.Enabled = false;
            cmbATC.BackColor = SystemColors.ControlLight;

            MakeInvoice_btnShowDetail.Enabled = false;
            MakeInvoice_ShowNote.Enabled = false;
            MakeInvoice_HideNote.Enabled = false;

            MakeInvoice_btnNote.Enabled = false;

        }

        private void StartingState()
        {
            _isEdit = false;
            _isNew = false;
            _isLookUp = false;

            _Utility.Clear(tab_MakeInvoice);
            btn_MakeInvoiceAdd.Enabled = true;
            btn_MakeInvoiceEdit.Enabled = false;
            btn_MakeInvoiceDelete.Enabled = false;
            btn_MakeInvoiceSave.Enabled = false;
            btn_MakeInvoiceRefresh.Enabled = false;
            btn_MakeInvoiceLookUp.Enabled = true;
            btn_MakeInvoiceClear.Enabled = false;
            pnlBU_BackDate.Visible = false;

            txtDepartment.Text = GlobalVar.TblEmployee.DeptCode;
            DisableControls();
            ////PanelAnimation.HideAnimation(pnl_AddInvoice); 
            PanelAnimation.HideAnimation(pnl_LookUpApprovedRequest);
            ActiveControl = null;
            _Utility.GetStartDateEndDate(ref Posting_dtpStartDate, ref Posting_dtpEndDate);
            _Utility.GetStartDateEndDate(ref InvoiceTransStat_dtpStartDate, ref InvoiceTransStat_dtpEndDate);
            _Utility.GetStartDateEndDate(ref TaxListing_dtpStartDate, ref TaxListing_dtpEndDate);
            _Utility.GetStartDateEndDate(ref BU_dtpStartDate, ref BU_dtpEndDate);
            BU_dtpAPVDate.Value = DateTime.Now;

            dgv_InvoiceDetails.Columns[9].DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            this.dgv_InvoiceDetails.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            this.dgv_InvoiceDetails.Columns[9].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            Posting_dtpPostingDate.Value = DateTime.Now;

            VoidAPV_cmbUser.SelectedIndex = 0;
            VoidAPV_dtpStartDate.Value = DateTime.Now;
            VoidAPV_dtpEndDate.Value = DateTime.Now;
            VoidAPV_cmbStatus.SelectedIndex = 0;

            lbl_APVCreatedBy.Text = "";
            //dgv_InvoiceDetails.Columns[9].Width = 400;
        }

        private void ComputeDebitCredit(DataGridView _dgv, Label _debit, Label _credit, Label _rows, Label _tax)
        {
            Decimal _totaldeb = 0;
            Decimal _totalcre = 0;
            Decimal _totalTax = 0;
            int _TotalRows = 0;
            bool _Count = false;

            foreach (DataGridViewRow _row in _dgv.Rows)
            {
                _Count = false;
                foreach (DataGridViewCell _cell in _row.Cells)
                {
                    if (_cell.Visible == true)
                    {
                        if (_cell.Value == null)
                        {
                            continue;
                        }
                        _Count = true;
                        switch (_cell.OwningColumn.HeaderText)
                        {
                            case "Debit":
                                if (_cell.Value == null)
                                {
                                    continue;
                                }
                                if (!string.IsNullOrEmpty(_cell.Value.ToString()))
                                {
                                    _totaldeb += Convert.ToDecimal(_cell.Value);
                                    ;
                                }
                                break;


                            case "Credit":
                                if (!string.IsNullOrEmpty(_cell.Value.ToString()))
                                {
                                    _totalcre += Convert.ToDecimal(_cell.Value);
                                }
                                break;

                            case "Tax":
                                if (!string.IsNullOrEmpty(_cell.Value.ToString()))
                                {
                                    _totalTax += Convert.ToDecimal(_cell.Value);
                                }
                                break;
                        }
                    }
                }
                if (_Count)
                {
                    _TotalRows++;
                }
            }

            _debit.Text = _totaldeb.ToString("N");
            _credit.Text = _totalcre.ToString("N");
            _rows.Text = _TotalRows.ToString();//_dgv.RowCount.ToString();
            _tax.Text = _totalTax.ToString("N");

            _dgv.ClearSelection();
        }

        #endregion

        #region DataGrid Actions

        private void dgvWithHoldingTaxComputation_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) { return; }
            if (dgvWithHoldingTaxComputation.SelectedRows.Count > 0)
            {
                DataGridViewRow rw = (DataGridViewRow)dgvWithHoldingTaxComputation.Rows[e.RowIndex];
                _SelectedTax = rw.Index;
                _SelectedATC = dgvWithHoldingTaxComputation.SelectedRows[0].Cells[1].Value.ToString();
                _SelectedATC = _SelectedATC.Substring(_SelectedATC.LastIndexOf('=') + 1);
            }
        }

        private void dgvWithHoldingTaxComputation_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.Control.KeyPress -= new KeyPressEventHandler(Amount_KeyPress);
            e.Control.Leave -= new EventHandler(Amount_Leave);
            if (dgvWithHoldingTaxComputation.CurrentCell.ColumnIndex == 2) //Desired Column
            {
                txtBaseAmount = e.Control as TextBox;

                if (txtBaseAmount != null)
                {
                    txtBaseAmount.KeyPress += new KeyPressEventHandler(Amount_KeyPress);
                    txtBaseAmount.Leave += new EventHandler(Amount_Leave);
                }
            }
        }

        private void dgv_InvoiceDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            //if (dgv_InvoiceDetails.Rows.Count > 1)
            //{
            DataGridViewRow _DgvRow = dgv_InvoiceDetails.Rows[e.RowIndex];

            if (_DgvRow.Cells["Dept"].Value != null)
            {
                foreach (qryGetInvoiceRefCOA item in _qryGetInvoiceRefCOA)
                {
                    if (_DgvRow.Cells["Dept"].Value.ToString() == item.DeptAcctCode)
                    {
                        _DgvRow.Cells["Dept"].Value = item.DepartmentCode;
                    }
                }
            }


            Label tax = new Label();
            //ComputeDebitCredit(dgv_InvoiceDetails, lblTotalDebit, lblTotalCredit, lblTotalRowCount, tax);

            lblTotalRowCount.Text = Convert.ToString(dgv_InvoiceDetails.Rows.Count - 1);
            ShowBtn_PopUpGrid();
            //if (_TblInvoiceHdr != null)
            //{
            //if (cmbClassID.Text != "CSP")
            //{
            //lblTotalCredit.Text = _Utility.DgvComputeTotal(ref dgv_InvoiceDetails, "Credit").ToString("N2");
            //lblTotalDebit.Text = _Utility.DgvComputeTotal(ref dgv_InvoiceDetails, "Debit").ToString("N2");
            //}
            //}
        }

        private void ShowBtn_PopUpGrid()
        {
            if (dgv_InvoiceDetails.Rows.Count > 5)
            {
                MakeInvoice_btnShowDetail.Visible = true;
            }
        }

        private void Hide_PopUpGrid()
        {
            if (dgv_InvoiceDetails.Rows.Count <= 5)
            {
                MakeInvoice_btnShowDetail.Visible = false;
            }
        }

        private void dgvWithHoldingTaxComputation_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            Label InvDet = new Label(); Label Deb = new Label(); Label Cre = new Label();
            ComputeDebitCredit(dgvWithHoldingTaxComputation, InvDet, Deb, Cre, lblTotalTax);
            dgvWithHoldingTaxComputation.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgvWithHoldingTaxComputation.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgvWithHoldingTaxComputation.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgvWithHoldingTaxComputation.Columns[3].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            //datagrid has calculated it's widths so we can store them
            for (int i = 0; i < dgvWithHoldingTaxComputation.Columns.Count; i++)
            {
                //store autosized widths
                int colw = dgvWithHoldingTaxComputation.Columns[i].Width;
                //remove autosizing
                dgvWithHoldingTaxComputation.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                //set width to calculated by autosize
                dgvWithHoldingTaxComputation.Columns[i].Width = colw;
            }
        }

        #endregion

        #region Properties

        public IList<RefInvoiceType> RefInvoiceType
        {
            set
            {
                cmbInvoiceType.DataSource = value;
                cmbInvoiceType.ValueMember = "InvoiceID";
                cmbInvoiceType.DisplayMember = "InvoiceDesc";
            }
        }

        public IList<RefPaymentRequestType> RefPaymentRequestType
        {
            set
            {
                value = value.OrderBy(x => x.RequestDesc).ToList();
                _isAdded = true;
                cmbClassID.DisplayMember = "RequestDesc";
                cmbClassID.ValueMember = "RequestType";
                cmbClassID.DataSource = value.Select(a => new
                {
                    RequestType = a.RequestType,
                    RequestDesc = a.RequestDesc
                }).ToList();//_source;

                MakeInvoice_cmbClassID.DisplayMember = "RequestDesc";
                MakeInvoice_cmbClassID.ValueMember = "RequestType";
                MakeInvoice_cmbClassID.DataSource = value.Select(a => new
                {
                    RequestType = a.RequestType,
                    RequestDesc = a.RequestDesc
                }).ToList();

                BU_cmbClassID.DisplayMember = "RequestDesc";
                BU_cmbClassID.ValueMember = "RequestType";
                BU_cmbClassID.DataSource = value.Select(a => new
                {
                    RequestType = a.RequestType,
                    RequestDesc = a.RequestDesc
                }).ToList();

                List<RefPaymentRequestType> _OrderedList = new List<RefPaymentRequestType>();
                RefPaymentRequestType _RefPaymentRequestType = new RefPaymentRequestType();
                _RefPaymentRequestType.RequestDesc = "ALL";
                _RefPaymentRequestType.RequestType = 0;
                _OrderedList.Add(_RefPaymentRequestType);
                _OrderedList.AddRange(value);

                InvoiceTransStat_SearchUserAndcmbClassID.DisplayMember = "RequestDesc";
                InvoiceTransStat_SearchUserAndcmbClassID.ValueMember = "RequestType";
                InvoiceTransStat_SearchUserAndcmbClassID.DataSource = _OrderedList.Select(a => new
                {
                    RequestType = a.RequestType,
                    RequestDesc = a.RequestDesc
                }).ToList();

                Posting_cmbUserAndClassID.DisplayMember = "RequestDesc";
                Posting_cmbUserAndClassID.ValueMember = "RequestType";
                Posting_cmbUserAndClassID.DataSource = _OrderedList.Select(a => new
                {
                    RequestType = a.RequestType,
                    RequestDesc = a.RequestDesc
                }).ToList();

                VoidAPV_cmbClassID.DisplayMember = "RequestDesc";
                VoidAPV_cmbClassID.ValueMember = "RequestType";
                VoidAPV_cmbClassID.DataSource = _OrderedList.Select(a => new
                {
                    RequestType = a.RequestType,
                    RequestDesc = a.RequestDesc
                }).ToList();

                Posting_cmbUserAndClassID.DisplayMember = "RequestDesc";
                Posting_cmbUserAndClassID.ValueMember = "RequestType";
                Posting_cmbUserAndClassID.DataSource = _OrderedList.Select(a => new
                {
                    RequestType = a.RequestType,
                    RequestDesc = a.RequestDesc
                }).ToList();

                //TaxListing_CmbClassIDList.DisplayMember = "RequestDesc";
                //TaxListing_CmbClassIDList.ValueMember = "RequestType";
                //TaxListing_CmbClassIDList.DataSource = value.Select(a => new
                //{
                //    RequestType = a.RequestType,
                //    RequestDesc = a.RequestDesc
                //}).Where(a => a.RequestType == 8 || a.RequestType == 5 || a.RequestType == 11 || a.RequestType == 12
                //|| a.RequestType == 14 || a.RequestType == 2 || a.RequestType == 18 || a.RequestType == 0).OrderBy(x => x.RequestDesc).ToList();

                _isAdded = false;
            }
        }

        public IList<qryPaymentTypeBankAccounts> qryPaymentTypeBankAccounts
        {
            set
            {
                cmbBatchUploadFP.DataSource = value;
                cmbBatchUploadFP.ValueMember = "AccountNo";
                cmbBatchUploadFP.DisplayMember = "PaymentType";

                _qryPaymentTypeBankAccounts = value;

                cmbTypeOfPayment.DataSource = value;
                cmbTypeOfPayment.ValueMember = "AccountNo";
                cmbTypeOfPayment.DisplayMember = "PaymentType";
            }
        }

        public IList<qryRequestListByRefNo> qryRequestListByRefNo
        {
            set
            {
                _qryRequestListByRefNo = value;
            }
        }

        public string PaymentRequestNo
        {
            get
            {
                return _Searched_RequestNo;
            }
            set
            {
                _Searched_RequestNo = value;
            }
        }

        public TblPaymentRequestHdr TblPaymentRequestHdr
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                _TblPaymentRequestHdr = value;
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

        public string ExcelDeptCode
        {
            get
            {
                return _ExcelDeptCode;
            }
            set
            {
                _ExcelDeptCode = value;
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

        public qryGetInvoiceInfoByRef qryGetInvoiceInfoByRef
        {
            set
            {
                txtInvoiceNo.Text = value.InvoiceNo;
                cmbInvoiceType.SelectedValue = value.InvoiceType;
                _VendorID = value.VendorID;
                cmbClassID.SelectedValue = value.RequestType;
                _SelectedClassID = cmbClassID.Text;
                txtvendorname.Text = value.VendorName;
                txtOverallAmount.Text = string.Format("{0:0#,0.##}", Convert.ToDecimal(value.AmountDue));//"PAYROLL".Contains(cmbClassID.Text.ToUpper()) ? string.Format("{0:#,0.####}", Convert.ToDecimal(value.AmountDue)) : string.Format("{0:#,0.##}", Convert.ToDecimal(value.AmountDue));
                txtAdditionalCV.Text = value.CheckName;
                txtDepartment.Text = GlobalVar.TblEmployee.DeptCode;
                _Remarks = value.Purpose;
                txtPurpose.Text = value.Purpose;
                txtReason.Text = value.Reason;
                _OriginalCheckName = value.CheckName;
                _OriginalAmountDue = value.AmountDue; //For 2 decimal display purpose if amountdue is 4 decimals 
            }
        }

        public string VendorID
        {
            get { return _VendorID; }
            set { _VendorID = value; }
        }

        public int ClassID
        {
            get { return Convert.ToInt32(cmbClassID.SelectedValue); }
        }

        //public IList<TblInvoiceDtl> TblInvoiceDtl
        //{
        //    get { throw new NotImplementedException(); }
        //    set
        //    {
        //        _TblInvoiceDtl = new List<TblInvoiceDtl>();
        //        _TblInvoiceDtl = value;
        //        //decimal _debit;
        //        //decimal _credit;

        //        dgv_InvoiceDetails.Rows.Clear();
        //        foreach (TblInvoiceDtl item in _TblInvoiceDtl)
        //        {
        //            dgv_InvoiceDetails.Rows.Add
        //            (
        //                    item.AccountCode,
        //                    item.AccountDesc,
        //                    item.TerritoryCode,
        //                    item.DivisionCode,
        //                    item.DepartmentCode,
        //                    string.Format("{0:#,0.##}", Convert.ToDecimal(item.Debit)),
        //                    string.Format("{0:#,0.##}", Convert.ToDecimal(item.Credit))
        //                //AccountCode = item.Cells[0].Value.ToString(),
        //                //AccountDesc = item.Cells[1].Value.ToString(),
        //                //TerritoryCode = item.Cells[2].Value.ToString(),
        //                //DivisionCode = item.Cells[3].Value.ToString(),
        //                //DepartmentCode = item.Cells[4].Value.ToString(),
        //                //Debit = decimal.TryParse(item.Cells[4].Value.ToString(), out _debit) ? _debit : 0,
        //                //Credit = decimal.TryParse(item.Cells[5].Value.ToString(), out _credit) ? _credit : 0, 
        //            );
        //        }
        //    }
        //}

        public decimal AmountDue
        {
            get { return Convert.ToDecimal(txtOverallAmount.Text); }
        }

        public IList<qryInvoiceVendorBankList> qryInvoiceVendorBankList
        {
            set
            {
                cmbBank.DataSource = value;

                cmbBank.ValueMember = "AccountNo";
                cmbBank.DisplayMember = "BankName";
            }
        }

        public IList<qryWithHoldingTax> qryWithHoldingTax
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                _qryWithHoldingTax = new List<qryWithHoldingTax>();
                _qryWithHoldingTax = value;
                //decimal _debit;
                //decimal _credit;

                dgvWithHoldingTaxComputation.Rows.Clear();
                foreach (qryWithHoldingTax item in _qryWithHoldingTax)
                {
                    dgvWithHoldingTaxComputation.Rows.Add
                    (
                            item.Name,
                            item.ATC,
                            string.Format("{0:#,0.00}", Convert.ToDecimal(item.BaseAmount)),
                            string.Format("{0:#,0.00}", Convert.ToDecimal(item.Tax))
                    );
                }
            }
        }

        public decimal Disbursement
        {
            set
            {
                //switch (cmbClassID.Text)
                //{
                //    case "PAYROLL":
                //        txtDisbursement.Text = string.Format("{0:0#,0.####}", Convert.ToDecimal(value)); 
                //        break;
                //    default: 
                if (_HasMoreDecimals)
                {
                    txtDisbursement.Text = value.ToString("N4");
                } //string.Format("{0:0#,0.##}", Convert.ToDecimal(value));
                else
                {
                    txtDisbursement.Text = value.ToString("N2");
                }
                //break;
                //}


            }
        }

        public IList<qryPayablesAccounts> qryPayablesAccounts
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                _qryPayablesAccounts = value;
            }
        }

        public qryAccountCodesByAccountDept qryInvoiceCOADtl
        {
            get
            {
                return _qryAccountCodesByAccountDept;
            }
            set
            {
                _qryAccountCodesByAccountDept = value;
            }
        }

        #endregion

        #region AddToGrid Buttons

        //private void btnAddInvoice_Click(object sender, EventArgs e)
        //{
        //    if (string.IsNullOrEmpty(cmbDept.Text))
        //    {
        //        return;
        //    } 
        //    _InvoicePresenter.CanInsertToGrid();

        //    if (_CanInsertToGrid)
        //    {
        //        if (string.IsNullOrEmpty(txtDebit.Text))
        //        {
        //            dgv_InvoiceDetails.Rows.Add(0, "", "New", txtAccountCode.Text, txtDesc.Text,
        //        _TerCode, _DivCode, cmbDept.SelectedValue.ToString(), 0, txtCredit.Text);
        //            _Utility.Clear(pnl_AddInvoice);
        //        }
        //        else if (string.IsNullOrEmpty(txtCredit.Text))
        //        {
        //               dgv_InvoiceDetails.Rows.Add(0, "", "New", txtAccountCode.Text, txtDesc.Text,
        //        _TerCode, _DivCode, cmbDept.SelectedValue.ToString(), txtDebit.Text, 0);
        //               _Utility.Clear(pnl_AddInvoice);
        //        }
        //        else
        //        {
        //            dgv_InvoiceDetails.Rows.Add(0, "", "New", txtAccountCode.Text, txtDesc.Text,
        //        _TerCode, _DivCode, cmbDept.SelectedValue.ToString(), txtDebit.Text, txtCredit.Text);
        //            _Utility.Clear(pnl_AddInvoice);
        //        }
        //    }
        //    //

        //    //ComputeDebitCredit(dgv_InvoiceDetails, lblTotalDebit, lblTotalCredit, lblTotalRowCount);
        //}

        #endregion

        #region TextBoxes Properties

        private void txtRefNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.F2)
            {
                //btn_MakeInvoiceLookUp_Click(sender, e); 
                SearchRequestByRefNo();
            }
        }

        private void txtLookUp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !string.IsNullOrEmpty(cmbLookUpType.Text) || e.KeyCode == Keys.F2)
            {
                MakeInvoice_btnSearchInvoice_Click(sender, e);
            }
        }

        //private void txtAddInvoiceAcc_KeyDown(object sender, KeyEventArgs e)
        //{
        //    if (e.KeyData == Keys.Enter)
        //    {
        //        if (!string.IsNullOrWhiteSpace(txtAccountCode.Text.Trim()))
        //        {
        //            string[] _List;
        //            DataTable dtbl = new DataTable();

        //            dtbl.Columns.Add(new DataColumn("Account Code", typeof(string)));
        //            dtbl.Columns.Add(new DataColumn("Description", typeof(string)));
        //            dtbl.Rows.Add("1113003", "Cash in Bank- BDO8214 Heroes Hills");

        //            frmLookUp f = new frmLookUp(dtbl, "");
        //            f.ShowDialog();

        //            if (f.Records != null)
        //            {
        //                txtAccountCode.Text = f.Records[0].ToString();
        //                txtDesc.Text = f.Records[1].ToString();
        //            }
        //        }
        //        else
        //        {
        //            Control[,] _ctrl;
        //            string _ListOfEmpties = _Utility.DetectsEmpty(_ctrl = new Control[,] 
        //        { { txtAccountCode, lblAccountCode } }, ref isEmpty);
        //            MetroMessageBox.Show(this, "Parang feelings niya sayo. EMPTY.", _ListOfEmpties + " is", 
        //         MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        }
        //    }
        //}

        private void txtVendorName_KeyDown(object sender, KeyEventArgs e)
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
                //        dgvWithHoldingTaxComputation.Rows.Add(f.Records[1].ToString(), "WC 160=2%", "4,639.86", "92.80");
                //        txtVendorName.BackColor = MetroColors.Orange;
                //        txtVendorName.ForeColor = MetroColors.White;
                //        txtOverallAmount.ReadOnly = false;
                //    }
                //}
                //else
                //{

                //}   
                btn_MakeInvoiceLookUp_Click(sender, e);
            }
        }

        #endregion

        #region Checkboxes Properties

        #endregion

        #region ComboBoxes Properties

        private void cmbClassID_Click(object sender, EventArgs e)
        {
            _isChangeClassID = true;
        }

        private void cmbClassID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_IsCmbClick)
            {

            }
        }

        #endregion

        #region Panel Properties

        private void InvoiceDetailsPanel_Resize(object sender, EventArgs e)
        {
            //lblTotal.Width = (dgv_InvoiceDetails.Columns[0].Width * 5) - (150);
            //lblTotalDebit.Width = dgv_InvoiceDetails.Columns[0].Width;
            //lblTotalCredit.Width = dgv_InvoiceDetails.Columns[0].Width;

            //lblTotalCharge.Width = dgvWithHoldingTaxComputation.Columns[0].Width * 3;
        }

        #endregion

        #region BGWorker

        private void BGInvoiceHdrLookUp_DoWork(object sender, DoWorkEventArgs e)
        {
            Cursor.Current = Cursors.WaitCursor;
            if (!string.IsNullOrEmpty(objLookUp.ToString()))
            {
                switch (objLookUp.ToString().ToUpper())
                {
                    case "CREATE BATCH UPLOAD VIA PAYMENT REQUEST BATCH":
                        {
                            _InvoicePresenter.GetPRDataForUploading();
                        }
                        break;
                    case "ROP TRANSMITTAL REPORT":
                        {
                            //_InvoicePresenter.ViewTransmittalReport();
                        }
                        break;
                    case "CSV TRANSMITTAL REPORT":
                        {
                            //_InvoicePresenter.GetCSVTransmittalReport();
                        }
                        break;
                    case "CREATE EROP":
                        {
                            _InvoicePresenter.GetNewEstoreROPList();
                        }
                        break;
                    case "CREATE CAB/ECAB/ADB":
                        {
                            _InvoicePresenter.GetNewCABList();
                        }
                        break;
                    case "CREATE USB":
                        {
                            _InvoicePresenter.GetNewUSBList();
                        }
                        break;
                    case "CREATE CSV":
                        {
                            _InvoicePresenter.GetNewCSVList();
                        }
                        break;
                    case "CREATE CSV2":
                        {
                            _InvoicePresenter.GetNewCSVFinanceList();
                        }
                        break;
                    case "CREATE ROP":
                        {
                            _InvoicePresenter.GetNewROPList();
                        }
                        break;
                    case "CREATE CSP":
                        {
                            _InvoicePresenter.GetNewCSPList();
                        }
                        break;
                    case "SEARCH UPLOADED BATCH REQUEST":
                        {
                            _InvoicePresenter.GetUploadedPaymentRequest();
                        }
                        break;
                    case "INVOICETRANSSTAT":
                        {
                            _InvoicePresenter.GetInvoiceTransStat_List_Invoice();
                        }
                        break;
                    case "SEARCH FOR POSTING":
                        {
                            _InvoicePresenter.readInvoiceListForPosting();
                        }
                        break;
                    case "INVOICE LIST BY BATCH":
                        {
                            _InvoicePresenter.readInvoiceListByBatchNo();
                        }
                        break;

                    case "BATCH INVOICE LIST":
                        {
                            _InvoicePresenter.readBatchNumbers();
                            _InvoicePresenter.readInvoiceListByBatch();
                        }
                        break;

                    case "APV NO.":
                    case "REMARKS":
                    case "CLASS ID":
                    case "USERNAME":
                    case "VENDOR NAME":
                        {
                            _SearchBy = objLookUp.ToString();
                            _InvoicePresenter.GetInvoiceList();
                            break;
                        }

                    case "REFERENCE":
                        {
                            _InvoicePresenter.GetPaymentInfoByRefNo();
                            break;
                        }

                    case "TRANSACTIONSTAT PAYEE":
                        {
                            _InvoicePresenter.SearchPayee();
                        }
                        break;

                    #region Search Tax List

                    case "TAX INVOICE LIST":
                        {
                            _InvoicePresenter.GetInvoiceTaxInfoList();
                        }
                        break;

                    #endregion

                    case "SEARCH APV PAYMENT VOID":
                        {
                            _InvoicePresenter.GetAPVListForVoid();
                        }
                        break;

                    case "COLLECT DATASOURCE":
                        {
                            _InvoicePresenter.CreateInventory();
                        }
                        break;

                    case "CREATE ESTORE PAYOUT":
                        {
                            _InvoicePresenter.CollectEstorePayoutByBatch();
                        }
                        break;

                    //case "CREATE PAYMENT TO SUPPLIER":
                    //    {
                    //        _InvoicePresenter.GetNewPaymentToSupplierList();
                    //    }
                    //    break;

                    //case "VENDORNAME":
                    //    {
                    //        _InvoicePresenter.GetVendorList();
                    //        break;
                    //    }
                    //case "SEARCHNO":
                    //    {
                    //        _InvoicePresenter.readInvoiceListForPosting();
                    //    } 
                }
            }
        }

        private void BGInvoiceHdrLookUp_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            string[,] filter = new string[,] { { } };
            int[] hide = new int[] { };
            if (objLookUp != null && !string.IsNullOrEmpty(objLookUp.ToString()))
            {
                switch (objLookUp.ToString().ToUpper())
                {
                    case "CREATE BATCH UPLOAD VIA PAYMENT REQUEST BATCH":
                        {

                            _Loading.LoadingUpdate(100, "Creating Finish");
                            objUpload = "InvoiceBatchUploadExcelFile";
                            _Loading = new frmLoading(this);
                            _Loading.Show();
                            Cursor.Current = Cursors.WaitCursor;
                            BGUpload.RunWorkerAsync();
                        }
                        break;
                    case "ROP TRANSMITTAL REPORT":
                    case "CSV TRANSMITTAL REPORT":
                        {
                            _Loading.LoadingUpdate(100, "Fetching Finish");
                        }
                        break;
                    case "CREATE USB":
                        {
                            IList<qryTotalBatches> _qryDistinctUSBBatches = new List<qryTotalBatches>();
                            _qryDistinctUSBBatches = (from ol in _qryUSBList
                                                      group ol by ol.BatchName
                                                          into grp
                                                          select new qryTotalBatches
                                                          {
                                                              BatchName = grp.Key,
                                                              TotalBatch = grp.Count(),
                                                              EndorsedDate = grp.Select(ex => ex.EndorsementDate).FirstOrDefault(),
                                                              TotalAmount = grp.Sum(ex => ex.AmountDue)
                                                          }
                                                        ).ToList();
                            _Loading.LoadingUpdate(100, "Fetching Finish");

                            frmLookUp f = new frmLookUp(_Utility.ToDataTable(_qryDistinctUSBBatches), "BatchName", "USB List");
                            f.ShowDialog();

                            if (f.Records == null)
                            {
                                return;
                            }
                            //_qryROPList = _qryROPList.Where(a => a.BatchName == f.Records[0].ToString()).ToList();
                            //BU_txtSearchUploadedBatch.Text = f.Records[0].ToString();
                            //_SelectedBatchName = f.Records[0].ToString();
                            DataTable dt = _Utility.ToDataTable<qryUSBList>(this._qryUSBList.Where(a => a.BatchName == f.Records[0].ToString()).ToList());
                            dgvBatchUploadUploading.DataSource = dt;
                            int[] HiddenFields = new int[] { 2, 3, 4, 11, 12, 13, 14 };
                            LookUpFinish(f.Records[0].ToString(), f.Records[0].ToString(), HiddenFields);
                            //_Utility.FormatDataGridView(ref dgvBatchUploadUploading, false, true, true, HiddenFields);
                            ////_Utility.AddSelectAllToDgv(dgvBatchUploadUploading, "ChkROP_Main");
                            //ComputeAmountInDgv(lblBUTotalAmount, dgvBatchUploadUploading);
                            //lblBUTotalRows.Text = dgvBatchUploadUploading.RowCount.ToString();
                            //if (dgvBatchUploadUploading.Rows.Count > 0)
                            //{
                            //    _InvoicePresenter.ViewUSBTransmittalReport();
                            //    //_SelectedBatchName = BU_txtSearchUploadedBatch.Text;
                            //    //objLookUp = "CSV TRANSMITTAL REPORT";
                            //    //_Loading = new frmLoading(this);
                            //    //_Loading.Show();
                            //    //Cursor.Current = Cursors.WaitCursor;
                            //    //BGInvoiceLookUp.RunWorkerAsync();
                            //}
                        }
                        break;
                    case "CREATE CAB/ECAB/ADB":
                        {
                            IList<qryTotalBatches> _qryDistinctCabBatches = new List<qryTotalBatches>();
                            _qryDistinctCabBatches = (from ol in _qryCABList
                                                      group ol by ol.BatchName
                                                          into grp
                                                          select new qryTotalBatches
                                                          {
                                                              BatchName = grp.Key,
                                                              TotalBatch = grp.Count(),
                                                              EndorsedDate = grp.Select(ex => ex.EndorsementDate).FirstOrDefault(),
                                                              TotalAmount = grp.Sum(ex => ex.AmountDue)
                                                          }
                                                        ).ToList();
                            _Loading.LoadingUpdate(100, "Fetching Finish");

                            frmLookUp f = new frmLookUp(_Utility.ToDataTable(_qryDistinctCabBatches), "BatchName", "CAB/ECAB List");
                            f.ShowDialog();

                            if (f.Records == null)
                            {
                                return;
                            }
                            //_qryROPList = _qryROPList.Where(a => a.BatchName == f.Records[0].ToString()).ToList();
                            //BU_txtSearchUploadedBatch.Text = f.Records[0].ToString();
                            //_SelectedBatchName = f.Records[0].ToString();
                            DataTable dt = _Utility.ToDataTable<qryCABList>(this._qryCABList.Where(a => a.BatchName == f.Records[0].ToString()).ToList());
                            dgvBatchUploadUploading.DataSource = dt;
                            int[] HiddenFields = new int[] { 2, 3, 4, 11, 12, 13, 14 };
                            LookUpFinish(f.Records[0].ToString(), f.Records[0].ToString(), HiddenFields);
                            //_Utility.FormatDataGridView(ref dgvBatchUploadUploading, false, true, true, HiddenFields);
                            //_Utility.AddSelectAllToDgv(dgvBatchUploadUploading, "ChkROP_Main");
                            //ComputeAmountInDgv(lblBUTotalAmount, dgvBatchUploadUploading);
                            //lblBUTotalRows.Text = dgvBatchUploadUploading.RowCount.ToString();
                            //if (dgvBatchUploadUploading.Rows.Count > 0)
                            //{
                            //    _InvoicePresenter.ViewCABTransmittalReport();
                            //    //_SelectedBatchName = BU_txtSearchUploadedBatch.Text;
                            //    //objLookUp = "CSV TRANSMITTAL REPORT";
                            //    //_Loading = new frmLoading(this);
                            //    //_Loading.Show();
                            //    //Cursor.Current = Cursors.WaitCursor;
                            //    //BGInvoiceLookUp.RunWorkerAsync();
                            //}
                        }
                        break;
                    case "CREATE CSV":
                    case "CREATE CSV2":
                        {
                            IList<qryTotalBatches> _qryDistinctCSVBatches = new List<qryTotalBatches>();
                            _qryDistinctCSVBatches = (from ol in _qryCSVList
                                                      group ol by ol.BatchName
                                                          into grp
                                                          select new qryTotalBatches
                                                          {
                                                              BatchName = grp.Key,
                                                              TotalBatch = grp.Count(),
                                                              EndorsedDate = grp.Select(ex => ex.EndorsementDate).FirstOrDefault(),
                                                              TotalAmount = grp.Sum(ex => ex.AmountDue)
                                                          }
                                                        ).ToList();
                            _Loading.LoadingUpdate(100, "Fetching Finish");

                            frmLookUp f = new frmLookUp(_Utility.ToDataTable(_qryDistinctCSVBatches), "BatchName", "CSV List");
                            f.ShowDialog();

                            if (f.Records == null)
                            {
                                return;
                            }
                            //_qryROPList = _qryROPList.Where(a => a.BatchName == f.Records[0].ToString()).ToList();
                            //BU_txtSearchUploadedBatch.Text = f.Records[0].ToString();
                            //_SelectedBatchName = f.Records[0].ToString();
                            DataTable dt = _Utility.ToDataTable<qryCSVList>(this._qryCSVList.Where(a => a.BatchName == f.Records[0].ToString()).ToList());
                            dgvBatchUploadUploading.DataSource = dt;
                            int[] HiddenFields = new int[] { 2, 3, 4, 11, 12, 13, 14 };
                            LookUpFinish(f.Records[0].ToString(), f.Records[0].ToString(), HiddenFields);
                            //_Utility.FormatDataGridView(ref dgvBatchUploadUploading, false, true, true,HiddenFields);
                            ////_Utility.AddSelectAllToDgv(dgvBatchUploadUploading, "ChkROP_Main");
                            //ComputeAmountInDgv(lblBUTotalAmount, dgvBatchUploadUploading);
                            //lblBUTotalRows.Text = dgvBatchUploadUploading.RowCount.ToString();

                            //if (dgvBatchUploadUploading.Rows.Count > 0)
                            //{ 
                            //    _InvoicePresenter.ViewCSVTransmittalReport();
                            //    //_SelectedBatchName = BU_txtSearchUploadedBatch.Text;
                            //    //objLookUp = "CSV TRANSMITTAL REPORT";
                            //    //_Loading = new frmLoading(this);
                            //    //_Loading.Show();
                            //    //Cursor.Current = Cursors.WaitCursor;
                            //    //BGInvoiceLookUp.RunWorkerAsync();
                            //}
                        }
                        break;

                    case "CREATE EROP":
                        {
                            IList<qryTotalBatches> _qryDistinctROPBatches = new List<qryTotalBatches>();
                            _qryDistinctROPBatches = (from ol in _qryEROPList
                                                      group ol by ol.BatchName
                                                          into grp
                                                          select new qryTotalBatches
                                                          {
                                                              BatchName = grp.Key,
                                                              TotalBatch = grp.Count(),
                                                              EndorsedDate = grp.Select(ex => ex.EndorsementDate).FirstOrDefault(),
                                                              TotalAmount = grp.Sum(ex => ex.AmountDue)
                                                          }
                                                        ).ToList();
                            _Loading.LoadingUpdate(100, "Fetching Finish");

                            frmLookUp f = new frmLookUp(_Utility.ToDataTable(_qryDistinctROPBatches), "BatchName", "EROP List");
                            f.ShowDialog();

                            if (f.Records == null)
                            {
                                return;
                            }

                            DataTable dt = _Utility.ToDataTable<qryROPList>(this._qryEROPList.Where(a => a.BatchName == f.Records[0].ToString()).ToList());
                            dgvBatchUploadUploading.DataSource = dt;
                            int[] HiddenFields = new int[] { 2, 3, 4, 11, 12, 13, 14 };
                            LookUpFinish(f.Records[0].ToString(), f.Records[0].ToString(), HiddenFields);
                        }
                        break;

                    case "CREATE ROP":
                        //case "CREATE PAYMENT TO SUPPLIER":
                        {
                            //if (_qryROPList.Count > 0)
                            //{
                            IList<qryTotalBatches> _qryDistinctROPBatches = new List<qryTotalBatches>();
                            _qryDistinctROPBatches = (from ol in _qryROPList
                                                      group ol by ol.BatchName
                                                          into grp
                                                          select new qryTotalBatches
                                                          {
                                                              BatchName = grp.Key,
                                                              TotalBatch = grp.Count(),
                                                              EndorsedDate = grp.Select(ex => ex.EndorsementDate).FirstOrDefault(),
                                                              TotalAmount = grp.Sum(ex => ex.AmountDue)
                                                          }
                                                        ).ToList();
                            _Loading.LoadingUpdate(100, "Fetching Finish");

                            frmLookUp f = new frmLookUp(_Utility.ToDataTable(_qryDistinctROPBatches), "BatchName", "ROP List");
                            f.ShowDialog();

                            if (f.Records == null)
                            {
                                return;
                            }
                            ////_qryROPList = _qryROPList.Where(a => a.BatchName == f.Records[0].ToString()).ToList();
                            //BU_txtSearchUploadedBatch.Text = f.Records[0].ToString();
                            //_SelectedBatchName = f.Records[0].ToString();
                            DataTable dt = _Utility.ToDataTable<qryROPList>(this._qryROPList.Where(a => a.BatchName == f.Records[0].ToString()).ToList());
                            dgvBatchUploadUploading.DataSource = dt;
                            int[] HiddenFields = new int[] { 2, 3, 4, 11, 12, 13, 14 };
                            LookUpFinish(f.Records[0].ToString(), f.Records[0].ToString(), HiddenFields);
                            //_Utility.FormatDataGridView(ref dgvBatchUploadUploading, false, true, true,HiddenFields);
                            //_Utility.AddSelectAllToDgv(dgvBatchUploadUploading, "ChkROP_Main");
                            //ComputeAmountInDgv(lblBUTotalAmount, dgvBatchUploadUploading);
                            //lblBUTotalRows.Text = dgvBatchUploadUploading.RowCount.ToString();

                            //if (dgvBatchUploadUploading.Rows.Count > 0)
                            //{ 
                            //    _InvoicePresenter.ViewROPTransmittalReport();
                            //    //_SelectedBatchName = BU_txtSearchUploadedBatch.Text;
                            //    //objLookUp = "ROP TRANSMITTAL REPORT";
                            //    //_Loading = new frmLoading(this);
                            //    //_Loading.Show();
                            //    //Cursor.Current = Cursors.WaitCursor;
                            //    //BGInvoiceLookUp.RunWorkerAsync();
                            //}
                            //}
                        }
                        break;

                    case "CREATE CSP":
                        {
                            //if (_qryCSPList.Count > 0)
                            //{
                            DataTable dt = _Utility.ToDataTable<qryCSPList>(this._qryCSPList);
                            dgvBatchUploadUploading.DataSource = dt;
                            int[] HiddenFields = new int[] { };
                            string BillingNo = BU_txtSearchUploadedBatch.Text.ToUpper();
                            _Utility.FormatDataGridView(ref dgvBatchUploadUploading, true, true, true);
                            _Utility.AddSelectAllToDgv(dgvBatchUploadUploading, "ChkCSP_Main");
                            ComputeAmountInDgv(lblBUTotalAmount, dgvBatchUploadUploading);
                            lblBUTotalRows.Text = dgvBatchUploadUploading.RowCount.ToString();
                            if (BU_txtSearchUploadedBatch.Text.ToUpper().Contains("_"))
                            {
                                BillingNo = BU_txtSearchUploadedBatch.Text.ToUpper().Substring(0, BU_txtSearchUploadedBatch.Text.ToUpper().IndexOf("_") - 1);
                            }
                            LookUpFinish(BU_txtSearchUploadedBatch.Text.ToUpper(), BillingNo, HiddenFields);

                            //} 
                            _Loading.LoadingUpdate(100, "Fetching Finish");
                        }
                        break;
                    case "SEARCH UPLOADED BATCH REQUEST":
                        {
                            _Loading.LoadingUpdate(100, "Finish");
                            frmLookUp f = new frmLookUp(_Utility.ToDataTable(_TblUploadedPRBatch_List), "PR_Batch_FileName", "Look Up Uploaded Request");
                            f.ShowDialog();

                            if (f.Records == null)
                            {
                                return;
                            }
                            BU_txtSearchUploadedBatch.Text = f.Records[0].ToString().TrimStart().TrimEnd();
                            _UploadedRequestFileName = f.Records[0].ToString().TrimStart().TrimEnd();
                            _PaymentType = GetPaymentID(cmbBatchUploadFP.Text.Substring(0, cmbBatchUploadFP.Text.IndexOf("-")).TrimEnd());
                            _AccountNo = cmbBatchUploadFP.SelectedValue.ToString();
                            objLookUp = "CREATE BATCH UPLOAD VIA PAYMENT REQUEST BATCH";
                            _Loading = new frmLoading(this);
                            _Loading.Show();
                            Cursor.Current = Cursors.WaitCursor;
                            BGInvoiceLookUp.RunWorkerAsync();
                        }
                        break;
                    case "INVOICETRANSSTAT":
                        {
                            InvoiceTransStat_dgvList.Show();
                            InvoiceTransStat_lblTotal.Text = "0";

                            //if (InvoiceTransStat_cmbVendor.SelectedValue == null)
                            //{
                            //    return;
                            //}

                            DataTable dt = _Utility.ToDataTable<qryInvoice_TransStat>(this._qryInvoice_TransStat);
                            InvoiceTransStat_dgvList.DataSource = dt;
                            InvoiceTransStat_lblTotal.Text = string.Format("{0:0#,0.##}",
                                Convert.ToDecimal(_qryInvoice_TransStat.Sum(a => a.AmountDue).ToString()));
                            _Loading.LoadingUpdate(100, "Finish");
                        }
                        break;
                    case "SEARCH FOR POSTING":
                        {
                            dgv_InvoicePosting.Show();
                            lblTotalChecked.Text = "0";
                            lblTotalInvoice.Text = "0";


                            DataTable dt = _Utility.ToDataTable<qryPostingInvoiceList>(this._qryPostingInvoiceList);
                            dgv_InvoicePosting.DataSource = dt;
                            int[] HiddenFields = new int[] { 9 };
                            //    _Utility.FormatDataGridView(ref dgv_InvoicePosting, true, true, true, HiddenFields);
                            //}
                            //else
                            //{
                            _Utility.FormatDataGridView(ref dgv_InvoicePosting, true, true, true, HiddenFields);
                            //}

                            _Utility.AddSelectAllToDgv(dgv_InvoicePosting, "ChkInvoicePosting_Main");
                            if (_qryPostingInvoiceList.Count > 0)
                            {
                                metroLabel29.Visible = true;
                                Posting_txtSearchGrid.Visible = true;
                            }
                            _Loading.LoadingUpdate(100, "Finish");
                        }
                        break;
                    case "INVOICE LIST BY BATCH":
                        {
                            //frmLookUp f = new frmLookUp(_Utility.ToDataTable<qryInvoiceList>(_qryInvoiceList), "",  _SelectedInvoiceParameter + " Batch Invoice List.");
                            //f.ShowDialog();
                            Control[,] _Ctrls;

                            DataGridView dgv = new DataGridView();
                            //dgv.DataSource = _Utility.ToDataTable<qryInvoiceList>(_qryInvoiceList.ToList());
                            dgv.DataSource = _qryPostingInvoiceList;
                            dgv.Dock = DockStyle.Top;
                            dgv.AutoGenerateColumns = true;
                            dgv.RowHeadersVisible = false;
                            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                            dgv.AllowUserToResizeColumns = true;
                            dgv.AllowUserToAddRows = false;
                            dgv.AllowUserToDeleteRows = false;
                            dgv.AllowUserToResizeRows = false;
                            dgv.ReadOnly = true;
                            dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;
                            dgv.BorderStyle = BorderStyle.None;
                            dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;
                            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
                            dgv.MultiSelect = false;
                            dgv.ScrollBars = ScrollBars.Both;

                            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 224, 192);
                            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(55, 55, 55);
                            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
                            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 119, 53);
                            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
                            dgv.DefaultCellStyle.BackColor = SystemColors.Window;
                            dgv.DefaultCellStyle.Font = new Font("Century Gothic", 9, FontStyle.Regular);
                            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(55, 55, 55);
                            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 192, 128);
                            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(55, 55, 55);
                            dgv.GridColor = SystemColors.ControlDark;

                            Panel pnlBottom = new Panel();
                            Label lblTotalAmount = new Label();

                            pnlBottom.Dock = DockStyle.Bottom;
                            pnlBottom.Height = 50;

                            lblTotalAmount.Font = new Font("Century Gothic", 11, FontStyle.Regular);
                            lblTotalAmount.Dock = DockStyle.Left;
                            lblTotalAmount.AutoSize = true;
                            lblTotalAmount.Text = "Total Record: " + _qryPostingInvoiceList.Count + "\nTotal Amount: " + _qryPostingInvoiceList.Sum(Amount => Amount.Disbursement).ToString("#,##0.00"); ;

                            pnlBottom.Controls.Add(lblTotalAmount);

                            _Ctrls = new Control[,] { { dgv, pnlBottom } };

                            frmShowDialogBox _ShowDialogBox = new frmShowDialogBox("Invoice List By Batch", ref _Ctrls, false);
                            _ShowDialogBox.ShowDialog();
                            objLookUp = null;
                        }

                        break;

                    case "APV NO.":
                    case "REMARKS":
                    case "CLASS ID":
                    case "USERNAME":
                    case "VENDOR NAME":
                        {
                            GetInvoiceInfo(filter, hide);
                            _InvoicePresenter.GetEndorsedDate();
                            break;
                        }

                    case "REFERENCE":
                        {
                            switch (_SelectedClassID.ToUpper())
                            {
                                case "PAYROLL":
                                    ShowPayrollInfo();
                                    break;
                                default:
                                    GetInvoiceInfoByRefNo(filter, hide);
                                    break;
                            }
                            _Loading.LoadingUpdate(100, "Fetching Complete!");
                            break;
                        }

                    #region Search Tax List
                    case "TAX INVOICE LIST":
                        {
                            ShowTaxInvoiceList();
                        }
                        break;
                    #endregion

                    case "TRANSACTIONSTAT PAYEE":
                        {
                            frmLookUp f = new frmLookUp(_Utility.ToDatable_ByListString(_InvoiceTransStat_PayeeList, "PayeeName"), "PayeeName", "Look Up Payee");
                            f.ShowDialog();

                            if (f.Records == null)
                            {
                                return;
                            }
                            InvoiceTransStat_txtPayee.Text = f.Records[0].ToString().TrimStart();
                        }
                        break;

                    case "SEARCH APV PAYMENT VOID":
                        {
                            DataTable dt = _Utility.ToDataTable<qryVoidAPV>(this._qryVoidAPV);
                            VoidAPV_dgvList.DataSource = dt;
                            _Utility.FormatDataGridView(ref VoidAPV_dgvList, true, true, true);
                            _Utility.AddSelectAllToDgv(VoidAPV_dgvList, "ChkVoidAPV_Main");
                            _Loading.LoadingUpdate(100, "Fetching Finish");
                        }
                        break;

                    case "COLLECT DATASOURCE":
                    case "CREATE ESTORE PAYOUT":
                        {
                            IList<qryTotalBatches> _qryTotalBatches = new List<qryTotalBatches>();
                            _qryTotalBatches = (from ol in _qryBatchLoaderContents
                                                group ol by ol.BatchName
                                                    into grp
                                                    select new qryTotalBatches
                                                    {
                                                        BatchName = grp.Key,
                                                        TotalBatch = grp.Count(),
                                                        EndorsedDate = grp.Select(ex => ex.EndorsedDate).FirstOrDefault(),
                                                        TotalAmount = grp.Sum(ex => ex.DEBIT_AMOUNT + ex.DEBIT_INPUT)
                                                    }
                                                        ).ToList();
                            _Loading.LoadingUpdate(100, "Fetching Finish");

                            frmLookUp f = new frmLookUp(_Utility.ToDataTable(_qryTotalBatches), "BatchName", _qryBatchLoaderContents.Select(x => x.Class_ID).FirstOrDefault() + " List");
                            f.ShowDialog();

                            if (f.Records == null)
                            {
                                return;
                            }

                            DataTable dt = _Utility.ToDataTable<qryBatchLoaderContents>(this._qryBatchLoaderContents.Where(a => a.BatchName == f.Records[0].ToString()).ToList());
                            dgvBatchUploadUploading.DataSource = dt;
                            int[] HiddenFields = new int[] { 1, 3, 5, 6, 7, 8, 9, 11, 12, 15, 16, 17, 18, 19, 20, 23, 24, 25 };
                            LookUpFinish(f.Records[0].ToString(), f.Records[0].ToString(), HiddenFields);
                        }
                        break;

                }
            }
            Cursor.Current = Cursors.Default;
        }

        #endregion

        private void LookUpFinish(string SearchUploaded, string SelectedBatchName, int[] HiddenFields)
        {
            BU_txtSearchUploadedBatch.Text = SearchUploaded;
            _SelectedBatchName = SelectedBatchName;
            //DataTable dt = _Utility.ToDataTable<T>(this._qryCSVList.Where(a => a.BatchName == f.Records[0].ToString()).ToList());
            //dgvBatchUploadUploading.DataSource = dt;
            //int[] HiddenFields = new int[] { 2, 3, 4, 11, 12, 13, 14 };
            _Utility.FormatDataGridView(ref dgvBatchUploadUploading, false, true, true, HiddenFields);
            //_Utility.AddSelectAllToDgv(dgvBatchUploadUploading, "ChkROP_Main");
            ComputeAmountInDgv(lblBUTotalAmount, dgvBatchUploadUploading);
            lblBUTotalRows.Text = dgvBatchUploadUploading.RowCount.ToString();
            _SelectedClassID = BU_cmbClassID.Text.ToUpper();
            if (dgvBatchUploadUploading.Rows.Count > 0)
            {
                switch (BU_cmbClassID.Text.ToUpper())
                {
                    case "ROP":
                    case "EROP":
                        _InvoicePresenter.ViewROPTransmittalReport();
                        break;

                    case "CSV":
                    case "CSV2":
                        _InvoicePresenter.ViewCSVTransmittalReport();
                        break;

                    case "CAB/ECAB/ADB":
                        _InvoicePresenter.ViewCABTransmittalReport();
                        break;

                    case "USB":
                        _InvoicePresenter.ViewUSBTransmittalReport();
                        break;

                    case "INVENTORY":
                        _InvoicePresenter.ViewLocalOutsourcedCasketReport();
                        break;

                    case "ESTORE PAYOUT":
                        _InvoicePresenter.ViewTransmittalReport();
                        break;

                    case "CSP":
                        _InvoicePresenter.ViewCSPTransmittalReport();
                        break;
                }
                //_SelectedBatchName = BU_txtSearchUploadedBatch.Text;
                //objLookUp = "CSV TRANSMITTAL REPORT";
                //_Loading = new frmLoading(this);
                //_Loading.Show();
                //Cursor.Current = Cursors.WaitCursor;
                //BGInvoiceLookUp.RunWorkerAsync();
            }
        }

        #region ToolStrip

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            dgv_InvoicePosting.Rows.Clear();
            dgv_InvoicePosting.Refresh();
        }

        #endregion

        #region Events Handlers

        private void Amount_KeyPress(object sender, KeyPressEventArgs e)
        {
            _Utility.ValidateKeyPress(ref e, Utility.State.Float, (sender as TextBox));
        }

        private void Amount_Leave(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtBaseAmount.Text))
            {
                DataGridViewRow rowIndex = (DataGridViewRow)dgvWithHoldingTaxComputation.Rows[_SelectedTax];

                decimal BaseAmnt = Convert.ToDecimal(txtBaseAmount.Text);
                decimal Ans = BaseAmnt * Convert.ToDecimal(_SelectedATC);
                rowIndex.Cells["Tax"].Value = string.Format("{0:#,0.00}", Convert.ToDecimal(Ans));
                lblTotalTax.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(Ans));
            }
            else
            {
                txtBaseAmount.Text = "0.00";
            }
        }

        #endregion

        public IList<TblChartOfAccounts> TblChartOfAccounts
        {
            set
            {
                _TblChartOfAccounts = value;
            }
        }

        //private void txtAccountCode_TextChanged(object sender, EventArgs e)
        //{
        //    if (objLookUp == null)
        //    { return;}

        //    if (objLookUp.ToString() == "AccountCode")
        //    {
        //        if (!string.IsNullOrEmpty(txtAccountCode.Text))
        //        {
        //            GetCompleteDetails(_TblChartOfAccounts.Where(a => a.AccountCode.ToUpper().Contains(txtAccountCode.Text.ToUpper())).ToList());
        //        }
        //        else
        //        {
        //            txtDesc.Text = "";
        //        }
        //    }
        //}

        //private void txtDesc_TextChanged(object sender, EventArgs e)
        //{
        //    if (objLookUp == null)
        //    { return; }

        //    if (objLookUp.ToString() == "AccountDesc")
        //    {
        //        if (!string.IsNullOrEmpty(txtDesc.Text))
        //        {
        //            GetCompleteDetails(_TblChartOfAccounts.Where(a => a.AccountDesc.ToUpper().Contains(txtDesc.Text.ToUpper())).ToList());
        //        }
        //        else
        //        {
        //            txtAccountCode.Text = "";
        //        }
        //    } 
        //}

        //private void GetBranchCodes(IList<qryGetInvoiceRefCOA> qryGetInvoiceRefCOA)
        //{
        //    foreach (qryGetInvoiceRefCOA item in qryGetInvoiceRefCOA)
        //    {

        //    }
        //}

        private string GetCompleteDetails(IList<TblChartOfAccounts> TblChartOfAccounts)
        {
            string Result = string.Empty;
            foreach (TblChartOfAccounts _Accounts in TblChartOfAccounts)
            {
                switch (objLookUp.ToString())
                {
                    case "AccountCode":
                        Result = _Accounts.AccountDesc;
                        break;

                    case "AccountDesc":
                        Result = _Accounts.AccountCode;
                        break;
                }
            }
            return Result;
        }

        //private void txtAddInvoiceDbt_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    _Utility.ValidateKeyPress(ref e, Utility.State.Float, txtDebit);
        //}

        //private void txtAddInvoiceCrdt_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    _Utility.ValidateKeyPress(ref e, Utility.State.Float, txtCredit);
        //}

        //private void txtAddInvoiceDbt_Enter(object sender, EventArgs e)
        //{
        //    if (!string.IsNullOrEmpty(txtDebit.Text))
        //    {
        //        txtDebit.Text = string.Format("{0:0.####}", Convert.ToDecimal(txtDebit.Text));
        //    }
        //}

        //private void txtAddInvoiceCrdt_Enter(object sender, EventArgs e)
        //{
        //    if (!string.IsNullOrEmpty(txtCredit.Text))
        //    {
        //        txtCredit.Text = string.Format("{0:0.####}", Convert.ToDecimal(txtCredit.Text));
        //    } 
        //}

        //private void txtAddInvoiceDbt_Leave(object sender, EventArgs e)
        //{
        //    if (txtDebit.Text.Trim().Length == 0)
        //    {
        //        return;
        //    }
        //    txtDebit.Text = string.Format("{0:#,0.####}", Convert.ToDecimal(txtDebit.Text));
        //}

        ////private void txtAddInvoiceCrdt_Leave(object sender, EventArgs e)
        ////{
        ////    if (txtCredit.Text.Trim().Length == 0)
        ////    {
        ////        return;
        ////    }
        ////    txtCredit.Text = string.Format("{0:#,0.####}", Convert.ToDecimal(txtCredit.Text));
        ////}

        public IList<qryGetInvoiceRefCOA> qryGetInvoiceRefCOA
        {
            set
            {
                //_isAdded = true;
                _qryGetInvoiceRefCOA = value;
                //cmbDept.DataSource = value;
                //cmbDept.ValueMember = "DeptAcctCode";
                //cmbDept.DisplayMember = "DepartmentDesc";

                //cmbDiv.DataSource = value;
                //cmbDiv.ValueMember = "DivisionAcctCode";
                //cmbDiv.DisplayMember = "DivisionDesc";

                //cmbTer.DataSource = value;
                //cmbTer.ValueMember = "TerritoryAcctCode";
                //cmbTer.DisplayMember = "TerritoryDesc";
                //_isAdded = false;
            }
        }

        //private void cmbDept_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    //if (!_isAdded)
        //    //{
        //    //    cmbDiv.SelectedIndex = cmbDept.SelectedIndex;
        //    //    cmbTer.SelectedIndex = cmbDept.SelectedIndex;
        //    //}

        //    if (cmbDept.SelectedIndex > -1)
        //    {
        //        foreach (qryGetInvoiceRefCOA item in _qryGetInvoiceRefCOA)
        //        {
        //            if (cmbDept.Text == item.DepartmentDesc)
        //            {
        //                txtDivision.Text = item.DepartmentDesc;
        //                txtTerritory.Text = item.TerritoryDesc;
        //                _DivCode = item.DivisionAcctCode;
        //                _TerCode = item.TerritoryAcctCode;
        //            }
        //        }
        //    }
        //}

        //private void txtAccountCode_KeyPress(object sender, KeyPressEventArgs e)
        //{
        //    _Utility.ValidateKeyPress(ref e, Utility.State.Float, txtAccountCode);
        //}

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

        public qryGridInvoiceDtl qryGridInvoiceDetails
        {
            get
            {
                decimal Debit;
                decimal Credit;

                this._qryGridInvoiceDetails = new qryGridInvoiceDtl()
                {
                    //AccountCode = txtAccountCode.Text ,
                    //AccountDesc = txtDesc.Text,
                    //DepartmentCode = cmbDept.SelectedValue.ToString(),
                    //DivisionCode = _DivCode,
                    //TerritoryCode = _TerCode,
                    //Debit = decimal.TryParse(txtDebit.Text, out Debit) ? Debit : 0,
                    //Credit = decimal.TryParse(txtCredit.Text, out Credit) ? Credit : 0
                };
                return _qryGridInvoiceDetails;
            }
        }

        public TblInvoiceHdr TblInvoiceHdr
        {
            get
            {
                decimal OverAllAmount;
                decimal Disbursement;

                int PaymentInfoID = 0;
                _SelectedClassID = cmbClassID.Text;
                if (!string.IsNullOrEmpty(cmbTypeOfPayment.Text))
                {
                    PaymentInfoID = GetPaymentID(cmbTypeOfPayment.Text.Substring(0, cmbTypeOfPayment.Text.IndexOf("-")).TrimEnd());
                }
                string AccountNumber = GetAccountNumber();
                string VendorBankAcctNo = string.Empty;
                if (cmbBank.SelectedValue == null)
                {
                    VendorBankAcctNo = "";
                }
                else
                {
                    VendorBankAcctNo = cmbBank.SelectedValue.ToString();
                }
                this._TblInvoiceHdr = new TblInvoiceHdr()
                {
                    InvoiceNo = txtInvoiceNo.Text,
                    InvoiceDate = dtpInvoiceDate.Value,
                    InvoiceType = cmbInvoiceType.SelectedValue.ToString(),
                    ReferenceNo = txtRefNo.Text,
                    ClassID = Convert.ToInt32(cmbClassID.SelectedValue),
                    //Status = txtStatus.WaterMark,
                    Status = lblAPVStatus.Text,
                    VendorID = _VendorID,
                    VendorATC = cmbATC.Text,
                    DeptCode = GlobalVar.TblEmployee.DeptCode,
                    AccountNumber = AccountNumber,
                    PaymentType = PaymentInfoID,
                    VendorBankAcctNo = VendorBankAcctNo,
                    AmountDue = string.Format("{0:#,0.##}", Convert.ToDecimal(_OriginalAmountDue)) != txtOverallAmount.Text ? decimal.TryParse(txtOverallAmount.Text, out OverAllAmount) ? OverAllAmount : 0 : _OriginalAmountDue,
                    Disbursement = decimal.TryParse(txtDisbursement.Text, out Disbursement) ? Disbursement : 0,
                    CheckName = txtAdditionalCV.Text.Replace("Ñ", "N").Replace("ñ", "n"),
                    Remarks = txtPurpose.Text,
                    Reason = txtReason.Text,
                    Note = txtNote.Text,
                    AuditUser = GlobalVar.TblEmployee.EmpCode,
                    AuditDate = DateTime.Now,
                    EditUser = GlobalVar.TblEmployee.EmpCode,
                    EditDate = DateTime.Now
                };
                return _TblInvoiceHdr;
            }

            set
            {
                string PaymentDesc = GetPaymentDesc(value.PaymentType);

                txtInvoiceNo.Text = value.InvoiceNo;
                dtpInvoiceDate.Value = value.InvoiceDate;
                cmbInvoiceType.SelectedValue = value.InvoiceType;
                txtRefNo.Text = value.ReferenceNo;
                cmbClassID.SelectedValue = value.ClassID;
                //txtStatus.WaterMark = value.Status;
                lblAPVStatus.Text = value.Status;
                _VendorID = value.VendorID;
                _InvoicePresenter.GetVendorName();
                _InvoicePresenter.GetInvoiceVendorATC();
                _InvoiceDeptCode = value.DeptCode;
                txtDepartment.Text = GlobalVar.TblEmployee.DeptCode;
                foreach (qryPaymentTypeBankAccounts item in _qryPaymentTypeBankAccounts)
                {
                    string PaymentType = item.PaymentType.Substring(0, item.PaymentType.IndexOf("-"));
                    if (item.AccountNo == value.AccountNumber && PaymentType.TrimEnd() == PaymentDesc)
                    {
                        cmbTypeOfPayment.Text = item.PaymentType;
                        break;
                    }
                }
                //cmbTypeOfPayment.SelectedValue = Convert.ToInt32(value.PaymentType);
                _InvoicePresenter.GetInvoiceVendorBankList();
                txtOverallAmount.Text = string.Format("{0:0#,0.##}", Convert.ToDecimal(value.AmountDue));//"PAYROLL".Contains(cmbClassID.Text.ToUpper()) ? string.Format("{0:#,0.####}", Convert.ToDecimal(value.AmountDue)) : string.Format("{0:#,0.##}", Convert.ToDecimal(value.AmountDue));
                txtDisbursement.Text = string.Format("{0:#,0.##}", Convert.ToDecimal(value.Disbursement));
                _AmountDue = value.AmountDue;
                _DisbursementAmount = value.Disbursement;
                //if (value.ClassID == 20)
                //{
                //      txtDisbursement.Text = string.Format("{0:#,0.####}", Convert.ToDecimal(value.Disbursement));
                //}
                txtAdditionalCV.Text = value.CheckName;
                _Remarks = value.Remarks;
                txtNote.Text = value.Note;
                txtReason.Text = value.Reason;
                txtPurpose.Text = value.Remarks;
                _OriginalCheckName = value.CheckName;
                _SelectedClassID = cmbClassID.Text;
                lbl_APVCreatedBy.Text = "APV Created by: " + value.AuditUser;
                cmbATC.Text = value.VendorATC; //value.VendorATC;
                cmbBank.SelectedValue = value.VendorBankAcctNo;
            }
        }

        public IList<TblInvoiceDtl> TblInvoiceDtl
        {
            get
            {
                //if (cmbClassID.Text == "CSP")
                //{
                //    return _TblInvoiceDtl;
                //}
                _TblInvoiceDtl = new List<TblInvoiceDtl>();
                decimal DebitAmount;
                decimal CreditAmount;
                foreach (DataGridViewRow dgvrow in dgv_InvoiceDetails.Rows)
                {
                    string DeptCode = string.Empty;
                    string DivCode = string.Empty;
                    string TerCode = string.Empty;

                    if (dgvrow.Cells[2].Value == null || dgvrow.Cells[3].Value == null)
                    {
                        continue;
                    }

                    if (dgvrow.Cells[6].Value == null)
                    {
                        _InvoicePresenter.GetCompany_MainDept();
                        DeptCode = _qryInvoice_MainCompanyDept.DeptAccountCode;
                        DivCode = _qryInvoice_MainCompanyDept.DivAccountCode;
                        TerCode = _qryInvoice_MainCompanyDept.TerAccountCode;
                    }
                    else if (dgvrow.Cells[6].Value.ToString() == "")
                    {
                        _InvoicePresenter.GetCompany_MainDept();
                        DeptCode = _qryInvoice_MainCompanyDept.DeptAccountCode;
                        DivCode = _qryInvoice_MainCompanyDept.DivAccountCode;
                        TerCode = _qryInvoice_MainCompanyDept.TerAccountCode;
                    }
                    else
                    {
                        foreach (qryGetInvoiceRefCOA item in _qryGetInvoiceRefCOA)
                        {
                            if (item.DepartmentCode == dgvrow.Cells[6].Value.ToString())
                            {
                                DeptCode = item.DeptAcctCode;
                                break;
                            }
                        }
                        //DeptCode = dgvrow.Cells[6].Value.ToString();
                        DivCode = dgvrow.Cells[5].Value.ToString();
                        TerCode = dgvrow.Cells[4].Value.ToString();
                    }

                    if (dgvrow.Cells[9].Value == null)
                    {
                        dgvrow.Cells[9].Value = "";
                    }
                    _TblInvoiceDtl.Add
                   (
                       new TblInvoiceDtl()
                        {
                            InvoiceDtlNo = " ",
                            InvoiceNo = " ",
                            AccountCode = dgvrow.Cells[2].Value.ToString(),
                            AccountDesc = dgvrow.Cells[3].Value.ToString(),
                            TerritoryCode = TerCode,
                            DivisionCode = DivCode,
                            DepartmentCode = DeptCode,
                            //Debit = Convert.ToDecimal(dgvrow.Cells[7].Value.ToString()),
                            Debit = Convert.ToDecimal(dgvrow.Cells[7].Value == null ? "0.0000" : dgvrow.Cells[7].Value.ToString()),
                            Credit = Convert.ToDecimal(dgvrow.Cells[8].Value == null ? "0.0000" : dgvrow.Cells[8].Value.ToString()),
                            Note = dgvrow.Cells[9].Value.ToString(),
                            AuditUser = GlobalVar.TblEmployee.EmpCode,
                            AuditDate = DateTime.Now,
                            EditUser = GlobalVar.TblEmployee.EmpCode,
                            EditDate = DateTime.Now
                        }
                   );
                }
                return _TblInvoiceDtl.OrderBy(a => a.AccountCode).ToList();
            }
            set
            {
                _TblInvoiceDtl = new List<TblInvoiceDtl>();
                _TblInvoiceDtl = value;
                _TblInvoiceDtl_FourDecimals = new List<TblInvoiceDtl>();
                _TblInvoiceDtl_FourDecimals = value;
                //decimal _debit;
                //decimal _credit;

                //dgv_InvoiceDetails.Rows.Clear();
                //ClearDgvinvoiceDtls();
                dgv_InvoiceDetails.Rows.Clear();
                for (int i = 0; i < value.Count; i++)
                {
                    switch (cmbClassID.Text.ToUpper())
                    {
                        case "PAYROLL":
                            dgv_InvoiceDetails.Rows.Add
                    (
                            value[i].InvoiceDtlNo,
                            value[i].InvoiceNo,
                            value[i].AccountCode,
                            value[i].AccountDesc,
                            value[i].TerritoryCode,
                            value[i].DivisionCode,
                            value[i].DepartmentCode,
                                //string.Format("{0:#,0.####}", Convert.ToDecimal(value[i].Debit)),
                            value[i].Debit.ToString("N4"),
                                //string.Format("{0:#,0.####}", Convert.ToDecimal(value[i].Credit)),
                            value[i].Credit.ToString("N4"),
                            value[i].Note
                                //AccountCode = item.Cells[0].Value.ToString(),
                                //AccountDesc = item.Cells[1].Value.ToString(),
                                //TerritoryCode = item.Cells[2].Value.ToString(),
                                //DivisionCode = item.Cells[3].Value.ToString(),
                                //DepartmentCode = item.Cells[4].Value.ToString(),
                                //Debit = decimal.TryParse(item.Cells[4].Value.ToString(), out _debit) ? _debit : 0,
                                //Credit = decimal.TryParse(item.Cells[5].Value.ToString(), out _credit) ? _credit : 0, 
                    );
                            break;
                        default:
                            dgv_InvoiceDetails.Rows.Add
                                (
                                        value[i].InvoiceDtlNo,
                                        value[i].InvoiceNo,
                                        value[i].AccountCode,
                                        value[i].AccountDesc,
                                        value[i].TerritoryCode,
                                        value[i].DivisionCode,
                                        value[i].DepartmentCode,
                                        value[i].Debit.ToString("N2"),
                                //string.Format("{0:#,0.##}", Convert.ToDecimal(value[i].Debit)),
                                        value[i].Credit.ToString("N2"),
                                //string.Format("{0:#,0.##}", Convert.ToDecimal(value[i].Credit)),
                                        value[i].Note
                                );

                            //if (cmbClassID.Text == "CSP")
                            //{
                            //lblTotalCredit.Text = (Convert.ToDecimal(lblTotalCredit.Text) + (value[i].Credit)).ToString();
                            //lblTotalDebit.Text = (Convert.ToDecimal(lblTotalDebit.Text) + (value[i].Debit)).ToString();
                            //    continue;
                            //}
                            //lblTotalCredit.Text = (Convert.ToDecimal(lblTotalCredit.Text) + (value[i].Credit)).ToString("N2");
                            //lblTotalDebit.Text = (Convert.ToDecimal(lblTotalDebit.Text) + (value[i].Debit)).ToString("N2");

                            break;
                    }
                    if (cmbClassID.Text.ToUpper() == "CSP" || cmbClassID.Text.ToUpper() == "PAYROLL")
                    {
                        lblTotalCredit.Text = (Convert.ToDecimal(lblTotalCredit.Text) + (value[i].Credit)).ToString();
                        lblTotalDebit.Text = (Convert.ToDecimal(lblTotalDebit.Text) + (value[i].Debit)).ToString();
                        continue;
                    }
                    lblTotalCredit.Text = (Convert.ToDecimal(lblTotalCredit.Text) + (value[i].Credit)).ToString("N2");
                    lblTotalDebit.Text = (Convert.ToDecimal(lblTotalDebit.Text) + (value[i].Debit)).ToString("N2");
                }

                //if (cmbClassID.Text == "CSP")
                //{
                lblTotalCredit.Text = Convert.ToDecimal(lblTotalCredit.Text).ToString("N2");
                lblTotalDebit.Text = Convert.ToDecimal(lblTotalDebit.Text).ToString("N2");
                //    dgv_InvoiceDetails.ReadOnly = true;
                //    return;
                //}
                //dgv_InvoiceDetails.ReadOnly = false;
                //foreach (TblInvoiceDtl item in value)
                //{
                //    dgv_InvoiceDetails.Rows.Add
                //    (
                //            item.InvoiceDtlNo,
                //            item.InvoiceNo,
                //            item.AccountCode,
                //            item.AccountDesc,
                //            item.TerritoryCode,
                //            item.DivisionCode,
                //            item.DepartmentCode,
                //            string.Format("{0:#,0.##}", Convert.ToDecimal(item.Debit)),
                //            string.Format("{0:#,0.##}", Convert.ToDecimal(item.Credit)),
                //            item.Note
                //        //AccountCode = item.Cells[0].Value.ToString(),
                //        //AccountDesc = item.Cells[1].Value.ToString(),
                //        //TerritoryCode = item.Cells[2].Value.ToString(),
                //        //DivisionCode = item.Cells[3].Value.ToString(),
                //        //DepartmentCode = item.Cells[4].Value.ToString(),
                //        //Debit = decimal.TryParse(item.Cells[4].Value.ToString(), out _debit) ? _debit : 0,
                //        //Credit = decimal.TryParse(item.Cells[5].Value.ToString(), out _credit) ? _credit : 0, 
                //    );
                //}
            }
        }

        public qryTotalInvoiceDebitCredit qryTotalInvoiceDebitCredit
        {
            get
            {
                decimal TotalDebit;
                decimal TotalCredit;

                //if (_qryTotalInvoiceDebitCredit == null)
                //{
                    this._qryTotalInvoiceDebitCredit = new qryTotalInvoiceDebitCredit()
                    {
                        TotalDebit = dgv_InvoiceDetails.Rows.Cast<DataGridViewRow>().Sum(a => Convert.ToDecimal(a.Cells["Debit"].Value)),//decimal.TryParse(lblTotalDebit.Text, out TotalDebit) ? TotalDebit : 0,
                        TotalCredit = dgv_InvoiceDetails.Rows.Cast<DataGridViewRow>().Sum(a => Convert.ToDecimal(a.Cells["Credit"].Value))//decimal.TryParse(lblTotalCredit.Text, out TotalCredit) ? TotalCredit : 0
                    };
                //}

                return _qryTotalInvoiceDebitCredit;
            }
            //set
            //{
            //    throw new NotImplementedException();
            //}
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

        public bool CanRead
        {
            get
            {
                return _CanRead;
            }
            set
            {
                _CanRead = value;
            }
        }

        private void dgv_InvoiceDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //_Utility.CheckItemOnDgv(ref dgv_InvoiceDetails,e);

            //RefreshDgvChkBox(dgv_InvoiceDetails);
            //CheckStateDgv(dgv_InvoiceDetails);
            if (e.ColumnIndex == 0)
            {
                _Utility.CheckItemOnDgv(ref dgv_InvoiceDetails, e);
                //RefreshDgvChkBox(dgv_InvoiceDetails);
                //_Utility.AddSelectAllToDgv(dgv_InvoiceDetails, "ChkInvoiceDtl_Main");
                //CheckStateDgv(dgv_InvoiceDetails);
                ((MaterialSkin.Controls.MaterialCheckBox)dgv_InvoiceDetails.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkInvoiceDtl_Main").ToUpper()).FirstOrDefault()).Checked =
                dgv_InvoiceDetails.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == dgv_InvoiceDetails.RowCount;
            }
        }

        //private void RefreshDgvChkBox( DataGridView dgv)
        //{
        //    //var x = dgv_InvoiceDetails.GetCellDisplayRectangle(0, 0, true);

        //    foreach (Control _ctrl in dgv.Controls)
        //    {
        //        if (_ctrl is MaterialSkin.Controls.MaterialCheckBox)
        //        {
        //            dgv.Invoke(new Action(() => dgv.Controls.Remove(_ctrl)));
        //            break;
        //        }
        //    }

        //    foreach (DataGridViewRow row in dgv.Rows)
        //    {
        //        if (row.Visible)
        //        {
        //            MaterialCheckBox _Select = new MaterialSkin.Controls.MaterialCheckBox();
        //            _Select.Name = dgv.Name;
        //            _Select.Size = new Size(dgv.FirstDisplayedCell.ContentBounds.Width, dgv.FirstDisplayedCell.ContentBounds.Height);
        //            _Select.Location = new Point(dgv.FirstDisplayedCell.ContentBounds.X, dgv.FirstDisplayedCell.ContentBounds.Y);
        //            //_SelectAllCharge.Location = new Point(headerCellLocation.X + 8, headerCellLocation.Y + 2);
        //            _Select.MouseClick += new MouseEventHandler(_ChargeInfoSelectAll_CheckedChanged);
        //            dgv.Controls.Add(_Select);
        //            //dgv.Invoke(new Action(() => dgv.Controls.Add(_SelectAllCharge)));

        //break;
        //        }
        //    }
        //}

        private void _ChargeInfoSelectAll_CheckedChanged(object sender, MouseEventArgs e)
        {
            MaterialCheckBox _sender = (MaterialCheckBox)sender;
            //DataGridView _dgv = (DataGridView)sender;

            switch (_sender.Name)
            {
                case "dgv_InvoiceDetails":
                    _Utility.CheckDgv(_sender, dgv_InvoiceDetails);
                    CheckStateDgv(dgv_InvoiceDetails);
                    break;

                case "dgv_InvoicePosting":
                    _Utility.CheckDgv(_sender, dgv_InvoicePosting);
                    CheckStateDgv(dgv_InvoicePosting);
                    break;

                case "dgvBatchUploadUploading":
                    _Utility.CheckDgv(_sender, dgvBatchUploadUploading);
                    CheckStateDgv(dgvBatchUploadUploading);
                    break;
            }
        }

        public void CheckStateDgv(DataGridView dgv)
        {
            if (dgv.Rows.Count > 0)
            {
                _AllSelectedRequest = true;

                //switch (dgv.Name)
                //{
                //    case "dgv_InvoiceDetails":
                //          _SelectedInvoiceDtl = 0;
                //        break;

                //    case "dgv_InvoicePosting":
                //        _SelectedInvoicePosting = 0;
                //        break;

                //    case "dgvBatchUploadUploading":
                //        _SelectedBUInvoice = 0;
                //        break;
                //}  

                foreach (DataGridViewRow _row in dgv.Rows)
                {
                    if (Convert.ToBoolean(_row.Cells[0].Value) == true)
                    {
                        //switch(dgv.Name)
                        //{
                        //    case "dgv_InvoiceDetails":
                        //        _SelectedInvoiceDtl += 1;
                        //        break;

                        //    case "dgv_InvoicePosting":
                        //        _SelectedInvoicePosting += 1;
                        //        break;

                        //    case "dgvBatchUploadUploading":
                        //        _SelectedBUInvoice += 1;
                        //        break;
                        //}
                    }
                    else
                    {
                        //switch (dgv.Name)
                        //{
                        //    case "dgv_InvoiceDetails":
                        //        _SelectedInvoiceDtl = 0;
                        //        break;

                        //    case "dgv_InvoicePosting":
                        //        _SelectedInvoicePosting = 0;
                        //        break;

                        //    case "dgvBatchUploadUploading":
                        //        _SelectedBUInvoice = 0;
                        //        break;
                        //} 
                        _AllSelectedRequest = false;
                        //break;
                    }
                }

                //_SelectAllCharge.Checked = _AllSelectedRequest;
            }
        }

        private void dgv_InvoiceDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            lblTotalCredit.Text = _Utility.DgvComputeTotal(ref dgv_InvoiceDetails, "Credit").ToString("N2");
            lblTotalDebit.Text = _Utility.DgvComputeTotal(ref dgv_InvoiceDetails, "Debit").ToString("N2");
            lblTotalRowCount.Text = Convert.ToString(dgv_InvoiceDetails.Rows.Count - 1);
            InvoiceDetailsColumnsResize();
            Hide_PopUpGrid();
            GetTotalTaxAndBaseAmount();
        }

        private void dgv_InvoiceDetails_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ////if (e.RowIndex == -1) { return; }
            ////if (dgv_InvoiceDetails.SelectedRows.Count > 0)
            // ////{
            //DataGridViewRow rw = (DataGridViewRow)dgv_InvoiceDetails.Rows[e.RowIndex];
            // ////    btn_UpdateInvoiceDtl.Visible = true;
            //_SelectedInvoiceIndex = rw.Index;

            ////    txtAccountCode.Text = dgv_InvoiceDetails.SelectedRows[0].Cells[3].Value + string.Empty;
            ////    txtDesc.Text = dgv_InvoiceDetails.SelectedRows[0].Cells[4].Value + string.Empty;

            ////    foreach (qryGetInvoiceRefCOA item in _qryGetInvoiceRefCOA)
            ////    {
            ////        if (dgv_InvoiceDetails.SelectedRows[0].Cells[7].Value + string.Empty == item.DeptAcctCode)
            ////        {
            ////            cmbDept.SelectedValue = dgv_InvoiceDetails.SelectedRows[0].Cells[7].Value + string.Empty;
            ////            txtDivision.Text = item.DepartmentDesc;
            ////            txtTerritory.Text = item.TerritoryDesc;

            ////            //_DivCode = item.DivisionAcctCode;
            ////            //_TerCode = item.TerritoryAcctCode;
            ////            break;
            ////        }
            ////    }
            ////    txtDebit.Text = dgv_InvoiceDetails.SelectedRows[0].Cells[8].Value + string.Empty;
            ////    txtCredit.Text = dgv_InvoiceDetails.SelectedRows[0].Cells[9].Value + string.Empty;
            ////} 
        }

        //private void btn_UpdateInvoiceDtl_Click(object sender, EventArgs e)
        //{
        //    if (btn_UpdateInvoiceDtl.Visible)
        //    {
        //        _InvoicePresenter.CanUpdateDtlToGrid();
        //        if (_CanUpdateDtlToGrid)
        //        {
        //            Label tax = new Label();
        //            DataGridViewRow rowIndex = (DataGridViewRow)dgv_InvoiceDetails.Rows[_SelectedInvoiceIndex];

        //            rowIndex.Cells[3].Value = txtAccountCode.Text;
        //            rowIndex.Cells[4].Value = txtDesc.Text;
        //            rowIndex.Cells[5].Value = _TerCode;
        //            rowIndex.Cells[6].Value = _DivCode;
        //            rowIndex.Cells[7].Value = cmbDept.SelectedValue + string.Empty;
        //            rowIndex.Cells[8].Value = txtDebit.Text;
        //            rowIndex.Cells[9].Value = txtCredit.Text;

        //            dgv_InvoiceDetails.CurrentCell = null;
        //            btn_UpdateInvoiceDtl.Visible = false;
        //            ComputeDebitCredit(dgv_InvoiceDetails, lblTotalDebit, lblTotalCredit, lblTotalRowCount, tax);
        //            InvoiceDetailsColumnsResize();
        //            _Utility.Clear(pnl_AddInvoice);
        //            _MsgBox.NotifyInterface("Success", "Detail updated!", frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
        //            //MetroMessageBox.Show(this, "Detail updated!", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
        //        }
        //    }
        //}

        //private void dgv_InvoiceDetails_MouseLeave(object sender, EventArgs e)
        //{
        //    dgv_InvoiceDetails.CurrentCell = null;
        //    btn_UpdateInvoiceDtl.Visible = false;
        //}

        private void InvoiceDetailsColumnsResize()
        {
            //dgv_InvoiceDetails.Columns[2].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            //dgv_InvoiceDetails.Columns[6].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            //dgv_InvoiceDetails.Columns[7].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            ////datagrid has calculated it's widths so we can store them
            //for (int i = 1; i < dgv_InvoiceDetails.Columns.Count; i++)
            //{
            //    //store autosized widths
            //    int colw = dgv_InvoiceDetails.Columns[i].Width;
            //    //remove autosizing
            //    dgv_InvoiceDetails.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            //    //set width to calculated by autosize
            //    dgv_InvoiceDetails.Columns[i].Width = colw;
            //}

            //dgv_InvoiceDetails.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void GetInvoiceInfoByRefNo(string[,] filter, int[] hide)
        {
            filter = new string[,]
                                {
                                    { "RefNo", txtRefNo.Text.Trim()}
                                };
            hide = new int[] 
                            {
                              1,2,5
                            };
            frmLookUp f = new frmLookUp(_Utility.ToDataTable<qryRequestListByRefNo>(_qryRequestListByRefNo), "Reference", "Look Up Reference", filter, hide);
            f.ShowDialog();

            if (f.Records == null)
            {
                return;
            }

            objLookUp = null;
            _Searched_RequestNo = f.Records[1].ToString();
            _InvoicePresenter.canRead();
            if (_CanRead)
            {
                cmbInvoiceType.SelectedValue = f.Records[3].ToString();

                //Switch of REFERENCE BY SOURCEDOC(Reference Type) 

                switch (f.Records[3].ToString())
                {
                    case "PR":
                        {
                            _Utility.Clear(tab_MakeInvoice);
                            txtRefNo.Text = f.Records[0].ToString();
                            ShowInvoiceInfoByRefNo();
                            //txtOverallAmount.Text = _TblPaymentRequestHdr.AmountDue.ToString();
                            //txtAdditionalCV.Text = _TblPaymentRequestHdr.CheckName;
                            //cmbClassID.SelectedIndex = _TblPaymentRequestHdr.RequestType - 1;
                            //cmbInvoiceType.Text = "PAYMENT REQUEST";  
                            break;

                        }
                    //case "BU":
                    //    {

                    //        break;
                    //    }
                    //case "PU":
                    //    {

                    //        break;
                    //    }
                }
            }
            else
            {
                txtRefNo.Text = "";
            }
        }

        private void GetInvoiceInfo(string[,] filter, int[] hide)
        {
            string LookUpType = Regex.Replace(cmbLookUpType.Text, @"\s", "");
            string LookUp = string.Empty;

            _Loading.LoadingUpdate(100, "Fetching Finish");

            switch (cmbLookUpType.Text.ToUpper())
            {
                case "APV NO.":
                case "REMARKS":
                case "VENDOR NAME":
                    if (LookUpType.ToUpper() == "APVNO.")
                    {
                        LookUpType = "InvoiceNo";
                    }

                    if (LookUpType.ToUpper() == "REMARKS")
                    {
                        LookUpType = "Remarks";
                    }

                    if (LookUpType.ToUpper() == "VENDORNAME")
                    {
                        LookUpType = "VendorName";
                    }

                    LookUp = txtLookUp.Text;

                    break;

                case "CLASS ID":
                    LookUpType = "ClassID";
                    LookUp = MakeInvoice_cmbClassID.Text;
                    break;

                case "USERNAME":
                    LookUpType = "Username";
                    LookUp = MakeInvoice_cmbUsernames.Text;
                    break;
            }

            filter = new string[,]
                                {
                                    { LookUpType.Trim(), LookUp}
                                };

            frmLookUp f = new frmLookUp(_Utility.ToDataTable<qryInvoiceLookUp>(_qryInvoiceLookUp), LookUpType.Trim(), "APV No. Look Up", filter, hide);
            f.ShowDialog();

            if (f.Records == null)
            {
                return;
            }

            objLookUp = null;

            _Utility.Clear(tab_MakeInvoice);
            _SelectedInvoiceParameter = f.Records[0].ToString();
            _InvoicePresenter.GetRequestNoBySelectedINVNo();
            txtInvoiceNo.Text = f.Records[0].ToString();
            _InvoicePresenter.readInvoiceHdr();
            //_InvoicePresenter.GetInvoiceVendorATC();
            //_InvoicePresenter.GetInvoiceDetailsByRefNo();
            _InvoicePresenter.GetListInvoiceDtlByInvoiceNo();
            _InvoicePresenter.GetWithholdingTax();
            GetTotalTaxAndBaseAmount();
            IsInvoiceLookUpState();
            _Utility.LookUpDocs(ref MI_dgvAttachmentList, txtInvoiceNo.Text, InvoiceDocs_ServerPath);
            if (MI_dgvAttachmentList.Rows.Count <= 0)
            {
                _Utility.LookUpDocs(ref MI_dgvAttachmentList, _Searched_RequestNo, PR_ServerPath);
            }
            if (pnl_LookUpApprovedRequest.Height > 0)
            {
                PanelAnimation.HideAnimation(pnl_LookUpApprovedRequest);
            }
            _InvoicePresenter.GetPaymentDetails();
        }

        public IList<qryInvoiceLookUp> qryInvoiceLookUp
        {
            set
            {
                //_qryInvoiceLookUp = value;
                _qryInvoiceLookUp = value.Select(c =>
                {
                    c.Status = string.IsNullOrWhiteSpace(c.PaymentStatus) ? c.Status : c.PaymentStatus; return c;
                }).ToList();
            }
        }

        public void IsInvoiceLookUpState()
        {
            DisableControls();
            _isNew = false;
            _isEdit = false;
            _isLookUp = true;

            btn_MakeInvoiceAdd.Enabled = false;
            btn_MakeInvoiceEdit.Enabled = true;
            btn_MakeInvoiceDelete.Enabled = true;
            btn_MakeInvoiceDelete.ToolTipText = "VOID";
            btn_MakeInvoiceRefresh.Enabled = true;
            btn_MakeInvoiceLookUp.Enabled = true;
            btn_MakeInvoiceSave.Enabled = false;
            btn_MakeInvoiceClear.Enabled = false;
            MakeInvoice_btnShowDetail.Enabled = true;
            MakeInvoice_ShowNote.Enabled = true;
            MakeInvoice_HideNote.Enabled = true;
            //PanelAnimation.HideAnimation(pnl_AddInvoice); 

            //InvoiceHeaderPanel.Enabled = false;

        }


        private void cmbATC_Enter(object sender, EventArgs e)
        {
            _IsCmbClick = true;
        }

        private void cmbATC_Leave(object sender, EventArgs e)
        {
            _IsCmbClick = false;
        }

        public IList<qryInvoiceVendorATC> qryInvoiceVendorATC
        {
            set
            {
                cmbATC.DisplayMember = "ATC";
                cmbATC.ValueMember = "Default";
                cmbATC.DataSource = value.Select(a => new
                {
                    ATC = a.ATC,
                    Default = a.Default
                }).ToList();
            }
        }

        public string VendorATC
        {
            get
            {
                return cmbATC.Text;
            }
        }

        private void cmbATC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_IsCmbClick)
            {
                _InvoicePresenter.GetAccountCodes_ManualEncoding_ByDeptCode();
                _InvoicePresenter.GetInvoiceDtlByRefNo();
                _InvoicePresenter.GetWithholdingTax();
                GetTotalTaxAndBaseAmount();
                //OtherPayables_ShowInputBox(); 
            }
        }

        private void cmbClassID_Enter(object sender, EventArgs e)
        {
            _IsCmbClick = true;
        }

        private void cmbClassID_Leave(object sender, EventArgs e)
        {
            _IsCmbClick = false;
        }

        public string VendorName
        {
            set
            {
                txtvendorname.Text = value;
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

        public void Void_SingleAPV()
        {
            if (!string.IsNullOrEmpty(txtInvoiceNo.Text))
            {
                if (_MsgBox.NotifyInterface("VOID", "Are you sure to VOID this Invoice?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                //if (MetroMessageBox.Show(this, "", "Are you sure to VOID this Invoice?",
                //                         MessageBoxButtons.YesNo,
                //                         MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                {
                    _InvoicePresenter.CanDelete();
                    if (_CanDelete)
                    {
                        string Void = "Invoice No: " + txtInvoiceNo.Text;
                        //frmDeleteDialog _frmDeleteDialog = new frmDeleteDialog(ref Void, "VOID");
                        //_frmDeleteDialog.ShowDialog();
                        //_frmDeleteBox = new frmDeleteBox();
                        //if (_frmDeleteBox.ShowConfirmDialog(ref Void, frmDeleteBox.InputDialogType.Void) == DialogResult.Yes)
                        //{
                        _InvoicePresenter.Void();
                        //_RequestStat = "VO";
                        //_InvoicePresenter.UpdateRequestStat();
                        _Utility.Clear(tab_MakeInvoice);
                        StartingState();
                        _MsgBox.NotifyInterface("Success", "Invoice Voided",
                        frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                        //MetroMessageBox.Show(this, "", "Invoice Voided", MessageBoxButtons.OK,
                        //MessageBoxIcon.Information);
                        //}
                    }
                }
            }

            //    frmDeleteDialog _frmDeleteDialog = new frmDeleteDialog(ref Delete, "DELETE");
            //    _frmDeleteDialog.ShowDialog();

            //    if (_frmDeleteDialog.Result != false)
            //    {


            //        //for (int i = 0; i < _SelectedInvoiceDtl; i++)
            //        //{
            //        //    foreach (DataGridViewRow _row in dgv_InvoiceDetails.Rows)
            //        //    {
            //        //        DataGridViewRow rw = (DataGridViewRow)dgv_InvoiceDetails.Rows[_row.Index];

            //        //        if (Convert.ToBoolean(_row.Cells[0].Value) == true)
            //        //        {
            //        //            if (_isEdit)
            //        //            {
            //        //                rw.Cells[2].Value = "Deleted";
            //        //                rw.Visible = false;
            //        //            }
            //        //            if (_isNew)
            //        //            {
            //        //                dgv_InvoiceDetails.Rows.RemoveAt(rw.Index);
            //        //            }
            //        //        }
            //        //    }
            //        //} 
            //    }
            //}



            //if (_SelectedBURefNo != string.Empty)
            //{ 
            //    //wala statement for deleting Batch
            //    //_InvoicePresenter.CanDelete_BU;
            //    //if (CanDelete)
            //    if (MetroMessageBox.Show(this, "", "Are you sure you want to remove this from Batch?",
            //                            MessageBoxButtons.YesNo,
            //                            MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            //    {
            //        string Delete = "selected item?";
            //        frmDeleteDialog _frmDeleteDialog = new frmDeleteDialog(ref Delete, "DELETE");
            //        _frmDeleteDialog.ShowDialog(); 
            //        if (_frmDeleteDialog.Result != false)
            //        {
            //            _InvoicePresenter.DeleteSelectedBU();
            //            StartingState();
            //            dgvBatchUploadUploading.DataSource = null; 
            //            _InvoicePresenter.GetBUHdr();
            //            _InvoicePresenter.GetBUDtl();
            //            _CanUpload = true;
            //            BatchUpload_DoUpload(); 
            //            _SelectedBURefNo = string.Empty;
            //            _ClickedBURefNo = string.Empty; 
            //            MetroMessageBox.Show(this, "", "Deleted", MessageBoxButtons.OK,
            //            MessageBoxIcon.Information);
            //        }

            //    }
            //}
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

        public void OtherPayables_ShowInputBox()
        {
            if (Convert.ToInt32(cmbClassID.SelectedValue) == 9)
            {
                _InvoicePresenter.GetPayablesAccounts();
                Control[,] _Controls;

                System.Windows.Forms.Label lblDebit = new System.Windows.Forms.Label();
                lblDebit.Text = "Debit:";
                lblDebit.AutoSize = true;

                MetroFramework.Controls.MetroTextBox txtDebit = new MetroFramework.Controls.MetroTextBox();
                txtDebit.TextAlign = HorizontalAlignment.Right;

                _Controls = new Control[,] { { lblDebit, txtDebit } };

                frmLookUp f = new frmLookUp(_Utility.ToDataTable<qryPayablesAccounts>(_qryPayablesAccounts),
                                        "AccountCode", "Select Accounts Payables");

                while (f.Records == null)
                {
                    f = new frmLookUp(_Utility.ToDataTable<qryPayablesAccounts>(_qryPayablesAccounts),
                                    "AccountCode", "Select Accounts Payables");
                    f.ShowDialog();
                }

                bool _IsInserted = false;


                while (!_IsInserted)
                {
                    try
                    {
                        frmInputBox frmInputBox = new frmInputBox("Enter Debit of " + f.Records[1].ToString(),
                                                                  ref _Controls);

                        if (frmInputBox.ShowDialog() == DialogResult.OK)
                        {
                            // to begin add
                            dgv_InvoiceDetails.Rows.Add("", "", f.Records[0].ToString(),
                                                  f.Records[1].ToString(),
                                                  _qryAccountCodesByAccountDept.TerAccountCode,
                                                  _qryAccountCodesByAccountDept.DivAccountCode,
                                                  _qryAccountCodesByAccountDept.DeptAccountCode,
                                                  frmInputBox.Records[0, 1].Text,
                                                  0);
                            _IsInserted = true;
                        }
                        else
                        {
                            _MsgBox.NotifyInterface("Notice", "User Cancelled",
                       frmMessageBox.NotifyInterfaceType.Information,
                       frmMessageBox.NotifyInterfaceButton.OK);

                            break;
                        }
                    }
                    catch (Exception)
                    {
                        _IsInserted = false;
                        _MsgBox.NotifyInterface("Error", "Details error. It should be amount.",
                        frmMessageBox.NotifyInterfaceType.Error,
                        frmMessageBox.NotifyInterfaceButton.OK);
                    }
                }
                //MessageBox.Show("Debit: " + frmInputBox.Records[0,1].Text + 
                // "\n Credit: " + frmInputBox.Records[1,1].Text);

                //if (f.Records == null)
                //{
                //    _isAdded = true; //true lang para maharangan sa get ng Invoice Details
                //    cmbClassID.SelectedValue = Val;
                //}  
            }
        }

        public string _InvoiceNo
        {
            get
            {
                //_qryInvoiceHdrPK = new qryInvoiceHdrPK();
                return txtInvoiceNo.Text;
            }
        }

        public void ClearAPVInfo()
        {
            if (_isEdit)
            {
                foreach (DataGridViewRow row in dgv_InvoiceDetails.Rows)
                {
                    row.Cells[2].Value = "Deleted";
                    row.Visible = false;
                }
            }

            if (_isNew)
            {
                _Utility.Clear(InvoiceDetailsPanel);
            }
        }

        private void txtUploadInvoiceDetails_ButtonClick(object sender, EventArgs e)
        {
            if (BGUpload.IsBusy == false && !string.IsNullOrEmpty(txtUploadInvoiceDetails.Text))
            {
                //    string filename = System.IO.Path.GetFileName(txtUploadInvoiceDetails.Text);
                //    string destFile = System.IO.Path.Combine(@"\\\\SPLPDEVSERVER\\svn_SPASv1\\Upload Excel File\\Invoice\\", filename);
                //    System.IO.File.Copy(txtUploadInvoiceDetails.Text, destFile, true);

                if (_MsgBox.NotifyInterface("Clear Details", "Do you want to clear all the details?", frmMessageBox.NotifyInterfaceType.Question,
                    frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _Clear_Details = true;
                }
                else
                {
                    _Clear_Details = false;
                }
                //_InvoicePresenter.GenerateBatchNo();
                //string filename = System.IO.Path.GetFileName(txtUploadInvoiceDetails.Text);
                //pnlInvoiceMainPanel.Enabled = false;
                Cursor.Current = Cursors.WaitCursor;
                //pnlBatchUploadLoading.Visible = true; 
                string destFile = System.IO.Path.Combine(InvoiceDtl_ServerPath, Path.GetFileName(txtUploadInvoiceDetails.Text));
                _Utility.Upload_AttachmentToServer(destFile, txtUploadInvoiceDetails.Text);
                _Loading = new frmLoading(this);
                _Loading.Show();
                objUpload = "InvoiceDetails";
                _Destfile = txtUploadInvoiceDetails.Text;
                BGUpload.RunWorkerAsync();
            }
            //if (BGUpload.IsBusy == false && !string.IsNullOrEmpty(txtUploadInvoiceDetails.Text))
            //{ 

            //    Cursor.Current = Cursors.WaitCursor;
            //    pnl_LoadingBody.Visible = true;
            //    LoadingProgress.IsRunning = true;
            //    BGUpload.RunWorkerAsync();
            //}
        }

        private void txtUploadInvoiceDetails_Click(object sender, EventArgs e)
        {
            _Utility.SelectExcelFile(ref txtUploadInvoiceDetails);
        }

        private void BGUpload_DoWork(object sender, DoWorkEventArgs e)
        {
            if (objUpload != null)
            {
                switch (objUpload.ToString())
                {
                    case "PRINT 2307":
                        {
                            _InvoicePresenter.CheckInvoicePrinted(); // Check the authorization by empid and empcode, then return the invoice list that is not printed and printed.
                        }
                        break;
                    case "CREATE ESTORE PAYOUT BATCH":
                        {
                            if (_CanCreate)
                            {
                                _InvoicePresenter.CreateEstorePayout();
                            }
                        }
                        break;
                    case "CREATE SPASV2 BATCH":
                        {
                            if (_CanCreate)
                            {
                                _InvoicePresenter.CreateSPASv2Batch();
                            }
                        }
                        break;

                    case "CREATE APV USING CHKBOX":
                        {
                            _InvoicePresenter.CanCreate_WithChkBox();
                            if (_CanCreate)
                            {
                                _InvoicePresenter.Create_WithChkBox();
                            }
                        }
                        break;

                    case "CREATE CSV2 BATCH":
                        {
                            _InvoicePresenter.CanCreateCSV();
                            if (_CanCreate)
                            {
                                _InvoicePresenter.CreateNewCSVFinance();
                            }
                        }
                        break;

                    case "CREATE CAB/ECAB/ADB BATCH":
                        {
                            _InvoicePresenter.CanCreateCAB();
                            if (_CanCreate)
                            {
                                _InvoicePresenter.CreateNewCABECAB();
                            }
                        }
                        break;

                    case "CREATE USB BATCH":
                        {
                            _InvoicePresenter.CanCreateUSB();
                            if (_CanCreate)
                            {
                                _InvoicePresenter.CreateNewUSB();
                            }
                        }
                        break;

                    case "CREATE CSV BATCH":
                        {
                            _InvoicePresenter.CanCreateCSV();
                            if (_CanCreate)
                            {
                                _InvoicePresenter.CreateNewCSV();
                            }
                        }
                        break;

                    case "CREATE ROP BATCH":
                        {
                            _InvoicePresenter.CanCreateROP();
                            if (_CanCreate)
                            {
                                _InvoicePresenter.CreateROP();
                            }
                        }
                        break;

                    case "CREATE EROP BATCH":
                        {
                            _InvoicePresenter.CanCreateEROP();
                            if (_CanCreate)
                            {
                                _InvoicePresenter.CreateEROP();
                            }
                        }
                        break;

                    case "CREATE CSP BATCH":
                        {
                            _InvoicePresenter.CanCreateCSP();
                            if (_CanCreate)
                            {
                                _InvoicePresenter.CreateCSP();
                            }
                        }
                        break;

                    //case "CREATE BATCH UPLOAD VIA PAYMENT REQUEST BATCH":
                    //    {
                    //        _InvoicePresenter.CreateBatchUploadViaPRBatchUpload();
                    //    }
                    //    break;

                    case "InvoiceDetails":
                        {
                            _InvoicePresenter.Read_APVSingleLoader(); // Check if columns are correct and extract data
                            if (_CanUpload) // Check if columns are correct 
                            {
                                _InvoicePresenter.CanUpload_SingleLoader(); // Check the details 
                            }
                        }
                        break;

                    case "InvoiceBatchUploadExcelFile":
                        {
                            if (!_IsPRBatchUploadedSelected())
                            {
                                _InvoicePresenter.readAndExtract_BatchUploadLoader();
                            }
                            if (_CanUpload)
                            {
                                _InvoicePresenter.CreateBatchUpload_Hdr();
                            }
                        }
                        break;

                    case "InvoiceCreateBatchUpload":
                        {
                            //_InvoicePresenter.CanCreateBU();
                            //if (_CanCreate)
                            //{
                            //    pnlPBar.Invoke(new Action(() => pnlPBar.Visible = true )); 
                            //    _InvoicePresenter.CreateBU();
                            //}
                            try
                            {
                                //pnlPBar.Invoke(new Action(() => pnlPBar.Visible = true));
                                _InvoicePresenter.CanCreateBU();
                                if (_CanCreate)
                                {
                                    if (_IsPRBatchUploadedSelected())
                                    {
                                        _InvoicePresenter.CreateBUViaPR();
                                        _InvoicePresenter.UpdateUploadStatUploadedPRBatch();
                                    }
                                    else
                                    {
                                        _InvoicePresenter.CreateBU();
                                    }
                                }
                            }
                            catch (Exception error)
                            {
                                _CanCreate = false;
                                _MsgBox.NotifyInterface("Error", error.Message,
                              frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                            }
                        }
                        break;

                    case "INVOICE STAT EXCEL":

                        _InvoicePresenter.Print_InvoiceStat_Excel();

                        break;

                    case "VOID":
                        {
                            _InvoicePresenter.CanVoid();
                            if (_CanVoid)
                            {
                                switch (_qryVoidAPVCriteria.Status)
                                {
                                    case "NEW APV": //Void New APV
                                        _InvoicePresenter.VoidSelectedAPV();
                                        break;

                                    case "POSTED APV": //Update as New APV
                                        _InvoicePresenter.CancelSelectedPostedAPV();
                                        break;

                                    default: //Void APV and Payment
                                        _InvoicePresenter.MegaVoidSelectedAPV();
                                        break;
                                }
                            }
                        }
                        break;

                    //case "VOID APV":
                    //    {
                    //        _InvoicePresenter.CanCancel();
                    //        if (_CanVoid)
                    //        {
                    //            _InvoicePresenter.CancelSelectedAPV();
                    //        }
                    //    }
                    //    break;
                }
            }
        }

        public double ComputePercentage(int Index, int TotalRows)
        {
            double Percentage = (double)Index / TotalRows;
            Percentage = Percentage * 100;

            return Percentage;
        }

        private void BGUpload_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (objUpload != null)
            {
                switch (objUpload.ToString())
                {
                    case "PRINT 2307":
                        {
                            if (_CanPrint)
                            {
                                //_Loading = new frmLoading(this);
                                //_Loading.Show();
                                //_Loading.LoadingUpdate(70,"Generating and saving report");
                                //if (GlobalVar.RefCompany.CompanyCode.Equals("TSPFC"))
                                //{

                                //}
                                //else
                                //{
                                _InvoicePresenter.GetInvoiceToPrint();
                                if (!string.IsNullOrEmpty(_SelectedInvoiceTax))
                                {
                                    _InvoicePresenter.GetWitholdingTaxReport();
                                    //reportViewer.Show();
                                    //_Loading.LoadingUpdate(100, "Printing Completed!");
                                    Print2307(sender, e);
                                }
                                //    for (int i = 0; i < _PrintedInvoiceList.Count; i++)
                                //    {
                                //        _SelectedInvoiceTax = _PrintedInvoiceList[i];
                                //        if (!string.IsNullOrEmpty(_SelectedInvoiceTax))
                                //        {
                                //            _InvoicePresenter.GetWitholdingTaxReport();
                                //            //reportViewer.Show();
                                //            //_Loading.LoadingUpdate(100, "Printing Completed!");
                                //            Print2307(sender, e);
                                //        }
                                //    }
                                //}
                                //_Loading.LoadingUpdate(100, "Finish");
                                _Loading.Close();
                            }
                            Cursor.Current = Cursors.Default;
                            _SelectedInvoiceTax = string.Empty;
                        }
                        break;

                    case "CREATE EROP BATCH":
                    case "CREATE ROP BATCH":
                    case "CREATE CSV BATCH":
                    case "CREATE CSV2 BATCH":
                    case "CREATE CAB/ECAB/ADB BATCH":
                    case "CREATE USB BATCH":
                    case "CREATE SPASV2 BATCH":
                    case "CREATE ESTORE PAYOUT BATCH":
                        {
                            if (_CanCreate)
                            {
                                dgvBatchUploadUploading.DataSource = null;
                                dgvBatchUploadUploading.Columns.Clear();
                                dgvBatchUploadUploading.Rows.Clear();
                                dgvBatchUploadUploading.Refresh();
                                lblBUTotalAmount.Text = string.Empty;
                                lblBUTotalRows.Text = string.Empty;

                                _MsgBox.NotifyInterface("Success", BU_cmbClassID.Text.ToUpper() + " Save Completed!",
                                   frmMessageBox.NotifyInterfaceType.Information,
                                   frmMessageBox.NotifyInterfaceButton.OK);
                            }
                            _Loading.LoadingUpdate(100, "Saving Finish");
                        }
                        break;
                    case "CREATE CSP BATCH":
                        {
                            if (_CanCreate)
                            {
                                dgvBatchUploadUploading.DataSource = null;
                                dgvBatchUploadUploading.Columns.Clear();
                                dgvBatchUploadUploading.Rows.Clear();
                                dgvBatchUploadUploading.Refresh();
                                _MsgBox.NotifyInterface("Success", "CSP Save Completed!",
                                   frmMessageBox.NotifyInterfaceType.Information,
                                   frmMessageBox.NotifyInterfaceButton.OK);
                            }
                            _Loading.LoadingUpdate(100, "Saving Finish");
                        }
                        break;
                    //case "CREATE BATCH UPLOAD VIA PAYMENT REQUEST BATCH":
                    //    {
                    //        _Loading.LoadingUpdate(100, "Creating Finish");
                    //        objUpload = "InvoiceBatchUploadExcelFile";
                    //        _Loading = new frmLoading(this);
                    //        _Loading.Show();
                    //        Cursor.Current = Cursors.WaitCursor;
                    //        BGUpload.RunWorkerAsync();
                    //    }
                    //    break;
                    case "InvoiceDetails":
                        {
                            switch (_CanUpload)
                            {
                                case true:

                                    if (_Clear_Details)
                                    {
                                        dgv_InvoiceDetails.Rows.Clear();
                                    }

                                    for (int i = 0; i < _qrySingleLoaderContents.Count; i++)
                                    {
                                        dgv_InvoiceDetails.Rows.Add("", "", _qrySingleLoaderContents[i].AccountCode,
                                                                  _qrySingleLoaderContents[i].AccountDesc,
                                                                 _qrySingleLoaderContents[i].TerAccountCode,
                                                                  _qrySingleLoaderContents[i].DivAccountCode, _qrySingleLoaderContents[i].DepartmentCode,
                                                                  cmbClassID.Text.ToUpper() == "PAYROLL" ? Convert.ToDecimal(_qrySingleLoaderContents[i].Debit).ToString("N4") : Convert.ToDecimal(_qrySingleLoaderContents[i].Debit).ToString("N2"),
                                                                  cmbClassID.Text.ToUpper() == "PAYROLL" ? Convert.ToDecimal(_qrySingleLoaderContents[i].Credit).ToString("N4") : Convert.ToDecimal(_qrySingleLoaderContents[i].Credit).ToString("N2"),
                                                                  _qrySingleLoaderContents[i].Note);
                                        lblTotalCredit.Text = (Convert.ToDecimal(lblTotalCredit.Text) + (_qrySingleLoaderContents[i].Credit)).ToString();
                                        lblTotalDebit.Text = (Convert.ToDecimal(lblTotalDebit.Text) + (_qrySingleLoaderContents[i].Debit)).ToString();
                                    }
                                    Compute_Disbursement();
                                    GetTotalTaxAndBaseAmount();
                                    //{
                                    //_qryTotalInvoiceDebitCredit = new qryTotalInvoiceDebitCredit();
                                    //_qryTotalInvoiceDebitCredit.TotalCredit = Convert.ToDecimal(lblTotalCredit.Text);
                                    //_qryTotalInvoiceDebitCredit.TotalDebit = Convert.ToDecimal(lblTotalCredit.Text);
                                    lblTotalCredit.Text = Convert.ToDecimal(lblTotalCredit.Text).ToString("N2");
                                    lblTotalDebit.Text = Convert.ToDecimal(lblTotalDebit.Text).ToString("N2");
                                    _MsgBox.NotifyInterface("Success", "File Upload Complete!",
                                    frmMessageBox.NotifyInterfaceType.Information,
                                    frmMessageBox.NotifyInterfaceButton.OK);
                                    //MetroMessageBox.Show(this, " Successfully", "", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    break;
                            }
                            Cursor.Current = Cursors.Arrow;
                            pnl_LoadingBody.Visible = false;
                            LoadingProgress.IsRunning = false;
                            _qrySingleLoaderContents = null;
                            txtUploadInvoiceDetails.Text = "";
                            _Loading.LoadingUpdate(100, "");
                        }
                        break;
                    case "InvoiceBatchUploadExcelFile":
                        {
                            if (_CanUpload)
                            {
                                DataTable DTable;
                                DTable = _Utility.ToDataTable<qryInvoiceBUHdr>(this._qryInvoiceBUHdrs);
                                dgvBatchUploadUploading.DataSource = DTable.DefaultView;
                                //int[] HiddenFields = new int[] { 0 };
                                //_Utility.FormatDataGridView(ref dgvBatchUploadUploading, false, true, true, HiddenFields);
                                int[] HiddenFields = new int[] { 0, 1, 2, 4, 6, 8, 9, 10, 11, 12, 13, 14 };

                                if (dgvBatchUploadUploading.Rows.Count > 0)
                                {
                                    lblBUTotalRows.Text = dgvBatchUploadUploading.RowCount.ToString();
                                    //dgvBatchUploadUploading.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                                    //dgvBatchUploadUploading.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
                                    //dgvBatchUploadUploading.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; 
                                    switch (BU_cmbClassID.Text.ToUpper())
                                    {
                                        case "OTHER PAYABLES":
                                            _Utility.FormatDataGridView(ref dgvBatchUploadUploading, true, true, true, HiddenFields);
                                            _Utility.AddSelectAllToDgv(dgvBatchUploadUploading, "ChkOP_Main");
                                            break;

                                        case "PAYMENT TO SUPPLIERS":
                                            _Utility.FormatDataGridView(ref dgvBatchUploadUploading, true, true, true, HiddenFields);
                                            _Utility.AddSelectAllToDgv(dgvBatchUploadUploading, "ChkPTS_Main");
                                            break;
                                        //case "":

                                        //    break;
                                        default:
                                            _Utility.FormatDataGridView(ref dgvBatchUploadUploading, false, true, true, HiddenFields);
                                            break;
                                    }
                                }
                                ComputeAmountInDgv(lblBUTotalAmount, dgvBatchUploadUploading);
                                cmbBatchUploadFP.Enabled = false;
                            }
                            else
                            {
                                txtBatchUploadFile.Text = "";
                                _Loading.LoadingUpdate(100, "");
                            }
                            Cursor.Current = Cursors.Arrow;
                            
                        }
                        break;
                    case "InvoiceCreateBatchUpload":
                    case "CREATE APV USING CHKBOX":
                        {
                            if (_CanCreate)
                            {
                                if (!_IsPRBatchUploadedSelected())
                                {
                                    string destFile = System.IO.Path.Combine(InvoiceBatch_ServerPath, _GeneratedBatchNo + ".xls");
                                    _Utility.Upload_AttachmentToServer(destFile, txtBatchUploadFile.Text);
                                }
                                _MsgBox.NotifyInterface("Success", "Uploading Complete!",
                                frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                                tab_Invoice.SelectedIndex = 3;
                                InvoiceTransStat_cmbUsername.Text = "ALL";
                                InvoiceTransStat_cmbStatus.Text = "NEW";
                                InvoiceTransStat_btnSearch_Click(sender, e);

                                //ShowInvoicesInfoList(sender, e);
                                //MetroMessageBox.Show(this, "", "Uploaded Successfully",
                                //MessageBoxButtons.OK, MessageBoxIcon.Information);
                                ClearBatchUploadDetails();
                                objUpload = string.Empty;
                                PBarBatchUpload.Visible = false;
                                pnlPBar.Visible = false;
                            }
                            _Loading.LoadingUpdate(100, "");
                        }
                        break;

                    case "INVOICE STAT EXCEL":

                        Cursor.Current = Cursors.Default;

                        break;

                    case "VOID":
                        {
                            _Loading.LoadingUpdate(100, "Void Completed!");
                            if (_CanVoid)
                            {
                                _MsgBox.NotifyInterface("Success", "Void Complete!",
                               frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                                _Utility.Remove_SelecAllInDgv(ref VoidAPV_dgvList, "ChkVoidAPV_Main");
                                VoidAPV_btnLookUp_Click(sender, e);
                            }

                        }

                        break;
                }
            }
        }

        public void ShowInvoicesInfoList(object sender, RunWorkerCompletedEventArgs e)
        {
            //_InvoicePresenter.GetInvoiceTransStat_List_Invoice();
            ////InvoiceTransStat_cmbSearchBy.Text = "Class ID";
            ////InvoiceTransStat_cmbStatus.Text = "NEW";
            ////InvoiceTransStatus_cmbClassID.Text = "ALL"; 

            if (BGInvoiceLookUp.IsBusy)
            {
                BGInvoiceLookUp.CancelAsync();
            }
            objLookUp = "InvoiceTransStat";
            _Loading = new frmLoading(this);
            _Loading.Show();
            _qryInvoiceTransaction = new qryInvoiceTransaction();
            _qryInvoiceTransaction.StartDate = DateTime.Today;
            _qryInvoiceTransaction.EndDate = DateTime.Today;
            _qryInvoiceTransaction.UserName = GlobalVar.TblUser.EmpCode;
            _qryInvoiceTransaction.Reference = InvoiceTransStat_txtReference.Text;
            _qryInvoiceTransaction.Payee = InvoiceTransStat_txtPayee.Text;
            _qryInvoiceTransaction.ClassID = " ";
            _qryInvoiceTransaction.Status = "NEW";
            _qryInvoiceTransaction.Reason = InvoiceTransStat_txtReason.Text;
            Cursor.Current = Cursors.WaitCursor;
            BGInvoiceLookUp.RunWorkerAsync();
            //InvoiceTransStat_btnSearch_Click(sender,e);
        }

        //public void Clean()
        //{
        //    xlWorkBook.Close();
        //    xlApp.Quit();

        //    _Utility.releaseObject(xlWorkSheet);
        //    _Utility.releaseObject(xlWorkBook);
        //    _Utility.releaseObject(xlApp);

        //    txtUploadInvoiceDetails.Invoke(new Action(() => txtUploadInvoiceDetails.Text = ""));
        //    Cursor.Current = Cursors.Default;
        //    pnl_LoadingBody.Invoke(new Action(() => pnl_LoadingBody.Visible = false));
        //}

        private void BGUpload_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            //switch (objUpload.ToString())
            //{
            //    case "INVOICE STAT EXCEL":
            //    case "InvoiceBatchUploadExcelFile":
            //    case "VOID APV":
            //    case "InvoiceDetails":
            //    case "CREATE CSP BATCH":
            //    case "CREATE ROP BATCH":
            //    case "CREATE EROP BATCH":
            //    case "CREATE CSV BATCH":
            //    case "CREATE CSV2 BATCH":
            //    case "CREATE CAB/ECAB/ADB BATCH":
            //    case "CREATE USB BATCH":

            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

            //        break;

            //    default:
            //        lbl_Loading.Text = Convert.ToString(e.ProgressPercentage);
            //        break;
            //}
        }

        //public IList<qryExcelFileContent> qryExcelFileContent
        //{
        //    set { _qryExcelFileContent = value; }
        //}

        public string SourceFile
        {
            get
            {
                return _Destfile;
            }
        }

        public DataTable Dt
        {
            get
            {
                return Presenter_DataTable;
            }
            set { Presenter_DataTable = value; }
        }

        public qrySingleLoaderContents qryExcelFileContent
        {
            get { return _CheckFile; }
        }

        public IList<qryPostingInvoiceList> qryInvoiceList
        {
            set
            {
                _qryPostingInvoiceList = value;
                //int[] hiddenFields = new int[] { }; 
                //hiddenFields = new int[]
                //                {
                //                  3 
                //                }; 
            }
        }


        private void dgv_InvoicePosting_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref dgv_InvoicePosting, e);
            ((MaterialSkin.Controls.MaterialCheckBox)dgv_InvoicePosting.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkInvoicePosting_Main").ToUpper()).FirstOrDefault()).Checked =
               dgv_InvoicePosting.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == dgv_InvoicePosting.RowCount;

            //RefreshDgvChkBox(dgv_InvoicePosting);
            //CheckStateDgv(dgv_InvoicePosting);
        }

        private void dgv_InvoicePosting_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            //if (e.Button == MouseButtons.Left)
            //{
            try
            {
                if (e.RowIndex >= 0)
                {
                    dgv_InvoicePosting.CurrentCell = dgv_InvoicePosting.Rows[e.RowIndex].Cells[e.ColumnIndex];

                    dgv_InvoicePosting.Rows[e.RowIndex].Selected = true;
                    dgv_InvoicePosting.Focus();

                    _SelectedInvoiceParameter = dgv_InvoicePosting.Rows[e.RowIndex].Cells[1].Value.ToString();
                }
            }
            catch (Exception)
            {

            }
            //}
        }

        private void TsMenuView_Click(object sender, EventArgs e)
        {

            //if (!string.IsNullOrEmpty(_ClickedBURefNo) && dgvBatchUploadUploading.CurrentCell != null)
            //{
            //    _SelectedBURefNo = _ClickedBURefNo;
            //    EditSelectedBU();
            //} 
        }

        //private void dgv_InvoicePosting_MouseClick(object sender, MouseEventArgs e)
        //{
        //    if (e.Button == System.Windows.Forms.MouseButtons.Right)
        //    {
        //        ContMenuView.Show(Cursor.Position.X, Cursor.Position.Y);
        //    }
        //} 

        public string SelectedInvoiceParameter
        {
            get
            {
                return _SelectedInvoiceParameter;
            }
        }

        private void btn_PostingRefresh_Click(object sender, EventArgs e)
        {
            //_InvoicePresenter.readInvoiceListForPosting();
            //_InvoicePresenter.readBatchNumbers();
            //cmbSearchBy.Text = "";
            //cmbSearchBy.SelectedIndex = -1;
            //dgv_InvoicePosting.DataSource = null;
            _Utility.Remove_SelecAllInDgv(ref dgv_InvoicePosting, "ChkInvoicePosting_Main");
            _Utility.Clear(PostingPanel_DataGrid);
            lblTotalChecked.Text = "0";
            lblTotalInvoice.Text = "0";
            HidePanel_Posting();
            LoadReferences();
            metroLabel29.Visible = false;
            Posting_txtSearchGrid.Visible = false;
        }

        private void btn_ApproveInvoice_Click(object sender, EventArgs e)
        {

            ApproveInvoice();
        }

        public void ApproveInvoice()
        {
            if (_Utility.DgvHasChecked(dgv_InvoicePosting) && !BGPosting.IsBusy)
            {
                if (_MsgBox.NotifyInterface("POSTING", "Are you sure to POST this Invoice?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    //_frmDeleteBox = new frmDeleteBox();
                    //string Post = "all selected items?";
                    //if (_frmDeleteBox.ShowConfirmDialog(ref Post, frmDeleteBox.InputDialogType.Post) == DialogResult.Yes)
                    //{ 
                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    _InvoiceList_ForPosting = new List<string>();
                    _InvoiceList_ForPosting = dgv_InvoicePosting.Rows
                         .OfType<DataGridViewRow>()
                         .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                         .Select(r => r.Cells[1].Value.ToString())
                         .ToList();
                    _PostingDate = Posting_dtpPostingDate.Value;
                    objPosting = "INVOICE POSTING";
                    BGPosting.RunWorkerAsync();
                    Cursor.Current = Cursors.WaitCursor;
                    //}
                }
            }
            return;
        }

        private void TabControl_Body_Selected(object sender, TabControlEventArgs e)
        {
            switch (e.TabPage.Name)
            {
                //case "tab_Posting":
                //    //btn_PostingRefresh_Click(sender, e );
                //    //_InvoicePresenter.readRefFormOfPayment(); 
                //    //tab_Invoice.SelectedIndex = 2;

                //    break;

                case "tab_MakeInvoice":
                    MakeInvoice_cmbSearchRequest.SelectedIndex = 0;
                    break;

                case "tab_BatchList":

                    DisplayBatchInvoiceList();

                    break;

                case "tab_InvoiceStatus":
                    //InvoiceTransStat_cmbVendor.DisplayMember = "VendorName";
                    //InvoiceTransStat_cmbVendor.ValueMember = "VendorNameValue";
                    //InvoiceTransStat_cmbVendor.DataSource = _InvoiceTransStat_VendorList.Select(a => new
                    //{
                    //    VendorName = a.VendorName,
                    //    VendorNameValue = a.VendorNameValue
                    //}).OrderBy(x => x.VendorNameValue).ToList(); 
                    break;
            }
        }

        private void btn_PostingLookUp_Click(object sender, EventArgs e)
        {
            PostingLookUp_Function();
        }

        private void PostingLookUp_Function()
        {
            if (BGInvoiceLookUp.IsBusy)
            {
                return;
            }

            objLookUp = "SEARCH FOR POSTING";
            _Loading = new frmLoading(this);
            _Loading.Show();
            _qryInvoicePosting = new qryInvoicePosting();
            _qryInvoicePosting.StartDate = Posting_dtpStartDate.Value.Date;
            _qryInvoicePosting.EndDate = Posting_dtpEndDate.Value.Date;
            _qryInvoicePosting.UserName = "";
            _qryInvoicePosting.Payee = "";
            if (cmbSearchUsername.SelectedValue != null)
            {
                _qryInvoicePosting.UserName = cmbSearchUsername.SelectedValue.ToString();
            }
            _qryInvoicePosting.Payee = "";
            //if (Posting_cmbPayee.SelectedValue != null)
            //{
            //    _qryInvoicePosting.Payee = Posting_cmbPayee.SelectedValue.ToString();
            //}
            _qryInvoicePosting.ClassID = Posting_cmbUserAndClassID.SelectedValue.ToString();
            Cursor.Current = Cursors.WaitCursor;
            BGInvoiceLookUp.RunWorkerAsync();
        }

        public IList<RefPaymentType> RefPaymentType
        {
            set
            {
                _RefPaymentType = value;
            }
        }

        public int GetPaymentID(string PaymentDesc)
        {
            return _Utility.GetPaymentID(PaymentDesc, ref _RefPaymentType);
        }

        public string GetPaymentDesc(int PaymentInt)
        {
            string paymentDesc = string.Empty;
            foreach (RefPaymentType item in _RefPaymentType)
            {
                if (item.PaymentID == PaymentInt)
                {
                    paymentDesc = item.PaymentDesc;
                    break;
                }
            }
            return paymentDesc;
        }

        public string GetAccountNumber()
        {
            string AccNumber = "Empty";
            if (cmbTypeOfPayment.SelectedValue != null)
            {
                AccNumber = cmbTypeOfPayment.SelectedValue.ToString();
            }
            return AccNumber;
        }

        private void ComputeAmountInDgv(Label lbl, DataGridView Dgv)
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

        private void dgv_InvoicePosting_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            //if (cmbSearchBy.Text != "Batch No.")
            //{
            //int[] HiddenFields = new int[] { 9 };
            ////    _Utility.FormatDataGridView(ref dgv_InvoicePosting, true, true, true, HiddenFields);
            ////}
            ////else
            ////{
            //_Utility.FormatDataGridView(ref dgv_InvoicePosting, true, true, true, HiddenFields);
            ////}

            //_Utility.AddSelectAllToDgv(dgv_InvoicePosting, "ChkInvoicePosting_Main");
            //ComputeAmountInPostingInvoice(lblTotalInvoice, dgv_InvoicePosting);
            //if (dgv_InvoicePosting.Rows.Count > 0)
            //{
            //    metroLabel29.Visible = true;
            //    Posting_txtSearchGrid.Visible = true;
            //}
            dgv_InvoicePosting.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv_InvoicePosting.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            dgv_InvoicePosting.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dgv_InvoicePosting_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            //ComputeAmountInPostingInvoice(lblTotalInvoice, dgv_InvoicePosting);
            //_Utility.AddSelectAllToDgv(dgv_InvoicePosting, "ChkInvoicePosting_Main");
            //if (dgv_InvoicePosting.Rows.Count <= 0)
            //{
            //    metroLabel29.Visible = false;
            //    Posting_txtSearchGrid.Visible = false;
            //}
        }

        private void txtBatchUploadFile_ButtonClick(object sender, EventArgs e)
        {

        }


        private void txtBatchUploadFile_Click(object sender, EventArgs e)
        {
            _Utility.SelectExcelFile(ref txtBatchUploadFile);
            objUpload = "InvoiceBatchUploadExcelFile";
            if (BGUpload.IsBusy == false && !string.IsNullOrEmpty(txtBatchUploadFile.Text) && objUpload != null)
            {
                //_InvoicePresenter.GenerateBatchNo();
                string filename = System.IO.Path.GetFileName(txtBatchUploadFile.Text);
                //pnlInvoiceMainPanel.Enabled = false;
                Cursor.Current = Cursors.WaitCursor;
                //pnlBatchUploadLoading.Visible = true;
                _Loading = new frmLoading(this);
                _Loading.Show();
                _Destfile = txtBatchUploadFile.Text;
                _PaymentType = GetPaymentID(cmbBatchUploadFP.Text.Substring(0, cmbBatchUploadFP.Text.IndexOf("-")).TrimEnd());
                _AccountNo = cmbBatchUploadFP.SelectedValue.ToString();

                BGUpload.RunWorkerAsync();
            }

        }

        private void dgvWithHoldingTaxComputation_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            Label InvDet = new Label(); Label Deb = new Label(); Label Cre = new Label();
            ComputeDebitCredit(dgvWithHoldingTaxComputation, InvDet, Deb, Cre, lblTotalTax);
        }

        public bool CanUpload
        {
            get
            {
                return _CanUpload;
            }
            set
            {
                _CanUpload = value;
            }
        }

        public IList<qryBatchLoaderContents> qryBatchLoaderList
        {
            get { return _qryBatchLoaderContents; }
            set
            {
                _qryBatchLoaderContents = new List<qryBatchLoaderContents>();
                _qryBatchLoaderContents = value;
            }
        }

        public IList<qryInvoiceBU_ExcelDetails_RF> qryInvoiceBU_ExcelDetails_RF
        {
            get { return _qryInvoiceBU_ExcelDetails_RF; }
            set
            {
                _qryInvoiceBU_ExcelDetails_RF = value;
            }
        }

        //public void BatchUpload()
        //{
        //    //_qryInvoiceBUExcelDtls = new List<qryInvoiceBUHdr>();

        //    //try
        //    //{
        //    //    if (!_IsPRBatchUploadedSelected())
        //    //    {
        //            //_InvoicePresenter.CheckClassIDIfRF();


        //    //        string PaymentDesc = string.Empty;
        //    //        string AccountNo = string.Empty;
        //    //        DateTime _DT = new DateTime();

        //    //        _qryInvoiceBU_ExcelDetails = new List<qryInvoiceBU_ExcelDetails>();
        //    //        _qryInvoiceBU_ExcelDetails = (from DataRow dr in Presenter_DataTable.Rows
        //    //                                      select new qryInvoiceBU_ExcelDetails()
        //    //                                      {
        //    //                                          Index = dr[0].ToString(),
        //    //                                          Reference_No = dr[4].ToString(),
        //    //                                          Class_ID = dr[2].ToString(),
        //    //                                          Vendor_ID = dr[5].ToString(),
        //    //                                          //Vendor_LN = dr[4].ToString(),
        //    //                                          //Vendor_FN = dr[5].ToString(),
        //    //                                          //Vendor_MN = dr[6].ToString(),
        //    //                                          Vendor_CompanyName = dr[6].ToString(),
        //    //                                          Vendor_CheckName = dr[7].ToString(),
        //    //                                          //Vendor_ATC = dr[8].ToString(),
        //    //                                          //Vendor_BankAccountNo = dr[9].ToString(),
        //    //                                          Account_DeptCode = dr[8].ToString(),
        //    //                                          DEBIT_AMOUNT = string.IsNullOrEmpty(dr[9].ToString()) ? 0.00M : Convert.ToDecimal(dr[9].ToString()),
        //    //                                          DEBIT_INPUT = string.IsNullOrEmpty(dr[10].ToString()) ? 0.00M : Convert.ToDecimal(dr[10].ToString()),
        //    //                                          CREDIT_WTAX = string.IsNullOrEmpty(dr[11].ToString()) ? 0.00M : Convert.ToDecimal(dr[11].ToString()),
        //    //                                          CREDIT_MISC = string.IsNullOrEmpty(dr[12].ToString()) ? 0.00M : Convert.ToDecimal(dr[12].ToString()),
        //    //                                          CREDIT_AP = string.IsNullOrEmpty(dr[13].ToString()) ? 0.00M : Convert.ToDecimal(dr[13].ToString()),
        //    //                                          Reason = dr[3].ToString(),
        //    //                                          PaymentType = GetPaymentID(PaymentDesc),
        //    //                                          AccountNo = AccountNo,
        //    //                                          InvoiceDate = string.IsNullOrEmpty(dr[1].ToString()) ? "" : dr[1].ToString(),
        //    //                                      }).ToList();
        //    //    }
        //    //    _CanUpload = true;
        //    //}
        //    //catch (Exception e)
        //    //{
        //    //    _CanUpload = false;
        //    //    _MsgBox.NotifyInterface("Error", e.Message,
        //    //                  frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
        //    //}
        //}



        public IList<qryInvoiceBUDtl> qryInvoiceBUDtls
        {
            get
            {
                return _qryInvoiceBUDtls;
            }
            set
            {
                _qryInvoiceBUDtls = value;
            }
        }

        //public string BUTypeOfPayment
        //{
        //    get { throw new NotImplementedException(); }
        //}

        private void dgvBatchUploadUploading_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            //for (int i = 0; i < dgvBatchUploadUploading.Columns.Count - 1; i++)
            //{
            //    dgvBatchUploadUploading.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            //}
            //dgvBatchUploadUploading.Columns[dgvBatchUploadUploading.Columns.Count - 1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            //for (int i = 0; i < dgvBatchUploadUploading.Columns.Count; i++)
            //{
            //    int colw = dgvBatchUploadUploading.Columns[i].Width;
            //    dgvBatchUploadUploading.Columns[i].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            //    dgvBatchUploadUploading.Columns[i].Width = colw;
            //}

            //int[] HiddenFields = new int[] { 0, 1, 2, 4, 6, 8, 9, 10, 11, 12, 13, 14 };

            //if (dgvBatchUploadUploading.Rows.Count > 0)
            //{
            //    lblBUTotalRows.Text = dgvBatchUploadUploading.RowCount.ToString();
            //    dgvBatchUploadUploading.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            //    dgvBatchUploadUploading.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            //    dgvBatchUploadUploading.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //    _Utility.FormatDataGridView(ref dgvBatchUploadUploading, false, true, true, HiddenFields);
            //}
            dgvBatchUploadUploading.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvBatchUploadUploading.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            dgvBatchUploadUploading.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dgvBatchUploadUploading_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //_Utility.CheckItemOnDgv(ref dgvBatchUploadUploading, e);
            //RefreshDgvChkBox(dgvBatchUploadUploading);
            //CheckStateDgv(dgvBatchUploadUploading); 
            if (e.RowIndex < 0)
            {
                return;
            }
            if (dgvBatchUploadUploading.Rows[e.RowIndex].Cells[0].GetType().Name == "DataGridViewCheckBoxCell")
            {
                _Utility.CheckItemOnDgv(ref dgvBatchUploadUploading, e);
                switch (objLookUp.ToString())
                {
                    case "CREATE CSP":
                        ((MaterialSkin.Controls.MaterialCheckBox)dgvBatchUploadUploading.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkCSP_Main").ToUpper()).FirstOrDefault()).Checked =
                   dgvBatchUploadUploading.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == dgvBatchUploadUploading.RowCount;
                        break;
                    case "CREATE ROP":
                        ((MaterialSkin.Controls.MaterialCheckBox)dgvBatchUploadUploading.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkROP_Main").ToUpper()).FirstOrDefault()).Checked =
                   dgvBatchUploadUploading.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == dgvBatchUploadUploading.RowCount;
                        break;

                    default:
                        switch (BU_cmbClassID.Text.ToUpper())
                        {
                            case "OTHER PAYABLES":
                                ((MaterialSkin.Controls.MaterialCheckBox)dgvBatchUploadUploading.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkOP_Main").ToUpper()).FirstOrDefault()).Checked =
                   dgvBatchUploadUploading.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == dgvBatchUploadUploading.RowCount;
                                break;
                            case "PAYMENT TO SUPPLIERS":
                                ((MaterialSkin.Controls.MaterialCheckBox)dgvBatchUploadUploading.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkPTS_Main").ToUpper()).FirstOrDefault()).Checked =
                   dgvBatchUploadUploading.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == dgvBatchUploadUploading.RowCount;
                                break;
                        }
                        break;
                }
            }
        }

        private void dgvBatchUploadUploading_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            //ComputeAmountInDgv(lblBUTotalAmount, dgvBatchUploadUploading);

            if (dgvBatchUploadUploading.Rows.Count <= 0)
            {
                //lblBUTotalRows.Text = dgvBatchUploadUploading.RowCount.ToString();
                //_Utility.Remove_SelecAllInDgv(ref dgvBatchUploadUploading, "ChkCSP_Main");
                //_Utility.Remove_SelecAllInDgv(ref dgvBatchUploadUploading, "ChkROP_Main");
            }
            else
            {
                cmbBatchUploadFP.Enabled = true;
            }

        }

        public string ClickedBURefNo
        {
            get { return _ClickedBURefNo; }
        }

        public string FormOfPymntSelectedVal
        {
            get
            {
                string AccountNo = string.Empty;
                cmbBatchUploadFP.Invoke(new Action(() => AccountNo = cmbBatchUploadFP.SelectedValue.ToString()));
                return AccountNo;
            }
        }

        public int FormOfPymntID
        {
            get
            {
                string PaymentDesc = string.Empty;
                cmbBatchUploadFP.Invoke(new Action(() => PaymentDesc = cmbBatchUploadFP.Text.Substring(0, cmbBatchUploadFP.Text.IndexOf("-")).TrimEnd()));
                return GetPaymentID(PaymentDesc);
            }
        }

        public string BGUpload_Report_Message
        {
            set { BGUpload.ReportProgress(_BGW_BU_Percentage, value); }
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

        private void dgvBatchUploadUploading_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                try
                {
                    if (e.RowIndex >= 0)
                    {
                        dgvBatchUploadUploading.CurrentCell = dgvBatchUploadUploading.Rows[e.RowIndex].Cells[e.ColumnIndex];
                        dgvBatchUploadUploading.Rows[e.RowIndex].Selected = true;
                        dgvBatchUploadUploading.Focus();

                        _ClickedBURefNo = dgvBatchUploadUploading.Rows[e.RowIndex].Cells[3].Value.ToString();
                    }
                }
                catch (Exception)
                {

                }
            }
        }

        private void btnBU_Clear_Click(object sender, EventArgs e)
        {
            dgvBatchUploadUploading.DataSource = null;
            txtBatchUploadFile.Text = string.Empty;
            BU_txtSearchUploadedBatch.Text = string.Empty;
            cmbBatchUploadFP.Enabled = true;
            pnl_LoadingBody.Visible = false;
            _qrySingleLoaderContents = null;
            _qryInvoiceBUHdrs = new List<qryInvoiceBUHdr>();
            BGUpload.CancelAsync();
            lblBUTotalAmount.Text = string.Empty;
            lblBUTotalRows.Text = string.Empty;
            //_qryInvoiceBUHdrs.Clear();
            //RefreshDgvChkBox(dgvBatchUploadUploading);
            //CheckStateDgv(dgvBatchUploadUploading);
        }

        private void btnBU_Save_Click(object sender, EventArgs e)
        {
            if (dgvBatchUploadUploading.Rows.Count <= 0)
            {
                return;
            }
            if (BGUpload.IsBusy)
            {
                return;
            }
            try
            {
                if (_MsgBox.NotifyInterface(BU_cmbSelectTrans.Text.ToUpper(), "Are you sure to SAVE/UPLOAD?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    if (BU_cmbSelectTrans.Text == "Search Uploaded Batch Request")
                    {
                        switch (BU_cmbClassID.Text.ToUpper())
                        {
                            case "CAB/ECAB/ADB":
                                if (dgvBatchUploadUploading.Rows.Count <= 0)
                                {
                                    return;
                                }
                                //_PaymentType = GetPaymentID(cmbBatchUploadFP.Text.Substring(0, cmbBatchUploadFP.Text.IndexOf("-")).TrimEnd());
                                //_AccountNo = cmbBatchUploadFP.SelectedValue.ToString();
                                objUpload = "CREATE CAB/ECAB/ADB BATCH";
                                _BU_APVDate = BU_dtpAPVDate.Value;
                                break;

                            case "USB":
                                if (dgvBatchUploadUploading.Rows.Count <= 0)
                                {
                                    return;
                                }
                                //_PaymentType = GetPaymentID(cmbBatchUploadFP.Text.Substring(0, cmbBatchUploadFP.Text.IndexOf("-")).TrimEnd());
                                //_AccountNo = cmbBatchUploadFP.SelectedValue.ToString();
                                //_Loading = new frmLoading(this);
                                //_Loading.Show();
                                objUpload = "CREATE USB BATCH";
                                _BU_APVDate = BU_dtpAPVDate.Value;
                                break;
                            case "CSV2":
                                if (dgvBatchUploadUploading.Rows.Count <= 0)
                                {
                                    return;
                                }
                                //_PaymentType = GetPaymentID(cmbBatchUploadFP.Text.Substring(0, cmbBatchUploadFP.Text.IndexOf("-")).TrimEnd());
                                //_AccountNo = cmbBatchUploadFP.SelectedValue.ToString();
                                //_Loading = new frmLoading(this);
                                //_Loading.Show();
                                objUpload = "CREATE CSV2 BATCH";
                                _BU_APVDate = BU_dtpAPVDate.Value;

                                break;
                            case "CSV":
                                if (dgvBatchUploadUploading.Rows.Count <= 0)
                                {
                                    return;
                                }
                                //_PaymentType = GetPaymentID(cmbBatchUploadFP.Text.Substring(0, cmbBatchUploadFP.Text.IndexOf("-")).TrimEnd());
                                //_AccountNo = cmbBatchUploadFP.SelectedValue.ToString();
                                //_Loading = new frmLoading(this);
                                //_Loading.Show();
                                objUpload = "CREATE CSV BATCH";
                                _BU_APVDate = BU_dtpAPVDate.Value;

                                break;
                            case "ROP":
                                if (dgvBatchUploadUploading.Rows.Count <= 0)
                                {
                                    return;
                                }
                                //_PaymentType = GetPaymentID(cmbBatchUploadFP.Text.Substring(0, cmbBatchUploadFP.Text.IndexOf("-")).TrimEnd());
                                //_AccountNo = cmbBatchUploadFP.SelectedValue.ToString();
                                //_Loading = new frmLoading(this);
                                //_Loading.Show();
                                objUpload = "CREATE ROP BATCH";
                                _BU_APVDate = BU_dtpAPVDate.Value;
                                //_InvoiceList_ForAPVTrxBatch = dgvBatchUploadUploading.Rows.OfType<DataGridViewRow>()
                                ////.Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                                //.Select(r => r.Cells[1].Value.ToString()).ToList();
                                break;
                            case "EROP":
                                if (dgvBatchUploadUploading.Rows.Count <= 0)
                                {
                                    return;
                                }
                                //_PaymentType = GetPaymentID(cmbBatchUploadFP.Text.Substring(0, cmbBatchUploadFP.Text.IndexOf("-")).TrimEnd());
                                //_AccountNo = cmbBatchUploadFP.SelectedValue.ToString();
                                //_Loading = new frmLoading(this);
                                //_Loading.Show();
                                objUpload = "CREATE EROP BATCH";
                                _BU_APVDate = BU_dtpAPVDate.Value;
                                //_InvoiceList_ForAPVTrxBatch = dgvBatchUploadUploading.Rows.OfType<DataGridViewRow>()
                                ////.Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                                //.Select(r => r.Cells[1].Value.ToString()).ToList();
                                break;
                            case "CSP":
                                if (!_Utility.DgvHasChecked(dgvBatchUploadUploading))
                                {
                                    return;
                                }
                                //_PaymentType = GetPaymentID(cmbBatchUploadFP.Text.Substring(0, cmbBatchUploadFP.Text.IndexOf("-")).TrimEnd());
                                //_AccountNo = cmbBatchUploadFP.SelectedValue.ToString();
                                //_Loading = new frmLoading(this);
                                //_Loading.Show();
                                objUpload = "CREATE CSP BATCH";
                                _BU_APVDate = BU_dtpAPVDate.Value;
                                _InvoiceList_ForAPVTrxBatch = dgvBatchUploadUploading.Rows
                                .OfType<DataGridViewRow>()
                                .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                                .Select(r => r.Cells[2].Value.ToString())
                                .ToList();
                                //_SelectedBatchName = BU_txtSearchUploadedBatch.Text;
                                break;

                            case "OTHER PAYABLES":
                            case "PAYMENT TO SUPPLIERS":
                                if (!_Utility.DgvHasChecked(dgvBatchUploadUploading))
                                {
                                    return;
                                }
                                //_PaymentType = GetPaymentID(cmbBatchUploadFP.Text.Substring(0, cmbBatchUploadFP.Text.IndexOf("-")).TrimEnd());
                                //_AccountNo = cmbBatchUploadFP.SelectedValue.ToString();
                                //_Loading = new frmLoading(this);
                                //_Loading.Show();
                                objUpload = "CREATE APV USING CHKBOX";
                                _BU_APVDate = BU_dtpAPVDate.Value;
                                _InvoiceList_ForAPVTrxBatch = dgvBatchUploadUploading.Rows
                                .OfType<DataGridViewRow>()
                                .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                                .Select(r => r.Cells[4].Value.ToString())
                                .ToList();
                                break;

                            case "ESTORE PAYOUT":
                                objUpload = "CREATE ESTORE PAYOUT BATCH";
                                break;

                            default:
                                //objUpload = "InvoiceCreateBatchUpload";
                                if (_qryDataSource != null)
                                {
                                    switch (_qryDataSource.SystemCode.ToUpper())
                                    {
                                        case "SPASV2":
                                            objUpload = "CREATE SPASV2 BATCH";
                                            break;

                                        default:
                                            break;
                                    }
                                }
                                else
                                {
                                    objUpload = "InvoiceCreateBatchUpload";
                                }
                                break;
                        }
                        _Loading = new frmLoading(this);
                        _Loading.Show();
                    }
                    else
                    {
                        objUpload = "InvoiceCreateBatchUpload";
                        _Loading = new frmLoading(this);
                        _Loading.Show();
                    }

                    _PaymentType = GetPaymentID(cmbBatchUploadFP.Text.Substring(0, cmbBatchUploadFP.Text.IndexOf("-")).TrimEnd());
                    _AccountNo = cmbBatchUploadFP.SelectedValue.ToString();
                    Cursor.Current = Cursors.WaitCursor;
                    PBarBatchUpload.Visible = true;
                    BGUpload.RunWorkerAsync();
                }
            }
            catch (Exception)
            {

                throw;
            }
        }

        public int PBar_BatchUpload
        {
            set
            {
                PBarBatchUpload.Invoke(new Action(() => PBarBatchUpload.Value = value));
            }
        }

        public void ClearBatchUploadDetails()
        {
            dgvBatchUploadUploading.DataSource = null;
            //_qryInvoiceBUHdrs.Clear();
            //_qryInvoiceBUDtls.Clear();
        }

        public string InvoiceType
        {
            get { return cmbInvoiceType.Text; }
        }

        //public List<string> FormOfPaymentList
        //{
        //    set { FormOfPaymentList = value; }
        //}

        public string GeneratedBatchNo
        {
            get
            {
                return _GeneratedBatchNo;
            }
            set
            {
                _GeneratedBatchNo = value;
            }
        }

        public List<TblBatchUploadInvoiceHdr> BatchInvoiceList
        {
            get
            {
                return _BatchNoList;
            }
            set
            {

                //lblBatchUploadStat.Invoke(new Action(() => lblBatchUploadStat.Text = "Uploading Details"));
                DataTable DTable;
                //int[] HiddenFields = new int[] { 1, 2, 3, 4, 5};
                DTable = _Utility.ToDataTable<TblBatchUploadInvoiceHdr>(value);
                //dgvBatchNo.DataSource = DTable.DefaultView;
            }
        }

        private void DisplayBatchInvoiceList()
        {
            //dgvBatchNo.DataSource = null;
            //dgvBatchNo.Columns.Clear();
            //_InvoicePresenter.readBatchInvoiceList();
            //_Utility.FormatDataGridView(ref dgvBatchNo, false, true, true);
            ////dgvBatchNo.Columns["BatchNo"].HeaderText = "Batch No";
            ////DataGridViewCheckBoxColumn ck = new DataGridViewCheckBoxColumn();
            ////dgvBatchNo.DataSource = _BatchNoList.GroupBy(a => a.BatchNo).Select(grp => grp.First()).ToList();
            //dgvBatchNo.DataSource = _BatchNoList.OrderBy(a => a.BatchNo).Select(a => new { BatchNo = a.BatchNo }).Distinct().ToList();
            ////dgvBatchNo.Columns.Insert(0, ck);
            ////dgvBatchNo.Columns[0].Width = 50;
        }

        private void cmbSearchBy_SelectionChangeCommitted_1(object sender, EventArgs e)
        {
            //switch (cmbSearchBy.Text)
            //{
            //    case "":
            //        HidePanel_Posting();
            //        break;
            //    case "APV No.": 
            //        HidePanel_Posting();
            //        lblSearchEngine.Text = "APV No:";
            //        pnlSearchByEncode.Dock = DockStyle.Top;
            //        PanelAnimation.ShowAnimation(pnlSearchByEncode,35);

            //        break; 
            //    case "PR No.":
            //        HidePanel_Posting();
            //        lblSearchEngine.Text = "PR No:";
            //        pnlSearchByEncode.Dock = DockStyle.Top;
            //        PanelAnimation.ShowAnimation(pnlSearchByEncode, 35);
            //        break; 
            //    case "Batch No.":
            //        if (!BGInvoiceLookUp.IsBusy)
            //        {
            //            objLookUp = "BATCH INVOICE LIST";
            //            Cursor.Current = Cursors.WaitCursor;
            //            BGInvoiceLookUp.RunWorkerAsync(); 
            //        }
            //        break;  
            //    //case "APV Date":
            //    //    HidePanel();
            //    //    pnlSearchByDate.Dock = DockStyle.Top;
            //    //    PanelAnimation.ShowAnimation(pnlSearchByDate, 35);
            //    //    break; 
            //    case "Class ID":
            //        //if (cmbSearchClassID.Height == 0)
            //        //{
            //              HidePanel_Posting();
            //              pnlSearchByClassID.Dock = DockStyle.Top;
            //              PanelAnimation.ShowAnimation(pnlSearchByClassID, 35);
            //              //cmbSearchClassID.CreateControl();
            //              //cmbSearchClassID.SelectedIndex = 0;
            //        //}
            //        break;
            //    case "Username":
            //        //if (pnlUsername.Height == 0)
            //        //{
            //            HidePanel_Posting();
            //            pnlSearchByUsername.Dock = DockStyle.Top;
            //            PanelAnimation.ShowAnimation(pnlSearchByUsername, 35);
            //            //cmbSearchUsername.CreateControl();
            //            //cmbSearchUsername.SelectedIndex = 0;
            //        //}
            //        break;
            //    //case "Status":
            //    //    //if (pnlStatus.Height == 0)
            //    //    //{
            //    //        HidePanel();
            //    //        pnlStatus.Dock = DockStyle.Top;
            //    //        PanelAnimation.ShowAnimation(pnlStatus, 35);
            //    //        //cmbSearchStatus.CreateControl();
            //    //        //cmbSearchStatus.SelectedIndex = 0;
            //    //    //}
            //    //    break;
            //    case "FOP":
            //        HidePanel_Posting();
            //        pnlSearchByFOP.Dock = DockStyle.Top;
            //        PanelAnimation.ShowAnimation(pnlSearchByFOP, 35); 
            //        cmbTypeOfPayment.CreateControl();
            //        cmbTypeOfPayment.SelectedIndex = 0;
            //        break;
            //}
            //dgv_InvoicePosting.Hide();
            //dgv_InvoicePosting.DataSource = null;
            //lblTotalChecked.Text = "0";
            //lblTotalInvoice.Text = "0";
            //PanelAnimation.HideAnimation(pnlTotalCheckedInvoice); 
        }

        private void HidePanel_Posting()
        {
            //if (Posting_pnlPostingDate.Height > 0)
            //{
            //    PanelAnimation.HideAnimation(Posting_pnlPostingDate);
            //}
        }

        private void HidePanel_InvoiceTransStat()
        {
            //if (InvoiceTransStat_pnlClassID.Height != 0)
            //{
            //    PanelAnimation.HideAnimation(InvoiceTransStat_pnlClassID);
            //    InvoiceTransStat_pnlClassID.Dock = DockStyle.None;
            //}
            //if (InvoiceTransStat_pnlUsername.Height != 0)
            //{
            //    PanelAnimation.HideAnimation(InvoiceTransStat_pnlUsername);
            //    InvoiceTransStat_pnlUsername.Dock = DockStyle.None;
            //}
            //if (InvoiceTransStat_pnlVendor.Height != 0) 
            //{
            //    PanelAnimation.HideAnimation(InvoiceTransStat_pnlVendor);
            //    InvoiceTransStat_pnlVendor.Dock = DockStyle.None;
            //}
        }

        public List<string> BatchNoList
        {
            get
            {
                //return _BatchNumbers;
                return _BatchNumbers;
            }
            set
            {
                _BatchNumbers = new List<string>();
                _BatchNumbers = value;
            }
        }

        private void cmbSearchBatchNo_SelectionChangeCommitted(object sender, EventArgs e)
        {

        }

        public string BatchNo
        {
            get
            { throw new NotImplementedException(); }
            //get { return cmbSearchBatchNo.SelectedItem.ToString(); }
        }

        private void btnSearchFOP_Click(object sender, EventArgs e)
        {

        }

        private void ComputeCheckedInvoice(ref DataGridView dgv, DataGridViewCellEventArgs e)
        {
            Decimal _total = Convert.ToDecimal(lblTotalChecked.Text);
            int _SelectedRow = Convert.ToInt32(lblTotalInvoice.Text);

            if (e.ColumnIndex == dgv.Columns[0].Index)
            {
                DataGridViewRow rw = (DataGridViewRow)dgv.Rows[e.RowIndex];
                switch (Convert.ToBoolean(rw.Cells[0].Value))
                {
                    case true:
                        PanelAnimation.ShowAnimation(pnlTotalCheckedInvoice, 15);
                        //if (cmbSearchBy.Text == "Batch No.")
                        //{
                        //    _total += Convert.ToDecimal(rw.Cells[3].Value);
                        //}
                        //else
                        //{
                        _total += Convert.ToDecimal(rw.Cells[6].Value);
                        //}
                        _SelectedRow = _SelectedRow + 1;
                        break;

                    case false:
                        PanelAnimation.ShowAnimation(pnlTotalCheckedInvoice, 15);
                        //if (cmbSearchBy.Text == "Batch No.")
                        //{
                        //    _total -= Convert.ToDecimal(rw.Cells[3].Value);
                        //}
                        //else
                        //{
                        _total -= Convert.ToDecimal(rw.Cells[6].Value);
                        //}
                        _SelectedRow = _SelectedRow - 1;
                        break;
                }
            }

            //for (int i = 0; i < dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count(); i++)
            //{
            //    PanelAnimation.ShowAnimation(pnlTotalCheckedInvoice, 15);
            //    _total += Convert.ToDecimal(rw.Cells[5].Value);
            //}

            //for (int i = 0; i < dgv.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == false).Count(); i++)
            //{
            //    //PanelAnimation.ShowAnimation(pnlTotalCheckedInvoice, 15);
            //    _total -= Convert.ToDecimal(rw.Cells[5].Value);
            //}

            if (_total <= 0)
            {
                PanelAnimation.HideAnimation(pnlTotalCheckedInvoice);

            }

            lblTotalChecked.Text = _total.ToString("N");
            lblTotalInvoice.Text = _SelectedRow.ToString();


            //if (e.ColumnIndex == dgv.Columns[0].Index)
            //{ 
            //    switch (Convert.ToBoolean(rw.Cells[0].Value))
            //    { 
            //        case true:

            //            //rw.Cells[0].Value = false;
            //            break;

            //        case false:
            //            PanelAnimation.ShowAnimation(pnlTotalCheckedInvoice, 15);
            //            _total += Convert.ToDecimal(rw.Cells[5].Value);
            //            break;
            //    }  
            //}
        }

        private void dgv_InvoicePosting_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            ComputeCheckedInvoice(ref dgv_InvoicePosting, e);
        }

        private void cmbFormOfPayment_TextChanged(object sender, EventArgs e)
        {
            //switch (cmbFormOfPayment.Text ?? String.Empty)
            //{
            //    case "":
            //    case null:
            //        cmbFormOfPayment.DroppedDown = true;
            //        break;
            //}
            //if (!string.IsNullOrEmpty(cmbFormOfPayment.Text) && !string.IsNullOrWhiteSpace(cmbFormOfPayment.Text))
            //{
            //    cmbFormOfPayment.DroppedDown = false;
            //}
            //else
            //{
            //    cmbFormOfPayment.DroppedDown = true;
            //}
        }

        private void cmbFormOfPayment_Click(object sender, EventArgs e)
        {
            //cmbFormOfPayment.DroppedDown = true;
            //cmbFormOfPayment.Text = "";
        }

        private void VendorTSMenu_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        //private void searchToolStripMenuItem_Click(object sender, EventArgs e)
        //{ 
        //        dgv_InvoicePosting.Show();
        //        txtSearchNo.Select();
        //        Cursor.Current = Cursors.WaitCursor;
        //        BGInvoiceLookUp.RunWorkerAsync();   
        //}

        public IList<qryPaymentsListByBatch> qryPaymentsListByBatch
        {
            set
            {
                _qryPaymentsListByBatch = new List<qryPaymentsListByBatch>();
                _qryPaymentsListByBatch = value;
            }
        }

        public string SelectedPostingBatchNo
        {
            get
            {
                return _SelectedPostingBatchNo;
            }
        }

        public string PaymentStat
        {
            get
            {
                return _RequestStat;
            }
        }

        private void MI_btnUploadFile_Click(object sender, EventArgs e)
        {
            _Utility.CopyToGridDocs(ref openFileDialog1, ref MI_dgvAttachmentList);
        }

        private void InvoiceContMenuView_Opening(object sender, CancelEventArgs e)
        {
            switch (InvoiceContMenuView.SourceControl.Name)
            {
                default:
                    InvoiceViewDetails.Visible = false;
                    InvoiceViewAttachment.Visible = false;
                    InvoiceViewInvList.Visible = false;
                    InvoiceRemoveAttachment.Visible = false;
                    InvoiceDeleteDetail.Visible = false;
                    TS_PopPaymentInfo.Visible = false;
                    break;

                case "dgv_InvoicePosting":

                    //if (dgv_InvoicePosting.SelectedRows.Count > 0 && cmbSearchBy.Text == "Batch No.")
                    //{
                    //    InvoiceViewDetails.Visible = false;
                    //    InvoiceViewInvList.Visible = true;
                    //    InvoiceViewAttachment.Visible = false;
                    //    InvoiceRemoveAttachment.Visible = false;
                    //    InvoiceDeleteDetail.Visible = false;
                    //    return;
                    //}

                    break;

                case "MI_dgvAttachmentList":
                    if (MI_dgvAttachmentList.SelectedRows.Count <= 0)
                    {
                        e.Cancel = true;
                    }
                    else
                    {
                        InvoiceViewDetails.Visible = false;
                        InvoiceViewAttachment.Visible = true;
                        InvoiceViewInvList.Visible = false;
                        InvoiceDeleteDetail.Visible = false;
                        TS_PopPaymentInfo.Visible = false;
                        InvoiceRemoveAttachment.Visible = true;
                        //switch (lblAPVStatus.Text.ToUpper())
                        //{
                        //    case "NEW":
                        //        InvoiceRemoveAttachment.Visible = true;
                        //        break;

                        //    default:
                        //        InvoiceRemoveAttachment.Visible = false;
                        //        break;
                        //}

                    }
                    break;

                case "dgv_InvoiceDetails":

                    if (dgv_InvoiceDetails.SelectedRows.Count <= 0)
                    {
                        e.Cancel = true;
                    }
                    else
                    {
                        InvoiceViewDetails.Visible = false;
                        InvoiceViewAttachment.Visible = false;
                        InvoiceViewInvList.Visible = false;
                        InvoiceRemoveAttachment.Visible = false;
                        InvoiceDeleteDetail.Visible = true;
                        TS_PopPaymentInfo.Visible = false;
                    }

                    break;

                case "InvoiceTransStat_dgvList":

                    if (InvoiceTransStat_dgvList.SelectedRows.Count <= 0)
                    {
                        return;
                    }
                    InvoiceViewDetails.Visible = false;
                    InvoiceViewAttachment.Visible = false;
                    InvoiceViewInvList.Visible = false;
                    InvoiceRemoveAttachment.Visible = false;
                    InvoiceDeleteDetail.Visible = false;
                    TS_PopPaymentInfo.Visible = true;

                    break;
            }
        }

        private void InvoiceViewAttachment_Click(object sender, EventArgs e)
        {
            _Utility.ViewAttachment(ref MI_dgvAttachmentList, _RowIndex_Attachment, InvoiceDownloadDocs_LocalPath);
        }

        private void InvoiceRemoveAttachment_Click(object sender, EventArgs e)
        {
            if (_MsgBox.NotifyInterface("Remove Attachment", "Are you sure to REMOVE this attachment?",
                                        frmMessageBox.NotifyInterfaceType.Question,
                                        frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
            {
                _Utility.RemoveAttachment(ref MI_dgvAttachmentList, _RowIndex_Attachment);
            }
        }

        private void MI_dgvAttachmentList_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                try
                {
                    if (e.RowIndex >= 0)
                    {
                        MI_dgvAttachmentList.CurrentCell = MI_dgvAttachmentList.Rows[e.RowIndex].Cells[e.ColumnIndex];

                        MI_dgvAttachmentList.Rows[e.RowIndex].Selected = true;
                        MI_dgvAttachmentList.Focus();

                        _RowIndex_Attachment = e.RowIndex;
                    }
                }
                catch (Exception)
                {

                }
            }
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

        private void InvoiceViewInvList_Click(object sender, EventArgs e)
        {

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

        public string OldCheckName
        {
            get
            {
                return _OriginalCheckName;
            }
        }

        private void btn_DeleteInvoiceDtl_Click(object sender, EventArgs e)
        {

            if (dgv_InvoiceDetails.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["SelectCharge"].Value) == true).Count() > 0 && !_isLookUp)
            {
                //if (_isLookUp && !string.IsNullOrEmpty(txtInvoiceNo.Text))
                //{ 
                if (_MsgBox.NotifyInterface("DELETE", "Are you sure to DELETE this Invoice?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    string Delete = "all selected items?";
                    _frmDeleteBox = new frmDeleteBox();
                    //if (_frmDeleteBox.ShowConfirmDialog(ref Delete, frmDeleteBox.InputDialogType.Delete) == DialogResult.Yes)
                    //{
                    for (int i = 0; i < dgv_InvoiceDetails.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["SelectCharge"].Value) == true && a.Visible == true).Count(); i++)
                    {
                        DataGridViewRow rw = dgv_InvoiceDetails.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells["SelectCharge"].Value) == true && a.Visible == true).FirstOrDefault();
                        if (_isEdit && string.IsNullOrEmpty(_SelectedBURefNo))
                        {
                            //rw.Cells[2].Value = "Deleted";
                            //rw.Visible = false;
                            dgv_InvoiceDetails.Rows.Remove(rw);
                            i--;
                            Label tax = new Label();
                            ComputeDebitCredit(dgv_InvoiceDetails, lblTotalDebit, lblTotalCredit, lblTotalRowCount, tax);
                            ////_Utility.Clear(pnl_AddInvoice);
                        }
                        if (_isNew)
                        {
                            dgv_InvoiceDetails.Rows.Remove(rw);
                            //_Utility.Clear(pnl_AddInvoice);
                            i--;
                        }
                        if (!string.IsNullOrEmpty(_SelectedBURefNo))
                        {
                            dgv_InvoiceDetails.Rows.Remove(rw);
                            ////_Utility.Clear(pnl_AddInvoice);
                            i--;
                        }
                    }

                    _MsgBox.NotifyInterface("Success", "Invoice Deleted",
                            frmMessageBox.NotifyInterfaceType.Information, frmMessageBox.NotifyInterfaceButton.OK);
                    //}
                }
            }
        }

        private void dgv_InvoicePosting_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            DoubleClick_APV_LookUP(ref dgv_InvoicePosting, e.RowIndex, 1);
        }

        public RefCompany RefCompany
        {
            get { return GlobalVar.RefCompany; }
        }

        public List<qryUserList> AccountingUsernameList
        {
            set
            {
                MakeInvoice_cmbUsernames.DisplayMember = "FirstName";
                MakeInvoice_cmbUsernames.ValueMember = "EmpCode";
                MakeInvoice_cmbUsernames.DataSource = value.Select(a => new
                {
                    FirstName = a.FirstName,
                    EmpCode = a.EmpCode
                }).ToList();

                qryUserList _qryUserList_All = new qryUserList();

                _qryUserList_All.FirstName = "ALL";
                _qryUserList_All.EmpCode = "";
                _qryUserList.Add(_qryUserList_All);
                value = value.OrderBy(x => x.FirstName).ToList();
                _qryUserList.AddRange(value.ToList());

                TaxListing_cmbUsers.DisplayMember = "FirstName";
                TaxListing_cmbUsers.ValueMember = "EmpCode";
                TaxListing_cmbUsers.DataSource = _qryUserList.Select(a => new
                {
                    FirstName = a.FirstName,
                    EmpCode = a.EmpCode
                }).ToList();

                VoidAPV_cmbUser.DisplayMember = "FirstName";
                VoidAPV_cmbUser.ValueMember = "EmpCode";
                VoidAPV_cmbUser.DataSource = _qryUserList.Select(a => new
                {
                    FirstName = a.FirstName,
                    EmpCode = a.EmpCode
                }).ToList();

                cmbSearchUsername.DisplayMember = "FirstName";
                cmbSearchUsername.ValueMember = "EmpCode";
                cmbSearchUsername.DataSource = _qryUserList.Select(a => new
                {
                    FirstName = a.FirstName,
                    EmpCode = a.EmpCode
                }).ToList();
            }
        }


        public bool CanUpdateDtlToGrid
        {
            get
            {
                return _CanUpdateDtlToGrid;
            }
            set
            {
                _CanUpdateDtlToGrid = value;
            }
        }


        public IList<qryInvoiceBUHdr> qryInvoiceBUHdr
        {
            get
            {
                return _qryInvoiceBUHdrs;
            }
            set
            {
                _qryInvoiceBUHdrs = new List<qryInvoiceBUHdr>();
                _qryInvoiceBUHdrs = value;
            }
        }

        private void txtOverallAmount_Leave(object sender, EventArgs e)
        {
            //if (txtOverallAmount.Text.Trim().Length <= 0)
            //{
            //    txtOverallAmount.Text = "0.00";
            //    return;
            //}
            //txtOverallAmount.ReadOnly = false;
            //txtOverallAmount.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(txtOverallAmount.Text));
        }

        private void txtDisbursement_Leave(object sender, EventArgs e)
        {
            //if (txtDisbursement.Text.Trim().Length <= 0)
            //{
            //    //txtCharge.ReadOnly = true;
            //    txtDisbursement.Text = "0.00";
            //    return;
            //}
            //txtDisbursement.ReadOnly = false;
            //txtDisbursement.Text = string.Format("{0:#,0.00}", Convert.ToDecimal(txtDisbursement.Text));
        }

        private void txtDisbursement_KeyPress(object sender, KeyPressEventArgs e)
        {
            _Utility.ValidateKeyPress(ref e, Utility.State.Float, txtDisbursement);
        }

        private void txtOverallAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            _Utility.ValidateKeyPress(ref e, Utility.State.Float, txtOverallAmount);
        }

        private void dgv_InvoiceDetails_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            //if (e.Control is ComboBox)
            //{
            //    ComboBox _cmb = (ComboBox)e.Control;

            //    if (_cmb != null)
            //    {
            //        _cmb.ItemHeight = 17;
            //        _cmb.DropDownHeight = 150;
            //        _cmb.MaxDropDownItems = 10;
            //        _cmb.FlatStyle = FlatStyle.Flat;
            //        _cmb.DropDownStyle = ComboBoxStyle.DropDown;
            //        _cmb.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            //        _cmb.AutoCompleteSource = AutoCompleteSource.ListItems;
            //    }
            //}

            if (dgv_InvoiceDetails.CurrentCell != null)
            {
                //_DgvRow.DefaultCellStyle.WrapMode = DataGridViewTriState.False; 

                if (dgv_InvoiceDetails.CurrentCell.ColumnIndex == 2)
                {
                    //e.Control.TextChanged -= new EventHandler(cmb_DgvDeptCode_SelectionChangeCommitted);
                    e.Control.KeyPress -= new KeyPressEventHandler(Amount_KeyPress);
                    ////e.Control.Leave -= new EventHandler(Dgv_Debit_Credit_Leave);
                    TextBox TextBox = e.Control as TextBox;

                    objLookUp = "AccountCode";
                    TextBox.AutoCompleteMode = AutoCompleteMode.Suggest;
                    TextBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    AutoCompleteStringCollection DataCollection_COACode_TextBox = new AutoCompleteStringCollection();
                    CollectAccountCodes(DataCollection_COACode_TextBox);
                    TextBox.AutoCompleteCustomSource = DataCollection_COACode_TextBox;
                    //TextBox.Name = "COACode_TextBox";
                    //TextBox.TextChanged += new EventHandler(cmb_DgvDeptCode_SelectionChangeCommitted);

                }
                else if (dgv_InvoiceDetails.CurrentCell.ColumnIndex == 3)
                {
                    e.Control.KeyPress -= new KeyPressEventHandler(Amount_KeyPress);
                    //e.Control.Leave -= new EventHandler(Dgv_Debit_Credit_Leave);
                    //e.Control.TextChanged -= new EventHandler(cmb_DgvDeptCode_SelectionChangeCommitted);
                    TextBox TextBox = e.Control as TextBox;

                    objLookUp = "AccountDesc";
                    TextBox.AutoCompleteMode = AutoCompleteMode.Suggest;
                    TextBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    AutoCompleteStringCollection DataCollection_COADesc_TextBox = new AutoCompleteStringCollection();
                    CollectAccountsDesc(DataCollection_COADesc_TextBox);
                    TextBox.AutoCompleteCustomSource = DataCollection_COADesc_TextBox;
                    TextBox.WordWrap = true;
                    //TextBox.Name = "COADesc_TextBox";
                    //TextBox.TextChanged += cmb_DgvDeptCode_SelectionChangeCommitted;
                }
                else if (dgv_InvoiceDetails.CurrentCell.ColumnIndex == 6)
                {
                    e.Control.KeyPress -= new KeyPressEventHandler(Amount_KeyPress);
                    //e.Control.Leave -= new EventHandler(Dgv_Debit_Credit_Leave);
                    //e.Control.TextChanged -= new EventHandler(cmb_DgvDeptCode_SelectionChangeCommitted);
                    TextBox TextBox = e.Control as TextBox;
                    //objLookUp = "AccountDesc";
                    TextBox.AutoCompleteMode = AutoCompleteMode.Suggest;
                    TextBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    AutoCompleteStringCollection DataCollection_Depts_TextBox = new AutoCompleteStringCollection();
                    CollectDeptCodes(DataCollection_Depts_TextBox);
                    TextBox.AutoCompleteCustomSource = DataCollection_Depts_TextBox;
                    //TextBox.Name = "Depts_TextBox";
                    //TextBox.TextChanged += cmb_DgvDeptCode_SelectionChangeCommitted;
                }
                //else if (dgv_InvoiceDetails.CurrentCell.ColumnIndex == 7 || dgv_InvoiceDetails.CurrentCell.ColumnIndex == 8)
                //{
                //    e.Control.KeyPress -= new KeyPressEventHandler(Amount_KeyPress);
                //    e.Control.Leave -= new EventHandler(Dgv_Debit_Credit_Leave);
                //    txt_DgvDebit_Credit = e.Control as TextBox;

                //    if (txt_DgvDebit_Credit != null)
                //        {
                //            txt_DgvDebit_Credit.KeyPress += new KeyPressEventHandler(Amount_KeyPress);
                //            txt_DgvDebit_Credit.Leave += new EventHandler(Dgv_Debit_Credit_Leave);
                //            txt_DgvDebit_Credit.AutoCompleteMode = AutoCompleteMode.None;
                //        }
                //}
                else
                {
                    TextBox prodCode = e.Control as TextBox;
                    if (prodCode != null)
                    {
                        prodCode.AutoCompleteMode = AutoCompleteMode.None;
                    }
                }
            }
        }

        public void CollectDeptCodes(AutoCompleteStringCollection Departments)
        {
            foreach (qryGetInvoiceRefCOA item in _qryGetInvoiceRefCOA)
            {
                Departments.Add(item.DepartmentCode);
            }
        }

        public void CollectAccountCodes(AutoCompleteStringCollection AcctCodes)
        {
            foreach (TblChartOfAccounts item in _TblChartOfAccounts)
            {
                AcctCodes.Add(item.AccountCode);
            }
        }

        public void CollectAccountsDesc(AutoCompleteStringCollection AcctCodeDescs)
        {
            foreach (TblChartOfAccounts item in _TblChartOfAccounts)
            {
                AcctCodeDescs.Add(item.AccountDesc);
            }
        }

        private void dgv_InvoiceDetails_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow _DgvRow = dgv_InvoiceDetails.Rows[e.RowIndex];
            string ColHeader = dgv_InvoiceDetails.CurrentCell.OwningColumn.Name;
            Label tax = new Label();
            if (_DgvRow.IsNewRow)
            {
                return;
            }

            switch (ColHeader.ToUpper())
            {
                case "ACCOUNT":
                    //string Account = ;
                    if (_DgvRow.Cells["Account"].Value != null)
                    {
                        _DgvRow.Cells["Description"].Value = GetCompleteDetails(_TblChartOfAccounts.Where(a => a.AccountCode.ToUpper() == _DgvRow.Cells["Account"].Value.ToString().ToUpper()).ToList()); //.Contains(_DgvRow.Cells["Account"].Value.ToString().ToUpper())).ToList());
                    }
                    else
                    {
                        _DgvRow.Cells["Description"].Value = "";
                    }

                    break;

                case "DESCRIPTION":
                    if (_DgvRow.Cells["Description"].Value != null)
                    {
                        _DgvRow.Cells["Account"].Value = GetCompleteDetails(_TblChartOfAccounts.Where(a => a.AccountDesc.ToUpper() == _DgvRow.Cells["Description"].Value.ToString().ToUpper()).ToList());

                    }
                    else
                    {
                        _DgvRow.Cells["Account"].Value = "";
                    }


                    break;

                case "DEPT":

                    if (_DgvRow.Cells["Dept"].Value != null)
                    {
                        foreach (qryGetInvoiceRefCOA item in _qryGetInvoiceRefCOA)
                        {
                            if (_DgvRow.Cells["Dept"].Value.ToString() == item.DepartmentCode)
                            {
                                //_DgvRow.Cells["Dept"].Value = item.DeptAcctCode;
                                _DgvRow.Cells["Div"].Value = item.DivisionAcctCode;
                                _DgvRow.Cells["Ter"].Value = item.TerritoryAcctCode;
                            }
                        }
                    }
                    else
                    {
                        _DgvRow.Cells["Ter"].Value = "";
                        _DgvRow.Cells["Div"].Value = "";
                    }

                    break;

                case "DEBIT":

                    if (_DgvRow.Cells["Debit"].Value == null)
                    {
                        //txtCharge.ReadOnly = true;
                        _DgvRow.Cells["Debit"].Value = "0.00";
                        _DgvRow.Cells["Credit"].Value = "0.00";
                    }
                    //(sender as TextBox).ReadOnly = false;
                    _DgvRow.Cells["Debit"].Value = _Utility.RemoveNonNumeric(_DgvRow.Cells["Debit"].Value.ToString());
                    if (cmbClassID.Text.ToUpper() == "PAYROLL")
                    {
                        _DgvRow.Cells["Debit"].Value = Convert.ToDecimal(_DgvRow.Cells["Debit"].Value.ToString()).ToString("N4");
                    }
                    else
                    {
                        _DgvRow.Cells["Debit"].Value = Convert.ToDecimal(_DgvRow.Cells["Debit"].Value.ToString()).ToString("N2");
                    }
                    dgv_InvoiceDetails.Columns["Debit"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                    lblTotalDebit.Text = _Utility.DgvComputeTotal(ref dgv_InvoiceDetails, "Debit").ToString("N2");
                    GetTotalTaxAndBaseAmount();
                    //ComputeDebitCredit(dgv_InvoiceDetails, lblTotalDebit, lblTotalCredit, lblTotalRowCount, tax);


                    break;

                case "CREDIT":
                    if (_DgvRow.Cells["Credit"].Value == null)
                    {
                        //txtCharge.ReadOnly = true;
                        _DgvRow.Cells["Credit"].Value = "0.00";
                        _DgvRow.Cells["Debit"].Value = "0.00";
                    }
                    _DgvRow.Cells["Credit"].Value = _Utility.RemoveNonNumeric(_DgvRow.Cells["Credit"].Value.ToString());
                    //_DgvRow.Cells["Credit"].Value = string.Format("{0:#,0.00}", Convert.ToDecimal(_DgvRow.Cells["Credit"].Value.ToString()));
                    if (cmbClassID.Text.ToUpper() == "PAYROLL")
                    {
                        _DgvRow.Cells["Credit"].Value = Convert.ToDecimal(_DgvRow.Cells["Credit"].Value.ToString()).ToString("N4");
                    }
                    else
                    {
                        _DgvRow.Cells["Credit"].Value = Convert.ToDecimal(_DgvRow.Cells["Credit"].Value.ToString()).ToString("N2");
                    }
                    lblTotalCredit.Text = _Utility.DgvComputeTotal(ref dgv_InvoiceDetails, "Credit").ToString("N2");
                    GetTotalTaxAndBaseAmount();
                    dgv_InvoiceDetails.Columns["Credit"].AutoSizeMode = DataGridViewAutoSizeColumnMode.DisplayedCells;
                    //ComputeDebitCredit(dgv_InvoiceDetails, lblTotalDebit, lblTotalCredit, lblTotalRowCount, tax);
                    break;

                //case "SHOWNOTE":

                ////_DgvRow.Cells["Note"].Value = _DgvRow.Cells["ShowNote"].Value;
                ////SetCol_Asterisk();

                //break;
            }

            Compute_Disbursement();
            //_Utility.FitColumnsInGrid(ref dgv_InvoiceDetails);
            AutoResize_Total();
            dgv_InvoiceDetails.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        }

        public void AutoResize_Total()
        {
            lblTotalDebit.Width = dgv_InvoiceDetails.Columns["Debit"].Width + 15;
            lblTotalCredit.Width = dgv_InvoiceDetails.Columns["Credit"].Width + 15;
            //lblTotal.Width = dgv_InvoiceDetails.Columns["Description"].Width + dgv_InvoiceDetails.Columns["Dept"].Width
            //                 + dgv_InvoiceDetails.Columns["Div"].Width; //Description Ter Div
            lblTotalCharge.Width = dgvWithHoldingTaxComputation.Columns["TaxName"].Width + dgvWithHoldingTaxComputation.Columns["TaxATC"].Width
                                    + dgvWithHoldingTaxComputation.Columns["BaseAmount"].Width;
            lblTotalTax.Width = dgvWithHoldingTaxComputation.Columns["Tax"].Width;
        }

        private void dgv_InvoiceDetails_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {
            dgv_InvoiceDetails.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            DataGridViewRow _DgvRow = dgv_InvoiceDetails.Rows[e.RowIndex];
            string ColHeader = dgv_InvoiceDetails.CurrentCell.OwningColumn.Name;
            Label tax = new Label();
            if (_DgvRow.IsNewRow)
            {
                return;
            }

            //_DgvRow.ReadOnly = true;
            switch (ColHeader.ToUpper())
            {
                case "DEPT":

                    if (_DgvRow.Cells["Dept"].Value != null)
                    {
                        foreach (qryGetInvoiceRefCOA item in _qryGetInvoiceRefCOA)
                        {
                            if (_DgvRow.Cells["Dept"].Value.ToString() == item.DeptAcctCode)
                            {
                                _DgvRow.Cells["Dept"].Value = item.DepartmentDesc;
                            }
                        }
                    }

                    break;

                case "SHOWNOTE":
                    if (_DgvRow.Cells["Note"].Value != null)
                    {
                        _DgvRow.Cells["ShowNote"].Value = _DgvRow.Cells["Note"].Value;
                    }
                    else
                    {
                        _DgvRow.Cells["ShowNote"].Value = "";
                    }
                    break;
            }
        }

        private void cmbLookUpType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            switch (cmbLookUpType.Text.ToUpper())
            {
                case "APV NO.":
                case "REMARKS":
                case "VENDOR NAME":
                    MakeInvoice_pnlSearchClassID.Visible = false;
                    MakeInvoice_pnlSearchUsername.Visible = false;
                    txtLookUp.Visible = true;
                    break;

                case "CLASS ID":
                    MakeInvoice_pnlSearchClassID.Visible = true;
                    MakeInvoice_pnlSearchUsername.Visible = false;
                    txtLookUp.Visible = false;
                    break;

                case "USERNAME":
                    MakeInvoice_pnlSearchClassID.Visible = false;
                    MakeInvoice_pnlSearchUsername.Visible = true;
                    txtLookUp.Visible = false;
                    break;
            }

        }

        private void MakeInvoice_btnSearchInvoice_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cmbLookUpType.Text))
            {
                _MsgBox.NotifyInterface("Error", "Unable to lookup. Look Up type is empty.",
                frmMessageBox.NotifyInterfaceType.Error,
                frmMessageBox.NotifyInterfaceButton.OK);
                return;
            }
            objLookUp = "INVOICE";
            btn_MakeInvoiceLookUp_Click(sender, e);

        }

        private void InvoiceTransStat_btnSearch_Click(object sender, EventArgs e)
        {
            if (BGInvoiceLookUp.IsBusy)
            {
                return;
            }
            objLookUp = "InvoiceTransStat";
            _Loading = new frmLoading(this);
            _Loading.Show();
            _qryInvoiceTransaction = new qryInvoiceTransaction();
            _qryInvoiceTransaction.StartDate = InvoiceTransStat_dtpStartDate.Value.Date;
            _qryInvoiceTransaction.EndDate = InvoiceTransStat_dtpEndDate.Value.Date;
            _qryInvoiceTransaction.UserName = InvoiceTransStat_cmbUsername.SelectedValue.ToString();
            _qryInvoiceTransaction.Reference = InvoiceTransStat_txtReference.Text;
            _qryInvoiceTransaction.Payee = InvoiceTransStat_txtPayee.Text;
            //if (string.IsNullOrEmpty(InvoiceTransStat_SearchUserAndcmbClassID.Text) || InvoiceTransStat_SearchUserAndcmbClassID.Text == "ALL")
            //{
            //    _qryInvoiceTransaction.ClassID = "";
            //}
            //else
            //{
            _qryInvoiceTransaction.ClassID = InvoiceTransStat_SearchUserAndcmbClassID.SelectedValue.ToString();
            //}
            _qryInvoiceTransaction.Status = InvoiceTransStat_cmbStatus.Text;
            _qryInvoiceTransaction.Reason = InvoiceTransStat_txtReason.Text;
            Cursor.Current = Cursors.WaitCursor;
            BGInvoiceLookUp.RunWorkerAsync();
        }

        public IList<qryInvoice_TransStat> qryInvoice_TransStat
        {
            get { return _qryInvoice_TransStat; }
            set
            {
                _qryInvoice_TransStat = new List<qryInvoice_TransStat>();
                _qryInvoice_TransStat = value.Select(c =>
                {
                    c.InvoiceStat = string.IsNullOrEmpty(c.InvoiceStat)
                        || string.IsNullOrWhiteSpace(c.InvoiceStat) ? c.PaymentStatus == null || c.PaymentStatus == "VOID" ? c.APVStatus : c.PaymentStatus : c.InvoiceStat; return c;
                }).ToList(); ;
            }
        }

        private void InvoiceTransStat_dgvList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            int[] HiddenFields = new int[] { 14, 17, 18 };
            _Utility.FormatDataGridView(ref InvoiceTransStat_dgvList, false, true, true, HiddenFields);
            InvoiceTransStat_dgvList.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            InvoiceTransStat_dgvList.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            InvoiceTransStat_dgvList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (InvoiceTransStat_dgvList.Rows.Count > 0)
            {
                InvoiceStatus_btnPrint.Enabled = true;
            }
        }

        private void InvoiceDeleteDetail_Click(object sender, EventArgs e)
        {
            if (dgv_InvoiceDetails.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgv_InvoiceDetails.SelectedRows)
                {
                    if (row.Cells[2].Value != null || row.Cells[3].Value != null || row.Cells[6].Value != null || row.Cells[7].Value != null || row.Cells[8].Value != null)
                    {
                        dgv_InvoiceDetails.Rows.Remove(row);
                    }
                }
                Compute_Disbursement();
            }
        }

        private void InvoiceTransStat_dgvList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }
            DoubleClick_APV_LookUP(ref InvoiceTransStat_dgvList, e.RowIndex, 0);
        }

        private void InvoiceTransStat_dgvList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //_SelectedInvoiceParameter = InvoiceTransStat_dgvList.Rows[e.RowIndex].Cells[0].Value.ToString();
        }

        private void InvoiceStatus_btnRefresh_Click(object sender, EventArgs e)
        {
            //HidePanel_InvoiceTransStat();
            InvoiceTransStat_dgvList.DataSource = null;
            InvoiceTransStat_lblTotal.Text = "0";
            _Utility.Clear(InvoiceTransStat_pnlCriteriaTop);
            _Utility.Clear(InvoiceTransStat_pnlCriteriaBot);
            InvoiceTransStat_cmbUsername.SelectedIndex = 0;
            InvoiceTransStat_SearchUserAndcmbClassID.SelectedIndex = 0;
            InvoiceTransStat_cmbStatus.SelectedIndex = 0;
        }

        //public List<qryVendorName> InvoiceTrans_VendorList
        //{
        //    set
        //    {
        //        qryVendorName _qryVendorName = new qryVendorName();
        //        _qryVendorName.VendorName = "ALL";
        //        _qryVendorName.VendorNameValue = "";
        //        value.Add(_qryVendorName);

        //        _InvoiceTransStat_VendorList = value;

        //        //Posting_cmbPayee.DisplayMember = "VendorName";
        //        //Posting_cmbPayee.ValueMember = "VendorNameValue";
        //        //Posting_cmbPayee.DataSource = _InvoiceTransStat_VendorList.Select(a => new
        //        //{
        //        //    VendorName = a.VendorName,
        //        //    VendorNameValue = a.VendorNameValue
        //        //}).OrderBy(x => x.VendorNameValue).ToList();
        //    }
        //}

        private void MakeInvoice_btnShowDetail_Click(object sender, EventArgs e)
        {
            IList<qryShowInvoiceDtl> Show_InvoiceDtl = new List<qryShowInvoiceDtl>();
            foreach (DataGridViewRow dgvrow in dgv_InvoiceDetails.Rows)
            {
                string Note = string.Empty;
                if (dgvrow.Cells[2].Value == null || dgvrow.Cells[3].Value == null)
                {
                    continue;
                }

                Show_InvoiceDtl.Add
               (
                   new qryShowInvoiceDtl()
                   {
                       AccountCode = dgvrow.Cells[2].Value.ToString(),
                       AccountDesc = dgvrow.Cells[3].Value.ToString(),
                       TerritoryCode = dgvrow.Cells[4].Value == null ? " " : string.Format("{0:0#,0.####}", dgvrow.Cells[4].Value.ToString()),
                       DivisionCode = dgvrow.Cells[5].Value == null ? " " : string.Format("{0:0#,0.####}", dgvrow.Cells[5].Value.ToString()),
                       DepartmentCode = dgvrow.Cells[6].Value == null ? " " : dgvrow.Cells[6].Value.ToString(),
                       //Debit = Convert.ToDecimal(dgvrow.Cells[7].Value.ToString()),
                       Debit = dgvrow.Cells[7].Value == null ? "0" : dgvrow.Cells[7].Value.ToString(),
                       Credit = dgvrow.Cells[8].Value == null ? "0" : dgvrow.Cells[8].Value.ToString(),
                       Note = dgvrow.Cells[9].Value == null ? " " : dgvrow.Cells[9].Value.ToString(),
                   }
               );
            }

            Control[,] _Ctrls;

            DataGridView dgv = new DataGridView();
            //dgv.DataSource = _Utility.ToDataTable<qryInvoiceList>(_qryInvoiceList.ToList());

            dgv.DataSource = _Utility.ToDataTable<qryShowInvoiceDtl>(Show_InvoiceDtl.ToList()); ;
            dgv.Dock = DockStyle.Fill;
            dgv.AutoGenerateColumns = true;
            dgv.RowHeadersVisible = false;
            dgv.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv.AllowUserToResizeColumns = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.ReadOnly = true;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ScrollBars = ScrollBars.Both;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(255, 224, 192);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.FromArgb(55, 55, 55);
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(243, 119, 53);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.DefaultCellStyle.BackColor = SystemColors.Window;
            dgv.DefaultCellStyle.Font = new Font("Century Gothic", 9, FontStyle.Regular);
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(55, 55, 55);
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 192, 128);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(55, 55, 55);
            dgv.GridColor = SystemColors.ControlDark;
            dgv.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            dgv.BackgroundColor = Color.White;
            Panel pnlBottom = new Panel();
            Label lblTotalAmount = new Label();
            Label lblTotalDebitCredit = new Label();

            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 100;

            lblTotalAmount.Font = new Font("Century Gothic", 11, FontStyle.Regular);
            lblTotalAmount.Dock = DockStyle.Left;
            lblTotalDebitCredit.Font = new Font("Century Gothic", 11, FontStyle.Regular);
            //lblTotalDebitCredit.Dock = DockStyle.Right;
            //lblTotalDebitCredit.Padding = new Padding(6);
            //lblTotalDebitCredit.Margin.Left = 10;
            lblTotalDebitCredit.Location = new Point(600, 0);

            lblTotalAmount.AutoSize = true;
            lblTotalDebitCredit.AutoSize = true;
            lblTotalAmount.Text = "Total Record: " + Show_InvoiceDtl.Count;
            lblTotalDebitCredit.Text = "Total Debit: " + Convert.ToDecimal(lblTotalDebit.Text).ToString("N2") //Show_InvoiceDtl.Sum(Amount => Convert.ToDecimal(Amount.Debit)).ToString("#,##0.00")
                + "         Total Credit: " + Convert.ToDecimal(lblTotalCredit.Text).ToString("N2"); //Show_InvoiceDtl.Sum(Amount => Convert.ToDecimal(Amount.Credit)).ToString("#,##0.00");
            pnlBottom.Controls.Add(lblTotalAmount);
            pnlBottom.Controls.Add(lblTotalDebitCredit);
            _Ctrls = new Control[,] { { dgv, pnlBottom } };

            frmShowDialogBox _ShowDialogBox = new frmShowDialogBox("Invoice Details List", ref _Ctrls, false);
            _ShowDialogBox.ShowDialog();

            //string[,] filter = new string[,] { { } };
            //int[] hide = new int[] { };

            //frmLookUp f = new frmLookUp(_Utility.ToDataTable<qryGridInvoiceDtl>(Show_InvoiceDtl), "", "APV No. Look Up", filter, hide);
            //f.ShowDialog();
        }

        private void Compute_Disbursement()
        {
            //DataGridViewRow _DgvRow = dgv_InvoiceDetails.Rows[_SelectedInvoiceIndex];
            //if (_DgvRow.Cells["Description"].Value.ToString().ToUpper().Contains("PAYABLE") && _DgvRow.Cells["Credit"].Value != null)
            //{
            Cursor.Current = Cursors.WaitCursor;
            _InvoicePresenter.ComputeDisbursement();
            Cursor.Current = Cursors.Arrow;
            //}
        }

        private void SetCol_Asterisk()
        {
            foreach (DataGridViewRow _row in dgv_InvoiceDetails.Rows)
            {
                foreach (DataGridViewCell _cell in _row.Cells)
                {
                    if (_cell.Visible == true)
                    {
                        if (_cell.OwningColumn.Name == "ShowNote")
                        {
                            if (_cell.Value != null)
                            {
                                _cell.Value = "******";
                            }
                        }
                    }
                }
            }
        }

        public IList<qryUserList> qryTransStat_UserList
        {
            set
            {
                qryUserList _qryTransStat_UserList_All = new qryUserList();
                _qryUserList = new List<qryUserList>();

                _qryTransStat_UserList_All.FirstName = "ALL";
                _qryTransStat_UserList_All.EmpCode = "";
                value = value.OrderBy(x => x.FirstName).ToList();
                _qryUserList.Add(_qryTransStat_UserList_All);
                _qryUserList.AddRange(value.ToList());

                InvoiceTransStat_cmbUsername.DisplayMember = "FirstName";
                InvoiceTransStat_cmbUsername.ValueMember = "EmpCode";
                InvoiceTransStat_cmbUsername.DataSource = _qryUserList.Select(a => new
                {
                    FirstName = a.FirstName,
                    EmpCode = a.EmpCode
                }).ToList();


            }
        }

        private void InvoiceTransStat_ShowNote_Click(object sender, EventArgs e)
        {
            this.dgv_InvoiceDetails.Columns["Note"].Visible = true;
            //dgv_InvoiceDetails.Columns[9].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells; 
            MakeInvoice_ShowNote.Visible = false;
            MakeInvoice_HideNote.Visible = true;
        }

        private void InvoiceTransStat_HideNote_Click(object sender, EventArgs e)
        {
            this.dgv_InvoiceDetails.Columns["Note"].Visible = false;
            MakeInvoice_ShowNote.Visible = true;
            MakeInvoice_HideNote.Visible = false;
        }

        private void InvoiceTransStat_dgvList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (InvoiceTransStat_dgvList.Rows.Count >= 0)
            {
                InvoiceStatus_btnPrint.Enabled = false;
            }
        }

        private void InvoiceStatus_btnPrint_Click(object sender, EventArgs e)
        {
            if (InvoiceTransStat_dgvList.Rows.Count > 0 && !BGUpload.IsBusy)
            {
                _sfd = new SaveFileDialog();
                _sfd.Filter = "Excel files (*.xlsx)|*.xlsx";
                _sfd.FilterIndex = 0;

                if (_sfd.ShowDialog() == DialogResult.OK)
                {
                    _ExcelFile = _sfd.FileName;
                    objUpload = "INVOICE STAT EXCEL";
                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    Cursor.Current = Cursors.WaitCursor;
                    BGUpload.RunWorkerAsync();
                }
            }
        }

        public string Upload_LoadingMessage
        {
            set { BGUpload.ReportProgress(_LoadingValue, value); }
        }

        public string Posting_LoadingMessage
        {
            set { BGPosting.ReportProgress(_LoadingValue, value); }
        }

        public int Upload_LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        public string LookUp_LoadingMessage
        {
            set { BGInvoiceLookUp.ReportProgress(_LoadingValue, value); }
        }

        public int LookUp_LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        public qryAccountCodesByAccountDept qryInvoice_CompanyMainCodes
        {
            set { _qryInvoice_MainCompanyDept = value; }
        }

        private void BGInvoiceLookUp_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            //switch (objLookUp.ToString().ToUpper())
            //{
            //    case "SEARCH FOR POSTING":
            //    case "APV NO.":
            //    case "REMARKS":
            //    case "CLASS ID":
            //    case "USERNAME":
            //    case "INVOICETRANSSTAT":
            //    case "REFERENCE":
            //    case "TRANSACTIONSTAT PAYEE":
            //    case "TAX INVOICE LIST":
            //    case "SEARCH APV PAYMENT VOID":
            //    case "CREATE CSP":
            //    case "CREATE ROP":
            //    case "CREATE EROP":
            //    case "ROP TRANSMITTAL REPORT":
            //    case "CSV TRANSMITTAL REPORT":
            //    case "":

            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

            //        break;

            //    //_Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

            //    //break;

            //    default:
            //        lbl_Loading.Text = Convert.ToString(e.ProgressPercentage);
            //        break;

            //}
        }

        private void MakeInvoice_btnNote_Click(object sender, EventArgs e)
        {
            switch (MakeInvoice_pnlNote.Height)
            {
                case 0: PanelAnimation.ShowAnimation(MakeInvoice_pnlNote, 67);
                    break;

                case 67: PanelAnimation.HideAnimation(MakeInvoice_pnlNote);
                    break;
            }
        }

        public string SearchString
        {
            get
            {
                return _SearchString;
            }
        }

        public string SearchBy
        {
            get
            {
                return _SearchBy;
            }
        }


        public bool IsRF
        {
            get
            {
                return _IsRF;
            }
            set
            {
                _IsRF = value;
            }
        }

        private void TaxListing_DgvTaxInvoiceList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref TaxListing_DgvTaxInvoiceList, e);
            ((MaterialSkin.Controls.MaterialCheckBox)TaxListing_DgvTaxInvoiceList.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkTaxListing_Main").ToUpper()).FirstOrDefault()).Checked =
               TaxListing_DgvTaxInvoiceList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == TaxListing_DgvTaxInvoiceList.RowCount;
        }

        private void TaxListing_DgvTaxInvoiceList_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void TaxListing_DgvTaxInvoiceList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            int[] hide = new int[] { };
            hide = new int[] 
                            {
                              2,3,4,10,11,12,13
                            };
            _Utility.FormatDataGridView(ref TaxListing_DgvTaxInvoiceList, true, true, true, hide);
            _Utility.AddSelectAllToDgv(TaxListing_DgvTaxInvoiceList, "ChkTaxListing_Main");
        }

        private void TaxListing_DgvTaxInvoiceList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            _Utility.AddSelectAllToDgv(TaxListing_DgvTaxInvoiceList, "ChkTaxListing_Main");
        }

        private void TaxListing_btnPrint_Click(object sender, EventArgs e)
        {
            //bool _CreateReport = false;
            if (_Utility.DgvHasChecked(TaxListing_DgvTaxInvoiceList))
            {
                if (_MsgBox.NotifyInterface("PRINT 2307", "Are you sure to print with all selected APV No.?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _Loading = new frmLoading(this);
                    _Loading.Show();
                    _PrintedInvoiceList = new List<string>();

                    _PrintedInvoiceList.AddRange(TaxListing_DgvTaxInvoiceList.Rows
                                    .OfType<DataGridViewRow>()
                                    .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                                    .Select(r => r.Cells["InvoiceNo"].Value.ToString())
                                    .ToList());

                    if (_PrintedInvoiceList.Count <= 0)
                    {
                        return;
                    }
                    objUpload = "PRINT 2307";
                    BGUpload.RunWorkerAsync();
                }

                //_InvoicePresenter.CheckInvoicePrinted(); // Check the authorization by empid and empcode, then return the invoice list that is not printed and printed.
                //switch (_CanPrint)
                //{
                //    case true:

                //        if (GlobalVar.RefCompany.CompanyCode.Contains("SPLP"))
                //        {
                //            _InvoicePresenter.GetInvoiceToPrint();
                //            if (!string.IsNullOrEmpty(_SelectedInvoiceTax))
                //            {
                //                _InvoicePresenter.GetWitholdingTaxReport();
                //                //reportViewer.Show();
                //                _Loading.LoadingUpdate(100, "Printing Completed!");
                //                PrintSPG2307(sender, e);

                //            }
                //        }
                //        else
                //        {
                //            for (int i = 0; i < _PrintedInvoiceList.Count; i++)
                //            {
                //                _SelectedInvoiceTax = _PrintedInvoiceList[i];
                //                if (!string.IsNullOrEmpty(_SelectedInvoiceTax))
                //                {
                //                    _InvoicePresenter.GetWitholdingTaxReport();
                //                    //reportViewer.Show();
                //                    _Loading.LoadingUpdate(100, "Printing Completed!");
                //                    PrintSPG2307(sender, e);
                //                }
                //            }
                //        }
                //        break;

                //    case false:
                //        break;
                //}

                //_Loading.LoadingUpdate(100, "Printing finish");
                //_SelectedInvoiceTax = string.Empty;
            }
            //_WitholdingTaxReportPresenter.Update
            //        break;
            //}
        }

        private void Print2307(object sender, System.EventArgs e)
        {
            frmReportViewer reportViewer = new frmReportViewer(this);
            //if (GlobalVar.RefCompany.CompanyClass.ToUpper().Equals("CH"))
            //{
            //CREATED FOR LOADING OF REPORT. not intentionally
            reportViewer.Show();
            //}
            //else
            //{
            reportViewer.DownloadToPDFReport(InvoiceDownloadDocs_LocalPath + "2307 - " + DateTime.Now.ToString("MM-dd-yyyy") + ".pdf");
            //if (GlobalVar.RefCompany.CompanyClass.ToUpper().Equals("CH"))
            //{
            reportViewer.Close();
            //}
            //}
            _InvoicePresenter.InsertPrintedInvoice();
            TaxListing_btnLookUp_Click(sender, e);
        }

        private void TaxListing_btnLookUp_Click(object sender, System.EventArgs e)
        {
            objLookUp = "TAX INVOICE LIST";
            if (!string.IsNullOrEmpty(TaxListing_CmbClassIDList.Text) && !BGInvoiceLookUp.IsBusy)
            {
                _qryInvoiceWitholdingTax = new qryInvoiceWitholdingTax();
                _qryInvoiceWitholdingTax.StartDate = TaxListing_dtpStartDate.Value.Date;
                _qryInvoiceWitholdingTax.EndDate = TaxListing_dtpEndDate.Value.Date;
                _qryInvoiceWitholdingTax.ClassID = TaxListing_CmbClassIDList.SelectedValue.ToString();
                _qryInvoiceWitholdingTax.User = TaxListing_cmbUsers.SelectedValue.ToString();
                _Loading = new frmLoading(this);
                _Loading.Show();
                Cursor.Current = Cursors.WaitCursor;
                BGInvoiceLookUp.RunWorkerAsync();
            }
        }

        private void ShowTaxInvoiceList()
        {
            //if (TaxListing_CmbClassIDList.Text == "ALL")
            //{
            //    _qryTaxListingReport = _qryTaxListingReport.Where(Details => Details.FirstName == TaxListing_cmbUsers.Text
            //                                            && Details.InvoiceDate.Date >= TaxListing_dtpStartDate.Value.Date
            //                                            && Details.InvoiceDate.Date <= TaxListing_dtpEndDate.Value.Date).ToList();
            //    //if (_qryPaymentListingList.Count > 0)
            //    ////{
            //    //DataTable dt = _Utility.ToDataTable<qryTaxListingReport>(_qryTaxListingReport);
            //    //TaxListing_DgvTaxInvoiceList.DataSource = dt;
            //}
            //else
            //{
            //    _qryTaxListingReport = _qryTaxListingReport.Where(Details => Details.FirstName == TaxListing_cmbUsers.Text
            //                                           && Details.InvoiceDate.Date >= TaxListing_dtpStartDate.Value.Date
            //                                           && Details.InvoiceDate.Date <= TaxListing_dtpEndDate.Value.Date
            //                                           && Details.ClassID == Convert.ToInt32(TaxListing_CmbClassIDList.SelectedValue)).ToList();
            //    //if (_qryPaymentListingList.Count > 0)
            //    //{
            //    //DataTable dt = _Utility.ToDataTable<qryTaxListingReport>(_qryTaxListingReport);
            //    //TaxListing_DgvTaxInvoiceList.DataSource = dt;
            //    //}
            //}

            DataTable dt = _Utility.ToDataTable<qryTaxListingReport>(_qryTaxListingReport);
            TaxListing_DgvTaxInvoiceList.DataSource = dt;
            _Loading.LoadingUpdate(100, "Fetching Finish");
        }

        private void TaxListing_btnClear_Click(object sender, EventArgs e)
        {
            _Utility.Clear(TaxListing_DgvTaxInvoiceList);
        }


        public IList<qryTaxListingReport> qryTaxListingReport
        {
            get { return _qryTaxListingReport; }
            set { _qryTaxListingReport = value; }
        }


        public TblUser User
        {
            get { return GlobalVar.TblUser; }
        }

        public List<string> PrintedInvoiceList
        {
            get
            {
                return _PrintedInvoiceList;
            }
            set
            {
                _PrintedInvoiceList = value;
            }
        }

        public bool CanPrint
        {
            set { _CanPrint = value; }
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
                return _FormulaFields;
            }
            set
            {
                _FormulaFields = value;
            }
        }


        public string SelectedInvoiceTax
        {
            get { return _SelectedInvoiceTax.Trim().TrimStart().TrimEnd(); }
            set { _SelectedInvoiceTax = value.Trim().TrimStart().TrimEnd(); }
        }

        private void TaxListing_DgvTaxInvoiceList_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            DoubleClick_APV_LookUP(ref TaxListing_DgvTaxInvoiceList, e.RowIndex, 1);

            //_SelectedInvoiceParameter = TaxListing_DgvTaxInvoiceList.Rows[e.RowIndex].Cells[1].Value.ToString();
            //_InvoicePresenter.GetRequestNoBySelectedINVNo();
            //if (string.IsNullOrEmpty(_SelectedInvoiceParameter) && TaxListing_DgvTaxInvoiceList.SelectedRows.Count <= 0)
            //{
            //    return;
            //}
            //_Utility.Clear(tab_MakeInvoice);
            //IsInvoiceLookUpState();
            //tab_Invoice.SelectedIndex = 1;
            //_InvoicePresenter.readSelectedInvoiceHdr();
            //_InvoicePresenter.readSelectedInvoiceDtl();
            //switch (cmbInvoiceType.Text)
            //{
            //    case "PAYMENT REQUEST":
            //        _InvoicePresenter.GetWithholdingTax(); 
            //        break;

            //    case "BATCH UPLOAD":
            //        _InvoicePresenter.GetBUWithholdTax();
            //        btn_MakeInvoiceDelete.Enabled = false;
            //        break;
            //}
            //GetTotalTaxAndBaseAmount();
            //_Utility.LookUpDocs(ref MI_dgvAttachmentList, "INV-" + txtInvoiceNo.Text, Invoice_ServerPath);
            //_SelectedInvoiceParameter = string.Empty;
        }

        public string Created_InvoiceNo
        {
            get
            {
                return _Created_InvoiceNo;
            }
            set
            {
                _Created_InvoiceNo = value;
            }
        }


        public qryInvoiceWitholdingTax qryInvoiceWitholdingTax
        {
            get { return _qryInvoiceWitholdingTax; }
        }

        public qryInvoiceTransaction qryInvoiceTransaction
        {
            get { return _qryInvoiceTransaction; }
        }

        public qryInvoicePosting qryInvoicePosting
        {
            get { return _qryInvoicePosting; }
        }

        private void InvoiceTransStat_txtPayee_TextChanged(object sender, EventArgs e)
        {
            //if (BGInvoiceLookUp.IsBusy)
            //{
            //    return;
            //}
            //objLookUp = "TransactionStat Payee";
            //_TransStat_Payee = txtUserName.Text;
            ////_Loading = new frmLoading(this);
            ////_Loading.Show();
            //Cursor.Current = Cursors.WaitCursor;
            //BGInvoiceLookUp.RunWorkerAsync(); 
        }

        public List<string> PayeeList
        {
            set
            {
                _InvoiceTransStat_PayeeList = new List<string>();

                _InvoiceTransStat_PayeeList = value;
            }
        }

        public string TransStat_Payee
        {
            get { return _TransStat_Payee; }
        }

        private void InvoiceTransStat_txtPayee_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.F2))
            {
                InvoiceTransStat_LookUp();
            }
        }

        private void InvoiceTransStat_LookUp()
        {
            if (BGInvoiceLookUp.IsBusy)
            {
                return;
            }
            _Loading = new frmLoading(this);
            _Loading.Show();
            _SearchString = InvoiceTransStat_txtPayee.Text;
            Cursor.Current = Cursors.WaitCursor;
            BGInvoiceLookUp.RunWorkerAsync();
        }

        private void InvoiceTransStat_txtPayee_Enter(object sender, EventArgs e)
        {
            _Utility.LookUpEnter(ref sender, ref objLookUp);
        }

        private void InvoiceTransStat_txtPayee_Leave(object sender, EventArgs e)
        {
            _Utility.LookUpLeave(ref sender);
        }

        public List<string> InvoiceList_ForPosting
        {
            get
            {
                return _InvoiceList_ForPosting;
            }
        }

        private void BGPosting_DoWork(object sender, DoWorkEventArgs e)
        {
            if (objPosting == null)
            {
                return;
            }
            switch (objPosting.ToString().ToUpper())
            {
                case "INVOICE POSTING":
                    {
                        _InvoicePresenter.CanPostInvoice();
                        if (_CanPost)
                        {
                            _InvoicePresenter.PostSelectedInvoiceList();
                        }
                    }
                    break;
            }
        }

        private void BGPosting_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            switch (objPosting.ToString())
            {
                case "INVOICE POSTING":
                    _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());

                    break;
            }
        }

        private void BGPosting_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            switch (objPosting.ToString().ToUpper())
            {
                case "INVOICE POSTING":
                    {
                        _Loading.LoadingUpdate(100, "Posting Complete!");
                        _InvoicePresenter.ClearOnPosting();
                        if (_CanPost)
                        {
                            lblTotalChecked.Text = "0";
                            lblTotalInvoice.Text = "0";
                            HidePanel_Posting();
                            //cmbSearchBy.SelectedIndex = -1;
                            PanelAnimation.HideAnimation(pnlTotalCheckedInvoice);
                            _GeneratedBatchNo = string.Empty;
                            Cursor.Current = Cursors.Arrow;
                            _MsgBox.NotifyInterface("Finish", "Posting Complete!",
                            frmMessageBox.NotifyInterfaceType.Information,
                            frmMessageBox.NotifyInterfaceButton.OK);
                            _Utility.Remove_SelecAllInDgv(ref dgv_InvoicePosting, "ChkInvoicePosting_Main");
                            _Utility.Clear(PostingPanel_DataGrid);
                            btn_PostingLookUp_Click(sender, e);

                        }
                    }
                    break;
            }
        }

        private void btnBU_DownloadTemplates_Click(object sender, EventArgs e)
        {
            FileNames = new string[] { "APV BATCH" };
            Cursor.Current = Cursors.WaitCursor;
            _InvoicePresenter.UpdateLoader();
            _Utility.Download_Template_Loader(FileNames, _LoaderTemplate_Path, APV_LoaderTemplate_Path, true);
        }

        private void btn_MakeInvoiceDownloadLoader_Click(object sender, EventArgs e)
        {
            FileNames = new string[] { "APV SINGLE", "CSP", "MARKETING", "RF", "OV", "CSV" };
            Cursor.Current = Cursors.WaitCursor;
            _InvoicePresenter.UpdateLoader();
            _Utility.Download_Template_Loader(FileNames, _LoaderTemplate_Path, APV_LoaderTemplate_Path, true);
        }

        public string SelectedClassID
        {
            get { return _SelectedClassID; }
        }

        public qryPayrollInfo qryPayrollInfo
        {
            get
            {
                return _qryPayrollInfo;
            }
            set
            {
                _qryPayrollInfo = new qryPayrollInfo();
                _qryPayrollInfo = value;
            }
        }

        public string SelectedPayrollNo
        {
            get
            {
                return _SelectedPayrollNo;
            }
        }

        public void ShowPayrollInfo()
        {
            if (!_CanRead_Payroll)
            {
                _Utility.Clear(tab_MakeInvoice);
                return;
            }
            _SelectedPayrollNo = _qryPayrollInfo.PayrollNo;
            txtRefNo.Text = _qryPayrollInfo.PayrollNo;
            _InvoicePresenter.GetPayrollHdrByPayrollNo();
            _InvoicePresenter.GetPayrollDisbursementAmountByPayrollNo();
            _InvoicePresenter.GetPayrollDtlByPayrollNo();
            _InvoicePresenter.GetVendorIDByPayrollNo();
            _InvoicePresenter.GetInvoiceVendorATC();
            _InvoicePresenter.GetInvoiceVendorBankList();
            NewState();
            EnableControls();
            txtRefNo.Select();
            _InvoicePresenter.DownloadPayrollGLRpt();
        }

        public bool CanPost
        {
            set { _CanPost = value; }
        }

        public DateTime PostingDate
        {
            get { return _PostingDate; }
        }

        public qryGetRequestInfoCriteria qryGetRequestInfoCriteria
        {
            get { return _qryGetRequestInfoCriteria; }
        }

        public void SearchRequestByRefNo()
        {
            if (!_Utility.Check_ThreeMaxChar_Search(txtRefNo.Text) || BGInvoiceLookUp.IsBusy)
            {
                return;
            }
            if (cmbClassID.Text.ToUpper() != "PAYROLL")
            {
                _qryGetRequestInfoCriteria = new qryGetRequestInfoCriteria();
                switch (MakeInvoice_cmbSearchRequest.Text.ToUpper())
                {
                    case "REFERENCE NO.":
                        _qryGetRequestInfoCriteria.RefNo = txtRefNo.Text;
                        _qryGetRequestInfoCriteria.VendorName = "";
                        break;
                    case "VENDOR NAME":
                        _qryGetRequestInfoCriteria.RefNo = "";
                        _qryGetRequestInfoCriteria.VendorName = txtRefNo.Text;
                        break;
                }
            }
            else
            {
                _SearchString = txtRefNo.Text;
            }
            _SelectedClassID = cmbClassID.Text;

            objLookUp = "REFERENCE";
            _Loading = new frmLoading(this);
            _Loading.Show();
            Cursor.Current = Cursors.WaitCursor;
            BGInvoiceLookUp.RunWorkerAsync();
        }

        public void GetInvoiceInfoByRequestNo(string SelectedRequestNo)
        {
            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
            _ReqNoFromRequest = SelectedRequestNo;
            if (!string.IsNullOrWhiteSpace(_ReqNoFromRequest) && !string.IsNullOrEmpty(_ReqNoFromRequest))
            {
                _Loading = new frmLoading(this);
                _Loading.Show();
                _Loading.LoadingUpdate(20, "Fetching Data");
                _Searched_RequestNo = _ReqNoFromRequest;
                tab_Invoice.SelectedIndex = 1;
                ShowInvoiceInfoByRefNo();
                _Loading.LoadingUpdate(100, "Fetching Finish");
            }
        }

        public void ShowPRUploadedBatchByFileName(string UploadedRequest_FileName)
        {
            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
            _UploadedRequestFileName = UploadedRequest_FileName;
            if (!string.IsNullOrWhiteSpace(_UploadedRequestFileName) && !string.IsNullOrEmpty(_UploadedRequestFileName))
            {
                tab_Invoice.SelectedIndex = 0;
                BU_cmbSelectTrans.Text = "Search Uploaded Batch Request";
                //BU_cmbSelectTrans_SelectionChangeCommitted(sender,e);
                BU_cmbSelectedTrans_Function();
                _Loading = new frmLoading(this);
                _Loading.Show();
                objUpload = "CREATE BATCH UPLOAD VIA PAYMENT REQUEST BATCH";
                Cursor.Current = Cursors.WaitCursor;
                BGUpload.RunWorkerAsync();
            }
        }

        public void ShowPayrollPop(string PayrollNo)
        {
            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
            tab_Invoice.SelectedIndex = 1;
            PanelAnimation.HideAnimation(pnl_LookUpApprovedRequest);

            txtRefNo.ReadOnly = false;
            txtRefNo.Enabled = true;
            txtRefNo.BackColor = SystemColors.ControlLightLight;
            txtRefNo.Select();
            cmbClassID.Enabled = true;
            cmbClassID.BackColor = SystemColors.ControlLightLight;
            cmbClassID.SelectedIndex = 0;
            MakeInvoice_cmbSearchRequest.SelectedIndex = 0;
            btn_MakeInvoiceRefresh.Enabled = true;
            objLookUp = "REFERENCE";
            MakeInvoice_cmbClassID.Text = "Reference No.";
            SearchRequestByRefNo();
        }

        public void ShowUSBPop(string USBBatchName)
        {
            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
            BU_dtpStartDate.Value = Convert.ToDateTime("01/01/" + DateTime.Now.Year);
            BU_dtpEndDate.Value = Convert.ToDateTime("12/31/" + DateTime.Now.Year);
            BU_txtSearchUploadedBatch.Text = USBBatchName;
            BU_cmbSelectTrans.Text = "Search Uploaded Batch Request";
            BU_cmbClassID.Text = "USB";
            SearchBatch();
        }

        public void ShowCabEcabPop(string CabEcabBatchName)
        {
            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
            BU_dtpStartDate.Value = Convert.ToDateTime("01/01/" + DateTime.Now.Year);
            BU_dtpEndDate.Value = Convert.ToDateTime("12/31/" + DateTime.Now.Year);
            BU_txtSearchUploadedBatch.Text = CabEcabBatchName;
            BU_cmbSelectTrans.Text = "Search Uploaded Batch Request";
            BU_cmbClassID.Text = "CAB/ECAB/ADB";
            SearchBatch();
        }

        public void ShowCSVFinancePop(string CSVBatchName)
        {
            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
            BU_dtpStartDate.Value = Convert.ToDateTime("01/01/" + DateTime.Now.Year);
            BU_dtpEndDate.Value = Convert.ToDateTime("12/31/" + DateTime.Now.Year);
            BU_txtSearchUploadedBatch.Text = CSVBatchName;
            BU_cmbSelectTrans.Text = "Search Uploaded Batch Request";
            BU_cmbClassID.Text = "CSV2";
            SearchBatch();
        }

        public void ShowCSVPop(string CSVBatchName)
        {
            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
            BU_dtpStartDate.Value = Convert.ToDateTime("01/01/" + DateTime.Now.Year);
            BU_dtpEndDate.Value = Convert.ToDateTime("12/31/" + DateTime.Now.Year);
            BU_txtSearchUploadedBatch.Text = CSVBatchName;
            BU_cmbSelectTrans.Text = "Search Uploaded Batch Request";
            BU_cmbClassID.Text = "CSV";
            SearchBatch();
        }

        public void ShowROPPop(string RopBatchName)
        {
            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
            BU_dtpStartDate.Value = Convert.ToDateTime("01/01/" + DateTime.Now.Year);
            BU_dtpEndDate.Value = Convert.ToDateTime("12/31/" + DateTime.Now.Year);
            BU_txtSearchUploadedBatch.Text = RopBatchName;
            BU_cmbSelectTrans.Text = "Search Uploaded Batch Request";
            BU_cmbClassID.Text = "ROP";
            SearchBatch();
        }

        public void ShowEROPPop(string RopBatchName)
        {
            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
            BU_dtpStartDate.Value = Convert.ToDateTime("01/01/" + DateTime.Now.Year);
            BU_dtpEndDate.Value = Convert.ToDateTime("12/31/" + DateTime.Now.Year);
            BU_txtSearchUploadedBatch.Text = RopBatchName;
            BU_cmbSelectTrans.Text = "Search Uploaded Batch Request";
            BU_cmbClassID.Text = "EROP";
            SearchBatch();
        }

        public void ShowCSPPop(string RopBatchName)
        {
            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
            BU_dtpStartDate.Value = Convert.ToDateTime("01/01/" + DateTime.Now.Year);
            BU_dtpEndDate.Value = Convert.ToDateTime("12/31/" + DateTime.Now.Year);
            BU_txtSearchUploadedBatch.Text = RopBatchName;
            BU_cmbSelectTrans.Text = "Search Uploaded Batch Request";
            BU_cmbClassID.Text = "CSP";
            SearchBatch();
        }

        public void ShowPaymentToSupplierPop(string RopBatchName)
        {
            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
            BU_dtpStartDate.Value = Convert.ToDateTime("01/01/" + DateTime.Now.Year);
            BU_dtpEndDate.Value = Convert.ToDateTime("12/31/" + DateTime.Now.Year);
            BU_txtSearchUploadedBatch.Text = RopBatchName;
            BU_cmbSelectTrans.Text = "Search Uploaded Batch Request";
            BU_cmbClassID.Text = "Payment To Supplier";
            SearchBatch();
        }

        public void ShowEstorePayoutPop(string BatchName, string ClassID)
        {
            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
            BU_dtpStartDate.Value = Convert.ToDateTime("01/01/" + DateTime.Now.Year);
            BU_dtpEndDate.Value = Convert.ToDateTime("12/31/" + DateTime.Now.Year);
            BU_txtSearchUploadedBatch.Text = BatchName;
            BU_cmbSelectTrans.Text = "Search Uploaded Batch Request";
            BU_cmbClassID.Text = ClassID;
            _SelectedBatchName = BatchName;
            SearchBatch();
        }

        public void ShowInvoiceInfoByRefNo()
        {
            _InvoicePresenter.GetInvoiceInfoByRefNo();
            _InvoicePresenter.GetInvoiceVendorATC();
            _InvoicePresenter.GetAccountCodes_ManualEncoding_ByDeptCode();
            _InvoicePresenter.GetInvoiceDtlByRefNo();
            _InvoicePresenter.GetDisbursementAmount();
            _InvoicePresenter.GetWithholdingTax();
            GetTotalTaxAndBaseAmount();
            _InvoicePresenter.GetInvoiceVendorBankList();
            _InvoicePresenter.GetReferenceByPRNo();

            NewState();
            EnableControls();
            txtRefNo.Select();
            _Utility.LookUpDocs(ref MI_dgvAttachmentList, _Searched_RequestNo, PR_ServerPath);
            txtRefNo.Text = _PRRefNo;
            if (cmbClassID.Text.ToUpper() == "PREPAYMENT")
            {
                ShowPrepayments_Expenses();
            }
        }

        public string PRRefNo
        {
            get { return _PRRefNo; }
            set { _PRRefNo = value; }
        }

        private void VoidAPV_btnLookUp_Click(object sender, EventArgs e)
        {
            if (BGInvoiceLookUp.IsBusy)
            {
                return;
            }
            _qryVoidAPVCriteria = new qryVoidAPVCriteria();
            _qryVoidAPVCriteria.StartDate = VoidAPV_dtpStartDate.Value;
            _qryVoidAPVCriteria.EndDate = VoidAPV_dtpEndDate.Value;
            if (VoidAPV_cmbClassID.Text == "ALL")
            {
                _qryVoidAPVCriteria.ClassID = "";
            }
            else
            {
                _qryVoidAPVCriteria.ClassID = VoidAPV_cmbClassID.Text.ToUpper();
            }
            _qryVoidAPVCriteria.UserName = VoidAPV_cmbUser.SelectedValue.ToString();
            switch (VoidAPV_cmbStatus.Text)
            {
                //                    VOID - NEW APV
                //CANCEL - POSTED APV
                //MEGA VOID - POSTED APV & PAYMENT
                case "VOID - NEW APV":
                    _qryVoidAPVCriteria.Status = "NEW APV";
                    break;
                case "CANCEL - POSTED APV":
                    _qryVoidAPVCriteria.Status = "POSTED APV";
                    break;
                default:
                    _qryVoidAPVCriteria.Status = "POSTED APV PAYMENT";
                    break;
            }

            objLookUp = "SEARCH APV PAYMENT VOID";
            _Loading = new frmLoading(this);
            _Loading.Show();
            Cursor.Current = Cursors.WaitCursor;
            BGInvoiceLookUp.RunWorkerAsync();
        }

        public qryVoidAPVCriteria qryVoidAPVCriteria
        {
            get
            {
                return _qryVoidAPVCriteria;
            }
        }

        private void VoidAPV_dgvList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {

        }

        private void VoidAPV_dgvList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            //_Utility.AddSelectAllToDgv(VoidAPV_dgvList, "ChkVoidAPV_Main");
        }

        private void VoidAPV_dgvList_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            _Utility.CheckItemOnDgv(ref VoidAPV_dgvList, e);
            ((MaterialSkin.Controls.MaterialCheckBox)VoidAPV_dgvList.Controls.Cast<Control>().Where(a => a.Name.ToUpper() == ("ChkVoidAPV_Main").ToUpper()).FirstOrDefault()).Checked =
               VoidAPV_dgvList.Rows.Cast<DataGridViewRow>().Where(a => Convert.ToBoolean(a.Cells[0].Value) == true).Count() == VoidAPV_dgvList.RowCount;
        }

        public IList<qryVoidAPV> qryVoidAPV
        {
            set
            {
                _qryVoidAPV = new List<qryVoidAPV>();
                _qryVoidAPV = value.ToList();
            }
        }

        private void VoidAPV_btnCVoid_Click(object sender, EventArgs e)
        {
            if (BGUpload.IsBusy || !_Utility.DgvHasChecked(VoidAPV_dgvList))
            {
                return;
            }

            string _VoidMsg = string.Empty;
            switch (_qryVoidAPVCriteria.Status)
            {
                case "NEW APV": //Void New APV
                    _VoidMsg = "Void New APV";
                    break;

                case "POSTED APV": //Update as New APV
                    _VoidMsg = "Cancel Posted APV";
                    break;

                default: //Void APV and Payment
                    _VoidMsg = "Mega Void APV and Payment";
                    break;
            }

            if (_MsgBox.NotifyInterface("VOID", "Are you sure to " + _VoidMsg + " with all selected APV No.?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
            {
                _frmDeleteBox = new frmDeleteBox();
                string Void = "all selected items?";
                //if (_frmDeleteBox.ShowConfirmDialog(ref Void, frmDeleteBox.InputDialogType.Void) == DialogResult.Yes)
                //{
                _InvoiceList_ForVoid = VoidAPV_dgvList.Rows
                                .OfType<DataGridViewRow>()
                                .Where(r => Convert.ToBoolean(r.Cells[0].Value) == true)
                                .Select(r => r.Cells[1].Value.ToString())
                                .ToList();
                objUpload = "VOID";
                _Loading = new frmLoading(this);
                _Loading.Show();
                Cursor.Current = Cursors.WaitCursor;
                BGUpload.RunWorkerAsync();
                //}
            }
        }

        public List<string> InvoiceList_ForVoid
        {
            get
            {
                return _InvoiceList_ForVoid;
            }
        }

        public bool CanVoid
        {
            set
            {
                _CanVoid = value;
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

        public void GetTotalTaxAndBaseAmount()
        {
            if (dgvWithHoldingTaxComputation.Rows.Count <= 0)
            {
                return;
            }
            decimal _totalBaseAmount = 0.00M;
            decimal _totalTax = 0.00M;

            for (int i = 0; i < dgv_InvoiceDetails.Rows.Count; i++)
            {
                if (dgv_InvoiceDetails.Rows[i].Cells["Account"].Value == null)
                {
                    continue;
                }
                if (Convert.ToString(dgv_InvoiceDetails.Rows[i].Cells["Description"].Value).ToUpper().Contains("WITHOLDING TAX"))
                {
                    _totalTax += Math.Round(Convert.ToDecimal(dgv_InvoiceDetails.Rows[i].Cells["Credit"].Value), 2);
                }
                foreach (TblChartOfAccounts item in _TblChartOfAccounts)
                {
                    if (dgv_InvoiceDetails.Rows[i].Cells["Account"].Value.ToString() == item.AccountCode)
                    {
                        if (cmbClassID.Text == "RENTAL")
                        {
                            if (item.AccountDesc.ToUpper() != "RENT")
                            {
                                continue;
                            }
                        }
                        if (item.Type == "EXPENSE" || item.Type == "ASSET" && item.AccountCode != "1711141")
                        {
                            _totalBaseAmount += Math.Round(Convert.ToDecimal(dgv_InvoiceDetails.Rows[i].Cells["Debit"].Value), 2);
                        }
                    }
                }
            }

            dgvWithHoldingTaxComputation.Rows[0].Cells[2].Value = _totalBaseAmount.ToString("N2");
            dgvWithHoldingTaxComputation.Rows[0].Cells[3].Value = _totalTax.ToString("N2");
            lblTotalTax.Text = _totalTax.ToString("N2");
        }

        private void cmbClassID_SelectionChangeCommitted(object sender, EventArgs e)
        {
            switch (this.cmbClassID.GetItemText(this.cmbClassID.SelectedItem).ToUpper())
            {
                case "PREPAYMENT":
                    ShowPrepayments_Expenses();
                    break;
                default:
                    break;
            }

            _InvoicePresenter.GetAccountCodes_ManualEncoding_ByDeptCode();

            switch (cmbInvoiceType.Text)
            {
                case "PAYMENT REQUEST":
                    _InvoicePresenter.GetInvoiceDtlByRefNo();
                    _InvoicePresenter.GetWithholdingTax();
                    _InvoicePresenter.GetDisbursementAmount();

                    break;

                case "BATCH UPLOAD":
                    _InvoicePresenter.GenerateBUDtl();
                    _InvoicePresenter.GetBUWithholdTax();
                    _InvoicePresenter.GetDisbursementAmount_BU();
                    break;
            }
            GetTotalTaxAndBaseAmount();
            //OtherPayables_ShowInputBox();
        }

        private void DoubleClick_APV_LookUP(ref DataGridView dgv, int RowIndex, int Cell)
        {
            _SelectedInvoiceParameter = dgv.Rows[RowIndex].Cells[Cell].Value.ToString();
            _InvoicePresenter.GetRequestNoBySelectedINVNo();
            if (string.IsNullOrEmpty(_SelectedInvoiceParameter) && dgv_InvoiceDetails.SelectedRows.Count <= 0)
            {
                return;
            }
            _Utility.Clear(tab_MakeInvoice);
            IsInvoiceLookUpState();
            tab_Invoice.SelectedIndex = 1;
            _InvoicePresenter.readSelectedInvoiceHdr();
            _InvoicePresenter.readSelectedInvoiceDtl();
            switch (cmbInvoiceType.Text)
            {
                case "PAYMENT REQUEST":
                    _InvoicePresenter.GetWithholdingTax();

                    break;

                case "BATCH UPLOAD":
                    _InvoicePresenter.GetBUWithholdTax();
                    btn_MakeInvoiceDelete.Enabled = false;
                    break;
            }
            GetTotalTaxAndBaseAmount();
            _Utility.LookUpDocs(ref MI_dgvAttachmentList, "INV-" + txtInvoiceNo.Text, InvoiceDocs_ServerPath);
            if (MI_dgvAttachmentList.Rows.Count <= 0)
            {
                _Utility.LookUpDocs(ref MI_dgvAttachmentList, _Searched_RequestNo, PR_ServerPath);
            }
            _InvoicePresenter.GetPaymentDetails();
            _SelectedInvoiceParameter = string.Empty;
        }

        private void BU_cmbSelectTrans_SelectionChangeCommitted(object sender, EventArgs e)
        {
            //BU_cmbSelectedTrans_Function();
        }

        private void BU_cmbSelectedTrans_Function()
        {
            BU_pnlTOP.Visible = true;
            pnlBU_BackDate.Visible = false;

            if (BU_pnlTOP.Height <= 0)
            {
                PanelAnimation.ShowAnimation(BU_pnlTOP, 31);
            }

            //switch (BU_cmbSelectTrans.Text)
            //{
            //    case "Create CSP":
            //        BatchUpload_lblTypeOfTransaction.Text = "Billing No:";
            //        pnlBU_BackDate.Visible = true;
            //        //_Utility.Remove_SelecAllInDgv(ref dgvBatchUploadUploading, "ChkCSP_Main");
            //        break;

            //    case "Create ROP":
            //        BatchUpload_lblTypeOfTransaction.Text = "ROP batch name:";
            //        //_Utility.Remove_SelecAllInDgv(ref dgvBatchUploadUploading, "ChkROP_Main");
            //        break;
            //}

            switch (BU_cmbSelectTrans.Text)
            {
                case "Create CSP":
                case "Create ROP":
                    txtBatchUploadFile.Visible = false;
                    BU_txtSearchUploadedBatch.Visible = true;
                    BU_pnlCriteria.Height = 30;
                    BU_pnlclassID.Visible = false;
                    lblClassID.Visible = false;
                    break;
                case "APV Batch Upload":
                    BatchUpload_lblTypeOfTransaction.Text = "File:";
                    txtBatchUploadFile.Visible = true;
                    BU_txtSearchUploadedBatch.Visible = false;
                    BU_pnlCriteria.Height = 0;
                    BU_pnlclassID.Visible = true;
                    lblClassID.Visible = true;
                    break;

                default:
                    BatchUpload_lblTypeOfTransaction.Text = "Batch File Name:";
                    txtBatchUploadFile.Visible = false;
                    BU_txtSearchUploadedBatch.Visible = true;
                    BU_pnlCriteria.Height = 30;
                    BU_pnlclassID.Visible = true;
                    lblClassID.Visible = true;
                    //if (BU_pnlTOP.Height > 0)
                    //{
                    //    PanelAnimation.HideAnimation(BU_pnlTOP);
                    //}
                    //PanelAnimation.ShowAnimation(BU_pnlSearchBatch, 31);
                    break;
            }
            BatchUpload_lblTypeOfTransaction.AutoSize = true;
            int Lbl_size = BatchUpload_lblTypeOfTransaction.Width;
            BatchUpload_lblTypeOfTransaction.AutoSize = false;
            BatchUpload_lblTypeOfTransaction.Width = Lbl_size;

            dgvBatchUploadUploading.DataSource = null;
            dgvBatchUploadUploading.Rows.Clear();
            dgvBatchUploadUploading.Columns.Clear();
            dgvBatchUploadUploading.Refresh();
            txtBatchUploadFile.Text = "";
            cmbBatchUploadFP.Enabled = true;
            pnl_LoadingBody.Visible = false;
            _qrySingleLoaderContents = null;
            BGUpload.CancelAsync();
            _BU_SelectedTransaction = BU_cmbSelectTrans.Text.ToUpper();
            _Utility.Remove_SelecAllInDgv(ref dgvBatchUploadUploading, string.Empty);
        }

        private void BU_txtSearchBatch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.F2)
            {
                //if (!_Utility.Check_ThreeMaxChar_Search(BU_txtSearchUploadedBatch.Text) || BGInvoiceLookUp.IsBusy)
                SearchBatch();
            }
        }

        public void SearchBatch()
        {
            if (BGInvoiceLookUp.IsBusy)
            {
                return;
            }
            _qryReadPRUploadedBatchCriteria = new qryReadPRUploadedBatchCriteria();
            _qryReadPRUploadedBatchCriteria.TrxName = BU_txtSearchUploadedBatch.Text;
            _qryReadPRUploadedBatchCriteria.StartDate = BU_dtpStartDate.Value;
            _qryReadPRUploadedBatchCriteria.EndDate = BU_dtpEndDate.Value;
            _qryReadPRUploadedBatchCriteria.ClassID = BU_cmbClassID.Text.ToUpper();

            _SearchString = BU_txtSearchUploadedBatch.Text;
            switch (BU_cmbClassID.Text.ToUpper())
            {
                case "EROP":
                case "ROP":
                case "CSP":
                case "CSV":
                case "CSV2":
                case "USB":
                case "CAB/ECAB/ADB":
                case "ESTORE PAYOUT":
                    //case "PAYMENT TO SUPPLIER":

                    objLookUp = "CREATE " + BU_cmbClassID.Text.ToUpper();
                    break;

                //case "PAYMENT TO SUPPLIERS":
                //case "RENTAL":

                //    break;

                default:
                    if (_qryDataSource != null)
                    {
                        switch (_qryDataSource.SystemCode.ToUpper())
                        {
                            case "SPASV2":

                                break;
                            default:
                                break;
                        }
                        break;
                    }
                    objLookUp = BU_cmbSelectTrans.Text.ToUpper();
                    break;
            }

            _Loading = new frmLoading(this);
            _Loading.Show();
            Cursor.Current = Cursors.WaitCursor;
            BGInvoiceLookUp.RunWorkerAsync();
        }

        public IList<qryPRUploadedBatch> TblUploadedPRBatch_List
        {
            set { _TblUploadedPRBatch_List = value.ToList(); }
        }

        public string UploadedRequestFileName
        {
            get
            {
                return _UploadedRequestFileName;
            }
        }

        private bool _IsPRBatchUploadedSelected()
        {
            if (_BU_SelectedTransaction == "SEARCH UPLOADED BATCH REQUEST")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        public void APV_NewTab(string BatchName)
        {
            //if (GlobalVar.RefCompany.CompanyCode != "TSPG")
            //{
            //    return;
            //}

            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;

            if (!string.IsNullOrEmpty(BatchName))
            {
                _SelectedBatchName = BatchName;
                _InvoicePresenter.GetTopDataSource();
                switch (_qryDataSource.SystemCode.ToUpper())
                {
                    case "SPASV2":
                        objLookUp = "COLLECT DATASOURCE";
                        BU_dtpStartDate.Value = _qryDataSource.EndorsedDate;
                        BU_dtpEndDate.Value = _qryDataSource.EndorsedDate;
                        BU_txtSearchUploadedBatch.Text = BatchName;
                        BU_cmbSelectTrans.Text = "Search Uploaded Batch Request";
                        BU_cmbClassID.Text = _qryDataSource.ClassID.ToUpper();
                        SearchBatch();
                        break;

                    default:
                        break;
                }
            }

        }

        public IList<qrySingleLoaderContents> qrySingleLoaderContents
        {
            get
            {
                return _qrySingleLoaderContents.ToList();
            }
            set
            {
                _qrySingleLoaderContents = new List<qrySingleLoaderContents>();
                _qrySingleLoaderContents = value.ToList();
            }
        }

        private void tab_Invoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            this._owner.Text = this.Tag.ToString() + " - " + tab_Invoice.SelectedTab.Text.ToString();
        }

        public string BatchLoader_AccountNo
        {
            get { return _AccountNo; }
        }

        public int BatchLoader_PaymentType
        {
            get { return _PaymentType; }
        }

        public void APV_NewTab_ForPosting(string InvoiceNo)
        {
            this.NewTab();
            pnlSeperator.Visible = false;
            btnbk1.Visible = false;
            tab_Invoice.SelectedTab = tab_Posting;
            _NewTabSelected_InvoiceNo = InvoiceNo;
            _InvoicePresenter.GetInvoiceDateByInvoiceNo();
            Posting_dtpStartDate.Value = _NewTab_SelectedInvoiceDate;
            PostingLookUp_Function();
        }

        public string NewTabSelected_InvoiceNo
        {
            get
            {
                return _NewTabSelected_InvoiceNo;
            }
        }

        public DateTime NewTab_SelectedInvoiceDate
        {
            set
            {
                _NewTab_SelectedInvoiceDate = value;
            }
        }


        public bool CanReadPayroll
        {
            get
            {
                return _CanRead_Payroll;
            }
            set
            {
                _CanRead_Payroll = value;
            }
        }

        private void btn_PrintAPV_Click(object sender, EventArgs e)
        {

        }


        public TblEmployee TblEmployee
        {
            get { return GlobalVar.TblEmployee; }
        }

        private void BatchUpload_lblTypeOfTransaction_SizeChanged(object sender, EventArgs e)
        {
            BU_lblEndDate.Width = BatchUpload_lblTypeOfTransaction.Width;
        }

        public qryReadPRUploadedBatchCriteria qryReadPRUploadedBatchCriteria
        {
            get { return _qryReadPRUploadedBatchCriteria; }
        }

        private void InvoiceTransStat_dgvList_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                try
                {
                    if (e.RowIndex >= 0)
                    {
                        //InvoiceTransStat_dgvList.ContextMenuStrip = 
                        InvoiceTransStat_dgvList.CurrentCell = InvoiceTransStat_dgvList.Rows[e.RowIndex].Cells[e.ColumnIndex];

                        InvoiceTransStat_dgvList.Rows[e.RowIndex].Selected = true;
                        InvoiceTransStat_dgvList.Focus();

                        _PopPayment_PaymentNumber = InvoiceTransStat_dgvList.Rows[e.RowIndex].Cells["PaymentNumber"].Value.ToString();
                        // _ViewSelectedRequestNo = dgv_RequestPosting.Rows[e.RowIndex].Cells["RequestNo"].Value.ToString();
                    }
                }
                catch (Exception)
                {

                }
            }
        }

        public void Show_PopPaymentInfo()
        {
            //if (!string.IsNullOrEmpty(_PopPayment_PaymentNumber))
            //{
            frmPopPaymentInfo _frmPopPaymentInfo = new frmPopPaymentInfo(_PopPayment_PaymentNumber);
            _frmPopPaymentInfo.ShowDialog();
            //}
        }

        private void TS_PopPaymentInfo_Click(object sender, EventArgs e)
        {
            Show_PopPaymentInfo();
        }

        private void VoidAPV_txtSearchGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _Utility.DynamicFilterDgv(VoidAPV_dgvList, VoidAPV_txtSearchGrid.Text);
            }
        }

        private void VoidAPV_btnClear_Click(object sender, EventArgs e)
        {
            _Utility.Remove_SelecAllInDgv(ref VoidAPV_dgvList, "ChkVoidAPV_Main");
            dgv_InvoicePosting.DataSource = null;
        }

        public IList<qryCSPList> qryCSPList
        {
            get
            {
                return _qryCSPList;
            }
            set
            {
                _qryCSPList = new List<qryCSPList>();
                _qryCSPList = value.ToList();
            }
        }


        public List<string> SelectedTrxInAPVBatch
        {
            get { return _InvoiceList_ForAPVTrxBatch; }
        }

        private void dgv_PaymentDetails_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            if (dgv_PaymentDetails.Rows.Count <= 0)
            {
                pnlPaymentDetails.Visible = false;
            }
        }

        private void dgv_PaymentDetails_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            if (dgv_PaymentDetails.Rows.Count > 0)
            {
                pnlPaymentDetails.Visible = true;
            }
        }

        public IList<qryPaymentDetails> qryPaymentDetails
        {
            set
            {
                //_qryPaymentDetails = new List<qryPaymentDetails>();
                //_qryPaymentDetails = value.ToList();

                for (int i = 0; i < value.Count; i++)
                {
                    dgv_PaymentDetails.Rows.Add
                                (
                                        value[i].Account,
                                        value[i].AccountDesc,
                                        value[i].Territory,
                                        value[i].Division,
                                        value[i].Department,
                                        value[i].Debit.ToString("N2"),
                        //string.Format("{0:#,0.##}", Convert.ToDecimal(value[i].Debit)),
                                        value[i].Credit.ToString("N2")
                        //string.Format("{0:#,0.##}", Convert.ToDecimal(value[i].Credit)),
                                );
                }
                //dgv_PaymentDetails.DataSource = _Utility.ToDataTable<qryPaymentDetails>(this._qryPaymentDetails);
            }
        }

        public void ShowPrepayments_Expenses()
        {
            //List<string> _ListOfExpense = new List<string>();
            //_ListOfExpense = _TblChartOfAccounts.Where(i => i.Type == "EXPENSE").Select(a => a.AccountDesc).ToList();
            //frmLookUp f = new frmLookUp(_Utility.ToDatable_ByListString(_ListOfExpense, "AccountDesc"), "AccountDesc", "Expense for Prepayment");
            //f.ShowDialog();

            ////while (f.Records == null)
            ////{
            ////    f.ShowDialog();
            ////}
            //if (f.Records == null)
            //{
            //    MakeAPV_lblPrepExpense.Text = "Prepayment Reversal: Rent";
            //    _PrepaymentSelected_ExpenseAcctCode = "5511000";
            //    return;
            //}

            //_PrepaymentSelected_ExpenseAcctCode = _TblChartOfAccounts.Where(a => a.AccountDesc.ToUpper() == f.Records[0].ToString().ToUpper()).Select(a => a.AccountCode).FirstOrDefault().ToString();
            frmPopPrepayment f = new frmPopPrepayment(txtInvoiceNo.Text);

            //if (f.TblPrepaymentExpense == null)
            //{ 
            switch (f.ShowDialog())
            {
                case DialogResult.Cancel:
                    cmbClassID.SelectedIndex = 1;
                    break;
                case DialogResult.OK:
                    _TblPrepaymentExpense = new TblPrepaymentExpense();
                    _TblPrepaymentExpense = f.GetSelectedAccounts;
                    MakeAPV_lblPrepExpense.Text = "Prepayment Expense: " + _TblPrepaymentExpense.ExpenseAcctDesc + "; Branch: " + _TblPrepaymentExpense.BranchAcctDesc; //+ f.Records[0].ToString();

                    break;
            }
            //}

        }

        public string SelectedPrepaymentExpAcctCode
        {
            get { return _PrepaymentSelected_ExpenseAcctCode; }
        }

        public DateTime BU_APVDate
        {
            get
            {
                return _BU_APVDate;
            }
        }

        public IList<qryROPList> qryROPList
        {
            get
            {
                return _qryROPList;
            }
            set
            {
                _qryROPList = new List<qryROPList>();
                _qryROPList = value.ToList();
            }
        }

        public IList<qryROPList> qryEROPList
        {
            get
            {
                return _qryEROPList;
            }
            set
            {
                _qryEROPList = new List<qryROPList>();
                _qryEROPList = value.ToList();
            }
        }

        private void BU_cmbSelectTrans_TextChanged(object sender, EventArgs e)
        {
            BU_cmbSelectedTrans_Function();
        }

        private void BU_cmbClassID_TextChanged(object sender, EventArgs e)
        {
            pnlBU_BackDate.Visible = false;

            switch (BU_cmbClassID.Text)
            {
                case "CSP":
                    BatchUpload_lblTypeOfTransaction.Text = "Billing No:";
                    pnlBU_BackDate.Visible = true;
                    //_Utility.Remove_SelecAllInDgv(ref dgvBatchUploadUploading, "ChkCSP_Main");
                    break;

                case "CSV2":
                    BatchUpload_lblTypeOfTransaction.Text = "Batch name:";
                    cmbBatchUploadFP.Text = "CHECK VOUCHER - BDO:920:Heroes Hills";
                    break;

                default:
                    BatchUpload_lblTypeOfTransaction.Text = "Batch name:";
                    //cmbBatchUploadFP.Text = "CHECK WRITING - BDO:920:Heroes Hills";
                    //_Utility.Remove_SelecAllInDgv(ref dgvBatchUploadUploading, "ChkROP_Main");
                    break;
            }
        }

        private void txtROPTransmittal_BatchName_KeyDown(object sender, KeyEventArgs e)
        {
            //if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.F2)
            //{
            //    _SelectedBatchName = txtROPTransmittal_BatchName.Text;
            //    switch (transmittalReport_cmbClassID.Text)
            //    {
            //        case "ROP":
            //            objLookUp = "ROP TRANSMITTAL REPORT";
            //            break;

            //        case "CSV":
            //            objLookUp = "CSV TRANSMITTAL REPORT";
            //            break;
            //    }
            //    _Loading = new frmLoading(this);
            //    _Loading.Show();
            //    Cursor.Current = Cursors.WaitCursor;
            //    BGInvoiceLookUp.RunWorkerAsync();
            //}
        }

        public string SelectedBatchName
        {
            get
            {
                return _SelectedBatchName;
            }
        }

        public string ROPTransmittalRpt_Path
        {
            get
            {
                switch (GlobalVar.RefCompany.CompanyCode)
                {
                    case "TSPLP":
                        return APV_ROP_TransmittalRpt_Path_Test;
                    default:
                        return APV_ROP_TransmittalRpt_Path;
                }
            }
        }

        public string ROPTransmittalRPT_Localpath
        {
            get
            {
                return InvoicePath_ROPTransmittal_LocalPath;
            }
        }

        public string CSVTransmittalRpt_Path
        {
            get
            {
                switch (GlobalVar.RefCompany.CompanyCode)
                {
                    case "TSPLP":
                        return APV_CSV_TransmittalRpt_Path_Test;
                    default:
                        return APV_CSV_TransmittalRpt_Path;
                }
            }
        }

        public string CSVTransmittalRPT_Localpath
        {
            get
            {
                return InvoicePath_CSVTransmittal_LocalPath;
            }
        }

        public string CSPTransmittalRpt_Path
        {
            get
            {
                switch (GlobalVar.RefCompany.CompanyCode)
                {
                    case "TSPLP":
                        return APV_CSP_ProcessSheetRpt_Path_Test;
                    default:
                        return APV_CSP_ProcessSheetRpt_Path;
                }
            }
        }

        public string CSPTransmittalRPT_Localpath
        {
            get
            {
                return InvoicePath_CSP_ProcessSheet_LocalPath;
            }
        }

        public string CABProcessSheetRpt_Path
        {
            get
            {
                switch (GlobalVar.RefCompany.CompanyCode)
                {
                    case "TSPLP":
                        return APV_CAB_ProcessSheetRpt_Path_Test;
                    default:
                        return APV_CAB_ProcessSheetRpt_Path;
                }
            }
        }

        public string InvLOC_ProcessSheetRpt_Path
        {
            get
            {
                if (GlobalVar.RefCompany.CompanyName.Contains("TEST"))
                {
                    return APV_InventoryLOC_Path_Test;
                }
                else
                {
                    return APV_InventoryLOC_Path;
                }
            }
        }

        public string CABProcessSheetRpt_Localpath
        {
            get
            {
                return InvoicePath_CABProcessSheet_LocalPath;
            }
        }

        public string USBProcessSheet_Path
        {
            get
            {
                switch (GlobalVar.RefCompany.CompanyCode)
                {
                    case "TSPLP":
                        return APV_USB_ProcessSheetRpt_Path_Test;
                    default:
                        return APV_USB_ProcessSheetRpt_Path;
                }
            }
        }

        public string USBProcessSheet_Localpath
        {
            get
            {
                return InvoicePath_USBProcessSheet_LocalPath;
            }
        }

        public string InvLOC_ProcSheet_LocalPath
        {
            get
            {
                return InvoicePath_InvLOC_ProcessSheet_LocalPath;
            }
        }

        public string PR_FilesServerPath
        {
            get
            {
                return PR_ServerPath;
            }
        }

        public string APV_FilesServerPath
        {
            get
            {
                return InvoiceDocs_ServerPath;
            }
        }

        private void TaxListing_txtSearchInGrid_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                _Utility.DynamicFilterDgv(TaxListing_DgvTaxInvoiceList, TaxListing_txtSearchInGrid.Text);
            }
        }

        public bool CanEdit
        {
            set { _CanEdit = value; }
        }

        public string OnEditingAPVNo
        {
            get { return _APVNo_OnEdit; }
        }

        private void txtInvoiceNo_TextChanged(object sender, EventArgs e)
        {
            if (!String.IsNullOrEmpty(_APVNo_OnEdit))
            {
                if (_APVNo_OnEdit != txtInvoiceNo.Text)
                {
                    _InvoicePresenter.RemoveAPVOnEditingByUser();
                }
            }
        }

        public IList<qryCSVList> qryCSVList
        {
            get
            {
                return _qryCSVList;
            }
            set
            {
                _qryCSVList = new List<qryCSVList>();
                _qryCSVList = value;
            }
        }


        public IList<qryCABList> qryCABList
        {
            get
            {
                return _qryCABList;
            }
            set
            {
                _qryCABList = new List<qryCABList>();
                _qryCABList = value;
            }
        }

        public IList<qryUSBList> qryUSBList
        {
            get
            {
                return _qryUSBList;
            }
            set
            {
                _qryUSBList = new List<qryUSBList>();
                _qryUSBList = value;
            }
        }

        private void Posting_txtSearchGrid_TextChanged(object sender, EventArgs e)
        {
            _Utility.DynamicFilterDgv(dgv_InvoicePosting, Posting_txtSearchGrid.Text);
        }

        private void pnlInvoice_Closed(object sender, EventArgs e)
        {
            _InvoicePresenter.RemoveAPVOnEditingByUser();
        }

        public string APV_TransmittalServerPath
        {
            get
            {
                return _APV_TransmittalServerPath;
            }
        }

        public bool IsNoTransmittalReport
        {
            get
            {
                return _NoTransmittalReport;
            }
            set
            {
                _NoTransmittalReport = value;
            }
        }

        private void tsmenu_TransmittalReport_Click(object sender, EventArgs e)
        {
            _InvoicePresenter.CanPrintTransmittalReport();
            if (_CanPrint)
            {
                switch (cmbClassID.Text.ToUpper())
                {
                    case "ROP":
                    case "EROP": _InvoicePresenter.DownloadROPTransmittalReport(); break;

                    case "CSV":
                    case "CSV2": _InvoicePresenter.DownloadCSVTransmittalReport(); break;

                    case "CAB/ECAB/ADB": _InvoicePresenter.DownloadCABTransmittalReport(); break;

                    case "USB": _InvoicePresenter.DownloadUSBTransmittalReport(); break;

                    case "INVENTORY": _InvoicePresenter.DownloadInventoryTransmittalReport(); break;

                    case "ESTORE PAYOUT":
                    case "CSP": _InvoicePresenter.DownloadTransmittalReport(); break;

                }
            }
        }

        private void tsmenu_APVReport_Click(object sender, EventArgs e)
        {
            _InvoicePresenter.CanPrintAPV();
            if (_CanPrint)
            {
                _InvoicePresenter.GetAPVReport();
                frmReportViewer reportViewer = new frmReportViewer(this);
                //reportViewer.Show();
                reportViewer.DownloadToPDFReport(InvoiceDownloadDocs_LocalPath + "APV - " + txtInvoiceNo.Text + ".pdf");
            }
        }

        public bool HasMoreDecimal
        {
            set { _HasMoreDecimals = value; }
        }

        public IList<RefModulePayType> RefModulePayType
        {
            set
            {
                List<RefModulePayType> _OrderedList = new List<RefModulePayType>();
                RefModulePayType _RefModulePayTypeAll = new RefModulePayType();
                _RefModulePayTypeAll.RequestDesc = "ALL";
                _RefModulePayTypeAll.RequestType = 0;
                _RefModulePayTypeAll.ModuleCode = "APV WITHOLDING TAX";
                _OrderedList.Add(_RefModulePayTypeAll);
                value = value.Where(x => x.ModuleCode.ToUpper() == "APV WITHOLDING TAX").OrderBy(x => x.RequestType).ToList();
                _OrderedList.AddRange(value);

                TaxListing_CmbClassIDList.DisplayMember = "RequestDesc";
                TaxListing_CmbClassIDList.ValueMember = "RequestType";
                TaxListing_CmbClassIDList.DataSource = _OrderedList.Select(a => new
                {
                    RequestType = a.RequestType,
                    RequestDesc = a.RequestDesc
                }).ToList();
            }
        }


        public string EndorsedDate
        {
            set { MakeAPV_lblEndorsedDate.Text = value; }
        }

        public DataTable DtExcelRpt
        {
            get
            {
                return _DtExcelRpt;
            }
        }


        public IList<rptAPVStatExcel> rptAPVStatExcel
        {
            get
            {
                return _rptAPVStatExcel_List.ToList();
            }
            set
            {
                _rptAPVStatExcel_List = new List<rptAPVStatExcel>();
                _rptAPVStatExcel_List = value.ToList();
                _DtExcelRpt = new DataTable();
                _DtExcelRpt = _Utility.ToDataTable(_rptAPVStatExcel_List);
            }
        }

        public string ExcelFile
        {
            get
            {
                return _ExcelFile;
            }
        }

        public qryDataSource qryDataSource
        {
            set
            {
                _qryDataSource = new qryDataSource();
                _qryDataSource = value;
            }
        }

        public string InvLOC_AttachmentsPath
        {
            get
            {
                return APV_LOC_AttachmentsPath;
            }
        }

        public string APVAttachmentSheet_LocalPath
        {
            get
            {
                return Path.Combine(InvoicePath_APVAttachmentSheet_LocalPath, "Invoice_Docs\\" + _SelectedClassID + " Process Sheet\\");
            }
        }

        public TblPrepaymentExpense TblPrepaymentExpense
        {
            get { return _TblPrepaymentExpense; }
        }
        public string[] LoaderArray
        {
            get { return FileNames; }
        }

        public string LoaderTemplate_Path
        {
            get { return _LoaderTemplate_Path; }
        }
    }
}

