using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace SPASv1.Domain.Views
{
    public class qryRequestForm
    {
        public qryRequestForm()
        {
            RequestDate = DateTime.Now;
            RequesterName = string.Empty;
            DeptCode = string.Empty;
            RequestStatus = string.Empty;
            CheckName = string.Empty;
            VendorID = string.Empty;
            RequestType = 0;
            AmountDue = 0.00M;
            DueDate = DateTime.Now;
            Reference = string.Empty;
            Purpose = string.Empty;
            SelectedATC = string.Empty;
        }

        [Required]
        [DataType(DataType.DateTime)]
        public DateTime RequestDate { get; set; }

        [Required]
        [StringLength(75)]
        public string RequesterName { get; set; }

        [Required]
        [StringLength(10)]
        public string DeptCode { get; set; }

        [Required]
        [StringLength(5)]
        public string RequestStatus { get; set; }

        [Required]
        [StringLength(150)]
        public string CheckName { get; set; }

        [Required]
        [StringLength(150)]
        public string VendorID { get; set; }

        [Required]
        public int RequestType { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public decimal AmountDue { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime DueDate { get; set; }

        [Required]
        [StringLength(50)]
        public string Reference { get; set; }

        [Required]
        [StringLength(150)]
        public string Purpose { get; set; }

        public string SelectedATC { get; set; }

    }
}
