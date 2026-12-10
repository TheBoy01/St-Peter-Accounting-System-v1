using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;

namespace SPASv1.Service.Rules
{
    public class ChequeAssignRules : IRules<ChequeAssignParams>
    {
        ServiceUnit _ServiceUnit;

        public ChequeAssignRules()
        {
            _ServiceUnit = new ServiceUnit();
        }

        public bool CanCreate(ChequeAssignParams entity)
        {
            bool isvld = true;

            if (entity.IsCheckNoUsed)
            {
                throw new Exception("Unable to create Check Series. Selected series is already used.");
            }

            return isvld;
        }

        public bool CanRead(ChequeAssignParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate(ChequeAssignParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanDelete(ChequeAssignParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUploadTrackingNo(ChequeAssignParams _ChequeAssignParams)
        {
            bool _Isvld = true;

            if (_ChequeAssignParams.IsPaymentNoNotFound)
            {
                throw new Exception("Payment no. not found " + _ChequeAssignParams.CurrentPaymentNo);
            }

            return _Isvld;
        }
    }
}
