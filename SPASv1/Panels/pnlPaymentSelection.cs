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
    public partial class pnlPaymentSelection : pnlSlider
    {
        private Form _owner;

        public pnlPaymentSelection(Form owner)
            : base(owner)
        {
            InitializeComponent();
            _owner = owner;
            _owner.Text = this.Tag.ToString();
            this.StyleManager.Update();
        }

        #region Events

        private void pnlPaymentSelection_Resize(object sender, EventArgs e)
        {
            pnl_PaymentSelectionModule.Location = new Point((this.Width / 2) - (pnl_PaymentSelectionModule.Width / 2), (this.Height / 2) - (pnl_PaymentSelectionModule.Height / 2));
        }

        private void btnbk_Click(object sender, EventArgs e)
        {
            this.swipe(false); 
        }

        private void btn_PYSLCTModules_Click(object sender, EventArgs e)
        {
            pnlSlider _f = new pnlSlider(this._owner);
            Control _control = (Control)sender;

            switch (_control.Tag.ToString().ToUpper())
            {
                case "PDC": _f = new pnlPDC(this._owner); break;

                case "PAYMENT": _f = new pnlPayment(this._owner); break;

                case "POSTING": _f = new pnlPaymentMaintenance(this._owner); break;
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
            btn_PYSLCTPDC.Enabled = true;
            btn_PYSLCTPayment.Enabled = true;
            btn_PYSLCTPYMaintenance.Enabled = true;
        }

        #endregion

    }
}
