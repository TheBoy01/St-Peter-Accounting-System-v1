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
    public class TblVendorRepository :IRepository<TblVendor>
    {

#region Private Member Variables 

        private AbstractRepository<TblVendor> _AbstractRepository;
        private DBContext _compContext;
        StringBuilder sb;

        #endregion
        
#region Constructors

        public TblVendorRepository()
        {
            _AbstractRepository = new AbstractRepository<TblVendor>();
        }

        #endregion

        public string GenerateTempVendorID()
        {
            //Get Interval para maiwasan ang same Key
            //GetInterval();
            //end of interval

            string TemptString = "TEMP";

            sb = new StringBuilder();
            sb.Append("select top 1 right(VendorID,10) as NewVendorID from TblVendor where left(VendorID,4)= '" + TemptString + "' order by NewVendorID desc;");
            string latestBatchNo = string.Empty;

            using (_compContext = new DBContext())
            {
                latestBatchNo = _compContext.Database.SqlQuery<string>(sb.ToString()).SingleOrDefault();
            }

            if (latestBatchNo != null) //meron data
            {
                int NewVendorID = int.Parse(latestBatchNo) + 1;
                return TemptString + "" + NewVendorID.ToString().PadLeft(10, '0');
            }
            else //wala
            {
                return TemptString + "" + "0000000001";
            }
        }

        public string GenerateTempVendorID_SP()
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select  dbo.GenerateTempVendorID()");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryVendorLookUp> SearchVendor(string Vendor, string Column)
        {
            StringBuilder sb = new StringBuilder();

            IList<qryVendorLookUp> _qryVendorLookUp_List = new List<qryVendorLookUp>();

            sb.Append("select VendorId, DisplayName as [FullName], VendorType  from TblVendor where " + Column + " LIKE '%" + Vendor + "%' and Active=1");
 
            using (_compContext = new DBContext())
            {
                _qryVendorLookUp_List = _compContext.Database.SqlQuery<qryVendorLookUp>(sb.ToString()).ToList();
            }

            //if (_qryVendorLookUp_List.Count <= 0)
            //{
            //    sb.Append("select VendorId, DisplayName as [FullName], VendorType  from TblVendor where CompanyName LIKE '%" + VendorID + "%' and Active=1");
 
            //    using (_compContext = new DBContext())
            //    {
            //        _qryVendorLookUp_List = _compContext.Database.SqlQuery<qryVendorLookUp>(sb.ToString()).ToList();
            //    }
            //}

            //if (_qryVendorLookUp_List.Count <= 0)
            //{
            //    sb.Append("select VendorId, DisplayName as [FullName], VendorType  from TblVendor where FirstName LIKE '%" + VendorID + "%' and Active=1");

            //    using (_compContext = new DBContext())
            //    {
            //        _qryVendorLookUp_List = _compContext.Database.SqlQuery<qryVendorLookUp>(sb.ToString()).ToList();
            //    }
            //}

            return _qryVendorLookUp_List;
        }

        public TblVendor GetVendorInfo(qryVendor qryVendor)
        {
            StringBuilder sb = new StringBuilder();

            sb.Append("select * from TblVendor where VendorID='" + qryVendor.Vendor + "' and Active=1");

            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendor>(sb.ToString()).FirstOrDefault();
            }
        }

        //public string GetTmpVendorAddressID(string Empcode)
        //{
        //    StringBuilder sb = new StringBuilder();

        //    sb.Append("exec sp_Gen_Tmp_AddressID '" + Empcode  + "'");
        //    using (_compContext = new DBContext())
        //    {
        //        return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
        //    }
        //}

        public void Create_ReturnVendorID(ref TblVendor entity)
        {
            bool _Created = false;
            while (!_Created)
            {
                try
                {
                    if (string.IsNullOrEmpty(entity.VendorID))
                    {
                        entity.VendorID = GenerateTempVendorID_SP();
                    }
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

        public void Create(TblVendor entity)
        {
            bool _Created = false;
            while (!_Created)
            {
                try
                {
                    if (string.IsNullOrEmpty(entity.VendorID))
                    {
                        entity.VendorID = GenerateTempVendorID_SP(); 
                    }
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

        public TblVendor Read(object PrimaryKey)
        {
            return _AbstractRepository.GetByID(PrimaryKey);
        }

        public void Delete(object PrimaryKey)
        {
            _AbstractRepository.Delete(PrimaryKey);
        }

        //public void DeleteVendorByVendorID(string VendorID)
        //{
        //    _AbstractRepository.Delete(VendorID);
        //}

        public string GetVendorID(string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("Select VendorID  from tblVendor where VendorID='" + VendorID + "' and Active=1");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public void UpdateActiveVendor(string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("Update tblVendor set Active=0  where VendorID='" + VendorID + "'");
            using (var _context = new DBContext())
            {
                 _context.Database.ExecuteSqlCommand(sb.ToString());
            };
        }

        public void ActivateVendor(string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("Update tblVendor set Active=1  where VendorID='" + VendorID + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            };
        }

        public bool GetUploadStat(string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("Select UploadStat from tblVendor where VendorID='" + VendorID + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<bool>(sb.ToString()).FirstOrDefault();
            }
        }

        public void Update(TblVendor entityNewVal,string VendorID)
        {
            var oldEntity = this.Read(VendorID);

            if (oldEntity.EditDate < entityNewVal.EditDate)
            {
                entityNewVal.AuditUser = oldEntity.AuditUser;
                entityNewVal.AuditDate = oldEntity.AuditDate;
                 
            }
            UpdateVendorByVendorID(VendorID,entityNewVal);
        }

        private void UpdateVendorByVendorID(string VendorID, TblVendor entityNewVal)
        {
            sb = new StringBuilder();
            sb.Append("Update TblVendor set VendorID='"+ entityNewVal.VendorID +"',VendorType='" + entityNewVal.VendorType + 
                "',CompanyName='"+ entityNewVal.CompanyName +"',LastName='"+ entityNewVal.LastName +"',FirstName='"+ entityNewVal.FirstName +
                "',MiddleName='" + entityNewVal.MiddleName + "',DisplayName='" + entityNewVal.DisplayName +
                "',RefNo='"+ entityNewVal.RefNo +"',TIN='"+ entityNewVal.TIN +"',Active='"+ entityNewVal.Active +
                "',AuditUser='"+ entityNewVal.AuditUser +"',AuditDate='"+ entityNewVal.AuditDate +"',UploadStat='"+ entityNewVal.UploadStat +
                "',EditUser='"+ entityNewVal.EditUser +"',EditDate='"+ entityNewVal.EditDate +"' where VendorID='"+ VendorID +"'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        //public string GetVenorName_ByVendorID(string VendorID)
        //{
        //    sb = new StringBuilder();
        //    sb.Append("exec sp_GetVendorName '" + VendorID + "'");
        //    //sb.Append("Select DisplayName From TblVendor where VendorID= '" + VendorID + "'");
        //    using (var _context = new DBContext())
        //    {
        //        return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
        //    }
        //}

        public string GetDisplayName_ByVendorID(string VendorID)
        {
            //sb = new StringBuilder();
            //sb.Append("Select DisplayName From TblVendor Where VendorID='" + VendorID +"'"); 
            using (var _context = new DBContext())
            {
                return _context.TblVendor.Where(a => a.VendorID.Equals(VendorID)).Select(a => a.DisplayName).FirstOrDefault();
            }
        }

        public bool CheckBUDtl(string VendorID, string VendorBankAccountNo)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("exec sp_CheckBatchUploadDetails '" + VendorID + "', '" + VendorBankAccountNo + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<bool>(sb.ToString()).FirstOrDefault();
            }
        }

        public string CheckVendorID(string VendorID)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Select VendorID from tblVendor where VendorID='" + VendorID + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryVendorIDAndName> GetVendorList()
        {
            sb = new StringBuilder();
            sb.Append("select ");
            sb.Append("VendorID, ");
            sb.Append("DisplayName "); 
            sb.Append(" AS VendorName  ");
            sb.Append("from  ");
            sb.Append("TblVendor  ");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryVendorIDAndName>(sb.ToString()).ToList();
            }
        }

        public List<string> SearchPayee(string SearchString)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("exec sp_GetVendorName_By_Name '" + SearchString + "'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public string ReadVendorNameByVendorID(string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("select ");
            sb.Append("case ");
            sb.Append("when ((b.FirstName = null) or (b.FirstName = ' ') and (b.MiddleName = null) or (b.MiddleName = ' ') ");
            sb.Append("and (b.LastName = null) or (b.LastName = ' '))  then b.CompanyName ");
            sb.Append("when ((MiddleName = null) or (MiddleName = ' ')) then concat(FirstName, ' ', LastName) ");
            sb.Append("when ((LastName = null) or (LastName = ' ')) then concat(FirstName, MiddleName, ' ') ");
            sb.Append("else ( ");
            sb.Append("case ");
            sb.Append("when(len(b.MiddleName) = 1) then concat(b.FirstName,' ',b.MiddleName,'. ',b.LastName) ");
            sb.Append("else concat(b.FirstName,' ', b.MiddleName,' ', b.LastName) end) ");
            sb.Append("end AS Payee "); 
            sb.Append("from TblInvoiceHdr a ");
            sb.Append("Inner Join TblVendor b on a.VendorID=b.VendorID ");
            sb.Append("where a.VendorID='"+VendorID+"'");
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        } 

        public void Update(TblVendor entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void LockVendorByVendorID(string VendorID)
        {
            sb = new StringBuilder();
            sb.Append("Update TblVendor set UploadStat=1 where VendorID='" + VendorID + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }

        public List<TblVendor> GetTblVendorList(string SearchString)
        {
            sb = new StringBuilder();
            sb.Append("Select * From TblVendor " + SearchString + ""); 
            using (_compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<TblVendor>(sb.ToString()).ToList();
            }
        }
    }
}