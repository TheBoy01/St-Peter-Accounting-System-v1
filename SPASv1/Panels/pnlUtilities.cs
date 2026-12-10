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

namespace SPASv1.Panels
{
    public partial class pnlUtilities : pnlSlider
    {
        private Form _owner;
        public pnlUtilities(Form owner)
            : base(owner)
        {
            _owner = owner;
            InitializeComponent();
            this.StyleManager.Update();
        }

        private void pnlUtilities_Load(object sender, EventArgs e)
        {

            //RFPMetroTabControl.SelectedIndex = 0;
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.swipe(false);
        }

        //private void VendorTile_Click(object sender, EventArgs e)
        //{
        //    pnlVendor f = new pnlVendor(this._owner);
        //    f.swipe(true);
        //}

        //private void COAMaintenanceTile_Click(object sender, EventArgs e)
        //{
        //    pnlCOA f = new pnlCOA(this._owner);
        //    f.swipe(true);
        //}

        #region Control Properties

        void _pnlone_Shown(object sender, EventArgs e)
        {

        }

        void _pnlone_Closed(object sender, EventArgs e)
        {
            btnMod1.Enabled = true;
            btnMod2.Enabled = true;
        }

        private void disableModule(MetroFramework.Controls.MetroTile button, pnlSlider panel)
        {
            button.Enabled = false;
            panel.Closed += _pnlone_Closed;
            panel.Shown += _pnlone_Shown;
            panel.swipe(true);
        }

        private void moduleClickEvent(object sender, MouseEventArgs e)
        {
            pnlSlider _f = new pnlSlider(this._owner);
            Control _control = (Control)sender;
                switch (((MetroFramework.Controls.MetroTile)_control).Name)
                {
                    case "btnMod1": _f = new pnlChequeAssign(this._owner);
                        break;
                    case "btnMod2": //_f = new pnlCOA(this._owner);
                        break;
                    case "btnMod3": //_f = new pnlVendor(this._owner);
                        break;
                    case "btnMod4": // _f = new pnlCOA(this._owner);
                        break;

                    default:
                        break;
                }
                this.disableModule(((MetroFramework.Controls.MetroTile)_control), _f);
        }
        #endregion

        private void btnMod2_Click(object sender, EventArgs e)
        {

        }

        private void btnMod1_Click(object sender, EventArgs e)
        {

        }
    }
}
