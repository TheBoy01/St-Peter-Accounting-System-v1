using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetroPanelSlide.Panels;
using SPASv1.Forms.AP;
using SPASv1.Forms.AR;

namespace SPASv1.Panels
{
    public partial class pnlMaintenance : pnlSlider
    {
        private Form _owner;

        public pnlMaintenance(Form owner):base(owner)
        {
            InitializeComponent();

            _owner = owner;
            _owner.Text = this.Tag.ToString();
            //this.StyleManager.Update();
        }

        #region Events

        private void pnlMaintenance_Resize(object sender, EventArgs e)
        {
            pnl_MaintenanceModules.Location = new Point((this.Width / 2) - (pnl_MaintenanceModules.Width / 2), (this.Height / 2) - (pnl_MaintenanceModules.Height / 2));
        }
       
        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.swipe(false); 
        }

        private void btn_MNTNCModules_Click(object sender, EventArgs e)
        {
            pnlSlider _f = new pnlSlider(this._owner);
            Control _control = (Control)sender;

            switch (_control.Tag.ToString().ToUpper())
            {
                case "VENDOR": _f = new pnlVendor(this._owner); break;

                case "CUSTOMER": _f = new pnlCustomer(this._owner); break;

                case "BANK": _f = new pnlPLIBankMaintMainPanel(this._owner); break;

                case "CHEQUE": _f = new pnlChequeAssign(this._owner); break;

                case "COA": _f = new pnlCOA(this._owner); break;
            }

            ((Button)_control).Enabled = false;
            _f.Closed += _pnlone_Closed;
            _f.Shown += _pnlone_Shown;
            _f.swipe(true);
        }

        #endregion

        #region Control Properties

        void _pnlone_Shown(object sender, EventArgs e)
        {

        }

        void _pnlone_Closed(object sender, EventArgs e)
        {
            btn_MNTNCVendor.Enabled = true;
            btn_MNTNCCustomer.Enabled = true;
            btn_MNTNCBank.Enabled = true;
            btn_MNTNCCheque.Enabled = true;
            btn_MNTNCCOA.Enabled = true;
        }

        #endregion

        public void Show_Maintenance_NewTab()
        {
            this.NewTab();
            metroPanel2.Visible = false;
            btnbk1.Visible = false;
        }

    }
}
