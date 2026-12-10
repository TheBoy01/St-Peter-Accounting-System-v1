using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Models
{
    public class RefaccountingDate
    {
        public string TrxDateName { get; set; }

        public int Hierarchy { get; set; }

        public string StartDate { get; set; }

        public string EndDate { get; set; }

    }
}
