using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MetroPanelSlide.Panels;
using SPASv1.Utilities;

namespace SPASv1.Forms.AP
{
    public partial class pnlTransmittalReport : pnlSlider
    {
        public pnlTransmittalReport(Form owner)
            : base(owner)
        {
            InitializeComponent();
            this.StyleManager.Update();
            MaterialSkinColorScheme.MaterialColorScheme();
        }

        private void btnbk1_Click(object sender, EventArgs e)
        {
            this.swipe(false);
        }

        private void btn_BDOSummaryLookUp_Click(object sender, EventArgs e)
        {

        }
    }
}
