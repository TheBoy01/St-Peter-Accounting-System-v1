using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
   public class TblCustomer
   {
       public TblCustomer()
       {
           CustomerID = string.Empty;
           Lastname = string.Empty;
           Firstname = string.Empty;
           Middlename = string.Empty;
           CompanyName = string.Empty;
           BranchCode = string.Empty;
           Active = false;
           AuditUser = string.Empty;
           AuditDate = DateTime.Now;
           EditUser = string.Empty;
           EditDate = DateTime.Now;
       }

       [StringLength(50)]
       public string CustomerID { get; set; }

       [StringLength(50)]
       public string Lastname { get; set; }

       [StringLength(50)]
       public string Firstname { get; set; }

       [StringLength(50)]
       public string Middlename { get; set; }

       [StringLength(250)]
       public string CompanyName { get; set; }

       [StringLength(50)]
       public string BranchCode { get; set; }

       public bool Active { get; set; }

       [StringLength(50)]
       public string AuditUser { get; set; }

       [DataType(DataType.DateTime)]
       public DateTime AuditDate { get; set; }

       [StringLength(50)]
       public string EditUser { get; set; }

       [DataType(DataType.DateTime)]
       public DateTime EditDate { get; set; }

   }
}

