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
using SPASv1.Forms.ReportsPanel;

namespace SPASv1.Panels
{
    public partial class pnlReports : pnlSlider
    {
        private Form _owner;
        public pnlReports(Form owner)
            : base(owner)
        {
            InitializeComponent();
            _owner = owner;
            _owner.Text = this.Tag.ToString();
            this.StyleManager.Update(); 
        }

        #region Events

        private void btnbk_Click(object sender, EventArgs e)
        {
            this.swipe(false);
        }

        private void btnModule_Click(object sender, EventArgs e)
        {
            pnlSlider _f = new pnlSlider(this._owner);

            switch (((Button)sender).Tag.ToString().ToUpper())
            {
                case "CHEQUE": _f = new pnlCheckCuttingReport(this._owner); break;

                case "BIR": _f = new pnlBIRReports(this._owner); break;

                case "TRANSMITTAL": _f = new pnlTransmittalReport(this._owner); break;

                case "ADVANCES": _f = new pnlAdvancesReport(this._owner); break;

                case "TF": _f = new pnlTFWithdrawalReport(this._owner); break;

                case "GL": _f = new pnlGL(this._owner); break;

                default: break;
            }

            ((Button)sender).Enabled = false;
            _f.Closed += _pnlone_Closed;
            _f.Shown += _pnlone_Shown;
            _f.swipe(true);
        }

        private void pnlReports_Resize(object sender, EventArgs e)
        {
            panel1.Location = new Point((this.Width / 2) - (panel1.Width / 2), (this.Height / 2) - (panel1.Height / 2));
        }

        #endregion

        #region Control Properties

        void _pnlone_Shown(object sender, EventArgs e)
        {

        }

        void _pnlone_Closed(object sender, EventArgs e)
        {
            //btn_CheckCutting.Enabled = true;
            btn_BIR.Enabled = true;
            //btn_Transmittal.Enabled = true;
            btn_Advances.Enabled = true;
            btn_TF.Enabled = true;
            btn_GL.Enabled = true;
        }

        #endregion

    }
}
