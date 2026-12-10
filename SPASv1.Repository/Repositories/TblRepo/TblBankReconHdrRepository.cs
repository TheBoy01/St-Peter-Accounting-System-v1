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
    public class TblBankReconHdrRepository : IRepository<TblBankReconHdr>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblBankReconHdr> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblBankReconHdrRepository()
        {
            _AbstractRepository = new AbstractRepository<TblBankReconHdr>();
        }

        #endregion 

        public string GenerateBRNo()
        {
            string YearMonth = "BR" + DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");

            sb = new StringBuilder();
            sb.Append("select top 1 right(BankReconNo,6) as NewBankReconNo from TblBankReconHdr where left(BankReconNo,7)= '" + YearMonth + "' order by NewBankReconNo desc;");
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

        public void Create(ref TblBankReconHdr entity)
        {
            bool _Created = false;
            while (!_Created)
            {
                try
                {
                    entity.BankReconNo = GenerateBRNo();
                    _AbstractRepository.Insert(entity);
                    _Created = true;
                }
                catch (Exception ex)
                {
                    if (ex.InnerException.InnerException.Message.Contains("Violation of PRIMARY KEY"))
                    {
                        continue;
                    }
                    throw ex;
                }
            }
        }



        public TblBankReconHdr Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblBankReconHdr entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Create(TblBankReconHdr entity)
        {
            throw new NotImplementedException();
        }


        public string GetBankReconNoByPaymentNo(string PaymentNo)
        {
            sb = new StringBuilder();
            sb.Append("select BankReconNo from vw_BankReconList where PaymentNumber='" + PaymentNo +"' ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}
