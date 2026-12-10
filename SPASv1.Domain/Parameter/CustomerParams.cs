using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;

namespace SPASv1.Domain.Parameter
{
    public class CustomerParams
    {
        public TblCustomer tblCustomer { get; set; }

        public IList<TblCustomer> ListTblCustomer { get; set; }

        public IList<qryAccountCodes> ListRefDepartment { get; set; }
    }
}
