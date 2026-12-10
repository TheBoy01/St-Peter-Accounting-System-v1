using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Repository.Repository;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblCollectionHdrRepository : IRepository<TblCollectionHdr>
    {
        private StringBuilder sb;
        private TblCollectionHdr _TblCollectionHdr;
        private AbstractRepository<TblCollectionHdr> _AbstractRepository;

        public TblCollectionHdrRepository()
        {
            _AbstractRepository = new AbstractRepository<TblCollectionHdr>();
        }

        private String GenerateRefNo(String Trx)
        {
            DateTime _trxMonth = DateTime.ParseExact(Trx, "MMMyy", null);
            String YearMonth = _trxMonth.ToString("'COL'yy'-'MM'-'"); //DateTime.Now.ToString("'COL'yy'-'MM'-'");
            String LatestRefNo = String.Empty;

            sb = new StringBuilder();
            sb.Append("SELECT TOP 1 RIGHT(RefNo, 6) AS 'NewRefNo' FROM [TblCollectionHdr] WHERE LEFT(RefNo, " + YearMonth.Length + ") = '" + YearMonth + "' ORDER BY RefNo DESC");

            using (DBContext db = new DBContext())
            {
                LatestRefNo = db.Database.SqlQuery<String>(sb.ToString()).FirstOrDefault();
            }

            switch (LatestRefNo)
            {
                case null: return YearMonth + "000001";

                default: return YearMonth + (int.Parse(LatestRefNo) + 1).ToString().PadLeft(6, '0');
            }
        }

        public TblCollectionHdr NewCollectionHdr(TblCollectionHdr entity)
        {
            entity.Status = "PENDING";
            entity.RefNo = this.GenerateRefNo(entity.TrxMonth);
            entity.AuditDate = DateTime.Now;
            entity.EditDate = DateTime.Now;

            this.Create(entity);
            return this.Read(entity.RefNo);
        }

        public void Create(TblCollectionHdr entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblCollectionHdr Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblCollectionHdr entityNewVal)
        {
            _TblCollectionHdr = new TblCollectionHdr();
            _TblCollectionHdr = this.Read(entityNewVal.RefNo);
            _TblCollectionHdr.TrxWeek = entityNewVal.TrxWeek;
            _TblCollectionHdr.TrxMonth = entityNewVal.TrxMonth;
            _TblCollectionHdr.EditUser = entityNewVal.EditUser;
            _TblCollectionHdr.EditDate = DateTime.Now;
            _AbstractRepository.Update(_TblCollectionHdr);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        public IList<qryCollectionView> GetCollection()
        {
            sb = new StringBuilder();
            sb.Append("SELECT A.RefNo, A.TrxMonth, A.TrxWeek, A.Status, B.Rows, B.Amount, A.AuditUser, A.AuditDate FROM [TblCollectionHdr] AS A LEFT JOIN ");
            sb.Append("(SELECT DISTINCT Reference AS 'RefNo', COUNT(*) AS 'Rows', SUM(Debit) AS 'Amount' FROM [TblCollectionDtl] GROUP BY Reference) AS B ");
            sb.Append("ON A.RefNo = B.RefNo"); //WHERE Status != 'VOID'

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryCollectionView>(sb.ToString()).ToList();
            }
        }

        public void UpdateStatus(TblCollectionHdr entity)
        {
            _TblCollectionHdr = new TblCollectionHdr();
            _TblCollectionHdr = this.Read(entity.RefNo);
            _TblCollectionHdr.Status = entity.Status;
            _TblCollectionHdr.EditUser = entity.EditUser;
            _TblCollectionHdr.EditDate = DateTime.Now;
            _AbstractRepository.Update(_TblCollectionHdr);
        }

        public IList<String> GetFilename(String Filename)
        {
            sb = new StringBuilder();
            sb.Append("SELECT Filename FROM TblCollectionHdr WHERE Filename = '" + Filename + "'");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<String>(sb.ToString()).ToList();
            }
        }
    }
}
