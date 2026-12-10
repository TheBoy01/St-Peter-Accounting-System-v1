using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Views
{
   public class qryCMDMCLI_Dtl
   {
       public qryCMDMCLI_Dtl()
       {
           BatchNo = string.Empty;
           lpano = string.Empty;
           Name = string.Empty;
           Orno = string.Empty;
           ORDate = DateTime.Now;
           ORAmt = 0.00M;
           TagType = string.Empty;
           Confirmed = 0;
           In_WTBKP = 0;
           AuditDate = DateTime.Now;
           AuditUser = string.Empty;
       }

       [StringLength(25)]
       public string BatchNo { get; set; }

       [StringLength(10)]
       public string lpano { get; set; }

       [StringLength(102)]
       public string Name { get; set; }

       [StringLength(20)]
       public string Orno { get; set; }

       [DataType(DataType.DateTime)]
       public DateTime ORDate { get; set; }

       [DataType(DataType.Currency)]
       public decimal ORAmt { get; set; }

       [StringLength(17)]
       public string TagType { get; set; }

       public int Confirmed { get; set; }

       public int In_WTBKP { get; set; }

       [DataType(DataType.DateTime)]
       public DateTime AuditDate { get; set; }

       [StringLength(25)]
       public string AuditUser { get; set; }

   }
}

