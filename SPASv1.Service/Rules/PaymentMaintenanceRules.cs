using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;

namespace SPASv1.Service.Rules
{
    public class PaymentMaintenanceRules : IRules<PaymentMaintenanceParams>
    {
        ServiceUnit _ServiceUnit;

        public PaymentMaintenanceRules()
        {
            _ServiceUnit = new ServiceUnit();
        }

        public bool CanAdvise(PaymentMaintenanceParams entity)
        {
            bool isvld = true;

            if (string.IsNullOrEmpty(entity.qryAdvisePaymentList.DeptCode))
            {
                throw new Exception("Unable to proceed, Branch is Empty.");
            }

            if (entity.HasNoBranchEmail)
            {
                throw new Exception("Unable to proceed, Branch Email is Empty.");
            }

            if (entity.HasNoRegisteredContact)
            {
                throw new Exception("Unable to send advise, Payment number: " + entity.CurrentPaymentNo + " has empty contact details.");
            }

            if (entity.IsBranchEmpty)
            {
                throw new Exception("Unable to send advise, Payment number: " + entity.CurrentPaymentNo + " branch is empty.");
            }

            if (entity.IsAcctNoEmpty)
            {
                throw new Exception("Unable to send invalid advise, account number is empty on payment " + entity.CurrentPaymentNo);
            }

            //if (string.IsNullOrEmpty(entity.qryAdvisePaymentList))
            //{
            //    throw new Exception("Unable to proceed, Branch is Empty.");
            //}

            return isvld;
        }

        public bool CanCreate(PaymentMaintenanceParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanRead(PaymentMaintenanceParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate(PaymentMaintenanceParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanDelete(PaymentMaintenanceParams entity)
        {
            throw new NotImplementedException();
        }
    }
}
