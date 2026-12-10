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
using MetroFramework;
using SPASv1.Domain.LookUps;
using SPASv1.Presentation.Interfaces;
using SPASv1.Domain.Models;
using SPASv1.Presentation.Presenters;
using SPASv1.Domain.Views;
using DevComponents.DotNetBar;

using System.Text.RegularExpressions;
using SPASv1.Forms.AR;

namespace SPASv1.Forms.AP
{
    public partial class pnlVendor : pnlSlider, IVendorView
    {

        #region Private Member Variables

        VendorPresenter _VendorPresenter;

        //STRING
        private string ATC;
        private string Desc;
        private string Rate;
        private string nl = Environment.NewLine;
        //private string[] Hide;
        private string adid;
        private string _TmpVar;
        private string _SelectedAccountNo;
        private string _SelectedATC;
        private string _SelectedAddressID;
        private string _VendorID;
        private string _SelectedVendorID;
        private string _SelectedATCType;
        private string _OldVendorID;
        private string _SearchVendorColumnName;
        private string _LoadingMessage;
        private string _Filepath;

        //BOOLEAN
        //private bool isDefaultATC = false;
        //private bool isSubjAsVAT = false;
        //private bool isDefaultBank = false;
        //private bool isDefaultAddress = false;
        //private bool isEmptyField = false;
        private bool _CellSelected;
        private bool _CanCreate;
        private bool _CanRead;
        private bool result;
        //private bool isVendorActive = false; 
        private bool _success;
        private bool _CanInsertToGrid;
        private bool _CanDelete;
        private bool _CanUpdate;
        private bool _isEdit = false;
        private bool _isNew = false;
        private bool _VendorUploadStat;
        private bool _CanLookUp;
        private bool _IsTemp;

        //INTEGER
        private int _DefaultCount = 0;
        private int _BankRowIndex = 0;
        private int _TaxRowIndex = 0;
        private int _AddressRowIndex = 0;
        private int _LoadingValue;

        private object objLookUp;

        //LIST STRING
        private List<MetroFramework.Controls.MetroTextBox> ListTxt = new List<MetroFramework.Controls.MetroTextBox>();
        public List<string> _removedBankID_List = new List<string>();

        //REFERENCES
        public IList<qryVendorTaxList> _qryVendorTaxList;
        private IList<RefBank> _RefBankList;
        private IList<RefBankAcctType> _RefBankAcctType;
        private IList<RefVendorType> _RefVendorType;
        private IList<RefAddressType> _RefAddressType;
        private IList<refZipcode> _refZipcode;
        IList<RefATC> _RefATCIlist;
        qryATC _qryATC;
        //RefATC _RefATC;

        //TABLES or VIEWS
        IList<qryVendorLookUp> _qryVendorLookUp;
        private IList<TblVendorAddress> _TblVendorAddress;
        private IList<TblVendorATC> _TblVendorATC;
        private IList<TblVendorBankAccount> _TblVendorBankAccount;
        qryTaxInfo _qryTaxInfo;
        qryBankinfo _qryBankAccount_Grid;
        qryVendorAddressInfo _qryVendorAddressGrid;

        private IList<qryGrid_BankInfo> _qryGrid_BankInfo;
        private IList<qryGrid_TaxInfo> _qryGrid_TaxInfo;


        private frmDeleteBox _frmDeleteBox = new frmDeleteBox();
        private frmMessageBox _MsgBox = new frmMessageBox();
        private frmLoading _Loading;

        private DataGridView _DeleteRow_Dgv;

        private SaveFileDialog _sfd;

        #endregion

        Utility _Utility;

        public pnlVendor(Form owner)
            : base(owner)
        {
            InitializeComponent();
            MaterialSkinColorScheme.MaterialColorScheme();
        }

        private void pnlVendor_Load(object sender, EventArgs e)
        {
            _Utility = new Utility();

            _VendorPresenter = new VendorPresenter(this);

            _VendorPresenter.readATCType();

            _VendorPresenter.readRefBankList();

            AutoCompleteStringCollection BankDataCollection = new AutoCompleteStringCollection();
            AutoCompleteStringCollection ProvinceDataCollection = new AutoCompleteStringCollection();

            _VendorPresenter.readRefBankAcctType();
            cmbBankAccountType.DataSource = _RefBankAcctType.Select(a => a.AcctType).ToList();

            _VendorPresenter.readRefVendorType();
            cmbVendorType.DataSource = _RefVendorType.Select(a => a.VendorType).ToList();

            _VendorPresenter.readRefAddressType();
            //cmbAddressType.DataSource = _RefAddressType.Select(a => a.AddressType).ToList();
            DataGridViewComboBoxColumn COA = (DataGridViewComboBoxColumn)dgv_AddressInfo.Columns["AddressType"];
            COA.DataSource = _RefAddressType;//_dtChartOfAccount;
            COA.DisplayMember = "AddressType";
            COA.ValueMember = "AddressType";

            _VendorPresenter.readZipCode();
            ////this.GetProvince(_refZipcode);
            //txtProvince.DataSource = _refZipcode.Select(a => a.Province.ToUpper()).Distinct().ToList();

            _Utility.Clear(PnlVendorInfo);

            CollectBanks(BankDataCollection);
            txtBankName.AutoCompleteCustomSource = BankDataCollection;

            CollectProvinces(ProvinceDataCollection);
            //txtProvince.AutoCompleteCustomSource = ProvinceDataCollection;



            StartingState();
        }

        #region Main Buttons Function (ADD EDIT DELETE REFRESH LOOKUP)

        private void btn_UpdateAddressInfo_Click(object sender, EventArgs e)
        {
            //DataGridViewRow rowIndex = (DataGridViewRow)dgv_AddressInfo.Rows[_AddressRowIndex];

            //_VendorPresenter.CanUpdateAddress();

            //if (_CanUpdate)
            //{
            //    bool _ChkDefaultValue = GetDefaultValue(ref _DefaultCount, dgv_AddressInfo, chkDefaultAddress, 2, "Address");

            //    rowIndex.Cells["AddressType"].Value = cmbAddressType.Text;
            //        rowIndex.Cells["DefaultAddress"].Value = _ChkDefaultValue;
            //        rowIndex.Cells["AddressNo"].Value = txtAddressNo.Text;
            //        rowIndex.Cells["StreetName"].Value = txtStreet.Text;
            //        rowIndex.Cells["Brgy"].Value = txtBrgy.Text;
            //        rowIndex.Cells["District"].Value = txtDistrict.Text; ;
            //        rowIndex.Cells["City"].Value = txtCity.Text;
            //        rowIndex.Cells["Province"].Value = txtProvince.Text;
            //        rowIndex.Cells["ZipCode"].Value = txtZipCode.Text;

            //    //bool _Default = GetDefaultEntry(ref _DefaultCount, dgv_AddressInfo, chkDefaultAddress, 2, "Address");
            ////    if ()
            ////    {

            ////    }
            ////    else
            ////    {

            ////    }

            ////    if (_Default)
            ////    {
            ////        rowIndex.Cells["AddressType"].Value = cmbAddressType.Text;
            ////        rowIndex.Cells["DefaultAddress"].Value = chkDefaultAddress.Checked;
            ////        rowIndex.Cells["AddressNo"].Value = txtAddressNo.Text;
            ////        rowIndex.Cells["StreetName"].Value = txtStreet.Text;
            ////        rowIndex.Cells["Brgy"].Value = txtBrgy.Text;
            ////        rowIndex.Cells["District"].Value = txtDistrict.Text; ;
            ////        rowIndex.Cells["City"].Value = txtCity.Text;
            ////        rowIndex.Cells["Province"].Value = txtProvince.Text;
            ////        rowIndex.Cells["ZipCode"].Value = txtZipCode.Text;
            ////    }
            ////    else
            ////    {
            ////        bool _ClearDefault = ClearDefault(dgv_AddressInfo, 2, "Address");

            ////        if (!_ClearDefault)
            ////        {
            ////            rowIndex.Cells["AddressType"].Value = cmbAddressType.Text;
            ////            rowIndex.Cells["DefaultAddress"].Value = chkDefaultAddress.Checked;
            ////            rowIndex.Cells["AddressNo"].Value = txtAddressNo.Text;
            ////            rowIndex.Cells["StreetName"].Value = txtStreet.Text;
            ////            rowIndex.Cells["Brgy"].Value = txtBrgy.Text;
            ////            rowIndex.Cells["District"].Value = txtDistrict.Text;
            ////            rowIndex.Cells["City"].Value = txtCity.Text; ;
            ////            rowIndex.Cells["Province"].Value = txtProvince.Text;
            ////            rowIndex.Cells["ZipCode"].Value = txtZipCode.Text;
            ////        }
            ////    }
            //}
            //else
            //{
            //    return;
            //}
        }

        private void btn_UpdateTaxInfo_Click(object sender, EventArgs e)
        {
            //_VendorPresenter.CanUpdateTaxInfo();

            //if (_CanUpdate)
            //{
            //    DataGridViewRow rowIndex = (DataGridViewRow)dgv_TaxInfo.Rows[_TaxRowIndex];

            //    bool _Default = GetDefault(ref _DefaultCount, dgv_TaxInfo, chkDefaulATC, 5);
            //    _VendorPresenter.GetTaxInfo();

            //    if (_Default)
            //    {
            //        rowIndex.Cells["ATCType"].Value = cmbATCType.Text;
            //        rowIndex.Cells["_ATC"].Value = ATC;
            //        rowIndex.Cells["Description"].Value = Desc;
            //        rowIndex.Cells["_Rate"].Value = Rate;
            //        //rowIndex.Cells["DefATC"].Value = chkDefaulATC.Checked;
            //        //rowIndex.Cells["VAT"].Value = chkVAT.Checked;
            //    }
            //    else
            //    {
            //        bool _ClearDefault = ClearDefault(dgv_TaxInfo, 5, "Tax");

            //        if (_ClearDefault != true)
            //        {
            //            rowIndex.Cells["ATCType"].Value = cmbATCType.Text;
            //            rowIndex.Cells["_ATC"].Value = ATC;
            //            rowIndex.Cells["Description"].Value = Desc;
            //            rowIndex.Cells["_Rate"].Value = Rate;
            //            //rowIndex.Cells["DefATC"].Value = chkDefaulATC.Checked;
            //            //rowIndex.Cells["VAT"].Value = chkVAT.Checked;
            //        }
            //    }
            //}
        }

        private void btn_UpdateAccInfo_Click(object sender, EventArgs e)
        {
            DataGridViewRow rowIndex = (DataGridViewRow)dgv_BankInformation.Rows[_BankRowIndex];


            _VendorPresenter.CanUpdateBankInfo();

            if (_CanUpdate)
            {
                bool _DefaultBankAcctValue = GetDefaultValue(ref _DefaultCount, dgv_BankInformation, chkDefaultBank, 4, "Bank");

                rowIndex.Cells["BankCode"].Value = txtBankCode.Text;
                rowIndex.Cells["AccountNo"].Value = txtBankAccountNo.Text;
                rowIndex.Cells["AccountType"].Value = cmbBankAccountType.Text;
                rowIndex.Cells["DefaultBank"].Value = chkDefaultBank.Checked;
                rowIndex.Cells["Active"].Value = _DefaultBankAcctValue;

                //if (_Default)
                //{
                //    rowIndex.Cells["BankCode"].Value = txtBankCode.Text;
                //    rowIndex.Cells["AccountNo"].Value = txtBankAccountNo.Text;
                //    rowIndex.Cells["AccountType"].Value = cmbBankAccountType.Text;
                //    rowIndex.Cells["DefaultBank"].Value = chkDefaultBank.Checked;
                //    rowIndex.Cells["Active"].Value = true;
                //}
                //else
                //{
                //    bool _ClearDefault = ClearDefault(dgv_BankInformation, 4, "Bank");

                //    if (_ClearDefault != true)
                //    {
                //        rowIndex.Cells["BankCode"].Value = txtBankCode.Text;
                //        rowIndex.Cells["AccountNo"].Value = txtBankAccountNo.Text;
                //        rowIndex.Cells["AccountType"].Value = cmbBankAccountType.Text;
                //        rowIndex.Cells["DefaultBank"].Value = chkDefaultBank.Checked;
                //        rowIndex.Cells["Active"].Value = true;
                //    }
                //}
            }
            else
            {
                return;
            }
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            if (!btnbk1.Enabled)
            { return; }
            if (_isEdit == true && btnbk1.Enabled)
            {
                if (_MsgBox.NotifyInterface("Are you sure you want to exit?", "Please be guided that Bank Account, Tax and Address infos will be saved.",
                frmMessageBox.NotifyInterfaceType.Question,
                frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    this.swipe(false);
                }
                else
                {
                    return;
                }
            }
            else
            {
                this.swipe(false);
            }
        }

        private void btn_LookUp_Click(object sender, EventArgs e)
        {
            if (btn_LookUp.Enabled)
            {
                if (objLookUp == null)
                { return; }


                string _SearchCol = string.Empty;

                switch (objLookUp.ToString())
                {
                    case "SearchVendor":
                        {
                            switch (cmbSearchBy.Text.ToUpper().Replace("SEARCH BY: ", ""))
                            {
                                case "VENDOR ID":
                                    _SearchCol = "VendorID";
                                    break;
                                case "PAYEE":
                                    _SearchCol = "FullName";
                                    break;
                                default:

                                    break;
                            }

                            _SearchVendorColumnName = _SearchCol;
                            _Loading = new frmLoading(this);
                            _Loading.Show();
                            objLookUp = "SearchVendor";
                            Cursor.Current = Cursors.WaitCursor;
                            BGWorker.RunWorkerAsync();

                            break;
                        }

                    case "SEARCH VENDOR TAX":
                        {
                            SearchVendorTax_btnSearch_Click(sender, e);

                            break;
                        }
                }
            }
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (btn_Update.Enabled)
            {
                //btn_NewAddress.Enabled = true;
                //btn_NewAccInfo.Enabled = true;
                //_VendorPresenter.CanUpdate();
                //if (_CanUpdate)
                //{
                    IsEditActivated();
                    EnableControls();
                //}
                //dgv_AddressInfo.Enabled = true;
                //dgv_TaxInfo.Enabled = true;
                //dgv_AccountInformation.Enabled = true;
            }
        }

        private void btn_Delete_Click(object sender, EventArgs e)
        {
            if (btn_Delete.Enabled)
            {
                if (_MsgBox.NotifyInterface("DELETE", "Are you sure to DELETE this Vendor?",
                    frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _VendorPresenter.CanDelete();
                    if (_CanDelete)
                    {
                        string VendorID = txtVendorID.Text;
                        _frmDeleteBox = new frmDeleteBox();
                        //if (_frmDeleteBox.ShowConfirmDialog(ref VendorID, frmDeleteBox.InputDialogType.Delete) == DialogResult.Yes)
                        //{
                        _VendorPresenter.DeleteVendor();
                        _MsgBox.NotifyInterface("Success", "Info Deleted!",
                        frmMessageBox.NotifyInterfaceType.Information,
                        frmMessageBox.NotifyInterfaceButton.OK);

                        StartingState();
                        //}
                    }
                }
            }
        }

        private void btn_Clear_Click(object sender, EventArgs e)
        {
            if (btn_Clear.Enabled)
            {
                ActiveDefault();

                _Utility.Clear(PnlVendorInfo);

                txtSearchVendor.Select();
                ////ClearData();
                //txtVendorID.BackColor = SystemColors.ControlLightLight;
                //StartingState();
                //btn_NewAddress.Enabled = true;
                //btn_NewAccInfo.Enabled = true; 
            }

        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            //    if (isVendorActive != true)
            //    {
            if (btn_Save.Enabled)
            {
                //CheckEntry(ref result);

                if (_isNew)
                {
                    Save();
                }
                if (_isEdit)
                {
                    SaveUpdate();
                }
                //}
                //else
                //{
                //    Save();
                //}
            }
        }

        private void btn_Refresh_Click(object sender, EventArgs e)
        {
            if (btn_Refresh.Enabled)
            {
                if (!_isEdit)
                {
                    _Utility.Clear(PnlVendorInfo);
                }
                StartingState();
                ClearData();
                txtSearchVendor.BackColor = SystemColors.ControlLightLight;
                DisableControls();
                _isNew = false;
                _isEdit = false;
            }
        }

        private void btn_New_Click(object sender, EventArgs e)
        {
            if (btn_New.Enabled)
            {
                EnableControls();
                IsNewActivated();
            }
        }


        #endregion

        #region Method Functions

        private void IsNewActivated()
        {
            if (string.IsNullOrEmpty(txtRefNo.Text))
            {
                _Utility.Clear(PnlVendorInfo);
            }

            _isNew = true;
            _isEdit = false;

            btn_New.Enabled = false;
            btn_Update.Enabled = false;
            btn_Delete.Enabled = false;
            btn_Save.Enabled = true;
            btn_Refresh.Enabled = true;
            btn_LookUp.Enabled = false;
            btn_Clear.Enabled = true;
            //btn_Clear.Enabled = true;
            btnbk1.Enabled = false;
            ActiveDefault();
            txtSearchVendor.BackColor = SystemColors.ControlLight;
            txtSearchVendor.ReadOnly = true;
            txtSearchVendor.Enabled = false;
            cmbVendorType.Select();
            txtVendorID.ReadOnly = false;
        }

        private void IsEditActivated()
        {
            _isEdit = true;
            _isNew = false;

            btn_New.Enabled = false;
            btn_Update.Enabled = false;
            btn_Delete.Enabled = false;
            btn_Save.Enabled = true;
            btn_Refresh.Enabled = true;
            btn_LookUp.Enabled = false;
            btn_Clear.Enabled = false;

            //btn_Clear.Enabled = true;
            btnbk1.Enabled = false;

            txtSearchVendor.BackColor = SystemColors.ControlLight;
            txtSearchVendor.ReadOnly = true;
            txtSearchVendor.Enabled = false;
            cmbVendorType.Select();
            txtVendorID.ReadOnly = false;
        }

        private void IsSaved()
        {
            _isEdit = false;
            _isNew = false;

            btn_New.Enabled = true;
            btn_Update.Enabled = false;
            btn_Delete.Enabled = false;
            btn_Save.Enabled = false;
            btn_Refresh.Enabled = false;
            btn_LookUp.Enabled = true;
            btn_Clear.Enabled = false;
            btnbk1.Enabled = true;

        }

        private void IsSavedUpdateState()
        {
            //txtVendorID.Enabled = false;
        }

        private void IsLookUp()
        {
            _isNew = false;
            _isEdit = false;

            btn_New.Enabled = true;
            btn_Update.Enabled = true;
            btn_Delete.Enabled = true;
            btn_Save.Enabled = false;
            btn_Refresh.Enabled = true;
            btn_LookUp.Enabled = true;
            btn_Clear.Enabled = true;
            btnbk1.Enabled = true;

        }

        private void StartingState()
        {
            _isNew = false;
            _isEdit = false;

            btn_New.Enabled = true;
            btn_Update.Enabled = false;
            btn_Delete.Enabled = false;
            btn_Save.Enabled = false;
            btn_Refresh.Enabled = false;
            //btn_Clear.Enabled = false;
            btn_LookUp.Enabled = true;
            btn_Clear.Enabled = false;
            this.txtSearchVendor.Select();
            this.txtSearchVendor.BackColor = SystemColors.ControlLightLight;
            this.txtSearchVendor.ReadOnly = false;
            this.txtSearchVendor.Enabled = true;

            txtVendorID.BackColor = SystemColors.ControlLight;
            txtVendorID.ReadOnly = true;
            btnbk1.Enabled = true;
            ActiveDefault();
        }

        public void ClearAddressFields()
        {
            //cmbAddressType.SelectedText = "";
            //txtAddressNo.Text = "";
            //txtStreet.Text = "";
            //txtBrgy.Text = "";
            //txtDistrict.Text = "";
            //txtProvince.Text = "";
            //txtCity.SelectedText = "";
            //txtZipCode.SelectedText = "";
        }

        public void ClearTaxFields()
        {
            cmbATCType.SelectedText = "";
        }

        public void ClearBankFields()
        {
            txtBankCode.Text = "";
            txtBankAccountNo.Text = "";
            txtBankName.Text = "";
            cmbBankAccountType.Text = "";
            chkDefaultBank.Checked = false;
        }

        public void CheckEntry(ref bool result)
        {
            //if (txtBankAccountNo.Text != "" &&
            //    txtAddressNo.Text != "" &&
            //    txtProvince.Text != "" &&
            //    txtCity.Text != "" &&
            //    txtZipCode.Text != "")
            //{
            //    result = false;

            //    bool _isBankChanged = false;
            //    bool _isTaxChanged = false;
            //    bool _isAddressChanged = false;

            //    foreach (DataGridViewRow dr in dgv_BankInformation.Rows)
            //    {
            //        if (dr.Cells["AccountNo"].Value.ToString() != txtBankAccountNo.Text)
            //        {
            //            _isBankChanged = true;
            //        }
            //    }
            //    //foreach (DataGridViewRow dr in dgv_TaxInfo.Rows)
            //    //{
            //    //    if (cmbATC.Text != "")
            //    //    {
            //    //        if (dr.Cells["_ATC"].Value.ToString() != cmbATC.Text.Substring(0, 6))
            //    //        {
            //    //            _isTaxChanged = true;
            //    //        }
            //    //    }
            //    //}
            //    foreach (DataGridViewRow dr in dgv_AddressInfo.Rows)
            //    {
            //        if (dr.Cells["AddressNo"].Value.ToString() != txtAddressNo.Text
            //            || dr.Cells["StreetName"].Value.ToString() != txtStreet.Text
            //            || dr.Cells["Brgy"].Value.ToString() != txtBrgy.Text
            //            || dr.Cells["District"].Value.ToString() != txtDistrict.Text
            //            || dr.Cells["Province"].Value.ToString() != txtProvince.Text
            //            || dr.Cells["City"].Value.ToString() != txtCity.Text
            //            || dr.Cells["Zipcode"].Value.ToString() != txtZipCode.Text)
            //        {
            //            _isAddressChanged = true;
            //        }
            //    }

            //    if (_isBankChanged != false)
            //    {
            //        if (_MsgBox.NotifyInterface("Continue?", "System detects Bank input has not been added.",
            //            frmMessageBox.NotifyInterfaceType.Question,
            //            frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
            //        {
            //            result = true;
            //        }
            //    }
            //    else if (_isAddressChanged != false)
            //    {
            //        if (_MsgBox.NotifyInterface("Continue?", "System detects Address input has not been added.",
            //           frmMessageBox.NotifyInterfaceType.Question,
            //           frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
            //        {
            //            result = true;
            //        }
            //    }
            //    else if (_isTaxChanged != false)
            //    {
            //        if (_MsgBox.NotifyInterface("Continue?", "System detects Tax input has not been added.",
            //           frmMessageBox.NotifyInterfaceType.Question,
            //           frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
            //        {
            //            result = true;
            //        }
            //    }
            //    else
            //    {
            //        result = true;
            //    }
            //}
            //else
            //{
            //    result = true;
            //}
        }

        public void ActiveDefault()
        {
            //chkVAT.Enabled = true;
            chkVendorActive.Checked = true;
            chkDefaultBank.Checked = true;
            //chkDefaultAddress.Checked = true;
            //chkDefaulATC.Checked = true;
        }

        public void EnableControls()
        {
            if (!_isEdit)
            {
                txtRefNo.Enabled = true;
                txtRefNo.BackColor = SystemColors.ControlLightLight;
            }
            else
            {
                //cmbSearchBy.Enabled = true;
                //cmbSearchBy.BackColor = SystemColors.ControlLight;
                //txtSearchVendor.Enabled = true;
                //txtSearchVendor.BackColor = SystemColors.ControlLight;
            }

            cmbVendorType.Enabled = true;
            cmbVendorType.BackColor = SystemColors.ControlLightLight;
            //txtLastName.Enabled = true;
            //txtLastName.BackColor = SystemColors.ControlLightLight;
            //txtFirstName.Enabled = true;
            //txtFirstName.BackColor = SystemColors.ControlLightLight;
            //txtMiddleName.Enabled = true;
            //txtMiddleName.BackColor = SystemColors.ControlLightLight;
            txtTIN.Enabled = true;
            txtTIN.BackColor = SystemColors.ControlLightLight;
            txtCompany.Enabled = true;
            txtCompany.BackColor = SystemColors.ControlLightLight;
            txtVendorID.Enabled = true;
            txtVendorID.BackColor = SystemColors.ControlLightLight;
            btn_Save.Visible = true;

            txtBankName.Enabled = true;
            txtBankName.BackColor = SystemColors.ControlLightLight;
            txtBankAccountNo.Enabled = true;
            txtBankAccountNo.BackColor = SystemColors.ControlLightLight;
            cmbBankAccountType.Enabled = true;
            cmbBankAccountType.BackColor = SystemColors.ControlLightLight;
            dgv_BankInformation.Enabled = true;
            btn_NewAccInfo.Enabled = true;

            cmbATCType.Enabled = true;
            cmbATCType.BackColor = SystemColors.ControlLightLight;


            //cmbAddressType.Enabled = true;
            //cmbAddressType.BackColor = SystemColors.ControlLightLight;
            //txtAddressNo.Enabled = true;
            //txtAddressNo.BackColor = SystemColors.ControlLightLight;
            //txtStreet.Enabled = true;
            //txtStreet.BackColor = SystemColors.ControlLightLight;
            //txtBrgy.Enabled = true;
            //txtBrgy.BackColor = SystemColors.ControlLightLight;
            //txtDistrict.Enabled = true;
            //txtDistrict.BackColor = SystemColors.ControlLightLight;
            //txtProvince.Enabled = true;
            //txtProvince.BackColor = SystemColors.ControlLightLight;
            //txtCity.Enabled = true;
            //txtCity.BackColor = SystemColors.ControlLightLight;
            //txtZipCode.Enabled = true;
            //txtZipCode.BackColor = SystemColors.ControlLightLight;
            dgv_AddressInfo.Enabled = true;
            dgv_TaxInfo.Enabled = true;
            btn_NewAddress.Enabled = true;
        }

        public void DisableControls()
        {
            //_Utility.Clear(PnlVendorInfo);
            txtRefNo.Enabled = false;
            txtRefNo.BackColor = SystemColors.ControlLight;
            cmbVendorType.Enabled = false;
            cmbVendorType.BackColor = SystemColors.ControlLight;
            txtVendorID.Enabled = false;
            txtVendorID.BackColor = SystemColors.ControlLight;
            txtLastName.Enabled = false;
            txtLastName.BackColor = SystemColors.ControlLight;
            txtFirstName.Enabled = false;
            txtFirstName.BackColor = SystemColors.ControlLight;
            txtMiddleName.Enabled = false;
            txtMiddleName.BackColor = SystemColors.ControlLight;
            txtTIN.Enabled = false;
            txtTIN.BackColor = SystemColors.ControlLight;
            txtCompany.Enabled = false;
            txtCompany.BackColor = SystemColors.ControlLight;
            btn_Save.Visible = false;

            txtBankName.Enabled = false;
            txtBankName.BackColor = SystemColors.ControlLight;
            txtBankAccountNo.Enabled = false;
            txtBankAccountNo.BackColor = SystemColors.ControlLight;
            cmbBankAccountType.Enabled = false;
            cmbBankAccountType.BackColor = SystemColors.ControlLight;
            dgv_BankInformation.Enabled = false;
            btn_NewAccInfo.Enabled = false;

            cmbATCType.Enabled = false;
            cmbATCType.BackColor = SystemColors.ControlLight;
            dgv_TaxInfo.Enabled = false;

            //cmbAddressType.Enabled = false;
            //cmbAddressType.BackColor = SystemColors.ControlLight;
            //txtAddressNo.Enabled = false;
            //txtAddressNo.BackColor = SystemColors.ControlLight;
            //txtStreet.Enabled = false;
            //txtStreet.BackColor = SystemColors.ControlLight;
            //txtBrgy.Enabled = false;
            //txtBrgy.BackColor = SystemColors.ControlLight;
            //txtDistrict.Enabled = false;
            //txtDistrict.BackColor = SystemColors.ControlLight;
            //txtProvince.Enabled = false;
            //txtProvince.BackColor = SystemColors.ControlLight;
            //txtCity.Enabled = false;
            //txtCity.BackColor = SystemColors.ControlLight;
            //txtZipCode.Enabled = false;
            //txtZipCode.BackColor = SystemColors.ControlLight;
            dgv_AddressInfo.Enabled = false;
            dgv_TaxInfo.Enabled = false;
            btn_NewAddress.Enabled = false;
        }

        public void CollectBanks(AutoCompleteStringCollection col)
        {
            foreach (RefBank item in _RefBankList)
            {
                col.Add(item.BankName);
            }
        }

        public void CollectProvinces(AutoCompleteStringCollection col)
        {
            foreach (refZipcode item in _refZipcode)
            {
                col.Add(item.Province);
            }
        }

        public void CollectCities(AutoCompleteStringCollection col)
        {
            //foreach (refZipcode item in _refZipcode)
            //{
            //    if (item.Province.Contains(txtProvince.Text.ToUpper()))
            //    {
            //        col.Add(item.City);
            //    }
            //}
        }

        public void CollectDistricts(AutoCompleteStringCollection col)
        {
            //foreach (refZipcode item in _refZipcode)
            //{
            //    if (item.City.Contains(txtCity.Text.ToUpper()))
            //    {
            //        col.Add(item.District);
            //    }
            //}
        }

        public void CollectZipCodes(AutoCompleteStringCollection col)
        {
            //foreach (refZipcode item in _refZipcode)
            //{
            //    if (item.City.Contains(txtCity.Text.ToUpper()))
            //    {
            //        col.Add(item.ZipCode);
            //    }
            //}
        }

        public void Insert_BankInfo()
        {
            string[] _AccountInfo;

            bool _DefaultBankAcctInfo = GetDefaultValue(ref _DefaultCount, dgv_BankInformation, chkDefaultBank, 4, "Bank");

            _Utility.AddToGrid(_AccountInfo = new string[] { "Bank_ID", txtBankCode.Text, 
                                                                  cmbBankAccountType.Text, 
                                                                  txtBankAccountNo.Text, 
                                                                   Convert.ToString(_DefaultBankAcctInfo), 
                                                                  "X",Convert.ToString(true)}, dgv_BankInformation);
            //if (_Default == true)
            //{
            //    string[] _AccountInfo;

            //    _Utility.AddToGrid(_AccountInfo = new string[] { "Bank_ID", txtBankCode.Text, 
            //                                                      cmbBankAccountType.Text, 
            //                                                      txtBankAccountNo.Text, 
            //                                                       Convert.ToString(chkDefaultBank.Checked), 
            //                                                      "X",Convert.ToString(true)}, dgv_BankInformation);
            //}
            //else
            //{
            //    bool _ClearDefault = ClearDefault(dgv_BankInformation, 4,"Bank");

            //    if (_ClearDefault != true)
            //    {
            //        string[] _AccountInfo;
            //        _Utility.AddToGrid(_AccountInfo = new string[] { "Bank_ID", 
            //                                                         txtBankCode.Text, 
            //                                                         cmbBankAccountType.Text, 
            //                                                         txtBankAccountNo.Text, 
            //                                                         Convert.ToString(chkDefaultBank.Checked), 
            //                                                         "X",Convert.ToString(true)}, dgv_BankInformation);
            //    }
            //}
        }

        public void ClearData()
        {
            if (_qryVendorLookUp != null && _TblVendorAddress != null
                && _TblVendorATC != null && _TblVendorBankAccount != null
                && _qryTaxInfo != null && _qryBankAccount_Grid != null && _qryVendorAddressGrid != null)
            {
                _qryVendorLookUp.Clear();
                _TblVendorAddress.Clear();
                _TblVendorATC.Clear();
                _TblVendorBankAccount.Clear();
                _qryTaxInfo = null;
                _qryBankAccount_Grid = null;
                _qryVendorAddressGrid = null;
            }
        }

        public void SaveUpdate()
        {
            _VendorPresenter.CanUpdate();
            if (_CanUpdate)
            {
                if (_MsgBox.NotifyInterface("Update", "Are you sure to update this Info?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _VendorPresenter.UpdateVendor();

                    IsSavedUpdateState();
                    _MsgBox.NotifyInterface("Success", "Info Updated!",
                    frmMessageBox.NotifyInterfaceType.Information,
                    frmMessageBox.NotifyInterfaceButton.OK);
                }
            }
        }

        public void Save()
        {
            _VendorPresenter.CanCreate();
            if (_CanCreate)
            {
                if (_MsgBox.NotifyInterface("Save", "Are you sure to Insert this Info?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    _VendorPresenter.CreateVendor();
                    if (_CanCreate != false)
                    {
                        _VendorPresenter.CreateVendorAddress();
                        if (_CanCreate != false)
                        {
                            _VendorPresenter.CreateVendorATC();

                            if (_CanCreate != false)
                            {
                                _VendorPresenter.CreateVendorBankInfo();

                                if (_CanCreate != false)
                                {
                                    _MsgBox.NotifyInterface("Success", "Info Saved!",
                                    frmMessageBox.NotifyInterfaceType.Information,
                                    frmMessageBox.NotifyInterfaceButton.OK);
                                    DisableControls();
                                    _Utility.Clear(PnlVendorInfo);
                                    IsSaved();
                                    StartingState();
                                    txtSearchVendor.Select();
                                }
                                else
                                {
                                    _VendorPresenter.DeleteVendorByVendorID();
                                    _VendorPresenter.DeleteVendorAddressByVendorID();
                                    _VendorPresenter.DeleteVendorATCByVendorID();
                                    //_VendorPresenter.DeleteVendorBankInfoByVendorID();
                                }
                            }
                            else
                            {
                                _VendorPresenter.DeleteVendorByVendorID();
                                _VendorPresenter.DeleteVendorAddressByVendorID();
                                //_VendorPresenter.DeleteVendorATCByVendorID();
                            }
                        }
                        else
                        {
                            _VendorPresenter.DeleteVendorByVendorID();
                            //_VendorPresenter.DeleteVendorAddressByVendorID();
                        }
                    }
                    else
                    {
                        //_VendorPresenter.DeleteVendorByVendorID();
                    }
                }
                else
                {
                    return;
                }
            }
            else
            {
                return;
            }


        }

        //public bool ClearDefault(DataGridView dgv, int dgv_col, string field)
        //{
        //    if (_MsgBox.NotifyInterface("Are you sure you want to make this as Default?", "Default " + field,
        //        frmMessageBox.NotifyInterfaceType.Question,
        //        frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
        //    {
        //        //ty.AddToGrid(_TaxInfoList = new string[] { txtVendorID.Text, cmbATCType.Text, ATC, Desc, Rate, Convert.ToString(isDefaultATC), Convert.ToString(isSubjAsVAT).ToString(), "X" }, dgv_TaxInfo);
        //        foreach (DataGridViewRow row in dgv.Rows)
        //        {
        //            if (Convert.ToBoolean(row.Cells[dgv_col].Value) == true)
        //            {
        //                row.Cells[dgv_col].Value = false;
        //            }
        //        }
        //        return false;
        //    }
        //    else
        //    {
        //        return true;
        //    }
        //}

        public bool GetDefaultValue(ref int Default, DataGridView dgv, MetroFramework.Controls.MetroCheckBox isDefault, int dgv_col, string field)
        {
            Default = 0;

            foreach (DataGridViewRow row in dgv.Rows)
            {
                if (Convert.ToBoolean(row.Cells[dgv_col].Value) == true)
                {
                    Default++;
                }
            }

            if (isDefault.Checked == true)
            {
                if (Default > 0)
                {
                    if (_MsgBox.NotifyInterface("Are you sure you want to make this as Default?", "Default " + field,
                       frmMessageBox.NotifyInterfaceType.Question,
                       frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                    {
                        //ty.AddToGrid(_TaxInfoList = new string[] { txtVendorID.Text, cmbATCType.Text, ATC, Desc, Rate, Convert.ToString(isDefaultATC), Convert.ToString(isSubjAsVAT).ToString(), "X" }, dgv_TaxInfo);
                        foreach (DataGridViewRow row in dgv.Rows)
                        {
                            if (Convert.ToBoolean(row.Cells[dgv_col].Value) == true)
                            {
                                row.Cells[dgv_col].Value = false;
                            }
                        }
                        return true; // Default will insert to True
                    }
                    else
                    {
                        return false;  // Default will insert to False
                    }
                }
                else
                {
                    return true; // Default will insert to True
                }
            }
            else
            {
                return false; // Default will insert to False
            }
        }


        private void GetCorrectBankName(IList<RefBank> RefBankList)
        {
            foreach (RefBank _ref in RefBankList)
            {
                ListViewItem item = new ListViewItem(_ref.BankName);
                this.txtBankName.Text = item.Text;
            }
        }

        //private void GetCityList(IList<refZipcode> refZipcode)
        //{
        //    foreach (refZipcode _ref in refZipcode)
        //    {
        //        ListViewItem item = new ListViewItem(_ref.City);
        //        cmbCity.Items.Add(item.Text);
        //    }
        //}
        private void GetCorrectBankCode(IList<RefBank> RefBankList)
        {
            foreach (RefBank _ref in RefBankList)
            {
                ListViewItem item = new ListViewItem(_ref.BankCode);
                txtBankCode.Text = item.Text;
            }
        }

        private void GetCity(IList<refZipcode> refZipcode)
        {
            //List<string> Cities = new List<string>();
            //List<string> DistinctCities = new List<string>();
            //foreach (refZipcode _ref in refZipcode)
            //{
            //    ListViewItem City = new ListViewItem(_ref.City);
            //    Cities.Add(City.Text);
            //}
            //DistinctCities = Cities.Distinct().ToList();

            //foreach (string item in DistinctCities)
            //{
            //    txtCity.Items.Add(item);
            //}
        }

        private void GetZipCode()
        {
            //List<string> ZipCodes = new List<string>();
            //List<string> DistinctZipCodes = new List<string>();

            //foreach (refZipcode _ref in refZipcode)
            //{
            //    if (txtCity.Text == _ref.City &&  txtDistrict.Text == _ref.District)
            //    {
            //        txtZipCode.Text = _ref.ZipCode;
            //    }
            //}

            //DistinctZipCodes = ZipCodes.Distinct().ToList();

            //foreach (string item in DistinctZipCodes)
            //{
            //    txtZipCode.Items.Add(item);
            //}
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

            //isSuccess = e.Success;
        }

        #endregion

        #region DataGridAction

        private void dgv_AddressInfo_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            if (dgv_AddressInfo.Rows.Count <= 0)
            {
                btn_UpdateAddressInfo.Visible = false;
            }
        }

        private void dgv_TaxInfo_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            if (dgv_TaxInfo.Rows.Count <= 0)
            {
                //btn_UpdateTaxInfo.Visible = false;
            }
        }

        private void dgv_BankInformation_RowStateChanged(object sender, DataGridViewRowStateChangedEventArgs e)
        {
            if (dgv_AddressInfo.Rows.Count <= 0)
            {
                btn_UpdateAccInfo.Visible = false;
            }
        }

        private void dgv_BankInformation_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            if (dgv_BankInformation.SelectedRows.Count > 0) // make sure user select at least 1 row 
            {
                DataGridViewRow rw = (DataGridViewRow)dgv_BankInformation.Rows[e.RowIndex];

                _CellSelected = true;
                btn_UpdateAccInfo.Visible = true;
                _BankRowIndex = e.RowIndex;
                //cmbATCType.Text = dgv_TaxInfo.SelectedRows[0].Cells[1].Value + string.Empty;
                txtBankCode.Text = dgv_BankInformation.SelectedRows[0].Cells[1].Value + string.Empty;
                txtBankAccountNo.Text = dgv_BankInformation.SelectedRows[0].Cells[3].Value + string.Empty;
                cmbBankAccountType.Text = dgv_BankInformation.SelectedRows[0].Cells[2].Value + string.Empty;
                chkDefaultBank.Checked = Convert.ToBoolean(dgv_BankInformation.SelectedRows[0].Cells[4].Value);
                _SelectedAccountNo = rw.Cells["AccountNo"].Value.ToString();
            }

            if (e.ColumnIndex == dgv_BankInformation.Columns[5].Index)
            {
                DataGridViewRow rw = (DataGridViewRow)dgv_BankInformation.Rows[e.RowIndex];

                _SelectedAccountNo = rw.Cells["AccountNo"].Value.ToString();

                _VendorPresenter.CanRemoveBank();

                if (_CanDelete)
                {
                    if (MetroMessageBox.Show(this, "Are you sure you want to Deactivate " + rw.Cells[1].Value.ToString() + " ?", "Deactivate Account No: " + rw.Cells[3].Value.ToString(),
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
                    {
                        string Delete = rw.Cells["AccountNo"].Value.ToString();
                        _frmDeleteBox = new frmDeleteBox();
                        //if (_frmDeleteBox.ShowConfirmDialog(ref Delete, frmDeleteBox.InputDialogType.Delete) == DialogResult.Yes)
                        //{
                        //if (_isEdit != false && rw.Cells["VendorBankID"].Value.ToString() != "Bank_ID")
                        //{
                        //    rw.Visible = false;
                        //    rw.Cells["Active"].Value = 0;
                        //}
                        //else
                        //{
                        dgv_BankInformation.Rows.RemoveAt(e.RowIndex);
                        //}
                        MetroMessageBox.Show(this, "Deleted", "Info Deleted",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        //}
                        _SelectedAccountNo = "";
                    }
                }
                dgv_BankInformation.CurrentCell = null;
                ClearBankFields();
            }
        }

        private void dgv_AddressInfo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;



            //if (dgv_AddressInfo.SelectedRows.Count > 0) // make sure user select at least 1 row 
            //{
            //    DataGridViewRow rw = (DataGridViewRow)dgv_AddressInfo.Rows[e.RowIndex];
            //    cmbAddressType.Text = dgv_AddressInfo.SelectedRows[0].Cells[1].Value + string.Empty;
            //    chkDefaultAddress.Checked = Convert.ToBoolean(dgv_AddressInfo.SelectedRows[0].Cells[2].Value);
            //    txtAddressNo.Text = dgv_AddressInfo.SelectedRows[0].Cells[3].Value + string.Empty;
            //    txtStreet.Text = dgv_AddressInfo.SelectedRows[0].Cells[4].Value + string.Empty;
            //    txtBrgy.Text = dgv_AddressInfo.SelectedRows[0].Cells[5].Value + string.Empty;
            //    txtDistrict.Text = dgv_AddressInfo.SelectedRows[0].Cells[6].Value + string.Empty;
            //    txtProvince.Text = dgv_AddressInfo.SelectedRows[0].Cells[8].Value + string.Empty;
            //    txtCity.Text = dgv_AddressInfo.SelectedRows[0].Cells[7].Value + string.Empty;
            //    txtZipCode.Text = dgv_AddressInfo.SelectedRows[0].Cells[9].Value + string.Empty;
            //    _AddressRowIndex = e.RowIndex;
            //    _SelectedAddressID = rw.Cells["AddressID"].Value.ToString();
            //    btn_UpdateAddressInfo.Visible = true;
            //}

            //if (e.ColumnIndex == dgv_AddressInfo.Columns[10].Index)
            //{
            //    DataGridViewRow rw = (DataGridViewRow)dgv_AddressInfo.Rows[e.RowIndex];
            //    _SelectedAddressID = rw.Cells["AddressID"].Value.ToString();

            //     _VendorPresenter.CanRemoveAddress();


            //     if (_CanDelete)
            //     {
            //         //Gets The row
            //         if (MetroMessageBox.Show(this, "Are you sure you want to Deactivate " + rw.Cells[3].Value +
            //                                        " ," + rw.Cells[4].Value + " ?", "", 
            //                                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            //         {

            //             string Delete = rw.Cells["Province"].Value.ToString();
            //             _frmDeleteBox = new frmDeleteBox();
            //             //if (_frmDeleteBox.ShowConfirmDialog(ref Delete, frmDeleteBox.InputDialogType.Delete) == DialogResult.Yes)
            //             //{
            //                 if (_isEdit != false && rw.Cells["AddressID"].Value.ToString() != "HardCoded_ID")
            //                 {
            //                     rw.Visible = false;
            //                     rw.Cells["ActiveAddress"].Value = 0;
            //                 }
            //                 else
            //                 {
            //                     dgv_AddressInfo.Rows.RemoveAt(e.RowIndex);
            //                 }
            //                 MetroMessageBox.Show(this, "Deleted", "Info Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //             //}
            //         }
            //         dgv_AddressInfo.CurrentCell = null;
            //         _SelectedAddressID = "";
            //         ClearAddressFields();
            //     }
            //}
        }

        private void dgv_TaxInfo_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            //DataGridViewRow _DgvRow = dgv_TaxInfo.Rows[e.RowIndex];
            //string ColHeader = dgv_TaxInfo.CurrentCell.OwningColumn.Name;
            //Label tax = new Label();
            //if (_DgvRow.Cells["_ATC"].Value == "" || _DgvRow.Cells["DefATC"].Value == null)
            //{
            //    return;
            //}

            //switch (ColHeader.ToUpper())
            //{
            //    case "DEFATC":
            //        {

            //            MetroFramework.Controls.MetroCheckBox Chk_DefaultATC = new MetroFramework.Controls.MetroCheckBox();
            //            Chk_DefaultATC.Checked = Convert.ToBoolean(_DgvRow.Cells["DefATC"].Value);
            //            bool _DefaultATCValue = GetDefaultValue(ref _DefaultCount, dgv_TaxInfo, Chk_DefaultATC, 5, "ATC");
            //            _DgvRow.Cells["DefATC"].Value = Convert.ToBoolean(_DefaultATCValue);
            //        }
            //        break;
            //}

            //if (dgv_TaxInfo.SelectedRows.Count > 0) // make sure user select at least 1 row 
            //{
            //    DataGridViewRow rw = (DataGridViewRow)dgv_TaxInfo.Rows[e.RowIndex];

            //    cmbATCType.Text = dgv_TaxInfo.SelectedRows[0].Cells[1].Value + string.Empty;
            //    string _GridATC = dgv_TaxInfo.SelectedRows[0].Cells[2].Value + string.Empty;

            //    for (int i = 0; i < cmbATC.Items.Count; i++)
            //    {
            //        string abc = cmbATC.Items[i].ToString();

            //        if (abc.Contains(_GridATC))
            //        {
            //            cmbATC.SelectedIndex = i;
            //            break;
            //        }
            //    }

            //    bool _DefATC = Convert.ToBoolean(dgv_TaxInfo.SelectedRows[0].Cells[5].Value + string.Empty);
            //    bool _VAT = Convert.ToBoolean(dgv_TaxInfo.SelectedRows[0].Cells[6].Value + string.Empty);
            //    chkDefaulATC.Checked = _DefATC;
            //    chkVAT.Checked = _VAT;
            //    btn_UpdateTaxInfo.Visible = true;
            //    _TaxRowIndex = e.RowIndex;
            //    _SelectedATC = rw.Cells["_ATC"].Value.ToString();
            //}

            //if (e.ColumnIndex == dgv_TaxInfo.Columns[7].Index)
            //{
            //    DataGridViewRow rw = (DataGridViewRow)dgv_TaxInfo.Rows[e.RowIndex];

            //    _VendorPresenter.CanRemoveTax();

            //    if (_CanDelete)
            //    {
            //        if (e.ColumnIndex == dgv_TaxInfo.Columns[7].Index)
            //        {
            //             //Gets The row
            //            if (MetroMessageBox.Show(this, "Are you sure you want to Deactivate " + rw.Cells[2].Value.ToString() + " ?", "Deactivate " + rw.Cells[3].Value.ToString(), MessageBoxButtons.YesNo, MessageBoxIcon.Question) == System.Windows.Forms.DialogResult.Yes)
            //            {
            //                string Delete = rw.Cells["_ATC"].Value.ToString();
            //                _frmDeleteBox = new frmDeleteBox();
            //                //if (_frmDeleteBox.ShowConfirmDialog(ref Delete, frmDeleteBox.InputDialogType.Delete) == DialogResult.Yes)
            //                //{
            //                    //if (_isEdit == true)
            //                    //{
            //                    //    rw.Visible = false;
            //                    //    rw.Cells["ActiveTax"].Value = 0;
            //                    //}
            //                    //else
            //                    //{
            //                        dgv_TaxInfo.Rows.RemoveAt(e.RowIndex);
            //                    //}
            //                    MetroMessageBox.Show(this, "Deleted", "Info Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
            //                //}
            //            }
            //            dgv_TaxInfo.CurrentCell = null;
            //            _SelectedATC = "";
            //            ClearTaxFields(); 
            //        }
            //    }
            //}
        }

        #endregion

        #region Properties

        public string SelectedATC
        {
            get
            {
                return _SelectedATC;
            }

        }

        public string SelectedAddressID
        {
            get
            {
                return _SelectedAddressID;
            }
        }

        public string SelectedBankAccountNo
        {
            get { return _SelectedAccountNo; }
        }

        public string ATCDesc
        {
            get
            {
                return ATC;
            }
            set
            {
                ATC = value;
            }
        }

        public RefATC RefATC
        {
            set
            {
                ATC = value.ATC;
                Desc = value.ATCDesc;
                Rate = Convert.ToString(value.TaxRate);
            }
        }

        public IList<RefATCType> RefATCType_IList
        {
            set
            {
                cmbATCType.DataSource = _Utility.ToDataTable<RefATCType>(value);
                cmbATCType.ValueMember = "Value";
                cmbATCType.DisplayMember = "ATCType";
            }
        }

        public IList<RefATC> RefATC_IList
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                _RefATCIlist = value;
            }
        }

        public IList<RefBank> RefBankList
        {
            get
            {
                return _RefBankList;
            }
            set
            {
                _RefBankList = value;
            }
        }

        public IList<RefBankAcctType> RefBankAcctTypeList
        {
            get
            {
                return _RefBankAcctType;
            }
            set
            {
                _RefBankAcctType = value;
            }
        }

        public IList<RefVendorType> RefVendorTypeList
        {
            get
            {
                return _RefVendorType;
            }
            set
            {
                _RefVendorType = value;
            }
        }

        public IList<RefAddressType> RefAddressTypeList
        {
            get
            {
                return _RefAddressType;
            }
            set
            {
                _RefAddressType = value;
            }
        }

        public IList<qryVendorLookUp> qryVendorLookUp
        {
            get
            {
                return _qryVendorLookUp;
            }
            set
            {
                _qryVendorLookUp = value;

            }
        }

        //public IList<qryVendorAddress> qryVendorAddress
        //{
        //    set
        //    {
        //        _Utility.Clear(dgv_AddressInfo);
        //        dgv_AddressInfo.DataSource = _Utility.ToDataTable<qryVendorAddress>(value);
        //        _Utility.setDataGridColumnHidden(ref dgv_AddressInfo, Hide = new string[] { "AddressID" });

        //    }
        //}

        //public IList<qryVendorATC> qryVendorATC
        //{
        //    set
        //    {
        //        _Utility.Clear(dgv_TaxInfo);
        //        dgv_TaxInfo.DataSource = _Utility.ToDataTable<qryVendorATC>(value);
        //    }
        //}

        //public IList<qryVendorBankAccount> qryVendorBankAccount
        //{
        //    set 
        //    {
        //        _Utility.Clear(dgv_AccountInformation);
        //        dgv_AccountInformation.DataSource = _Utility.ToDataTable<qryVendorBankAccount>(value);
        //        _Utility.setDataGridColumnHidden(ref dgv_AccountInformation, Hide = new string[] { "VendorBankID" });
        //    }
        //}

        public qryVendor qrySearchVendor
        {
            get
            {
                return new qryVendor
                {
                    Vendor = txtSearchVendor.Text,
                    Column = _SearchVendorColumnName
                };
            }
        }

        public qryBankinfo qryBankAccount
        {
            get
            {
                this._qryBankAccount_Grid = new qryBankinfo()
                {
                    BankCode = txtBankCode.Text,
                    BankAccountNo = txtBankAccountNo.Text,
                    AccountType = cmbBankAccountType.Text,
                    BankName = txtBankName.Text

                };
                return this._qryBankAccount_Grid;
            }
        }

        public qryATC qryATC
        {
            get
            {
                //string _AtcType = _Utility.GetComboSelectedValue(cmbATCType);
                //string ATC = cmbATC.Text;

                this._qryATC = new qryATC()
                {
                    //ATC = _Utility.GetComboSelectedValue(cmbATCType)
                    //_ATCValue = cmbATC.Text

                };
                return this._qryATC;
            }
        }

        public qryTaxInfo qryTaxInfo
        {
            get
            {
                this._qryTaxInfo = new qryTaxInfo()
                {
                    //ATCInfo = cmbATC.Text
                };
                return this._qryTaxInfo;
            }
        }

        public IList<refZipcode> refZipcode
        {
            get
            {
                return _refZipcode;
            }
            set
            {
                _refZipcode = value;
            }
        }

        public bool CanCreateVendor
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

        public TblVendor TblVendor
        {
            get
            {
                return new TblVendor()
                {
                    VendorID = txtVendorID.Text,
                    VendorType = cmbVendorType.Text,
                    CompanyName = txtCompany.Text,
                    LastName = txtLastName.Text,
                    FirstName = txtFirstName.Text,
                    MiddleName = txtMiddleName.Text,
                    DisplayName = GetDisplayName(),
                    RefNo = txtRefNo.Text,
                    TIN = txtTIN.Text,
                    Active = chkVendorActive.Checked,
                    AuditUser = GlobalVar.TblEmployee.EmpCode.ToString(),
                    AuditDate = DateTime.Now,
                    UploadStat = _VendorUploadStat,
                    EditUser = GlobalVar.TblEmployee.EmpCode.ToString(),
                    EditDate = DateTime.Now,
                };
            }
            set
            {
                txtRefNo.Text = value.RefNo;
                cmbVendorType.Text = value.VendorType;
                txtLastName.Text = value.LastName;
                txtFirstName.Text = value.FirstName;
                txtMiddleName.Text = value.MiddleName;
                txtTIN.Text = value.TIN;
                txtCompany.Text = value.CompanyName;
                chkVendorActive.Checked = Convert.ToBoolean(value.Active);
                _VendorUploadStat = value.UploadStat;
            }
        }

        public IList<TblVendorAddress> tblVendorAddress
        {
            get
            {
                _TblVendorAddress = new List<TblVendorAddress>();
                foreach (DataGridViewRow dr in dgv_AddressInfo.Rows)
                {
                    if (dr.Cells["AddressType"].Value == null)
                    {
                        continue;
                    }
                    _TblVendorAddress.Add
                    (
                        new TblVendorAddress()
                        {
                            VendorID = txtVendorID.Text,
                            AddressID = dr.Cells["AddressID"].Value != null ? dr.Cells["AddressID"].Value.ToString() : "",
                            AddressType = dr.Cells["AddressType"].Value != null ? dr.Cells["AddressType"].Value.ToString() : "",
                            IsDefaultAddress = dr.Cells["DefaultAddress"].Value != null ? Convert.ToBoolean(dr.Cells["DefaultAddress"].Value) : false,
                            AddressNo = dr.Cells["AddressNo"].Value != null ? dr.Cells["AddressNo"].Value.ToString() : "",
                            Street = dr.Cells["StreetName"].Value != null ? dr.Cells["StreetName"].Value.ToString() : "",
                            Barangay = dr.Cells["Brgy"].Value != null ? dr.Cells["Brgy"].Value.ToString() : "",
                            District = dr.Cells["District"].Value != null ? dr.Cells["District"].Value.ToString() : "",
                            City = dr.Cells["City"].Value != null ? dr.Cells["City"].Value.ToString() : "",
                            Province = dr.Cells["Province"].Value != null ? dr.Cells["Province"].Value.ToString() : "",
                            ZIPCode = dr.Cells["Zipcode"].Value != null ? dr.Cells["Zipcode"].Value.ToString() : "",
                            AuditUser = GlobalVar.TblEmployee.EmpCode,
                            AuditDate = DateTime.Now,
                            UploadStat = false,
                            EditUser = GlobalVar.TblEmployee.EmpCode,
                            EditDate = DateTime.Now,
                            Active = true
                        }
                    );
                }
                return _TblVendorAddress;
            }

            set
            {
                _TblVendorAddress = value;
                foreach (TblVendorAddress Items in _TblVendorAddress)
                {
                    dgv_AddressInfo.Rows.Add(Items.AddressID,
                                             Items.AddressType,
                                             Items.IsDefaultAddress,
                                             Items.AddressNo,
                                             Items.Street,
                                             Items.Barangay,
                                             Items.District,
                                             Items.City,
                                             Items.Province,
                                             Items.ZIPCode
                                             );
                }
            }

        }

        public string VendorAddressID
        {
            get
            {
                throw new NotImplementedException();
            }
            set
            {
                adid = value;

                _TmpVar = value;
            }
        }

        public string TmpVar
        {
            get
            {
                return _TmpVar;

            }
        }

        public IList<TblVendorATC> TblVendorATC
        {
            get
            {
                _TblVendorATC = new List<TblVendorATC>();

                if (dgv_TaxInfo.Rows.Count <= 0)
                {
                    _TblVendorATC.Add
                        (
                            new TblVendorATC()
                            {
                                VendorID = txtVendorID.Text,
                                ATCType = "NA",
                                ATC = "NA",
                                IsDefaultATC = true,
                                IsSubjToVAT = false,
                                //IsSubjToVAT = chkVAT.Checked,
                                AuditUser = GlobalVar.TblEmployee.EmpCode,
                                AuditDate = DateTime.Now,
                                UploadStat = false,
                                EditUser = GlobalVar.TblEmployee.EmpCode,
                                EditDate = DateTime.Now,
                                Active = true
                            }
                        );
                }
                else
                {

                    foreach (DataGridViewRow dr in dgv_TaxInfo.Rows)
                    {
                        if (dr.Cells["_ATC"].Value == null || string.IsNullOrEmpty(dr.Cells["_ATC"].Value.ToString()))
                        {
                            continue;
                        }
                        _TblVendorATC.Add
                            (
                                new TblVendorATC()
                                {
                                    VendorID = txtVendorID.Text,
                                    ATCType = dr.Cells["ATCType"].Value.ToString(),
                                    ATC = dr.Cells["_ATC"].Value.ToString(),
                                    IsDefaultATC = Convert.ToBoolean(dr.Cells["DefATC"].Value),
                                    IsSubjToVAT = Convert.ToBoolean(dr.Cells["VAT"].Value),
                                    AuditUser = GlobalVar.TblEmployee.EmpCode,
                                    AuditDate = DateTime.Now,
                                    UploadStat = false,
                                    EditUser = GlobalVar.TblEmployee.EmpCode,
                                    EditDate = DateTime.Now,
                                    Active = true
                                }
                            );
                    }
                }
                return _TblVendorATC;
            }
            set
            {
                _TblVendorATC = value;

                foreach (TblVendorATC Items in _TblVendorATC)
                {
                    if (Items.ATC == "NA")
                    {
                        cmbATCType.Text = "NOT APPLICABLE";
                        //chkDefaulATC.Checked = Items.IsDefaultATC;
                        //chkVAT.Checked = Items.IsSubjToVAT;
                        break;
                    }
                    ATC = Items.ATC;
                    _VendorPresenter.ReadATC();
                    dgv_TaxInfo.Rows.Add(Items.VendorID,
                                         Items.ATCType,
                                         Items.ATC,
                                         Desc,
                                         Rate,
                                         Items.IsDefaultATC,
                                         Items.IsSubjToVAT);
                }

                if (_TblVendorATC.Count <= 0)
                {
                    cmbATCType.Text = "NOT APPLICABLE";
                }


            }
        }

        public IList<TblVendorBankAccount> TblVendorBankAccount
        {
            get
            {
                _TblVendorBankAccount = new List<TblVendorBankAccount>();

                _TblVendorBankAccount = (from DataGridViewRow dr in dgv_BankInformation.Rows
                                         where dr.Visible
                                         select new TblVendorBankAccount()
                                         {
                                             VendorBankID = dr.Cells["VendorBankID"].Value.ToString(),
                                             VendorID = txtVendorID.Text,
                                             BankCode = dr.Cells["BankCode"].Value.ToString(),
                                             AccountType = dr.Cells["AccountType"].Value.ToString(),
                                             AccountNo = dr.Cells["AccountNo"].Value.ToString(),
                                             IsDefaultBank = Convert.ToBoolean(dr.Cells["DefaultBank"].Value.ToString()),
                                             AuditUser = GlobalVar.TblEmployee.EmpCode,
                                             AuditDate = DateTime.Now,
                                             UploadStat = false,
                                             EditUser = GlobalVar.TblEmployee.EmpCode,
                                             EditDate = DateTime.Now,
                                             Active = true
                                         }).ToList();

                //foreach (DataGridViewRow dr in dgv_BankInformation.Rows)
                //{
                //    _TblVendorBankAccount.Add
                //        (
                //            new TblVendorBankAccount()
                //            {
                //                VendorBankID = dr.Cells["VendorBankID"].Value.ToString(),
                //                VendorID = txtVendorID.Text,
                //                BankCode = dr.Cells["BankCode"].Value.ToString(),
                //                AccountType = dr.Cells["AccountType"].Value.ToString(),
                //                AccountNo = dr.Cells["AccountNo"].Value.ToString(),
                //                IsDefaultBank = Convert.ToBoolean(dr.Cells["DefaultBank"].Value.ToString()),
                //                AuditUser = GlobalVar.TblEmployee.EmpCode,
                //                AuditDate = DateTime.Now,
                //                UploadStat = false,
                //                EditUser = GlobalVar.TblEmployee.EmpCode,
                //                EditDate = DateTime.Now,
                //                Active = true
                //            }
                //        );
                //}
                return _TblVendorBankAccount;
            }

            set
            {
                _TblVendorBankAccount = value;

                foreach (TblVendorBankAccount Items in _TblVendorBankAccount)
                {
                    dgv_BankInformation.Rows.Add(Items.VendorBankID,
                                         Items.BankCode,
                                         Items.AccountType,
                                         Items.AccountNo,
                                         Items.IsDefaultBank,
                                         "X",
                                         Items.Active);
                }
            }
        }

        //public bool CheckCreatedVendor
        //{
        //    get
        //    {
        //        return _CheckCreatedVendor;
        //    }
        //    set
        //    {
        //        _CheckCreatedVendor = value;
        //    }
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

        public qryVendorAddressInfo qryVendorAddressInfo
        {
            get
            {
                //string[] AddressValues = txtStreetName.Text.Split('/');
                //string[] BrgyDistrict = txtBrgyDistrict.Text.Split('/');

                //string AddressNo = AddressValues[0].Trim();
                //string Street = AddressValues[1].Trim();
                //string Brgy = BrgyDistrict[0].Trim();
                //string District = BrgyDistrict[1].Trim();

                this._qryVendorAddressGrid = new qryVendorAddressInfo()
                {
                    //AddressType = cmbAddressType.Text,
                    //AddressNo = txtAddressNo.Text,
                    //Street = txtStreet.Text,
                    //Barangay = txtBrgy.Text,
                    //District = txtDistrict.Text,
                    //City = txtCity.Text,
                    //Province = txtProvince.Text,
                    //ZIPCode = txtZipCode.Text
                };

                return this._qryVendorAddressGrid;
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

        public bool IsEdit
        {
            get
            {
                return _isEdit;
            }
            set
            {
                _isEdit = value;
            }
        }

        #endregion

        #region AddToGrid Buttons

        private void btn_NewAddress_Click(object sender, EventArgs e)
        {
            //_VendorPresenter.CanInsertAddress();

            //if (_CanInsertToGrid)
            //{
            //    //_VendorPresenter.GenerateAddressID();

            //    bool _DefaultAddressValue = GetDefaultValue(ref _DefaultCount, dgv_AddressInfo, chkDefaultAddress, 2, "Address");

            //    //if (_Default == true)
            //    //{
            //    string[] _AddressInfoList;
            //    _Utility.AddToGrid(_AddressInfoList = new string[] {"HardCoded_ID", 
            //                                                             cmbAddressType.Text, 
            //                                                             Convert.ToString(_DefaultAddressValue), 
            //                                                             txtAddressNo.Text, 
            //                                                             txtStreet.Text, 
            //                                                             txtBrgy.Text, 
            //                                                             txtDistrict.Text, 
            //                                                             txtCity.Text, 
            //                                                             txtProvince.Text, 
            //                                                             txtZipCode.Text,
            //                                                             "X",
            //                                                             Convert.ToString(true)}, dgv_AddressInfo);
            //}
            //    //}
            ////    else
            ////    {
            ////        bool _ClearDefault = ClearDefault(dgv_AddressInfo, 2,"Address");

            ////        if (_ClearDefault == true)
            ////        {

            ////        }
            ////        else
            ////        {
            ////            string[] _AddressInfoList;
            ////            _Utility.AddToGrid(_AddressInfoList = new string[] { "HardCoded_ID",
            ////                                                                 cmbAddressType.Text, 
            ////                                                                 Convert.ToString(chkDefaultAddress.Checked), 
            ////                                                                 txtAddressNo.Text, 
            ////                                                                 txtStreet.Text, 
            ////                                                                 txtBrgy.Text, 
            ////                                                                 txtDistrict.Text, 
            ////                                                                 txtCity.Text, 
            ////                                                                 txtProvince.Text, 
            ////                                                                 txtZipCode.Text, 
            ////                                                                 "X",
            ////                                                                 Convert.ToString(true)}, dgv_AddressInfo);
            ////        }
            ////    }
            ////}

        }

        private void btn_NewTax_Click(object sender, EventArgs e)
        {
            //Control[,] _control;

            //string _EmptyList = _Utility.DetectsEmpty(_control = new Control[,] { { cmbATCType, lblATCType }, { cmbATC, lblATC } }, ref isEmptyField);

            //if (isEmptyField != true)
            //{

            //_VendorPresenter.CanInsertTax();

            //if (_CanInsertToGrid)
            //{
            //bool _Default = GetDefault(ref _DefaultCount, dgv_TaxInfo, chkDefaulATC, 5);

            //    if (_Default == true)
            //    {
            //        string[] _TaxInfoList;
            //        _VendorPresenter.GetTaxInfo();
            //        _Utility.AddToGrid(_TaxInfoList = new string[] { txtVendorID.Text, 
            //                                                            cmbATCType.Text, 
            //                                                            ATC, 
            //                                                            Desc, 
            //                                                            Rate, 
            //                                                            //Convert.ToString(chkDefaulATC.Checked), 
            //                                                            //Convert.ToString(chkVAT.Checked).ToString(), 
            //                                                            "X", Convert.ToString(true) }, dgv_TaxInfo);
            //    }
            //    else
            //    {
            //bool _ClearDefault = ClearDefault(dgv_TaxInfo, 5, "Tax");  

            //        if (_ClearDefault == true)
            //        {

            //        }
            //        else
            //        {
            //            string[] _TaxInfoList;
            //            _VendorPresenter.GetTaxInfo();
            //            _Utility.AddToGrid(_TaxInfoList = new string[] { txtVendorID.Text, 
            //                                                            cmbATCType.Text, 
            //                                                            ATC, 
            //                                                            Desc, 
            //                                                            Rate, 
            //                                                            //Convert.ToString(chkDefaulATC.Checked), 
            //                                                            //Convert.ToString(chkVAT.Checked).ToString(), 
            //                                                            "X", Convert.ToString(true) }, dgv_TaxInfo);
            //        }

            //    }
            //    cmbAddressType.Select();
            //}

            //}
            //else
            //{
            //    MetroMessageBox.Show(this, _EmptyList + " is Parang Feelings niya sayo.", "Empty", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //}

        }

        private void btn_NewAccInfo_Click(object sender, EventArgs e)
        {
            //if (_isEdit == true) // if true ready for update else insert
            //{
            //        _VendorPresenter.CanUpdateBankInfo();

            //        if (_CanUpdate)
            //        {
            //            _VendorPresenter.UpdateBankInfo();
            //            Insert_Tax();
            //        }
            //        else
            //        {
            //            return;
            //        }
            //}
            //else
            //{
            _VendorPresenter.CanInsertBank();

            if (_CanInsertToGrid)
            {
                Insert_BankInfo();
                cmbATCType.Select();
            }
            else
            {
                return;
            }
            //}
            //else
            //{
            //    return;
            //}
        }

        #endregion

        #region TextBoxes Properties

        private void txtVendorID_TextChanged(object sender, EventArgs e)
        {
            //txtVendorID.BackColor = Color.White;
        }

        private void txtDistrict_TextChanged(object sender, EventArgs e)
        {
            //if (!string.IsNullOrEmpty(this.txtDistrict.Text))
            //{
            //    GetZipCode();
            //}
            //else
            //{
            //    txtZipCode.Text = "";
            //}
        }

        private void txtCity_TextChanged(object sender, EventArgs e)
        {

            //AutoCompleteStringCollection DistrictsDataCollection = new AutoCompleteStringCollection();

            //CollectDistricts(DistrictsDataCollection);
            //txtDistrict.AutoCompleteCustomSource = DistrictsDataCollection;

            //AutoCompleteStringCollection ZipCodeDataCollection = new AutoCompleteStringCollection();

            //CollectZipCodes(ZipCodeDataCollection);
            //txtZipCode.AutoCompleteCustomSource = ZipCodeDataCollection;

            //txtZipCode.Items.Clear();
            //this.GetZipCode(_refZipcode.Where(a => a.City.ToUpper().Contains(txtCity.Text.ToUpper())).ToList());
        }

        private void txtVendorID_KeyDown(object sender, KeyEventArgs e)
        {

        }

        private void txtVendorID_KeyPress(object sender, KeyPressEventArgs e)
        {

        }

        private void txtBankName_TextChanged(object sender, EventArgs e)
        {
            _CellSelected = false;
            if (!string.IsNullOrEmpty(txtBankName.Text))
            {
                GetCorrectBankCode(_RefBankList.Where(a => a.BankName.ToUpper().Contains(txtBankName.Text.ToUpper())).ToList());
            }
            else
            {
                txtBankCode.Text = "";
            }
        }

        private void txtVendorIDNo_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtVendorID.Text))
            {
                //txtVendorID.Enabled = false;
            }
        }

        private void txtVendorIDNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            //_Utility.AllowDigitsOnly(e);
        }

        private void txtVendorIDNo_TextChanged(object sender, EventArgs e)
        {
            _Utility.TxtTextChangeDigitsOnly(txtVendorID);
        }

        private void txtVendorIDNo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Enter)
            {
                ListTxt.Clear();
                ListTxt.Add(txtVendorID);

                bool _isNull = _Utility.LookUp_CheckTextBoxes(ref ListTxt);

                switch (_isNull)
                {
                    case true:

                        break;
                    case false:
                        MetroMessageBox.Show(this, "Kakahanap mo ng jowa, laging", "No Result", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        break;
                }
            }
        }

        private void txtTIN_KeyPress(object sender, KeyPressEventArgs e)
        {
            _Utility.AllowDigitsOnly(e);
        }

        private void txtTIN_TextChanged(object sender, EventArgs e)
        {
            _Utility.TxtTextChangeDigitsOnly(txtTIN);
        }

        private void txtTIN_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Back)
            {

                string text = this.txtTIN.Text;

                if (text.Replace("-", "").Length % 3 == 0 && text.Length != 0 && text.Substring(text.Length - 1) != "-")
                {

                    this.txtTIN.Text = this.txtTIN.Text + "-";

                    this.txtTIN.Select(this.txtTIN.Text.Length, 1);

                }

            }
        }

        private void txtBankAccountNo_TextChanged(object sender, EventArgs e)
        {
            _Utility.TxtTextChangeDigitsOnly(txtBankAccountNo);
        }

        private void txtBankAccountNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            _Utility.AllowDigitsOnly(e);
        }

        private void txtBankCode_TextChanged(object sender, EventArgs e)
        {

            //foreach (RefBank _ref in _RefBankList)
            //{
            //        ListViewItem item = new ListViewItem(_ref.BankName);
            //        this.txtBankName.Text = item.Text ;
            //}

            foreach (RefBank item in _RefBankList.Where(BankCode => BankCode.BankCode == txtBankCode.Text))
            {
                if (_CellSelected == true)
                {
                    txtBankName.Text = item.BankName;
                    break;
                }
                else
                { break; }
            }


            //if (GetTextBankCode == false)
            //{
            //    //cmbBankName.Items.Clear();
            //    //cmbBankName.Text = "";

            //}
            //else
            //{
            //    GetTextBankCode = false;
            //}
            //if (string.IsNullOrEmpty(txtBankCode.Text.Trim().ToUpper()))
            //{

            //    GetCorrectBankName(_RefBankList.Where(a => a.BankCode.ToUpper().Trim().Contains(txtBankCode.Text.Trim().ToUpper())).ToList());
            //}
            //else
            //{
            //    txtBankCode.Text = "";
            //}
            //GetCorrectBankCode(_RefBankList.Where(a => a.BankName.ToUpper().Contains(txtBankName.Text.ToUpper())).ToList());

        }

        private void txtVendorID_Leave(object sender, EventArgs e)
        {


            //objLookUp = null;
            //_Utility.LookUpLeave(ref sender);
        }

        //private void cmbBankName_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    GetTextBankCode = true;
        //    GetCorrectBankCode(_RefBankList.Where(a => a.BankName.ToUpper().Contains(cmbBankName.Text.ToUpper())).ToList());

        //}

        //private void cmbCity_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //}

        //private void cmbProvince_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    cmbCity.Items.Clear();
        //    cmbZipCode.Items.Clear();
        //    this.GetCity(_refZipcode.Where(a => a.Province.ToUpper().Contains(txtProvince.Text.ToUpper())).ToList());
        //}

        private void txtProvince_TextChanged(object sender, EventArgs e)
        {
            //_CellSelected = false;
            //if (!string.IsNullOrEmpty(txtProvince.Text))
            //{
            //    GetCity(_refZipcode.Where(a => a.Province.ToUpper().Contains(txtProvince.Text.ToUpper())).ToList());
            //}
            //else
            //{
            //    cmbCity.Items.Clear();
            //    cmbZipCode.Items.Clear();
            //}

            //AutoCompleteStringCollection CityDataCollection = new AutoCompleteStringCollection();

            //CollectCities(CityDataCollection);
            //txtCity.AutoCompleteCustomSource = CityDataCollection;
        }



        #endregion

        #region ComboBoxes Properties

        private void UpdateDropDownHeight()
        {

        }

        private void cmbATCType_SelectedIndexChanged(object sender, EventArgs e)
        {
            //_VendorPresenter.GetATC();
            ////comboBox1.DataSource = _RefATCIlist.Select(a => a.ATC + "-" + a.TaxRate + "%-" + a.ATCDesc).ToList();
            //UpdateDropDownHeight();
            //cmbATC.DataSource = _RefATCIlist.Select(a => a.ATC + " " + a.ATCDesc).ToList();
            //if (cmbATCType.Text == "NOT APPLICABLE")
            //{
            //    //cmbATC.Items.Add("NA");
            //    cmbATC.Enabled = false;
            //}
            //else
            //{
            //    cmbATC.Enabled = true;
            //    cmbATC.Text = "";
            //}
        }

        #endregion

        private void txtVendorID_Enter(object sender, EventArgs e)
        {

        }

        private void cmbVendorType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        public void ClearNameFields()
        {
            txtLastName.Text = "";
            txtFirstName.Text = "";
            txtMiddleName.Text = "";
        }

        private void cmbVendorType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            switch (cmbVendorType.Text)
            {
                case "COMPANY":
                case "SUPPLIER":
                    txtLastName.Enabled = false;
                    txtLastName.BackColor = SystemColors.ControlLight;
                    txtFirstName.Enabled = false;
                    txtFirstName.BackColor = SystemColors.ControlLight;
                    txtMiddleName.Enabled = false;
                    txtMiddleName.BackColor = SystemColors.ControlLight;
                    //ClearNameFields();
                    //chkVAT.Enabled = true;
                    //chkVAT.Checked = false;
                    break;

                case "EMPLOYEE":
                case "SALES AGENT":
                case "INDIVIDUAL":
                    txtLastName.Enabled = true;
                    txtLastName.BackColor = SystemColors.ControlLightLight;
                    txtFirstName.Enabled = true;
                    txtFirstName.BackColor = SystemColors.ControlLightLight;
                    txtMiddleName.Enabled = true;
                    txtMiddleName.BackColor = SystemColors.ControlLightLight;
                    //chkVAT.Enabled = true;
                    //chkVAT.Checked = false;  
                    //txtLastName.Enabled = true;
                    //txtLastName.BackColor = SystemColors.ControlLightLight;
                    //txtFirstName.Enabled = true;
                    //txtFirstName.BackColor = SystemColors.ControlLightLight;
                    //txtMiddleName.Enabled = true;
                    //txtMiddleName.BackColor = SystemColors.ControlLightLight;
                    //chkVAT.Enabled = true;
                    //chkVAT.Checked = false;
                    break;

                //case "SUPPLIER":
                //    txtLastName.Enabled = false;
                //    txtLastName.BackColor = SystemColors.ControlLight;
                //    txtFirstName.Enabled = false;
                //    txtFirstName.BackColor = SystemColors.ControlLight;
                //    txtMiddleName.Enabled = false;
                //    txtMiddleName.BackColor = SystemColors.ControlLight;
                //    ClearNameFields();

                //chkVAT.Checked = true;
                //chkVAT.Enabled = false;
                //break;
            }
            ClearNameFields();
        }

        private void cmbATCType_SelectionChangeCommitted(object sender, EventArgs e)
        {
            _SelectedATCType = cmbATCType.SelectedValue.ToString();
            _VendorPresenter.GetATC();
            dgv_TaxInfo.Enabled = true;

            if (_RefATCIlist.Count <= 0)
            {
                if (_MsgBox.NotifyInterface("NO ATC APPLICABLE", "Are you sure to clear the ATC list?",
               frmMessageBox.NotifyInterfaceType.Question,
               frmMessageBox.NotifyInterfaceButton.YesNo) == DialogResult.Yes)
                {
                    dgv_TaxInfo.Rows.Clear();
                    dgv_TaxInfo.Enabled = false;
                }
                return;
            }
            int[] HiddenFields = new int[] { 3, 4, 5, 6, 7, 8, 9 };
            //List<string> _ATCList = new List<string>();
            //string _SelectedATC = string.Empty;
            //_ATCList = _RefATCIlist.Select(a => a.ATC + " - " + a.ATCDesc + " - " + a.TaxRate).ToList();
            frmLookUp f = new frmLookUp(_Utility.ToDataTable<RefATC>(_RefATCIlist), "ATC", "List of ATC", HiddenFields);
            f.ShowDialog();

            if (f.Records == null)
            {
                return;
            }
            _SelectedATC = f.Records[0].ToString();
            foreach (RefATC item in _RefATCIlist)
            {
                //foreach (RefATC item in _RefATCIlist.Where(a => a.ATC.ToUpper()
                //            .Contains(_Utility.GetStringUntilOrEmpty(_SelectedATC.ToUpper(), "-").TrimEnd().ToUpper())).ToList())
                if (item.ATC.Contains(_SelectedATC.ToUpper().TrimEnd().ToUpper()))
                {
                    string[] _TaxInfoList;
                    _Utility.AddToGrid(_TaxInfoList = new string[] { txtVendorID.Text, 
                                                                cmbATCType.Text, 
                                                                item.ATC, 
                                                                item.ATCDesc, 
                                                                item.TaxRate.ToString(), 
                                                                Convert.ToString(false), 
                                                                Convert.ToString(false)}, dgv_TaxInfo);
                    break;
                }
            }
        }

        private void BGWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            switch (objLookUp.ToString().ToUpper())
            {
                case "SEARCH VENDOR TAX":
                    _VendorPresenter.GetVendorTaxList();
                    break;

                case "SEARCHVENDOR":
                    _VendorPresenter.CanLookUpVendor();
                    if (_CanLookUp)
                    {
                        _VendorPresenter.SearchVendor();
                    }
                    break;
                case "EXTRACT VENDORS":
                    _VendorPresenter.ExtractVendor();
                    break;
            }
        }
        //if (objLookUp != null)
        //   {
        //       switch (objLookUp.ToString())
        //       {
        //           case "SEARCH VENDOR TAX":
        //               if (_qryVendorTaxList.Count > 0)
        //               {
        //                   SearchVendorTax_dgvVendorTaxList.DataSource = _Utility.ToDataTable<qryVendorTaxList>(_qryVendorTaxList);
        //                   ComputeTotalTaxAndRowNotInTableException();
        //               }
        //               //objLookUp = null;
        //               break;
        //       }
        //   }
        private void SearchVendorTax_btnSearch_Click(object sender, EventArgs e)
        {
            if (objLookUp == "SEARCH VENDOR TAX")
            {
                _VendorID = SearchVendorTax_txtLookUp.Text;
                string[,] filter;

                filter = new string[,]
                    {
                        { "VendorID",SearchVendorTax_txtLookUp.Text}
                    };

                _VendorPresenter.TaxTotal_GetVendor();
                frmLookUp f = new frmLookUp(_Utility.ToDataTable<qryVendorLookUp>(this.qryVendorLookUp), "VendorID", "List of Vendors", filter);
                f.ShowDialog();

                if (f.Records == null)
                {
                    return;
                }

                SearchVendorTax_txtLookUp.Text = f.Records[0].ToString();
                _VendorID = f.Records[0].ToString();

                if (!BGWorker.IsBusy && objLookUp != null)
                {
                    Cursor.Current = Cursors.WaitCursor;
                    BGWorker.RunWorkerAsync();
                }
            }
        }

        public void ComputeTotalTaxAndRowNotInTableException()
        {
            decimal _TotalTAx = 0;
            for (int i = 0; i < SearchVendorTax_dgvVendorTaxList.Rows.Count; i++)
            {
                DataGridViewRow rw = (DataGridViewRow)SearchVendorTax_dgvVendorTaxList.Rows[i];
                _TotalTAx += Convert.ToDecimal(rw.Cells["Credit"].Value);
            }
            SearchVendorTax_lblTotalTax.Text = Convert.ToString(Math.Round(_TotalTAx, 2));
            SearchVendorTax_lblTaxCount.Text = Convert.ToString(SearchVendorTax_dgvVendorTaxList.Rows.Count);
        }

        public IList<qryVendorTaxList> qryVendorTaxList
        {
            set
            {
                _qryVendorTaxList = new List<qryVendorTaxList>();
                _qryVendorTaxList = value.ToList();
            }
        }

        private void SearchVendorTax_dgvVendorTaxList_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            //Decimal _total = Convert.ToDecimal(SearchVendorTax_lblTotalTax.Text);
            //DataGridViewRow rw = (DataGridViewRow)SearchVendorTax_dgvVendorTaxList.Rows[e.RowIndex];
            _Utility.FormatColumnGrid(ref SearchVendorTax_dgvVendorTaxList);
            //_total += Convert.ToDecimal(rw.Cells["TaxRate"].Value);

            //if (SearchVendorTax_dgvVendorTaxList.Rows.Count > 0)
            //{
            //    SearchVendorTax_lblTaxCount.Text = SearchVendorTax_dgvVendorTaxList.RowCount.ToString();
            //}

        }

        private void SearchVendorTax_dgvVendorTaxList_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            //Decimal _total = Convert.ToDecimal(SearchVendorTax_lblTotalTax.Text);
            //DataGridViewRow rw = (DataGridViewRow)SearchVendorTax_dgvVendorTaxList.Rows[e.RowIndex];

            //_total -= Convert.ToDecimal(rw.Cells["TaxRate"].Value);
        }

        public string VendorID_TaxTotal
        {
            get
            {
                return _VendorID;
            }
        }

        private void SearchVendorTax_txtLookUp_Enter(object sender, EventArgs e)
        {
            _Utility.LookUpEnter(ref sender, ref objLookUp);
        }

        private void SearchVendorTax_txtLookUp_Leave(object sender, EventArgs e)
        {
            _Utility.LookUpLeave(ref sender);
            objLookUp = null;
        }

        private void SearchVendorTax_btnRefresh_Click(object sender, EventArgs e)
        {
            SearchVendorTax_txtLookUp.Text = "";
            SearchVendorTax_dgvVendorTaxList.DataSource = null;
            SearchVendorTax_lblTaxCount.Text = "0";
            SearchVendorTax_lblTotalTax.Text = "0";
        }

        #region CheckBoxes Properties

        //private void chkDefaulATC_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkDefaulATC.Checked == true)
        //    {
        //        isDefaultATC = true;
        //    }
        //    else
        //    {
        //        isDefaultATC = false;
        //    }
        //}

        //private void chkVAT_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkVAT.Checked == true)
        //    {
        //        isSubjAsVAT = true;
        //    }
        //    else
        //    {
        //        isSubjAsVAT = false;
        //    }
        //}

        //private void chkDefaultBank_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkDefaultBank.Checked == true)
        //    {
        //        isDefaultBank = true;
        //    }
        //    else
        //    {
        //        isDefaultBank = false;
        //    }
        //}

        //private void chkDefaultAddress_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkDefaultAddress.Checked == true)
        //    {
        //        isDefaultAddress = true;
        //    }
        //    else
        //    {
        //        isDefaultAddress = false;
        //    }
        //}

        //private void chkVendorActive_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (chkVendorActive.Checked == true)
        //    {
        //        isVendorActive = true;
        //    }
        //    else
        //    {
        //        isVendorActive = false;
        //    }
        //}

        #endregion


        public string SelectedVendorID
        {
            get
            {
                return _SelectedVendorID;
            }
        }

        //public IList<qryGrid_BankInfo> qryGrid_BankInfo
        //{
        //    get
        //    {
        //        _qryGrid_BankInfo = new List<qryGrid_BankInfo>();
        //        foreach (DataGridViewRow dr in dgv_BankInformation.Rows)
        //        {
        //            _qryGrid_BankInfo.Add
        //            (
        //                new qryGrid_BankInfo()
        //                {
        //                    VendorBankID = dr.Cells["VendorBankID"].Value.ToString(),
        //                    VendorID = txtVendorID.Text,
        //                    BankCode = dr.Cells["BankCode"].Value.ToString(),
        //                    AccountType = dr.Cells["AccountType"].Value.ToString(),
        //                    AccountNo = dr.Cells["AccountNo"].Value.ToString(),
        //                    IsDefaultBank = Convert.ToBoolean(dr.Cells["DefaultBank"].Value.ToString()),
        //                }
        //            );
        //        }
        //        return _qryGrid_BankInfo;
        //    }
        //}

        //public IList<qryGrid_TaxInfo> qryGrid_TaxInfo
        //{
        //    get
        //    {
        //        _qryGrid_TaxInfo = new List<qryGrid_TaxInfo>();
        //        foreach (DataGridViewRow dr in dgv_TaxInfo.Rows)
        //        {
        //            _qryGrid_TaxInfo.Add
        //            (
        //                new qryGrid_TaxInfo()
        //                {
        //                    VendorID = dr.Cells["VendorID"].Value.ToString(),
        //                    ATCType = dr.Cells["ATCType"].Value.ToString(),
        //                    ATC = dr.Cells["_ATC"].Value.ToString(),
        //                    IsDefaultATC = Convert.ToBoolean(dr.Cells["DefATC"].Value.ToString()),
        //                    IsSubjToVAT = Convert.ToBoolean(dr.Cells["VAT"].Value.ToString()),
        //                    Active = Convert.ToBoolean(dr.Cells["ActiveTax"].Value.ToString())
        //                }
        //            );
        //        }
        //        return _qryGrid_TaxInfo;
        //    }
        //}

        //public string SearchTax_VendorID
        //{
        //    get { return _VendorID; }
        //}

        public string GetDisplayName()
        {
            string _DisplayName = string.Empty;
            string _MiddleName = string.Empty;
            //bool _WithFirstName = false;
            //bool _WithMiddleName = false;
            //bool _withLastname = false;
            //bool _WithCompanyName = false;

            //if (string.IsNullOrEmpty(txtCompany.Text) || string.IsNullOrWhiteSpace(txtCompany.Text))
            //{
            //    if (!string.IsNullOrEmpty(txtFirstName.Text))
            //    {
            //        _WithFirstName = true;
            //    }
            //    if (!string.IsNullOrEmpty(txtMiddleName.Text))
            //    {
            //        _WithMiddleName = true;
            //    }
            //    if (!string.IsNullOrEmpty(txtLastName.Text))
            //    {
            //        _withLastname = true;
            //    }
            //}
            //else
            //{
            //    _WithCompanyName = true;
            //}

            //switch (_WithCompanyName)
            //{
            //    case false:

            //        if (_WithFirstName && _WithMiddleName && _withLastname)
            //        {
            //            _DisplayName = txtFirstName.Text + " " + txtMiddleName.Text.Substring(0, 1) + ". " + txtLastName.Text;
            //        }
            //        else if (!_WithFirstName && !_WithMiddleName && _withLastname)
            //        {
            //            _DisplayName = txtLastName.Text;
            //        }
            //        else if (_WithFirstName && !_WithMiddleName && _withLastname)
            //        {
            //            _DisplayName = txtFirstName.Text + " " + txtLastName.Text;
            //        }
            //        else if (_WithFirstName && !_WithMiddleName && !_withLastname)
            //        {
            //            _DisplayName = txtFirstName.Text;
            //        }

            //        break;

            //    default:
            //        _DisplayName = txtCompany.Text;
            //        break;
            //}
            if (!string.IsNullOrEmpty(txtMiddleName.Text))
            {
                _MiddleName = " " + txtMiddleName.Text.Substring(0, 1) + ". ";
            }
            else
            {
                _MiddleName = " ";
            }

            _DisplayName = txtFirstName.Text.TrimStart().TrimEnd() + _MiddleName + txtLastName.Text.TrimStart().TrimEnd();

            if (string.IsNullOrEmpty(_DisplayName) || string.IsNullOrWhiteSpace(_DisplayName))
            {
                _DisplayName = txtCompany.Text;
            }

            return _DisplayName;
        }

        private void dgv_BankInformation_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            //if (dgv_BankInformation.CurrentCell != null)
            //{
            //    switch (dgv_BankInformation.CurrentCell.ColumnIndex)
            //    {
            //        case 1:

            //            break;
            //    }
            //}
        }

        private void dgv_TaxInfo_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (dgv_TaxInfo.CurrentCell != null)
            {
                if (dgv_TaxInfo.CurrentCell.ColumnIndex == 2)
                {
                    //_VendorPresenter.GetATC();
                    TextBox TextBox = e.Control as TextBox;

                    objLookUp = "AccountDesc";
                    TextBox.AutoCompleteMode = AutoCompleteMode.Suggest;
                    TextBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    AutoCompleteStringCollection DataCollection_ATCList_TextBox = new AutoCompleteStringCollection();
                    CollectATC(DataCollection_ATCList_TextBox);
                    TextBox.AutoCompleteCustomSource = DataCollection_ATCList_TextBox;
                }
            }
        }

        public void CollectATC(AutoCompleteStringCollection ATC)
        {
            foreach (RefATC item in _RefATCIlist)
            {
                ATC.Add(item.ATC + " - " + item.TaxRate + "% - " + item.ATCDesc);
            }
        }

        private void dgv_TaxInfo_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //dgv_TaxInfo.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            //DataGridViewRow _DgvRow = dgv_TaxInfo.Rows[e.RowIndex];
            //string ColHeader = dgv_TaxInfo.CurrentCell.OwningColumn.Name;
            //Label tax = new Label();
            //if (_DgvRow.IsNewRow)
            //{
            //    return;
            //}

            //switch (ColHeader.ToUpper())
            //{
            //    //case "DEFATC":
            //    //    {
            //    //        MetroFramework.Controls.MetroCheckBox Chk_DefaultATC = new MetroFramework.Controls.MetroCheckBox();
            //    //        Chk_DefaultATC.Checked = Convert.ToBoolean(_DgvRow.Cells["DefATC"].Value);
            //    //        bool _DefaultATCValue = GetDefaultValue(ref _DefaultCount, dgv_TaxInfo, Chk_DefaultATC, 5, "ATC");
            //    //        _DgvRow.Cells["DefATC"].Value = Convert.ToBoolean(_DefaultATCValue);
            //    //    }
            //    //    break;
            //    case "_ATC":
            //        try
            //        {
            //            if (_DgvRow.Cells["_ATC"].Value != null)
            //            {
            //                //string _ATCValue = _Utility.GetStringUntilOrEmpty(_DgvRow.Cells["_ATC"].Value.ToString().ToUpper(),"-").TrimEnd();
            //                //if (!string.IsNullOrEmpty(_ATCValue))
            //                //{
            //                foreach (RefATC item in _RefATCIlist.Where(a => a.ATC.ToUpper()
            //                    .Contains(_Utility.GetStringUntilOrEmpty(_DgvRow.Cells["_ATC"].Value.ToString().ToUpper(), "-").TrimEnd().ToUpper())).ToList())
            //                {
            //                    //if (!GetDefaultValue(ref _DefaultCount, dgv_TaxInfo, Chk_DefaultATC, 5)) //Clear default if may default ATC na and nakacheck si default
            //                    //{
            //                    //  bool _ClrDefault =  ClearDefault(dgv_TaxInfo,5,"ATC");
            //                    //}
            //                    _DgvRow.Cells["ATCType"].Value = cmbATCType.Text.ToUpper();
            //                    _DgvRow.Cells["_ATC"].Value = item.ATC;
            //                    _DgvRow.Cells["Description"].Value = item.ATCDesc;
            //                    _DgvRow.Cells["_Rate"].Value = item.TaxRate;
            //                    //_DgvRow.Cells["ActiveTax"].Value = true;

            //                    return;
            //                }
            //                //_DgvRow.Cells["_ATC"].Value = GetATCDetails(_RefATCIlist.Where(a => a.ATC.ToUpper().Contains(_ATCValue.ToUpper())).ToList(), "ATC");
            //                //_DgvRow.Cells["Description"].Value = GetATCDetails(_RefATCIlist.Where(a => a.ATC.ToUpper() == _ATCValue).ToList(), "Description");
            //                //_DgvRow.Cells["_Rate"].Value = GetATCDetails(_RefATCIlist.Where(a => a.ATC.ToUpper() == _ATCValue).ToList(), "Rate");
            //            }
            //            _DgvRow.Cells["_ATC"].Value = "";
            //            _DgvRow.Cells["Description"].Value = "";
            //            _DgvRow.Cells["_Rate"].Value = "";
            //            //}
            //        }
            //        catch (Exception)
            //        {
            //            _DgvRow.Cells["Description"].Value = "";
            //            _DgvRow.Cells["_Rate"].Value = "";
            //            _DgvRow.Cells["_ATC"].Value = "";
            //        }
            //        //if (_DgvRow.Cells["_ATC"].Value != null)
            //        //{

            //        //}
            //        //else
            //        //{

            //        //}
            //        break;
            //}
        }

        private string GetATCDetails(IList<RefATC> _ATCList, string _ATCInfo)
        {
            string Result = string.Empty;
            foreach (RefATC ATC in _ATCList)
            {
                switch (_ATCInfo.ToUpper())
                {
                    case "ATC":
                        Result = ATC.ATC;
                        break;

                    case "DESCRIPTION":
                        Result = ATC.ATCDesc;
                        break;

                    case "RATE":
                        Result = ATC.TaxRate.ToString();
                        break;
                }
            }
            return Result;
        }

        private void dgv_TaxInfo_CellBeginEdit(object sender, DataGridViewCellCancelEventArgs e)
        {

            //DataGridViewRow _DgvRow = dgv_TaxInfo.Rows[e.RowIndex];
            //string ColHeader = dgv_TaxInfo.CurrentCell.OwningColumn.Name;
            //Label tax = new Label();

            //switch (ColHeader.ToUpper())
            //{
            //    case "_ATC":
            //        dgv_TaxInfo.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            //        break;
            //}

            //if (_DgvRow.IsNewRow)
            //{
            //    return;
            //}

            //switch (ColHeader.ToUpper())
            //{

            //}
        }

        public string SelectedATCType
        {
            get { return _SelectedATCType; }
        }

        private void VendorContMenuView_Opening(object sender, CancelEventArgs e)
        {
            //switch (VendorContMenuView.SourceControl.Name)
            //{
            //    case "dgv_":

            //        break;
            //}
        }

        private void VendorDelete_Click(object sender, EventArgs e)
        {
            DeleteInfoInGrid(_DeleteRow_Dgv);
        }

        public void DeleteInfoInGrid(DataGridView dgv)
        {
            if (dgv.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in dgv.SelectedRows)
                {
                    //if (row.Cells[2].Value != null || row.Cells[3].Value != null || row.Cells[6].Value != null || row.Cells[7].Value != null || row.Cells[8].Value != null)
                    //{
                    try
                    {
                        //row.Visible = false;
                        dgv.Rows.Remove(row);
                        //dgv.Rows[row].Visible = false;

                    }
                    catch (Exception)
                    {
                        //do nothing
                    }
                    //}
                }
                //Compute_Disbursement();
            }
        }

        private void dgv_TaxInfo_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgv_TaxInfo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //dgv_TaxInfo.CommitEdit(DataGridViewDataErrorContexts.Commit);
            if (e.RowIndex == -1) return;

            DataGridViewRow _DgvRow = dgv_TaxInfo.Rows[e.RowIndex];
            string ColHeader = dgv_TaxInfo.CurrentCell.OwningColumn.Name;
            Label tax = new Label();
            if (_DgvRow.Cells["_ATC"].Value == "" || _DgvRow.Cells["DefATC"].Value == null)
            {
                return;
            }

            switch (ColHeader.ToUpper())
            {
                case "DEFATC":
                    {
                        MetroFramework.Controls.MetroCheckBox Chk_DefaultATC = new MetroFramework.Controls.MetroCheckBox();
                        Chk_DefaultATC.Checked = Convert.ToBoolean(_DgvRow.Cells["DefATC"].Value);
                        bool _DefaultATCValue = GetDefaultValue(ref _DefaultCount, dgv_TaxInfo, Chk_DefaultATC, 5, "ATC");
                        _DgvRow.Cells["DefATC"].Value = Convert.ToBoolean(_DefaultATCValue);
                        dgv_TaxInfo.RefreshEdit();
                    }
                    break;
            }
        }

        private void dgv_TaxInfo_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            dgv_TaxInfo.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        public string UserEmpCode
        {
            get { return GlobalVar.TblUser.EmpCode; }
        }

        public void Show_Vendor_NewTab()
        {
            this.NewTab();
            btnbk1.Visible = false;
            pnlSeperator.Visible = false;
        }

        private void dgv_AddressInfo_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;

            DataGridViewRow _DgvRow = dgv_AddressInfo.Rows[e.RowIndex];
            string ColHeader = dgv_AddressInfo.CurrentCell.OwningColumn.Name;
            Label tax = new Label();
            if (_DgvRow.Cells["AddressType"].Value == "" || _DgvRow.Cells["DefaultAddress"].Value == null)
            {
                return;
            }

            switch (ColHeader)
            {
                case "DefaultAddress":
                    {
                        MetroFramework.Controls.MetroCheckBox Chk_DefaultATC = new MetroFramework.Controls.MetroCheckBox();
                        Chk_DefaultATC.Checked = Convert.ToBoolean(_DgvRow.Cells["DefaultAddress"].Value);
                        bool _DefaultATCValue = GetDefaultValue(ref _DefaultCount, dgv_AddressInfo, Chk_DefaultATC, 2, "DefaultAddress");
                        _DgvRow.Cells["DefaultAddress"].Value = Convert.ToBoolean(_DefaultATCValue);
                        dgv_AddressInfo.RefreshEdit();
                    }
                    break;
            }
        }

        private void dgv_AddressInfo_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            dgv_AddressInfo.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void dgv_AddressInfo_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                dgv_AddressInfo.ContextMenuStrip = null;
                return;
            }

            if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                dgv_AddressInfo.ContextMenuStrip = VendorContMenuView;
                _DeleteRow_Dgv = new DataGridView();
                _DeleteRow_Dgv = dgv_AddressInfo;
            }
        }

        private void dgv_TaxInfo_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                dgv_TaxInfo.ContextMenuStrip = null;
                return;
            }

            if (e.Button == System.Windows.Forms.MouseButtons.Right)
            {
                dgv_TaxInfo.ContextMenuStrip = VendorContMenuView;
                _DeleteRow_Dgv = new DataGridView();
                _DeleteRow_Dgv = dgv_TaxInfo;
            }
        }

        private void txtSearchVendor_Enter(object sender, EventArgs e)
        {
            _Utility.LookUpEnter(ref sender, ref objLookUp);
        }

        private void txtSearchVendor_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtSearchVendor.BackColor = Color.White;
        }

        private void txtSearchVendor_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == Keys.Back || e.KeyData == Keys.Space)
            {
                txtSearchVendor.BackColor = Color.White;
            }
        }

        private void txtSearchVendor_Leave(object sender, EventArgs e)
        {
            objLookUp = null;
            _Utility.LookUpLeave(ref sender);
        }

        public bool CanLookUp
        {
            get
            {
                return _CanLookUp;
            }
            set
            {
                _CanLookUp = value;
            }
        }

        private void BGWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            _Loading.LoadingUpdate(100, "Fetching Finish");
            switch (objLookUp.ToString().ToUpper())
            {
                case "SEARCHVENDOR":
                    if (!_CanLookUp)
                    {
                        return;
                    }
                    string[,] filter;
                    filter = new string[,]
                                {
                                    { _SearchVendorColumnName, txtSearchVendor.Text.Trim() }
                                };

                    frmLookUp f = new frmLookUp(_Utility.ToDataTable<qryVendorLookUp>(this.qryVendorLookUp), _SearchVendorColumnName, "List of Vendors", filter);
                    f.ShowDialog();

                    if (f.Records == null)
                    {
                        return;
                    }

                    _Utility.Clear(PnlVendorInfo);
                    txtSearchVendor.BackColor = Color.FromArgb(241, 229, 161);
                    //DisableControls();
                    txtSearchVendor.Text = f.Records[0].ToString();
                    _SelectedVendorID = f.Records[0].ToString();
                    txtVendorID.Text = f.Records[0].ToString();
                    //_OldVendorID = f.Records[0].ToString();
                    _VendorPresenter.ReadVendorInfo();
                    _VendorPresenter.ReadVendorAddress();
                    _VendorPresenter.ReadVendorATC();
                    _VendorPresenter.ReadVendorBankInfo();

                    IsLookUp();
                    DisableControls();
                    txtSearchVendor.Text = string.Empty;
                    break;
                default:
                    break;
            }
        }

        private void BGWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            _Loading.LoadingUpdate(e.ProgressPercentage, e.UserState.ToString());
        }

        public string LoadingMessage
        {
            set { BGWorker.ReportProgress(_LoadingValue, value); }
        }

        public int LoadingValue
        {
            get { return _LoadingValue; }
            set { _LoadingValue = value; }
        }

        public bool VendorTemp
        {
            get { return _IsTemp; }
        }

        private void tsmenu_ExtractAll_Click(object sender, EventArgs e)
        {
            _IsTemp = true;
            ExtractVendor();
        }

        private void extractAllWithoutTempVendorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _IsTemp = false;
            ExtractVendor();
        }

        private void ExtractVendor()
        {
            _sfd = new SaveFileDialog();
            _sfd.Filter = "Excel files (*.xlsx)|*.xlsx";
            _sfd.FilterIndex = 0;

            if (_sfd.ShowDialog() == DialogResult.OK)
            {
                _Filepath = _sfd.FileName;
                _Loading = new frmLoading(this);
                _Loading.Show();
                objLookUp = "EXTRACT VENDORS";
                Cursor.Current = Cursors.WaitCursor;
                BGWorker.RunWorkerAsync();
            }
        }

        public string Filepath
        {
            get { return _Filepath; }
        }
    }
}
