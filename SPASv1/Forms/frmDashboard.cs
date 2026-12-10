using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using Transitions;
using SPASv1.Forms.AP;
using SPASv1.Utilities;
using SPASv1.Components;
using DevComponents.DotNetBar;
using SPASv1.Forms.AR;

namespace SPASv1.Forms
{
    public partial class frmDashboard : Form
    {
        private DialogResult _result;
        private Transition _trans;
        public frmDashboard()
        {
            InitializeComponent();
        }

        private void frmDashboard_Load(object sender, EventArgs e)
        {
            this.Height = this.Parent.Height - 5;
        }

        private void expandablePanel1_ExpandedChanged(object sender, DevComponents.DotNetBar.ExpandedChangeEventArgs e)
        {
            this.Width = expandablePanel1.Width;
            if (expandablePanel1.Expanded)
            {
                labelX1.Visible = true;
                panel1.Visible = false;
                lblTitle.Visible = true;
            }
            else
            {
                labelX1.Visible = false;
                lblTitle.Visible = false;
                panel1.Visible = true;
            }

            this.resizeCurrentWindow();
        }

        private void resizeCurrentWindow()
        {
            for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
            {
                if (Application.OpenForms[i].Name != "frmDashboard" && Application.OpenForms[i].Name != "frmParent")
                {
                    _trans = new Transition(new TransitionType_EaseInEaseOut(250));
                    Application.OpenForms[i].Left = expandablePanel1.Width;
                    Application.OpenForms[i].Top = 0;
                    if (!expandablePanel1.Expanded) { _trans.add(Application.OpenForms[i], "Width", Screen.PrimaryScreen.WorkingArea.Width - 55); }
                    else
                    { _trans.add(Application.OpenForms[i], "Width", Screen.PrimaryScreen.WorkingArea.Width - 167); }

                    _trans.run();
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            _result = MyMessageBox.ShowMessage("Are you sure you want to log out?", "Log Out", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (_result == System.Windows.Forms.DialogResult.Yes)
            {
                frmLogIn f = new frmLogIn();
                f.Show();
                for (int i = Application.OpenForms.Count - 1; i >= 0; i--)
                {
                    if (Application.OpenForms[i].Name != "frmLogIn")
                        Application.OpenForms[i].Hide();
                }
            }
        }

        private void panelEx6_Click(object sender, EventArgs e)
        {
            MyMessageBox.ShowMessage("Sample information message", "Information Message (template)", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void panelEx7_Click(object sender, EventArgs e)
        {
            frmRFP f = new frmRFP();
            f.MdiParent = this.MdiParent;
            Utility.ShowChildFrm(f);

            //frmRFP rfp;
            //rfp = frmRFP.Instance();
            //rfp.WindowState = FormWindowState.Normal;

            //this.ShowMdiChild(rfp);
        }

        private void panelEx5_Click(object sender, EventArgs e)
        {

        }

        private void panelEx8_Click(object sender, EventArgs e)
        {

            frmInvoice frmInvoice = new frmInvoice();
            frmInvoice.MdiParent = this.MdiParent;
            Utility.ShowChildFrm(frmInvoice);

            //frmInvoice invoice;
            //invoice = frmInvoice.Instance();
            //invoice.WindowState = FormWindowState.Normal;

            //this.ShowMdiChild(invoice);
        }

        private void panelEx9_Click(object sender, EventArgs e)
        {
            frmPayment _frmPayment = new frmPayment();
            _frmPayment.MdiParent = this.MdiParent;
            Utility.ShowChildFrm(_frmPayment);
        }

        private void panelEx10_Click(object sender, EventArgs e)
        {
            frmCOAMaintenance _frmCOAMaintenance = new frmCOAMaintenance();
            _frmCOAMaintenance.MdiParent = this.MdiParent;
            Utility.ShowChildFrm(_frmCOAMaintenance);
        }

        private void panelEx11_Click(object sender, EventArgs e)
        {
            frmPLIBankMaintenance _frmPLIBankMaintenance = new frmPLIBankMaintenance();
            _frmPLIBankMaintenance.MdiParent = this.MdiParent;
            Utility.ShowChildFrm(_frmPLIBankMaintenance);
        }

        private void expandablePanel3_ExpandedChanged(object sender, ExpandedChangeEventArgs e)
        {
            Control control = (Control)sender;

            if (((ExpandablePanel)control).Expanded)
            {
                ((ExpandablePanel)control).TitleStyle.BackColor1.Color = Color.FromArgb(255, 128, 0);
            }
            else
            {
                ((ExpandablePanel)control).TitleStyle.BackColor1.Color = Color.DimGray;
            }
        }

        private void panelEx15_Click(object sender, EventArgs e)
        {
            frmVendor _frmVendor = new frmVendor();
            _frmVendor.MdiParent = this.MdiParent;
            Utility.ShowChildFrm(_frmVendor);
        }

        private void panelEx12_Click(object sender, EventArgs e)
        {
            frmCheckCuttingReports _frmCheckCuttingReports = new frmCheckCuttingReports();
            _frmCheckCuttingReports.MdiParent = this.MdiParent;
            Utility.ShowChildFrm(_frmCheckCuttingReports);
        }

        private void panelEx13_Click(object sender, EventArgs e)
        {
            frmTransmittalReports _frmTransmittalReports = new frmTransmittalReports();
            _frmTransmittalReports.MdiParent = this.MdiParent;
            Utility.ShowChildFrm(_frmTransmittalReports);
        }

        private void panelEx14_Click(object sender, EventArgs e)
        {
            frmCollection f = new frmCollection();
            f.MdiParent = this.MdiParent;
            Utility.ShowChildFrm(f);
        }
    }
}
