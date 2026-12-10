using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SPASv1.Domain.LookUps
{
   public class qryVendorBankAccount
    {
       public string BankName { get; set; }

       public string VendorBankID { get; set; }

       public string BankCode { get; set; }

       public string AccountType { get; set; }

       public string AccountNo { get; set; }

       public bool IsDefaultBank { get; set; }

    }
}
