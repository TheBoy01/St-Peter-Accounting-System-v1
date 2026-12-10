using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Repository.Context;
using SPASv1.Repository.Repository;
using SPASv1.Domain.Views;
using System.Data;
using Excel = Microsoft.Office.Interop.Excel;
using System.Runtime.InteropServices;
using SPASv1.Domain.LookUps;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblCMDMRepository : IRepository<TblCMDM>
    {
        private StringBuilder _sb;
        private AbstractRepository<TblCMDM> _AbstractRepository;
        private TblCMDM _TblCMDM;

        public TblCMDMRepository()
        {
            _AbstractRepository = new AbstractRepository<TblCMDM>();
        }

        public IList<qryUserFilter> GetCMDMUsers()
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT DISTINCT A.AuditUser AS 'EmpCode', CONCAT(B.FirstName, ' ', SUBSTRING(B.LastName, 1, 1), '.') AS 'DisplayName' ");
            _sb.Append("FROM TblCMDM A ");
            _sb.Append("INNER JOIN SPAS.dbo.TblEmployee B ");
            _sb.Append("ON A.AuditUser = B.EmpCode ");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryUserFilter>(_sb.ToString()).OrderBy(a => a.DisplayName).ToList();
            }
        }

        private String GenerateCMDMNo(String Type)
        {
            //String YearMonth = DateTime.Now.ToString("'"+ Type +"'yy'-'MM'-'");
            String LatestCMDMNo = String.Empty;
            String _Identifier = String.Empty;

            switch (Type.ToUpper())
            {
                case "BNK":
                case "CM": _Identifier = "CM"; break;

                case "DM": _Identifier = "DM"; break;
            }

            _sb = new StringBuilder();
            //_sb.Append("SELECT TOP 1 RIGHT(CMDMNo, 6) AS 'NewCMDMNo' FROM [TblCMDM] WHERE LEFT(CMDMNo, " + YearMonth.Length + ") = '" + YearMonth + "' ORDER BY CMDMNo DESC");
            _sb.Append("SELECT TOP 1 RIGHT(CMDMNo, 10) AS 'NewCMDMNo' FROM [TblCMDM] WHERE LEFT(CMDMNo, 2) = '" + _Identifier + "' ORDER BY CMDMNo DESC");

            using (DBContext db = new DBContext())
            {
                LatestCMDMNo = db.Database.SqlQuery<String>(_sb.ToString()).FirstOrDefault();
            }

            return LatestCMDMNo = LatestCMDMNo == null ? _Identifier + "0000000001" : _Identifier + (int.Parse(LatestCMDMNo) + 1).ToString().PadLeft(10, '0');

            //switch (LatestCMDMNo)
            //{
            //    case null: return YearMonth + "000001";

            //    default: return YearMonth + (int.Parse(LatestCMDMNo) + 1).ToString().PadLeft(6, '0');
            //}
        }

        public TblCMDM CreateNewCMDM(TblCMDM entity)
        {
            entity.Status = "PENDING";
            entity.CMDMNo = this.GenerateCMDMNo(entity.CMDMType);

            this.Create(entity);
            return this.Read(entity.CMDMNo);
        }

        public IList<TblCMDM> GetAllCMDM()
        {
            return _AbstractRepository.GetTEntity();
        }

        public IList<vw_CMDM> GetCMDMForPosting(DateTime From, DateTime To, String CMDMType, String Status)
        {
            using (DBContext db = new DBContext())
            {
                switch (CMDMType)
                {
                    case "": return db.vw_CMDM.Where(a => a.TransactionDate >= From && a.TransactionDate <= To && a.Status.ToUpper() == Status.ToUpper()).OrderBy(a => a.TransactionDate).ThenBy(a => a.CMDMNo).ToList();

                    default: return db.vw_CMDM.Where(a => a.TransactionDate >= From && a.TransactionDate <= To && a.Status.ToUpper() == Status.ToUpper() && a.CMDMTypeID == CMDMType).OrderBy(a => a.TransactionDate).ThenBy(a => a.CMDMNo).ToList();
                }
            }
        }

        public IList<vw_CMDM> GetListCMDM(DateTime From, DateTime To, String CMDMType, String AuditUser)
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT * FROM vw_CMDM ");
            _sb.Append("WHERE CONVERT(DATE, TransactionDate) BETWEEN CONVERT(DATE, '" + From + "') AND CONVERT(DATE, '" + To + "')  ");

            if (!String.IsNullOrWhiteSpace(CMDMType))
            {
                _sb.Append("AND CMDMTypeID = '" + CMDMType + "' ");
            }

            if (!String.IsNullOrWhiteSpace(AuditUser))
            {
                _sb.Append("AND Author = '" + AuditUser + "' ");
            }

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<vw_CMDM>(_sb.ToString()).ToList();
            }
        }

        public void UpdateCMDMStatus(TblCMDM entity)
        {
            _TblCMDM = new TblCMDM();
            _TblCMDM = this.Read(entity.CMDMNo);
            _TblCMDM.Status = entity.Status;
            _TblCMDM.EditUser = entity.EditUser;
            _TblCMDM.EditDate = DateTime.Now;

            _AbstractRepository.Update(_TblCMDM);
        }

        public IList<TblCMDM> GetInquiry(TblCMDM entity, DateTime Start, DateTime End)
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT CMDMNo, CMDMType, TransactionDate, Reference, Remarks, AccountNo, EmpID, EmpName, TerritoryCode, RegionCode, BranchCode, AdvancesType, Settlement, Match,");
            _sb.Append("CASE WHEN CMDMType = 'CM' THEN Amount*-1 ELSE Amount END AS Amount, HandlingFee, Status, AuditDate, AuditUser, EditDate, EditUser FROM TblCMDM WHERE Status = 'POSTED' AND EmpID = '" + entity.EmpID + "' ");
            _sb.Append("ORDER BY TransactionDate ASC");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<TblCMDM>(_sb.ToString()).ToList();
            }
        }

        public IList<TblCMDM> ProduceSOA(String Reference)
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT CMDMNo, CMDMType, TransactionDate, ReferenceNo, Remarks, AccountNo, EmpID, TerritoryCode, RegionCode, BranchCode, AdvancesType, Settlement, Match,");
            _sb.Append("CASE WHEN CMDMType = 'CM' THEN Amount*-1 ELSE Amount END AS Amount, HandlingFee, Status, AuditDate, AuditUser, EditDate, EditUser FROM TblCMDM ");
            _sb.Append("WHERE (CMDMNo ='" + Reference + "' OR Match ='" + Reference + "') AND Status = 'POSTED' ");
            _sb.Append("ORDER BY TransactionDate ASC");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<TblCMDM>(_sb.ToString()).ToList();
            }
        }

        public IList<TblCMDM> GetSOAperRef(String Reference)
        {
            using (DBContext db = new DBContext())
            {
                return db.TblCMDM.Where(a => (a.CMDMNo == Reference || a.Match == Reference) && a.Status == "POSTED").OrderBy(a => a.AuditDate).ToList();
            }
        }

        public IList<qryAdvancesReport> GetAdvancesReport(DateTime From, DateTime To)
        {
            _sb = new StringBuilder();
            _sb.Append("SELECT EmpID, EmpName, TransactionDate, Particulars = Remarks, Type = 'ADV', RefNo = Reference, SeqNo = CMDMNo, ");
            _sb.Append("Amount = CASE WHEN CMDMType = 'CM' THEN (Amount * -1) ELSE Amount END, Status = '' ");
            _sb.Append("FROM TblCMDM WHERE CMDMType IN ('CM', 'DM') ");
            _sb.Append("UNION ");
            _sb.Append("SELECT EmpID, EmpName = 'Bank Payment', TransactionDate, Particulars = Remarks,  Type = '', RefNo = Reference, SeqNo = CMDMNo, ");
            _sb.Append("Amount = CASE WHEN CMDMType = 'CM' THEN (Amount * -1) ELSE Amount END, Status = '' ");
            _sb.Append("FROM TblCMDM WHERE CMDMType IN ('BNK') ");
            _sb.Append("ORDER BY Type DESC, EmpName, TransactionDate ASC");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryAdvancesReport>(_sb.ToString()).ToList();
            }
        }

        #region IRepository

        public void Create(TblCMDM entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblCMDM Read(object PrimaryKey)
        {
            return _AbstractRepository.Read(PrimaryKey);
        }

        public void Update(TblCMDM entityNewVal)
        {
            _TblCMDM = this.Read(entityNewVal.CMDMNo);

            if (_TblCMDM != null)
            {
                entityNewVal.Status = _TblCMDM.Status;
                entityNewVal.AuditUser = _TblCMDM.AuditUser;
                entityNewVal.AuditDate = _TblCMDM.AuditDate;

                _AbstractRepository.Update(entityNewVal);
            }
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        #endregion
    }
}
