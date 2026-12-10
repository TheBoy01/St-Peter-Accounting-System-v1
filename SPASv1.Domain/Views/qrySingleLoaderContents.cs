using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
    public class qrySingleLoaderContents
    {
        public string AccountCode { get; set; }

        public string AccountDesc { get; set; }

        public string Note { get; set; }

        public string DepartmentCode { get; set; }

        public string TerAccountCode { get; set; }

        public string DivAccountCode { get; set; }

        public decimal Debit { get; set; }

        public decimal Credit { get; set; }

    }
}
