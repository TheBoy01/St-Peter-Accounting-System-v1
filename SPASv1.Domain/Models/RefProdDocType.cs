using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class RefProdDocType
    {
        public RefProdDocType()
        {
            DocumentID = string.Empty;
            DocumentDesc = string.Empty;
            Active = false;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }

        [StringLength(50)]
        public string DocumentID { get; set; }

        [StringLength(50)]
        public string DocumentDesc { get; set; }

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
