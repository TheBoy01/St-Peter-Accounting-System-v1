using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;

namespace SPASv1.Service.Rules
{
    public class AuthorizationRules : IRules<TblAuthorizationHdr>
    {
        private ServiceUnit _service;
        private bool _valid;

        public AuthorizationRules()
        {
            _service = new ServiceUnit();
        }

        public bool CanCreate(TblAuthorizationHdr entity)
        {
            _valid = true;
            //if (entity.Debit != entity.Credit)
            //{
            //    _valid = false;
            //} 

            return _valid;
        }

        public bool CanRead(TblAuthorizationHdr entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate(TblAuthorizationHdr entity)
        {
            throw new NotImplementedException();
        }

        public bool CanDelete(TblAuthorizationHdr entity)
        {
            throw new NotImplementedException();
        }

        public bool isExists(RefBatchNo RefBatchNo)
        {
            _valid = false;
            if (RefBatchNo != null)
            {
                _valid = true;
            }

            return _valid;
        }
    }
}
