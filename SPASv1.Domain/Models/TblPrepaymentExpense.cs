using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SPASv1.Domain.Models
{
    public class TblPrepaymentExpense
    {
        [Required]
        public string APVNo { get; set; }

        [Required]
        [DisplayName("Prepayment Expense Account")]
        public string ExpenseAcctCode { get; set; }

        public string ExpenseAcctDesc { get; set; }

        [Required]
        [DisplayName("Prepayment Branch Account")]
        public string BranchAcctCode { get; set; }

        public string BranchAcctDesc { get; set; }
    }
}
