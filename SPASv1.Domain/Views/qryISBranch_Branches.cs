using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryISBranch_Branches
    {
         [DisplayName("Branch")]
        public string BranchDesc { get; set; }

        public string BranchAcctCode { get; set; }


    }
}
