using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class RefCMDMType
    {
        public RefCMDMType()
        {
            CMDMTypeID = string.Empty;
            CMDMType = string.Empty;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }

        [Required]
        [StringLength(50)]
        public string CMDMTypeID { get; set; }

        [Required]
        [StringLength(50)]
        public string CMDMType { get; set; }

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