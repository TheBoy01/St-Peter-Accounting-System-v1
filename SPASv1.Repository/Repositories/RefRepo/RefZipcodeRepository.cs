using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Repository.Context;
using SPASv1.Domain.Models;
using SPASv1.Domain.Views;
using SPASv1.Domain.LookUps;
namespace SPASv1.Repository.Repositories
{
   public class RefZipcodeRepository
    {
       private SPASDbContext _DatabaseContext;

       public IList<refZipcode> readZipCode()
       {
           StringBuilder sb = new StringBuilder();

           sb.Append("select * from refZipCode where Active=1");
           using (_DatabaseContext = new SPASDbContext())
           {
               return _DatabaseContext.Database.SqlQuery<refZipcode>(sb.ToString()).ToList();
           }
       }



    }
}
