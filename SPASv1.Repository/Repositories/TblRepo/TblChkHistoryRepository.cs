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
using System.Threading;
using System.Data.Entity.Infrastructure;
namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblChkHistoryRepository : IRepository<TblChkHistory>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblChkHistory> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblChkHistoryRepository()
        {
            _AbstractRepository = new AbstractRepository<TblChkHistory>();
        }

        #endregion

        public void Create(ref TblChkHistory entity)
        {
            entity.ChkHistoryID = GenerateChkID();
            _AbstractRepository.Insert(entity);
        }
        
        public void Create(TblChkHistory entity)
        {
            entity.ChkHistoryID = GenerateChkID();
            _AbstractRepository.Insert(entity);
        }

        public TblChkHistory Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblChkHistory entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public string GenerateChkID()
        {
            string YearMonth = DateTime.Now.ToString("'CHK'yy'-'MM'-'");
            string LatestID = string.Empty;

            sb = new StringBuilder();
            sb.Append("SELECT TOP 1 RIGHT(ChkHistoryID, 6) AS 'NewHistoryID' FROM [TblChkHistory] WHERE LEFT(ChkHistoryID, 9) = '" + YearMonth + "' ORDER BY ChkHistoryID DESC");

            using (DBContext db = new DBContext())
            {
                LatestID = db.Database.SqlQuery<String>(sb.ToString()).FirstOrDefault();
            }

            switch (LatestID)
            {
                case null: return YearMonth + "000001";

                default: return YearMonth + (int.Parse(LatestID) + 1).ToString().PadLeft(6, '0');
            }
        }

        public IList<TblChkHistory> GetCheckHistoryByDate(qryChkHistoryCriteria qryChkHistoryCriteria)
        {
            sb = new StringBuilder();
            sb.Append("select * from vw_CheckOverrideHistory where CAST(Auditdate as date)>=CAST('" + qryChkHistoryCriteria.StartDate + "' as date) and CAST(Auditdate as date)<=CAST('" + qryChkHistoryCriteria.EndDate + "' as date)");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<TblChkHistory>(sb.ToString()).ToList();
            }
        }
    }
}
