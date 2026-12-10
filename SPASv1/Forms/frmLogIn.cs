using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using SPASv1.Presentation.Interfaces;
using SPASv1.Utilities;
using SPASv1.Presentation.Presenters;
using Uploadingv5.Repository.Connection;
using System.Data.EntityClient;
using System.Data.Objects;
using System.Configuration;
using SPASv1.Domain.Models;
using MetroPanelSlide;
using SPASv1.Forms.ActionFrm;

namespace SPASv1.Forms
{
    public partial class frmLogIn : Form, ILogInView
    {
        private TblUser _tblUser;
        private int _trylog;
        private LogInPresenter _LogInPresenter;
        private Encryption _Encryption;
        private bool isSuccess;
        private IList<Domain.Models.TblUser> _tblUserList;
        private string _password;
        private TblEmployee _tblEmployee;
        private Utility _utility;
        private frmMessageBox _MsgBox = new frmMessageBox();

        public frmLogIn()
        {
            InitializeComponent();
            MaterialSkinColorScheme.MaterialColorScheme();
            _utility = new Utility();
        }

        private void frmLogIn_Load(object sender, EventArgs e)
        {
            _utility.CheckDateTime();
            var exists = System.Diagnostics.Process.GetProcessesByName(System.IO.Path.GetFileNameWithoutExtension(System.Reflection.Assembly.GetEntryAssembly().Location)).Count() > 1;
            //if (exists == true)
            //{
            //    MessageBox.Show("Application is already running.", "Accounting Reports", MessageBoxButtons.OK, MessageBoxIcon.Error);
            //    Application.Exit();
            //}
            _Encryption = new Encryption();
            //CenterControlInParent(panelEx1);
            //pnl_Seperator.Location = new Point(panelEx1.Location.X, panelEx1.Location.Y);
            panelEx4.Location = new Point(pnl_Seperator.Location.X, pnl_Seperator.Location.Y + 640);
            _LogInPresenter = new LogInPresenter(this);
            this.getTblUserPerClient();
           
        }

        #region Private Methods

        private void getTblUserPerClient()
        {
            _LogInPresenter.getTblUserPerClient();
            if (_tblUserList.Count > 0)
            {
                AutoCompleteStringCollection collection = new AutoCompleteStringCollection();
                foreach (TblUser item in _tblUserList)
                {
                    if (item.RememberMe == true)
                    {
                        collection.Add(item.UserName);
                    }
                }
                txtUserName.AutoCompleteCustomSource = collection;
                txtUserName.AutoCompleteSource = AutoCompleteSource.CustomSource;
                txtUserName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            }
        }

        private void Login()
        {
            _tblUser = new TblUser();
            _tblEmployee = new TblEmployee();
            if (txtUserName.Text != "" && txtPassword.Text != "")
            {
                string _Decrypt = _Encryption.Decrypt(txtPassword.Text);
                _tblUser.UserName = txtUserName.Text;
                _tblUser.UserPassword = _Encryption.Encrypt(txtPassword.Text);
                _LogInPresenter.LogInAccount();
                if (_tblUser != null && _tblUser.Active)
                {
                    _tblUser.RememberMe = check_Remember.Checked;
                    _LogInPresenter.setTblUserRemember();
                    _tblEmployee.EmpCode = _tblUser.EmpCode;
                    _LogInPresenter.readTblEmployee();

                    GlobalVar.TblEmployee = _tblEmployee;
                    GlobalVar.TblUser = _tblUser;
                    GlobalVar.InvalidFileNamChar = _utility.GetInvalidFileNameCharList();
                    
                    MainForm f = new MainForm();
                    //frmParent f = new frmParent();
                    f.Show();
                    this.Hide();
                }
                else
                {
                    _trylog += 1;
                    if (_trylog < 3)
                    {
                        _MsgBox.NotifyInterface("LOGIN", "The user name or password provided is incorrect.\n\n" + (3 - _trylog).ToString() + " login left.", frmMessageBox.NotifyInterfaceType.Warning, frmMessageBox.NotifyInterfaceButton.OK);
                        txtPassword.Text = "";
                    }
                    else
                    {
                        _MsgBox.NotifyInterface("LOGIN", "Unauthorize user.\n\nProgram terminated.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                        Application.Exit();
                    }
                }
            }
            else
            {
                _MsgBox.NotifyInterface("LOGIN", "The user name or password provided is incorrect.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
            }
        }

        public void GetMessage(object sender, Presentation.Presenter.ChangeEventArgs e)
        {
            if (e.Success == false)
            {
                MessageBox.Show(e.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                MessageBox.Show(e.Message, this.Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            isSuccess = e.Success;
        }

        #endregion

        #region Components Properties Events

        private void CenterControlInParent(Control ctrlToCenter)
        {
            ctrlToCenter.Left = ((ctrlToCenter.Parent.Width - ctrlToCenter.Width) / 2) + 300;
            ctrlToCenter.Top = ((ctrlToCenter.Parent.Height - ctrlToCenter.Height) / 2) + 50; 
        }

        private void txtPassword_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode.Equals(Keys.Enter))
            {
                this.Login();
            }
        }

        private void ButtonHitText(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            txtPassword.Text += ((ePOSOne.btnProduct.Button_WOC)control).Text;
        }

        private void ButtonKeyDown(ePOSOne.btnProduct.Button_WOC _control)
        {
            Control control = (Control)_control;
            ((ePOSOne.btnProduct.Button_WOC)control).ButtonColor = Color.FromArgb(255, 179, 36);
            ((ePOSOne.btnProduct.Button_WOC)control).TextColor = Color.White;
        }

        private void ButtonKeyUp(ePOSOne.btnProduct.Button_WOC _control)
        {
            Control control = (Control)_control;
            ((ePOSOne.btnProduct.Button_WOC)control).ButtonColor = Color.White;
            ((ePOSOne.btnProduct.Button_WOC)control).TextColor = Color.FromArgb(49, 49, 49);
        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            //if (System.Text.RegularExpressions.Regex.IsMatch(txtPassword.Text, "  ^ [0-9]"))
            //{
            //    txtPassword.Text = "";
            //}
        }

        private void txtPassword_KeyPress(object sender, KeyPressEventArgs e)
        {
            //if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            //{
            //    e.Handled = true;
            //}

            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnForgot_MouseHover(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            ((LabelX)control).ForeColor = Color.FromArgb(214, 137, 145);
        }

        private void btnForgot_MouseLeave(object sender, EventArgs e)
        {
            Control control = (Control)sender;
            ((LabelX)control).ForeColor = Color.White;
        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {
            try
            {
                _password = _tblUserList.Where(a => a.UserName == txtUserName.Text && a.RememberMe == true).Select(a => a.UserPassword).FirstOrDefault();
                //txtPassword.Text = _Encryption.Decrypt(_password);
            }
            catch
            {
            }
            finally
            {
            }
        }

        #endregion

        #region Interfaces
        public TblUser TblUser
        {
            get
            {
                return _tblUser;
            }
            set
            {
                _tblUser = value;
            }
        }

        public IList<TblUser> TblUserList
        {
            set { _tblUserList = value; }
        }

        public TblEmployee TblEmployee
        {
            get
            {
                return _tblEmployee;
            }
            set
            {
                _tblEmployee = value;
            }
        }
        #endregion

        private void btn_Minimize_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {  
            Application.Exit();
        }

        private void btn_Submit_MouseEnter(object sender, EventArgs e)
        {
            btn_Submit.ForeColor = Color.White;
        }

        private void btn_Submit_MouseLeave(object sender, EventArgs e)
        {
            btn_Submit.ForeColor = Color.Orange;
        }

        private void btn_Submit_Click(object sender, EventArgs e)
        {
            this.Login();
        }

        private void lbl_Remember_MouseClick(object sender, MouseEventArgs e)
        {
            switch (check_Remember.Checked)
            {
                case true: check_Remember.Checked = false; break;

                case false: check_Remember.Checked = true; break;
            }
        }
    }
}
