using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmDeleteBox : Form
    {
        private InputDialogType _InputDialogType;

        public enum InputDialogType
        {
            Delete,
            Void,
            Post,
            Deny,
            Approve
        }

        public frmDeleteBox()
        {
            InitializeComponent();
            pic_Invalid.Visible = false;
        }

        public DialogResult ShowConfirmDialog(ref String Reference, InputDialogType inputDialogType)
        {
            _InputDialogType = inputDialogType;
            lbl_Question.Text = "Are you sure you want to " + _InputDialogType.ToString().ToLower() + "\n" + Reference + " ?\n\nPlease type " + _InputDialogType.ToString().ToUpper() + " to continue.";

            switch (_InputDialogType)
            {
                case InputDialogType.Void:
                case InputDialogType.Delete:
                case InputDialogType.Deny:

                    this.BackColor = Color.FromArgb(215, 45, 47);
                    lbl_Question.ForeColor = Color.FromArgb(215, 45, 47);
                    btn_Yes.BackColor = Color.FromArgb(215, 45, 47);
                    btn_Yes.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 75, 80);
                    btn_Yes.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 75, 80);
                    txt_Confirm.Style = MetroFramework.MetroColorStyle.Red;
                    break;

                case InputDialogType.Post:
                case InputDialogType.Approve:

                    this.BackColor = Color.FromArgb(69, 137, 176);
                    lbl_Question.ForeColor = Color.FromArgb(69, 137, 176);
                    btn_Yes.BackColor = Color.FromArgb(69, 137, 176);
                    btn_Yes.FlatAppearance.MouseOverBackColor = Color.FromArgb(173, 203, 227);
                    btn_Yes.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 203, 227);
                    txt_Confirm.Style = MetroFramework.MetroColorStyle.Blue;
                    break;
            }

            this.ShowDialog();
            return this.DialogResult;
        }

        public DialogResult ShowConfirmDialog(InputDialogType inputDialogType, String Message)
        {
            _InputDialogType = inputDialogType;
            lbl_Question.Text = Message + "\n\nPlease type " + _InputDialogType.ToString().ToUpper() + " to continue.";

            switch (_InputDialogType)
            {
                case InputDialogType.Void:
                case InputDialogType.Delete:
                case InputDialogType.Deny:

                    this.BackColor = Color.FromArgb(215, 45, 47);
                    lbl_Question.ForeColor = Color.FromArgb(215, 45, 47);
                    btn_Yes.BackColor = Color.FromArgb(215, 45, 47);
                    btn_Yes.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 75, 80);
                    btn_Yes.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 75, 80);
                    txt_Confirm.Style = MetroFramework.MetroColorStyle.Red;
                    break;

                case InputDialogType.Post:
                case InputDialogType.Approve:

                    this.BackColor = Color.FromArgb(69, 137, 176);
                    lbl_Question.ForeColor = Color.FromArgb(69, 137, 176);
                    btn_Yes.BackColor = Color.FromArgb(69, 137, 176);
                    btn_Yes.FlatAppearance.MouseOverBackColor = Color.FromArgb(173, 203, 227);
                    btn_Yes.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 203, 227);
                    txt_Confirm.Style = MetroFramework.MetroColorStyle.Blue;
                    break;
            }

            this.ShowDialog();
            return this.DialogResult;
        }

        private void txt_Confirm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                this.btn_Yes_Click(null, null);
            }
        }

        private void btn_Yes_Click(object sender, EventArgs e)
        {
            switch(txt_Confirm.Text == _InputDialogType.ToString().ToUpper())
            {
                case true:
                    txt_Confirm.Text = "";
                    this.DialogResult = System.Windows.Forms.DialogResult.Yes;
                    break;

                case false: pic_Invalid.Visible = true;
                    break;
            }
        }

        private void frmDeleteBox_VisibleChanged(object sender, EventArgs e)
        {
            txt_Confirm.Text = "";
            pic_Invalid.Visible = false;
        }
    }
}
