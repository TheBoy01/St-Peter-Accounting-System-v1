using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class RefDivision
    {
        public RefDivision()
        {
            DivisionCode = string.Empty;
            DivisionDesc = string.Empty;
            TerritoryCode = string.Empty;
            DivisionHead = string.Empty;
            Active = false;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }
        [StringLength(10)]
        public string DivisionCode { get; set; }

        [StringLength(75)]
        public string DivisionDesc { get; set; }

        [StringLength(10)]
        public string TerritoryCode { get; set; }

        [StringLength(225)]
        public string DivisionHead { get; set; }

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
