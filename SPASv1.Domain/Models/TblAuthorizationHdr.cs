using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SPASv1.Domain.Models
{
    public class TblAuthorizationHdr
    {
        public TblAuthorizationHdr()
        {
            RefNo = string.Empty;
            SourceDoc = string.Empty; 
            IsAuthorized = false;
            AuthorizedDate = DateTime.Now;
            AuthorizedBy = string.Empty;
        }

        [Key]
        [DisplayName("Reference No")]
        [StringLength(25)]
        public string RefNo { get; set; }

        [StringLength(50)]
        public string SourceDoc { get; set; }
         
        public bool IsAuthorized { get; set; }


        [Required]
        [DisplayName("Approved On")]
        [DataType(DataType.DateTime)]
        public DateTime AuthorizedDate { get; set; }

        [Required]
        [DisplayName("Approved By")]
        [StringLength(25)]
        public string AuthorizedBy { get; set; }


    }
}
