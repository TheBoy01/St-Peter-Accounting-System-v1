using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class RefProductionType
    {
        public RefProductionType()
        {
            ProdID = string.Empty;
            ProdDesc = string.Empty;
            Active = true;
            HasTaxSched = false;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }

        [Required]
        [StringLength(50)]
        public string ProdID { get; set; }

        [Required]
        [StringLength(100)]
        public string ProdDesc { get; set; }

        public bool Active { get; set; }

        public bool HasTaxSched { get; set; }

        [Required]
        [StringLength(50)]
        public string AuditUser { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        [Required]
        [StringLength(50)]
        public string EditUser { get; set; }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }
    }
}
