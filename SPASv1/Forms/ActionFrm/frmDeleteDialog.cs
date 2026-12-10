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
    public partial class frmDeleteDialog : Form
    {
        public bool Result = false;
        public string _Job = string.Empty;

        public frmDeleteDialog(ref string NameToDelete, string Job)
        {
            InitializeComponent();
            lblItemToDelete.Text = NameToDelete;
            _Job = Job;
            lblJob.Text = Job.ToUpper().Trim();
            lblJob2.Text = Job.ToLower().Trim();
        }

        private void txtVendorID_TextChanged(object sender, EventArgs e)
        {
            if (txtConfirm.Text == _Job)
            {
                btnYes.Enabled = true;
            }
            else
            {
                btnYes.Enabled = false;
            }

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            Result = true;
            this.Close();
        }

        public bool _Result
        { 
            get
            {
                return Result;
            }
        }

        private void frmDeleteDialog_Load(object sender, EventArgs e)
        {
            this.Left = 0;
            this.Top = 300;
            int h = 170;
            int w = SystemInformation.VirtualScreen.Width;
            //int w = MainPanel.Width;
            this.ClientSize = new Size(w, h);


            //this.WindowState = FormWindowState.Maximized;
        }

        private void txtConfirm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (txtConfirm.Text == _Job)
                {
                    Result = true;
                    this.Close();
                }
                else
                {
                    return;
                }
            }
        }
     
    }
}
