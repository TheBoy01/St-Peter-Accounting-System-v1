using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Models;
using SPASv1.Domain.LookUps;
using SPASv1.Repository.Context;
using System.Data.Entity.Validation; 
using System.Data;
using SPASv1.Repository.Repository;
using SPASv1.Repository.Repositories;
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repository
{
    public class RefBankAccountRepository : IRepository<RefBankAccount>
    {

        #region Private Member Variables

        private AbstractRepository<RefBankAccount> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Private Properties

        #endregion

        #region Private Methods

        #endregion

        #region Private Function

        #endregion

        #region Constructors
        public RefBankAccountRepository()
        {
            _AbstractRepository = new AbstractRepository<RefBankAccount>();
        }

        #endregion

        #region Public Properties

        #endregion

        #region Public Methods

        public void Create(RefBankAccount entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public void Update(RefBankAccount entityNewVal)
        {
            _AbstractRepository.Update(entityNewVal);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        //public void Delete(object PrimaryKey, object PrimaryKey2)
        //{
        //    _AbstractRepository.DeleteByComposite(PrimaryKey, PrimaryKey2);
        //}

        //public void Delete(object PrimaryKey, object PrimaryKey2, object PrimaryKey3)
        //{
        //    _AbstractRepository.DeleteByComposite(PrimaryKey, PrimaryKey2, PrimaryKey3);
        //}

        #endregion

        #region Public Functions

        public RefBankAccount Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public IList<RefBankAccount> BankAccountList()
        {
            sb = new StringBuilder();
            sb.Append("Select *  from RefBankAccount");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<RefBankAccount>(sb.ToString()).ToList();
            }
        }

        #endregion 

        //public List<RefPaymentType> readRefFormofPaymentList()
        //{
        //    sb = new StringBuilder();
        //    sb.Append("select paymentType + ' - ' + BankCode from RefBankAccount order by PaymentType ");
        //    using (var _context = new DBContext())
        //    {
        //        return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
        //    }
        //}

        public IList<qryPaymentTypeBankAccounts> readCompanyPaymentsBankAccounts()
        {
            sb = new StringBuilder();
            //sb.Append("select a.paymentType + ' - ' + a.BankCode + ':' + RIGHT(a.AccountNo,3) + ':' + b.BranchDesc as [PaymentType], a.AccountNo ");
            //sb.Append("from refbankAccount a ");
            //sb.Append("Inner Join refbankbranch b on a.branchcode = b.branchcode ");
            //sb.Append("where a.AccountCode != '' and ");
            //sb.Append("a.Active=1 and FundingType ");
            //sb.Append("order by a.PaymentType");
            sb.Append("select a.paymentType + ' - ' + a.BankCode + ':' + RIGHT(a.AccountNo,3) + ':' + b.BranchDesc as [PaymentType], a.AccountNo  ");
            sb.Append("from refbankAccount a ");
            //sb.Append("Inner Join refbankbranch b on a.branchcode = b.branchcode ");
            sb.Append("Inner Join refbankbranch b on a.BankCode = b.BankCode ");
            sb.Append("where a.AccountCode != '' and  ");
            sb.Append("a.Active=1 and a.FundType!='COLLECTION' and ");
            sb.Append(" a.BranchCode=b.BranchCode ");
            //sb.Append("a.Active=1 and a.AccountCode != ''");
            sb.Append("order by a.PaymentType ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentTypeBankAccounts>(sb.ToString()).ToList();
            }
        }

        public IList<qryPaymentTypeBankAccounts> readCompanyPaymentsBankAccounts_ForPaymentModule()
        {
            sb = new StringBuilder();
            //sb.Append("select a.paymentType + ' - ' + a.BankCode + ':' + RIGHT(a.AccountNo,3) + ':' + b.BranchDesc as [PaymentType], a.AccountNo ");
            //sb.Append("from refbankAccount a ");
            //sb.Append("Inner Join refbankbranch b on a.branchcode = b.branchcode ");
            //sb.Append("where a.AccountCode != '' and ");
            //sb.Append("a.Active=1 and FundingType ");
            //sb.Append("order by a.PaymentType");
            sb.Append("select a.paymentType + ' - ' + a.BankCode + ':' + RIGHT(a.AccountNo,3) + ':' + b.BranchDesc as [PaymentType], a.AccountNo  ");
            sb.Append(" from refbankAccount a ");
            sb.Append(" Inner Join refbankbranch b on a.BankCode = b.BankCode ");
            sb.Append(" where a.AccountCode != '' and  ");
            sb.Append(" a.FundType!='COLLECTION' and");
            sb.Append(" a.Active=1  ");
            sb.Append(" and a.BranchCode=b.BranchCode ");
            sb.Append(" order by a.PaymentType ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentTypeBankAccounts>(sb.ToString()).ToList();
            }
        }

        public IList<qryDepositoryBank> getDepositoryBank()
        {
            sb = new StringBuilder();
            sb.Append("SELECT DISTINCT A.AccountNo, A.AccountCode, UPPER(CONCAT(A.BankCode, ' - ', A.AccountNo, ' - ', B.BranchDesc)) AS 'DepositoryBank' ");
            sb.Append("FROM [RefBankAccount] AS A ");
            sb.Append("LEFT JOIN [RefBankBranch] AS B ON A.BranchCode = B.BranchCode AND A.BankCode = B.BankCode ");
            sb.Append("WHERE A.Active = 1 AND A.PaymentType = 'CIB' ORDER BY DepositoryBank ASC");

            using (DBContext db = new DBContext())
            {
                return db.Database.SqlQuery<qryDepositoryBank>(sb.ToString()).ToList();
            }
        }

        public IList<qryPaymentTypeBankAccounts> readCVFOP()
        {
            sb = new StringBuilder();
            sb.Append("select a.paymentType + ' - ' + a.BankCode + ':' + RIGHT(a.AccountNo,3) + ':' + b.BranchDesc as [PaymentType], a.AccountNo");
            sb.Append(" from refbankAccount a");
            sb.Append(" Inner Join refbankbranch b on a.BankCode = b.BankCode");
            sb.Append(" where a.PaymentType='CHECK VOUCHER' and a.AccountCode != ''  and a.FundType!='COLLECTION' and a.Active=1  ");
            sb.Append(" and a.BranchCode=b.BranchCode ");
            sb.Append(" order by b.BankCode");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPaymentTypeBankAccounts>(sb.ToString()).ToList();
            }
        }

        public string GetPrintingBankCode(string CWS_AccountNo, int Printing_TypeOfPayment)
        {
            sb = new StringBuilder();
            sb.Append("select BankCode from RefBankAccount a ");
            sb.Append("inner join RefPaymentType b on a.PaymentType=b.PaymentDesc ");
            sb.Append("where a.AccountCode != '' and b.PaymentID='" + Printing_TypeOfPayment + "' and a.AccountNo='" + CWS_AccountNo + "' and a.Active=1 and a.FundType != 'COLLECTION'");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }
        }

        public string GetLastUsedCheckNo(string AccountNo, string PaymentType)
        { 
            sb = new StringBuilder();
            sb.Append("select LastUsedChequeNo from ");
            sb.Append("RefBankAccount  ");
            sb.Append("where AccountNo='" + AccountNo + "' and PaymentType='" + PaymentType + "' and FundType != 'COLLECTION' and Active=1");

            try
            {
                using (var _context = new DBContext())
                {
                    return _context.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
                }
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        public string GetCheckNoByInvoiceNo(string InvoiceNo)
        {
            sb = new StringBuilder();
            sb.Append("select CAST(CAST(LastUsedChequeNo as bigint) + 1 as varchar(20))");
            sb.Append("from ");
            sb.Append("RefBankAccount a ");
            sb.Append("inner join TblInvoiceHdr b on a.AccountNo=b.AccountNumber ");
            sb.Append("inner join RefPaymentType c on b.PaymentType=c.PaymentID ");
            sb.Append("where  ");
            sb.Append("b.InvoiceNo='" + InvoiceNo + "' and a.PaymentType=c.PaymentDesc and a.FundType != 'COLLECTION' ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryPLIBankMaintenanceList> GetBank_ByBankAccount(string BankAccountNo)
        {
            sb = new StringBuilder();
            sb.Append("sp_GetBankInfoByBankAccountNo '" + BankAccountNo + "'");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPLIBankMaintenanceList>(sb.ToString()).ToList();
            }
        }

        public List<string> GetBankAccountType()
        {
            sb = new StringBuilder();
            sb.Append("select AcctType from RefBankAcctType");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }


        public void Update_BankAccount(RefBankAccount refBank_NewEntity, RefBankAccount refBank_OldEntity)
        {
            sb = new StringBuilder();
            sb.Append("update RefBankAccount ");
            sb.Append("set AccountNo='" + refBank_NewEntity.AccountNo + "',LastUsedChequeNo='" + refBank_NewEntity.LastUsedChequeNo + "',BranchCode='" + refBank_NewEntity.BranchCode + "', ");
            sb.Append("AccountType='" + refBank_NewEntity.AccountType + "',BankCode='" + refBank_NewEntity.BankCode + "',FundType='" + refBank_NewEntity.FundType + "',DeptCode='" + refBank_NewEntity.DeptCode + "', ");
            sb.Append("AccountCode='" + refBank_NewEntity.AccountCode + "',PaymentType='" + refBank_NewEntity.PaymentType +
                "',BookletSize='" + refBank_NewEntity.BookletSize + 
                "',EditUser='" + refBank_NewEntity.EditUser + "',EditDate='" + refBank_NewEntity.EditDate + "' ");
            sb.Append("where AccountNo='" + refBank_OldEntity.AccountNo + "' and BranchCode='" + refBank_OldEntity.BranchCode +
                "' and BankCode='" + refBank_OldEntity.BankCode + "' and PaymentType='" + refBank_OldEntity.PaymentType + "' and FundType != 'COLLECTION' and Active=1 ");
            
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void Deactivate_BankAccount(RefBankAccount refBankAccount_newEntity, RefBankAccount refBank_OldEntity, TblEmployee tblEmployee)
        {
            sb = new StringBuilder();
            sb.Append("Update RefBankAccount set Active=0,EditDate='" + DateTime.Now + "',EditUser='" + tblEmployee.EmpCode + "'");
            sb.Append("where AccountNo='" + refBank_OldEntity.AccountNo + "' and BranchCode='" + refBank_OldEntity.BranchCode + "'  ");
            sb.Append("and BankCode='" + refBank_OldEntity.BankCode + "' and PaymentType='" + refBank_OldEntity.PaymentType + "' and FundType != 'COLLECTION'  ");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public string Search_ActiveAccountNo(RefBankAccount refBank)
        {
            sb = new StringBuilder();
            sb.Append("select AccountNo from RefBankAccount  ");
            sb.Append("where AccountNo='" + refBank.AccountNo + "' and BranchCode='" + refBank.BranchCode + "' and AccountType='" + refBank.AccountType +
                      "' and BankCode='" + refBank.BankCode + "' and FundType='" + refBank.FundType + "' and  ");
            sb.Append("DeptCode='" + refBank.DeptCode + "' and AccountCode='" + refBank.AccountCode + "' and Active=1 and PaymentType='" + refBank.PaymentType + "' and FundType != 'COLLECTION' ");

            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void Activate_BankAccount(RefBankAccount refBankAccount_newEntity, RefBankAccount refBank_OldEntity, TblEmployee tblEmployee)
        {
            sb = new StringBuilder(); 
            sb.Append("update RefBankAccount ");
            sb.Append("set  Active=1,AccountNo='" + refBankAccount_newEntity.AccountNo + "',LastUsedChequeNo='" + refBankAccount_newEntity.LastUsedChequeNo + "',BranchCode='" + refBankAccount_newEntity.BranchCode + "', ");
            sb.Append("AccountType='" + refBankAccount_newEntity.AccountType + "',BankCode='" + refBankAccount_newEntity.BankCode + "',FundType='" + refBankAccount_newEntity.FundType + "',DeptCode='" + refBankAccount_newEntity.DeptCode + "', ");
            sb.Append("AccountCode='" + refBankAccount_newEntity.AccountCode + "',PaymentType='" + refBankAccount_newEntity.PaymentType + "',EditUser='" + refBankAccount_newEntity.EditUser + "',EditDate='" + refBankAccount_newEntity.EditDate + "' ");
            sb.Append("where AccountNo='" + refBankAccount_newEntity.AccountNo + "' and BranchCode='" + refBankAccount_newEntity.BranchCode + "' and AccountType='" + refBankAccount_newEntity.AccountType +
                      "' and BankCode='" + refBankAccount_newEntity.BankCode + "' and FundType='" + refBankAccount_newEntity.FundType + "' and  ");
            sb.Append("DeptCode='" + refBankAccount_newEntity.DeptCode + "' and AccountCode='" + refBankAccount_newEntity.AccountCode + "' and Active=1 and PaymentType='" + refBankAccount_newEntity.PaymentType + "' and FundType != 'COLLECTION'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public void Create_Bank(RefBankAccount refBankAccount)
        {
            sb = new StringBuilder();
            sb.Append("Insert into RefBankAccount values ('" + refBankAccount.AccountNo + "','" + refBankAccount.LastUsedChequeNo +
                "'," + refBankAccount.BranchCode + ",'" + refBankAccount.AccountType + "','");
            sb.Append(refBankAccount.BankCode + "','" + refBankAccount.FundType
               + "',' ','" // + "','" + refBankAccount.DeptCode + "','" 
                + refBankAccount.AccountCode + "','" + true + "','" + refBankAccount.PaymentType + "',' ");
            sb.Append(refBankAccount.BookletSize + "','" + refBankAccount.StartDate + "','" + refBankAccount.EndDate + "','" + refBankAccount.AuditUser + "',' ");
            sb.Append(refBankAccount.AuditDate + "','" + refBankAccount.UploadStat + "','" + refBankAccount.EditUser + "','" + refBankAccount.EditDate + "')");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public List<string> GetAccountCodeByRefAccountNo(string _AccounNo)
        {
            sb = new StringBuilder();
            sb.Append("Select AccountCode from RefBankAccount where AccountNo='" + _AccounNo + "' and FundType != 'COLLECTION' and Active=1");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }


        public IList<qryAssignCheck> GetBankAccountsByAcctNo(string AcctNo)
        {
            sb = new StringBuilder();
            sb.Append("Select ");
            sb.Append("b.BankCode,b.BankName,a.AccountNo,c.BranchDesc as [Branch],a.LastUsedChequeNo,a.PaymentType ");
            sb.Append("from RefBankAccount a  ");
            sb.Append("RIGHT Join RefBank b on a.BankCode=b.BankCode  ");
            sb.Append("RIGHT Join RefBankBranch c on a.BranchCode=c.BranchCode and a.BankCode=c.BankCode ");
            sb.Append("where a.AccountNo like '%" + AcctNo +"%'");
            sb.Append("and FundType != 'COLLECTION'  ");
            sb.Append("and a.PaymentType != 'CIB'  ");
            sb.Append("and a.Active=1 order by PaymentType asc ");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryAssignCheck>(sb.ToString()).ToList();
            }
        }

        public int GetBookletSizeByBankAcctNo(string BankAcctNo,string TypeOfPayment)
        {
            sb = new StringBuilder();
            sb.Append("Select BookletSize from RefBankAccount where AccountNo='" + BankAcctNo + "' and FundType != 'COLLECTION' and PaymentType = '" + TypeOfPayment + "' ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<int>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckInBetweenChequeNo(string _CheckNo, string AccountNo)
        {
            sb = new StringBuilder();
            sb.Append("select LastUsedChequeNo from RefBankAccount where '" + _CheckNo + "' <= LastUsedChequeNo and PaymentType != 'CIB' and active=1 AND AccountNo='" + AccountNo + "'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public string CheckActiveBankCodeByBankCode(string _BankCode, string _BankAcctNo)
        {
            sb = new StringBuilder();
            sb.Append("Select top 1 BankCode from RefBankAccount where BankCode='" + _BankCode + "' and AccountNo='" + _BankAcctNo + "' ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryBankList> GetBankListForBankRecon()
        {
            sb = new StringBuilder();
            sb.Append("select distinct BankCode,AccountNo as [BankAcctNo] From RefBankAccount where FundType != 'COLLECTION' and Active=1 and PaymentType != 'CIB'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<qryBankList>(sb.ToString()).ToList();
            }
        }

        public string GetBankCodeByAcctNo(string AccountNo)
        {
            sb = new StringBuilder();
            sb.Append("Select top 1 BankCode from RefBankAccount where  AccountNo='" + AccountNo + "' ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetCIBBankCode(string _AcctNo)
        {
            sb = new StringBuilder();
            sb.Append("Select top 1 BankCode from RefBankAccount where  AccountNo='" + _AcctNo + "' and PaymentType='CIB' and Active=1 and FundType!= 'COLLECTION' ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public string GetAccountCodeByCode_AcctNo(string _PaymentType, string _AcctNo)
        {
            sb = new StringBuilder();
            sb.Append("Select top 1 AccountCode from RefBankAccount where PaymentType='" + _PaymentType.ToUpper().Trim() + "' and AccountNo = '" + _AcctNo.Trim() + "' and Active=1 ");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetFOPByAcctNoPayType(string _AcctNo, int PayType)
        {
            sb = new StringBuilder();
            sb.Append("select * from dbo.fn_GetPaymentType('" + _AcctNo + "', '" + PayType + "')");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public string GetTopBankAcct(int PayType)
        {
            sb = new StringBuilder();
            sb.Append("select top 1 a.AccountNo from RefBankAccount a inner join RefPaymentType b on a.PaymentType=b.PaymentDesc where a.Active=1 and b.PaymentID= '" + PayType +"'");
            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }
    }
}

