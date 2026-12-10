using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
    public class qryCOALookUp
    {
        public string AccountCode { get; set; }

        public string AccountDesc { get; set; }

        public string Type { get; set; }

        public string Category { get; set; }

        public string NormalBalance { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }

    }
}
