using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
    public class qryGeneralLedger
    {
        public DateTime Date { get; set; }
        public String Reference { get; set; }
        public String Description { get; set; }
        public String AccountCode { get; set; }
        public String AccountTitle { get; set; }
        public Decimal Debit { get; set; }
        public Decimal Credit { get; set; }
    }
}
