using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SPASv1.Domain.Models
{
    public class RefBranch
    {
        public RefBranch()
        {
            BranchCode = string.Empty;
            MotherBranchCode = string.Empty;
            TerritoryCode = string.Empty;
            RegionCode = string.Empty;
            Description = string.Empty;
            Address = string.Empty;
            ContactNo = string.Empty;
            FaxNo = string.Empty;
            Email = string.Empty;
            BranchClass = string.Empty;
            FundAmount = 0.00M;
            Active = false;
            AuditUser = string.Empty;
            AuditDate = DateTime.Now;
            UploadStat = false;
            EditUser = string.Empty;
            EditDate = DateTime.Now;
        }

        [StringLength(6)]
        [DisplayName("Branch Code")]
        public string BranchCode { get; set; }

        [StringLength(6)]
        public string MotherBranchCode { get; set; }

        [StringLength(15)]
        [DisplayName("Territory Code")]
        public string TerritoryCode { get; set; }

        [StringLength(15)]
        [DisplayName("Region Code")]
        public string RegionCode { get; set; }

        [StringLength(50)]
        public string Description { get; set; }

        [StringLength(150)]
        public string Address { get; set; }

        [StringLength(25)]
        public string ContactNo { get; set; }

        [StringLength(25)]
        public string FaxNo { get; set; }

        [StringLength(50)]
        public string Email { get; set; }

        [StringLength(2)]
        public string BranchClass { get; set; }

        [DataType(DataType.Currency)]
        public decimal FundAmount { get; set; }

        public bool Active { get; set; }

        [StringLength(25)]
        public string AuditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        public bool UploadStat { get; set; }

        [StringLength(25)]
        public string EditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

    }
}