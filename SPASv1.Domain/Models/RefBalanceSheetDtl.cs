using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefBalanceSheetDtl
    {
        public string AccountCode { get; set; }

        public int GroupCode { get; set; }

        public int Idx { get; set; }

        public bool IsFP_HiddenDeduction { get; set; }
    }
}
