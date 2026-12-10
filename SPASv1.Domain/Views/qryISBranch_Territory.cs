using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryISBranch_Territory
    {
         [DisplayName("Territory")]
        public string TerritoryDesc { get; set; }

         [DisplayName("Territory Code")]
        public string TerritoryCode { get; set; }

    }
}
