using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetroFramework;
using SPASv1.Forms.ActionFrm;

namespace SPASv1.Forms.AR
{
    public partial class frmLoading : Form
    {
        private Control _owner;
        private frmMessageBox _MsgBox = new frmMessageBox();

        public frmLoading(Control owner)
        {
            InitializeComponent();
            _owner = owner;
        }

        private void frmLoading_Load(object sender, EventArgs e)
        {
            _owner.Enabled = false;
            this.ActiveControl = lbl_Loading;
            LoadingProgress.IsRunning = true;
        }

        public void LoadingUpdate(int _LoadingValue, String _LoadingMessage)
        {
            lbl_Loading.Text = _LoadingMessage;

            if (_LoadingValue >= 100)
            {
                try
                {
                    _owner.Enabled = true;
                    this.Close();
                }
                catch (Exception e)
                {
                    _MsgBox.NotifyInterface("Date Error", "Due Date should be greater than date today.",
                frmMessageBox.NotifyInterfaceType.Error,
                frmMessageBox.NotifyInterfaceButton.OK);
                    this.Close();
                }
               
            }
        }

        private void frmLoading_FormClosed(object sender, FormClosedEventArgs e)
        {
            _owner.Enabled = true;
        }

    }
}
