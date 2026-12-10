using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
   public class TblAttachment
   {
       public TblAttachment()
       {
           Reference = string.Empty;
           Filename = string.Empty;
       }

       [StringLength(50)]
       public string Reference { get; set; }

       [StringLength(50)]
       public string Filename { get; set; }

   }
}

