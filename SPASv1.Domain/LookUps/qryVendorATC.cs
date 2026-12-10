using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
   public class qryVendorATC
    {

       public string ATCType { get; set; }

       public string ATC { get; set; }

       public string Description { get; set; }

       public bool IsDefaultATC { get; set; }

       public bool IsSubjToVAT { get; set; }

    }
}
