using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
    public class qryTerritoryCOALookUp
    {
        public string AccountCode { get; set; }

        public string TerritoryCode { get; set; }

        public string TerritoryDesc { get; set; }

        public string TerritoryHead { get; set; }

        public DateTime StartDate { get; set; }

        public DateTime EndDate { get; set; }
    }
}
