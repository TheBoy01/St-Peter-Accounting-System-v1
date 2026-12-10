using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using SPASv1.Domain.Parameter;
using SPASv1.Service.Contracts;
using SPASv1.Domain.Models;

namespace SPASv1.Service.Rules
{
    public class SIMPRules : IRules<SIMPParams>
    {

        SIMPService _SIMPService;

        public SIMPRules()
        {
            _SIMPService = new SIMPService();
        }


        public bool CanCreate(SIMPParams entity)
        {
            bool isvld = true;

            if (!string.IsNullOrEmpty(entity.InvalidVendorID))
            {
                throw new Exception("Invalid Vendor " + entity.InvalidVendorID);
            }

            if (!entity.IsEqualAmount)
            {
                throw new Exception("Amount Due is not Equal");
            }

            if (!entity.IsValidInvoice)
            {
                throw new Exception("Invoice is already saved as Payment");
            }

            if (entity.IsAccountCodeNotExists)
            {
                 throw new Exception("Unable to Save. Selected APV No. has an Invalid account code. Please contact your administrator.");
            }

            if (entity.IsNoRemainingQty)
            {
                throw new Exception("Unable to Save. Selected APV No. has empty series of check to use.");
            }

            if (entity.IsCheckSeriesInsufficient)
            {
                throw new Exception("Unable to Save. Insufficient Quantity of available check series.");
            }

            //if (entity.HasUnsentAdvise)
            //{
            //    throw new Exception("Unable to Save. Pending of Send Advise has detected.");
            //}

            return isvld;
        }

        public bool CanRead(SIMPParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanUpdate(SIMPParams entity)
        {
            throw new NotImplementedException();
        }

        public bool CanDelete(SIMPParams entity)
        {
            throw new NotImplementedException();
        }
    }
}
