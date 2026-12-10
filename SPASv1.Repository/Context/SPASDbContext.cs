using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using SPASv1.Domain.Models;

namespace SPASv1.Repository.Context
{
    public class SPASDbContext :DbContext
    {
        public SPASDbContext()
        {
        }
        public DbSet<RefBank> RefBank { get; set; }
        public DbSet<TblUser> TblUser { get; set; }
        public DbSet<RefCompany> RefCompany { get; set; }
        public DbSet<TblEmployee> TblEmployee { get; set; }
        public DbSet<refZipcode> refZipcode { get; set; }
        public DbSet<TblPerson> TblPerson { get; set; }
        public DbSet<tblAsignatory> tblAsignatory { get; set; }
        public DbSet<tblAuthorizeUser> tblAuthorizeUser { get; set; }
        public DbSet<RefCompanyMain> RefCompanyMain { get; set; }

        public DbSet<TblCompanyAccess> TblCompanyAccess { get; set; }

        public DbSet<RefPREmailNotify> RefPREmailNotify { get; set; }
        public DbSet<TblDashboardAccess> TblDashboardAccess { get; set; }
        //public DbSet<TblChartOfAccounts> TblChartOfAccounts { get; set; }
        public DbSet<TblUserAccess> TblUserAccess { get; set; }

        protected override void OnModelCreating(DbModelBuilder dbmodelBuilder)
        {
            dbmodelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            dbmodelBuilder.Entity<TblDashboardAccess>().HasKey(t => new { t.EmpID });
            dbmodelBuilder.Entity<RefBank>().HasKey(t => new { t.BankCode });
            dbmodelBuilder.Entity<TblUser>().HasKey(t => new { t.EmpCode, t.UserName });
            dbmodelBuilder.Entity<RefCompany>().HasKey(t => new { t.CompanyCode });
            dbmodelBuilder.Entity<TblEmployee>().HasKey(t => new { t.EmpCode });
            dbmodelBuilder.Entity<refZipcode>().HasKey(t => new {t.ZIPUID});
            dbmodelBuilder.Entity<TblPerson>().HasKey(t => new { t.PersonName });
            dbmodelBuilder.Entity<tblAsignatory>().HasKey(t => new { t.EmpID, t.SuperiorEmpID });
            dbmodelBuilder.Entity<tblAuthorizeUser>().HasKey(t => new { t.EmpID });
            dbmodelBuilder.Entity<RefCompanyMain>().HasKey(t => new { t.CompanyCode }); 
            dbmodelBuilder.Entity<TblCompanyAccess>().HasKey(t => new { t.EmpCode });
            dbmodelBuilder.Entity<TblCompanyAccess>().HasKey(t => new { t.CompanyCode });
            dbmodelBuilder.Entity<RefPREmailNotify>().HasKey(t => new { t.EmpCode });
            dbmodelBuilder.Entity<TblUserAccess>().HasKey(t => new { t.EmpCode, t.CompanyCode, t.ModuleCode });
            //dbmodelBuilder.Entity<TblChartOfAccounts>().HasKey(t => new { t.AccountCode });
        }
    }
}
