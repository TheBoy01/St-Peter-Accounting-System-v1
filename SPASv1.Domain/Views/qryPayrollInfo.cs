using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryPayrollInfo
    {
        [DisplayName("Payroll No.")]
        public string PayrollNo { get; set; }

        [DisplayName("Total Payroll Rows")]
        public int Payroll_TotalRows { get; set; }

        [DisplayName("Total Disbursement Amount")]
        public decimal PayrollDisbursementTotal { get; set; } 
    }
}
