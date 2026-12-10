using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using SPASv1.Reports;
using CrystalDecisions.Shared;
using SPASv1.Utilities;
using SPASv1.Domain.Models;

namespace SPASv1.Forms.ActionFrm
{
    public partial class frmPopReportVw : Form
    {
        public frmPopReportVw()
        {
            InitializeComponent();
        }

        public void SOAReport(String EmpName, IList<TblCMDM> DataSource)
        {
            rptSOA _report = new rptSOA();
            _report.SetDataSource(DataSource);
            _report.SetParameterValue("P_EmpName", EmpName);
            _report.SetParameterValue("P_Username", GlobalVar.TblEmployee.FirstName + " " + GlobalVar.TblEmployee.LastName);

            crystalReportViewer1.ReportSource = _report;
            crystalReportViewer1.Refresh();
        }

        private void frmPopReportVw_Load(object sender, EventArgs e)
        {

        }
    }
}
