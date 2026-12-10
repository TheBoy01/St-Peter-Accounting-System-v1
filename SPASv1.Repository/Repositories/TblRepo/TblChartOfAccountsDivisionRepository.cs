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
    public class TblChartOfAccountsDivisionRepository : IRepository<TblChartOfAccountsDivision>
    {

        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblChartOfAccountsDivision> _AbstractRepository;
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
        public TblChartOfAccountsDivisionRepository()
        {
            _AbstractRepository = new AbstractRepository<TblChartOfAccountsDivision>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public Boolean CanDeleteDivision(String AccountCode)
        {
            sb = new StringBuilder();
            sb.Append("SELECT dbo.[canDeleteDivision]('" + AccountCode + "')");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<Boolean>(sb.ToString()).FirstOrDefault();
            }
        }

        public void Create(TblChartOfAccountsDivision entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public void Update(TblChartOfAccountsDivision entityNewVal)
        {
            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        public void Delete(TblChartOfAccountsDivision entity)
        {
            using (DBContext db = new DBContext())
            {
                _AbstractRepository.Delete(entity.AccountCode);
                //db.Database.ExecuteSqlCommand("DELETE FROM TblChartOfAccountsDivision WHERE AccountCode = '" + entity.AccountCode + "' AND DivisionCode = '" + entity.DivisionCode + "'");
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

        public DataTable DivisionFromExcel(String SourceFile)
        {
            _Connection = new MSExcelDBManager(SourceFile);
            sb = new StringBuilder();
            sb.Append("SELECT * FROM [COA Division$] WHERE [Account Code] IS NOT NULL");

            return _Connection.FetchData(sb);
        }

        public TblChartOfAccountsDivision GetDivisionByCode(TblChartOfAccountsDivision entity)
        {
            using (DBContext db = new DBContext())
            {
                return db.TblChartOfAccountsDivision.Where(a => a.AccountCode == entity.AccountCode && a.DivisionCode == entity.DivisionCode).FirstOrDefault();
            }
        }

        public TblChartOfAccountsDivision Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<TblChartOfAccountsDivision> ChartOfAccountsDivisionList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from TblChartOfAccountsDivision");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblChartOfAccountsDivision>(sb.ToString()).ToList();
            }
        }

        #endregion

    }
}

