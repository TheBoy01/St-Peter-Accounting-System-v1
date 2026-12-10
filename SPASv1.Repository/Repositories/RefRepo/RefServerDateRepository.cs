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
using System.IO;
using System.Net; 

namespace SPASv1.Repository.Repositories.RefRepo
{
    public class RefServerDateRepository
    {

         #region Private Member Variables

        private DBContext _compContext;
        StringBuilder sb;

        #endregion


        public DateTime GetServerDate_Today()
        {
            sb = new StringBuilder();
            sb.Append("exec sp_Get_Server_DateTime");
            using (var _context = new DBContext())
            {
                return _context.Database.SqlQuery<DateTime>(sb.ToString()).FirstOrDefault();
            }
        } 

    }
}
