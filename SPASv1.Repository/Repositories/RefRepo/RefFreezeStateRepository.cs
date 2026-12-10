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

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefFreezeStateRepository
    {

        #region Private Member Variables

        private AbstractRepository<RefFreezeState> _AbstractRepository;
        StringBuilder sb;

        #endregion

        #region Constructors
        public RefFreezeStateRepository()
        {
            _AbstractRepository = new AbstractRepository<RefFreezeState>();
        }

        #endregion




        //public void SetPostingFreeze()
        //{
        //    sb = new StringBuilder();
        //    sb.Append("Update RefFreezeState set IsPosting=1");
        //    using (var _context = new DBContext())
        //    {
        //        _context.Database.ExecuteSqlCommand(sb.ToString());
        //    }
        //}

        //public void SetPosting_UnFreeze()
        //{
        //    sb = new StringBuilder();
        //    sb.Append("Update RefFreezeState set IsPosting=0");
        //    using (var _context = new DBContext())
        //    {
        //        _context.Database.ExecuteSqlCommand(sb.ToString());
        //    }
        //}


        //public bool CheckFreezePosting()
        //{
        //    sb = new StringBuilder();
        //    sb.Append("Select IsPosting From RefFreezeState");
        //    //sb.Append("update TblInvoiceHdr set Status='VOID',EditUser='" + EmpCode + "',EditDate=GETDATE() where InvoiceNo='" + InvoiceNo + "'");
        //    using (var _context = new DBContext())
        //    {
        //        return _context.Database.SqlQuery<bool>(sb.ToString()).FirstOrDefault();
        //    }
        //}
    }
}
