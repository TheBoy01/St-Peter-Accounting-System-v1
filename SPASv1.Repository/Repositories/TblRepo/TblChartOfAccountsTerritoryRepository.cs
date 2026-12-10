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
    public class TblChartOfAccountsTerritoryRepository : IRepository<TblChartOfAccountsTerritory>
    {

        #region Private Member Variables

        private AbstractRepository<TblChartOfAccountsTerritory> _AbstractRepository;
        private DBContext _compContext;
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
        public TblChartOfAccountsTerritoryRepository()
        {
            _AbstractRepository = new AbstractRepository<TblChartOfAccountsTerritory>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public Boolean CanDeleteTerritory(String AccountCode)
        {
            sb = new StringBuilder();
            sb.Append("SELECT dbo.[canDeleteTerritory]('" + AccountCode + "')");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<Boolean>(sb.ToString()).FirstOrDefault();
            }
        }

        public void Create(TblChartOfAccountsTerritory entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public void Update(TblChartOfAccountsTerritory entityNewVal)
        {
            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        public void Delete(TblChartOfAccountsTerritory entity)
        {
            using (DBContext db = new DBContext())
            {
                _AbstractRepository.Delete(entity.AccountCode);
                //db.Database.ExecuteSqlCommand("DELETE FROM TblChartOfAccountsTerritory WHERE AccountCode = '" + entity.AccountCode + "' AND TerritoryCode = '" + entity.TerritoryCode + "'");
            }
        }

        //public void Delete(object PrimaryKey, object PrimaryKey2, object PrimaryKey3)
        //{
        //    _AbstractRepository.DeleteByComposite(PrimaryKey, PrimaryKey2, PrimaryKey3);
        //}

        #endregion

        #region Public Functions

        public DataTable TerritoryFromExcel(String SourceFile)
        {
            _Connection = new MSExcelDBManager(SourceFile);
            sb = new StringBuilder();
            sb.Append("SELECT * FROM [COA Territory$] WHERE [Account Code] IS NOT NULL");

            return _Connection.FetchData(sb);
        }

        public TblChartOfAccountsTerritory GetTerritoryPerCode(TblChartOfAccountsTerritory entity)
        {
            using (DBContext db = new DBContext())
            {
                return db.TblChartOfAccountsTerritory.Where(a => a.AccountCode == entity.AccountCode && a.TerritoryCode == entity.TerritoryCode).FirstOrDefault();
            }
        }

        public TblChartOfAccountsTerritory Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<TblChartOfAccountsTerritory> ChartOfAccountsTerritoryList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from TblChartOfAccountsTerritory");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblChartOfAccountsTerritory>(sb.ToString()).ToList();
            }
        }

        public IList<qryTerritoryCOALookUp> SearchCOATerritory(qryCOATerritory qryCOATerritory)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from TblChartOfAccountsTerritory where AccountCode like '" + qryCOATerritory.AccountCode + "%' and TerritoryCode like '" + qryCOATerritory.TerritoryCode + "%' and TerritoryDesc like '" + qryCOATerritory.TerritoryDescription + "%'");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryTerritoryCOALookUp>(sb.ToString()).ToList();
            }
        }

        #endregion

    }
}

