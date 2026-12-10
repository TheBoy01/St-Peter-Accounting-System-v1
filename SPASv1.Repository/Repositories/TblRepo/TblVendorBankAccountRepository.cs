using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Context;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Repository;

namespace SPASv1.Repository.Repositories
{
    public class TblVendorBankAccountRepository : IRepository<TblVendorBankAccount>
    {

#region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblVendorBankAccount> _AbstractRepository;
        StringBuilder sb;

        #endregion

#region Constructors
        public TblVendorBankAccountRepository()
        {
            _AbstractRepository = new AbstractRepository<TblVendorBankAccount>();
        }

        #endregion

        public IList<TblVendorBankAccount> GetVendorBankInfo(qryVendor qryVendor)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from TblVendorBankAccount where VendorID ='" + qryVendor.Vendor + "' and active=1");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendorBankAccount>(sb.ToString()).ToList();
            }
        }

        public string GenerateBankID()
        {
            string YearMonth = DateTime.Today.Year.ToString().Substring(2, 2) + "-" + DateTime.Now.ToString("MM");

            sb = new StringBuilder();
            sb.Append("select top 1 right(VendorBankID,6) as NewBankID from TblVendorBankAccount where left(VendorBankID,5)= '" + YearMonth + "' order by NewBankID desc;");

            var latestBankID = GetLatestBankID(sb);

            if (latestBankID != null) //meron data
            {
                int NewBankID = int.Parse(latestBankID) + 1;
                return YearMonth + "-" + NewBankID.ToString().PadLeft(6, '0');
            }
            else //wala
            {
                return YearMonth + "-" + "000001";
            }
        }

        public string GetLatestBankID(StringBuilder sb)
        {
            //StringBuilder sb = new StringBuilder();

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }
        }

        public void Create(TblVendorBankAccount entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblVendorBankAccount ReadByVendorBankID(string PrimaryKey)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from TblVendorBankAccount where VendorBankID='" + PrimaryKey +"'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendorBankAccount>(sb.ToString()).FirstOrDefault();
            }
        }

        public TblVendorBankAccount Read(object PrimaryKey, object PrimaryKey2)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from TblVendorBankAccount where VendorBankID='" + PrimaryKey + "' and VendorID='"+PrimaryKey2+"'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendorBankAccount>(sb.ToString()).FirstOrDefault();
            }
        }

        public void UpdateByAccountNoAndBankCode(TblVendorBankAccount entityNewVal)
        { 
            var oldEntity = this.Read(entityNewVal.VendorBankID, entityNewVal.VendorID);

            //if (oldEntity.EditDate < entityNewVal.EditDate)
            //{
            //    entityNewVal.AuditUser = oldEntity.AuditUser;
            //    entityNewVal.AuditDate = oldEntity.AuditDate;

                StringBuilder sb = new StringBuilder();

                sb.Append("Update TblVendorBankAccount set BankCode='" + entityNewVal.BankCode + "', AccountType='" + entityNewVal.AccountType + "', IsDefaultBank='" + entityNewVal.IsDefaultBank + "', EditUser='" + entityNewVal.EditUser + "', EditDate='" + entityNewVal.EditDate + "',Active='" + entityNewVal.Active + "' where AccountNo='" + entityNewVal.AccountNo + "' and BankCode='" + entityNewVal.BankCode + "'");
                using (var _context = new DBContext())
                {
                    _context.Database.ExecuteSqlCommand(sb.ToString());
                }
            //}
            //_AbstractRepository.Update(entityNewVal);
        }


        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        public void UpdateActiveBankInfoByVendorID(string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("Update TblVendorBankAccount set Active=0 where VendorID = '" + VendorID + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        } 

        public IList<TblVendorBankAccount> ReadVendorBankAccount(string VendorBankID)
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                sb.Append("select * from TblVendorBankAccount where VendorBankID='" + VendorBankID + "'");
                using (_compContext = new DBContext())
                {
                    return _compContext.Database.SqlQuery<TblVendorBankAccount>(sb.ToString()).ToList();
                }
            }
            catch (Exception)
            {
                return null;
            }
        }


        //public void UpdateAddress(IList<TblVendorBankAccount> iList_BankAccount, string VendorID)
        //{
        //    foreach (TblVendorBankAccount item in iList_BankAccount)
        //    {
               
        //    }
        //}

        public TblVendorBankAccount GetSameAccountNo(string AcountNo,string VendorID, string BankCode)
        {
            try
            {
                StringBuilder sb = new StringBuilder();

                sb.Append("select top 1 * from TblVendorBankAccount where AccountNo='" + AcountNo + "' and VendorID='" + VendorID + "' and BankCode ='" + BankCode + "'");
                using (_compContext = new DBContext())
                {
                    return _compContext.Database.SqlQuery<TblVendorBankAccount>(sb.ToString()).FirstOrDefault();
                }
            }
            catch (Exception)
            {
                return null;
            }
        }

        public bool GetUploadStat(string AccountNo,string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("select UploadStat from TblVendorBankAccount where VendorID='" + VendorID + "' and AccountNo = '" + AccountNo + "' and active=1");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<bool>(sb.ToString()).FirstOrDefault();
            }
        }

        public void Update(TblVendorBankAccount entityNewVal)
        {
            _AbstractRepository.Update(entityNewVal);
        }


        public List<qryInvoiceVendorBankList> GetVendorBank(string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("select b.BankName,a.AccountNo from TblVendorBankAccount a INNER JOIN RefBank b ON a.BankCode = b.BankCode where VendorID='" + VendorID + "' and a.Active=1 order by IsDefaultBank desc");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryInvoiceVendorBankList>(sb.ToString()).ToList();
            }
        }

        public string Get_DefaultVendorBankAcctByVendorID(string VendorID)
        {
            string DefaultVendorBankAcct = "";
            sb = new StringBuilder();

            sb.Append("Select AccountNo from TblVendorBankAccount where IsDefaultBank=1 and Active=1 and VendorID='" + VendorID + "'");

            using (var _compContext = new DBContext())
            {
                DefaultVendorBankAcct = _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }

            if (string.IsNullOrEmpty(DefaultVendorBankAcct))
            {
                DefaultVendorBankAcct = " ";
            }

            return DefaultVendorBankAcct;
        }


        public TblVendorBankAccount Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public IList<TblVendorBankAccount> GetVendorBank(qryVendor _qryVendor)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from TblVendorBankAccount where VendorID ='" + _qryVendor.Vendor + "' and active=1");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendorBankAccount>(sb.ToString()).ToList();
            }
        }

        public void DeactivateBankAcctByBankID(string VendorBankID)
        {
            sb = new StringBuilder();

            sb.Append("Update TblVendorBankAccount set Active=0 where VendorBankID='" + VendorBankID + "'");

            using (var _compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void UpdateBankByBankID(TblVendorBankAccount _TblVendorBankAccount)
        {
            sb = new StringBuilder();
            sb.Append("Update TblVendorBankAccount set Active='" + _TblVendorBankAccount.Active +"', BankCode= '" + _TblVendorBankAccount.BankCode + "',AccountType='" + _TblVendorBankAccount.AccountType + "',AccountNo='" + _TblVendorBankAccount.AccountNo + "',IsDefaultBank='" + _TblVendorBankAccount.IsDefaultBank + "',UploadStat=0,EditUser='" + _TblVendorBankAccount.EditUser + "',Editdate='" + _TblVendorBankAccount.EditDate + "' where VendorBankID='" + _TblVendorBankAccount.VendorBankID + "'");
            using (var _compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public string GetBankCodeByVendorID(string VendorID)
        { 
            sb = new StringBuilder();

            sb.Append("Select top 1 BankCode from TblVendorBankAccount where IsDefaultBank=1 and Active=1 and VendorID='" + VendorID + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public string GetDefaultBankAcctByVendorID(string VendorID)
        {
            sb = new StringBuilder();

            sb.Append("Select top 1 BankCode + ' - ' + AccountNo from TblVendorBankAccount where IsDefaultBank=1 and Active=1 and VendorID='" + VendorID + "'");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
           
        }

        public string CheckBankAcct(string VendorID, string _BankCode, string BankAccountNumber)
        {
            sb = new StringBuilder();

            sb.Append("Select top 1 AccountNo from TblVendorBankAccount where VendorID='" + VendorID + "' and BankCode='"+  _BankCode+ "' and AccountNo='" + BankAccountNumber +"' and active=1");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void EmptyDefaultBankAcct(string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("Update TblVendorBankAccount set IsDefaultBank=0 where VendorID='" + VendorID +"' and Active=1");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void UpdateActiveBankAcct(string VendorID, string _BankCode, string BankAccountNumber)
        {
            throw new NotImplementedException();
        }

        public List<TblVendorBankAccount> GetTblVendorBankAcctList(string SearchString)
        {
            sb = new StringBuilder();
            sb.Append("Select * From TblVendorBankAccount " + SearchString + "");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendorBankAccount>(sb.ToString()).ToList();
            }
        }
    }
}
