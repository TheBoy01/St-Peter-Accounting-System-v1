using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Domain.Views;
using System.Data;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblCollectionRepository : IRepository<TblCollection>
    {
        private SPASDbContext SPASdb;
        private string SQLQuery;
        private DBContext db;

        public TblCollectionRepository()
        {
        }

        public void Create(TblCollection entity)
        {
            throw new NotImplementedException();
        }

        public TblCollection Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblCollection entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public IList<TblCollection> Read(string trxMonth)
        {
            using (db = new DBContext())
            {
                SQLQuery = "select  * from TblCollection where TrxMonth = '" + trxMonth + "' and ID not in (select distinct ID from TblCollectionDtl) and ID not in (select distinct JournalNo from TblGeneralLedger) order by TrxWeek,idx,sort";
                var qry = db.Database.SqlQuery<TblCollection>(SQLQuery).ToList();
                return qry;
            }
        }

        public IList<qryTrxMonth> getTrxMonth()
        {
            using (SPASdb = new SPASDbContext())
            {
                db = new DBContext();
                //SQLQuery = "select distinct TrxMonth, DateMonth =  [dbo].[fncTrxMonthToDate](TrxMonth)  from " + db.Database.Connection.Database + ".dbo.TblCollection where  TrxMonth not in (select distinct TrxMonth from " + db.Database.Connection.Database + ".dbo.TblGeneralLedger)  order by  [dbo].[fncTrxMonthToDate](TrxMonth) desc";
                SQLQuery = "select distinct TrxMonth, DateMonth =  [dbo].[fncTrxMonthToDate](TrxMonth)  from " + db.Database.Connection.Database + ".dbo.TblCollection where ID not in (select JournalNo from " + db.Database.Connection.Database + ".dbo.TblGeneralLedger) and ID not in (select distinct ID from " + db.Database.Connection.Database + ".dbo.TblCollectionDtl) order by  [dbo].[fncTrxMonthToDate](TrxMonth) desc";
                var qry = SPASdb.Database.SqlQuery<qryTrxMonth>(SQLQuery).ToList();
                return qry;
            }
        }

        public IList<qryCollChecker> getTblCollectionWithVariance(string trxMonth)
        {
            using (db = new DBContext ())
            {
                SQLQuery = @"select BranchCode,TrxWeek, Debit= sum(debit), Credit = sum(credit), Diff = (SUM(debit) - sum(Credit)) 
                            from TblCollection where TrxMonth = '"+trxMonth+"' group by BranchCode ,TrxWeek having (SUM(debit) - sum(Credit)) <> 0";
                var qry = db.Database.SqlQuery<qryCollChecker>(SQLQuery).ToList();
                return qry;
            }
        }
    }
}
