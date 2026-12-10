using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class RefCMDMAdvancesType
    {
        public RefCMDMAdvancesType()
        {
            AdvancesType = string.Empty;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }

        [Required]
        [StringLength(50)]
        public string AdvancesType { get; set; }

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
