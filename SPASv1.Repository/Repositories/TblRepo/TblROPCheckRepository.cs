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
using SPASv1.Domain.Views;

namespace SPASv1.Repository.Repositories.TblRepo
{
    public class TblROPCheckRepository
    {

        #region Private Member Variables
        private DBContext _compContext;
        private AbstractRepository<TblROPCheck> _AbstractRepository;
        StringBuilder sb;

        #endregion

         #region Constructors
        public TblROPCheckRepository()
        {
            _AbstractRepository = new AbstractRepository<TblROPCheck>();
        }

        #endregion

        public string CheckConnection()
        {
            sb = new StringBuilder(); 
            sb.Append("select top 1 CheckNo from SPLPIS2.SPISv5.dbo.tblropcheck order by auditdate desc");

            using (var _compContext = new DBContext())
            {
                return _compContext.Database.SqlQuery<string>(sb.ToString()).FirstOrDefault();
            }
        }


        public void EndorseCheckNoByPyNo(string PaymentNo,string EmpCode)
        {
            sb = new StringBuilder();
            sb.Append("exec sp_EndorseCheckByPyNo '" + PaymentNo +"','" + EmpCode +"'");

            using (var _compContext = new DBContext())
            {
                _compContext.Database.ExecuteSqlCommand(sb.ToString());
            }
        }
    }
}
