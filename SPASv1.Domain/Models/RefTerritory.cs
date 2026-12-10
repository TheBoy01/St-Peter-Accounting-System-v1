using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class RefTerritory
    {
        public RefTerritory()
        {
            TerritoryCode = string.Empty;
            TerritoryDesc = string.Empty;
            TerritoryHead = string.Empty;
            Active = false;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }
        [StringLength(10)]
        public string TerritoryCode { get; set; }

        [StringLength(75)]
        public string TerritoryDesc { get; set; }

        [StringLength(225)]
        public string TerritoryHead { get; set; }

        public bool Active { get; set; }

        [StringLength(25)]
        public string AuditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        [StringLength(25)]
        public string EditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

    }
}
