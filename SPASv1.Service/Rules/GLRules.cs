using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;

namespace SPASv1.Service.Rules
{
    public class GLRules : IRules<GLParams>
    {

         ServiceUnit _ServiceUnit;

         public GLRules()
        {
            _ServiceUnit = new ServiceUnit();
        }


         public bool CanCreate(GLParams entity)
         {
             throw new NotImplementedException();
         }

         public bool CanRead(GLParams entity)
         {
             throw new NotImplementedException();
         }

         public bool CanUpdate(GLParams entity)
         {
             throw new NotImplementedException();
         }

         public bool CanDelete(GLParams entity)
         {
             throw new NotImplementedException();
         }

         public bool CanSelect(GLParams entity)
         {
             bool _isvld = true;

             if (!entity.CanSelect)
             {
                 throw new Exception("Please select any branch to continue.");
             }

             return _isvld;
         }
    }
}
