using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryPostedJV
    {
        [DisplayName("JV No")]
        public String JVNo { get; set; }

        [DisplayName("JV Date")]
        public DateTime JVDate { get; set; }

        [DisplayName("COA Code")]
        public String AccountCode { get; set; }

        [DisplayName("Chart of Account")]
        public String AccountDesc { get; set; }

        [DisplayName("Territory / Region")]
        public String Territory { get; set; }

        [DisplayName("Branch")]
        public String Branch { get; set; }

        [DisplayName("Debit")]
        public Decimal Debit { get; set; }

        [DisplayName("Credit")]
        public Decimal Credit { get; set; }
    }
}
