using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Repositories;
using System.Data.Entity;
using SPASv1.Domain.Views;
using SPASv1.Repository.Repository;


namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefOutsideServerRepository
    {

        #region Private Member Variables 

        StringBuilder sb;
        private DBContext _compContext;

        #endregion


        public string CheckBranchInPickUpBranches(string _BranchCode)
        {
            sb = new StringBuilder();
            sb.Append("Select BranchCode from SPLPIS2.SPISv5.dbo.vw_rebranch_Rop_notice_check where BranchCode='" + _BranchCode + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
         

        public string GetVendorDetailsEPPS(string VendorCode)
        {
            sb = new StringBuilder();
            sb.Append("select PaymentMethod From SPASv2.[dbo].[qryVendorDetails] where VendorCode='" + VendorCode + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
