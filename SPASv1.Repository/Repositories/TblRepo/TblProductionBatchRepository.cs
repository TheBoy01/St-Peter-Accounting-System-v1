using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblProductionBatchRepository : IRepository<TblProductionBatch>
    {
        private AbstractRepository<TblProductionBatch> _AbstractRepository;
        private StringBuilder _sb;

        public TblProductionBatchRepository()
        {
            _AbstractRepository = new AbstractRepository<TblProductionBatch>();
        }

        #region IRepository

        public void Create(TblProductionBatch entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblProductionBatch Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblProductionBatch entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        #endregion

        public String GenerateBatchID(String Initials)
        {
            using (DBContext db = new DBContext())
            {
                _sb = new StringBuilder();
                _sb.Append("SELECT [dbo].[GenerateColBatchID]('" + Initials.ToUpper() + "')");

                return db.Database.SqlQuery<String>(_sb.ToString()).FirstOrDefault();
            }
        }

        public String GenerateIntegrationID(String CustomerID)
        {
            using (DBContext db = new DBContext())
            {
                _sb = new StringBuilder();
                _sb.Append("SELECT [dbo].[GenerateColIntegrationID]('" + CustomerID + "')");

                return db.Database.SqlQuery<String>(_sb.ToString()).FirstOrDefault();
            }
        }

        public IList<TblProductionBatch> getProductionBatchForPosting()
        {
            using (DBContext db = new DBContext())
            {
                _sb = new StringBuilder();
                _sb.Append("SELECT BatchID, GroupType, TotalRows, TotalSales, TotalTrade, GrandTotal, Status, AuditUser, AuditDate, EditUser, EditDate FROM vw_ProductionForPosting");

                return db.Database.SqlQuery<TblProductionBatch>(_sb.ToString()).ToList();
            }
        }

        public void PostBatch(String BatchID, String GroupType, String EditUser)
        {
            using (DBContext db = new DBContext())
            {
                _sb = new StringBuilder();
                _sb.Append("exec [sp_PostProductionBatch] '" + BatchID + "', '" + GroupType + "', '" + EditUser + "'");

                db.Database.ExecuteSqlCommand(_sb.ToString());
            }
        }

        public void VoidBatch(String BatchID, String GroupType, String EditUser)
        {
            using (DBContext db = new DBContext())
            {
                _sb = new StringBuilder();
                _sb.Append("exec [sp_VoidProductionBatch] '" + BatchID + "', '" + GroupType + "', '" + EditUser + "'");

                db.Database.ExecuteSqlCommand(_sb.ToString());
            }
        }

        public void UpdateTotal(String BatchID, String GroupType, String EditUser)
        {
            using (DBContext db = new DBContext())
            {
                _sb = new StringBuilder();
                _sb.Append("exec [sp_UpdateTblProductioBatchTotals] '" + BatchID + "', '" + GroupType + "', '" + EditUser + "'");

                db.Database.ExecuteSqlCommand(_sb.ToString());
            }
        }



    }
}
