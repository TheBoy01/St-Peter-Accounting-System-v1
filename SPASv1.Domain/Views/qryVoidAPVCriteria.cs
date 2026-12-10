using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.Views
{
   public class qryVoidAPVCriteria
    {
       public DateTime StartDate { get; set; }

       public DateTime EndDate { get; set; }

       public string ClassID { get; set; }

       public string UserName { get; set; }

       public string Status { get; set; }

    }
}
