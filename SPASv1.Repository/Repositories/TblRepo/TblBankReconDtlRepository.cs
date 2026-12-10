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
using System.Data.Entity.Infrastructure;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblBankReconDtlRepository : IRepository<TblBankReconDtl>
    {
        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblBankReconDtl> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblBankReconDtlRepository()
        {
            _AbstractRepository = new AbstractRepository<TblBankReconDtl>();
        }

        #endregion

        public string GenerateBRNo()
        {
            string YearMonth = "BR" + DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");

            sb = new StringBuilder();
            sb.Append("select top 1 right(BankReconNo,6) as NewBankReconNo from TblBankRecon where left(BankReconNo,7)= '" + YearMonth + "' order by NewBankReconNo desc;");
            string latestLedgerNo = string.Empty;

            using (var _context = new DBContext())
            {
                latestLedgerNo = _context.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }

            if (latestLedgerNo != null) //meron data
            {
                int NewLedgerNo = int.Parse(latestLedgerNo) + 1;
                return YearMonth + "-" + NewLedgerNo.ToString().PadLeft(6, '0');
            }
            else //wala
            {
                return YearMonth + "-" + "000001";
            }
        }

        public void Create(TblBankReconDtl entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblBankReconDtl Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblBankReconDtl entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException(); 
        }

        public IList<qryBankReconList> GetBankReconList_ByBankAcctNo(qryBankReconCriteria _qryBankReconCriteria, string BankCode, string AccountNo)
        {
            sb = new StringBuilder();
            sb.Append("Select * ");
            sb.Append("from vw_BankReconList  ");
            sb.Append("where ");
            sb.Append("CAST(AuditDate as Date) between CAST('" + _qryBankReconCriteria.StartDate + "' as Date) and CAST('" + _qryBankReconCriteria.EndDate + "' as Date) ");
            sb.Append("and CAST(BankAcctNo as bigint)=CAST('" + AccountNo +"' as bigint) ");
            //sb.Append("and BankCode like '%" + BankCode + "%' ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryBankReconList>(sb.ToString()).ToList();
            }
        }

        public IList<qryBankReconList> GetBankReconList_ByCheckNo(qryBankReconCriteria _qryBankReconCriteria)
        {
            sb = new StringBuilder();
            sb.Append("Select PaymentNumber,CheckName,BankReconNo,CheckNo,Amount,PostingDate,BranchDescription,StatusDescription,BankStatus,PaymentRemarks,AuditDate,BankAcctNo ");
            sb.Append("from vw_BankReconList  ");   
            sb.Append("where ");
            sb.Append("CheckNo like '%" + _qryBankReconCriteria.ChequeNo + "%' "); 
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryBankReconList>(sb.ToString()).ToList();
            }
        }


        public IList<qryBankReconReport> GetBankReconReport(qryReconReportCriteria qryReconReportCriteria)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetReconRpt '" + qryReconReportCriteria.RptType + "','" + qryReconReportCriteria.StartDate + "','" + qryReconReportCriteria.EndDate + "','" + qryReconReportCriteria.FOP + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryBankReconReport>(sb.ToString()).ToList();
            }
        }

        public IList<qryUnreconciledList> GetUnreconciledList(qryLookUpCriteria qryLookUpCriteria)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_GetUnreconciledList '" + qryLookUpCriteria.StartDate + "','" + qryLookUpCriteria.EndDate + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryUnreconciledList>(sb.ToString()).ToList();
            }
        }

        public void UpdateAsVerified(string BankReconNo, string CheckNo)
        {
            sb = new StringBuilder();
            sb.Append("Update TblBankReconDtl set TagStatus='VERIFIED' where BankReconNo='" + BankReconNo +"' and CheckNo='"  + CheckNo+ "' ");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public IList<qryChkEndorsementList> GetChkEndorsementList(qryLookUpCriteria qryLookUpCriteria)
        {
            sb = new StringBuilder();
            sb.Append("select PaymentNumber,BankReconNo,CheckNo,Amount,BranchDescription,StatusDescription,AuditDate ");
            sb.Append("from vw_BankReconList ");
            sb.Append("where ");
            //sb.Append("ClassID in (13,35) ");
            //sb.Append("and ");
            sb.Append("BankStatus='CLEARED' ");
            sb.Append("and ");
            sb.Append("CAST(AuditDate as Date)>='" + qryLookUpCriteria.StartDate +"' ");
            sb.Append("and ");
            sb.Append("CAST(AuditDate as Date) <='" + qryLookUpCriteria.EndDate + "' ");
            sb.Append("and ");
            sb.Append("ClassID in (9,'" + qryLookUpCriteria.ClassID + "') ");
            //sb.Append("and CheckNo not in (select CheckNo from tblropcheck) "); 
            sb.Append("and PaymentRemarks like '%ROP%' ");
            //sb.Append("and CheckNo not in (select CheckNo from SPLPIS2.SPISv5.dbo.tblropcheck) ");
            sb.Append("and CAST(CheckNo as bigint) not in (select   CAST(b.CheckNo as bigint) From SPLPIS2.SPISv5.dbo.tblropcheck  b where b.CheckNo  like '%[0-9]%' and b.checkno != '' and b.CHeckNo not like '%BN%' and b.CHeckNo not like '%CM%' and b.CHeckNo not like '%-%')");
            using (var _context = new DBContext())
            {
                var objectContext = (_context as IObjectContextAdapter).ObjectContext;

                // Sets the command timeout for all the commands
                objectContext.CommandTimeout = 0;
                return _context.Database.SqlQuery<qryChkEndorsementList>(sb.ToString()).ToList();
            }
        }

        public void UpdateOldCheckNo(string OldCheckNo, string NewCheckNo, string BankReconNo)
        {
            sb = new StringBuilder();
            sb.Append("Update TblBankReconDtl set CheckNo='" + NewCheckNo + "' where BankReconNo='" + BankReconNo + "' and CAST(CheckNo as bigint) ='" + OldCheckNo + "' ");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }
    }
}
