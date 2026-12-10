using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefAPDeductionList
    {
        public string AccountCode { get; set; }

        public string AccountDesc { get; set; }

        public string ClassID { get; set; }

        public bool IsForDeduction { get; set; }

    }
}
