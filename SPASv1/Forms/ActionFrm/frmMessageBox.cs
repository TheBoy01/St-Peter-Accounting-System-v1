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
    public partial class frmMessageBox : Form
    {
        public frmMessageBox()
        {
            InitializeComponent();
        }

        public enum NotifyInterfaceType
        {
            Information,
            Question,
            Warning,
            Error
        }

        public enum NotifyInterfaceButton
        {
            OK,
            YesNo
        }

        public DialogResult NotifyInterface(String Title, String Message, NotifyInterfaceType notifyInterfaceType, NotifyInterfaceButton notifyInterfaceButton)
        {
            lbl_Title.Text = Title;
            lbl_Message.Text = Message;

            switch (notifyInterfaceType)
            {
                case NotifyInterfaceType.Information: this.InformationMessage(notifyInterfaceButton);
                    break;

                case NotifyInterfaceType.Warning: this.WarningMessage(notifyInterfaceButton);
                    break;

                case NotifyInterfaceType.Question: this.QuestionMessage(notifyInterfaceButton);
                    break;

                case NotifyInterfaceType.Error: this.ErrorMessage(notifyInterfaceButton);
                    break;
            }

            this.ShowDialog();
            return this.DialogResult;
        }

        private void InformationMessage(NotifyInterfaceButton _NotifyInterfaceButton)
        {
            lbl_Title.ForeColor = Color.FromArgb(69, 137, 176);
            this.BackColor = Color.FromArgb(69, 137, 176);
            this.CheckButtons(_NotifyInterfaceButton, new Color[2] { Color.FromArgb(69, 137, 176), Color.FromArgb(173, 203, 227) });
        }

        private void WarningMessage(NotifyInterfaceButton _NotifyInterfaceButton)
        {
            lbl_Title.ForeColor = Color.FromArgb(251, 192, 45);
            this.BackColor = Color.FromArgb(251, 192, 45);
            this.CheckButtons(_NotifyInterfaceButton, new Color[2] { Color.FromArgb(251, 192, 45), Color.FromArgb(253, 216, 53) });
        }

        private void QuestionMessage(NotifyInterfaceButton _NotifyInterfaceButton)
        {
            lbl_Title.ForeColor = Color.FromArgb(39, 184, 177);
            this.BackColor = Color.FromArgb(39, 184, 177);
            this.CheckButtons(_NotifyInterfaceButton, new Color[2] { Color.FromArgb(39, 184, 177), Color.FromArgb(62, 218, 202) });
        }

        private void ErrorMessage(NotifyInterfaceButton _NotifyInterfaceButton)
        {
            lbl_Title.ForeColor = Color.FromArgb(215, 45, 47);
            this.BackColor = Color.FromArgb(215, 45, 47);
            this.CheckButtons(_NotifyInterfaceButton, new Color[2] { Color.FromArgb(215, 45, 47), Color.FromArgb(239, 75, 80) });
        }

        private void CheckButtons(NotifyInterfaceButton _NotifyInterfaceButton, Color[] FlatColor)
        {
            switch (_NotifyInterfaceButton)
            {
                case NotifyInterfaceButton.OK:

                    btn_Yes.Visible = true;
                    btn_Yes.Text = "OK";
                    btn_Yes.DialogResult = System.Windows.Forms.DialogResult.OK;
                    btn_Yes.BackColor = FlatColor[0];
                    btn_Yes.FlatAppearance.MouseOverBackColor = FlatColor[1];
                    btn_Yes.FlatAppearance.MouseDownBackColor = FlatColor[1];

                    btn_No.Visible = false;
                    break;

                case NotifyInterfaceButton.YesNo:
                    
                    btn_Yes.Visible = true;
                    btn_Yes.Text = "YES";
                    btn_Yes.DialogResult = System.Windows.Forms.DialogResult.Yes;                    
                    btn_Yes.BackColor = FlatColor[0];
                    btn_Yes.FlatAppearance.MouseOverBackColor = FlatColor[1];
                    btn_Yes.FlatAppearance.MouseDownBackColor = FlatColor[1];

                    btn_No.Visible = true;
                    btn_No.Text = "NO";
                    btn_No.DialogResult = System.Windows.Forms.DialogResult.No;
                    btn_No.BackColor = Color.FromArgb(176, 182, 198);
                    btn_No.FlatAppearance.MouseOverBackColor = Color.FromArgb(187, 192, 206);
                    btn_No.FlatAppearance.MouseDownBackColor = Color.FromArgb(187, 192, 206);
                    break;
            }
        }
    }
}
