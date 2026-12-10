using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;

namespace SPASv1.Service.Rules
{
    public class PLIBankMaintenanceRules : IRules<PLIBankMaintenanceParams>
    {
          ServiceUnit _ServiceUnit;

          public PLIBankMaintenanceRules()
        {
            _ServiceUnit = new ServiceUnit();
        }


        public bool CanCreate(PLIBankMaintenanceParams entity)
        {
            bool isvld = true;

            if (entity.IsAlreadyEncoded)
            {
                throw new Exception("Unable to save. Account no. is already encoded.");
            }

            if (entity.IsCOANotExist)
            {
                throw new Exception("Unable to save. Account code is not found.");
            }

            return isvld;
        }

        public bool CanRead(PLIBankMaintenanceParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate(PLIBankMaintenanceParams entity)
        {
            bool isvld = true;

            if (entity.IsAccountNoUsedInPostedPayment)
            {
                throw new Exception("Unable to save. Account no. is used and already posted in payment.");
            }

            if (entity.IsCOANotExist)
            {
                throw new Exception("Unable to save. Account code is not found.");
            }

            return isvld;
        }

        public bool CanDelete(PLIBankMaintenanceParams entity)
        {
            throw new NotImplementedException();
        }
    }
}
