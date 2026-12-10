using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Models;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblUserAccessRepository
    {
        StringBuilder sb;

        public TblUserAccessRepository()
        { 
            
        }

        public List<string> GetUserModuleListByEmpCode(string EmpCode, string CompanyCode)
        {
            sb = new StringBuilder();
            sb.Append("Select UPPER(ModuleCode) from TblUserAccess where EmpCode='"+EmpCode+"' and CompanyCode='" + CompanyCode +"'");

            using (var _context = new SPASDbContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public bool CanCreateAccessBy_Module_EmpCode(string ModuleCode, string Empcode, string CompanyCode)
        {
            using (SPASDbContext db = new SPASDbContext())
            {
               return db.TblUserAccess.Any(a => a.Create == true && a.EmpCode == Empcode && a.CompanyCode == CompanyCode && (a.ModuleCode.ToUpper() == ModuleCode || a.ModuleCode.ToUpper() == "ALL"));
            }
        }

        public bool CanUpdateAccessBy_Module_EmpCode(string ModuleCode, string Empcode, string CompanyCode)
        {
            using (SPASDbContext db = new SPASDbContext())
            {
                return db.TblUserAccess.Any(a => a.Update == true && a.EmpCode == Empcode && a.CompanyCode == CompanyCode && (a.ModuleCode.ToUpper() == ModuleCode || a.ModuleCode.ToUpper() == "ALL"));
            }
        }

        public bool CanDeleteAccessBy_Module_EmpCode(string ModuleCode, string Empcode, string CompanyCode)
        {
            using (SPASDbContext db = new SPASDbContext())
            {
                return db.TblUserAccess.Any(a => a.Delete == true && a.EmpCode == Empcode && a.CompanyCode == CompanyCode && (a.ModuleCode.ToUpper() == ModuleCode || a.ModuleCode.ToUpper() == "ALL"));
            }
        }

        public bool CheckPostingAccessBy_Module_EmpCode(string ModuleCode, string Empcode, string CompanyCode)
        {
            sb = new StringBuilder();
            sb.Append("SELECT Post FROM TblUserAccess WHERE (ModuleCode='" + ModuleCode + "' OR ModuleCode='ALL') AND EmpCode='" + Empcode + "' AND CompanyCode = '" + CompanyCode + "'");

            using (var _context = new SPASDbContext())
            {
                return _context.Database.SqlQuery<bool>(sb.ToString()).FirstOrDefault();
            }
        }

        public bool CheckVoidingAccessBy_Module_EmpCode(string ModuleCode, string Empcode, string CompanyCode)
        {
            sb = new StringBuilder();
            sb.Append("select Void from TblUserAccess where (UPPER(ModuleCode)=UPPER('" + ModuleCode + "') or ModuleCode='ALL') AND EmpCode='" + Empcode + "' AND CompanyCode = '" + CompanyCode + "'");

            using (var _context = new SPASDbContext())
            {
                return _context.Database.SqlQuery<bool>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
