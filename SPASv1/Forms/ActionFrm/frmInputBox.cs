using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using DevComponents.DotNetBar;
using MetroFramework;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmInputBox : DevComponents.DotNetBar.Metro.MetroForm
    {
        Control[,] Ctrls;
        Control[,] ReturnCtrls;

        public frmInputBox(string InputBoxlabel,ref Control[,] controls)
        {
            InitializeComponent();
            lblTitle.Text = string.Empty; 
            lblTitle.Text = InputBoxlabel;
            Ctrls = controls;
        } 

        private void frmInputBox_Load(object sender, EventArgs e)
        {
            Put_Controls();
        }

        public void Put_Controls()
        {
            pnlBody.AutoSize = true;
            //int Count = 1;
            int x = 0;
            int y = 13;
            int lx = 0;
            int ly = 16;

            for (int i = 0; i < Ctrls.GetLength(0); i++)
            {
                pnlBody.AutoSize = true;
                if (Ctrls[i, 0] is System.Windows.Forms.Label)
                {
                    Ctrls[i, 0].Location = new System.Drawing.Point(lx, ly);
                    Ctrls[i, 0].SendToBack();

                    pnlBody.Controls.Add(Ctrls[i, 0]);

                }

                if (Ctrls[i, 1] is MetroFramework.Controls.MetroTextBox)
                {
                    Ctrls[i, 1].BackColor = Color.White;
                    Ctrls[i, 1].Width = 400 - Ctrls[i, 0].Width;
                    Ctrls[i, 1].Height = 22;
                    Ctrls[i, 1].Location = new System.Drawing.Point(x + Ctrls[i, 0].Width, y);
                    Ctrls[i, 1].BringToFront();
                    //Count++;
                    pnlBody.Controls.Add(Ctrls[i, 1]);
                }
              
                y = y + 25;
                ly = ly + 25;
                SetMaximumSize();
            }
        }

        private void SetMaximumSize()
        {
            System.Drawing.Rectangle workingRectangle = Screen.GetWorkingArea(this);//Screen.PrimaryScreen.WorkingArea;

            int ScreenWidth = workingRectangle.Width;
            int ScreenHeight = workingRectangle.Height;
            //ScreenWidth = ScreenWidth - 100;
            //this.Size = new Size(ScreenWidth - (ScreenWidth / 3), this.Height);// = ScreenWidth - 100;
            this.Size = new Size(this.Width, this.Height);
        }


        public Control[,] Records
        {
            get { return Ctrls; }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            bool Close = false;

            for (int i = 0; i < Ctrls.GetLength(0); i++)
            {
                if (string.IsNullOrEmpty(Ctrls[i, 1].Text))
                {
                    MetroMessageBox.Show(this, "Incomplete", "Please fill all fields.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    Close = false;
                    //((MetroFramework.Controls.MetroTextBox)Ctrls)  
                    break;
                }
                else
                {
                    Close = true;
                }
            }

            if (Close)
            {
                this.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.Cancel; 
            this.Close();
        }

        public DialogResult ShowConfirmDialog()
        {
            //_InputDialogType = inputDialogType;
            //lbl_Question.Text = Message + "\n\nPlease type " + _InputDialogType.ToString().ToUpper() + " to continue.";

            //switch (_InputDialogType)
            //{
            //    case InputDialogType.Void:
            //    case InputDialogType.Delete:
            //    case InputDialogType.Deny:

            //        this.BackColor = Color.FromArgb(215, 45, 47);
            //        lbl_Question.ForeColor = Color.FromArgb(215, 45, 47);
            //        btn_Yes.BackColor = Color.FromArgb(215, 45, 47);
            //        btn_Yes.FlatAppearance.MouseOverBackColor = Color.FromArgb(239, 75, 80);
            //        btn_Yes.FlatAppearance.MouseDownBackColor = Color.FromArgb(239, 75, 80);
            //        txt_Confirm.Style = MetroFramework.MetroColorStyle.Red;
            //        break;

            //    case InputDialogType.Post:
            //    case InputDialogType.Approve:

            //        this.BackColor = Color.FromArgb(69, 137, 176);
            //        lbl_Question.ForeColor = Color.FromArgb(69, 137, 176);
            //        btn_Yes.BackColor = Color.FromArgb(69, 137, 176);
            //        btn_Yes.FlatAppearance.MouseOverBackColor = Color.FromArgb(173, 203, 227);
            //        btn_Yes.FlatAppearance.MouseDownBackColor = Color.FromArgb(173, 203, 227);
            //        txt_Confirm.Style = MetroFramework.MetroColorStyle.Blue;
            //        break;
            //}

            this.ShowDialog();
            return this.DialogResult;
        }

        private void btnOK_Click_1(object sender, EventArgs e)
        {
            this.DialogResult = System.Windows.Forms.DialogResult.OK;
        }

    }
}