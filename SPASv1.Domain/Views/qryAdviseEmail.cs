using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryAdviseEmail
    {

        public string RefNo { get; set; }

        public string Payee { get; set; }

        public string AccountNo { get; set; }

        public decimal Amount { get; set; }

        public string Bank { get; set; }

        public string TrxDate { get; set; }

        public string TypeOfPayout { get; set; }

        public string BranchDesc { get; set; }

        public string BranchAddress { get; set; }
        public string BranchContactNo { get; set; }

        public string BranchManager { get; set; }
        public string LPANo { get; set; }
        public string Email { get; set; }
        public string MobileNo { get; set; }
        public string CheckNo { get; set; }
        public string ROPNo { get; set; }

    }
}
