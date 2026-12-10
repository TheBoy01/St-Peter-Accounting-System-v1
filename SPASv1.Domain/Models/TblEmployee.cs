using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Models
{
    public class TblEmployee
    {
        public TblEmployee()
        {
            EmpCode = string.Empty;
            DeptCode = string.Empty;
            LastName = string.Empty;
            FirstName = string.Empty;
            MiddleName = string.Empty;
            PosCode = string.Empty;
            MobileNo = string.Empty;
            EmailAdd = string.Empty;
            Active = false;
            Audituser = string.Empty;
            AuditDate = DateTime.Now;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }
        [StringLength(25)]
        public string EmpCode { get; set; }

        [StringLength(10)]
        public string DeptCode { get; set; }

        [StringLength(75)]
        public string LastName { get; set; }

        [StringLength(75)]
        public string FirstName { get; set; }

        [StringLength(75)]
        public string MiddleName { get; set; }

        [StringLength(6)]
        public string PosCode { get; set; }

        [StringLength(25)]
        public string MobileNo { get; set; }

        [StringLength(50)]
        public string EmailAdd { get; set; }

        public bool Active { get; set; }

        [StringLength(25)]
        public string Audituser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        [StringLength(25)]
        public string EditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

    }
}
