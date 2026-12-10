using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class RefDepartment
    {
        public RefDepartment()
        {
            DeptCode = string.Empty;
            DeptDesc = string.Empty;
            MotherDeptCode = string.Empty;
            DivisionCode = string.Empty;
            DeptHead = string.Empty;
            Active = false;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }
        [StringLength(10)]
        public string DeptCode { get; set; }

        [StringLength(50)]
        public string DeptDesc { get; set; }

        [StringLength(10)]
        public string MotherDeptCode { get; set; }

        [StringLength(10)]
        public string DivisionCode { get; set; }

        [StringLength(225)]
        public string DeptHead { get; set; }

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
