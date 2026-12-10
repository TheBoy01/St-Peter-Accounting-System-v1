using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Context;
using SPASv1.Domain.Views;
using SPASv1.Repository.Utility;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblJournalVoucherDtlRepository : IRepository<TblJournalVoucherDtl>
    {
        private StringBuilder sb;
        private AbstractRepository<TblJournalVoucherDtl> _AbstractRepository;

        public TblJournalVoucherDtlRepository()
        {
            _AbstractRepository = new AbstractRepository<TblJournalVoucherDtl>();
        }

        private String GenerateDetailID(String JVNo)
        {
            String JVHeader = JVNo + "-";
            String LatestJVDtl = String.Empty;

            sb = new StringBuilder();
            sb.Append("SELECT TOP 1 RIGHT(JVDTLID, 6) AS 'NewJVDTLID' FROM [TblJournalVoucherDtl] WHERE LEFT(JVDTLID, 15) = '" + JVHeader + "' ORDER BY JVDTLID DESC");

            using (DBContext db = new DBContext())
            {
                LatestJVDtl = db.Database.SqlQuery<String>(sb.ToString()).FirstOrDefault();
            }

            switch (LatestJVDtl)
            {
                case null: return JVHeader + "000001";

                default: return JVHeader + (int.Parse(LatestJVDtl) + 1).ToString().PadLeft(6, '0');
            }
        }

        public IList<TblJournalVoucherDtl> GetJVDetails(String JVNo)
        {
            using (DBContext db = new DBContext())
            {
                return db.TblJournalVoucherDtl.Where(a => a.JVNo == JVNo).ToList();
            }
        }

        public void DeleteDetailsOf(Object JVNo)
        {
            sb = new StringBuilder();
            sb.Append("DELETE FROM [TblJournalVoucherDtl] WHERE JVNo = '" + JVNo + "'");

            using (DBContext db = new DBContext())
            {
                db.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public IList<qryPostedJV> GetPostedDetails()
        {
            sb = new StringBuilder();
            sb.Append("SELECT A.JVNo, A.JVDate, B.AccountCode, B.AccountDesc, B.Territory, B.Branch, B.Debit, B.Credit ");
            sb.Append("FROM [TblJournalVoucher] AS A ");
            sb.Append("LEFT JOIN [TblJournalVoucherDtl] AS B ON A.JVNo = B.JVNo ");
            sb.Append("WHERE A.isApproved = 1 AND A.isPosted = 1");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryPostedJV>(sb.ToString()).ToList();
            }
        }

        public IList<qryMatch> GetMatchForCMDM()
        {
            sb = new StringBuilder();
            sb.Append("SELECT DISTINCT JVNo, CONCAT(JVNo, ' Principal ( ', FORMAT(SUM(Debit), 'N'), ' )') AS 'Principal' FROM [TblJournalVoucherDtl] ");
            sb.Append("WHERE JVNo IN (SELECT JVNo FROM [TblJournalVoucher] WHERE isApproved = 1) GROUP BY JVNo");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryMatch>(sb.ToString()).ToList();
            }
        }

        #region IRepository

        public void Create(TblJournalVoucherDtl entity)
        {
            entity.JVDTLID = this.GenerateDetailID(entity.JVNo);
            _AbstractRepository.Insert(entity);
        }

        public TblJournalVoucherDtl Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblJournalVoucherDtl entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        #endregion
    }
}
