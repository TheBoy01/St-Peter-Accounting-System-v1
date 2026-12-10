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

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblUploadedPRBatchRepository : IRepository<TblUploadedPRBatch>
    {

        #region Private Member Variables

        private DBContext _compContext;
        private AbstractRepository<TblUploadedPRBatch> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public TblUploadedPRBatchRepository()
        {
            _AbstractRepository = new AbstractRepository<TblUploadedPRBatch>();
        }

        #endregion

        #region Public Functions

        public void Create(TblUploadedPRBatch entity)
        {
            _AbstractRepository.Insert(entity);
        }

        public TblUploadedPRBatch Read(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        public void Update(TblUploadedPRBatch entityNewVal)
        {
            throw new NotImplementedException();
        }

        public void Delete(object PrimaryKey)
        {
            throw new NotImplementedException();
        }

        #endregion

       


        public string Check_UniqueFileName(string _FileName)
        {
            sb = new StringBuilder();
            sb.Append("select distinct PR_Batch_FileName from TblUploadedPRBatch where UPPER(PR_Batch_FileName)='" + _FileName + "' and UploadStat=0");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }

        public IList<qryPRUploadedBatch> GetUploadedPaymentRequest(qryReadPRUploadedBatchCriteria _qryReadPRUploadedBatchCriteria)
        {
            sb = new StringBuilder();
            //sb.Append("select distinct PR_Batch_FileName,PR_TotalAmount from TblUploadedPRBatch where PR_Batch_FileName like '%" + PR_FileName + "%' and UploadStat=0");
            sb.Append("exec sp_ReadBatchUploadedRequestList '" + _qryReadPRUploadedBatchCriteria.TrxName + "','" + _qryReadPRUploadedBatchCriteria.StartDate + "','" + _qryReadPRUploadedBatchCriteria.EndDate + "', '" + _qryReadPRUploadedBatchCriteria.ClassID + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<qryPRUploadedBatch>(sb.ToString()).ToList();
            }
        }

        public List<string> GetAllRequestNoByPRBatchFileName(string UploadedRequestFileName)
        {
            sb = new StringBuilder();
            //sb.Append("select PR_Batch_RequestNo from TblUploadedPRBatch where PR_Batch_FileName='" + UploadedRequestFileName + "' and Uploadstat=0");
            sb.Append("select PR_Batch_RequestNo from TblUploadedPRBatch where PR_Batch_FileName='" + UploadedRequestFileName + "'");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<string>(sb.ToString()).ToList();
            }
        }

        public void UpdatePRBatch_UploadStat_ByBatchFileName(string UploadedRequestFileName)
        {
            sb = new StringBuilder();
            sb.Append("Update TblUploadedPRBatch set UploadStat=1 where PR_Batch_FileName='" + UploadedRequestFileName + "'");
            using (var _context = new DBContext())
            {
                _context.Database.ExecuteSqlCommand(sb.ToString());
            }
        }
        
        public void CreatePRBatch(TblUploadedPRBatch _TblUploadedPRBatch)
        {
          sb = new StringBuilder();
          sb.Append("Insert into TblUploadedPRBatch values ('" + _TblUploadedPRBatch.PR_Batch_FileName + "','" + _TblUploadedPRBatch.PR_Batch_RequestNo + "','" + _TblUploadedPRBatch.PR_TotalAmount + "',0,'" + _TblUploadedPRBatch.AuditUser + "','" + _TblUploadedPRBatch .AuditDate + "')");
          using (var _context = new DBContext())
          {
              _context.Database.ExecuteSqlCommand(sb.ToString());
          }
        }
    }
}
