using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;
using SPASv1.Domain.Parameter;

namespace SPASv1.Service.Rules
{
    public class CheckNameAuthorizationRules : IRules<tblAuthorizeUser>
    {
        public bool IsAuthorize(CheckNameAuthorizationParams _CheckNameAuthorizationParams)
        {
            bool isvld = true;

            if (string.IsNullOrEmpty(_CheckNameAuthorizationParams._SuperiorEmpID) && string.IsNullOrWhiteSpace(_CheckNameAuthorizationParams._SuperiorEmpID))
            {
                throw new Exception("No Authorize User has found");
            }

            if (string.IsNullOrEmpty(_CheckNameAuthorizationParams._SuperiorUsernameAccnt) && string.IsNullOrWhiteSpace(_CheckNameAuthorizationParams._SuperiorUsernameAccnt))
            {
                throw new Exception("Wrong Authorize User Credentials");
            }

            return isvld;

        }


        public bool CanCreate(tblAuthorizeUser entity)
        {
            throw new NotImplementedException();
        }

        public bool CanRead(tblAuthorizeUser entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate(tblAuthorizeUser entity)
        {
            throw new NotImplementedException();
        }

        public bool CanDelete(tblAuthorizeUser entity)
        {
            throw new NotImplementedException();
        }
    }
}
