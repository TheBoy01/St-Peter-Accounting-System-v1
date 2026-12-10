using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Uploadingv5.Repository.Connection;
using SPASv1.Utilities;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmChangePass : Form
    {
        private frmMessageBox _MsgBox = new frmMessageBox();
        private Encryption _Encryption;

        public frmChangePass()
        {
            InitializeComponent();
            _Encryption = new Encryption();
        }

        public String getNewPass()
        {
            return txt_DesiredPass.Text;
        }

        private bool CanUpdatePassword()
        {
            if (String.IsNullOrWhiteSpace(txt_CurrentPass.Text) || String.IsNullOrWhiteSpace(txt_DesiredPass.Text) || String.IsNullOrWhiteSpace(txt_ConfirmPass.Text))
            {
                _MsgBox.NotifyInterface("UPDATE PASSWORD", "Please fill in password textfields.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_Encryption.Encrypt(txt_CurrentPass.Text) != GlobalVar.TblUser.UserPassword)
            {
                _MsgBox.NotifyInterface("UPDATE PASSWORD", "Current Password is not correct.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (txt_ConfirmPass.Text != txt_DesiredPass.Text)
            {
                _MsgBox.NotifyInterface("UPDATE PASSWORD", "Desired and Confirm Password does not match.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (txt_DesiredPass.Text.Length < 8)
            {
                _MsgBox.NotifyInterface("UPDATE PASSWORD", "Please enter atleast 8 characters.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (!txt_DesiredPass.Text.Any(char.IsUpper))
            {
                _MsgBox.NotifyInterface("UPDATE PASSWORD", "Password should contain atleast 1 UPPER CASE letter.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (!txt_DesiredPass.Text.Any(char.IsLower))
            {
                _MsgBox.NotifyInterface("UPDATE PASSWORD", "Password should contain atleast 1 LOWER CASE letter.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (!txt_DesiredPass.Text.Any(char.IsDigit))
            {
                _MsgBox.NotifyInterface("UPDATE PASSWORD", "Password should contain atleast 1 number.", frmMessageBox.NotifyInterfaceType.Error, frmMessageBox.NotifyInterfaceButton.OK);
                return false;
            }

            if (_MsgBox.NotifyInterface("UPDATE PASSWORD", "Are you sure you want to update your password ?", frmMessageBox.NotifyInterfaceType.Question, frmMessageBox.NotifyInterfaceButton.YesNo) == System.Windows.Forms.DialogResult.No)
            {
                return false;
            }

            return true;
        }

        private void btn_Update_Click(object sender, EventArgs e)
        {
            if (this.CanUpdatePassword())
            {
                this.DialogResult = System.Windows.Forms.DialogResult.OK;
            }
        }

        private void txtBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsLetterOrDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}
