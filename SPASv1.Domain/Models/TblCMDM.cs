using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel;

namespace SPASv1.Domain.Models
{
    public class TblCMDM
    {
        public TblCMDM()
        {
            CMDMNo = string.Empty;
            CMDMType = string.Empty;
            TransactionDate = DateTime.Now;
            Reference = string.Empty;
            Remarks = string.Empty;
            AccountNo = string.Empty;
            EmpID = string.Empty;
            EmpName = string.Empty;
            TerritoryCode = string.Empty;
            RegionCode = string.Empty;
            BranchCode = string.Empty;
            AdvancesType = string.Empty;
            Settlement = string.Empty;
            Match = string.Empty;
            Amount = 0.00M;
            HandlingFee = 0.00M;
            Status = string.Empty;
            AuditDate = DateTime.Now;
            AuditUser = string.Empty;
            EditDate = DateTime.Now;
            EditUser = string.Empty;
        }

        [DisplayName("CMDM No.")]
        [StringLength(50)]
        public string CMDMNo { get; set; }

        [DisplayName("CMDM Type")]
        [StringLength(5)]
        public string CMDMType { get; set; }

        [DisplayName("Transaction Date")]
        [DataType(DataType.Date)]
        public DateTime TransactionDate { get; set; }

        [DisplayName("Reference No.")]
        [StringLength(50)]
        public string Reference { get; set; }

        [DisplayName("Remarks")]
        [StringLength(250)]
        public string Remarks { get; set; }

        [DisplayName("Account No.")]
        [StringLength(50)]
        public string AccountNo { get; set; }

        [DisplayName("Employee ID")]
        [StringLength(20)]
        public string EmpID { get; set; }

        [DisplayName("Employee Name")]
        [StringLength(200)]
        public string EmpName { get; set; }

        [DisplayName("Territory Code")]
        [StringLength(10)]
        public string TerritoryCode { get; set; }

        [DisplayName("Region Code")]
        [StringLength(10)]
        public string RegionCode { get; set; }

        [DisplayName("Branch Code")]
        [StringLength(10)]
        public string BranchCode { get; set; }

        [DisplayName("Advances Type")]
        [StringLength(50)]
        public string AdvancesType { get; set; }

        [DisplayName("Settlement")]
        [StringLength(50)]
        public string Settlement { get; set; }

        [DisplayName("Match")]
        [StringLength(50)]
        public string Match { get; set; }

        [DisplayName("Amount")]
        [DataType(DataType.Currency)]
        public decimal Amount { get; set; }

        [DisplayName("Handling Fee")]
        [DataType(DataType.Currency)]
        public decimal HandlingFee { get; set; }

        [DisplayName("Status")]
        [StringLength(10)]
        public string Status { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime AuditDate { get; set; }

        [StringLength(50)]
        public string AuditUser { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime EditDate { get; set; }

        [StringLength(50)]
        public string EditUser { get; set; }

    }
}
