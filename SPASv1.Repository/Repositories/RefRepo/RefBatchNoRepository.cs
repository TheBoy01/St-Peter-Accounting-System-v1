using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefBatchNoRepository:IRepository<RefBatchNo>
    {
        public void Create(RefBatchNo entity)
        {
            using (DBContext db = new DBContext ())
            {
                db.RefBatchNo.Add(entity);
                db.SaveChanges();
            }
        }

        public RefBatchNo Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(RefBatchNo entityNewVal)
        {
            using (DBContext db = new DBContext ())
            {
                RefBatchNo qry = db.RefBatchNo.Where(a => a.SourceDoc == entityNewVal.SourceDoc && a.ReportYear == entityNewVal.ReportYear).FirstOrDefault();
                qry.BatchNo += 1;
                qry.EditDate = entityNewVal.EditDate;
                qry.EditUser = entityNewVal.EditUser;
                db.SaveChanges();
            }
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        } 

        public RefBatchNo Read(object reportCode, int reportYear)
        {
            using (DBContext db = new DBContext ())
            {
                var qry = db.RefBatchNo.Where(a => a.SourceDoc == reportCode && a.ReportYear == reportYear).FirstOrDefault();
                return qry;
            }
        }

        public string GenerateBatchNo(RefBatchNo RefBatchNo)
        {
            using (DBContext db = new DBContext ())
            {
                var qry = db.Database.SqlQuery<string>("select SUBSTRING(CONVERT(varchar,YEAR(GETDATE())),3,2) + '-' + FORMAT (getdate(), 'MM') + '-' + [dbo].[PadLeft]('" + RefBatchNo.BatchNo + "','0',6)").FirstOrDefault();
                return qry;
            }
        }
    }
}
