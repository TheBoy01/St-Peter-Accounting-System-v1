using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel;

namespace SPASv1.Domain.Views
{
    public class qryISBranch_Division
    {
         [DisplayName("Division")]
        public string DivisionDesc { get; set; }

         [DisplayName("Division Code")]
        public string DivisionCode { get; set; }

    }
}
