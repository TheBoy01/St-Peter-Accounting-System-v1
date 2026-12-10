using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qryAdviseSms
    {
        public string CheckNo { get; set; }

        public string Bank { get; set; }

        public string BankAcctNo { get; set; }

        public decimal Amount { get; set; }

        public string TypeOfPayout { get; set; }

        public string BranchDesc { get; set; }

        public int ROPSchedule { get; set; }

        public DateTime ReleaseDate {get; set;}

    }
}
