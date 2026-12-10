using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryUnreconciledList
    {
        public string BankReconNo { get; set; }

        public string CheckNo { get; set; }

        public decimal Amount { get; set; }

        public string BranchDesc { get; set; }

        public string StatusDesc { get; set; }

        public string Status { get; set; }

        public DateTime DateUploaded { get; set; }

    }
}
