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
    public class TblBankReconRepository : IRepository<TblBankRecon>
    {
        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblBankRecon> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblBankReconRepository()
        {
            _AbstractRepository = new AbstractRepository<TblBankRecon>();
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

        public void Create(TblBankRecon entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblBankRecon Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblBankRecon entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }
    }
}
