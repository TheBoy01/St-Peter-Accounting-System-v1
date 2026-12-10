using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models; 
using SPASv1.Repository.Context;
using System.Data.Entity.Validation; 
using System.Data;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.LookUps;
using SPASv1.Domain.Views;
using SPASv1.Repository.Utility;

namespace SPASv1.Repository.Repository
{
    public class TblChartOfAccountsDepartmentRepository : IRepository<TblChartOfAccountsDepartment>
    {

        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblChartOfAccountsDepartment> _AbstractRepository;
        StringBuilder sb;
        private MSExcelDBManager _Connection;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public TblChartOfAccountsDepartmentRepository()
        {
            _AbstractRepository = new AbstractRepository<TblChartOfAccountsDepartment>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public DataTable DepartmentFromExcel(String SourceFile)
        {
            _Connection = new MSExcelDBManager(SourceFile);
            sb = new StringBuilder();
            sb.Append("SELECT * FROM [COA Department$] WHERE [Account Code] IS NOT NULL");

            return _Connection.FetchData(sb);
        }

        public Boolean CanDeleteDepartment(String AccountCode)
        {
            sb = new StringBuilder();
            sb.Append("SELECT dbo.[canDeleteDepartment]('" + AccountCode + "')");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<Boolean>(sb.ToString()).FirstOrDefault();
            }
        }

        public void Create(TblChartOfAccountsDepartment entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public void Update(TblChartOfAccountsDepartment entityNewVal)
        {
            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        public void Delete(TblChartOfAccountsDepartment entity)
        {
            using (DBContext db = new DBContext())
            {
                _AbstractRepository.Delete(entity.AccountCode);
                //db.Database.ExecuteSqlCommand("DELETE FROM TblChartOfAccountsDepartment WHERE AccountCode = '" + entity.AccountCode + "' AND DeptCode = '" + entity.DeptCode + "'");
            }
        }

        //public void Delete(object PrimaryKey, object PrimaryKey2)
        //{
        //    _AbstractRepository.DeleteByComposite(PrimaryKey, PrimaryKey2);
        //}

        //public void Delete(object PrimaryKey, object PrimaryKey2, object PrimaryKey3)
        //{
        //    _AbstractRepository.DeleteByComposite(PrimaryKey, PrimaryKey2, PrimaryKey3);
        //}

        #endregion

        #region Public Functions

        public TblChartOfAccountsDepartment GetDepartmentByCode(TblChartOfAccountsDepartment entity)
        {
            using (DBContext db = new DBContext())
            {
                return db.TblChartOfAccountsDepartment.Where(a => a.AccountCode == entity.AccountCode && a.DeptCode == entity.DeptCode).FirstOrDefault();
            }
        }

        public TblChartOfAccountsDepartment Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<TblChartOfAccountsDepartment> ChartOfAccountsDepartmentList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from TblChartOfAccountsDepartment");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblChartOfAccountsDepartment>(sb.ToString()).ToList();
            }
        }

        public IList<qryCOADepartmentLookUp> SearchCOADepartment(qryCOADepartment qryCOADepartment)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from TblChartOfAccountsDepartment where AccountCode like '%" + qryCOADepartment.AccountCode + "%' and DivisionCode like '" + qryCOADepartment.DivisionCode + "%' and DeptCode like '" + qryCOADepartment.DeptCode + "%' and DeptDesc like '" + qryCOADepartment.DeptDesc + "%'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryCOADepartmentLookUp>(sb.ToString()).ToList();
            }
        }

        public IList<TblChartOfAccountsDepartment> GetCOADepartmentList()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from TblChartOfAccountsDepartment");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblChartOfAccountsDepartment>(sb.ToString()).ToList();
            }
        }

        #endregion

        public IList<TblChartOfAccountsDepartment> ReadRefDepartments()
        {
            using (_compContext = new DBContext())
            {
                var qry = _compContext.Database.SqlQuery<TblChartOfAccountsDepartment>("select * from TblChartOfAccountsDepartment").ToList();
                return qry;
            }
        }

        public qryAccountCodesByAccountDept GetCOAInvoiceDtlbyDeptCode(string _DeptCode)
        {
            sb = new StringBuilder();

            sb.Append("Exec sp_GetAccountCodesByDeptCode '" + _DeptCode + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryAccountCodesByAccountDept>(sb.ToString()).FirstOrDefault();
            }
        } 


        public qryAccountCodesByAccountDept GetCOAInvoiceDtlbyRefNo(string _RefNo)
        {
            sb = new StringBuilder();

            sb.Append("Exec sp_GetAccountCodesByRefNo '" + _RefNo + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryAccountCodesByAccountDept>(sb.ToString()).FirstOrDefault();
            }
        } 

        public string CheckAccountCode(string AccountCode,string AccountDesc)
        {
            sb = new StringBuilder();

            sb.Append("Select AccountCode from TblChartOfAccounts where AccountCode='" + AccountCode + "' and AccountDesc='" + AccountDesc + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

      
        public string CheckAccountDeptCode(string DeptCode)
        {
            sb = new StringBuilder();

            //sb.Append("sp_GetAccountCodesByDeptCode '" + DeptCode + "'");

            sb.Append("select ");
            sb.Append("a.DeptCode ");
            sb.Append("from TblChartOfAccountsDepartment a ");
            sb.Append("INNER JOIN  ");
            sb.Append("TblChartOfAccountsDivision b ON a.DivisionCode = b.DivisionCode ");
            sb.Append("INNER JOIN  ");
            sb.Append("tblChartOfAccountsTerritory c ON b.TerritoryCode = c.TerritoryCode ");
            sb.Append("where a.DeptCode='"+DeptCode+"'");
            sb.Append("and a.StartDate <=  CAST(CURRENT_TIMESTAMP AS DATE) and a.EndDate >= CAST(CURRENT_TIMESTAMP AS DATE) ");
            sb.Append("and b.StartDate <= CAST(CURRENT_TIMESTAMP AS DATE) and b.EndDate >= CAST(CURRENT_TIMESTAMP AS DATE) ");
            sb.Append("and c.StartDate <= CAST(CURRENT_TIMESTAMP AS DATE) and c.EndDate >= CAST(CURRENT_TIMESTAMP AS DATE) ");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public qryAccountCodesByAccountDept GetCOAInvoiceDtlbyInvoiceNo(string _invoiceNo)
        {
            sb = new StringBuilder();

            sb.Append("select top 1 TerritoryCode as [TerAccountCode],DivisionCode as [DivAccountCode],DepartmentCode as [DeptAccountCode] from tblinvoicedtl where InvoiceNo = '" + _invoiceNo + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryAccountCodesByAccountDept>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryDeptSegment> LookUpSegment(string Department)
        {
            sb = new StringBuilder();

            sb.Append("Select Dept.DeptCode, Dept.DeptDesc, Div.DivisionCode as [DivCode], Div.DivisionDesc as [DivDesc], Ter.TerritoryCode as [TerCode], Ter.TerritoryDesc as [TerDesc] from TblChartOfAccountsDepartment Dept ");
            sb.Append("INNER JOIN TblChartOfAccountsDivision Div ON Dept.DivisionCode = Div.DivisionCode ");
            sb.Append("INNER JOIN TblChartOfAccountsTerritory Ter ON Div.TerritoryCode = Ter.TerritoryCode ");
            sb.Append("where Dept.DeptDesc like '%" + Department + "%'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryDeptSegment>(sb.ToString()).ToList();
            }
        }


        public string CheckDepartment(string DeptCode)
        {
            using (_compContext = new DBContext())
            {
                var qry = _compContext.Database.SqlQuery<string>("select DeptDesc from TblChartOfAccountsDepartment where DeptCode='" + DeptCode + "'").FirstOrDefault();
                return qry;
            }
        }

        public string CheckDeptDivTerByDeptDivTer(string DeptCode, string DeptDesc, string DivDesc, string TerDesc)
        {
            sb = new StringBuilder();
            sb.Append("select a.DeptCode from TblChartOfAccountsDepartment a");
            sb.Append(" Inner join TblChartOfAccountsDivision b ON a.DivisionCode = b.DivisionCode");
            sb.Append(" Inner Join TblChartOfAccountsTerritory c On b.TerritoryCode = c.TerritoryCode");
            sb.Append(" where a.DeptCode = '" + DeptCode + "' and a.DeptDesc= '" + DeptDesc + "' and b.DivisionDesc='" + DivDesc + "' and c.TerritoryDesc= '" + TerDesc + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetDescByDeptCode(string DeptCode)
        {
            sb = new StringBuilder();

            sb.Append("select top 1 DeptDesc from TblChartOfAccountsDepartment where DeptCode = '" + DeptCode + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryISBranch> GetISBranchesList()
        {
            sb = new StringBuilder(); 
            sb.Append("exec sp_RptIS_GetBranchList");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryISBranch>(sb.ToString()).ToList();
            }
        }

        public IList<qryISBranch_Division> GetISDIVList()
        {
            sb = new StringBuilder();
            sb.Append("select DivisionDesc,DivisionCode from TblChartOfAccountsDivision");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryISBranch_Division>(sb.ToString()).ToList();
            }
        }

        public IList<qryISBranch_Territory> GetISTerList()
        {
            sb = new StringBuilder();
            sb.Append("select TerritoryDesc,TerritoryCode from TblChartOfAccountsTerritory");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryISBranch_Territory>(sb.ToString()).ToList();
            }
        }

        public string GetDeptCodeByAcctCode(string AcctCode)
        {
            sb = new StringBuilder();

            sb.Append("select DeptCode from TblChartOfAccountsDepartment where AccountCode = '" + AcctCode + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

    }
}

