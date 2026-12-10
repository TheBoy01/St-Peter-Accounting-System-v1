using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.Views;
using System.Data;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefBranchRepository
    {
        private StringBuilder sb;

        public RefBranchRepository()
        {
        }

        public IList<RefBranch> GetBranch()
        {
            sb = new StringBuilder();
            sb.Append("SELECT * FROM [RefBranch]");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<RefBranch>(sb.ToString()).ToList();
            }
        }

        public IList<qryAccountCodes> GetAccountCodes()
        {
            sb = new StringBuilder();
            sb.Append("SELECT * FROM vw_AccountCode");
            
            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryAccountCodes>(sb.ToString()).ToList();
            }
        }

        public string GetBranchDescByBranchCode(string BranchCode)
        {
            sb = new StringBuilder();
            sb.Append("SELECT Description from Refbranch where BranchCode='" + BranchCode +"' ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetBranchAddressByBranchCode(string BranchCode)
        {
            sb = new StringBuilder();
            sb.Append("SELECT ISNULL(Address,' ') as [Address] from Refbranch where BranchCode='" + BranchCode + "' ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetContactNoByBranchCode(string BranchCode)
        {
            sb = new StringBuilder();
            sb.Append("select ContactNo From RefBranch where ContactNo != '' and Len(ContactNo) > 4 and BranchCode='" + BranchCode + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetTerritoryByBranchCode(string BranchCode)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 TerritoryCode from RefBranch where BranchCode='" + BranchCode + "' and Active=1");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        } 
     
    }
}
